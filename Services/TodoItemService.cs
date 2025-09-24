using TodoNet.Data;
using TodoNet.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoNet.Services;

public class TodoItemsService : ITodoItemsService
{
    private readonly ItemsDbContext _db;
    private readonly ILogger<TodoItemsService> _logger;

    public TodoItemsService(ItemsDbContext db, ILogger<TodoItemsService> logger)
    {
        this._logger = logger;
        this._db = db;
    }

    public async Task<IEnumerable<TodoItem>> GetAll()
    {
        return await _db.TodoItems.ToListAsync();
    }

    public async Task<TodoItem?> GetById(int Id)
    {
        return await _db.TodoItems.FirstOrDefaultAsync(item => item.Id == Id);
    }

    public async Task<bool> RemoveById(int Id)
    {
        TodoItem? item = await GetById(Id);
        if (item != null)
        {
            _db.TodoItems.Remove(item);
            return await SaveChanges();
        }
        return false;
    }

    public async Task<bool> Save(TodoItem Item)
    {
        TodoItem? item = await GetById(Item.Id);
        if (item != null)
        {
            if(Item.IsCompleted)
                item.MarkCompleted();
            else
                item.MarkUncompleted();
            item.SetName(Item.Name);
            _db.TodoItems.Update(item);
        }
        else
            await _db.TodoItems.AddAsync(Item);
        return await SaveChanges();
    }

    public async Task<bool> MarkAsCompleted(int Id)
    {
        TodoItem? item = await GetById(Id);
        if (item != null)
        {
            item.MarkCompleted();
            return await Save(item);
        }
        return false;
    }

    public async Task<bool> MarkAsUncompleted(int Id)
    {
        TodoItem? item = await GetById(Id);
        if (item != null)
        {
            item.MarkUncompleted();
            return await Save(item);
        }
        return false;
    }

    protected async Task<bool> SaveChanges()
    {
        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not save changes.");
            return false;
        }
    }
}