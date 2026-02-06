using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class ManejadorLenguaje:ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        private string _language;

        public string Language
        {
            get { return _language; }
            set
            {
                _language = value;
                Notify(); // Notificar a todos los observadores cuando cambie el idioma
            }
        }

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in observers)
            {
                observer.UpdateLanguage(_language);
            }
        }


            // Diccionario para almacenar los mensajes en varios idiomas
            private Dictionary<string, string> _mensajesEs = new Dictionary<string, string>
    {
        {"inicioSesionExitoso", "Inicio de sesión exitoso."},
        {"contraseñaIncorrecta", "Contraseña incorrecta. Por favor, intenta nuevamente."},
        {"usuarioNoEncontrado", "Usuario no encontrado. Verifique su correo."},
        {"cuentaBloqueada", "La cuenta está bloqueada. Contacte con el administrador para desbloquearla."},
        {"cuentaBloqueadaIntentos", "Has alcanzado el límite de intentos. Tu cuenta ha sido bloqueada."},
        {"estudiante", "Estudiante"},
        {"profesor", "Profe"},
        {"coordinador", "Coordinador"},
        {"administrador", "Administrador"}
    };

            private Dictionary<string, string> _mensajesEn = new Dictionary<string, string>
    {
        {"inicioSesionExitoso", "Login successful."},
        {"contraseñaIncorrecta", "Incorrect password. Please try again."},
        {"usuarioNoEncontrado", "User not found. Please verify your email."},
        {"cuentaBloqueada", "The account is locked. Please contact the administrator to unlock it."},
        {"cuentaBloqueadaIntentos", "You have reached the limit of attempts. Your account has been locked."},
        {"estudiante", "Student"},
        {"profesor", "Teacher"},
        {"coordinador", "Coordinator"},
        {"administrador", "Administrator"}
    };

        

            public string GetMensaje(string clave)
            {
                if (Language == "es")
                {
                    return _mensajesEs.ContainsKey(clave) ? _mensajesEs[clave] : string.Empty;
                }
                else if (Language == "en")
                {
                    return _mensajesEn.ContainsKey(clave) ? _mensajesEn[clave] : string.Empty;
                }

                return string.Empty;
            }
        }

    }

