using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class TaskStatusHistory
    {
        private int Id;
        private int TaskId;
        private int OldStatusId;
        private int NewStatusId;
        private int ChangedById;
        private string Comment;
        private DateTime ChangedAt;

        public TaskStatusHistory(int id, int taskId, int oldStatusId, int newStatusId, int changedById, string comment, DateTime changedAt)
        {
            Id = id;
            TaskId = taskId;
            OldStatusId = oldStatusId;
            NewStatusId = newStatusId;
            ChangedById = changedById;
            Comment = comment;
            ChangedAt = changedAt;
        }
        public int GetId() { return Id; }
        public int GetTaskId() { return TaskId; }
        public int GetOldStatusId() { return OldStatusId; }
        public int GetNewStatusId() {return NewStatusId; }
        public int GetChangedById() { return ChangedById; }
        public string GetComment() { return Comment; }
        public DateTime GetChangedAt() { return ChangedAt; }

        public void SetId(int id) { Id = id; }
        public void SetTaskId(int taskId) { TaskId = taskId; }
        public void SetOldStatusId (int oldStatusId) { OldStatusId = oldStatusId; }
        public void SetNewStatusId (int newStatusId) { NewStatusId = newStatusId; }
        public void setChangedById (int changedById) { ChangedById = changedById; }
        public void setComment(string comment) { Comment = comment; }
        public void setChangedAt(DateTime changedAt) { ChangedAt = changedAt; }
    }
}
