// для обеспечения безопасности можно сделать проверку прав доступа, добавить шифрование и проверку содержимого сообщений, а также логирование всех действий
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    interface IMediator
    {
        void Notify(Component sender, string message);
    }

    abstract class Component
    {
        protected IMediator mediator;

        public Component(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public void Send(string message)
        {
            mediator.Notify(this, message);
        }

        public abstract void Receive(string message);
    }

    class Client : Component
    {
        public Client(IMediator mediator) : base(mediator)
        {
        }

        public override void Receive(string message)
        {
            Console.WriteLine("Клиент получил сообщение: " + message);
        }

        public void CreateOrder()
        {
            Send("Создать заказ");
        }
    }

    class Manager : Component
    {
        public Manager(IMediator mediator) : base(mediator)
        {
        }

        public override void Receive(string message)
        {
            Console.WriteLine("Менеджер получил сообщение: " + message);
        }

        public void ConfirmOrder()
        {
            Send("Подтвердить заказ");
        }
    }

    class Warehouse : Component
    {
        public Warehouse(IMediator mediator) : base(mediator)
        {
        }

        public override void Receive(string message)
        {
            Console.WriteLine("Склад получил сообщение: " + message);
        }

        public void PrepareOrder()
        {
            Send("Подготовить заказ");
        }
    }

    class OrderMediator : IMediator
    {
        private Client client;
        private Manager manager;
        private Warehouse warehouse;

        private bool orderCreated = false;
        private bool orderConfirmed = false;
        private bool orderPrepared = false;

        public void SetComponents(
            Client client,
            Manager manager,
            Warehouse warehouse)
        {
            this.client = client;
            this.manager = manager;
            this.warehouse = warehouse;
        }

        public void Notify(Component sender, string message)
        {
            if (sender == client && message == "Создать заказ")
            {
                if (orderCreated)
                {
                    Console.WriteLine("Заказ уже создан");
                    return;
                }

                orderCreated = true;
                Console.WriteLine("Клиент создал заказ");
                manager.Receive("Поступил заказ");
            }
            else if (sender == manager && message == "Подтвердить заказ")
            {
                if (!orderCreated)
                {
                    Console.WriteLine("Сначала надо создать заказ");
                    return;
                }

                if (orderConfirmed)
                {
                    Console.WriteLine("Заказ уже подтверждён");
                    return;
                }

                orderConfirmed = true;
                Console.WriteLine("Менеджер подтвердил заказ");
                warehouse.Receive("Надо подготовить заказ");
            }
            else if (sender == warehouse && message == "Подготовить заказ")
            {
                if (!orderConfirmed)
                {
                    Console.WriteLine("Сначала надо подтвердить заказ");
                    return;
                }

                if (orderPrepared)
                {
                    Console.WriteLine("Заказ уже подготовлен");
                    return;
                }

                orderPrepared = true;
                Console.WriteLine("Склад подготовил заказ");
                manager.Receive("Заказ готов к отправке");
                client.Receive("Заказ подготовлен");
            }
            else
            {
                Console.WriteLine("Что-то не так");
            }
        }
    }

    class Mediator
    {
        public static void Run()
        {
            OrderMediator mediator = new OrderMediator();

            Client client = new Client(mediator);
            Manager manager = new Manager(mediator);
            Warehouse warehouse = new Warehouse(mediator);

            mediator.SetComponents(client, manager, warehouse);

            client.CreateOrder();
            manager.ConfirmOrder();
            warehouse.PrepareOrder();

            Console.WriteLine("Повторная подготовка заказа...");
            warehouse.PrepareOrder();
        }
    }
}
