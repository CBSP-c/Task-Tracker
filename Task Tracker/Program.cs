using System.Text.RegularExpressions;

namespace Task_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] commands = ["Add", "Remove", "AddIndex", "RemoveIndex", "ChangeStatus", "Show", "ChangeName", "ShowDetails", "Clear"]; 

            List lista = new List();

            String lastOperation = "Brak";

            while (true)
            {
                Console.Clear();
                lista.Show();
                Console.WriteLine($"\nOstatnia wykonana operacja: {lastOperation}");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Avaiable commands:");
                foreach (string item in commands)
                {
                    Console.WriteLine(item);
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Format komend: [komenda] [index] \"[argument]\"");

                Console.WriteLine();
                Console.ResetColor();

                var input = Console.ReadLine();

                Match match = Regex.Match(input, @"^([A-Za-z]+)(?: ([0-9]+))?(?: ""([^""]*)"")?$");

                if (!match.Success)
                {
                    Console.WriteLine("Nieznany format komendy!");
                    continue;
                }

                string command = match.Groups[1].Value.ToLower();
                string numberStr = match.Groups[2].Value;
                string argument = match.Groups[3].Value;

                switch (command)
                {
                    case "add":
                        if (!string.IsNullOrEmpty(argument))
                        {
                            Task task = new Task(argument);

                            lista.Add(task);
                        }
                        break;

                    case "remove":
                        lista.Remove();
                        break;

                    case "addindex":
                        if (!string.IsNullOrEmpty(numberStr) && !string.IsNullOrEmpty(argument))
                        {
                            Task task = new Task(argument);

                            int index = int.Parse(numberStr);

                            lista.AddIndex(index, task);
                        }
                        break;

                    case "removeindex":
                        if (!string.IsNullOrEmpty(numberStr))
                        {
                            int index = int.Parse(numberStr);

                            lista.RemoveIndex(index);
                        }
                        break;

                    case "changestatus":
                        if (!string.IsNullOrEmpty(numberStr) && !string.IsNullOrEmpty(argument))
                        {
                            int index = int.Parse(numberStr);
                            TaskStatus status;
                            if (Enum.TryParse(argument, true, out status))
                            {
                                lista.ChangeStatus(index, status);
                            }
                            else
                            {
                                Console.WriteLine($"Nieznany status: \"{argument}\"");
                            }
                        }
                        break;

                    case "changename":
                        if (!string.IsNullOrEmpty(numberStr) && !string.IsNullOrEmpty(argument))
                        {
                            int index = int.Parse(numberStr);
                            lista.ChangeName(index, argument);
                        }
                        break;

                    case "showdetails":
                        if (!string.IsNullOrEmpty(numberStr))
                        {
                            int index = int.Parse(numberStr);
                            lista.ShowDetails(index);
                        }
                        break;

                    case "clear":
                        lista.Clear();
                        break;

                    default:
                        Console.WriteLine($"Komenda '{command}' nie jest obsługiwana.");
                        Console.ReadLine();
                        break;
                }
                lastOperation = command;
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("Kliknij enter aby kontynuować");
                Console.ReadLine();
            }
        }
    }
}
