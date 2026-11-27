using System;

namespace Model
{
    public class User
    {
        public int ID { get; private set; }
        public string Name { get; private set; } = "";
        public string Email { get; private set; } = "";
        public string PasswordHash { get; private set; } = "";

        public string Plan { get; private set; } = "Free";
        public DateTime? PremiumUntil { get; private set; }

        public string Role { get; private set; } = "User";

        public List<Transaction> Transactions { get; } = new();

        private User() { }

        public User(string name, string emailNormalized, string passwordHash, string plan = "Free", string role = "User")
        {
            Name = name;
            Email = emailNormalized;
            PasswordHash = passwordHash;
            Plan = string.IsNullOrWhiteSpace(plan) ? "Free" : plan;
            Role = string.IsNullOrWhiteSpace(role) ? "User" : role;
        }
    }
}
