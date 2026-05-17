using System.ComponentModel.DataAnnotations;

namespace WebAPIParameterBindingDemo.DTOs
{
    public class UpdateSlotQuantity
    {
        [Range(0, 1000, ErrorMessage = "Slot quantity must be between 0 and 1000.")]
        public int NewQuantity { get; set; }
    }
}
