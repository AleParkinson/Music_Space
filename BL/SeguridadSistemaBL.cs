using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace BL
{
    public class SeguridadSistemaBL
    {

        static byte[] key = Encoding.UTF8.GetBytes("clave1");

        static byte[] ivconexion = new byte[16];

        public static string conexion = Desencriptar1(DAO.Conexion, key,ivconexion);


        public static void InicializarConexion()
        {
            SeguridadSistemaDAL.con = conexion;
            DAO.Inicializar();
        }

        #region Desbloquear Usuario
        public void UnbLockUser(string mcorreo)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = Cifrado(mcorreo, key, ivcorreo);
            CalcularDigitVerif();
            SeguridadSistemaDAL.UnblockUser(correo);
        }
        #endregion
        #region Cifrado
        public string Cifrado(string plainText, byte[] key, byte[] iv)
        {
            // Ajustar el tamaño de la clave a 16, 24 o 32 bytes
            if (key.Length < 16)
            {
                Array.Resize(ref key, 16); // Redimensionar a 16 bytes
            }
            else if (key.Length > 16 && key.Length < 24)
            {
                Array.Resize(ref key, 24); // Redimensionar a 24 bytes
            }
            else if (key.Length > 24 && key.Length < 32)
            {
                Array.Resize(ref key, 32); // Redimensionar a 32 bytes
            }
            else if (key.Length > 32)
            {
                Array.Resize(ref key, 32); // Recortar si es mayor a 32 bytes
            }

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                    }
                    byte[] encryptedBytes = ms.ToArray();
                    return Convert.ToBase64String(encryptedBytes); // Convertir a string en Base64
                }
            }
        }

        #endregion

        #region Desencriptar
        // Método para descifrar texto
        public string Desencriptar(string text, byte[] key, byte[] iv)
        {
            if (key.Length < 16)
            {
                Array.Resize(ref key, 16); // Redimensionar a 16 bytes
            }
            else if (key.Length > 16 && key.Length < 24)
            {
                Array.Resize(ref key, 24); // Redimensionar a 24 bytes
            }
            else if (key.Length > 24 && key.Length < 32)
            {
                Array.Resize(ref key, 32); // Redimensionar a 32 bytes
            }
            else if (key.Length > 32)
            {
                Array.Resize(ref key, 32); // Recortar si es mayor a 32 bytes
            }

            // Convertir el texto encriptado de base64 a un arreglo de bytes
            byte[] buffer = Convert.FromBase64String(text);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream(buffer))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
        #endregion

        #region Desencriptar
        // Método para descifrar texto
        public static string Desencriptar1(string text, byte[] key, byte[] iv)
        {
            if (key.Length < 16)
            {
                Array.Resize(ref key, 16); // Redimensionar a 16 bytes
            }
            else if (key.Length > 16 && key.Length < 24)
            {
                Array.Resize(ref key, 24); // Redimensionar a 24 bytes
            }
            else if (key.Length > 24 && key.Length < 32)
            {
                Array.Resize(ref key, 32); // Redimensionar a 32 bytes
            }
            else if (key.Length > 32)
            {
                Array.Resize(ref key, 32); // Recortar si es mayor a 32 bytes
            }

            // Convertir el texto encriptado de base64 a un arreglo de bytes
            byte[] buffer = Convert.FromBase64String(text);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream(buffer))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
        #endregion
        #region Bloquear Uusario
        public void BlockUser(string correo)
        {
            // Llamar a la DAL para bloquear al usuario
            SeguridadSistemaDAL.BloquearUsuario(correo);

            // Calcular el Dígito Verificador después del cambio
            CalcularDigitVerif();
        }
        #endregion
        #region Hashing
        public string Hashing(string rawData)
        {
            // Crear un objeto SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Convertir el texto en un arreglo de bytes y calcular el hash
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convertir el arreglo de bytes en una cadena hexadecimal
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        #endregion
        #region CalcularDigitosGlobal
        public void CalcularDigitVerif()
        {
            // Lista de tablas y sus respectivas columnas de clave primaria
            var tablasConPK = new Dictionary<string, string>
    {
        { "Evaluacion", "idEvaluacion" },
        { "Profesor", "idProfesor" },
        { "Coordinador", "idCoordinador" },
        { "Estudiante", "idEstudiante" },
        { "PatenteEstudiante", "idPatenteEstudiante" },
        { "PatenteProfesor", "idPatenteProfesor" },
        { "PatenteCoordinador", "idPatenteCoordinador" },
        { "FamiliaEstudiante", "idFamiliaEstudiante" },
        { "FamiliaProfesor", "idFamiliaProfesor" },
        { "FamiliaCoordinador", "idFamiliaCoordinador" },
        { "PatenteFamilia", "idPatenteFamilia" },
        { "Bitacora", "idBitacora" },
        { "Patente", "idPatente" },
        { "Familia", "idFamilia" },
                        { "PatenteAdministrador", "idPatenteAdministrador" },
                                { "Administrador", "idAdministrador" },


    };

            // Itera sobre cada tabla y calcula los dígitos verificadores utilizando el método de la DAL
            foreach (var tabla in tablasConPK)
            {
                // Llama al método de cálculo de DVH y DVV de SeguridadSistemaDAL para cada tabla
                SeguridadSistemaDAL.CalcularDigitVerif(tabla.Key, tabla.Value);
            }



        }

        #endregion
        #region Verificar Integridad
        public bool VerificarIntegridad()
        {
            return SeguridadSistemaDAL.VerificarIntegridad();
        }

        public void RepararIntegridad()
        {
            SeguridadSistemaDAL.RepararDigitVerif();
        }

        public void Backup(string path)
        {
            SeguridadSistemaDAL.Backup(@path);
        }
        #endregion

        public void Restore(string path)
        {
            SeguridadSistemaDAL.Restore(@path);
        }

    }

}
