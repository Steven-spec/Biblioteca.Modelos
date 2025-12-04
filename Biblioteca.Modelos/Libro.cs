using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Modelos
{
    public class Libro
    {
        [Key] public int Id { get; set; }
        public string ISBN { get; set; }
        public string Titulo { get; set; }
        public int AñoPublicacion { get; set; }
        public int NumeroPaginas { get; set; }
        public string Idioma { get; set; }

        //FK
        public int AutorId { get; set; }
        public int EditorialId { get; set; }

        //Navegacion
        public Autor? Autor { get; set; }
        public Editorial? Editorial { get; set; }
    }
}