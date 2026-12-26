using System;
using System.Globalization;

namespace Praktos5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Виртуальная кошка.\n");

            int age = ReadInt("Введите возраст кошки (в годах): ");

            Cat cat = new Cat(age);

            Console.Write("Дайте кошке имя: ");
            string name = Console.ReadLine();
            if (!cat.SetNameOnce(name))
                Console.WriteLine("Имя уже было задано — сменить его нельзя.");

            Console.WriteLine($"\nУ вас появилась кошка {cat.Name}, возраст {cat.Age} г.");
            Console.WriteLine($"Здоровье: {cat.Health}, настроение: {cat.Mood}, окрас: {cat.Color}.\n");

            while (cat.Health > 0)
            {
                Console.WriteLine(new string('-', 50));
                Console.WriteLine($"Текущее состояние: здоровье = {cat.Health}, настроение = {cat.Mood}, окрас = {cat.Color}.");
                Console.WriteLine("Что сделать с питомцем?");
                Console.WriteLine("  1 — покормить");
                Console.WriteLine("  2 — поиграть");
                Console.WriteLine("  3 — наказать");
                Console.WriteLine("  0 — узнать возраст и окрас");
                int choice = ReadInt("Ваш выбор: ");

                switch (choice)
                {
                    case 1:
                        int food = ReadInt("Сколько единиц еды дать? ");
                        cat.Feed(food);
                        break;

                    case 2:
                        int moodCount = ReadInt("Сколько единиц настроения подарить игрой? ");
                        cat.Play(moodCount);
                        break;

                    case 3:
                        int hit = ReadInt("С какой силой наказать? ");
                        cat.Punish(hit);
                        break;

                    case 0:
                        Console.WriteLine($"Возраст кошки: {cat.Age} г. Окрас: {cat.Color}.");
                        break;

                    default:
                        Console.WriteLine("Нет такого пункта меню.");
                        break;
                }

                Console.WriteLine($"Окрас кошки сейчас: {cat.Color}.");
            }

            Console.WriteLine("\nЗдоровье кошки упало до нуля и ниже... Игра окончена.");
            Console.WriteLine("\nНажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
            }
        }
    }

    internal class Cat
    {
        private bool isNameSet;
        public string Name { get; private set; }

        public int Age { get; }

        public int Health { get; private set; }
        public int Mood { get; private set; }

        public string Color
        {
            get
            {
                if (Health < 0)
                    return "белый";
                if (Health > 0)
                    return "зелёный";
                return "неопределённый";
            }
        }

        public Cat(int age)
        {
            Age = age;
            Health = 10;
            Mood = 30;
        }

        public bool SetNameOnce(string newName)
        {
            if (isNameSet || string.IsNullOrWhiteSpace(newName))
                return false;

            Name = newName;
            isNameSet = true;
            return true;
        }

        public void Feed(int foodCount)
        {
            if (foodCount <= 0)
            {
                Console.WriteLine("Количество еды должно быть положительным.");
                return;
            }

            Health += foodCount;
            Mood += foodCount / 2;

            Console.WriteLine($"Вы покормили {Name ?? "кошку"}: здоровье +{foodCount}, настроение +{foodCount / 2}.");
            AfterAction();
        }

        public void Punish(int hit)
        {
            if (hit <= 0)
            {
                Console.WriteLine("Сила наказания должна быть положительной.");
                return;
            }

            Health -= hit;
            Mood -= hit * 2;

            Console.WriteLine($"Вы наказали {Name ?? "кошку"}: здоровье -{hit}, настроение -{hit * 2}.");
            AfterAction();
        }

        public void Play(int moodCount)
        {
            if (moodCount <= 0)
            {
                Console.WriteLine("Величина настроения должна быть положительной.");
                return;
            }

            Mood += moodCount;

            Console.WriteLine($"Вы поиграли с {Name ?? "кошкой"}: настроение +{moodCount}.");
            AfterAction();
        }

        private void AfterAction()
        {
            if (Mood > 50)
                Console.WriteLine($"{Name ?? "Кошка"} довольно мурлыкает: Мррр-мррр!");
            else if (Mood < 0)
                Console.WriteLine($"{Name ?? "Кошка"} обижена и нагадила в тапки!");
        }
    }
}