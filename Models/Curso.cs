using System.ComponentModel.DataAnnotations;

namespace Universidad.Models
{
    public class Curso
    {
        // Atributos privados
        private int _id;
        private string _nombre;
        private string _profesor;
        private int _cantidadEstudiantes;
        private bool _laboratorio;

        // Constructor sin parámetros
        public Curso()
        {
            _id = 0;
            _nombre = "";
            _profesor ="";
            _cantidadEstudiantes = 0;
            _laboratorio = false;
        }

        // Constructor con parámetros
        public Curso(int id, string nombre, string profesor, int cantidadEstudiantes, bool laboratorio)
        {
            _id = id;
            _nombre = nombre;
            _profesor = profesor;
            _cantidadEstudiantes = cantidadEstudiantes;
            _laboratorio = laboratorio;
        }

        // Propiedades públicas (Getters y Setters)

        [Required]
        public int Id { get => _id;set => _id = value; }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public string Profesor
        {
            get { return _profesor; }
            set { _profesor = value; }
        }

        public int CantidadEstudiantes
        {
            get { return _cantidadEstudiantes; }
            set { _cantidadEstudiantes = value; }
        }

        public bool Laboratorio
        {
            get { return _laboratorio; }
            set { _laboratorio = value; }
        }
    }
}
