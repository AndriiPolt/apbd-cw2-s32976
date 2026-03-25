using EquipmentRental.Models;

namespace EquipmentRental.Services;

public class RentalManager {
    private readonly List<Equipment> _items = new();
    private readonly List<User> _users = new();
    private readonly List<(User User, Equipment Item, DateTime Due)> _rentals = new();

    public void AddEquipment(Equipment e) => _items.Add(e);
    public void AddUser(User u) => _users.Add(u);

    public void Rent(int userId, Guid itemId) {
        var user = _users.FirstOrDefault(u => u.Id == userId) ?? throw new Exception("User not found");
        var item = _items.FirstOrDefault(i => i.Id == itemId) ?? throw new Exception("Item not found");

        if (!item.IsAvailable) throw new Exception("Item occupied!");
        if (_rentals.Count(r => r.User.Id == userId) >= user.MaxItems) throw new Exception("Limit reached!");

        item.IsAvailable = false;
        _rentals.Add((user, item, DateTime.Now.AddDays(7)));
    }

    public decimal Return(Guid itemId, int delayDays = 0) {
        var rental = _rentals.FirstOrDefault(r => r.Item.Id == itemId);
        if (rental.Item == null) return 0;
        
        rental.Item.IsAvailable = true;
        _rentals.Remove(rental);
        return delayDays > 0 ? delayDays * 15.0m : 0;
    }
    
    public void PrintAllItems()
    {
        foreach (var item in _items)
        {
            string status = item.IsAvailable ? "Dostępny" : "Wypożyczony";
            Console.WriteLine($"{item.GetDetails()} | Status: {status}");
        }
    }
}