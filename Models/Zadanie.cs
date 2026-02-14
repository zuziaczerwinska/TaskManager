using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public enum StatusZadania
    {
        DoZrobienia = 0,
        WTrakcie = 1,
        Zakonczone = 2
    }

    public class Zadanie
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Tytul { get; set; } = "";

        [MaxLength(2000)]
        public string? Opis { get; set; }

        public StatusZadania Status { get; set; } = StatusZadania.DoZrobienia;

        public DateTime DataUtworzenia { get; set; } = DateTime.UtcNow;
        public DateTime? TerminWykonania { get; set; }

        public bool CzyWykonane { get; set; } = false;
        public DateTime? DataWykonania { get; set; }

        
        [Required]
        public string UzytkownikId { get; set; } = "";
        public Uzytkownik Uzytkownik { get; set; } = null!;

       
        public int? KategoriaId { get; set; }
        public Kategoria? Kategoria { get; set; }
    }
}
