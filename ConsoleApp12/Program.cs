using System;
using System.Collections.Generic;
using System.Linq;

namespace EfCoreModelsApp
{
    public class Library
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int LibraryId { get; set; }
        public virtual Library Library { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class FakeDbSet<T> where T : class
    {
        private readonly List<T> _data = new List<T>();
        public void Add(T entity) => _data.Add(entity);
        public void Remove(T entity) => _data.Remove(entity);
        public IEnumerator<T> GetEnumerator() => _data.GetEnumerator();
        public IQueryable<T> AsQueryable() => _data.AsQueryable();
        public List<T> ToList() => _data;
    }

    public class AppDbContext : IDisposable
    {
        public FakeDbSet<Library> Libraries { get; set; } = new FakeDbSet<Library>();
        public FakeDbSet<Book> Books { get; set; } = new FakeDbSet<Book>();

        public int SaveChanges()
        {
            return 1;
        }

        protected virtual void OnModelCreating(object modelBuilder)
        {
        }

        public void Dispose()
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (var context = new AppDbContext())
            {
                Console.WriteLine("Ініціалізація системи управління бібліотекою (Режим: В оперативній пам'яті)...");

                var library = new Library
                {
                    Id = 1,
                    Name = "Центральна Бібліотека",
                    Location = "вул. Шевченка, 10"
                };
                context.Libraries.Add(library);

                var book1 = new Book { Id = 1, Title = "Кобзар", Author = "Тарас Шевченко", IsAvailable = true, LibraryId = 1, Library = library };
                var book2 = new Book { Id = 2, Title = "Тигролови", Author = "Іван Багряний", IsAvailable = true, LibraryId = 1, Library = library };

                library.Books.Add(book1);
                library.Books.Add(book2);

                context.Books.Add(book1);
                context.Books.Add(book2);

                context.SaveChanges();

                Console.WriteLine("\n[СТАТУС] Нові книги додано. Значення IsAvailable за замовчуванням: " + book1.IsAvailable);

                Console.WriteLine("\nВидача книги 'Кобзар' користувачу...");
                book1.IsAvailable = false;
                context.SaveChanges();
                Console.WriteLine("[СТАТУС] Книгу видано. Значення IsAvailable змінено на: " + book1.IsAvailable);

                Console.WriteLine("\nПоточний стан книг у бібліотеці:");
                foreach (var b in context.Books.ToList())
                {
                    string status = b.IsAvailable ? "Доступна" : "Видана користувачу";
                    Console.WriteLine($"-> Книга: \"{b.Title}\" ({b.Author}) | Статус: {status}");
                }
            }

            Console.WriteLine("\nПроєкт повністю готовий. Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
