using LibraryManager.Application.Abstractions;
using LibraryManager.Domain.Common;
using LibraryManager.Domain.Entities;

namespace LibraryManager.Infrastructure.Repositories
{
    public class ItemRepository : ILibraryItemRepository
    {
        private readonly List<LibraryItem> _items = new List<LibraryItem>();

        public ItemRepository()
        {
            LoadSampleData();
        }

        public void Add(LibraryItem item)
        {
            item.Id = Guid.NewGuid();
            _items.Add(item);
        }

        public IEnumerable<LibraryItem> GetAll()
        {
            return _items.OrderBy(i => i.Title).ToList();
        }

        public LibraryItem GetById(Guid id)
        {
            LibraryItem? existing = _items.FirstOrDefault(i => i.Id == id);

            return existing ?? throw new KeyNotFoundException();
        }

        public void Remove(Guid id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public void Update(LibraryItem updatedItem)
        {
            var existingItem = GetById(updatedItem.Id);
            if (existingItem != null)
            {
                existingItem.Title = updatedItem.Title;
                existingItem.Genre = updatedItem.Genre;
                existingItem.Year = updatedItem.Year;
                existingItem.Location = updatedItem.Location;

                if (existingItem is Book existingBook && updatedItem is Book updatedBook)
                {
                    existingBook.Isbn = updatedBook.Isbn;
                    existingBook.Author = updatedBook.Author;
                }
                else if (existingItem is Game existingGame && updatedItem is Game updatedGame)
                {
                    existingGame.Platform = updatedGame.Platform;
                    existingGame.Pegi = updatedGame.Pegi;
                }
            }
        }

        private void LoadSampleData()
        {
            // Add 15 sample books with real ISBN numbers
            _items.Add(new Book
            {                                               
                Id = Guid.NewGuid(),
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Year = 1925,
                Genre = "Classic Fiction",
                Location = "A1-01",
                Isbn = "978-0-7432-7356-5"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "1984",
                Author = "George Orwell",
                Year = 1949,
                Genre = "Dystopian Fiction",
                Location = "A1-02",
                Isbn = "978-0-452-28423-4"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "To Kill a Mockingbird",
                Author = "Harper Lee",
                Year = 1960,
                Genre = "Classic Fiction",
                Location = "A1-03",
                Isbn = "978-0-06-112008-4"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "Harry Potter and the Philosopher's Stone",
                Author = "J.K. Rowling",
                Year = 1997,
                Genre = "Fantasy",
                Location = "A2-01",
                Isbn = "978-0-7475-3269-9"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Year = 1937,
                Genre = "Fantasy",
                Location = "A2-02",
                Isbn = "978-0-547-92822-7"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "Pride and Prejudice",
                Author = "Jane Austen",
                Year = 1813,
                Genre = "Romance",
                Location = "A1-04",
                Isbn = "978-0-14-143951-8"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Catcher in the Rye",
                Author = "J.D. Salinger",
                Year = 1951,
                Genre = "Classic Fiction",
                Location = "A1-05",
                Isbn = "978-0-316-76948-0"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Da Vinci Code",
                Author = "Dan Brown",
                Year = 2003,
                Genre = "Thriller",
                Location = "B1-01",
                Isbn = "978-0-307-47427-7"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Hunger Games",
                Author = "Suzanne Collins",
                Year = 2008,
                Genre = "Science Fiction",
                Location = "B2-01",
                Isbn = "978-0-439-02348-1"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Lord of the Rings",
                Author = "J.R.R. Tolkien",
                Year = 1954,
                Genre = "Fantasy",
                Location = "A2-03",
                Isbn = "978-0-618-64561-5"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "Brave New World",
                Author = "Aldous Huxley",
                Year = 1932,
                Genre = "Dystopian Fiction",
                Location = "A1-06",
                Isbn = "978-0-06-085052-4"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Chronicles of Narnia",
                Author = "C.S. Lewis",
                Year = 1950,
                Genre = "Fantasy",
                Location = "A2-04",
                Isbn = "978-0-06-076489-1"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "Dune",
                Author = "Frank Herbert",
                Year = 1965,
                Genre = "Science Fiction",
                Location = "B2-02",
                Isbn = "978-0-441-17271-9"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Year = 1988,
                Genre = "Adventure",
                Location = "B1-02",
                Isbn = "978-0-06-112241-5"
            });

            _items.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Shining",
                Author = "Stephen King",
                Year = 1977,
                Genre = "Horror",
                Location = "B1-03",
                Isbn = "978-0-307-74365-9"
            });

