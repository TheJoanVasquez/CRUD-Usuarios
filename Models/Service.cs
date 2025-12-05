using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace GestionUsuarios.Models
{
    public class Service : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }

        public Service() : base("Usuarios")
        {
            Usuarios = this.Set<Usuario>();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasKey(p => p.Usuarios1);
            base.OnModelCreating(modelBuilder);
        }

        public void AgregarUsuario(Usuario usuario)
        {
            this.Usuarios.Add(usuario);
            this.SaveChanges();
        }

        public List<Usuario> MostrarUsuarios()
        {
            return this.Usuarios.ToList();
        }

        public Usuario BuscarUsuario(int id)


        {
            var usuarios = this.Usuarios.FirstOrDefault(x => x.Usuarios1 == id);
            if(usuarios != null)
            {
                return usuarios;
            }
            else
            {
                throw new KeyNotFoundException("Usuario no encontrado");
            }
        }

        public void EliminarUsuario(int id)
        {
            var entidad = this.BuscarUsuario(id);

            if (entidad != null)
            {
                this.Usuarios.Remove(entidad);
                this.SaveChanges();
            }
        }

        public void ActualizarUsuario(Usuario usuario)
        {
            var anterior = this.BuscarUsuario(usuario.Usuarios1);

            if (anterior != null)
            {
                anterior.Cedula1 = usuario.Cedula1;
                anterior.Nombre1 = usuario.Nombre1;
                anterior.Correo1 = usuario.Correo1;
                anterior.Perfil1 = usuario.Perfil1;
                anterior.Contrasena1 = usuario.Contrasena1;

                this.SaveChanges();
            }
        }
        // Búsqueda por criterio de perfil
        
        public List<Usuario> FiltrarPorPerfil(string perfil)
        {
            return Usuarios
                .Where(u => u.Perfil1 == perfil)
                .ToList();
        }

        // Búsqueda por criterio de similitud de usuario (por nombre)
        public List<Usuario> FiltrarPorSimilitudUsuario(string texto)
        {
            return Usuarios
                .Where(u => u.Nombre1.Contains(texto))
                .ToList();
        }
    }
}
