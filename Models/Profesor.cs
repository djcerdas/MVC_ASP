using System;
using System.ComponentModel.DataAnnotations;

namespace Universidad.Models
{
    /// <summary>
    /// Modelo (Entidad) Profesor.
    /// Esta clase representa la tabla Profesores en la base de datos (Code First).
    /// </summary>
    public class Profesor
    {
        // Atributos privados (mismo estilo que Curso)
        private int _id;
        private string _nombre;
        private DateTime _fechaIngreso;
        private string _correo;
        private string _telefono;
        private string _facultad;

        // Constructor sin parámetros (necesario para MVC/Entity)
        public Profesor()
        {
            _id = 0;
            _nombre = "";
            _fechaIngreso = DateTime.Today;
            _correo = "";
            _telefono = "";
            _facultad = "";
        }

        // Constructor con parámetros 
        public Profesor(int id, string nombre, DateTime fechaIngreso, string correo, string telefono, string facultad)
        {
            _id = id;
            _nombre = nombre;
            _fechaIngreso = fechaIngreso;
            _correo = correo;
            _telefono = telefono;
            _facultad = facultad;
        }

        // Propiedades públicas (Getters/Setters) 

        [Required]
        public int Id { get => _id; set => _id = value; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso
        {
            get { return _fechaIngreso; }
            set { _fechaIngreso = value; }
        }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        [StringLength(150, ErrorMessage = "El correo no puede superar 150 caracteres.")]
        public string Correo
        {
            get { return _correo; }
            set { _correo = value; }
        }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
        public string Telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        [Required(ErrorMessage = "La facultad es obligatoria.")]
        [StringLength(100, ErrorMessage = "La facultad no puede superar 100 caracteres.")]
        public string Facultad
        {
            get { return _facultad; }
            set { _facultad = value; }
        }
    }
}