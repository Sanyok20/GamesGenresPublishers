namespace Games
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();

            context.Database.EnsureCreated();

            var gameService = new GameService(context);

            var newGame = new Game
            {
                Name = "Hollow Knight",
                ReleaseDate = new DateTime(2017, 2, 24),
                Mode = "Single-player",
                Feedbacks = "Overwhelmingly Positive",
                ProgramLanguage = "C#"
            };

            gameService.CreateGame(newGame);
            Console.WriteLine("Game was successfully added!");

            var allGames = gameService.ReadGame();

            gameService.PrintGamesByGenre("RPG");

            gameService.PrintGenresByGame("Cyberpunk 2077");

            gameService.PrintGamesByPublisher("CD Projekt Red");
        }
    }
}
