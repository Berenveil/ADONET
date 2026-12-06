public interface CargoStorage {
    Cargo Add(string article, string name, double weight, double volume, CargoCategory category, DateTime Time);
    bool Remove(int id);
    IReadOnlyList<Cargo> GetAll();
    IEnumerable<Cargo> FindByCategory(CargoCategory category);
    IEnumerable<Cargo> FindByArticle(string article);
}