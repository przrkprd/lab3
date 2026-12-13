// сейчас проверяеся через nextHandler, но можно добавить добавить обработчка DefaultHandler, который будет передавать администратору информацию о том, что нужна ручная проверка
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    abstract class Handler
    {
        protected Handler nextHandler;

        public void SetNext(Handler handler)
        {
            nextHandler = handler;
        }

        public abstract void HandleRequest(double amount);
    }

    class ManagerHandler : Handler
    {
        public override void HandleRequest(double amount)
        {
            if (amount <= 5000)
            {
                Console.WriteLine(
                    $"Менеджер одобрил возврат в {amount} руб.");
            }
            else
            {
                Console.WriteLine("Менеджер передал запрос руководителю");

                if (nextHandler != null)
                    nextHandler.HandleRequest(amount);
            }
        }
    }

    class SupervisorHandler : Handler
    {
        public override void HandleRequest(double amount)
        {
            if (amount <= 20000)
            {
                Console.WriteLine(
                    $"Руководитель одобрил возврат в {amount} руб.");
            }
            else
            {
                Console.WriteLine(
                    "Руководитель передал запрос в службу поддержки");

                if (nextHandler != null)
                    nextHandler.HandleRequest(amount);
            }
        }
    }

    class SupportHandler : Handler
    {
        public override void HandleRequest(double amount)
        {
            Console.WriteLine(
                $"Служба поддержки приняла запрос на возврат {amount} руб.");

            Console.WriteLine(
                "Требуется доп проверка");
        }
    }

    class ChainOfResponsibility
    {
        public static void Run()
        {
            Handler manager = new ManagerHandler();
            Handler supervisor = new SupervisorHandler();
            Handler support = new SupportHandler();

            manager.SetNext(supervisor);
            supervisor.SetNext(support);

            Console.WriteLine("Запрос на возврат 3000 руб.:");
            manager.HandleRequest(3000);

            Console.WriteLine("Запрос на возврат 15000 руб.:");
            manager.HandleRequest(15000);

            Console.WriteLine("Запрос на возврат 50000 руб. (много):");
            manager.HandleRequest(50000);
        }
    }
}
