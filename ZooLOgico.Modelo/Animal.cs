using System.ComponentModel.DataAnnotations;

namespace ZooLOgico.Modelo
{
    public class Animal
    {
        [Key]
        public int Id { get; set; }
        public string Nombres { get; set; }
        public int Edad { get; set; }
        public string Genero { get; set; }

        // FK
        public int EspecieId { get; set; }
        public int RazaId { get; set; }

        // Navegacion
        public Especie? Especie { get; set; }
        public Raza? Raza { get; set; }
    }


}

