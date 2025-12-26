using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Data
{
    public class MemberRepository
    {
        public List<Member> GetAll()
        {
            var members = new List<Member>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Members ORDER BY last_name, first_name");
            
            foreach (DataRow row in dt.Rows)
                members.Add(MapFromRow(row));
            
            return members;
        }

        public Member GetById(int id)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Members WHERE member_id = @id",
                new SqlParameter("@id", id));
            
            return dt.Rows.Count > 0 ? MapFromRow(dt.Rows[0]) : null;
        }

        public List<Member> Search(string term)
        {
            var members = new List<Member>();
            string query = @"
                SELECT * FROM Members 
                WHERE first_name LIKE @term OR last_name LIKE @term 
                   OR email LIKE @term OR CAST(member_id AS VARCHAR) = @exact
                ORDER BY last_name, first_name";

            var dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter("@term", $"%{term}%"),
                new SqlParameter("@exact", term));

            foreach (DataRow row in dt.Rows)
                members.Add(MapFromRow(row));

            return members;
        }

        public int Insert(Member member)
        {
            string query = @"
                INSERT INTO Members (first_name, last_name, email, phone_number, address)
                VALUES (@first, @last, @email, @phone, @address);
                SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(query,
                new SqlParameter("@first", member.FirstName),
                new SqlParameter("@last", member.LastName),
                new SqlParameter("@email", (object)member.Email ?? DBNull.Value),
                new SqlParameter("@phone", (object)member.PhoneNumber ?? DBNull.Value),
                new SqlParameter("@address", (object)member.Address ?? DBNull.Value));

            return Convert.ToInt32(result);
        }

        public void Update(Member member)
        {
            string query = @"
                UPDATE Members SET first_name = @first, last_name = @last, 
                       email = @email, phone_number = @phone, address = @address
                WHERE member_id = @id";

            DatabaseHelper.ExecuteNonQuery(query,
                new SqlParameter("@id", member.MemberId),
                new SqlParameter("@first", member.FirstName),
                new SqlParameter("@last", member.LastName),
                new SqlParameter("@email", (object)member.Email ?? DBNull.Value),
                new SqlParameter("@phone", (object)member.PhoneNumber ?? DBNull.Value),
                new SqlParameter("@address", (object)member.Address ?? DBNull.Value));
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Members WHERE member_id = @id",
                new SqlParameter("@id", id));
        }

        private Member MapFromRow(DataRow row)
        {
            return new Member
            {
                MemberId = Convert.ToInt32(row["member_id"]),
                FirstName = row["first_name"].ToString(),
                LastName = row["last_name"].ToString(),
                Email = row["email"]?.ToString(),
                PhoneNumber = row["phone_number"]?.ToString(),
                Address = row["address"]?.ToString(),
                RegistrationDate = Convert.ToDateTime(row["registration_date"])
            };
        }
    }
}

