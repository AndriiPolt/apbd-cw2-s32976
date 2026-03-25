namespace EquipmentRental.Models;

public abstract class Equipment {
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; init; }
    public bool IsAvailable { get; set; } = true;
    protected Equipment(string name) => Name = name;
    public abstract string GetDetails();
}

public class Laptop : Equipment {
    public int Ram { get; init; }
    public Laptop(string name, int ram) : base(name) => Ram = ram;
    public override string GetDetails() => $"[Laptop] {Name}, RAM: {Ram}GB";
}

public class Camera : Equipment {
    public string Resolution { get; init; }
    public Camera(string name, string res) : base(name) => Resolution = res;
    public override string GetDetails() => $"[Aparat] {Name}, Rozdzielczość: {Resolution}";
}

public class Projector : Equipment {
    public int Lumens { get; init; }
    public Projector(string name, int lumens) : base(name) => Lumens = lumens;
    public override string GetDetails() => $"[Projektor] {Name}, Jasność: {Lumens}lm";
}