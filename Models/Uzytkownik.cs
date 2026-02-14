using Microsoft.AspNetCore.Identity;

namespace TaskManager.Models
{
    public class Uzytkownik : IdentityUser
    {
        public bool CzyZablokowany { get; set; } = false;
    }
}
