using System.ComponentModel.DataAnnotations;

namespace SIM_3_MPA_101.ViewModels.PositionViewModels
{
    public class PositionUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(128), MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}
