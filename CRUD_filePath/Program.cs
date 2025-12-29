using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using CRUD_filePath;

class Program
{

    //static void Main()
    //{
    //    Console.WriteLine("=== CRUD PJ ===");

    //    Console.Write("Enter your folder path to store data : ");
    //    string folderPath = Console.ReadLine();

    //    if (!Directory.Exists(folderPath))
    //    {
    //        Directory.CreateDirectory(folderPath);
    //        Console.WriteLine("Folder create successful");
    //    }

    //    Console.Write("Enter file name with ( .json ) : ");
    //    string fileName = Console.ReadLine();

    //    string filePath = Path.Combine(folderPath, fileName);

    //    if (!File.Exists(filePath)) {
    //        File.WriteAllText(filePath,"[]");
    //    }

    //    while (true)
    //    {
    //        Console.WriteLine("\n==Menu==");
    //        Console.WriteLine("1. Create User");
    //        Console.WriteLine("2. Read Users");
    //        Console.WriteLine("3. Update User");
    //        Console.WriteLine("4. Delete User");
    //        Console.WriteLine("5. Exist");

    //        Console.Write("Enter your choice : ");
    //        string choice = Console.ReadLine();

    //        switch (choice) {
    //            case "1": break;
    //            case "2": break;
    //            case "3": break;
    //            case "4": break;
    //            case "5": break;
    //        }
    //    }
    //}

    //static List<UserModel> LoadUser(string path)
    //{
    //    string json = File.ReadAllText(path);
    //    return JsonSerializer.Deserialize<List<UserModel>>(json) ?? new List<UserModel>();
    //}

    //static void SaveUser( List<UserModel> userModels ,string path) {
    //    string json = JsonSerializer.Serialize(userModels , new JsonSerializerOptions { WriteIndented = true});
    //    File.WriteAllText(path, json); 
    //}

    //static void creaateUser(string path) {
    //    var userModels = LoadUser(path);
    //    UserModel user = new UserModel();
    //    Console.Write("Enter Id : ");
    //    user.Id = int.Parse(Console.ReadLine());
    //    Console.Write("Enter Name : ");
    //    user.Name = Console.ReadLine();
    //    Console.Write("Enter Age : ");
    //    user.Age = int.Parse(Console.ReadLine());

    //    userModels.Add(user);
    //    SaveUser(userModels ,path);
    //    Console.WriteLine("User Create Successfully!");
    //}

    //static void ReadUser(string path) {

    //    var userModels = LoadUser(path);
    //    Console.WriteLine("\n--- Users List ---");
    //    foreach (var userModel in userModels) {
    //        Console.WriteLine($"Id: {userModel.Id}, Name: {userModel.Name}, Age: {userModel.Age}");
    //    }

    //}

    //static void UpdateUser(string path) {
    //    var userModles = LoadUser(path);
    //    Console.WriteLine("Enter User Id : ");
    //    int id = int.Parse(Console.ReadLine());

    //    var UserModel = userModles.FirstOrDefault(x=>x.Id == id);
    //    if (UserModel == null) {
    //        Console.Write("Enter New Name: ");
    //        UserModel.Name = Console.ReadLine();
    //        Console.Write("Enter New Age: ");
    //        UserModel.Age = int.Parse(Console.ReadLine());

    //        SaveUser(userModles,path);
    //        Console.WriteLine("UserModel Updated Successfully!");
    //    }
    //    else
    //  {
    //      Console.WriteLine("UserModel not found!");
    //  }
    //}

    //static void DeleteUser(string path) {
    //    var userModels = LoadUser(path);
    //    Console.WriteLine("Enter User Id : ");
    //    int id = int.Parse(Console.ReadLine());

