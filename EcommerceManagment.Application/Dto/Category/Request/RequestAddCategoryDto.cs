
using System.ComponentModel.DataAnnotations;

namespace EcommerceManagment.Application.Dto.Category.Request
{
    public class RequestAddCategoryDto
    {
        [Required]
        public string Name { get; set; }
    }
}
