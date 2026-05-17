using Microsoft.EntityFrameworkCore;
using HomeEase_Booking_Services__MVC.Models;

namespace HomeEase_Booking_Services__MVC.AppDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<CategoryModel> CategoriesTable { get; set; }
        public DbSet<ServiceModel> ServicesTable { get; set; }
    }
}
