using Practice.Collections;

var stack = new SmartStack<string>(new[] { "Первый", "Второй" });
stack.Push("Третий");
stack.PushRange(new[] { "Четвёртый", "Пятый" });

Console.WriteLine($"Вершина: {stack.Peek()}");
Console.WriteLine($"Глубина 1: {stack[1]}");
Console.WriteLine($"Содержит «Первый»: {stack.Contains("Первый")}");
Console.WriteLine($"Элементов: {stack.Count}, ёмкость: {stack.Capacity}");
Console.WriteLine(string.Join(" → ", stack));
Console.WriteLine($"Снят элемент «{stack.Pop()}», ёмкость: {stack.Capacity}");
