using QLKhenThuongService.Extensions;
using ThiDuaKhenThuong.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddKhenThuongModules(builder.Configuration);
builder.Services.AddQuanTriApiClient(builder.Configuration["Services:QuanTriUrl"]!);
builder.Services.AddPhongTraoApiClient(builder.Configuration["Services:PhongTraoUrl"]!);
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