            // Add 15 sample games with actual data
            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "The Legend of Zelda: Breath of the Wild",
                Year = 2017,
                Genre = "Action-Adventure",
                Location = "G1-01",
                Platform = "Nintendo Switch",
                Pegi = 12
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Red Dead Redemption 2",
                Year = 2018,
                Genre = "Action-Adventure",
                Location = "G1-02",
                Platform = "PlayStation 4",
                Pegi = 18
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "The Witcher 3: Wild Hunt",
                Year = 2015,
                Genre = "RPG",
                Location = "G2-01",
                Platform = "PC",
                Pegi = 18
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Minecraft",
                Year = 2011,
                Genre = "Sandbox",
                Location = "G3-01",
                Platform = "Multi-platform",
                Pegi = 7
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "God of War",
                Year = 2018,
                Genre = "Action-Adventure",
                Location = "G1-03",
                Platform = "PlayStation 4",
                Pegi = 18
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Super Mario Odyssey",
                Year = 2017,
                Genre = "Platformer",
                Location = "G3-02",
                Platform = "Nintendo Switch",
                Pegi = 7
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Elden Ring",
                Year = 2022,
                Genre = "Action RPG",
                Location = "G2-02",
                Platform = "PlayStation 5",
                Pegi = 16
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Halo Infinite",
                Year = 2021,
                Genre = "First-Person Shooter",
                Location = "G4-01",
                Platform = "Xbox Series X",
                Pegi = 16
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Animal Crossing: New Horizons",
                Year = 2020,
                Genre = "Simulation",
                Location = "G3-03",
                Platform = "Nintendo Switch",
                Pegi = 3
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Cyberpunk 2077",
                Year = 2020,
                Genre = "Action RPG",
                Location = "G2-03",
                Platform = "PC",
                Pegi = 18
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Horizon Forbidden West",
                Year = 2022,
                Genre = "Action RPG",
                Location = "G2-04",
                Platform = "PlayStation 5",
                Pegi = 16
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Ghost of Tsushima",
                Year = 2020,
                Genre = "Action-Adventure",
                Location = "G1-04",
                Platform = "PlayStation 4",
                Pegi = 18
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Stardew Valley",
                Year = 2016,
                Genre = "Simulation",
                Location = "G3-04",
                Platform = "Multi-platform",
                Pegi = 7
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Gran Turismo 7",
                Year = 2022,
                Genre = "Racing",
                Location = "G5-01",
                Platform = "PlayStation 5",
                Pegi = 3
            });

            _items.Add(new Game
            {
                Id = Guid.NewGuid(),
                Title = "Forza Horizon 5",
                Year = 2021,
                Genre = "Racing",
                Location = "G5-02",
                Platform = "Xbox Series X",
                Pegi = 3
            });

            // Add 12 sample magazines
            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "National Geographic",
                IssueNumber = 245,
                Year = 2023,
                Genre = "Science & Nature",
                Location = "M1-01"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Time Magazine",
                IssueNumber = 12,
                Year = 2023,
                Genre = "News & Politics",
                Location = "M1-02"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Scientific American",
                IssueNumber = 328,
                Year = 2023,
                Genre = "Science",
                Location = "M2-01"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Forbes",
                IssueNumber = 156,
                Year = 2023,
                Genre = "Business",
                Location = "M3-01"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Wired",
                IssueNumber = 89,
                Year = 2023,
                Genre = "Technology",
                Location = "M2-02"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "The Economist",
                IssueNumber = 4521,
                Year = 2023,
                Genre = "Economics & Politics",
                Location = "M3-02"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "PC Gamer",
                IssueNumber = 378,
                Year = 2023,
                Genre = "Gaming",
                Location = "M4-01"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Edge",
                IssueNumber = 395,
                Year = 2023,
                Genre = "Gaming",
                Location = "M4-02"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Nature",
                IssueNumber = 615,
                Year = 2023,
                Genre = "Science",
                Location = "M2-03"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Popular Science",
                IssueNumber = 142,
                Year = 2023,
                Genre = "Science & Technology",
                Location = "M2-04"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Vogue",
                IssueNumber = 1328,
                Year = 2023,
                Genre = "Fashion",
                Location = "M5-01"
            });

            _items.Add(new Magazine
            {
                Id = Guid.NewGuid(),
                Title = "Sports Illustrated",
                IssueNumber = 2847,
                Year = 2023,
                Genre = "Sports",
                Location = "M6-01"
            });
        }
    }
}
