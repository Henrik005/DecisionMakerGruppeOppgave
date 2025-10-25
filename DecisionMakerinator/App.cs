using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecisionMakerinator
{
    internal class App
    {
        public List<string> Choices { get; set; }
        public string Input { get; set; }

        public void Run()
        {
            StartScreen();
            RestartOrEnd();
        }

        private void StartScreen()
        {
            Console.Clear();
            Choices = new();
            Input = "";
            Console.Write("Enter your options, and when ready type 'go' to shift away responsibility.\n\n");

            do
            {
                PromptForChoice();
            } while (Input.ToLower() != "go");

            if (EmptyListCheck())
            {
                Remark("No choices found. Convenient.");
                return;
            }

            Random rando = new Random();
            int index = rando.Next(0, Choices.Count);
            string activity = Choices[index];

            SimulateLoading();
            ShowEndChoice(activity);
            Console.WriteLine("Press any button to continue");
            SimulateLoading();
        }
        private void PromptForChoice()
        {
            string selection = ReadChoice();
            AddOrStart(selection);
        }

        private string ReadChoice()
        {
            string selectionForList = Console.ReadLine();
            return selectionForList;
        }

        private void AddOrStart(string toCheck)
        {
            if (toCheck.ToLower() != "go")
            {
                Choices.Add(toCheck);
            }
            else
            {
                Input = "go";
            }
        }

        private bool EmptyListCheck()
        {
            return Choices.Count == 0;
        }

        private void Remark(string message)
        {
            Console.Clear();
            Console.WriteLine(message);
            Console.ReadLine();
        }

        private void ShowEndChoice(string activity)
        {
            Console.Clear();
            Console.WriteLine("No turning back now, if you have any regrets? Stick em'\n");
            Console.WriteLine("Chosen activity: " + activity + ".");
            Console.ReadLine();
        }


        private void RestartOrEnd()
        {
            Console.Clear();
            Console.WriteLine("Go again? y/n");
            string answer = Console.ReadLine();
            if (answer.ToLower() == "y")
            {
                Run();
            }
            else if (answer.ToLower() == "n")
            {
                Console.WriteLine("Good, now go away");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("You could not even answer a yes or no question properly...");
                Thread.Sleep(2000);
                Console.WriteLine("You no come back, ever!!!");
                Environment.Exit(0);

            }
        }

        private void SimulateLoading()
        {
            int tickCounter = 0;
            while (true)
            {
                Console.Clear();
                Thread.Sleep(1000);
                Console.Write("Loading . ");
                Thread.Sleep(1000);
                Console.Write(". ");
                Thread.Sleep(1000);
                Console.Write(". ");
                tickCounter++;
                if (tickCounter == 2)
                {
                    return;
                }
            }
        }
    }
}

