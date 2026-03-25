using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class TaskDeadlineHistory
    {
        private int Id;
        private int TaskId;
        private DateTime OldDueDate;
        private DateTime NewDueDate;
        private int ChangedById;
        private string Reason;
        private DateTime ChangedAt;

        public int GetId() { return Id; }
        public int GetTaskId() { return TaskId; }
        public DateTime GetOldDueDate() { return OldDueDate; }
        public DateTime GetNewDueDate() {return NewDueDate; }
        public int GetChangedById() { return ChangedById; }
        public string GetReason() { return Reason; }
        public DateTime GetChangedAt() { return ChangedAt; }

        public void SetId(int id) { Id = id; }
        public void SetTaskId(int taskId) { TaskId = taskId; }
        public void SetOldDueDate(DateTime oldDueDate) {  OldDueDate = oldDueDate; }
        public void SetNewDueDate(DateTime newDueDate) { NewDueDate = newDueDate; }
        public void SetReason(string reason) { Reason = reason; }
        public void SetChangedAt(DateTime changedAt) { ChangedAt = changedAt; }
    }
}
