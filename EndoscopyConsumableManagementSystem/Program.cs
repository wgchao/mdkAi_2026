using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Repositories;
using EndoscopyConsumableManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// 配置NLog
var enableLogging = builder.Configuration.GetValue<bool>("Logging:EnableLogging", true);
if (enableLogging)
{
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Debug);
    builder.Host.UseNLog();
}
else
{
    // 禁用日志
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole(); // 保留控制台输出，但不使用NLog
}

// Add services to the container.

// 配置数据库连接
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 添加CORS配置
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// 注册仓库
builder.Services.AddScoped<ConsumableRepository>();
builder.Services.AddScoped<SupplierRepository>();
builder.Services.AddScoped<SupplierRatingRepository>();
builder.Services.AddScoped<DeviceRepository>();
builder.Services.AddScoped<InventoryRepository>();

// 注册服务
builder.Services.AddScoped<ConsumableService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<DeviceService>();
builder.Services.AddScoped<InventoryService>();

// 添加控制器，配置JSON序列化保持PascalCase
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // 保持原始属性名称
    });

// 添加Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 初始化数据库
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        var context = services.GetRequiredService<AppDbContext>();
        // 自动创建数据库和表结构
        logger.LogInformation("开始数据库初始化...");
        
        // 检查SupplierRatings表是否存在，如果不存在则创建
        var connection = context.Database.GetDbConnection();
        connection.Open();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
                IF NOT EXISTS (
                    SELECT * FROM sys.objects 
                    WHERE object_id = OBJECT_ID(N'[dbo].[SupplierRatings]') 
                    AND type in (N'U')
                )
                BEGIN
                    CREATE TABLE [dbo].[SupplierRatings](
                        [Id] INT IDENTITY(1,1) PRIMARY KEY,
                        [SupplierId] INT NOT NULL,
                        [ProductQuality] INT NOT NULL,
                        [ServiceAttitude] INT NOT NULL,
                        [DeliveryTimeliness] INT NOT NULL,
                        [PriceReasonableness] INT NOT NULL,
                        [Comment] NVARCHAR(MAX),
                        [RatingDate] DATETIME NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT [FK_SupplierRatings_Suppliers] FOREIGN KEY ([SupplierId]) 
                            REFERENCES [dbo].[Suppliers]([Id])
                    )
                    PRINT '创建了SupplierRatings表'
                END
                ELSE
                BEGIN
                    PRINT 'SupplierRatings表已存在'
                END
            ";
            command.ExecuteNonQuery();
        }
        connection.Close();
        
        var created = context.Database.EnsureCreated();
        logger.LogInformation($"数据库初始化完成，是否创建了新数据库: {created}");
        logger.LogInformation("数据库名称: " + context.Database.GetDbConnection().Database);
        logger.LogInformation("数据库连接字符串: " + context.Database.GetDbConnection().ConnectionString);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "数据库初始化失败");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

// 使用CORS
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
