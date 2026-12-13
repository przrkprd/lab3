using System;

namespace lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("1. Strategy");
                Console.WriteLine("2. Observer");
                Console.WriteLine("3. Command");
                Console.WriteLine("4. Template Method");
                Console.WriteLine("5. Iterator");
                Console.WriteLine("6. State");
                Console.WriteLine("7. Memento");
                Console.WriteLine("8. Visitor");
                Console.WriteLine("9. Mediator");
                Console.WriteLine("10. Chain of Responsibility");
                Console.Write("Выберите задание: ");

                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Strategy.Run();
                        break;
                    case "2":
                        Observer.Run();
                        break;
                    case "3":
                        Command.Run();
                        break;
                    case "4":
                        Template.Run();
                        break;
                    case "5":
                        Iterator.Run();
                        break;
                    case "6":
                        State.Run();
                        break;
                    case "7":
                        DMemento.Run();
                        break;
                    case "8":
                        DVisitor.Run();
                        break;
                    case "9":
                        Mediator.Run();
                        break;
                    case "10":
                        ChainOfResponsibility.Run();
                        break;
                    default:
                        break;
                }

                Console.WriteLine("Нажмите любую клавишу для продолжения");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