    //    var UserModel = userModels.FirstOrDefault(x => x.Id == id);
    //    if (UserModel != null)
    //    {
    //        userModels.Remove(UserModel);
    //        SaveUser(userModels,path);
    //        Console.WriteLine("UserModel Deleted Successfully!");
    //    }
    //  else
    //    {
    //        Console.WriteLine("UserModel not found!");
    //    }
    //}
    static void Main()
    {
        Console.WriteLine("=== Offline CRUD Console App ===");

        // Step 1: Ask for folder path
        Console.Write("Enter folder path to store data: ");
        string folderPath = Console.ReadLine();

        // Create folder if not exists
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            Console.WriteLine("Folder created successfully!");
        }

        // Step 2: Ask for file name
        Console.Write("Enter file name (with .json): ");
        string fileName = Console.ReadLine();

        // Full file path
        string filePath = Path.Combine(folderPath, fileName);

        // Create file if not exists
        if (!File.Exists(filePath))
            File.WriteAllText(filePath, "[]"); // Empty JSON array for CRUD

        // Main menu
        while (true)
        {
            Console.WriteLine("\n=== Menu ===");
            Console.WriteLine("1. Create UserModel");
            Console.WriteLine("2. Read UserModels");
            Console.WriteLine("3. Update UserModel");
            Console.WriteLine("4. Delete UserModel");
            Console.WriteLine("5. Exit");
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateUserModel(filePath); break;
                case "2": ReadUserModels(filePath); break;
                case "3": UpdateUserModel(filePath); break;
                case "4": DeleteUserModel(filePath); break;
                case "5": return;
                default: Console.WriteLine("Invalid choice!\n"); break;
            }
        }
    }

    // Load UserModels
    static List<UserModel> LoadUserModels(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<UserModel>>(json) ?? new List<UserModel>();
    }

    // Save UserModels
    static void SaveUserModels(List<UserModel> UserModels, string path)
    {
        string json = JsonSerializer.Serialize(UserModels, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    // Create
    static void CreateUserModel(string path)
    {
        var UserModels = LoadUserModels(path);
        UserModel UserModel = new UserModel();
        Console.Write("Enter Id: ");
        UserModel.Id = int.Parse(Console.ReadLine());
        Console.Write("Enter Name: ");
        UserModel.Name = Console.ReadLine();
        Console.Write("Enter Age: ");
        UserModel.Age = int.Parse(Console.ReadLine());

        UserModels.Add(UserModel);
        SaveUserModels(UserModels, path);
        Console.WriteLine("UserModel Added Successfully!");
    }

    // Read
    static void ReadUserModels(string path)
    {
        var UserModels = LoadUserModels(path);
        Console.WriteLine("\n--- UserModel List ---");
        foreach (var UserModel in UserModels)
        {
            Console.WriteLine($"Id: {UserModel.Id}, Name: {UserModel.Name}, Age: {UserModel.Age}");
        }
    }

    // Update
    static void UpdateUserModel(string path)
    {
        var UserModels = LoadUserModels(path);
        Console.Write("Enter Id to Update: ");
        int id = int.Parse(Console.ReadLine());

        var UserModel = UserModels.Find(u => u.Id == id);
        if (UserModel != null)
        {
            Console.Write("Enter New Name: ");
            UserModel.Name = Console.ReadLine();
            Console.Write("Enter New Age: ");
            UserModel.Age = int.Parse(Console.ReadLine());

            SaveUserModels(UserModels, path);
            Console.WriteLine("UserModel Updated Successfully!");
        }
        else
        {
            Console.WriteLine("UserModel not found!");
        }
    }

    // Delete
    static void DeleteUserModel(string path)
    {
        var UserModels = LoadUserModels(path);
        Console.Write("Enter Id to Delete: ");
        int id = int.Parse(Console.ReadLine());

        var UserModel = UserModels.Find(u => u.Id == id);
        if (UserModel != null)
        {
            UserModels.Remove(UserModel);
            SaveUserModels(UserModels, path);
            Console.WriteLine("UserModel Deleted Successfully!");
        }
        else
        {
            Console.WriteLine("UserModel not found!");
        }
    }
}
