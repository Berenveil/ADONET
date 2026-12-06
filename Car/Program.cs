public class Program {
    CargoStorage storage = new MemoryCargoStorage();

    private static readonly List<StorageSlot> slots = new()
        {
            new StorageSlot(245, "A58", "S", 500),
            new StorageSlot(25, "C6", "F", 10.5),
            new StorageSlot(13, "V12", "G", 50.2),
            new StorageSlot(8, "T7", "L", 2)
        };

    static void Main(){
                while(true){
                    Console.WriteLine("\nСистема управления: \n" +
                    "1. Прием груза на склад \n" +
                    "2. Выдача груза со склада(понадобится айди) \n" +
                    "3. Список всех грузов \n" +
                    "4. Поиск по категории \n" +
                    "5. Поиск по артикулу \n" +
                    "6. Выход");
                try{
                    switch (Read("Выберите действие: "))
                    {
                        case "1":
                            var cargo = storage.Add(Read("Артикуль: "), Read("Название: "), ReadNumber("Вес: ", allowZero: false), ReadNumber("Объем: ", allowZero: false), ChooseCategory(), DateTime.Now);
                            var slot = slots.Where(s => s.Status == EmploymentStatus.Free && s.MaxCarrying >= cargo.Weight)
                                .OrderBy(s => s.MaxCarrying)
                                .FirstOrDefault();
                            if (slot != null){
                                slot.Status = EmploymentStatus.Occupied;
                                cargo.AssignedSlot = slot;
                                Console.WriteLine($"Груз принят, Id: {cargo.Id}");
                            }
                            else
                            {
                                Console.WriteLine($"Груз принят! Iв: {cargo.Id}. Но свободных ячеек нет (размещен в общей зоне)");
                            }
                            break;
                        case "2":
                            if (!int.TryParse(Read("Id груза: "), out int id) || id <= 0)
                                Console.WriteLine("Id должен быть целым положительным числом");
                            else
                                Console.WriteLine(storage.Remove(id) ? "Груз выдан" : "Груз не найден");
                            break;
                        case "3":
                            PrintCargoMenu(storage.GetAll());
                            break;
                        case "4":
                            PrintCargoMenu(storage.FindByCategory(ChooseCategory()));                           
                            break; 
                        case "5":
                            PrintCargoMenu(storage.FindByArticle(Read("Артикул: ")));                            
                            break; 
                        case "6":
                            return;
                        default:
                            ShowMessage("Ошибка");
                            break;
                    }
                }
                catch (EndOfStreamException){
                    return;
                }
                catch (ArgumentException error){
                    Console.WriteLine(error.Message);
                }
            }
        }

        private static string Read(string textCargo)
        {
            Console.Write(textCargo);
            string? input = Console.ReadLine();
            if (input == null) throw new EndOfStreamException();
            return input.Trim();
        }

        private static double ReadNumber(string textCargo, bool allowZero)
        {
            while (true)
            {
                string input = Read(textCargo).Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                {
                    if (allowZero ? result >= 0 : result > 0)
                        return result;
                }
                Console.WriteLine("Ошибка");
            }
        }

        private static CargoCategory ChooseCategory()
        {
            while (true)
            {
                Console.WriteLine("Категории: 1 - Стандартный, 2 - Скоропортящийся, 3 - Опасный, 4 - Хрупкий");
                if (int.TryParse(Read("Выберите номер категории: "), out int choice) && Enum.IsDefined(typeof(CargoCategory), choice))
                {
                    return (CargoCategory)choice;
                }
                Console.WriteLine("Ошибка");
            }
        }
        private static void PrintCargoMenu(IEnumerable<Cargo> cargos)
        {
            var list = cargos.ToList();
            if (!list.Any())
            {
                Console.WriteLine("Список пустой");
                return;
            }

            Console.WriteLine($"{"Id"} | {"Артикул"} | {"Название"} | {"Вес"} | {"Объем"} | {"Категория"} | {"Ячейка"}");
            foreach (var c in list)
            {
                string slotInfo = c.AssignedSlot != null ? c.AssignedSlot.ToString() : "Общая зона";
                Console.WriteLine($"{c.Id} | {c.Article} | {c.Name} | {c.Weight} | {c.Volume} | {c.Category} | {slotInfo}");
            }
    }
}