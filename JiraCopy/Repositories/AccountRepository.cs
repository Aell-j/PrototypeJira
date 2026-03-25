using JiraCopy.Models;
using JiraCopy.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace JiraCopy.Repositories
{
    public class AccountRepository
    {
        public void insertAccount(Account account)
        {
            NpgsqlConnection conn = DataBase.Connect();
            const string query = "INSERT INTO Account (login, password_hash, email, fullname, position, role, created_at, is_active) " +
                "VALUES (@login, @password_hash, @email, @fullname, @position, @role, @created_at, @is_active);";
            
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@login", account.GetLogin());
            cmd.Parameters.AddWithValue("@password_hash", account.GetPasswordHash());
            cmd.Parameters.AddWithValue("@email", account.GetEmail());
            cmd.Parameters.AddWithValue("@fullname", account.GetFullName());
            cmd.Parameters.AddWithValue("@position", account.GetPosition());
            cmd.Parameters.AddWithValue("@role", account.GetRole());
            cmd.Parameters.AddWithValue("@created_at", account.GetDate());
            cmd.Parameters.AddWithValue("@is_active", account.GetIsActive());
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void updateAccount(Account account) {
            NpgsqlConnection conn = DataBase.Connect();
            const string query = "UPDATE Accounts" +
                "SET login = @login, password_hash = @password_hash, email = @email, fullname = @fullname," + 
                "position = @position, role = @role, is_active = @is_active" +
                "WHERE id = @id;";


            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@login", account.GetLogin());
            cmd.Parameters.AddWithValue("@password_hash", account.GetPasswordHash());
            cmd.Parameters.AddWithValue("@email", account.GetEmail());
            cmd.Parameters.AddWithValue("@fullname", account.GetFullName());
            cmd.Parameters.AddWithValue("@position", account.GetPosition());
            cmd.Parameters.AddWithValue("@role", account.GetRole());
            cmd.Parameters.AddWithValue("@created_at", account.GetDate());
            cmd.Parameters.AddWithValue("@is_active", account.GetIsActive());
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public void DeleteAccountById(int id)
        {
            using var conn = DataBase.Connect();
            const string query = "DELETE FROM Accounts WHERE id = @id;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
