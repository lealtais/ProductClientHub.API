var builder = WebApplication.CreateBuilder(args);
//class principal of the application to configure and run the web application.
// Add services to the container.
//

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();//se o ambiente que estiver executando essa API, se ele for um ambiente de desenvolvimento, ambiente de produção, o Swagger não vai ser gerado, ele não vai estar disponível por causa desse IF aqui.
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers(); 

app.Run();
