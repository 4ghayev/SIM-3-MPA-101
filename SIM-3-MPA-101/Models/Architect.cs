namespace SIM_3_MPA_101.Models
{
    public class Architect
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int PositionId { get; set; }
        public Position? Position { get; set; }
    }
}
