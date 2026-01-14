using System.ComponentModel.DataAnnotations;

namespace SIM_3_MPA_101.ViewModels
{
    public class ArchitectCreateVM
    {
        [Required, MaxLength(256), MinLength(3)]
        public string FullName { get; set; } = string.Empty;
        [Required, MaxLength(512), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string ImagePath { get; set; } = string.Empty;
        [Required]
        public int PositionId { get; set; }
    }
}
