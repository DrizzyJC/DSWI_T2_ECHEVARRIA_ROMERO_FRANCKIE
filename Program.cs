using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Data;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddScoped<PasajesRepository>();
builder.Services.AddHttpClient<PasajesApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7220/");
});
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting(); app.MapRazorPages(); app.MapControllers();
app.Run();
