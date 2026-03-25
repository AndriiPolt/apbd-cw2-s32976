namespace EquipmentRental.Models;

public abstract class User {
    public int Id { get; init; }
    public string Name { get; init; }
    public abstract int MaxItems { get; }
    protected User(int id, string name) { Id = id; Name = name; }
}

public class Student : User {
    public Student(int id, string name) : base(id, name) { }
    public override int MaxItems => 2;
}

public class Employee : User {
    public Employee(int id, string name) : base(id, name) { }
    public override int MaxItems => 5;
}