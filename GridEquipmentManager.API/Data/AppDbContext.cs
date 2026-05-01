using GridEquipmentManager.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GridEquipmentManager.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        
        public DbSet<Equipment> Equipments { get; set; }
    }
}
