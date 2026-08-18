using Microsoft.EntityFrameworkCore;

namespace Games
{
    public class GameService
    {
        private readonly AppDbContext _context;
        public GameService(AppDbContext context)
        {
            _context = context;
        }

        public void CreateGame(Game game)
        {
            _context.Games.Add(game);
            _context.SaveChanges();
        }

        public List<Game> ReadGame()
        {
            return _context.Games.ToList();
        }

        public void UpdateGame(Game game)
        {
            _context.Games.Update(game);
            _context.SaveChanges();
        }

        public void DeleteGame(Game game)
        {
            _context.Games.Remove(game);
            _context.SaveChanges();
        }

        public void CreateGenre(Genre genre)
        {
            _context.Genres.Add(genre);
            _context.SaveChanges();
        }

        public List<Genre> ReadGenre()
        {
            return _context.Genres.ToList();
        }

        public void UpdateGenre(Genre genre)
        {
            _context.Genres.Update(genre);
            _context.SaveChanges();
        }

        public void DeleteGenre(Genre genre)
        {
            _context.Genres.Remove(genre);
            _context.SaveChanges();
        }

        public void CreatePublisher(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
            _context.SaveChanges();
        }

        public List<Publisher> ReadPublisher()
        {
            return _context.Publishers.ToList();
        }

        public void UpdatePublisher(Publisher publisher)
        {
            _context.Publishers.Update(publisher);
            _context.SaveChanges();
        }

        public void DeletePublisher(Publisher publisher)
        {
            _context.Publishers.Remove(publisher);
            _context.SaveChanges();
        }

        public List<Game> GetGamesWithGenres()
        {
            return _context.Games
                .Include(g => g.Genres)
                .ToList();
        }

        public void PrintGamesByGenre(string genreName)
        {
            var genre = _context.Genres
                .Include(g => g.Games)
                .FirstOrDefault(g => g.Name == genreName);

            if (genre == null)
            {
                Console.WriteLine($"Genre {genreName} not found");
                return;
            }

            Console.WriteLine($"Games in {genreName} genre : ");
            foreach(var game in genre.Games)
            {
                Console.WriteLine(game.Name);
            }

        }

        public void PrintGenresByGame(string gameName)
        {
            var game = _context.Games
                .Include(g => g.Genres)
                .FirstOrDefault(g => g.Name == gameName);

            if (game == null)
            {
                Console.WriteLine($"Game {gameName} not found");
                return;
            }

            Console.WriteLine($"Game {gameName} genres : ");
            foreach (var genre in game.Genres)
            {
                Console.WriteLine(genre.Name);
            }
        }

        public void PrintGamesByPublisher(string publisherName)
        {
            var publisher = _context.Publishers
                .FirstOrDefault(p => p.Name  == publisherName);

            if (publisher == null)
            {
                Console.WriteLine($"Publisher {publisherName} not found");
                return;
            }

            _context.Entry(publisher).
                Collection(p => p.Games)
                .Load();

            Console.WriteLine($"Games from publisher {publisherName} : ");
            foreach(var game in publisher.Games)
            {
                Console.WriteLine(game.Name);
            }
        }
    }
}
