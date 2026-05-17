namespace HomeEase_Booking_Services__MVC.Models
{
    public class ServiceModel
    {
        public int ServiceId { get; set; } //PK
        public int CategoryId { get; set; } // FK
        public string ServiceName { get; set; }
        public string Description { get; set; } 
        public decimal Price { get; set; }
        public string Image { get; set; }

        //Navigation for category
        public virtual CategoryModel CategoriesTable { get; set; }
    }
}
