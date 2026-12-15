using FVTC.Utility;
using JAF.ProofingBox.BL.Models;
using Newtonsoft.Json;

internal class UIProgram
{
    private static async Task Main(string[] args)
    {
        //Local API address
        string apiAddress = "https://localhost:7213/api/";
        //Remote API address
        //string apiAddress = "https://bigprojectapi-.azurewebsites.net/api/";
        ApiClient apiClient = new ApiClient(apiAddress);

        try
        {
            string operation = DrawMenu();

            while (operation != "x")
            {
                switch (operation)
                {
                    case "a":
                        //Auth Test Pass
                        try
                        {
                            var result = apiClient.Authenticate("admin", "admin");
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate: {result}");
                            Console.WriteLine($"Token: {apiClient.Token}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate failed: {ex.Message}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "b":
                        //Auth Test Fail
                        try
                        {
                            var result = apiClient.Authenticate("admin", "wrongpass");
                            Console.WriteLine($"Authenticate: {result}");
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate failed: {ex.Message}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "c":
                        //Load Users
                        getUsers(apiClient);
                        break;
                    
                    case "e":
                        //Load Customers
                        getRecipes(apiClient);
                        break;
                    case "f":
                        //Load Foods
                        getIngredients(apiClient);
                        break;
                    case "x":
                        //Exit
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
                operation = DrawMenu();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    private static string DrawMenu()
    {
        Console.WriteLine("Select an operation:");
        Console.WriteLine("Auth Test Pass (a)");
        Console.WriteLine("Auth Test Fail (b)");
        Console.WriteLine("Load Users (c)");
        Console.WriteLine("Load Recipes (e)");
        Console.WriteLine("Load Ingredients (f)");
        Console.WriteLine("Exit (x)");

        string operation = Console.ReadLine()!;
        return operation;
    }

    private static void getUsers(ApiClient apiClient)
    {
        getEntities<User>(apiClient, "Username");
    }

    private static void getRecipes(ApiClient apiClient)
    {
        getEntities<Recipe>(apiClient, "Name");
    }

    private static void getIngredients(ApiClient apiClient)
    {
        getEntities<Ingredient>(apiClient, "Description");
    }

    private static void getEntities<T>(ApiClient apiClient, string displayField)
    {
        try
        {
            var entities = apiClient.GetList<T>(typeof(T).Name);
            entities.ForEach(e => Console.WriteLine(e?.GetType().GetProperty(displayField)?.GetValue(e, null)?.ToString()));
            Console.WriteLine();
            //Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}