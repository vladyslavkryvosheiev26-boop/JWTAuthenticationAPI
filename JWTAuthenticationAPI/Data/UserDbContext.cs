
using JWTAuthenticationAPI.Entity;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthenticationAPI.Data {
    public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options) {

        public DbSet<User> Users { get; set; }

    }
}
