using System.ComponentModel;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Модуль_11._Взаємодія_з_файловою_системою_HW;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ------------------ Завдання 4: назва ресторану ------------------
// ------------------ Регулярний вираз ------------------
// Назва НЕ може містити символи  %  &  )  (
// ^           — початок рядка
// [^%&)(]+    — один або більше символів, що НЕ входять до набору % & ) (
// $           — кінець рядка
var nameRegex = new Regex(@"^[^%&\)\(]+$");

Console.Write("Введіть назву ресторану: ");
string? input = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Помилка: назва не може бути порожньою.");
    return;
}

if (!nameRegex.IsMatch(input))
{
    Console.WriteLine("Помилка: назва містить заборонені символи (%, &, ), ().");
    return;
}

if (input.Length < 2 || input.Length > 50)
{
    Console.WriteLine("Помилка: довжина назви має бути від 2 до 50 символів.");
    return;
}

Console.WriteLine($"Назва «{input}» пройшла перевірку");

// ------------------ Серіалізація (XML) ------------------
var restaurant = new Restaurant
{
    Name = input,
    Seats = 60,
    AverageBill = 450m
};

string dir = "data";
Directory.CreateDirectory(dir);
string xmlPath = Path.Combine(dir, "restaurant.xml");

var xml = new XmlSerializer(typeof(Restaurant));
using (var fs = new FileStream(xmlPath, FileMode.Create))
    xml.Serialize(fs, restaurant);

Console.WriteLine($"\nXML збережено: {xmlPath}");

using (var fs = new FileStream(xmlPath, FileMode.Open))
{
    var read = (Restaurant)xml.Deserialize(fs)!;
    Console.WriteLine($"Десеріалізовано з XML: {read.Name}\t" +
                      $"Місць: {read.Seats}\t" +
                      $"Середній чек: {read.AverageBill} грн");
}

// ------------------ Серіалізація (JSON) ------------------
string jsonPath = Path.Combine(dir, "restaurant.json");
var options = new JsonSerializerOptions
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};
File.WriteAllText(jsonPath, JsonSerializer.Serialize(restaurant, options));
Console.WriteLine($"\nJSON збережено: {jsonPath}");

var loaded = JsonSerializer.Deserialize<Restaurant>(File.ReadAllText(jsonPath))!;
Console.WriteLine($"Десеріалізовано з JSON: {loaded.Name}");

// ------------------ Атрибути ------------------
Type t = typeof(Restaurant);
var desc = t.GetCustomAttribute<DescriptionAttribute>();
Console.WriteLine($"\n{t.Name}: {desc?.Description}");
foreach (var p in t.GetProperties())
{
    var pd = p.GetCustomAttribute<DescriptionAttribute>();
    Console.WriteLine($"  {p.Name} — {pd?.Description}");
}

// ------------------ Завдання 5: перевірка адреси ------------------
// Лише англійські літери (A-Z, a-z) та цифри (0-9)
var addressRegex = new Regex(@"^[A-Za-z0-9]+$");

Console.Write("\nВведіть адресу ресторану (лише A-Z, a-z, 0-9): ");
string? address = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(address))
{
    Console.WriteLine("Помилка: адреса не може бути порожньою.");
    return;
}

if (!addressRegex.IsMatch(address))
{
    Console.WriteLine("Помилка: адреса може містити лише англійські літери та цифри " +
                      "(без пробілів, розділових знаків і кирилиці).");
    return;
}

if (address.Length < 3 || address.Length > 64)
{
    Console.WriteLine("Помилка: довжина адреси має бути від 3 до 64 символів.");
    return;
}

Console.WriteLine($"Адреса «{address}» пройшла перевірку ✔");

// ------------------ Серіалізація оновленого об'єкта ------------------
restaurant.Address = address;

// XML — перезаписуємо файл
using (var fs = new FileStream(xmlPath, FileMode.Create))
    xml.Serialize(fs, restaurant);

Console.WriteLine($"\nXML оновлено: {xmlPath}");
using (var fs = new FileStream(xmlPath, FileMode.Open))
{
    var read = (Restaurant)xml.Deserialize(fs)!;
    Console.WriteLine($"З XML: {read.Name} | {read.Address} | " +
                      $"місць: {read.Seats} | чек: {read.AverageBill} грн");
}

// JSON — перезаписуємо файл
File.WriteAllText(jsonPath, JsonSerializer.Serialize(restaurant, options));
Console.WriteLine($"\nJSON оновлено: {jsonPath}");
var loaded2 = JsonSerializer.Deserialize<Restaurant>(File.ReadAllText(jsonPath))!;
Console.WriteLine($"З JSON: {loaded2.Name} | {loaded2.Address}");

// ------------------ Атрибути (оновлений вивід) ------------------
Console.WriteLine();
foreach (var p in typeof(Restaurant).GetProperties())
{
    var pd = p.GetCustomAttribute<DescriptionAttribute>();
    Console.WriteLine($"  {p.Name} — {pd?.Description}");
}

