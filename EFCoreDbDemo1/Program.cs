using AutoMapper;
using EFCoreDbDemo1.Demo1DtoValidator;
using EFCoreDbDemo1.IRepository;
using EFCoreDbDemo1.Models;
using EFCoreDbDemol.DemoService;
using FluentValidation;
using FluentValidation.AspNetCore;// 添加 FluentValidation
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// 配置日志记录
builder.Logging.AddConsole();

// 添加控制器服务
builder.Services.AddControllers();
// 添加 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// 添加fluentvalidation
builder.Services.AddFluentValidationAutoValidation(); // 自动应用验证
builder.Services.AddValidatorsFromAssemblyContaining<Demo1DtoValidator>(); // 注册所有验证器
builder.Services.AddScoped<IDemoinfoService, Demoinfo>();
//添加automapper:唯一正确注册方式15.0.1版本
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(Assembly.GetExecutingAssembly());
});


#region 数据库配置dotnet list package

// 获取数据库连接字符串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = ServerVersion.AutoDetect(connectionString); // 自动检测版本
//控制台打印数据库版本
Console.WriteLine($"当前数据库版本：{serverVersion.Version}");

// 添加数据库上下文服务
builder.Services.AddDbContext<Demo1Context>(options =>
    options.UseMySql(connectionString, serverVersion)
);// 确认数据库存在
using (var scope = builder.Services.BuildServiceProvider().CreateScope())//创建服务作用域
{
    var dbContext = scope.ServiceProvider.GetRequiredService<Demo1Context>();//获取DbContext实例
    await dbContext.Database.EnsureCreatedAsync();  //创建数据库
}
#endregion

var app = builder.Build();

// 配置 HTTP 请求管道
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // 开发环境下使用详细异常页
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error"); // 生产环境下的错误处理
    app.UseHsts(); // HTTPS 重定向
}
app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());// 允许跨域
app.UseHttpsRedirection();
app.UseStaticFiles(); // 静态文件中间件
app.UseRouting(); // 路由中间件
app.UseAuthorization(); // 授权中间件
app.MapControllers(); // 映射控制器路由
app.Run(); // 运行应用
