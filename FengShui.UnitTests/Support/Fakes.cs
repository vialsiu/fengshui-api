//--------in-memory stand-ins for the repositories, the services can't tell them apart from the sqlite ones
using FengShui.Api.Models;
using FengShui.Api.Repositories;

namespace FengShui.UnitTests.Support;

/// <summary>
/// a list pretending to be a database table, the shared part of every fake
/// </summary>
//------this only works because the services ask for interfaces, not the ef classes
//--ref https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices#stub-static-references
public class FakeRepository<T> : IRepository<T> where T : class
{
    private readonly Func<T, int> _idOf;

    /// <summary>the rows</summary>
    protected readonly List<T> Items;

    /// <summary>
    /// starts the fake table with some rows
    /// </summary>
    public FakeRepository(Func<T, int> idOf, IEnumerable<T> items)
    {
        _idOf = idOf;
        Items = items.ToList();
    }

    /// <inheritdoc />
    public Task<List<T>> GetAllAsync() => Task.FromResult(Items.ToList());

    /// <inheritdoc />
    public Task<T?> GetByIdAsync(int id) => Task.FromResult(Items.FirstOrDefault(i => _idOf(i) == id));

    /// <inheritdoc />
    public Task<bool> ExistsAsync(int id) => Task.FromResult(Items.Any(i => _idOf(i) == id));

    /// <inheritdoc />
    public Task<T> AddAsync(T entity)
    {
        Items.Add(entity);
        return Task.FromResult(entity);
    }

    /// <inheritdoc />
    public Task UpdateAsync(T entity) => Task.CompletedTask;

    /// <inheritdoc />
    public Task DeleteAsync(T entity)
    {
        Items.Remove(entity);
        return Task.CompletedTask;
    }
}

/// <summary>
/// fake rule storage
/// </summary>
public class FakeRuleRepository(IEnumerable<Rule> rules)
    : FakeRepository<Rule>(r => r.Id, rules), IRuleRepository
{
    /// <inheritdoc />
    public Task<List<Rule>> GetForRoomKindAsync(RoomKind kind) =>
        Task.FromResult(Items.Where(r => r.RoomKind == null || r.RoomKind == kind).ToList());

    /// <inheritdoc />
    public Task<Rule?> GetByCodeAsync(string code) => Task.FromResult(Items.FirstOrDefault(r => r.Code == code));
}

/// <summary>
/// fake room storage
/// </summary>
public class FakeRoomRepository(IEnumerable<Room> rooms)
    : FakeRepository<Room>(r => r.Id, rooms), IRoomRepository
{
    /// <inheritdoc />
    public Task<List<Room>> GetVisibleToAsync(int playerId, bool mineOnly) =>
        Task.FromResult(Items.Where(r => mineOnly ? r.PlayerId == playerId : r.PlayerId == null || r.PlayerId == playerId).ToList());

    /// <inheritdoc />
    public Task<(bool HasRequests, bool HasLayouts)> GetUsageAsync(int id) => Task.FromResult((false, false));
}

/// <summary>
/// fake request storage, requests come back with whatever was set on them
/// </summary>
public class FakeRequestRepository(IEnumerable<Request> requests)
    : FakeRepository<Request>(r => r.Id, requests), IRequestRepository
{
    /// <inheritdoc />
    public Task<List<Request>> GetAllWithDetailsAsync() => Task.FromResult(Items.ToList());

    /// <inheritdoc />
    public Task<Request?> GetWithDetailsAsync(int id) => Task.FromResult(Items.FirstOrDefault(r => r.Id == id));

    /// <inheritdoc />
    public Task<Layout?> GetStartLayoutAsync(int requestId) =>
        Task.FromResult(Items.FirstOrDefault(r => r.Id == requestId)?.Layouts?.FirstOrDefault(l => l.Kind == LayoutKind.Start));

    /// <inheritdoc />
    public Task UpdateWithInventoryAsync(Request request, List<InventoryItem> inventory) => Task.CompletedTask;

    /// <inheritdoc />
    public Task DeleteWithLayoutsAsync(Request request) => Task.CompletedTask;
}

/// <summary>
/// fake furniture type storage
/// </summary>
public class FakeFurnitureTypeRepository(IEnumerable<FurnitureType> types)
    : FakeRepository<FurnitureType>(f => f.Id, types), IFurnitureTypeRepository
{
    /// <inheritdoc />
    public Task<FurnitureType?> GetByCodeAsync(string code) => Task.FromResult(Items.FirstOrDefault(f => f.Code == code));

    /// <inheritdoc />
    public Task<Dictionary<string, FurnitureType>> GetByCodesAsync(IEnumerable<string> codes)
    {
        var wanted = codes.Distinct().ToList();
        return Task.FromResult(Items.Where(f => wanted.Contains(f.Code)).ToDictionary(f => f.Code));
    }

    /// <inheritdoc />
    public Task<bool> IsInUseAsync(int id) => Task.FromResult(false);
}