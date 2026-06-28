using LibraryManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string _connectionString;

        public BookRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ??
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();

            SqlConnection sqlConnection = new SqlConnection(_connectionString);


            try
            {
                sqlConnection.Open();

                string query = "SELECT Title, Author, ISBN, PublicationYear, IsAvailable FROM BookDetails";
                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

                SqlDataReader reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new Book
                    {
                        ISBN = reader["ISBN"].ToString(),
                        Title = reader["Title"].ToString(),
                        Author = reader["Author"].ToString(),
                        PublicationYear = Convert.ToInt32(reader["PublicationYear"]),
                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"])

                    });
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while fetching books from the database. ex - " + ex.Message);
                throw;
            }
            finally
            {
                sqlConnection.Close();
            }

            return books;
            // In a real application, this data would come from a database
            //return new List<Book>
            //{
            //    new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0743273565", PublicationYear = 1925, IsAvailable = true },
            //    new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "978-0061120084", PublicationYear = 1960, IsAvailable = false },
            //    new Book { Title = "1984", Author = "George Orwell", ISBN = "978-0451524935", PublicationYear = 1949, IsAvailable = true },
            //    new Book { Title = "Pride and Prejudice", Author = "Jane Austen", ISBN = "978-1503290563", PublicationYear = 1813, IsAvailable = true }
            //};
        }

        public int AddBookDAO(Book book)
        {
            int rowsAffected = 0;

            SqlConnection sqlConnection = new SqlConnection(_connectionString);

            string query = "INSERT INTO BookDetails VALUES (@ISBN,@Title, @Author, @PublicationYear, @IsAvailable)";

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

            sqlConnection.Open();

            sqlCommand.Parameters.AddWithValue("@ISBN", book.ISBN );
            sqlCommand.Parameters.AddWithValue("@Title", book.Title);
            sqlCommand.Parameters.AddWithValue("@Author", book.Author);
            sqlCommand.Parameters.AddWithValue("@PublicationYear", book.PublicationYear);
            sqlCommand.Parameters.AddWithValue("@IsAvailable", book.IsAvailable);

            rowsAffected = sqlCommand.ExecuteNonQuery();


            if (rowsAffected > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }





        }


        public int UpdateBookDAO(Book book)
        {
            int rowsAffected = 0;

            SqlConnection sqlConnection = new SqlConnection(_connectionString);

            string query = "UPDATE BookDetails SET ISBN = @ISBN , Title = @Title , Author = @Author , PublicationYear = @PublicationYear , IsAvailable = @IsAvailable WHERE BookId = @BookId";

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

            sqlConnection.Open();

            sqlCommand.Parameters.AddWithValue("@ISBN", book.ISBN);
            sqlCommand.Parameters.AddWithValue("@Title", book.Title);
            sqlCommand.Parameters.AddWithValue("@Author", book.Author);
            sqlCommand.Parameters.AddWithValue("@PublicationYear", book.PublicationYear);
            sqlCommand.Parameters.AddWithValue("@IsAvailable", book.IsAvailable);
            sqlCommand.Parameters.AddWithValue("@BookId", book.bookId);

            rowsAffected = sqlCommand.ExecuteNonQuery();


            if (rowsAffected > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }





        }
    }
    }
