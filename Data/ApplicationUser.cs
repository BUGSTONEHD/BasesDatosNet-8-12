using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;

namespace BasesDatosNet.Data
{
    public class ApplicationUser : IdentityUser
    {
        // Aquí podrán agregar campos extra en el futuro, por ejemplo:
        // public int? StatusId { get; set; }
    }
}
