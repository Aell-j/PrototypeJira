using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public enum Role { User, TeamLead, Admin };

    public class Account
    {
        private int Id;
        private string Login;
        private string PasswordHash;
        private string Email;
        private string FullName;
        private string Position;
        private Role role;
        private DateTime created_at;
        private bool IsActive;

        public Account(int id, string login, string passwordHash, string email, string fullName, string position, Role role, DateTime created_at, bool isActive)
        {
            Id = id;
            Login = login;
            PasswordHash = passwordHash;
            Email = email;
            FullName = fullName;
            Position = position;
            role = role;
            this.created_at = created_at;
            IsActive = isActive;
        }
        public int GetId() { return Id; }
        public string GetLogin() { return Login; }
        public string GetPasswordHash() { return PasswordHash; }
        public string GetEmail() { return Email; }
        public string GetFullName() { return FullName; }
        public string GetPosition() { return Position; }
        public Role GetRole() { return role;} 
        public DateTime GetDate() { return created_at; }
        public bool GetIsActive() { return IsActive; }

        public void SetId(int id) { Id = id; }
        public void SetLogin(string login) { Login = login; }
        public void SetPasswordHash(string passwordHash) { PasswordHash = passwordHash; }
        public void SetEmail(string email) { Email = email; }
        public void SetFullName(string fullName) { FullName = fullName; }
        public void SetPosition(string position) { Position = position; }
        public void SetRole(Role role) { role = role; }
        public void SetDate(DateTime created_at) { created_at = created_at; }
        public void SetIsActive(bool isActive) { IsActive = isActive; }
    }
}
