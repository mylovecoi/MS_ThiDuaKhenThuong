

using PhongTraoThiDuaService.Extensions;
using ThiDuaKhenThuong.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddPhongTraoThiDuaModules(builder.Configuration);
builder.Services.AddQuanTriApiClient(builder.Configuration["Services:QuanTriUrl"]!);
builder.Services.AddKhenThuongApiClient(builder.Configuration["Services:KhenThuongUrl"]!);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
