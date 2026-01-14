using System;

#region Тип-значение Book
// Простая структура — копируется по значению
struct Book
{
    public string Title { get; set; }
    public string Author { get; set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
}
#endregion

#region Ссылочный тип Student
// Сложный объект — копируется по ссылке
class Student
{
    // Статический счетчик студентов
    private static int studentCount = 0;

    // Публичное свойство только для чтения
    public static int StudentCount => studentCount;

    public string Name { get; set; }
    public Book FavoriteBook { get; set; }

    public Student(string name, Book favoriteBook)
    {
        Name = name;
        FavoriteBook = favoriteBook;
        studentCount++;
    }
}
#endregion

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Система учета студентов ---");
        Console.WriteLine($"Начальное количество студентов в системе: {Student.StudentCount}");
        Console.WriteLine();

        // Создаем первого студента
        Student student1 = new Student(
            "Иван",
            new Book("Хоббит", "Дж. Р. Р. Толкин")
        );

        Console.WriteLine($"Создан студент {student1.Name}.");
        Console.WriteLine($"Текущее количество студентов в системе: {Student.StudentCount}");
        Console.WriteLine();

        // Создаем второго студента
        Student student2 = new Student(
            "Анна",
            new Book("Гарри Поттер", "Дж. К. Роулинг")
        );

        Console.WriteLine($"Создан студент {student2.Name}.");
        Console.WriteLine($"Текущее количество студентов в системе: {Student.StudentCount}");
        Console.WriteLine();

        // Эксперимент с копированием
        Console.WriteLine("--- Эксперимент с копированием ---");
        Console.WriteLine(
            $"Оригинальный студент: {student1.Name}, его любимая книга: " +
            $"\"{student1.FavoriteBook.Title}\" автора {student1.FavoriteBook.Author}."
        );
        Console.WriteLine();

        Console.WriteLine("...Копируем данные и вносим изменения...");

        // Копирование класса (по ссылке)
        Student copiedStudent = student1;

        // Копирование структуры (по значению)
        Book copiedBook = student1.FavoriteBook;

        Console.WriteLine("Изменяем имя у копии студента на 'Петр'.");
        copiedStudent.Name = "Петр";

        Console.WriteLine("Изменяем название у копии книги на 'Властелин Колец'.");
        copiedBook.Title = "Властелин Колец";

        Console.WriteLine();
        Console.WriteLine("Результат после изменений:");
        Console.WriteLine($"Имя оригинального студента (student1): {student1.Name}");
        Console.WriteLine(
            $"Название любимой книги оригинального студента (student1.FavoriteBook): " +
            $"{student1.FavoriteBook.Title}"
        );

        Console.WriteLine();
        Console.WriteLine("Вывод: Имя студента изменилось, так как классы копируются по ссылке.");
        Console.WriteLine("Вывод: Книга не изменилась, так как структуры копируются по значению.");
    }
}