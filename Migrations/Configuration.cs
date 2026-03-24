namespace Universidad.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using Universidad.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<Universidad.Models.Service>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
        }

        protected override void Seed(Universidad.Models.Service context)
        {
            context.cursos.AddOrUpdate(
                c => c.Id,
                new Curso { Id = 1, Nombre = "Matemática", Profesor = "Ana Gómez", CantidadEstudiantes = 25, Laboratorio = false },
                new Curso { Id = 2, Nombre = "Programación", Profesor = "Luis Rojas", CantidadEstudiantes = 18, Laboratorio = true },
                new Curso { Id = 3, Nombre = "Bases de Datos", Profesor = "María Pérez", CantidadEstudiantes = 22, Laboratorio = true }
            );

            context.profesores.AddOrUpdate(
                p => p.Id,
                new Profesor { Id = 1, Nombre = "Ana Gómez", FechaIngreso = new DateTime(2024, 1, 15), Correo = "ana.gomez@universidad.com", Telefono = "8888-1111", Facultad = "Letras" },
                new Profesor { Id = 2, Nombre = "Luis Rojas", FechaIngreso = new DateTime(2023, 8, 10), Correo = "luis.rojas@universidad.com", Telefono = "8888-2222", Facultad = "Ciencias Exactas" },
                new Profesor { Id = 3, Nombre = "María Pérez", FechaIngreso = new DateTime(2022, 5, 20), Correo = "maria.perez@universidad.com", Telefono = "8888-3333", Facultad = "Salud" }
            );

            context.usuarios.AddOrUpdate(
                u => u.Id,
                new Usuario { Id = 1, Nombre = "Administrador General", Perfil = "Administrador", Username = "admin", Password = SecurityHelper.HashPassword("Admin123*") },
                new Usuario { Id = 2, Nombre = "Plataforma Principal", Perfil = "Plataforma", Username = "plataforma", Password = SecurityHelper.HashPassword("Plataforma123*") },
                new Usuario { Id = 3, Nombre = "Docente Demo", Perfil = "Docente", Username = "docente", Password = SecurityHelper.HashPassword("Docente123*") }
            );
        }
    }
}
