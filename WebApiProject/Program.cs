using Infrastructure.Context;
using Infrastructure.Interface;
using Infrastructure.Service;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<DataContext>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IProgressBookService, ProgressBookService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IStudentGroupService, StudentGroupService>();
builder.Services.AddScoped<ITimeTableService, TimeTaableService>();

Log.Logger= new LoggerConfiguration().
WriteTo.Console().WriteTo.File("logs/app.log",rollingInterval: RollingInterval.Day,retainedFileCountLimit: 7).CreateLogger();
builder.Host.UseSerilog();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint(url: "/swagger/v1/swagger.json", name: "WebApiProject v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();