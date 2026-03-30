using academico.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// >>> AQUI É O LUGAR CORRETO PARA REGISTRAR O REPOSITÓRIO <<<
// Tem que ser SEMPRE antes do builder.Build()
builder.Services.AddSingleton<IProjetoRepository, ProjetoInMemoryRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();