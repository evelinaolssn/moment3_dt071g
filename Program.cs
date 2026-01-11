using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Console application where the user can add, remove and view loaded guestbook entries

// List that stores all guestbook entries
List<GuestBookEntry> entries = new List<GuestBookEntry>();
string filePath = "guestbook.json";

// Load saved entries from json-file if it exists or new list if not existing
if (File.Exists(filePath))
{
    try
    {
        string json = File.ReadAllText(filePath);
        var loaded = JsonSerializer.Deserialize<List<GuestBookEntry>>(json);
        if (loaded != null)
        {
            entries = loaded;
        }
    }
    catch
    {
        entries = new List<GuestBookEntry>();
    }
}

// Loop for main menu 
while (true)
{
    Console.Clear();
    Console.WriteLine("EVELINAS GÄSTBOK\n");

    // Displays guestbook entries or a message if no entries exist
    if (entries.Count == 0)
    {
        Console.WriteLine("Inga inlägg ännu.\n");
    }
    else
    {
        for (int i = 0; i < entries.Count; i++)
        {
            Console.WriteLine($"{i}. {entries[i].Owner}: {entries[i].Message}");
        }
        Console.WriteLine();
    }

    Console.WriteLine("1. Lägg till inlägg");
    Console.WriteLine("2. Ta bort inlägg");
    Console.WriteLine("X. Avsluta");

    string? choice = Console.ReadLine();

    // Exit application
    if (choice?.ToUpper() == "X")
    {
        break;
    }

    // Add a new guestbook entry
    if (choice == "1")
    {
        Console.Write("Ägare: ");
        string? owner = Console.ReadLine();

        Console.Write("Meddelande: ");
        string? message = Console.ReadLine();

        // Error message if input is missing 
        if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("Ägare och meddelande får inte vara tomma");
            Console.WriteLine("Tryck Enter för att fortsätta");
            Console.ReadLine();
        }
        else
        {
            entries.Add(new GuestBookEntry
            {
                Owner = owner,
                Message = message
            });

            // Save updated guestbook entries to JSON-file
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(entries, options);
                File.WriteAllText(filePath, json);
            }
            catch
            {
                Console.WriteLine("Kunde inte spara till fil.");
            }

            Console.WriteLine("Inlägget har lagts till");
        }
    }

    // Remove a guestbook entry
    if (choice == "2")
    {
        // Check if there are any entries to remove
        if (entries.Count == 0)
        {
            Console.WriteLine("Det finns inga inlägg att ta bort.");
            Console.WriteLine("Tryck Enter för att fortsätta");
            Console.ReadLine();
            continue;
        }

        // Ask user for index of entry to remove
        Console.Write("Ange index på inlägget som ska tas bort: ");
        string? indexInput = Console.ReadLine();

        if (!int.TryParse(indexInput, out int index) || index < 0 || index >= entries.Count)
        {
            Console.WriteLine("Ogiltigt index.");
        }
        else
        {
            entries.RemoveAt(index);

            // Save updated guestbook to JSON-file
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(entries, options);
                File.WriteAllText(filePath, json);
            }
            catch
            {
                Console.WriteLine("Kunde inte spara till fil.");
            }

            Console.WriteLine("Inlägget har tagits bort.");
        }

        Console.WriteLine("Tryck Enter för att fortsätta");
        Console.ReadLine();
    }
}