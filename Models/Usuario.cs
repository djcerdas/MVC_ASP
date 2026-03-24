using System.ComponentModel.DataAnnotations;

namespace Universidad.Models
{
    public class Usuario
    {
        private int _id;
        private string _nombre;
        private string _perfil;
        private string _username;
        private string _password;

        public Usuario()
        {
            _id = 0;
            _nombre = "";
            _perfil = "";
            _username = "";
            _password = "";
        }

        public Usuario(int id, string nombre, string perfil, string username, string password)
        {
            _id = id;
            _nombre = nombre;
            _perfil = perfil;
            _username = username;
            _password = password;
        }

        [Required]
        public int Id { get => _id; set => _id = value; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        [Required(ErrorMessage = "El perfil es obligatorio.")]
        [StringLength(50, ErrorMessage = "El perfil no puede superar 50 caracteres.")]
        public string Perfil
        {
            get { return _perfil; }
            set { _perfil = value; }
        }

        [Required(ErrorMessage = "El username es obligatorio.")]
        [StringLength(80, ErrorMessage = "El username no puede superar 80 caracteres.")]
        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        [Required(ErrorMessage = "El password es obligatorio.")]
        [StringLength(64, ErrorMessage = "El password no puede superar 64 caracteres.")]
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }
    }
}
