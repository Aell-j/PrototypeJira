using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class Team
    {
        private int Id;
        private string Name;
        private string Description;
        private int TeamLeadId;
        private DateTime CreatedAt;

        public Team(int id, string name, string description, int teamLeadId, DateTime createdAt)
        {
            Id = id;
            Name = name;
            Description = description;
            TeamLeadId = teamLeadId;
            CreatedAt = createdAt;
        }
        public int GetId() { return Id; }
        public string GetName() { return Name; }
        public string GetDescription() { return Description; }
        public int GetTeamLeadId() { return TeamLeadId; }
        public DateTime GetCreatedAt() { return CreatedAt; }

        public void SetId(int id) { Id = id; }
        public void SetName(string name) { Name = name; }
        public void SetDescription(string description) { Description = description; }
        public void SetTeamLeadId(int teamLeadId) { TeamLeadId = teamLeadId; }
        public void SetCreatedAt(DateTime createdAt) { CreatedAt = createdAt; }
    }
}
