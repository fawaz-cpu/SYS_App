using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SYS_App_BL.ViewModel;
using SYS_App_CS.Entity;

namespace SYS_App_BL.Data
{
    public class Sys_AppDbContext : IdentityDbContext<AppUsers>
    {
        public Sys_AppDbContext(DbContextOptions<Sys_AppDbContext> options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityUser>().ToTable("Users,Identity");
            builder.Entity<IdentityRole>().ToTable("Roles,Identity");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles,Identity");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaim,Identity");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogin,Identity");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaime,Identity");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserToken,Identity");
        }

        public DbSet<Sys_Services> Services { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
    }
}
