using AdoAPP.Data;
using AdoAPP.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
namespace AdoAPP.Services
{
    public class BookService
    {
        private readonly DbContext _dbContext;

        public BookService(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddBook(Book book)
        {
            using var connection = _dbContext.GetConnection();

            string query = "INSERT INTO Book (BookId,Name, Price) VALUES (@BookId,@Name, @Price)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", book.Name);
            command.Parameters.AddWithValue("@Price", book.Price);
            command.Parameters.AddWithValue("@BookId", book.BookId);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

        }

        public async Task<List<Book>> GetAllBooks()
        {
            var books = new List<Book>();

            using var connection = _dbContext.GetConnection();

            await connection.OpenAsync();
            string query = "SELECT BookId, Name, Price FROM Book";
            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();




            while (await reader.ReadAsync())
            {
                var book = new Book
                {
                    BookId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2)
                };
                books.Add(book);
            }
            return books;

        }
        public async Task UpdateBook(Book book)
        {
            using var connection = _dbContext.GetConnection();
            string query = "UPDATE Book SET Name = @Name, Price = @Price WHERE BookId = @BookId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", book.Name);
            command.Parameters.AddWithValue("@Price", book.Price);
            command.Parameters.AddWithValue("@BookId", book.BookId);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteBook(int BookId)
        {
            using var connection = _dbContext.GetConnection();
            string query = "DELETE FROM Book WHERE BookId = @BookId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookId", BookId);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
        public async Task<Book?> GetBookById(int id)
        {
            Book? book = null;

            using var connection = _dbContext.GetConnection();
            string query = "SELECT BookId, Name, Price FROM Book WHERE BookId = @BookId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookId", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                book = new Book
                {
                    BookId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2)
                };
            }

            return book;
        }

    }
}
