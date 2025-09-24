using Microsoft.EntityFrameworkCore;
using TodoNet.Models;

namespace TodoNet.Data;

public class ItemsDbContext : DbContext
{
    public DbSet<TodoItem> TodoItems { get; set; }

    public ItemsDbContext(DbContextOptions options) : base(options) { }
}