using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GOZE_FinalProject_DisneyMCT
{
    internal class Program
    {
        class DisneyCharacterTrackingSystem
            {
            static Dictionary<string, string> Movies = new Dictionary<string, string>();
            static Dictionary<string, string> Roles = new Dictionary<string, string>();
            static Dictionary<string, string> Quotes = new Dictionary<string, string>();

            static readonly List<string> ValidRoles = new List<string>()
            {
                "Protagonist", "Antagonist", "Sidekick", "Supporting"
            };

        static void Main()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("----DISNEY MOVIE CHARACTER TRACKING SYSTEM----");
                Console.WriteLine("1. DISPLAY ALL CHARACTER/S ");
                Console.WriteLine("2. ADD NEW CHARACTER");
                Console.WriteLine("3. EDIT CHARACTER");
                Console.WriteLine("4. REMOVE CHARACTER");
                Console.WriteLine("5. SEARCH CHARACTER");
                Console.WriteLine("6. EXIT");

                Console.Write("\nSelect an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": DisplayAllCharacters(); 
                                break;
                    case "2": AddCharacter(); 
                                break;
                    case "3": EditCharacter(); 
                                break;
                    case "4": RemoveCharacter(); 
                                break;
                    case "5": SearchCharacter(); 
                                break;
                    case "6": running = ExitSystem(); 
                                break;
                    default:

                        Console.WriteLine("\nInvalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        static void DisplayAllCharacters()      //1. DISPLAY CHARACTER
        {
            if (Movies.Count == 0)
            {
                Console.WriteLine("No characters found in the system.");
                Pause();
                return;
            }

            Console.WriteLine("DISNEY CHARACTER LIST:\n");

            foreach (var entry in Movies)
            {
                string name = entry.Key;

                Console.WriteLine($"Character Name:\t\t{name}");
                Console.WriteLine($"Movie Title:\t\t{Movies[name]}");
                Console.WriteLine($"Role:\t\t\t{Roles[name]}");
                Console.WriteLine($"Signature Quote:\t{Quotes[name]}\n");
            }
        }

        static void AddCharacter()      //2. ADD CHARACTER
        {
            Console.WriteLine("ADD NEW CHARACTER\n");

            Console.Write("Enter Character Name: ");
            string name = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Character name cannot be empty.");
                Pause();
                return;
            }

            if (Movies.ContainsKey(name))
            {
                Console.WriteLine("Character already exists!");
                Pause();
                return;
            }

            Console.Write("Enter Movie Title: ");
            string movie = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(movie))
            {
                Console.WriteLine("Movie title cannot be empty.");
                Pause();
                return;
            }

            Console.Write("Enter Role [Protagonist], [Antagonist], [Sidekick], [Supporting]: ");
            string role = Console.ReadLine().Trim();

            if (!ValidRoles.Contains(role))
            {
                Console.WriteLine("Invalid role. Allowed roles are:");
                Console.WriteLine(string.Join(", ", ValidRoles));
                Pause();
                return;
            }

            Console.Write("Enter Signature Quote: ");
            string quote = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(quote))
            {
                Console.WriteLine("Quote cannot be empty.");
                Pause();
                return;
            }

            Movies[name] = movie;
            Roles[name] = role;
            Quotes[name] = quote;

            Console.WriteLine("\nCharacter added successfully!");
        }

        static void EditCharacter()         //3. EDIT CHARACTER
        {
            Console.Clear();
            Console.WriteLine("EDIT CHARACTER\n");

            Console.Write("Enter the Character Name to edit: ");
            string name = Console.ReadLine().Trim();

            if (!Movies.ContainsKey(name))
            {
                Console.WriteLine("Character not found.");
                Pause();
                return;
            }

            Console.WriteLine("\nEditing: " + name);
            Console.WriteLine("Leave field empty to keep current value.");

            Console.Write($"Movie Title ({Movies[name]}): ");
            string newMovie = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(newMovie))
                Movies[name] = newMovie;

            Console.Write($"Role ({Roles[name]}): ");
            string newRole = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(newRole))
            {
                if (!ValidRoles.Contains(newRole))
                {
                    Console.WriteLine("Invalid role. Update cancelled.");
                    Pause();
                    return;
                }
                Roles[name] = newRole;
            }

            Console.Write($"Quote ({Quotes[name]}): ");
            string newQuote = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(newQuote))
                Quotes[name] = newQuote;

            Console.WriteLine("\nCharacter updated successfully!");
            Pause();
        }

        static void RemoveCharacter()       //4. REMOVE CHARACTER
        {
            Console.WriteLine("REMOVE CHARACTER\n");

            Console.Write("Enter Character Name to remove: ");
            string name = Console.ReadLine().Trim();

            if (!Movies.ContainsKey(name))
            {
                Console.WriteLine("Character not found.");
                Pause();
                return;
            }

            Movies.Remove(name);
            Roles.Remove(name);
            Quotes.Remove(name);

            Console.WriteLine("Character removed successfully.");
        }

        static void SearchCharacter()       //5. SEARCH CHARACTER
        {
            Console.WriteLine("SEARCH CHARACTER\n");

            Console.Write("Enter Character Name: ");
            string name = Console.ReadLine().Trim();

            if (!Movies.ContainsKey(name))
            {
                Console.WriteLine("Character not found.");
                Pause();
                return;
            }

            Console.WriteLine("\nCharacter Found!\n");
            Console.WriteLine($"Character Name:       {name}");
            Console.WriteLine($"Movie Title:          {Movies[name]}");
            Console.WriteLine($"Role:                 {Roles[name]}");
            Console.WriteLine($"Signature Quote:      {Quotes[name]}");
        }

        static bool ExitSystem()    //6. EXIT
        {
            Console.Write("\nAre you sure you want to exit? (Y/N): ");
            string confirm = Console.ReadLine().Trim().ToUpper();
                Console.WriteLine("Thank you, good bye!");

                return confirm == "N";
        }

        static void Pause()
        {
            Console.WriteLine("\nPress 'Enter' to continue...");
            Console.ReadLine();
        }

    }


    }
}
