namespace SIM_3_MPA_101.Models
{
    public class Position
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Architect>? Architects { get; set; }
    }
}
