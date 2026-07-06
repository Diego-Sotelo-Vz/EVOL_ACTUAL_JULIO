// ============================================================
// PRINCIPIO: D — Inversión de Dependencias (DIP)
// ARCHIVO:   DIP_Autenticacion.cs
//
// PROBLEMA ORIGINAL (Forms1.cs — btnIngreso_Click):
//
//   private void btnIngreso_Click(object sender, EventArgs e)
//   {
//       if (usuarioIngresado == "administrador@" && contraseñaIngresada == "123")
//       { ... }
//       else if (usuarioIngresado == "cajero@" && contraseñaIngresada == "321")
//       { ... }
//   }
//
//   Problemas:
//     1. Las credenciales están hardcodeadas DENTRO del formulario (UI).
//     2. Forms1 (alto nivel) depende directamente de datos concretos
//        (bajo nivel). Si cambias la contraseña, tienes que entrar al código.
//     3. Es imposible cambiar a autenticación por base de datos sin
//        reescribir el formulario.
//     4. No se puede testear sin abrir la ventana.
//
// SOLUCIÓN:
//   - Crear la interfaz IServicioAutenticacion (abstracción).
//   - Forms1 depende de la interfaz, no de una implementación concreta.
//   - La implementación concreta (AutenticacionLocal) se inyecta
//     desde afuera (por constructor).
//   - Mañana puedes crear AutenticacionBaseDatos sin tocar Forms1.
// ============================================================

using System.Collections.Generic;

namespace Proyecto_EDD.SOLID
{
    // ── ENUMERADO DE ROLES ────────────────────────────────────────────
    public enum RolUsuario
    {
        Ninguno,
        Cajero,
        Administrador
    }

    // ── RESULTADO DE AUTENTICACIÓN ────────────────────────────────────
    // Objeto que devuelve el resultado del login con toda la info necesaria.
    public class ResultadoLogin
    {
        public bool Exitoso { get; set; }
        public RolUsuario Rol { get; set; }
        public string Mensaje { get; set; }
    }

    // ── INTERFAZ (la abstracción de la que depende Forms1) ────────────
    // Forms1 solo conoce esta interfaz. No sabe si los datos vienen
    // de un archivo, base de datos o servicio web.
    public interface IServicioAutenticacion
    {
        ResultadoLogin Autenticar(string usuario, string contrasena);
    }

    // ── NUEVA INTERFAZ DE GESTIÓN DE USUARIOS ─────────────────────────
    public interface IGestionUsuarios
    {
        Dictionary<string, (string contrasena, RolUsuario rol)> ObtenerListaUsuarios();
        void GuardarUsuario(string usuario, string contrasena, RolUsuario rol);
    }

    // ── IMPLEMENTACIÓN LOCAL (con datos en memoria) ───────────────────
    // Esta es la versión actual del proyecto: credenciales en código.
    // Pero ahora están AISLADAS en su propia clase, no mezcladas con la UI.
    // ── IMPLEMENTACIÓN LOCAL ──────────────────────────────────────────
    public class AutenticacionLocal : IServicioAutenticacion, IGestionUsuarios
    {
        // Ahora es static para que se comparta entre instancias
        private static Dictionary<string, (string contrasena, RolUsuario rol)> _usuarios
            = new Dictionary<string, (string, RolUsuario)>
        {
            { "administrador@", ("123", RolUsuario.Administrador) },
            { "cajero@",        ("321", RolUsuario.Cajero)        }
        };

        public ResultadoLogin Autenticar(string usuario, string contrasena)
        {
            if (_usuarios.ContainsKey(usuario))
            {
                var datos = _usuarios[usuario];
                if (datos.contrasena == contrasena)
                {
                    return new ResultadoLogin
                    {
                        Exitoso = true,
                        Rol = datos.rol,
                        Mensaje = "Bienvenido al Sistema - " + datos.rol.ToString()
                    };
                }
            }
            return new ResultadoLogin
            {
                Exitoso = false,
                Rol = RolUsuario.Ninguno,
                Mensaje = "Credenciales inválidas. Intente nuevamente."
            };
        }
        // ── MÉTODOS DE GESTIÓN DE USUARIOS ────────────────────────────
        public Dictionary<string, (string contrasena, RolUsuario rol)> ObtenerListaUsuarios()
        {
            return _usuarios;
        }

        public void GuardarUsuario(string usuario, string contrasena, RolUsuario rol)
        {
            if (_usuarios.ContainsKey(usuario))
            {
                _usuarios[usuario] = (contrasena, rol); // Actualiza si existe
            }
            else
            {
                _usuarios.Add(usuario, (contrasena, rol)); // Crea nuevo
            }
        }
    }
}

        // ── EXTENSIÓN SIN MODIFICAR NADA ─────────────────────────────────
        // Si mañana necesitas autenticación por base de datos,
        // solo creas esta clase. Forms1 no se toca.
        //
        // public class AutenticacionBaseDatos : IServicioAutenticacion
        // {
        //     private readonly string _connectionString;
        //
        //     public AutenticacionBaseDatos(string connectionString)
        //     {
        //         _connectionString = connectionString;
        //     }
        //
        //     public ResultadoLogin Autenticar(string usuario, string contrasena)
        //     {
        //         // Consulta a SQL Server, MySQL, etc.
        //         // Forms1 nunca sabrá que cambió la fuente de datos.
        //     }
        // }
    

