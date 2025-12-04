using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Modelos
{
    public class Autor
    {
        [Key] public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Nacionalidad { get; set; }
        public int AñoNacimiento { get; set; }

        //Navegacion
        public List<Libro>? Libros { get; set; }
    }
}