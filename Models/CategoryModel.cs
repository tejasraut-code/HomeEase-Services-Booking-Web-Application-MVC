using HomeEase_Booking_Services__MVC.AppDbContext;

namespace HomeEase_Booking_Services__MVC.Models
{
    public class CategoryModel
    {
        public int CategoryId { get; set; }  //PK
        public string CategoryName { get; set; }
        public string Image { get; set; }
    }
}
