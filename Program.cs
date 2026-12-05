using System;
using System.IO;
using System.Text.RegularExpressions;

class FileSearch
{
    public static void Search(string fileName, int choice)
    {
        if (!File.Exists(fileName))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text = File.ReadAllText(fileName);
        string[] sentences = Regex.Split(text, @"(?<=[.!?])\s+");

        foreach (string sentence in sentences)
        {
            bool found = false;

            if (choice == 1 && Regex.IsMatch(sentence, "[a-z]"))
                found = true;

            if (choice == 2 && Regex.IsMatch(sentence, "[0-9]"))
                found = true;

            if (choice == 3 && Regex.IsMatch(sentence, "[A-Z]"))
                found = true;

            if (found)
                Console.WriteLine(sentence);
        }
    }
}
class FakeUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
}

class FakeUserGenerator
{
    private Random random = new Random();

    private string[] names = { "Ivan", "Alex", "John", "Mark", "David" };
    private string[] surnames = { "Smith", "Brown", "Wilson", "Taylor", "Miller" };
    private string[] streets = { "Main Street", "Green Street", "Park Avenue", "Oak Street" };

    public FakeUser Generate()
    {
        FakeUser user = new FakeUser();

        user.FirstName = names[random.Next(names.Length)];
        user.LastName = surnames[random.Next(surnames.Length)];
        user.Phone = "+380" + random.Next(100000000, 999999999);
        user.Email = user.FirstName.ToLower() + random.Next(1, 1000) + "@gmail.com";
        user.Address = random.Next(1, 200) + " " + streets[random.Next(streets.Length)];

        return user;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose search type:");
        Console.WriteLine("1 - Sentences with lowercase English letters");
        Console.WriteLine("2 - Sentences with numbers");
        Console.WriteLine("3 - Sentences with uppercase English letters");

        int choice = int.Parse(Console.ReadLine());

        FileSearch.Search("text.txt", choice);

        Console.WriteLine("\nHow many fake users to generate?");
        int count = int.Parse(Console.ReadLine());

        FakeUserGenerator generator = new FakeUserGenerator();

        for (int i = 0; i < count; i++)
        {
            FakeUser user = generator.Generate();

            Console.WriteLine("\nUser " + (i + 1));
            Console.WriteLine("Name: " + user.FirstName);
            Console.WriteLine("Surname: " + user.LastName);
            Console.WriteLine("Phone: " + user.Phone);
            Console.WriteLine("Email: " + user.Email);
            Console.WriteLine("Address: " + user.Address);
        }
    }
}
