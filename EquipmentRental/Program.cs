using EquipmentRental.Models;
using EquipmentRental.Services;

var rm = new RentalManager();

var laptop = new Laptop("Dell Vostro", 16);
var camera = new Camera("Sony A7", "4K");
var projector = new Projector("Epson", 3000);

rm.AddEquipment(laptop);
rm.AddEquipment(camera);
rm.AddEquipment(projector);

var student = new Student(1, "Andrii");
var employee = new Employee(2, "Marek (Pracownik)");

rm.AddUser(student);
rm.AddUser(employee);

Console.WriteLine("TEST: Poprawne wypożyczenie");
rm.Rent(student.Id, laptop.Id);
Console.WriteLine($"Student {student.Name} wypożyczył {laptop.Name}.");

Console.WriteLine("\nTEST: Niepoprawna operacja");
try
{
    Console.WriteLine("Próba wypożyczenia zajętego laptopa przez pracownika...");
    rm.Rent(employee.Id, laptop.Id);
}
catch (Exception ex)
{
    Console.WriteLine($"Zablokowano: {ex.Message}");
}

Console.WriteLine("\nTEST: Zwrot w terminie");
decimal fine0 = rm.Return(laptop.Id, 0);
Console.WriteLine($"Zwrócono {laptop.Name}. Naliczona kara: {fine0} PLN");

Console.WriteLine("\nTEST: Zwrot z opóźnieniem");
rm.Rent(student.Id, camera.Id);
decimal fine4 = rm.Return(camera.Id, 4);
Console.WriteLine($"Zwrócono {camera.Name} po 4 dniach. Naliczona kara: {fine4} PLN");

Console.WriteLine("\nRAPORT KOŃCOWY O STANIE SYSTEMU");
rm.PrintAllItems();