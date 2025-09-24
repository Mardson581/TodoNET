using TodoNet.Models;

namespace TodoNet.Services;

public interface ITodoItemsService
{
    public Task<IEnumerable<TodoItem>> GetAll();
    public Task<TodoItem?> GetById(int Id);
    public Task<bool> RemoveById(int Id);
    public Task<bool> MarkAsCompleted(int Id);
    public Task<bool> MarkAsUncompleted(int Id);
    public Task<bool> Save(TodoItem Item);
}