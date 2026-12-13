// для добавления нового типа рассчета нужно создать новый класс, наследующийся от Visitor и переопределить необходимые методы
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    abstract class Visitor
    {
        public abstract void VisitProducts(Products product);
        public abstract void VisitBox(Box box);

        public virtual void VisitDiscount(Products product)
        {
        }

        public virtual void VisitTax(Products product)
        {
        }
    }

    interface IElement
    {
        void Accept(Visitor visitor);
    }

    class Products : IElement
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public double Weight { get; set; }

        public Products(string name, double price, double weight)
        {
            Name = name;
            Price = price;
            Weight = weight;
        }

        public void Accept(Visitor visitor)
        {
            visitor.VisitProducts(this);
        }
    }

    class Box : IElement
    {
        public string Name { get; set; }
        private List<IElement> elements = new List<IElement>();

        public Box(string name)
        {
            Name = name;
        }

        public void Add(IElement element)
        {
            elements.Add(element);
        }

        public void Accept(Visitor visitor)
        {
            visitor.VisitBox(this);

            foreach (IElement element in elements)
            {
                element.Accept(visitor);
            }
        }
    }

    class DeliveryCostCalculator : Visitor
    {
        private double totalCost = 0;

        public override void VisitProducts(Products product)
        {
            double cost = product.Weight * 100;
            totalCost += cost;

            Console.WriteLine(
                $"Доставка товара {product.Name}: {cost} руб.");
        }

        public override void VisitBox(Box box)
        {
            Console.WriteLine($"Расчёт доставки коробки {box.Name}");
        }

        public double GetTotalCost()
        {
            return totalCost;
        }
    }

    class TaxCalculator : Visitor
    {
        private double totalTax = 0;

        public override void VisitProducts(Products product)
        {
            VisitTax(product);
        }

        public override void VisitBox(Box box)
        {
            Console.WriteLine($"Расчёт налогов для коробки {box.Name}");
        }

        public override void VisitTax(Products product)
        {
            double tax = product.Price * 0.20;
            totalTax += tax;

            Console.WriteLine(
                $"Налог на товар {product.Name}: {tax} руб.");
        }

        public double GetTotalTax()
        {
            return totalTax;
        }
    }

    class DiscountCalculator : Visitor
    {
        private double totalDiscount = 0;

        public override void VisitProducts(Products product)
        {
            VisitDiscount(product);
        }

        public override void VisitBox(Box box)
        {
            Console.WriteLine($"Расчёт скидок для коробки {box.Name}");
        }

        public override void VisitDiscount(Products product)
        {
            double discount = product.Price * 0.10;
            totalDiscount += discount;

            Console.WriteLine(
                $"Скидка на товар {product.Name}: {discount} руб.");
        }

        public double GetTotalDiscount()
        {
            return totalDiscount;
        }
    }

    class DVisitor
    {
        public static void Run()
        {
            Products laptop = new Products("Ноутбук", 75000, 3);
            Products mouse = new Products("Мышь", 2000, 0.2);
            Products keyboard = new Products("Клавиатура", 4000, 0.8);

            Box box = new Box("Коробка №1");
            box.Add(laptop);
            box.Add(mouse);

            Box mainBox = new Box("Основная коробка");
            mainBox.Add(box);
            mainBox.Add(keyboard);

            Console.WriteLine("Расчёт стоимости доставки:");
            DeliveryCostCalculator delivery = new DeliveryCostCalculator();
            mainBox.Accept(delivery);
            Console.WriteLine($"Итого доставка: {delivery.GetTotalCost()} руб.");

            Console.WriteLine("Расчёт налогов:");
            TaxCalculator tax = new TaxCalculator();
            mainBox.Accept(tax);
            Console.WriteLine($"Итого налогов: {tax.GetTotalTax()} руб.");

            Console.WriteLine("Расчёт скидок:");
            DiscountCalculator discount = new DiscountCalculator();
            mainBox.Accept(discount);
            Console.WriteLine($"Итого скидок: {discount.GetTotalDiscount()} руб.");
        }
    }
}
