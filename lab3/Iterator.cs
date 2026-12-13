// когда товаров по критерию нет метод HasNext() возвращает false и выводится сообщение о том, что подходящих товаров нет
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Popularity { get; set; }

        public Product(string name, string category, double price, int popularity)
        {
            Name = name;
            Category = category;
            Price = price;
            Popularity = popularity;
        }

        public override string ToString()
        {
            return $"{Name} | {Category} | {Price} руб. | Популярность: {Popularity}";
        }
    }

    interface ICatalogIterator
    {
        bool HasNext();
        Product Next();
        List<Product> Next(int count);
        void Reset();
        List<Product> GetNext(int count);
    }

    class CatalogIterator : ICatalogIterator
    {
        protected List<Product> products;
        protected int position = 0;

        public CatalogIterator(List<Product> products)
        {
            this.products = products;
        }

        public bool HasNext()
        {
            return position < products.Count;
        }

        public Product Next()
        {
            if (!HasNext())
                return null;

            return products[position++];
        }

        public List<Product> Next(int count)
        {
            List<Product> result = new List<Product>();

            for (int i = 0; i < count && HasNext(); i++)
            {
                result.Add(Next());
            }

            return result;
        }

        public void Reset()
        {
            position = 0;
        }

        public List<Product> GetNext(int count)
        {
            return products.Skip(position).Take(count).ToList();
        }
    }

    class CategoryIterator : CatalogIterator
    {
        public CategoryIterator(List<Product> products, string category)
            : base(products.Where(p => p.Category == category).ToList())
        {
        }
    }

    class PriceIterator : CatalogIterator
    {
        public PriceIterator(List<Product> products, double maxPrice)
            : base(products.Where(p => p.Price <= maxPrice).ToList())
        {
        }
    }

    class PopularityIterator : CatalogIterator
    {
        public PopularityIterator(List<Product> products)
            : base(products.OrderByDescending(p => p.Popularity).ToList())
        {
        }
    }

    class Catalog
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public ICatalogIterator GetCategoryIterator(string category)
        {
            return new CategoryIterator(products, category);
        }

        public ICatalogIterator GetPriceIterator(double maxPrice)
        {
            return new PriceIterator(products, maxPrice);
        }

        public ICatalogIterator GetPopularityIterator()
        {
            return new PopularityIterator(products);
        }
    }

    class Iterator
    {
        public static void Run()
        {
            Catalog catalog = new Catalog();

            catalog.AddProduct(new Product("Ноутбук", "Электроника", 75000, 90));
            catalog.AddProduct(new Product("Телефон", "Электроника", 45000, 100));
            catalog.AddProduct(new Product("Мышь", "Аксессуары", 1500, 70));
            catalog.AddProduct(new Product("Клавиатура", "Аксессуары", 3000, 85));
            catalog.AddProduct(new Product("Монитор", "Электроника", 20000, 60));

            Console.WriteLine("Товары категории Электроника");
            ICatalogIterator categoryIterator =
                catalog.GetCategoryIterator("Электроника");

            while (categoryIterator.HasNext())
            {
                Console.WriteLine(categoryIterator.Next());
            }

            Console.WriteLine("Товары стоимостью до 5000 рублей");
            ICatalogIterator priceIterator =
                catalog.GetPriceIterator(5000);

            List<Product> cheapProducts = priceIterator.Next(5);

            if (cheapProducts.Count == 0)
                Console.WriteLine("Подходящиx товаров нет");

            foreach (Product product in cheapProducts)
            {
                Console.WriteLine(product);
            }

            Console.WriteLine("Товары по популярности");
            ICatalogIterator popularityIterator =
                catalog.GetPopularityIterator();

            foreach (Product product in popularityIterator.GetNext(3))
            {
                Console.WriteLine(product);
            }
        }
    }
}
