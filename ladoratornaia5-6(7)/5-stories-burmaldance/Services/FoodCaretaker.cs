using System;
using System.ComponentModel;
using calories_trecker.Interfaces;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace calories_trecker.Services;

/// <summary>
/// Паттерн Caretaker (Опекун) из Memento — отвечает за сохранение
/// и восстановление снимков списка продуктов (FoodMemento).
///
/// Зачем это нужно:
/// Автоматически сохраняет дневник питания при любом изменении
/// и восстанавливает его при запуске приложения.
///
/// Как это работает:
/// 1) ScheduleSave() вызывается после каждой команды (Add/Delete).
/// 2) Debounce 300 мс — если изменения идут подряд, ждём окончания серии.
/// 3) SaveAsync() сериализует FoodMemento в JSON и записывает в foods.json.
/// 4) LoadAsync() вызывается при старте — читает файл и возвращает снимок.
/// </summary>
public class FoodCaretaker : INotifyPropertyChanged, IFoodStorage
{
    private readonly string _filePath;
    private CancellationTokenSource? _debounceCts;
    private bool _isSaving;
    private string? _lastError;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Идёт ли сейчас сохранение. UI привязывается к этому свойству
    /// для показа/скрытия индикатора загрузки.
    /// </summary>
    public bool IsSaving
    {
        get => _isSaving;
        private set
        {
            if (_isSaving != value)
            {
                _isSaving = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Последняя ошибка хранения данных. UI может показывать её пользователю,
    /// чтобы ошибка не была скрыта без уведомления.
    /// </summary>
    public string? LastError
    {
        get => _lastError;
        private set
        {
            if (_lastError != value)
            {
                _lastError = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(LastError);

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void RecordError(string operation, Exception exception)
    {
        var message = $"{operation} failed: {exception.Message}";
        LastError = message;
        Debug.WriteLine(message);
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    /// <summary>Путь к файлу сохранения в AppData.</summary>
    public static string SaveFilePath
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "FoodDiary",
            "foods.json");

    public FoodCaretaker() : this(SaveFilePath)
    {
    }

    // Внутренний конструктор для тестов — принимает произвольный путь
    internal FoodCaretaker(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    /// <summary>Запланировать сохранение с debounce 300 мс.</summary>
    public async void ScheduleSave(FoodMemento memento)
    {
        _debounceCts?.Cancel();
        _debounceCts = new CancellationTokenSource();
        var token = _debounceCts.Token;

        try
        {
            await Task.Delay(300, token);
            await SaveAsync(memento, token);
        }
        catch (OperationCanceledException)
        {
            // Пришло новое изменение раньше — нормально, игнорируем
        }
    }

    /// <summary>Записать снимок в файл немедленно.</summary>
    public async Task SaveAsync(FoodMemento memento, CancellationToken ct = default)
    {
        IsSaving = true;
        LastError = null;

        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(_filePath))
            {
                var backupPath = _filePath + ".bak";
                File.Copy(_filePath, backupPath, overwrite: true);
            }

            var json = JsonSerializer.Serialize(memento, JsonOptions);
            await File.WriteAllTextAsync(_filePath, json, ct);
        }
        catch (IOException ex)
        {
            RecordError("Save", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            RecordError("Save", ex);
        }
        catch (Exception ex)
        {
            RecordError("Save", ex);
        }
        finally
        {
            IsSaving = false;
        }
    }

    /// <summary>Загрузить снимок из файла (при старте приложения).</summary>
    public async Task<FoodMemento?> LoadAsync()
    {
        LastError = null;

        if (!File.Exists(_filePath))
            return null;

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<FoodMemento>(json);
        }
        catch (JsonException ex)
        {
            RecordError("Load", ex);
            return null;
        }
        catch (IOException ex)
        {
            RecordError("Load", ex);
            return null;
        }
        catch (UnauthorizedAccessException ex)
        {
            RecordError("Load", ex);
            return null;
        }
    }
}
