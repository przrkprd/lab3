// для строгой реализациии переходов состояний можно создать метод с проверкой допустимости перехода 
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    interface IOrderState
    {
        void ProcessOrder(Order order);
        string GetStatus();
    }

    class NewState : IOrderState
    {
        public void ProcessOrder(Order order)
        {
            Console.WriteLine("Заказ передан в обработку");
            order.SetState(new ProcessingState());
        }

        public string GetStatus()
        {
            return "Новый";
        }
    }

    class ProcessingState : IOrderState
    {
        public void ProcessOrder(Order order)
        {
            Console.WriteLine("Заказ отправлен");
            order.SetState(new ShippedState());
        }

        public string GetStatus()
        {
            return "В обработке";
        }
    }

    class ShippedState : IOrderState
    {
        public void ProcessOrder(Order order)
        {
            Console.WriteLine("Заказ доставлен");
            order.SetState(new DeliveredState());
        }

        public string GetStatus()
        {
            return "Отправлен";
        }
    }

    class DeliveredState : IOrderState
    {
        public void ProcessOrder(Order order)
        {
            Console.WriteLine("Так как заказ уже доставлен измененить состояние невозможно");
        }

        public string GetStatus()
        {
            return "Доставлен";
        }
    }

    class CancelledState : IOrderState
    {
        public void ProcessOrder(Order order)
        {
            Console.WriteLine("Так как заказ отменен измененить состояние невозможно");
        }

        public string GetStatus()
        {
            return "Отменен";
        }
    }

    class Order
    {
        private IOrderState state;

        public Order()
        {
            state = new NewState();
        }

        public void SetState(IOrderState newState)
        {
            state = newState;
            Console.WriteLine("Текущий статус: " + state.GetStatus());
        }

        public void ProcessOrder()
        {
            state.ProcessOrder(this);
        }

        public void CancelOrder()
        {
            if (state is NewState || state is ProcessingState)
            {
                SetState(new CancelledState());
                Console.WriteLine("Заказ был отменён");
            }
            else
            {
                Console.WriteLine("Отменить заказ уже нельзя");
            }
        }

        public void ShowStatus()
        {
            Console.WriteLine("Статус заказа: " + state.GetStatus());
        }
    }

    class State
    {
        public static void Run()
        {
            Order order = new Order();

            order.ShowStatus();

            order.ProcessOrder();
            order.ProcessOrder();
            order.ProcessOrder();

            order.ShowStatus();

            Console.WriteLine("Отмена заказа...");
            order.CancelOrder();

            Console.WriteLine("Создание второго заказа...");
            Order secondOrder = new Order();

            secondOrder.ProcessOrder();
            secondOrder.CancelOrder();
            secondOrder.ShowStatus();
        }
    }
}
