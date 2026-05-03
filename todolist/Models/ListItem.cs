
namespace todolist.Models
{
    public class ListItem
    {
        public int Id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string? fileName { get; set; }
        public DateTime deadline { get; set; }

        
    }
}
