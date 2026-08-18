namespace Games
{
    public class Publisher
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public int FoundationYear { get; set; }
        public string? TheFamousGame { get; set; }
        public List<Game> Games { get; set; } = [];
    }
}
