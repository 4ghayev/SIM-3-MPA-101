using System.ComponentModel.DataAnnotations;

namespace SIM_3_MPA_101.ViewModels.PositionViewModels
{
    public class PositionCreateVM
    {
        
        [Required, MaxLength(128), MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}
