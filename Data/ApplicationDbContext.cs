using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BasesDatosNet.Models;

namespace BasesDatosNet.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base (options)  // Este constructor EXISTE en IdentityDbContext<TUser>
        {
        }
    }
}
