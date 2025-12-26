using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Data
{
    public class AuthorRepository
    {
        public List<Author> GetAll()
        {
            var authors = new List<Author>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Authors ORDER BY last_name, first_name");
            
            foreach (DataRow row in dt.Rows)
                authors.Add(MapFromRow(row));
            
            return authors;
        }

        public Author GetById(int id)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Authors WHERE author_id = @id",
                new SqlParameter("@id", id));
            
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public int Insert(Author author)
        {
            string query = @"
                INSERT INTO Authors (first_name, last_name, biography)
                VALUES (@first, @last, @bio);
                SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(query,
                new SqlParameter("@first", author.FirstName),
                new SqlParameter("@last", author.LastName),
                new SqlParameter("@bio", (object)author.Biography ?? DBNull.Value));

            return Convert.ToInt32(result);
        }

        public void Update(Author author)
        {
            string query = @"
                UPDATE Authors SET first_name = @first, last_name = @last, biography = @bio
                WHERE author_id = @id";

            DatabaseHelper.ExecuteNonQuery(query,
                new SqlParameter("@id", author.AuthorId),
                new SqlParameter("@first", author.FirstName),
                new SqlParameter("@last", author.LastName),
                new SqlParameter("@bio", (object)author.Biography ?? DBNull.Value));
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Authors WHERE author_id = @id",
                new SqlParameter("@id", id));
        }

        private Author MapFromRow(DataRow row)
        {
            return new Author
            {
                AuthorId = Convert.ToInt32(row["author_id"]),
                FirstName = row["first_name"].ToString(),
                LastName = row["last_name"].ToString(),
                Biography = row["biography"]?.ToString()
            };
        }
    }
}

