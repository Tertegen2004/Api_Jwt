using Api_withpart.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api_withpart.Data
{
    public class AppDbcontext:IdentityDbContext<AppUser>
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options):base(options)
        {
            
        }


    }
}
