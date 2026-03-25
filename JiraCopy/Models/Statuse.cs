using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class Statuse
    {
        private int Id;
        private string Name;
        private string Code;
        private string Description;
        private int SortOrder;

        public Statuse(int id, string name, string code, string description, int sortOrder)
        {
            Id = id;
            Name = name;
            Code = code;
            Description = description;
            SortOrder = sortOrder;
        }

        public int GetId() { return Id; }
        public string GetName() { return Name; }
        public string GetCode() { return Code; }
        public string GetDescription() { return Description; }
        public int GetSortOrder() { return SortOrder; }

        public void SetId(int id) { Id = id; }
        public void SetName(string name) { Name = name; }
        public void SetCode(string code) { Code = code; }
        public void SetDescription(string description) { Description = description; }
        public void SetSortOrder(int sortOrder) { SortOrder = sortOrder; }
    }
}
