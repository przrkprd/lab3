// для добавления нового способа оплаты нужно создать новый класс, реализующий интерфейс IPaymentStrategy и добавить его в switch-case в методе Run
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    interface IPaymentStrategy
    {
        void ProcessPayment(double amount);
    }

    class CardPayment : IPaymentStrategy
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата банковской картой: {amount} руб.");
        }
    }

    class PayPalPayment : IPaymentStrategy
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата через PayPal: {amount} руб.");
        }
    }

    class CashPayment : IPaymentStrategy
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата наличными при получении: {amount} руб.");
        }
    }

    class SberbankPayment : IPaymentStrategy
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата через Сбербанк Онлайн: {amount} руб.");
        }
    }

    class PaymentOrder
    {
        private IPaymentStrategy paymentStrategy;

        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            paymentStrategy = strategy;
        }

        public void Pay(double amount)
        {
            if (paymentStrategy == null)
            {
                Console.WriteLine("Способ не выбран");
                return;
            }

            paymentStrategy.ProcessPayment(amount);
        }
    }

    class Strategy
    {
        public static void Run()
        {
            PaymentOrder order = new PaymentOrder();

            Console.WriteLine("Выберите способ оплаты:");
            Console.WriteLine("1. Банковская карта");
            Console.WriteLine("2. PayPal");
            Console.WriteLine("3. Наличные при получении");
            Console.WriteLine("4. Сбербанк Онлайн");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    order.SetPaymentStrategy(new CardPayment());
                    break;
                case "2":
                    order.SetPaymentStrategy(new PayPalPayment());
                    break;
                case "3":
                    order.SetPaymentStrategy(new CashPayment());
                    break;
                case "4":
                    order.SetPaymentStrategy(new SberbankPayment());
                    break;
                default:
                    return;
            }

            order.Pay(2500);
        }
    }
}