// ------------------ Завдання 6: перевірка назви кухні ------------------
// Лише англійські літери в будь-якому регістрі
var cuisineRegex = new Regex(@"^[A-Za-z]+$");

Console.Write("\nВведіть назву кухні ресторану (italian, ukrainian, georgian, jewish тощо.): ");
string? cuisine = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(cuisine))
{
    Console.WriteLine("Помилка: назва кухні не може бути порожньою.");
    return;
}

if (!cuisineRegex.IsMatch(cuisine))
{
    Console.WriteLine("Помилка: назва кухні може містити лише англійські літери " +
                      "(без цифр, пробілів, дефісів і кирилиці).");
    return;
}

if (cuisine.Length < 3 || cuisine.Length > 30)
{
    Console.WriteLine("Помилка: довжина назви кухні має бути від 3 до 30 символів.");
    return;
}

// Нормалізуємо до нижнього регістру для збереження
string cuisineNormalized = cuisine.ToLowerInvariant();
Console.WriteLine($"Кухня «{cuisineNormalized}» пройшла перевірку ✔");

// ------------------ Серіалізація оновленого об'єкта ------------------
restaurant.Cuisine = cuisineNormalized;

// XML — перезаписуємо файл
using (var fs = new FileStream(xmlPath, FileMode.Create))
    xml.Serialize(fs, restaurant);

Console.WriteLine($"\nXML оновлено: {xmlPath}");
using (var fs = new FileStream(xmlPath, FileMode.Open))
{
    var read = (Restaurant)xml.Deserialize(fs)!;
    Console.WriteLine($"З XML: {read.Name} | {read.Address} | " +
                      $"кухня: {read.Cuisine} | місць: {read.Seats} | " +
                      $"чек: {read.AverageBill} грн");
}

// JSON — перезаписуємо файл
File.WriteAllText(jsonPath, JsonSerializer.Serialize(restaurant, options));
Console.WriteLine($"\nJSON оновлено: {jsonPath}");
var loaded3 = JsonSerializer.Deserialize<Restaurant>(File.ReadAllText(jsonPath))!;
Console.WriteLine($"З JSON: {loaded3.Name} | {loaded3.Address} | кухня: {loaded3.Cuisine}");

// ------------------ Атрибути (оновлений вивід) ------------------
Console.WriteLine();
foreach (var p in typeof(Restaurant).GetProperties())
{
    var pd = p.GetCustomAttribute<DescriptionAttribute>();
    Console.WriteLine($"  {p.Name} — {pd?.Description}");
}

// ------------------ Завдання 7: перевірка оцінки ------------------
// Оцінка від 1 до 12 (ціле число)
var ratingRegex = new Regex(@"^(?:[1-9]|1[0-2])$");

Console.Write("\nВведіть оцінку роботи ресторану (від 1 до 12): ");
string? ratingInput = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(ratingInput))
{
    Console.WriteLine("Помилка: оцінка не може бути порожньою.");
    return;
}

if (!ratingRegex.IsMatch(ratingInput))
{
    Console.WriteLine("Помилка: оцінка має бути цілим числом від 1 до 12 " +
                      "(без десяткової точки, знаків і провідних нулів).");
    return;
}

int rating = int.Parse(ratingInput);
Console.WriteLine($"Оцінка «{rating}» пройшла перевірку ✔");

// ------------------ Серіалізація оновленого об'єкта ------------------
restaurant.Rating = rating;

// XML — перезаписуємо файл
using (var fs = new FileStream(xmlPath, FileMode.Create))
    xml.Serialize(fs, restaurant);

Console.WriteLine($"\nXML оновлено: {xmlPath}");
using (var fs = new FileStream(xmlPath, FileMode.Open))
{
    var read = (Restaurant)xml.Deserialize(fs)!;
    Console.WriteLine($"З XML: {read.Name} | {read.Address} | " +
                      $"кухня: {read.Cuisine} | оцінка: {read.Rating} | " +
                      $"місць: {read.Seats} | чек: {read.AverageBill} грн");
}

// JSON — перезаписуємо файл
File.WriteAllText(jsonPath, JsonSerializer.Serialize(restaurant, options));
Console.WriteLine($"\nJSON оновлено: {jsonPath}");
var loaded4 = JsonSerializer.Deserialize<Restaurant>(File.ReadAllText(jsonPath))!;
Console.WriteLine($"З JSON: {loaded4.Name} | {loaded4.Address} | " +
                  $"кухня: {loaded4.Cuisine} | оцінка: {loaded4.Rating}");

// ------------------ Атрибути (оновлений вивід) ------------------
Console.WriteLine();
foreach (var p in typeof(Restaurant).GetProperties())
{
    var pd = p.GetCustomAttribute<DescriptionAttribute>();
    Console.WriteLine($"  {p.Name} — {pd?.Description}");
}

