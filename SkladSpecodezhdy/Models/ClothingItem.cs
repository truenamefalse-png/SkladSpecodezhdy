namespace SkladSpecodezhdy.Models
{
    public class ClothingItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }
        public int Norm { get; set; } // норма выдачи (месяцев)
    }
}