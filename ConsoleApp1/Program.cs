using System;
using System.Collections.Generic;   // work with List
using System.Reflection;
using System.IO;    // work with file
using System.Text.Json;
using System.ComponentModel.Design; // work with json

class App
{
    Dictionary<int, string> menu = new Dictionary<int, string> { { 1, "add" }, { 2, "view" }, { 3, "remove" }, { 4, "exit" } };
    Todo todo = new Todo();
    bool loop_flag = true;

    public App()
    {
        do
        {
            display_menu();
            int option = get_choice();
            process_user_choice(option);
        }
        while (loop_flag);
    }

    public int get_choice()
    {
        do
        {
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int option) && menu.Keys.Contains(option))
            {
                return option;
            }
            Console.WriteLine("invalid choice, try again");
            display_menu();
        }
        while (true);
    }

    void display_menu()
    {
        Console.WriteLine();
        foreach (var item in menu)
        {
            Console.WriteLine($"{item.Key}. {item.Value}");
        }
    }

    void process_user_choice(int option)
    {
        switch (option)
        {
            case 1:
                todo.add_task();
                break;
            case 2:
                todo.view_tasks();
                break;
            case 3:
                todo.remove_task();
                break;
            case 4:
                loop_flag = false;
                break;
        }
    }
}

class Todo
{
    DataBase db;

    public Todo()
    {
        string db_path = "db.json";
        db = new DataBase(db_path);
    }

    public void add_task()
    {
        if (!new Task().create(out Task task))
            return;
        List<Task> data = this.db.load();
        data.Add(task);
        this.db.save(data);
    }

    public void view_tasks()
    {
        List<Task> data = this.db.load();
        if (data.Count == 0)
        {
            Console.WriteLine("no tasks added yet!");
        }
        else
        {
            int row = 1;

            foreach (Task task in data)
            {
                Console.WriteLine();
                Console.WriteLine($"{row}.");
                task.display();
                row += 1;
            }
        }
    }

    public bool get_choice(List<int> options, string message, out int choice)
    {
        Console.WriteLine();
        do
        {
            Console.WriteLine(message);
            string input = Console.ReadLine() ?? "";
            if (input == "halt")
            {
                choice = -1;
                return false;
            }
            if (int.TryParse(input, out choice) && options.Contains(choice))
            {
                return true;
            }
            Console.WriteLine("invalid choice, try again");
        }
        while (true);
    }

    public void remove_task()
    {
        List<Task> data = this.db.load();
        if (data.Count == 0)
        {
            Console.WriteLine("no task added yet, so nothing can be deleted");
        }
        else
        {
            view_tasks();
            List<int> options = new List<int>();
            for (int i = 1; i <= data.Count; i++)
            {
                options.Add(i);
            }

            string message = "enter task number to delete(enter halt to cancel):";
            if (!get_choice(options, message, out int choice))
                return;
            else
            {
                // update: destroy Task object, its no longer needed
                data.RemoveAt(choice - 1);
                this.db.save(data);
            }
        }
    }
}

class DataBase
{
    string db_path;

    public DataBase(string db_path)
    {
        this.db_path = db_path;
    }

    public void save(List<Task> data)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonstring = JsonSerializer.Serialize(data, options);
        File.WriteAllText(this.db_path, jsonstring);
    }

    public List<Task> load()
    {
        if (!File.Exists(this.db_path)) return new List<Task>();

        string jsonString = File.ReadAllText(this.db_path);
        if (string.IsNullOrWhiteSpace(jsonString))
        {
            return new List<Task>();
        }
        return JsonSerializer.Deserialize<List<Task>>(jsonString) ?? new List<Task>();
    }
}

class Task
{
    public string title { get; set; }
    public string details { get; set; }
    public DateTime date_added { get; set; }

    public Task()   // dont touch this parametrless constructor, it is used by json
    {

    }

    public bool create(out Task task)
    {
        task = this;

        if (!_get_title())
        {
            return false;
        }

        if (!_get_details())
        {
            return false;
        }
        
        date_added = DateTime.Now;

        return true;
    }

    public void display()
    {
        Console.WriteLine($"title: {title}\ndetails: {details}\ndate added: {date_added}");
    }

    bool _get_title()
    {
        do
        {
            Console.WriteLine("enter title(enter halt to cancel): ");
            string title = Console.ReadLine() ?? "";
            if (title == "halt")
                return false;
            if (title != "")
            {
                this.title = title;
                return true;
            }
            Console.WriteLine("title cant be empty, try again");
        }
        while (true);
    }

    bool _get_details()
    {
        do
        {
            Console.WriteLine("enter details(enter back to re-enter title or halt to cancel): ");
            string details = Console.ReadLine() ?? "";
            if(details=="halt")
            {
                return false;
            }
            if (details == "back")
            {
                if (!_get_title())
                    return false;
                else
                    continue;
            }
            this.details = details;
            return true;
        }
        while (true);

    }
}

class Program
{
    static void Main(string[] args)
    {
        App app = new App();
    }
}