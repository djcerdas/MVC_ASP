using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Universidad.Models
{
    /// <summary>
    /// DbContext (Entity Framework 6).
    /// 
    /// Nota:
    /// - Aquí se definen las tablas (DbSet) que EF creará/actualizará en la BD.
    /// - También centralizamos métodos CRUD básicos para mantener la lógica de acceso a datos
    ///   fuera de los Controllers (manteniendo el patrón MVC más limpio).
    /// </summary>
    public class Service : DbContext
    {
        // Tablas (DbSet) => EF las mapea a tablas en SQL Server
        public DbSet<Curso> cursos { get; set; }
        public DbSet<Profesor> profesores { get; set; }
        public DbSet<Usuario> usuarios { get; set; }

        /// <summary>
        /// Constructor: Usa el nombre "Universidad" como cadena de conexión (o nombre de BD).
        /// Si existiera un connection string llamado "Universidad" en la configuración, EF lo tomará.
        /// </summary>
        public Service() : base("Universidad") { }

        // ==========================
        // CRUD de Curso
        // ==========================

        public void agregarCurso(Curso curso)
        {
            cursos.Add(curso);
            SaveChanges();
        }

        public List<Curso> mostrarCurso()
        {
            return cursos.ToList();
        }

        public Curso buscarCurso(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso != null)
                return curso;
            else throw new Exception("No hay curso con ese id");
        }

        public void actualizarCurso(Curso cursito)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == cursito.Id);
            if (curso != null)
            {
                curso.Nombre = cursito.Nombre;
                curso.Profesor = cursito.Profesor;
                curso.Laboratorio = cursito.Laboratorio;
                curso.CantidadEstudiantes = cursito.CantidadEstudiantes;
                SaveChanges();
            }
            else throw new Exception("No se pudo actualizar lel curso");
        }

        public void eliminarCurso(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso != null)
            {
                cursos.Remove(curso);
                SaveChanges();
                return;
            }
            else throw new Exception("No se eliminó el curso");
        }

        // ==========================
        // CRUD de Profesor
        // ==========================

        public void agregarProfesor(Profesor profesor)
        {
            profesores.Add(profesor);
            SaveChanges();
        }

        public List<Profesor> mostrarProfesor()
        {
            return profesores.ToList();
        }

        public Profesor buscarProfesor(int id)
        {
            var profe = profesores.FirstOrDefault(p => p.Id == id);
            if (profe != null)
                return profe;
            else throw new Exception("No hay profesor con ese id");
        }

        public void actualizarProfesor(Profesor profeNuevo)
        {
            var profe = profesores.FirstOrDefault(p => p.Id == profeNuevo.Id);
            if (profe != null)
            {
                profe.Nombre = profeNuevo.Nombre;
                profe.FechaIngreso = profeNuevo.FechaIngreso;
                profe.Correo = profeNuevo.Correo;
                profe.Telefono = profeNuevo.Telefono;
                profe.Facultad = profeNuevo.Facultad;
                SaveChanges();
            }
            else throw new Exception("No se pudo actualizar el profesor");
        }

        public void eliminarProfesor(int id)
        {
            var profe = profesores.FirstOrDefault(p => p.Id == id);
            if (profe != null)
            {
                profesores.Remove(profe);
                SaveChanges();
                return;
            }
            else throw new Exception("No se eliminó el profesor");
        }

        // ==========================
        // CRUD de Usuario
        // ==========================

        public void agregarUsuario(Usuario usuario)
        {
            usuarios.Add(usuario);
            SaveChanges();
        }

        public List<Usuario> mostrarUsuario()
        {
            return usuarios.ToList();
        }

        public Usuario buscarUsuario(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
                return usuario;
            else throw new Exception("No hay usuario con ese id");
        }

        public void actualizarUsuario(Usuario usuarioNuevo)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == usuarioNuevo.Id);
            if (usuario != null)
            {
                usuario.Nombre = usuarioNuevo.Nombre;
                usuario.Perfil = usuarioNuevo.Perfil;
                usuario.Username = usuarioNuevo.Username;
                usuario.Password = usuarioNuevo.Password;
                SaveChanges();
            }
            else throw new Exception("No se pudo actualizar el usuario");
        }

        public void eliminarUsuario(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
            {
                usuarios.Remove(usuario);
                SaveChanges();
                return;
            }
            else throw new Exception("No se eliminó el usuario");
        }
    }
}
