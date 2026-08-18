namespace Games
{
    public class Game
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? Mode { get; set; }
        public string? Feedbacks { get; set; }
        public string? ProgramLanguage { get; set; }
        public List<Genre> Genres { get; set; } = [];
        public int? PublisherId { get; set; }
        public Publisher? Publisher { get; set; }
    }
}
