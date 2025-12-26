using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Data
{
    public class PublisherRepository
    {
        public List<Publisher> GetAll()
        {
            var publishers = new List<Publisher>();
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Publishers ORDER BY name");
            
            foreach (DataRow row in dt.Rows)
                publishers.Add(MapFromRow(row));
            
            return publishers;
        }

        public Publisher GetById(int id)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Publishers WHERE publisher_id = @id",
                new SqlParameter("@id", id));
            
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public int Insert(Publisher publisher)
        {
            string query = @"
                INSERT INTO Publishers (name, address)
                VALUES (@name, @address);
                SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(query,
                new SqlParameter("@name", publisher.Name),
                new SqlParameter("@address", (object)publisher.Address ?? DBNull.Value));

            return Convert.ToInt32(result);
        }

        public void Update(Publisher publisher)
        {
            string query = @"
                UPDATE Publishers SET name = @name, address = @address
                WHERE publisher_id = @id";

            DatabaseHelper.ExecuteNonQuery(query,
                new SqlParameter("@id", publisher.PublisherId),
                new SqlParameter("@name", publisher.Name),
                new SqlParameter("@address", (object)publisher.Address ?? DBNull.Value));
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Publishers WHERE publisher_id = @id",
                new SqlParameter("@id", id));
        }

        private Publisher MapFromRow(DataRow row)
        {
            return new Publisher
            {
                PublisherId = Convert.ToInt32(row["publisher_id"]),
                Name = row["name"].ToString(),
                Address = row["address"]?.ToString()
            };
        }
    }
}

