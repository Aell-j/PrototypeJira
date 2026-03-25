using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class TaskComment
    {
        private int Id;
        private int TaskId;
        private int AuthorId;
        private string Comment;
        private DateTime CreatedAt;
        private DateTime UpdatedAt;

        public TaskComment(int id, int taskId, int authorId, string comment, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            TaskId = taskId;
            AuthorId = authorId;
            Comment = comment;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public int GetId() { return Id; }
        public int GetTaskId() { return TaskId; }
        public int GetAuthorId() { return AuthorId; }
        public string GetComment() { return Comment; }
        public DateTime GetCreatedAt() { return CreatedAt; }
        public DateTime GetUpdatedAt() { return UpdatedAt; }

        public void SetId(int id) { Id = id; }
        public void SetTaskId(int taskId) { TaskId = taskId; }
        public void SetAuthorId(int authorId) { AuthorId = authorId; }
        public void SetComment(string comment) { Comment = comment; }
        public void SetCreatedAt(DateTime createdAt) { CreatedAt = createdAt; }
        public void SetUpdatedAt(DateTime updatedAt) { UpdatedAt = updatedAt; }
    }
}
