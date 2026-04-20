using System;
using System.Collections.Generic;

class Program
{
    // العربية بتاعت الشراء - List عشان نقدر نتحكم فيها بسهولة
    static List<string> cart = new List<string>();

    // Stack عشان نعمل Undo للآخر عملية
    static Stack<(string action, string item)> history = new Stack<(string, string)>();

    static void Main()
    {
        Console.Title = "My Shopping System";

        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddItem();
                    break;

                case "2":
                    ViewCart();
                    break;

                case "3":
                    RemoveItem();
                    break;

                case "4":
                    Checkout();
                    break;

                case "5":
                    UndoLastAction();
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("\nBye! See you next time :)");
                    break;

                default:
                    Console.WriteLine("\nWrong choice, try again.");
                    break;
            }

            Console.WriteLine();
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== Shopping System ===");
        Console.WriteLine("1. Add Item");
        Console.WriteLine("2. View Cart");
        Console.WriteLine("3. Remove Item");
        Console.WriteLine("4. Checkout");
        Console.WriteLine("5. Undo Last Action");
        Console.WriteLine("6. Exit");
        Console.Write("Choose: ");
    }

    static void AddItem()
    {
        Console.Write("\nEnter item name: ");
        string item = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(item))
        {
            Console.WriteLine("Item name can't be empty!");
            return;
        }

        cart.Add(item);
        history.Push(("add", item));

        Console.WriteLine($"'{item}' added to cart.");
    }

    static void ViewCart()
    {
        Console.WriteLine("\n--- Your Cart ---");

        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        for (int i = 0; i < cart.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {cart[i]}");
        }

        Console.WriteLine($"\nTotal items: {cart.Count}");
    }

    static void RemoveItem()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("\nNothing to remove, cart is empty.");
            return;
        }

        ViewCart();

        Console.Write("\nEnter item number to remove: ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int num) || num < 1 || num > cart.Count)
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        string removed = cart[num - 1];
        cart.RemoveAt(num - 1);
        history.Push(("remove", removed));

        Console.WriteLine($"'{removed}' removed from cart.");
    }

    static void Checkout()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("\nCart is empty, nothing to checkout.");
            return;
        }

        Console.WriteLine("\n--- Order Summary ---");

        foreach (string item in cart)
        {
            Console.WriteLine($"- {item}");
        }

        Console.WriteLine($"\nTotal: {cart.Count} item(s)");
        Console.Write("Confirm order? (y/n): ");

        string confirm = Console.ReadLine();

        if (confirm?.ToLower() == "y")
        {
            cart.Clear();
            history.Clear();
            Console.WriteLine("Order placed! Thanks for shopping.");
        }
        else
        {
            Console.WriteLine("Order cancelled.");
        }
    }

    static void UndoLastAction()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("\nNothing to undo.");
            return;
        }

        var last = history.Pop();

        if (last.action == "add")
        {
            // لو آخر عملية كانت إضافة، نشيل الآيتم
            cart.Remove(last.item);
            Console.WriteLine($"Undo: removed '{last.item}' from cart.");
        }
        else if (last.action == "remove")
        {
            // لو آخر عملية كانت حذف، نضيف الآيتم تاني
            cart.Add(last.item);
            Console.WriteLine($"Undo: '{last.item}' added back to cart.");
        }
    }
}
