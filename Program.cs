using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("*** Створюємо об'єкт типу ResearchTeam з непорожнім списком елементів ***");
        ResearchTeam team = new ResearchTeam("Легенди футболу", "FIFA", 777, TimeFrame.Long);
        
        Person p1 = new Person("Андрій", "Шевченко", new DateTime(1976, 9, 29));
        Person p2 = new Person("Кріштіану", "Роналду", new DateTime(1985, 2, 5));
        team.AddParticipants(p1, p2);

        team.AddPapers(
            new Paper("Бомбардирські рекорди Ліги Чемпіонів", p2, new DateTime(2023, 5, 10)),
            new Paper("Еволюція тактики 2000-х", p1, new DateTime(2021, 8, 24))
        );

        Console.WriteLine("--- Оригінал ---");
        Console.WriteLine(team.ToString());

        Console.WriteLine();
        Console.WriteLine("*** Створюємо повну копію об'єкту за допомогою серіалізації (DeepCopy) ***");
        ResearchTeam teamCopy = (ResearchTeam)team.DeepCopy();
        Console.WriteLine("--- Копія ---");
        Console.WriteLine(teamCopy.ToString());

        Console.WriteLine();
        Console.WriteLine("*** Пропонуємо користувачу ввести ім'я файлу ***");
        Console.Write("Введіть ім'я файлу (наприклад data.json): ");
        string filename = Console.ReadLine() ?? string.Empty;
        
        if (string.IsNullOrWhiteSpace(filename)) 
        {
            filename = "data.json";
        }
        else
        {
            filename = Path.ChangeExtension(filename, ".json");
        }

        if (!File.Exists(filename))
        {
            Console.WriteLine($"Файл не існує. Створюємо новий файл {filename}...");
            team.Save(filename);
        }
        else
        {
            Console.WriteLine($"Файл існує. Викликаємо метод Load для ініціалізації даними з файлу {filename}...");
            team.Load(filename);
        }

        Console.WriteLine();
        Console.WriteLine("*** Виводимо об'єкт ResearchTeam ***");
        Console.WriteLine(team.ToString());

        Console.WriteLine();
        Console.WriteLine("*** Для цього ж об'єкту спочатку викликаємо AddFromConsole(), потім Save() ***");
        team.AddFromConsole();
        team.Save(filename);
        
        Console.WriteLine();        
        Console.WriteLine("*** Виводимо об'єкт ResearchTeam ***");
        Console.WriteLine(team.ToString());

        Console.WriteLine();
        Console.WriteLine("*** Викликаємо послідовно статичний Load, AddFromConsole, статичний Save ***");
        ResearchTeam.Load(filename, team);
        team.AddFromConsole();
        ResearchTeam.Save(filename, team);

        Console.WriteLine();
        Console.WriteLine("*** Виводимо об'єкт ResearchTeam ***");
        Console.WriteLine(team.ToString());
    }
}