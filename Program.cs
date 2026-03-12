using System.Linq.Expressions;
using System.Net.Mail;

namespace project_shop
{
    class Program
    {
        static void Main(string[] args)
        {
            Product s1 = new Product("Laptop", 1200);
            Console.WriteLine("Nom du produit : " + s1.GetName());
            Console.WriteLine("Prix du produit : " + s1.GetPrice());

            Customer c1 = new Customer("Alice", "Martin", "alice@email.com");
            Console.WriteLine("Prénom : " + c1.GetFirstName());
            Console.WriteLine("Nom : " + c1.GetLastName());
            Console.WriteLine("Email : " + c1.GetEmail());

            Order o1 = new Order(1001, 350, true);
            Console.WriteLine("Numéro de commande : " + o1.GetOrderNumber());
            Console.WriteLine("Montant total : " + o1.GetTotalAmount());
            Console.WriteLine("Commande payée : " + o1.GetIsPaid());

            Item i1 = new Item("Smartphone", 800, 25);
            Console.WriteLine("Nom : " + i1.Name);
            Console.WriteLine("Prix : " + i1.Price);
            Console.WriteLine("Quantité : " + i1.Quantity);

            Supplier su1 = new Supplier("TechSupply", "Paris", "0102030405");
            Console.WriteLine("Nom du fournisseur : " + su1.Name);
            Console.WriteLine("Ville : " + su1.City);
            Console.WriteLine("Téléphone : " + su1.Phone);

            Category cat1 = new Category("Electronics", "Electronic devices");
            Category cat2 = new Category("Books", "Books and literature");
            Category cat3 = new Category("Clothing", "Clothes and accessories");

            Console.WriteLine("Nom : " + cat1.Name);
            Console.WriteLine("Description : " + cat1.Description);
            Console.WriteLine("Nom : " + cat2.Name);
            Console.WriteLine("Description : " + cat2.Description);
            Console.WriteLine("Nom : " + cat3.Name);
            Console.WriteLine("Description : " + cat3.Description);

            OrderWithProperties o2 = new OrderWithProperties(2002, 500, false);
            Console.WriteLine("Numéro de commande (propriété) : " + o2.OrderNumber);
            Console.WriteLine("Montant total (propriété) : " + o2.TotalAmount);
            Console.WriteLine("Commande payée (propriété) : " + o2.IsPaid);

            ProductId p1 = new ProductId(1, "Tablet", 600);
            Console.WriteLine("Id du produit : " + p1.Id);
            Console.WriteLine("Nom : " + p1.Name);
            Console.WriteLine("Prix : " + p1.Price);
        }
    }
    class Product
    {
        private string name;
        private double price;

        public string GetName() 
        { 
            return name; 
        }
        public void SetName(string n) 
        { 
            name = n; 
        }

        public double GetPrice() 
        { 
            return price; 
        }
        public void SetPrice(double p) 
        { 
            price = p; 
        }

        public Product(string n, double p)
        {
            name = n;
            price = p;
        }
    }

    class Customer
    {
        private string firstName;
        private string lastName;
        private string email;

        public string GetFirstName() 
        { 
            return firstName; 
        }
        public void SetFirstName(string fn) 
        { 
            firstName = fn; 
        }

        public string GetLastName() 
        { 
            return lastName; 
        }
        public void SetLastName(string ln) 
        { 
            lastName = ln; 
        }

        public string GetEmail() 
        { 
            return email; 
        }
        public void SetEmail(string e) 
        { 
            email = e; 
        }

        public Customer(string fn, string ln, string e)
        {
            firstName = fn;
            lastName = ln;
            email = e;
        }
    }
    class Order
    {
        private int orderNumber;
        private double totalAmount;
        private bool isPaid;

        public int GetOrderNumber() 
        { 
            return orderNumber; 
        }
        public void SetOrderNumber(int on) 
        { 
            orderNumber = on; 
        }

        public double GetTotalAmount() 
        { 
            return totalAmount; 
        }
        public void SetTotalAmount(double ta) 
        { 
            totalAmount = ta; 
        }

        public bool GetIsPaid() 
        { 
            return isPaid; 
        }
        public void SetIsPaid(bool ip) 
        { 
            isPaid = ip; 
        }

        public Order(int on, double ta, bool ip)
        {
            orderNumber = on;
            totalAmount = ta;
            isPaid = ip;
        }
    }

    class Item
    {
        private string name;
        private double price;
        private int quantity;

        public string Name 
        { 
            get { return name; } 
            set { name = value; } 
        }
        public double Price 
        { 
            get { return price; } 
            set { price = value; } 
        }
        public int Quantity 
        { 
            get { return quantity; } 
            set { quantity = value; } 
        }

        public Item(string n, double p, int q)
        {
            name = n;
            price = p;
            quantity = q;
        }
    }

    class Supplier
    {
        private string name;
        private string city;
        private string phone;

        public string Name 
        { 
            get { return name; } 
            set { name = value; } 
        }
        public string City 
        { 
            get { return city; } 
            set { city = value; } 
        }
        public string Phone 
        { 
            get { return phone; } 
            set { phone = value; }
        }

        public Supplier(string n, string c, string p)
        {
            name = n;
            city = c;
            phone = p;
        }
    }

    class Category
    {
        private string name;
        private string description;

        public string Name 
        { 
            get { return name; } 
            set { name = value; } 
        }
        public string Description 
        { 
            get { return description; } 
            set { description = value; } 
        }

        public Category(string n, string d)
        {
            name = n;
            description = d;
        }
    }

    class OrderWithProperties
    {
        private int orderNumber;
        private double totalAmount;
        private bool isPaid;

        public int OrderNumber 
        { 
            get { return orderNumber; } 
            set { orderNumber = value; } 
        }
        public double TotalAmount 
        { 
            get { return totalAmount; } 
            set { totalAmount = value; } 
        }
        public bool IsPaid 
        { 
            get { return isPaid; } 
            set { isPaid = value; } 
        }

        public OrderWithProperties(int on, double ta, bool ip)
        {
            orderNumber = on;
            totalAmount = ta;
            isPaid = ip;
        }
    }
    class ProductId
    {
        private int id;
        private string name;
        private double price;

        public int Id 
        { 
            get { return id; } 
        }
        public string Name 
        { 
            get { return name; } 
            set { name = value; } 
        }
        public double Price 
        { 
            get { return price; } 
            set { price = value; }
        }

        public ProductId(int i, string n, double p)
        {
            id = i;
            name = n;
            price = p;
        }
    }
}