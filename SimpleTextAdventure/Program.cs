// Copyright © 2026 [Your Name]
// Licensed under the FAIR AI LICENSE (FAIL) v1.0.
// Use for AI training is not permitted without a paid license.
// See LICENSE for full terms.

namespace SimpleTextAdventure;

public class Program
{
    public interface IPrinter
    {
        public void Print(string text);
        public void PrintSeparator();
    }
    
    public interface IInputHandler
    {
        public string? ReceiveInput();
    }
    
    public class ConsolePrinter : IPrinter
    {
        public void Print(string text)
        {
            Console.WriteLine(text);
        }

        public void PrintSeparator()
        {
            Console.WriteLine("-----------------------------------------");
        }
    }
    
    public class ConsoleInputHandler : IInputHandler
    {
        public string? ReceiveInput()
        {
            return Console.ReadLine()?.Trim().ToLower();
        }
    }
    
    public class Option
    {
        public Func<string> TextGetter { get; private set; }
        private Func<Node?> TargetNodeGetter { get; set; }
        public Predicate<Option> Active { get; private set; }

        public event Action? OnSelected;

        public Option(Func<string> textGetter, Func<Node?> targetNodeGetter, Predicate<Option> active)
        {
            TextGetter = textGetter;
            TargetNodeGetter = targetNodeGetter;
            Active = active;
        }

        public Node? Select()
        {
            OnSelected?.Invoke();
            return TargetNodeGetter();
        }
    }
        
    public class Node
    {
        public Func<string> TextGetter { get; private set; }

        public IReadOnlyList<Option> Options { get; private set; }

        public Node(Func<string> textGetter, IReadOnlyList<Option> options)
        {
            TextGetter = textGetter;
            Options = options;
        }
    }
    
    public class Adventure
    {
        private readonly IPrinter printer;
        private readonly IInputHandler inputHandler;
        
        public Adventure(IPrinter printer, IInputHandler inputHandler)
        {
            this.printer = printer;
            this.inputHandler = inputHandler;
        }
        
        public void Run(Node? startNode)
        {
            Node? currentNode = startNode;
            while (currentNode != null)
            {
                printer.PrintSeparator();
                printer.Print(currentNode.TextGetter());
                if (currentNode.Options.Count == 0)
                    break;
                
                printer.Print("Options list:");
                foreach (Option option in currentNode.Options)
                    printer.Print($"\t{option.TextGetter()}");
                
                string? input = inputHandler.ReceiveInput();
                bool found = false;

                while (!found)
                {
                    foreach (Option option in currentNode.Options)
                    {
                        if (input != option.TextGetter().Trim().ToLower())
                            continue;

                        found = true;
                        currentNode = option.Select();
                        break;
                    }
                }
            }
        }
    }
    
    public static void Main(string[] args)
    {
        Adventure adventure = new Adventure(new ConsolePrinter(), new ConsoleInputHandler());

        while (true)
        {
            bool hasFlashlight = false;
            
            Node? caveAdventureBeginning = null;
            Node? tookFlashlight = null;
            Node? afterAWalk = null;
            Node? lookAroundTheCave = null;
            Node? walkingAroundNormally = null;
            Node? fallToThePit = null;
            Node? wentOutTheCave = null;

            walkingAroundNormally = new Node(
                () =>
                    "The cave seems to be quite large. The walls have paintings by ancient people on them. I should probably find a way out.",
                new[]
                {
                    new Option(() => "Try to find a way out", () => afterAWalk, x => true)
                });

            tookFlashlight = new Node(
                () => "Once you turn the flashlight on, you are able to see a ladder hanging from the top of the cave.",
                new[]
                {
                    new Option(() => "Climb the ladder", () => wentOutTheCave, x => true),
                    new Option(() => "Walk around", () => walkingAroundNormally, x => true)
                });

            afterAWalk = new Node(
                () => "No matter how good the wall paintings are, I need to find a way out. You still see the ladder hanging from the top of the cave.",
                new[]
                {
                    new Option(() => "Climb the ladder", () => wentOutTheCave, x => true),
                    new Option(() => "Walk around", () => walkingAroundNormally, x => true)
                });
            
            lookAroundTheCave = new Node(() =>
                    hasFlashlight
                        ? "There is nothing worth noticing. It’s a wet, dark cave."
                        : "It is wet and cold down here. The cave seems to be quite large. You see a flashlight next to you.",
                new[]
                {
                    new Option(() => "Take the flashlight", () =>
                    {
                        hasFlashlight = true;
                        return tookFlashlight;
                    }, x => !hasFlashlight),
                    new Option(() => "Continue doing something else", () => caveAdventureBeginning, x => true)
                });

            caveAdventureBeginning = new Node(
                () => "You wake up in a cave. You don't remember who you are. The cave is quite dark.",
                new[]
                {
                    new Option(() => "Look around", () => lookAroundTheCave, x => true),
                    new Option(() => "Walk around", () => fallToThePit, x => true)
                });

            fallToThePit = new Node(
                () => "You take only a few steps before your leg slips off a ledge. I shouldn't have been walking without a light here. That was the last thing you thought before hitting the ground.",
                Array.Empty<Option>());

            wentOutTheCave = new Node(
                () => "You see light around you. It's the surface! You did it!",
                Array.Empty<Option>());
             
            adventure.Run(caveAdventureBeginning);
             
            Thread.Sleep(1000);
        }
    }
}