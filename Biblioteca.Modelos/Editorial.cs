using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Modelos
{
    public class Editorial
    {
        [Key] public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string Pais { get; set; }
        public string Ciudad { get; set; }

        //Navegacion
        public List<Libro>? Libros { get; set; }
    }
}