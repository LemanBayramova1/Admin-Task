using Admin_Task.Models.Base;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Task.Models
{
    public class Product : BaseEntity
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }

    }
}
