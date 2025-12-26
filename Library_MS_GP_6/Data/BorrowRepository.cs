using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Data
{
    public class BorrowRepository
    {
        public List<Borrow> GetAll()
        {
            var borrows = new List<Borrow>();
            string query = @"
                SELECT br.*, b.title, b.barcode, 
                       m.first_name + ' ' + m.last_name AS member_name
                FROM Borrow br
                INNER JOIN Books b ON br.book_id = b.book_id
                INNER JOIN Members m ON br.member_id = m.member_id
                ORDER BY br.borrow_date DESC";

            var dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
                borrows.Add(MapFromRow(row));

            return borrows;
        }

        public List<Borrow> GetActiveBorrows()
        {
            var borrows = new List<Borrow>();
            string query = @"
                SELECT br.*, b.title, b.barcode, 
                       m.first_name + ' ' + m.last_name AS member_name
                FROM Borrow br
                INNER JOIN Books b ON br.book_id = b.book_id
                INNER JOIN Members m ON br.member_id = m.member_id
                WHERE br.return_date IS NULL
                ORDER BY br.due_date";

            var dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
                borrows.Add(MapFromRow(row));

            return borrows;
        }

        public List<Borrow> GetOverdueBorrows()
        {
            var borrows = new List<Borrow>();
            string query = @"
                SELECT br.*, b.title, b.barcode, 
                       m.first_name + ' ' + m.last_name AS member_name
                FROM Borrow br
                INNER JOIN Books b ON br.book_id = b.book_id
                INNER JOIN Members m ON br.member_id = m.member_id
                WHERE br.return_date IS NULL AND br.due_date < CAST(GETDATE() AS DATE)
                ORDER BY br.due_date";

            var dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
                borrows.Add(MapFromRow(row));

            return borrows;
        }

        public List<Borrow> GetByMember(int memberId)
        {
            var borrows = new List<Borrow>();
            string query = @"
                SELECT br.*, b.title, b.barcode, 
                       m.first_name + ' ' + m.last_name AS member_name
                FROM Borrow br
                INNER JOIN Books b ON br.book_id = b.book_id
                INNER JOIN Members m ON br.member_id = m.member_id
                WHERE br.member_id = @memberId
                ORDER BY br.borrow_date DESC";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@memberId", memberId));
            foreach (DataRow row in dt.Rows)
                borrows.Add(MapFromRow(row));

            return borrows;
        }

        public Borrow GetActiveBorrowByBookBarcode(string barcode)
        {
            string query = @"
                SELECT br.*, b.title, b.barcode, 
                       m.first_name + ' ' + m.last_name AS member_name
                FROM Borrow br
                INNER JOIN Books b ON br.book_id = b.book_id
                INNER JOIN Members m ON br.member_id = m.member_id
                WHERE b.barcode = @barcode AND br.return_date IS NULL";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@barcode", barcode));
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public List<Borrow> SearchActiveBorrows(string searchTerm)
        {
            var borrows = new List<Borrow>();
            string query = @"
                SELECT br.*, b.title, b.barcode, 
                       m.first_name + ' ' + m.last_name AS member_name
                FROM Borrow br
                INNER JOIN Books b ON br.book_id = b.book_id
                INNER JOIN Members m ON br.member_id = m.member_id
                WHERE br.return_date IS NULL 
                  AND (b.title LIKE @term 
                       OR m.first_name LIKE @term 
                       OR m.last_name LIKE @term
                       OR (m.first_name + ' ' + m.last_name) LIKE @term)
                ORDER BY br.due_date";

            var dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@term", $"%{searchTerm}%"));
            foreach (DataRow row in dt.Rows)
                borrows.Add(MapFromRow(row));

            return borrows;
        }

        public int Insert(Borrow borrow)
        {
            string query = @"
                INSERT INTO Borrow (book_id, member_id, borrow_date, due_date)
                VALUES (@bookId, @memberId, @borrowDate, @dueDate);
                SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(query,
                new SqlParameter("@bookId", borrow.BookId),
                new SqlParameter("@memberId", borrow.MemberId),
                new SqlParameter("@borrowDate", borrow.BorrowDate),
                new SqlParameter("@dueDate", borrow.DueDate));

            return Convert.ToInt32(result);
        }

        public void Return(int borrowId, DateTime returnDate)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Borrow SET return_date = @returnDate WHERE borrow_id = @id",
                new SqlParameter("@id", borrowId),
                new SqlParameter("@returnDate", returnDate));
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Borrow WHERE borrow_id = @id",
                new SqlParameter("@id", id));
        }

        // Dashboard stats
        public int GetTotalBooks()
        {
            var result = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Books");
            return Convert.ToInt32(result);
        }

        public int GetTotalMembers()
        {
            var result = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Members");
            return Convert.ToInt32(result);
        }

        public int GetActiveBorrowsCount()
        {
            var result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Borrow WHERE return_date IS NULL");
            return Convert.ToInt32(result);
        }

        public int GetOverdueCount()
        {
            var result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Borrow WHERE return_date IS NULL AND due_date < CAST(GETDATE() AS DATE)");
            return Convert.ToInt32(result);
        }

        private Borrow MapFromRow(DataRow row)
        {
            return new Borrow
            {
                BorrowId = Convert.ToInt32(row["borrow_id"]),
                BookId = Convert.ToInt32(row["book_id"]),
                MemberId = Convert.ToInt32(row["member_id"]),
                BorrowDate = Convert.ToDateTime(row["borrow_date"]),
                DueDate = Convert.ToDateTime(row["due_date"]),
                ReturnDate = row["return_date"] != DBNull.Value ? Convert.ToDateTime(row["return_date"]) : (DateTime?)null,
                BookTitle = row["title"].ToString(),
                BookBarcode = row["barcode"].ToString(),
                MemberName = row["member_name"].ToString()
            };
        }
    }
}

