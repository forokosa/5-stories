using System.IO;
using System.Text.Json;
using calories_trecker.Interfaces;
using calories_trecker.Services;

namespace calories_trecker.Tests;

public class FoodCaretakerTests : IDisposable
{
    private readonly string _testFolder =
        Path.Combine(Path.GetTempPath(), $"foods_test_{Guid.NewGuid()}");

    private string TestFilePath => Path.Combine(_testFolder, "foods.json");
    private string BackupFilePath => TestFilePath + ".bak";

    private FoodCaretaker CreateCaretaker() => new(TestFilePath);

    public void Dispose()
    {
        if (Directory.Exists(_testFolder))
            Directory.Delete(_testFolder, recursive: true);
    }

    [Fact]
    public void SaveFilePath_ContainsFoodDiaryAndFoodsJson()
    {
        Assert.Contains("FoodDiary", FoodCaretaker.SaveFilePath);
        Assert.EndsWith("foods.json", FoodCaretaker.SaveFilePath);
    }

    [Fact]
    public async Task SaveAsync_WritesCorrectJsonToFile()
    {
        var caretaker = CreateCaretaker();
        var memento = new FoodMemento(new List<FoodItemSnapshot>
        {
            new("Гречка", 200, 340, "Обед")
        });

        await caretaker.SaveAsync(memento);

        Assert.True(File.Exists(TestFilePath));
        var json = await File.ReadAllTextAsync(TestFilePath);
        var loaded = JsonSerializer.Deserialize<FoodMemento>(json);

        Assert.NotNull(loaded);
        Assert.Single(loaded!.Foods);
        Assert.Equal("Гречка", loaded.Foods[0].Name);
        Assert.Equal("Обед",   loaded.Foods[0].MealTime);
    }

    [Fact]
    public async Task LoadAsync_RestoresFromJsonFile()
    {
        var caretaker = CreateCaretaker();
        var original = new FoodMemento(new List<FoodItemSnapshot>
        {
            new("Творог", 150, 165, "Завтрак")
        });

        await caretaker.SaveAsync(original);
        var loaded = await caretaker.LoadAsync();

        Assert.NotNull(loaded);
        Assert.Equal("Творог",  loaded!.Foods[0].Name);
        Assert.Equal("Завтрак", loaded.Foods[0].MealTime);
    }

    [Fact]
    public async Task LoadAsync_WhenNoFileExists_ReturnsNull()
    {
        var caretaker = CreateCaretaker();
        var result = await caretaker.LoadAsync();
        Assert.Null(result);
    }

    [Fact]
    public async Task LoadAsync_WhenJsonIsInvalid_ReturnsNull()
    {
        Directory.CreateDirectory(_testFolder);
        await File.WriteAllTextAsync(TestFilePath, "{ broken json");

        var caretaker = CreateCaretaker();
        var loaded = await caretaker.LoadAsync();

        Assert.Null(loaded);
    }

    [Fact]
    public async Task SaveAsync_CreatesDirectoryAutomatically()
    {
        var caretaker = CreateCaretaker();
        var memento = new FoodMemento(new List<FoodItemSnapshot>());

        await caretaker.SaveAsync(memento);

        Assert.True(File.Exists(TestFilePath));
    }

    [Fact]
    public async Task SaveAsync_CreatesBackupFileWhenFileExists()
    {
        var caretaker = CreateCaretaker();
        var first = new FoodMemento(new List<FoodItemSnapshot> { new("Первый", 100, 100, "Завтрак") });
        var second = new FoodMemento(new List<FoodItemSnapshot> { new("Второй", 200, 200, "Обед") });

        await caretaker.SaveAsync(first);
        await caretaker.SaveAsync(second);

        Assert.True(File.Exists(BackupFilePath));
        var backup = JsonSerializer.Deserialize<FoodMemento>(await File.ReadAllTextAsync(BackupFilePath));
        Assert.NotNull(backup);
        Assert.Equal("Первый", backup!.Foods[0].Name);
    }

    [Fact]
    public async Task SaveAndLoad_RoundTrip_PreservesAllFields()
    {
        var caretaker = CreateCaretaker();
        var memento = new FoodMemento(new List<FoodItemSnapshot>
        {
            new("Рис",    250, 325, "Обед"),
            new("Курица", 180, 297, "Обед"),
        });

        await caretaker.SaveAsync(memento);
        var loaded = await caretaker.LoadAsync();

        Assert.NotNull(loaded);
        Assert.Equal(2,         loaded!.Foods.Count);
        Assert.Equal("Рис",     loaded.Foods[0].Name);
        Assert.Equal("Курица",  loaded.Foods[1].Name);
    }

    [Fact]
    public async Task SaveAsync_WhenDirectoryIsActuallyFile_SetsLastError()
    {
        var invalidDirectory = Path.Combine(_testFolder, "not_a_directory");
        Directory.CreateDirectory(_testFolder);
        await File.WriteAllTextAsync(invalidDirectory, "not a directory");

        var caretaker = new FoodCaretaker(Path.Combine(invalidDirectory, "foods.json"));
        await caretaker.SaveAsync(new FoodMemento(new List<FoodItemSnapshot>()));

        Assert.NotNull(caretaker.LastError);
        Assert.Contains("save", caretaker.LastError, StringComparison.OrdinalIgnoreCase);
        Assert.True(caretaker.HasError);
    }

    [Fact]
    public async Task SaveAsync_IsSavingFalseAfterCompletion()
    {
        var caretaker = CreateCaretaker();
        await caretaker.SaveAsync(new FoodMemento(new List<FoodItemSnapshot>()));
        Assert.False(caretaker.IsSaving);
    }
}
