using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantApp
{
    class Program
    {
        static Restaurant restaurant = new Restaurant();

        static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result)) return result;
            Console.WriteLine("Некоректне число, використано 0.");
            return 0;
        }

        static decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result)) return result;
            Console.WriteLine("Некоректне число, використано 0.");
            return 0;
        }

        static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }


        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("    СИСТЕМА УПРАВЛІННЯ РЕСТОРАНОМ");
                Console.WriteLine("========================================");
                Console.WriteLine(" 1. Управління базою інгредієнтів");
                Console.WriteLine(" 2. Управління каталогом страв");
                Console.WriteLine(" 3. Управління замовленнями клієнтів");
                Console.WriteLine(" 4. Глобальний пошук по системі");
                Console.WriteLine(" 0. Завершити роботу програми");
                Console.WriteLine("========================================");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1": RunIngredientMenu(); break;
                    case "2": RunDishMenu(); break;
                    case "3": RunOrderMenu(); break;
                    case "4": RunSearchMenu(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Некоректний ввід, спробуйте ще раз."); break;
                }
            }
        }

        static void RunIngredientMenu()
        {
            bool sub = true;
            while (sub)
            {
                Console.WriteLine("\n--- УПРАВЛІННЯ ІНГРЕДІЄНТАМИ ---");
                Console.WriteLine(" 1. Додати новий інгредієнт до бази");
                Console.WriteLine(" 2. Видалити інгредієнт (якщо не у стравах)");
                Console.WriteLine(" 3. Редагувати назву інгредієнта");
                Console.WriteLine(" 4. Переглянути повний перелік інгредієнтів");
                Console.WriteLine(" 0. Повернутися до головного меню");
                Console.Write("\nВибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        try
                        {
                            string name = ReadLine("Введіть назву нового інгредієнта: ");
                            restaurant.Ingredients.Add(new Ingredient(name));
                            Console.WriteLine("Інгредієнт додано.");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Помилка: {ex.Message}");
                        }
                        break;

                    case "2":
                        string toDelete = ReadLine("Назва інгредієнта для видалення: ");
                        bool usedInDish = restaurant.Menu.Any(d =>
                            d.Ingredients.Any(i => i.Name.Equals(toDelete, StringComparison.OrdinalIgnoreCase)));
                        if (usedInDish)
                            Console.WriteLine("Помилка: цей інгредієнт входить до складу страви!");
                        else
                        {
                            restaurant.Ingredients.RemoveAll(i => i.Name.Equals(toDelete, StringComparison.OrdinalIgnoreCase));
                            Console.WriteLine("Інгредієнт видалено.");
                        }
                        break;

                    case "3":
                        string oldName = ReadLine("Яку назву змінити? ");
                        var target = restaurant.Ingredients.FirstOrDefault(
                            i => i.Name.Equals(oldName, StringComparison.OrdinalIgnoreCase));
                        if (target != null)
                        {
                            try
                            {
                                target.Name = ReadLine("Нова назва: ");
                                Console.WriteLine("Назву оновлено.");
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"Помилка: {ex.Message}");
                            }
                        }
                        else Console.WriteLine("Інгредієнт не знайдено.");
                        break;

                    case "4":
                        Console.WriteLine("\n--- СПИСОК ІНГРЕДІЄНТІВ ---");
                        if (!restaurant.Ingredients.Any()) Console.WriteLine("(порожньо)");
                        restaurant.Ingredients.ForEach(i => Console.WriteLine($"  - {i.Name}"));
                        break;

                    case "0": sub = false; break;

                    default: Console.WriteLine("Некоректний ввід."); break;
                }
            }
        }

        static void RunDishMenu()
        {
            bool sub = true;
            while (sub)
            {
                Console.WriteLine("\n--- УПРАВЛІННЯ КАТАЛОГОМ СТРАВ ---");
                Console.WriteLine(" 1. Додати нову страву до меню");
                Console.WriteLine(" 2. Видалити існуючу страву");
                Console.WriteLine(" 3. Редагувати параметри страви");
                Console.WriteLine(" 4. Переглянути детальну інформацію про страви");
                Console.WriteLine(" 0. Повернутися до головного меню");
                Console.Write("\nВибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        string title = ReadLine("Назва страви: ");
                        decimal price = ReadDecimal("Вартість (грн): ");
                        int time = ReadInt("Час приготування (хв): ");
                        restaurant.Menu.Add(new Dish { Title = title, Price = price, PrepTime = time });
                        Console.WriteLine("Страву додано до меню.");
                        break;

                    case "2":
                        string removeName = ReadLine("Яку страву видалити? ");
                        restaurant.Menu.RemoveAll(d => d.Title.Equals(removeName, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine("Страву видалено.");
                        break;

                    case "3":
                        string dishName = ReadLine("Введіть назву страви для редагування: ");
                        var dish = restaurant.Menu.FirstOrDefault(
                            d => d.Title.Equals(dishName, StringComparison.OrdinalIgnoreCase));

                        if (dish == null) { Console.WriteLine("Страву не знайдено."); break; }

                        Console.WriteLine("\nЩо саме змінити?");
                        Console.WriteLine(" 3.1 Додати інгредієнт зі списку");
                        Console.WriteLine(" 3.2 Видалити інгредієнт зі страви");
                        Console.WriteLine(" 3.3 Змінити назву страви");
                        Console.WriteLine(" 3.4 Змінити ціну");
                        Console.WriteLine(" 3.5 Змінити час приготування");
                        Console.Write("Вибір: ");
                        string op = Console.ReadLine();

                        if (op == "3.1")
                        {
                            if (!restaurant.Ingredients.Any()) { Console.WriteLine("База інгредієнтів порожня!"); break; }
                            Console.WriteLine("Виберіть номер інгредієнта:");
                            for (int i = 0; i < restaurant.Ingredients.Count; i++)
                                Console.WriteLine($"  {i + 1}. {restaurant.Ingredients[i].Name}");
                            int idx = ReadInt("Ваш вибір: ") - 1;
                            if (idx >= 0 && idx < restaurant.Ingredients.Count)
                            {
                                try
                                {
                                    dish.AddIngredient(restaurant.Ingredients[idx]);
                                    Console.WriteLine("Інгредієнт додано до страви.");
                                }
                                catch (ArgumentNullException ex)
                                {
                                    Console.WriteLine($"Помилка: {ex.Message}");
                                }
                            }
                            else Console.WriteLine("Невірний номер.");
                        }
                        else if (op == "3.2")
                        {
                            try
                            {
                                dish.RemoveIngredient(ReadLine("Назва інгредієнта для видалення: "));
                                Console.WriteLine("Інгредієнт видалено зі страви.");
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"Помилка: {ex.Message}");
                            }
                        }
                        else if (op == "3.3") dish.Title = ReadLine("Нова назва: ");
                        else if (op == "3.4") dish.Price = ReadDecimal("Нова ціна: ");
                        else if (op == "3.5") dish.PrepTime = ReadInt("Новий час (хв): ");
                        break;

                    case "4":
                        Console.WriteLine("\n--- ДЕТАЛЬНЕ МЕНЮ ---");
                        if (!restaurant.Menu.Any()) { Console.WriteLine("(меню порожнє)"); break; }
                        foreach (MenuItem item in restaurant.Menu)
                            item.PrintInfo();
                        break;

                    case "0": sub = false; break;

                    default: Console.WriteLine("Некоректний ввід."); break;
                }
            }
        }

        static void RunOrderMenu()
        {
            bool sub = true;
            while (sub)
            {
                Console.WriteLine("\n--- УПРАВЛІННЯ ЗАМОВЛЕННЯМИ ---");
                Console.WriteLine(" 1. Створити нове замовлення");
                Console.WriteLine(" 2. Видалити (скасувати) замовлення");
                Console.WriteLine(" 3. Змінити деталі замовлення");
                Console.WriteLine(" 4. Журнал усіх поточних замовлень");
                Console.WriteLine(" 0. Повернутися до головного меню");
                Console.Write("\nВибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        if (!restaurant.Menu.Any()) { Console.WriteLine("Меню порожнє! Спочатку додайте страви."); break; }

                        int table = ReadInt("Номер столика: ");
                        var newOrder = new Order { TableNumber = table };

                        bool adding = true;
                        while (adding)
                        {
                            Console.WriteLine("\nДоступне меню:");
                            for (int i = 0; i < restaurant.Menu.Count; i++)
                                Console.WriteLine($"  {i + 1}. {restaurant.Menu[i].Title} — {restaurant.Menu[i].Price} грн");

                            int dIdx = ReadInt("Оберіть страву (або 0 для завершення): ") - 1;
                            if (dIdx == -1)
                            {
                                adding = false;
                            }
                            else if (dIdx >= 0 && dIdx < restaurant.Menu.Count)
                            {
                                try
                                {
                                    newOrder.AddDish(restaurant.Menu[dIdx]);
                                    Console.WriteLine($"Додано: {restaurant.Menu[dIdx].Title}");
                                }
                                catch (ArgumentNullException ex)
                                {
                                    Console.WriteLine($"Помилка: {ex.Message}");
                                }
                            }
                            else Console.WriteLine("Невірний номер.");
                        }

                        restaurant.Orders.Add(newOrder);
                        Console.WriteLine($"Замовлення для столу №{table} оформлено! Сума: {newOrder.TotalPrice} грн");
                        break;

                    case "2":
                        int cancelTable = ReadInt("Номер столика для скасування замовлення: ");
                        restaurant.Orders.RemoveAll(o => o.TableNumber == cancelTable);
                        Console.WriteLine("Замовлення скасовано.");
                        break;

                    case "3":
                        int editTable = ReadInt("Номер столика: ");
                        var ord = restaurant.Orders.FirstOrDefault(o => o.TableNumber == editTable);

                        if (ord == null) { Console.WriteLine("Замовлення не знайдено."); break; }

                        Console.WriteLine(" 3.1 Додати страву до замовлення");
                        Console.WriteLine(" 3.2 Видалити страву із замовлення");
                        Console.WriteLine(" 3.3 Змінити номер столика");
                        Console.Write("Вибір: ");
                        string ordOp = Console.ReadLine();

                        if (ordOp == "3.1")
                        {
                            if (!restaurant.Menu.Any()) { Console.WriteLine("Меню порожнє!"); break; }
                            for (int i = 0; i < restaurant.Menu.Count; i++)
                                Console.WriteLine($"  {i + 1}. {restaurant.Menu[i].Title}");
                            int idx = ReadInt("Ваш вибір: ") - 1;
                            if (idx >= 0 && idx < restaurant.Menu.Count)
                            {
                                try
                                {
                                    ord.AddDish(restaurant.Menu[idx]);
                                    Console.WriteLine($"Додано. Нова сума: {ord.TotalPrice} грн");
                                }
                                catch (ArgumentNullException ex)
                                {
                                    Console.WriteLine($"Помилка: {ex.Message}");
                                }
                            }
                            else Console.WriteLine("Невірний номер.");
                        }
                        else if (ordOp == "3.2")
                        {
                            ord.RemoveDish(ReadLine("Назва страви для видалення: "));
                            Console.WriteLine($"Страву видалено. Нова сума: {ord.TotalPrice} грн");
                        }
                        else if (ordOp == "3.3")
                        {
                            ord.TableNumber = ReadInt("Новий номер столика: ");
                            Console.WriteLine("Номер столика оновлено.");
                        }
                        break;

                    case "4":
                        Console.WriteLine("\n--- ПОТОЧНІ ЗАМОВЛЕННЯ ---");
                        if (!restaurant.Orders.Any()) { Console.WriteLine("(замовлень немає)"); break; }
                        foreach (var o in restaurant.Orders)
                        {
                            Console.WriteLine($"\n  Стіл №{o.TableNumber} | Позицій: {o.Items.Count} | Разом: {o.TotalPrice} грн");
                            foreach (var item in o.Items)
                                Console.WriteLine($"    - {item.Dish.Title} x{item.Quantity} = {item.Subtotal} грн");
                        }
                        break;

                    case "0": sub = false; break;

                    default: Console.WriteLine("Некоректний ввід."); break;
                }
            }
        }

        static void RunSearchMenu()
        {
            bool sub = true;
            while (sub)
            {
                Console.WriteLine("\n--- ГЛОБАЛЬНИЙ ПОШУК ---");
                Console.WriteLine(" 1. Шукати по базі інгредієнтів");
                Console.WriteLine(" 2. Шукати серед активних замовлень");
                Console.WriteLine(" 0. Назад");
                Console.Write("Вибір: ");

                string s = Console.ReadLine();
                if (s == "0") { sub = false; continue; }

                string keyword = ReadLine("Введіть запит для пошуку: ");

                try
                {
                    if (s == "1")
                    {
                        var results = restaurant.Search(restaurant.Ingredients, keyword);
                        Console.WriteLine($"Знайдено {results.Count} інгредієнт(ів):");
                        results.ForEach(r => Console.WriteLine($"  - {r.Name}"));
                    }
                    else if (s == "2")
                    {
                        var results = restaurant.Search(restaurant.Orders, keyword);
                        Console.WriteLine($"Знайдено в {results.Count} замовленні(нях):");
                        results.ForEach(r => Console.WriteLine($"  - Стіл №{r.TableNumber}"));
                    }
                    else Console.WriteLine("Некоректний ввід.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка пошуку: {ex.Message}");
                }
            }
        }
    }
}