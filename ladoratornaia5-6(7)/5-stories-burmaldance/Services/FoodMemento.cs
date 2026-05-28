using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace calories_trecker.Interfaces;

/// <summary>
/// Паттерн Memento (Хранитель) — неизменяемый снимок списка продуктов
/// в определённый момент времени.
///
/// Зачем это нужно:
/// Позволяет сохранить текущее состояние дневника питания и восстановить
/// его при следующем запуске приложения.
/// Объект-снимок неизменяем — сохранённые данные нельзя случайно повредить.
///
/// Как это работает:
/// 1) Originator (MainViewModel) создаёт FoodMemento через CreateMemento().
/// 2) Caretaker (FoodCaretaker) сериализует его в JSON и записывает в файл.
/// 3) При загрузке Caretaker десериализует FoodMemento и передаёт Originator
///    через RestoreMemento() — дневник восстанавливается.
/// </summary>
public record FoodMemento(
    [property: JsonPropertyName("foods")] List<FoodItemSnapshot> Foods
);

/// <summary>Снимок одного продукта питания.</summary>
public record FoodItemSnapshot(
    [property: JsonPropertyName("name")]     string Name,
    [property: JsonPropertyName("weight")]   double Weight,
    [property: JsonPropertyName("calories")] int    Calories,
    [property: JsonPropertyName("mealTime")] string MealTime
);
