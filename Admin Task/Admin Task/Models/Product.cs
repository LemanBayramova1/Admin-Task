using System.ComponentModel.DataAnnotations;
using Admin_Task.Models.Base;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Task.Models
{
    public class Product : BaseEntity
    {
        [Required(ErrorMessage = "Başlıq mütləq daxil edilməlidir")]
        [
            StringLength(50, ErrorMessage = "Başlıq 50 simvoldan çox ola bilməz"),
            MinLength(3, ErrorMessage = "Başlıq ən azı 3 simvol olmalıdır")
        ]
        public string Title { get; set; }

        //ImageUrl Validation   
        [Required(ErrorMessage = "Şəkil linki mütləq daxil edilməlidir")]
        public string ImageUrl { get; set; }

        //Category Validation
        [Required(ErrorMessage = "Kateqoriya mütləq daxil edilməlidir")]
        [
            StringLength(20, ErrorMessage = "Kateqoriya 20 simvoldan çox ola bilməz"),
            MinLength(3, ErrorMessage = "Kateqoriya ən azı 3 simvol olmalıdır")
        ]
        public string Category { get; set; }
    }
}
