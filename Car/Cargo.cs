using System;

public class Cargo {
    public int Id {get; set;}
    public string Article {get; set;}
    public string Name {get; set;}
    public double Weight {get;set;}
    public double Volume {get;set;}
    public CargoCategory Category {get;set;}
    public DateTime Time {get;set;}
    public StorageSlot? AssignedSlot {get;set;}
    
    public Cargo(string article,string name, double weight, double volume, CargoCategory category, DateTime time) {
        Article = article;
        Name = name;
        Weight = weight;
        Volume = volume;
        Category = category;
        Time = DateTime.Now;
    }

    public override string ToString() => $"{Id}: {Article} - {Name}; / {Weight} / {Volume} - {Category} -- {Time} -- {AssignedSlot}";
}