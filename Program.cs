//home task 
//1
// Account account = new Account(100.0);
// account.Balance += 20.0;
// Console.WriteLine(account.Balance); 
// class Account
// {
//     public double Balance;
//     public Account(double balance)
//     {
//         Balance = balance;
//     }
// }

//2
// Account heikki = new Account("Heikki's account", 1000.0);
// Account personal = new Account("Personal account", 0);
// heikki.Withdraw(100.0);
// personal.Deposit(100.0);
// Console.WriteLine(heikki.ToString());
// Console.WriteLine(personal.ToString());
// class Account
// {
//     public string Name;
//     public double Balance;
//     public Account(string name, double balance)
//     {
//         Name = name;
//         Balance = balance;
//     }
//     public void Deposit(double amount)
//     {
//         Balance += amount;
//     }
//     public void Withdraw(double amount)
//     {
//         Balance -= amount;
//     }
//     public override string ToString()
//     {
//         return $"{Name}, balance {Balance}";
//     }
// }

//3
// Dog dog = new Dog("Rex", "Labrador", 3);
// Console.WriteLine(dog);
// class Dog
// {
//     private string name;
//     private string breed;
//     private int age;
//     public Dog(string name, string breed, int age)
//     {
//         this.name = name;
//         this.breed = breed;
//         this.age = age;
//     }
//     public override string ToString()
//     {
//         return $"Name: {name}, Breed: {breed}, Age: {age}";
//     }
// }

//4
// Product product = new Product("Banana", 1.1, 13);
// product.PrintProduct();
// class Product
// {
//     private string name;
//     private double price;
//     private int quantity;
//     public Product(string name, double price, int quantity)
//     {
//         this.name = name;
//         this.price = price;
//         this.quantity = quantity;
//     }
//     public void PrintProduct()
//     {
//         Console.WriteLine($"{name}: price {price}: {quantity} pcs");
//     }
// }



