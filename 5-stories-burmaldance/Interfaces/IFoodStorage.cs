using System.Threading;
using System.Threading.Tasks;

namespace calories_trecker.Interfaces;

public interface IFoodStorage
{
    Task SaveAsync(FoodMemento memento, CancellationToken ct = default);
    Task<FoodMemento?> LoadAsync();
    void ScheduleSave(FoodMemento memento);
}
