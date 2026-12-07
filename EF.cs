using Microsoft.EntityFrameworkCore;
class ToDOList
{
public int Id {get; set;}
public string Title {get; set;}
public int CountRows {get; set;}
public DateTime Time {get; set;}
}


class AppDbContext : DbContext
{
public DbSet<ToDOList> ToDOLists {get; set;}
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
optionsBuilder.UseSqlite(«Data Source=point.db»);
    }
}


using var db = new AppDbContext();
db.Database.EnsureCreated(); 
Createvar newPoint = new ToDOList {Title = «Задача», CountRows = 25, Time = DateTime.Now};
db.ToDOLists.Add(newPoint);
db.SaveChanges(); 


//Read
var lists = db.ToDOLists.ToList();
foreach (var list in lists) 
{ 
Console.WriteLine($»{list.Id} {list.Title} {list.CountRows} {list.Time}»); 
} 


var listToCondition = db.ToDOLists.Where(l => l.CountRows > 20).ToList();
foreach (var list in listToCondition) 
{ 
Console.WriteLine($»{list.Id} {list.Title} {list.CountRows} {list.Time}»); 
} 
//Update
var listToUpdate = db.ToDOLists.FirstOrDefault(l => l.Title == «Задача»);
if (listToUpdate != null) 
{ 
listToUpdate.CountRows = 20; 
db.SaveChanges(); 
} 
//Delete
var listToDelete = db.ToDOLists.FirstOrDefault(l => l.Title == «Задача»);
if (listToDelete != null) 
{ 
db.ToDOList.Remove(listToDelete); 
db.SaveChanges(); 
}
