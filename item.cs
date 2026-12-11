using System;

namespace lostnfound
{
    public class Item
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Colour { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }

        public string? PhotoPath { get; set; }

        public Item(int id, string description, string name, string location, string type, string category, string colour)
        {
            Id = id;
            Type = type;
            ItemName = name;
            Category = category;
            Colour = colour;
            Location = location;
            Description = description;


        }

        public void ChangeType(string newType)
        {
            Type = newType;
        }

    }
   
}