using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace calories_trecker;

public class MealGroup : INotifyPropertyChanged
{
    private readonly ObservableCollection<FoodItem> _foods;
    private readonly string _mealTime;

    public MealGroup(ObservableCollection<FoodItem> foods, string mealTime)
    {
        _foods = foods;
        _mealTime = mealTime;
        _foods.CollectionChanged += (s, e) => 
        {
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(Count));
        };
    }

    public int Calories => _foods.Where(f => f.MealTime == _mealTime).Sum(f => f.Calories);

    public int Count => _foods.Count(f => f.MealTime == _mealTime);

    public ObservableCollection<FoodItem> GetFoods()
        => new(_foods.Where(f => f.MealTime == _mealTime).ToList());

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}