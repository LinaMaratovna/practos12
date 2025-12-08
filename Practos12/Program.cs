string result;
int index;
Console.WriteLine("Введите строку текста:");
// Считывание введённой строки
result = Console.ReadLine();
// Цикл для обработки всех символов '['
for (int i = 0; i < result.Length; i++)
{
    index = -1;
    // Поиск первого вхождения символа '['
    index = result.IndexOf("[");
    // Если символ '[' найден
    if (index != -1)
    {
        // Удаление символа '['
        result = result.Remove(index, 1);
        // Вставка строки "((" вместо удалённого символа
        result = result.Insert(index, "((");
    }
}
// Цикл для обработки всех символов ']'
for (int i = 0; i < result.Length; i++)
{
    index = -1;
    // Поиск первого вхождения символа ']'
    index = result.IndexOf("]");
    // Если символ ']' найден
    if (index != -1)
    {
        // Удаление символа ']'
        result = result.Remove(index, 1);
        // Вставка строки "))" вместо удалённого символа
        result = result.Insert(index, "))");
    }
}
// Поиск первого вхождения дефиса
int firstTire = result.IndexOf("-");
// Поиск второго вхождения дефиса (начиная с позиции после первого)
int secondTire = result.IndexOf("-", firstTire + 1);
// Если найдены оба дефиса
if ((firstTire != -1) && (secondTire != -1))
    // Извлечение подстроки между первым и вторым дефисом
    result = result.Substring(firstTire + 1, secondTire - firstTire - 1);
// Вывод итогового результата
Console.WriteLine(result);