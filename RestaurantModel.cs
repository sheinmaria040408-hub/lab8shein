using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantApp
{
    public interface ISearchable
    {
        bool ContainsKeyword(string keyword);
    }

    public abstract class MenuItem
    {
        public string Title { get; set; }
        public decimal Price { get; set; }

        public abstract void PrintInfo();
    }

    public class Ingredient : ISearchable
    {
        public string Name { get; set; }

        public Ingredient(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва інгредієнта не може бути порожньою.", nameof(name));
            Name = name;
        }

        public bool ContainsKeyword(string keyword) =>
            Name.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    public class Dish : MenuItem
    {
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public int PrepTime { get; set; }
        public void AddIngredient(Ingredient ingredient)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient), "Інгредієнт не може бути null.");
            Ingredients.Add(ingredient);
        }
        public void RemoveIngredient(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва інгредієнта не може бути порожньою.", nameof(name));
            Ingredients.RemoveAll(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"  {Title.ToUpper()} | {Price} грн | {PrepTime} хв");
            string ingList = Ingredients.Any()
                ? string.Join(", ", Ingredients.Select(i => i.Name))
                : "не вказано";
            Console.WriteLine($"  Склад: {ingList}");
        }
    }
    public class OrderItem
    {
        public Dish Dish { get; }
        public int Quantity { get; set; }
        public decimal Subtotal => Dish.Price * Quantity;
        internal OrderItem(Dish dish, int quantity = 1)
        {
            if (dish == null)
                throw new ArgumentNullException(nameof(dish), "Страва не може бути null.");
            if (quantity < 1)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути не менше 1.");
            Dish = dish;
            Quantity = quantity;
        }
    }

    public class Order : ISearchable
    {
        public int TableNumber { get; set; }
        private readonly List<OrderItem> _items = new List<OrderItem>();
        public IReadOnlyList<OrderItem> Items => _items;
        private decimal? _manualTotal;
        public decimal TotalPrice
        {
            get => _manualTotal ?? _items.Sum(i => i.Subtotal);
            set => _manualTotal = value;
        }
        public void AddDish(Dish dish, int quantity = 1)
        {
            if (dish == null)
                throw new ArgumentNullException(nameof(dish), "Страва не може бути null.");
            var existing = _items.FirstOrDefault(i => i.Dish.Title == dish.Title);
            if (existing != null)
                existing.Quantity += quantity;
            else
                _items.Add(new OrderItem(dish, quantity));
        }
        public void RemoveDish(string dishTitle) =>
            _items.RemoveAll(i => i.Dish.Title.Equals(dishTitle, StringComparison.OrdinalIgnoreCase));
        public void ChangeQuantity(string dishTitle, int newQuantity)
        {
            if (newQuantity < 1)
                throw new ArgumentOutOfRangeException(nameof(newQuantity), "Кількість має бути не менше 1.");
            var item = _items.FirstOrDefault(i =>
                i.Dish.Title.Equals(dishTitle, StringComparison.OrdinalIgnoreCase));
            if (item == null)
                throw new InvalidOperationException($"Страву '{dishTitle}' не знайдено у замовленні.");
            item.Quantity = newQuantity;
            _manualTotal = null;
        }
        public bool ContainsKeyword(string keyword) =>
            _items.Any(i => i.Dish.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }

    public class Restaurant
    {
        public List<Ingredient> Ingredients { get; } = new List<Ingredient>();
        public List<Dish> Menu { get; } = new List<Dish>();
        public List<Order> Orders { get; } = new List<Order>();
        public List<T> Search<T>(IEnumerable<T> collection, string keyword) where T : ISearchable
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException("Ключове слово не може бути порожнім.", nameof(keyword));
            return collection.Where(item => item.ContainsKeyword(keyword)).ToList();
        }
    }
}