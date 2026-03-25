using EquipmentRental.Models;
using EquipmentRental.Services;

var rm = new RentalManager();
var lap = new Laptop("Dell Vostro", 16);
rm.AddEquipment(lap);
rm.AddUser(new Student(1, "Andrii"));

Console.WriteLine("Wypożyczanie...");
rm.Rent(1, lap.Id);
Console.WriteLine("Zwrot z karą (4 dni)...");
decimal fine = rm.Return(lap.Id, 4);
Console.WriteLine($"Naliczona kara: {fine} PLN");