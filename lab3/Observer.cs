// для реальной системы нужно обеспечить дополнительные меры безопасности, такие как шифрование данных и аутентификация пользователей
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    interface IOrderObserver
    {
        void Update(string status);
    }

    class ClientNotification : IOrderObserver
    {
        public void Update(string status)
        {
            Console.WriteLine($"Уведомление клиенту: статус заказа — {status}");
        }
    }

    class ManagerNotification : IOrderObserver
    {
        public void Update(string status)
        {
            Console.WriteLine($"Уведомление менеджеру: статус заказа — {status}");
        }
    }

    class AnalyticsSystem : IOrderObserver
    {
        public void Update(string status)
        {
            Console.WriteLine($"Аналитика: зарегистрировано изменение статуса — {status}");
        }
    }

    class ObservableOrder
    {
        private List<IOrderObserver> observers = new List<IOrderObserver>();

        private string status;

        public void AddObserver(IOrderObserver observer)
        {
            observers.Add(observer);
        }

        public void RemoveObserver(IOrderObserver observer)
        {
            observers.Remove(observer);
        }

        public void SetStatus(string newStatus)
        {
            status = newStatus;

            Console.WriteLine($"Статус заказа изменен на {status}");
            NotifyObservers();
        }

        private void NotifyObservers()
        {
            foreach (IOrderObserver observer in observers)
            {
                observer.Update(status);
            }
        }
    }

    class Observer
    {
        public static void Run()
        {
            ObservableOrder order = new ObservableOrder();

            ClientNotification client = new ClientNotification();
            ManagerNotification manager = new ManagerNotification();
            AnalyticsSystem analytics = new AnalyticsSystem();

            order.AddObserver(client);
            order.AddObserver(manager);
            order.AddObserver(analytics);

            order.SetStatus("Оформлен");
            order.SetStatus("В обработке");
            order.SetStatus("Отправлен");
            order.SetStatus("Доставлен");

            Console.WriteLine("Удаление уведомления менеджера");
            order.RemoveObserver(manager);

            order.SetStatus("Проверен");
        }
    }
}
