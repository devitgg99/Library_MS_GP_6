using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Data
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            var categories = new List<Category>();
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Categories ORDER BY name");
            
            foreach (DataRow row in dt.Rows)
                categories.Add(MapFromRow(row));
            
            return categories;
        }

        public Category GetById(int id)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Categories WHERE category_id = @id",
                new SqlParameter("@id", id));
            
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public int Insert(Category category)
        {
            string query = @"
                INSERT INTO Categories (name) VALUES (@name);
                SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(query,
                new SqlParameter("@name", category.Name));

            return Convert.ToInt32(result);
        }

        public void Update(Category category)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Categories SET name = @name WHERE category_id = @id",
                new SqlParameter("@id", category.CategoryId),
                new SqlParameter("@name", category.Name));
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Categories WHERE category_id = @id",
                new SqlParameter("@id", id));
        }

        private Category MapFromRow(DataRow row)
        {
            return new Category
            {
                CategoryId = Convert.ToInt32(row["category_id"]),
                Name = row["name"].ToString()
            };
        }
    }
}

