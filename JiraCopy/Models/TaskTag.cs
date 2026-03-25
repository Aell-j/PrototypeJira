using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class TaskTag
    {
        private int TaskId;
        private int TagId;

        public TaskTag(int taskId, int tagId)
        {
            TaskId = taskId;
            TagId = tagId;
        }
        public int GetTaskId() { return TaskId; }
        public int GetTagId() { return TagId; }

        public void SetTaskId(int taskId) { TaskId = taskId; }
        public void SetTagId(int tagId) { TagId = tagId; }
    }
}
