// для сохранения состояния корзины можно использовать сериализацию объектов в файл, чтобы при следующем запуске программы восстановить состояние корзины из файла, а пока используется List<Memento>
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    class Memento
    {
        private List<string> products;

        public Memento(List<string> products)
        {
            this.products = new List<string>(products);
        }

        public List<string> GetProducts()
        {
            return new List<string>(products);
        }
    }

    class ShoppingCart
    {
        private List<string> products = new List<string>();

        public void AddProduct(string product)
        {
            products.Add(product);
            Console.WriteLine($"Товар добавлен: {product}");
        }

        public void RemoveProduct(string product)
        {
            if (products.Remove(product))
            {
                Console.WriteLine($"Товар удалён: {product}");
            }
            else
            {
                Console.WriteLine("Товар не найден");
            }
        }

        public Memento Save()
        {
            return new Memento(products);
        }

        public void Restore(Memento memento)
        {
            products = memento.GetProducts();
            Console.WriteLine("Корзина восстановлена");
        }

        public void ShowCart()
        {
            Console.WriteLine("Корзина:");

            if (products.Count == 0)
            {
                Console.WriteLine("Корзина пуста");
                return;
            }

            foreach (string product in products)
            {
                Console.WriteLine(product);
            }
        }
    }

    class Caretaker
    {
        private Stack<Memento> history = new Stack<Memento>();

        public void SaveState(Memento memento)
        {
            history.Push(memento);
            Console.WriteLine("Корзина сохранена");
        }

        public Memento Undo()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("История сохранений пуста");
                return null;
            }

            return history.Pop();
        }

        public void ShowHistory()
        {
            Console.WriteLine($"Количество сохранённых состояний: {history.Count}");
        }
    }

    class DMemento
    {
        public static void Run()
        {
            ShoppingCart cart = new ShoppingCart();
            Caretaker caretaker = new Caretaker();

            cart.AddProduct("Ноутбук");
            cart.AddProduct("Мышь");

            caretaker.SaveState(cart.Save());

            cart.AddProduct("Клавиатура");
            cart.ShowCart();

            caretaker.SaveState(cart.Save());

            cart.RemoveProduct("Ноутбук");
            cart.ShowCart();

            Console.WriteLine("Отмена последнего изменения:");

            Memento savedState = caretaker.Undo();

            if (savedState != null)
            {
                cart.Restore(savedState);
            }

            cart.ShowCart();

            caretaker.ShowHistory();
        }
    }
}
