using System.Text.Json;

namespace Games
{
    public static class Seeder
    {
        public static void Seed(AppDbContext context)
        {
            string dirPath = Path.Combine(Directory.GetCurrentDirectory(), "jsonData");

            if (!context.Games.Any())
            {
                var jsonPath = Path.Combine(dirPath, "games.json");
                string jsonText = File.ReadAllText(jsonPath);
                var games = JsonSerializer.Deserialize<List<Game>>(jsonText);
                if (games != null)
                {
                    context.Games.AddRange(games);
                    context.SaveChanges();
                }
            }

            if (!context.Genres.Any())
            {
                var jsonPath = Path.Combine(dirPath, "genres.json");
                string jsonText = File.ReadAllText(jsonPath);
                var genres = JsonSerializer.Deserialize<List<Genre>>(jsonText);
                if (genres != null)
                {
                    context.Genres.AddRange(genres);
                    context.SaveChanges();
                }
            }

            if (!context.Publishers.Any())
            {
                var jsonPath = Path.Combine(dirPath, "publishers.json");
                string jsonText = File.ReadAllText(jsonPath);
                var publishers = JsonSerializer.Deserialize<List<Publisher>>(jsonText);
                if (publishers != null)
                {
                    context.Publishers.AddRange(publishers);
                    context.SaveChanges();
                }
            }
        }
    }
}
