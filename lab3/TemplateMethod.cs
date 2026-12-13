// для добавления нового типа заказа нужно создать новый класс, наследующийся от OrderProcessing и переопределить необходимые методы
// предоплату можно реализовать переопределением метода ProcessPayment() в классе PrepaidOrderProcessing, который будет проверять наличие предоплаты перед обработкой заказа
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    abstract class OrderProcessing
    {
        public void ProcessOrder()
        {
            SelectProduct();
            CreateOrder();
            ProcessPayment();
            ArrangeDelivery();

            Console.WriteLine("Обработка заказа завершена");
        }

        protected virtual void SelectProduct()
        {
            Console.WriteLine("Выбор товара");
        }

        protected virtual void CreateOrder()
        {
            Console.WriteLine("Оформление заказа");
        }

        protected virtual void ProcessPayment()
        {
            Console.WriteLine("Оплата заказа");
        }

        protected virtual void ArrangeDelivery()
        {
            Console.WriteLine("Организация доставки");
        }
    }

    class StandardOrderProcessing : OrderProcessing
    {
        protected override void ArrangeDelivery()
        {
            Console.WriteLine("Обычная доставка в течение нескольких дней");
        }
    }

    class ExpressOrderProcessing : OrderProcessing
    {
        protected override void ArrangeDelivery()
        {
            Console.WriteLine("Экспресс-доставка в течение одного дня");
        }
    }

    class PrepaidOrderProcessing : OrderProcessing
    {
        protected override void ProcessPayment()
        {
            Console.WriteLine("Проверка предоплаты");
        }
    }

    class Template
    {
        public static void Run()
        {
            Console.WriteLine("Стандартный заказ:");
            OrderProcessing standard = new StandardOrderProcessing();
            standard.ProcessOrder();

            Console.WriteLine("Экспресс-заказ:");
            OrderProcessing express = new ExpressOrderProcessing();
            express.ProcessOrder();

            Console.WriteLine("Заказ с предоплатой:");
            OrderProcessing prepaid = new PrepaidOrderProcessing();
            prepaid.ProcessOrder();
        }
    }
}
