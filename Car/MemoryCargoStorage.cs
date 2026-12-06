public class MemoryCargoStorage : CargoStorage{
    private readonly List<Cargo> items = new();
    private int nextId = 1;

    public void Add(string article, string name, double weight, double volume, CargoCategory category, DateTime Time){
        if (string.IsNull(cargo.Article))
            throw new ArgumentException("Артикул не может быть пустым");
        
        if (cargo == null){
            throw new ArgumentNullException(nameof(cargo), "Груза нет");
        }

        if (cargo.Weight <= 0){
            throw new ArgumentNullException(nameof(cargo), "Вес груза меньше или равен нулю");
        }

        if (cargo.Volume <= 0){
            throw new ArgumentNullException(nameof(cargo), "Объем груза меньше или равен нулю");
        }

        cargo.Id = nextId++;
        items.Add(cargo);
    }

    public void Remove(int id){
        var cargoRemove = items.FirstOrDefault(c => c.Id == id);

        if (cargoRemove == null){
            return false;
        }

        if (cargoRemove.AssignedSlot != null) {
            cargoRemove.AssignedSlot.StorageSlot = false;
        }

        return items.Remove(cargoRemove);
    }

    public IReadOnlyList<Cargo> GetAll() {
        return items.ToArray();
    }

    public IEnumerable<Cargo>FindByArticle(string article) {
        return items.Where(c => c.Article.Equals(article.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    public IEnumerable<Cargo> FindByCategory(CargoCategory category) {
        return items.Where(c => c.Category == category).ToArray();
    }
}