using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NorthBliss.API.Models;

namespace NorthBliss.API.Data
{
    public class IdentityOnlyContext : IdentityDbContext<User>
    {
        public IdentityOnlyContext(DbContextOptions<IdentityOnlyContext> options)
            : base(options)
        {
        }
    }
}
