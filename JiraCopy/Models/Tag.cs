using System;
using System.Collections.Generic;
using System.Text;

namespace JiraCopy.Models
{
    public class Tag
    {
        private int Id;
        private string Name;
        private string Color;
        private DateTime CreatedAt;

        public Tag(int id, string name, string color, DateTime createdAt)
        {
            Id = id;
            Name = name;
            Color = color;
            CreatedAt = createdAt;
        }

        public int GetId() { return Id; }
        public string GetName() { return Name; }
        public string GetColor() { return Color; }
        public DateTime GetCreatedAt() { return CreatedAt; }

        public void SetId(int id) { Id = id; }
        public void SetName(string name) { Name = name; }
        public void SetColor(string color) { Color = color; }
        public void SetCreatedAt(DateTime createdAt) { CreatedAt = createdAt; }
    }
}
