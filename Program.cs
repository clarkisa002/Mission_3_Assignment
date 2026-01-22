using System;
using System.Collections.Generic;

namespace FoodBankInventory
{
    /// <summary>
    /// Main class that controls the flow of the Food Bank Inventory System.
    /// Provides a menu-driven interface for managing food items.
    /// </summary>
    class Program
    {
        // List to store all food items in the inventory
        static List<FoodItem> inventory = new List<FoodItem>();

        /// <summary>
        /// Main entry point of the program.
        /// Displays the menu and processes user choices.
        /// </summary>
        static void Main(string[] args)
        {
            bool running = true;

            Console.WriteLine("========================================");
            Console.WriteLine("  Welcome to the Food Bank Inventory System");
            Console.WriteLine("========================================\n");

            while (running)
            {
                DisplayMenu();
                int choice = GetMenuChoice();

                switch (choice)
                {
                    case 1:
                        AddFoodItem();
                        break;
                    case 2:
                        DeleteFoodItem();
                        break;
                    case 3:
                        PrintInventory();
                        break;
                    case 4:
                        running = false;
                        Console.WriteLine("\nThank you for using the Food Bank Inventory System!");
                        Console.WriteLine("Goodbye!");
                        break;
                }
            }
        }

        /// <summary>
        /// Displays the main menu options to the user.
        /// </summary>
        static void DisplayMenu()
        {
            Console.WriteLine("\n--- Main Menu ---");
            Console.WriteLine("1. Add Food Item");
            Console.WriteLine("2. Delete Food Item");
            Console.WriteLine("3. Print List of Current Food Items");
            Console.WriteLine("4. Exit the Program");
            Console.Write("\nPlease select an option (1-4): ");
        }

        /// <summary>
        /// Gets and validates the user's menu choice.
        /// </summary>
        /// <returns>A valid menu choice (1-4)</returns>
        static int GetMenuChoice()
        {
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
            {
                Console.Write("Invalid choice. Please enter a number between 1 and 4: ");
            }
            return choice;
        }

        /// <summary>
        /// Prompts the user for food item details and adds a new item to the inventory.
        /// Includes validation for all input fields.
        /// </summary>
        static void AddFoodItem()
        {
            Console.WriteLine("\n--- Add New Food Item ---");

            // Get food item name
            Console.Write("Enter food item name: ");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Name cannot be empty. Please enter a valid name: ");
                name = Console.ReadLine();
            }

            // Get food item category
            Console.Write("Enter category (e.g., Canned Goods, Dairy, Produce): ");
            string category = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(category))
            {
                Console.Write("Category cannot be empty. Please enter a valid category: ");
                category = Console.ReadLine();
            }

            // Get quantity with validation
            Console.Write("Enter quantity: ");
            int quantity;
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
            {
                Console.Write("Invalid quantity. Please enter a non-negative number: ");
            }

            // Get expiration date with validation
            Console.Write("Enter expiration date (MM/DD/YYYY): ");
            DateTime expirationDate;
            while (!DateTime.TryParse(Console.ReadLine(), out expirationDate))
            {
                Console.Write("Invalid date format. Please enter date as MM/DD/YYYY: ");
            }

            // Create new food item and add to inventory
            FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
            inventory.Add(newItem);

            Console.WriteLine($"\nSuccess! '{name}' has been added to the inventory.");

            // Warn if adding an expired item
            if (newItem.IsExpired())
            {
                Console.WriteLine("WARNING: This item is already expired!");
            }
            else if (newItem.IsExpiringSoon(7))
            {
                Console.WriteLine("NOTE: This item will expire within 7 days.");
            }
        }

        /// <summary>
        /// Displays the inventory and allows the user to select an item to delete.
        /// Includes validation for the selection.
        /// </summary>
        static void DeleteFoodItem()
        {
            Console.WriteLine("\n--- Delete Food Item ---");

            if (inventory.Count == 0)
            {
                Console.WriteLine("The inventory is empty. No items to delete.");
                return;
            }

            // Display numbered list of items
            Console.WriteLine("\nCurrent Inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {inventory[i]}");
            }

            // Get user selection
            Console.Write($"\nEnter the number of the item to delete (1-{inventory.Count}), or 0 to cancel: ");
            int selection;
            while (!int.TryParse(Console.ReadLine(), out selection) || selection < 0 || selection > inventory.Count)
            {
                Console.Write($"Invalid selection. Please enter a number between 0 and {inventory.Count}: ");
            }

            // Process deletion
            if (selection == 0)
            {
                Console.WriteLine("Deletion cancelled.");
            }
            else
            {
                string deletedItemName = inventory[selection - 1].Name;
                inventory.RemoveAt(selection - 1);
                Console.WriteLine($"\nSuccess! '{deletedItemName}' has been removed from the inventory.");
            }
        }

        /// <summary>
        /// Prints all food items currently in the inventory.
        /// Shows a message if the inventory is empty.
        /// </summary>
        static void PrintInventory()
        {
            Console.WriteLine("\n============================================");
            Console.WriteLine("       FOOD BANK INVENTORY LIST");
            Console.WriteLine("============================================");

            if (inventory.Count == 0)
            {
                Console.WriteLine("\nThe inventory is empty.");
                return;
            }

            // Lists to track expired and expiring items
            List<FoodItem> expiredItems = new List<FoodItem>();
            List<FoodItem> expiringSoonItems = new List<FoodItem>();

            // Display each item with clear formatting
            Console.WriteLine("\n{0,-5} {1,-20} {2,-15} {3,-10} {4,-15} {5}",
                "#", "ITEM NAME", "CATEGORY", "QTY", "EXPIRES", "STATUS");
            Console.WriteLine(new string('-', 80));

            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                string status = "";

                if (item.IsExpired())
                {
                    status = "** EXPIRED **";
                    expiredItems.Add(item);
                }
                else if (item.IsExpiringSoon(7))
                {
                    status = "Expiring Soon";
                    expiringSoonItems.Add(item);
                }
                else
                {
                    status = "Good";
                }

                Console.WriteLine("{0,-5} {1,-20} {2,-15} {3,-10} {4,-15} {5}",
                    i + 1,
                    item.Name,
                    item.Category,
                    item.Quantity,
                    item.ExpirationDate.ToString("MM/dd/yyyy"),
                    status);
            }

            Console.WriteLine(new string('-', 80));

            // Display summary with item names
            Console.WriteLine($"\nTotal Items in Inventory: {inventory.Count}");

            // Show expired items by name
            if (expiredItems.Count > 0)
            {
                Console.WriteLine("\n*** WARNING: EXPIRED ITEMS (Please Remove!) ***");
                foreach (FoodItem item in expiredItems)
                {
                    Console.WriteLine($"   - {item.Name} (Qty: {item.Quantity}) - Expired: {item.ExpirationDate:MM/dd/yyyy}");
                }
            }

            // Show expiring soon items by name
            if (expiringSoonItems.Count > 0)
            {
                Console.WriteLine("\n*** ATTENTION: Items Expiring Within 7 Days ***");
                foreach (FoodItem item in expiringSoonItems)
                {
                    int daysLeft = (item.ExpirationDate - DateTime.Now).Days;
                    Console.WriteLine($"   - {item.Name} (Qty: {item.Quantity}) - Expires in {daysLeft} day(s)");
                }
            }

            Console.WriteLine();
        }
    }
}