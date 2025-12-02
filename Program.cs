using MQttIoT.Hubs;
using MQttIoT.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC (Views) + SignalR para tempo real
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

// Registra o serviço MQTT como hosted service (roda em background)
builder.Services.AddHostedService<MqttService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();  // Recomendado para usar WSS em produção
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Mapeia o hub em /sensorHub (URL usada pelo JavaScript no browser)
app.MapHub<SensorHub>("/sensorHub");

// Rota padrão MVC -> Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();