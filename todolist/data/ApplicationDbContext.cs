using Microsoft.EntityFrameworkCore;
using todolist.Models;

namespace todolist.data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<ListItem> ListItems { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring (optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-IRRUHA5;Initial Catalog=todolist;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }
    }
}
