using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionUsuarios.Models
{
    public class Usuario
    {

        private int ID;
        private int Cedula;
        private string Nombre;
        private string Correo;
        private string Perfil;
        private int Usuarios;
        private string Contrasena;


        public Usuario(int id, int cedula, string nombre, string correo, string perfil, int usuarios, string contrasena)
        {
            ID = id;
            Cedula = cedula;
            Nombre = nombre;
            Correo = correo;
            Perfil = perfil;
            Usuarios = usuarios;
            Contrasena = contrasena;
        }

        public Usuario()
        {
            this.ID = 0;
            this.Cedula = 0;
            this.Nombre = string.Empty;
            this.Correo = string.Empty;
            this.Perfil = string.Empty;
            this.Usuarios = 0;
            this.Contrasena = "";

        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID1
        {
            get { return ID; }
            set { ID = value; }
        }
        public int Cedula1
        {
            get { return Cedula; }
            set { Cedula = value; }
        }
        public string Nombre1
        {
            get { return Nombre; }
            set { Nombre = value; }
        }
        public string Correo1
        {
            get { return Correo; }
            set { Correo = value; }
        }
        public string Perfil1
        {
            get { return Perfil; }
            set { Perfil = value; }
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Usuarios1
        {
            get { return Usuarios; }
            set { Usuarios = value; }
        }
        public string Contrasena1
        {
            get { return Contrasena; }
            set { Contrasena = value; }
        }

    }
}
