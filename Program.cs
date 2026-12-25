
using GenericsApp.Data;
using GenericsApp.Models;

IRepository<Student> studentRepository = new InMemoryRepository<Student>();

studentRepository.Add(new Student(1, "Alice Johnson", 21));
studentRepository.Add(new Student(2, "Bob Smith", 22));
studentRepository.Add(new Student(3, "Charlie Brown", 20));

Console.WriteLine("Students:");
foreach (Student student in studentRepository.GetAll())
{
    Console.WriteLine(student);
}

IRepository<Product> productRepository = new InMemoryRepository<Product>();

productRepository.Add(new Product(101, "Laptop", 1200.50m));
productRepository.Add(new Product(102, "Mouse", 25.99m));

Console.WriteLine("\nProducts:");
foreach (Product product in productRepository.GetAll())
{
    Console.WriteLine(product);
}
