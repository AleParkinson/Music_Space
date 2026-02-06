using BE;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static DAL.SeguridadSistemaDAL;


namespace DAL
{
    public class SeguridadSistemaDAL
    {
        public static string con {  get; set; }
        public static string conexion = con;

        #region digito
        public static string digito(string todoConcatenado)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytesConcatenados = Encoding.UTF8.GetBytes(todoConcatenado);
                byte[] hashBytes = sha256.ComputeHash(bytesConcatenados);
                StringBuilder hashSB = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    hashSB.Append(b.ToString("x2")); // Convertir a formato hexadecimal
                }
                return hashSB.ToString();
            }
        }
        #endregion
        // Método que calcula el DVH y DVV, permite especificar el nombre de la columna de clave primaria

        #region Calcular Digitos Verificadores
        public static void CalcularDigitVerif(string nombreTabla, string primaryKeyColumn)
        {
            DAO dAO = new DAO();

            // Consulto todas las filas de la tabla
            string consulta = $"SELECT * FROM {nombreTabla}";
            DataTable tabla = dAO.ExecuteDataTable(consulta);

            StringBuilder sumaDVH = new StringBuilder();

            foreach (DataRow row in tabla.Rows)
            {
                // Concateno los valores de todas las columnas de la fila para calcular el DVH
                StringBuilder todoConcatenado = new StringBuilder();
                foreach (DataColumn columna in tabla.Columns)
                {
                    if (columna.ColumnName != "DVH") 
                    {
                        todoConcatenado.Append(row[columna.ColumnName].ToString());
                    }
                }

                // Calculoel DVH usando el método de hash
                string dvhString = digito(todoConcatenado.ToString());

                // Actualizo el campo DVH en la base de datos
                string updateDVHQuery = $"UPDATE {nombreTabla} SET DVH = '{dvhString}' WHERE {primaryKeyColumn} = {row[primaryKeyColumn]}";
                dAO.ExecuteNonQuery(updateDVHQuery);

                // Acumulo el DVH como una cadena para el DVV
                sumaDVH.Append(dvhString);
            }

            // Calcular el DVV concatenando todos los DVH
            string dvvString = digito(sumaDVH.ToString());

            // Comprobar si el registro de DVV ya existe para esta tabla
            string checkQuery = $"SELECT COUNT(*) FROM DVV WHERE nombre = '{nombreTabla}'";
            int count = Convert.ToInt32(dAO.ExecuteScalar(checkQuery));

            if (count > 0)
            {
                // Si existe, realizamos un UPDATE
                string updateDVVQuery = $"UPDATE DVV SET dvv = '{dvvString}' WHERE nombre = '{nombreTabla}'";
                dAO.ExecuteNonQuery(updateDVVQuery);
            }
            else
            {
                // Si no existe, realizamos un INSERT
                string insertDVVQuery = $"INSERT INTO DVV (nombre, dvv) VALUES ('{nombreTabla}', '{dvvString}')";
                dAO.ExecuteNonQuery(insertDVVQuery);
            }
        }

        #endregion


        // Incrementar intentos fallidos y devolver el número actualizado de intentos
        #region IncrementarIntentosFallidos
        public int IncrementarIntentosFallidos(string correo)
        {
            DAO dao = new DAO();
            // Verificar si el correo existe
            string consultaExistencia = "SELECT COUNT(*) FROM BloqueoUsuario WHERE mail = '@mail'";
            consultaExistencia = consultaExistencia.Replace("@mail", correo);
            int existe = (int)dao.ExecuteScalar(consultaExistencia);

            if (existe > 0)
            {
                // Si existe, incrementar intentos
                string query = "UPDATE BloqueoUsuario SET intentos = intentos + 1 WHERE mail = '@mail'";
                query = query.Replace("@mail", correo);
                dao.ExecuteNonQuery(query);
            }
            else
            {
                // Si no existe, insertar nuevo registro
                string insertQuery = "INSERT INTO BloqueoUsuario (mail, intentos, bloqueado) VALUES ('@mail', 1, 0)";
                insertQuery = insertQuery.Replace("@mail", correo);
                dao.ExecuteNonQuery(insertQuery);
            }

            // Obtener el número de intentos
            string consultaIntentos = "SELECT intentos FROM BloqueoUsuario WHERE mail = '@mail'";
            consultaIntentos = consultaIntentos.Replace("@mail", correo);
            return (int)dao.ExecuteScalar(consultaIntentos);
        }

        #endregion
        // Restablecer intentos fallidos después de un inicio de sesión exitoso

        #region Restablecer Intentos
        public void RestablecerIntentosFallidos(string correo)
            {
            DAO dao = new DAO();
                string query = "UPDATE BloqueoUsuario SET intentos = 0 WHERE mail = '@mail'";
                query = query.Replace("@mail", correo);
                dao.ExecuteNonQuery(query);
            }

        #endregion

        #region Verificar Integridad
        public static bool VerificarIntegridad()
        {
            DAO dAO = new DAO();
            bool integridadValida = true;

            // Obtener la lista de tablas que tienen DVV registrado
            string consultaTablas = "SELECT nombre FROM DVV";
            DataTable tablasDVV = dAO.ExecuteDataTable(consultaTablas);

            // Verificar la integridad de cada tabla con DVH y DVV
            foreach (DataRow row in tablasDVV.Rows)
            {
                string nombreTabla = row["nombre"].ToString();

                // 1. Verificar DVH por cada fila de la tabla
                string consultaFilas = $"SELECT * FROM {nombreTabla}";
                DataTable tabla = dAO.ExecuteDataTable(consultaFilas);

                StringBuilder sumaDVH = new StringBuilder();

                foreach (DataRow fila in tabla.Rows)
                {
                    // Calcular el DVH esperado para la fila
                    StringBuilder datosConcatenados = new StringBuilder();
                    foreach (DataColumn columna in tabla.Columns)
                    {
                        if (columna.ColumnName != "DVH")
                        {
                            datosConcatenados.Append(fila[columna.ColumnName].ToString());
                        }
                    }

                    string dvhCalculado = digito(datosConcatenados.ToString());
                    string dvhActual = fila["DVH"].ToString();

                    // Comparar el DVH calculado con el DVH almacenado
                    if (!dvhCalculado.Trim().Equals(dvhActual.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Inconsistencia en DVH de la tabla {nombreTabla}. Calculado: {dvhCalculado}, Actual: {dvhActual}");
                        return false; // Devolver false inmediatamente si hay una inconsistencia en DVH
                    }

                    // Acumular el DVH para calcular el DVV
                    sumaDVH.Append(dvhCalculado);
                }

                // 2. Verificar el DVV de la tabla
                string dvvCalculado = digito(sumaDVH.ToString());

                // Obtener el DVV actual de la tabla
                string consultaDVV = $"SELECT dvv FROM DVV WHERE nombre = '{nombreTabla}'";
                string dvvActual = dAO.ExecuteScalar1(consultaDVV);

                if (!dvvCalculado.Trim().Equals(dvvActual.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Inconsistencia en DVV de la tabla {nombreTabla}. Calculado: {dvvCalculado}, Actual: {dvvActual}");
                    return false; // Devolver false inmediatamente si hay una inconsistencia en DVV
                }
            }

            return integridadValida;
        }
        #endregion

        #region RepararIntegridad

        public static void RepararDigitVerif()
        {
            DAO dAO = new DAO();

            // Obtener la lista de tablas que tienen DVV registrado
            string consultaTablas = "SELECT nombre FROM DVV";
            DataTable tablasDVV = dAO.ExecuteDataTable(consultaTablas);

            // Reparar cada tabla que tenga problemas de integridad
            foreach (DataRow row in tablasDVV.Rows)
            {
                string nombreTabla = row["nombre"].ToString();

                // Obtener todas las filas de la tabla para recalcular DVH
                string consultaFilas = $"SELECT * FROM {nombreTabla}";
                DataTable tabla = dAO.ExecuteDataTable(consultaFilas);

                StringBuilder sumaDVH = new StringBuilder();

                foreach (DataRow fila in tabla.Rows)
                {
                    // Recalcular el DVH para cada fila
                    StringBuilder datosConcatenados = new StringBuilder();
                    foreach (DataColumn columna in tabla.Columns)
                    {
                        if (columna.ColumnName != "DVH")
                        {
                            datosConcatenados.Append(fila[columna.ColumnName].ToString());
                        }
                    }

                    string dvhRecalculado = digito(datosConcatenados.ToString());

                    // Actualizar el DVH en la base de datos
                    string updateDVHQuery = $"UPDATE {nombreTabla} SET DVH = '{dvhRecalculado}' WHERE {tabla.Columns[0].ColumnName} = {fila[0]}";
                    dAO.ExecuteNonQuery(updateDVHQuery);

                    // Acumular el DVH para calcular el DVV
                    sumaDVH.Append(dvhRecalculado);
                }

                // Recalcular el DVV para la tabla
                string dvvRecalculado = digito(sumaDVH.ToString());

                // Actualizar el DVV en la base de datos
                string updateDVVQuery = $"UPDATE DVV SET dvv = '{dvvRecalculado}' WHERE nombre = '{nombreTabla}'";
                dAO.ExecuteNonQuery(updateDVVQuery);

            }
        }

        #endregion






        // Bloquear usuario en la tabla BloqueoUsuario

        #region Bloquear Usuario
        public static void BloquearUsuario(string correo)
            {
            string querySelect = "SELECT COUNT(*) FROM BloqueoUsuario WHERE mail = '@mail'";
            querySelect = querySelect.Replace("@mail", correo);

            DAO dAO = new DAO();
            int count = (int)dAO.ExecuteScalar(querySelect);

            if (count == 0)
            {
                // El usuario no está en la tabla, insertar un nuevo registro
                string queryInsert = "INSERT INTO BloqueoUsuario (mail, bloqueado, intentos) VALUES ('@mail', 1, 0)";
                queryInsert = queryInsert.Replace("@mail", correo);
                dAO.ExecuteNonQuery(queryInsert);
            }
            else
            {
                // El usuario ya existe en la tabla, actualizar el estado de bloqueado
                string queryUpdate = "UPDATE BloqueoUsuario SET bloqueado = 1 WHERE mail = '@mail'";
                queryUpdate = queryUpdate.Replace("@mail", correo);
                dAO.ExecuteNonQuery(queryUpdate);
            }

        }

        #endregion


        #region Desbloqueo Usuario
        public static void UnblockUser(string mcorreo)
        {
            // Consulta para desbloquear el usuario
            string query = @"
        UPDATE BloqueoUsuario
        SET intentos = 0, bloqueado = 0
        WHERE mail = '"+mcorreo+"'";

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
        }
        #endregion





        public static List<string> ObtenerTablasConDigitosVerificadores()
        {
            DAO dAO = new DAO();
            List<string> tablasConDVV = new List<string>();

            string consulta = "SELECT nombre FROM DVV";
            DataTable resultado = dAO.ExecuteDataTable(consulta);

            foreach (DataRow row in resultado.Rows)
            {
                tablasConDVV.Add(row["nombre"].ToString());
            }

            return tablasConDVV;
        }

        #region Backup
        public static void Backup(string backupPath)
        {
            string query = $"BACKUP DATABASE [Music Space] TO DISK = '{backupPath}' WITH FORMAT, MEDIANAME = 'DBBackup', NAME = 'Full Backup of MusicSpace'";
            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);

        }
        #endregion


        public static void Restore(string backupPath)
        {
            string query = @"
            USE master;
            ALTER DATABASE [Music Space] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            RESTORE DATABASE [Music Space] FROM DISK = '" + backupPath + @"' WITH REPLACE;
            ALTER DATABASE [Music Space] SET MULTI_USER;";

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
     
        }

    }


}




