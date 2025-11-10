using System.ComponentModel.DataAnnotations;
using ControllerActionAndValidation.Attributes;

namespace ControllerActionAndValidation.Models
{
    public class BookViewModel
    {
        [Required(ErrorMessage = "Id is Required")]
        public int Id { get; set; }
        [Required(ErrorMessage ="Title is Required")]
        [StringLength(maximumLength:100)]
        public string? Title { get; set; }
        [Required(ErrorMessage ="Title is Required")]
        [StringLength(maximumLength:50)]
        public string? Author { get; set; }
        [Required(ErrorMessage ="Price is Required")]
        [DecimalRange(0, 10000, ErrorMessage = "Price must be between 0 and 10000")]
        public decimal Price { get; set; }
    }
}
