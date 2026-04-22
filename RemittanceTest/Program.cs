/*
修改處 1：加入 using RemittanceTest.Services;
修改處 2：加入 DI 註冊，讓 Controller 可注入 IRemittanceService
 */


using RemittanceTest.Services; // 【修改1】加入 Services namespace，因為下面要註冊 DI

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 【修改2】加入 DI 註冊
// 目的：讓 Controller 可以透過建構子注入 IRemittanceService
builder.Services.AddSingleton<IRemittanceService, RemittanceService>(); 

var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();