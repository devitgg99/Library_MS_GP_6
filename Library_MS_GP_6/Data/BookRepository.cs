using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Data
{
    public class BookRepository
    {
        public List<Book> GetAll()
        {
            var books = new List<Book>();
            string query = @"
                SELECT b.book_id, b.title, b.barcode, b.publication_year, 
                       b.total_copies, b.publisher_id, p.name AS publisher_name,
                       b.total_copies - ISNULL((
                           SELECT COUNT(*) FROM Borrow br 
                           WHERE br.book_id = b.book_id AND br.return_date IS NULL
                       ), 0) AS available_copies
                FROM Books b
                LEFT JOIN Publishers p ON b.publisher_id = p.publisher_id
                ORDER BY b.title";

            var dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
            {
                books.Add(MapFromRow(row));
            }
            return books;
        }

        public Book GetById(int id)
        {
            string query = @"
                SELECT b.book_id, b.title, b.barcode, b.publication_year, 
                       b.total_copies, b.publisher_id, p.name AS publisher_name,
                       b.total_copies - ISNULL((
                           SELECT COUNT(*) FROM Borrow br 
                           WHERE br.book_id = b.book_id AND br.return_date IS NULL
                       ), 0) AS available_copies
                FROM Books b
                LEFT JOIN Publishers p ON b.publisher_id = p.publisher_id
                WHERE b.book_id = @id";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@id", id));
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public Book GetByBarcode(string barcode)
        {
            string query = @"
                SELECT b.book_id, b.title, b.barcode, b.publication_year, 
                       b.total_copies, b.publisher_id, p.name AS publisher_name,
                       b.total_copies - ISNULL((
                           SELECT COUNT(*) FROM Borrow br 
                           WHERE br.book_id = b.book_id AND br.return_date IS NULL
                       ), 0) AS available_copies
                FROM Books b
                LEFT JOIN Publishers p ON b.publisher_id = p.publisher_id
                WHERE b.barcode = @barcode";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@barcode", barcode));
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public List<Book> SearchByTitle(string title)
        {
            var books = new List<Book>();
            string query = @"
                SELECT b.book_id, b.title, b.barcode, b.publication_year, 
                       b.total_copies, b.publisher_id, p.name AS publisher_name,
                       b.total_copies - ISNULL((
                           SELECT COUNT(*) FROM Borrow br 
                           WHERE br.book_id = b.book_id AND br.return_date IS NULL
                       ), 0) AS available_copies
                FROM Books b
                LEFT JOIN Publishers p ON b.publisher_id = p.publisher_id
                WHERE b.title LIKE @title
                ORDER BY b.title";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@title", $"%{title}%"));
            foreach (DataRow row in dt.Rows)
            {
                books.Add(MapFromRow(row));
            }
            return books;
        }

        public int Insert(Book book)
        {
            string query = @"
                INSERT INTO Books (title, barcode, publication_year, total_copies, publisher_id)
                VALUES (@title, @barcode, @year, @copies, @pubId);
                SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(query,
                new SqlParameter("@title", book.Title),
                new SqlParameter("@barcode", book.Barcode),
                new SqlParameter("@year", (object)book.PublicationYear ?? DBNull.Value),
                new SqlParameter("@copies", book.TotalCopies),
                new SqlParameter("@pubId", (object)book.PublisherId ?? DBNull.Value));

            return Convert.ToInt32(result);
        }

        public void Update(Book book)
        {
            string query = @"
                UPDATE Books SET title = @title, barcode = @barcode, 
                       publication_year = @year, total_copies = @copies, publisher_id = @pubId
                WHERE book_id = @id";

            DatabaseHelper.ExecuteNonQuery(query,
                new SqlParameter("@id", book.BookId),
                new SqlParameter("@title", book.Title),
                new SqlParameter("@barcode", book.Barcode),
                new SqlParameter("@year", (object)book.PublicationYear ?? DBNull.Value),
                new SqlParameter("@copies", book.TotalCopies),
                new SqlParameter("@pubId", (object)book.PublisherId ?? DBNull.Value));
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Books WHERE book_id = @id",
                new SqlParameter("@id", id));
        }

        public void AddAuthor(int bookId, int authorId)
        {
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO Book_Authors (book_id, author_id) VALUES (@bookId, @authorId)",
                new SqlParameter("@bookId", bookId),
                new SqlParameter("@authorId", authorId));
        }

        public void RemoveAuthor(int bookId, int authorId)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Book_Authors WHERE book_id = @bookId AND author_id = @authorId",
                new SqlParameter("@bookId", bookId),
                new SqlParameter("@authorId", authorId));
        }

        public void AddCategory(int bookId, int categoryId)
        {
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO Book_Categories (book_id, category_id) VALUES (@bookId, @catId)",
                new SqlParameter("@bookId", bookId),
                new SqlParameter("@catId", categoryId));
        }

        public List<Author> GetBookAuthors(int bookId)
        {
            var authors = new List<Author>();
            string query = @"
                SELECT a.author_id, a.first_name, a.last_name, a.biography
                FROM Authors a
                INNER JOIN Book_Authors ba ON a.author_id = ba.author_id
                WHERE ba.book_id = @bookId";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@bookId", bookId));
            foreach (DataRow row in dt.Rows)
            {
                authors.Add(new Author
                {
                    AuthorId = Convert.ToInt32(row["author_id"]),
                    FirstName = row["first_name"].ToString(),
                    LastName = row["last_name"].ToString(),
                    Biography = row["biography"]?.ToString()
                });
            }
            return authors;
        }

        public List<Category> GetBookCategories(int bookId)
        {
            var categories = new List<Category>();
            string query = @"
                SELECT c.category_id, c.name
                FROM Categories c
                INNER JOIN Book_Categories bc ON c.category_id = bc.category_id
                WHERE bc.book_id = @bookId";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@bookId", bookId));
            foreach (DataRow row in dt.Rows)
            {
                categories.Add(new Category
                {
                    CategoryId = Convert.ToInt32(row["category_id"]),
                    Name = row["name"].ToString()
                });
            }
            return categories;
        }

        private Book MapFromRow(DataRow row)
        {
            return new Book
            {
                BookId = Convert.ToInt32(row["book_id"]),
                Title = row["title"].ToString(),
                Barcode = row["barcode"].ToString(),
                PublicationYear = row["publication_year"] != DBNull.Value ? Convert.ToInt32(row["publication_year"]) : (int?)null,
                TotalCopies = Convert.ToInt32(row["total_copies"]),
                PublisherId = row["publisher_id"] != DBNull.Value ? Convert.ToInt32(row["publisher_id"]) : (int?)null,
                PublisherName = row["publisher_name"]?.ToString(),
                AvailableCopies = Convert.ToInt32(row["available_copies"])
            };
        }
    }
}

