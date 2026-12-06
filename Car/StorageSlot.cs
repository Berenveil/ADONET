public class StorageSlot {
    public int Zone {get; set;}
    public string Rack {get; set;}
    public string Shelf {get; set;}
    public double MaxCarrying{get; set;}
    public EmploymentStatus Status {get; set;}

    public StorageSlot(int zone, string rack, string shelf, double maxCarrying)
    {
        Zone = zone;
        Rack = rack;
        Shelf = shelf;
        MaxCarrying = maxCarrying;
    }

    public override string ToString() => $"{Zone} / {Rack} / {Shelf} - {MaxCarrying}: {Status}";
}