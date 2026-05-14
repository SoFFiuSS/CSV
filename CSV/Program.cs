string path = "sales.csv";

while (true)
{
    Console.WriteLine("\n=== МЕНЮ УПРАВЛЕНИЯ ТАБЛИЦЕЙ ===");
    Console.WriteLine("1. Создать базовую таблицу (сброс)");
    Console.WriteLine("2. Изменить конкретную ячейку");
    Console.WriteLine("3. Добавить новый столбец");
    Console.WriteLine("0. Выйти");
    Console.Write("Выберите действие: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            CreateDefaultTable(path);
            break;
        case "2":
            EditCell(path);
            break;
        case "3":
            AddColumn(path);
            break;
        case "0":
            Console.WriteLine("Выход из программы...");
            return;
        default:
            Console.WriteLine("Неизвестная команда. Попробуйте снова.");
            break;
    }
}

static void CreateDefaultTable(string path)
{
    var lines = new string[]
    {
                "Name,Age",
                "name1,25",
                "name2,30"
    };
    File.WriteAllLines(path, lines);
    Console.WriteLine("Таблица успешно создана/перезаписана!");
}
static void EditCell(string path)
{
    if (!File.Exists(path))
    {
        Console.WriteLine("Ошибка: Файл еще не создан. Выберите пункт 1.");
        return;
    }

    var lines = File.ReadAllLines(path);

    Console.Write($"Введите номер строки для изменения (от 0 до {lines.Length - 1}): ");
    if (int.TryParse(Console.ReadLine(), out int rowIndex) && rowIndex >= 0 && rowIndex < lines.Length)
    {
        var cells = lines[rowIndex].Split(',');

        Console.Write($"Введите номер столбца (от 0 до {cells.Length - 1}): ");
        if (int.TryParse(Console.ReadLine(), out int colIndex) && colIndex >= 0 && colIndex < cells.Length)
        {
            Console.Write($"Текущее значение: '{cells[colIndex]}'. Введите НОВОЕ значение: ");
            string newValue = Console.ReadLine();

            cells[colIndex] = newValue;

            lines[rowIndex] = string.Join(",", cells);
            File.WriteAllLines(path, lines);

            Console.WriteLine("Ячейка успешно обновлена!");
        }
        else Console.WriteLine("Некорректный номер столбца.");
    }
    else Console.WriteLine("Некорректный номер строки.");
}
static void AddColumn(string path)
{
    if (!File.Exists(path))
    {
        Console.WriteLine("Ошибка: Файл еще не создан. Выберите пункт 1.");
        return;
    }

    var lines = File.ReadAllLines(path);

    Console.Write("Введите название нового столбца (заголовок): ");
    string newColName = Console.ReadLine();

    Console.Write("Введите значение по умолчанию для остальных строк (например, 0 или пустоту): ");
    string defaultValue = Console.ReadLine();

    for (int i = 0; i < lines.Length; i++)
    {
        if (i == 0)
        {
            lines[i] += $",{newColName}";
        }
        else
        {
            lines[i] += $",{defaultValue}";
        }
    }

    File.WriteAllLines(path, lines);
    Console.WriteLine("Новый столбец успешно добавлен!");
}
