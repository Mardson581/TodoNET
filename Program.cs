using Microsoft.EntityFrameworkCore;
using TodoNet.Data;
using TodoNet.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ItemsDbContext>(options =>
    options.UseInMemoryDatabase("InMemoryDb")
);
builder.Services.AddControllers();
builder.Services.AddScoped<ITodoItemsService, TodoItemsService>();

var app = builder.Build();
app.UseHttpsRedirection();
app.MapControllerRoute("default", "/{controller}/{action}/{id?}");
app.Run();
