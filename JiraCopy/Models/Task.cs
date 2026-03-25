using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class Task
    {
        private int Id;
        private string Title;
        private string Description;
        private int StatusId;
        private DateTime CreatedDate;
        private DateTime DueDate;
        private int TeamId;
        private int AsegneeId;
        private int CreatorId;
        private int ParentTaskId;
        private DateTime createdAt;
        private DateTime updatedAt;

        public Task(int id, string title, string description, int statusId, DateTime createdDate, DateTime dueDate, int teamId, int asegneeId, int creatorId, int parentTaskId, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            Title = title;
            Description = description;
            StatusId = statusId;
            CreatedDate = createdDate;
            DueDate = dueDate;
            TeamId = teamId;
            AsegneeId = asegneeId;
            CreatorId = creatorId;
            ParentTaskId = parentTaskId;
            this.createdAt = createdAt;
            this.updatedAt = updatedAt;
        }

        public int GetId() { return Id; }
        public string GetTitle() { return Title; }
        public string GetDescription() { return Description; }
        public int GetStatusId() { return StatusId; }
        public DateTime GetCreatedDate() { return CreatedDate; }
        public DateTime GetDueDate() { return DueDate; }
        public int GetTeamId() { return TeamId; }
        public int GetAsegneeId() { return AsegneeId; }
        public int GetCreatorId() { return CreatorId; }
        public int GetParentTaskId() { return ParentTaskId; }
        public DateTime GetCreatedAt() { return createdAt; }
        public DateTime GetUpdatedAt() { return updatedAt; }

        public void SetId(int id) { Id = id; }
        public void SetTitle(string title) { Title = title; }
        public void SetDescription(string description) { Description = description; }
        public void SetStatusId(int statusId) { StatusId = statusId; }
        public void SetCreatedDate(DateTime createdDate) { CreatedDate = createdDate; }
        public void SetdueDate(DateTime dueDate) { DueDate = dueDate; }
        public void SetTeamId(int teamId) { TeamId = teamId; }
        public void SetAsegneeId(int asegneeId) { AsegneeId = asegneeId; }
        public void SetCreatorId(int creatorId) { CreatorId = creatorId; }
        public void SetParentTaskId(int parentTaskId) { ParentTaskId = parentTaskId; }
        public void SetCreatedAt(DateTime createdAt) { createdAt = createdAt; }
        public void SetUpdatedAt(DateTime updatedAt) { updatedAt = updatedAt; }
    }
}
