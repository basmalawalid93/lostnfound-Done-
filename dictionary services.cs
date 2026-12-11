using System;
using System.Collections.Generic;
using System.Text;

namespace lostnfound
{
    class DictionaryService
    {
        private Dictionary<string, List<Item>> byCategory = new Dictionary<string, List<Item>>()
        {
            { "Phones",  new List<Item>() },
            { "Bags",    new List<Item>() },
            { "Wallets", new List<Item>() },
            { "Keys",    new List<Item>() },
            { "Others",  new List<Item>() }
        };

        private Dictionary<string, Item> byId = new Dictionary<string, Item>();

        public void AddToCategoryDict(Item item)
        {
            if (!byCategory.ContainsKey(item.Category))
                byCategory[item.Category] = new List<Item>();

            byCategory[item.Category].Add(item);
            byId[item.Id.ToString()] = item;
        }

        public List<Item> GetByCategory(string category)
        {
            if (byCategory.ContainsKey(category))
                return byCategory[category];
            return new List<Item>();
        }

        public Item FindById(string id)
        {
            if (byId.ContainsKey(id))
                return byId[id];
            return null;
        }

        public List<string> GetSuggestions(string typed)
        {
            var suggestions = new List<string>();

            foreach (var pair in byCategory)
            {
                foreach (Item item in pair.Value)
                {
                    if (item.ItemName.StartsWith(typed, StringComparison.OrdinalIgnoreCase))
                        suggestions.Add(item.ItemName);
                }
            }
            return suggestions;
        }
    }
}

