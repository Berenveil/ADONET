using Microsoft.Data.Sqlite;
using System.Data;
using System;

using var connection = new SqliteConnection("Data Source=StoreDB.db;Foreign Keys=True;");
connection.Open();

using var command = connection.CreateCommand();

command.CommandText = @"
    CREATE TABLE IF NOT EXISTS Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL
    );
    
    CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    CategoryId INTEGER NOT NULL
    );
";
command.ExecuteNonQuery();

command.CommandText = "SELECT COUNT(*) FROM Categories;";

var dataSet = new DataSet("StoreDB");

var categoriesTable = new DataTable("Categories");
var colIdCategories = new DataColumn("Id", typeof(int))
{
    AutoIncrement = true,
    AutoIncrementSeed = 1,
    AutoIncrementStep = 1
};
dataSet.Columns.Add(colIdCategories);

var colNameCategories = new DataColumn("Name", typeof(string))
{
    Unique = true,
    AllowDBNull = false
};
dataSet.Columns.Add(colNameCategories);

categoriesTable.Rows.Add(null, "Еда");
categoriesTable.Rows.Add(null, "Сладости");
categoriesTable.Rows.Add(null, "Украшения");


var productTable = new DataTable("Product");
var colIdProduct = new DataColumn("Id", typeof(int))
{
    AutoIncrement = true,
    AutoIncrementSeed = 1,
    AutoIncrementStep = 1
};
dataSet.Columns.Add(colIdProduct);

var colTitleProduct = new DataColumn("Title", typeof(string))
{
    Unique = true,
    AllowDBNull = false
};
dataSet.Columns.Add(colTitleProduct);

var colPriceProduct = new DataColumn("Price", typeof(decimal))
{
    AllowDBNull = false
};
dataSet.Columns.Add(colPriceProduct);

var colCategoryIdProduct = new DataColumn("CategoryId", typeof(int))
{
    AllowDBNull = false
};
dataSet.Columns.Add(colCategoryIdProduct);

productTable.Rows.Add(null, "Лук", 200, 1);
productTable.Rows.Add(null, "Чупа-чупс", 186, 2);
productTable.Rows.Add(null, "Домик", 234, 3);

using var adapter = new SqlDataAdapter(
    "SELECT * FROM Categories",
    connection
);

using var adapter = new SqlDataAdapter(
    "SELECT * FROM Products",
    connection
);

categoriesAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
productsAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

categoryAdapter.Fill(dataSet, "Categories");
productAdapter.Fill(dataSet, "Products");

DataTable categoriesTable = dataSet.Tables["Categories"]!;
DataTable productsTable = dataSet.Tables["Products"]!;

var relation = new DataRelation(
    "Categ_Prod",
    categoriesTable.Columns["Id"]!,
    productsTable.Columns["CategoryId"]!
);
dataSet.Relations.Add(relation);

DataRow newProduct = productsTable.NewRow();

newProduct["Title"] = "Хлеб";
newProduct["Price"] = 180;
newProduct["CategoryId"] = 1;

productsTable.Rows.Add(newProduct);
Console.WriteLine($"После обновы: {newProduct.RowState}");

DataRow? product = productsTable.Rows.Find(1);
if (product != null)
{
    product["Price"] = 200;
    Console.WriteLine($"Произошло редактирование: {product.RowState}");
}

DataRow? product = productsTable.Rows.Find(2);
if (product != null)
{
    product["Price"] = 200;
    Console.WriteLine($"Произошло удаление: {product.RowState}");
}

var totalPrice = productsTable.Compute("SUM(Price)", "");
Console.WriteLine($"Общая стоимость: {totalPrice}");


