using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class Kategoria
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string Nazwa { get; set; } = "";

        [MaxLength(200)]
        public string? Opis { get; set; }

        public ICollection<Zadanie> Zadania { get; set; } = new List<Zadanie>();
    }
}
