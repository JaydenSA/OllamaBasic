using LocalAiApi.Services;
using OllamaBasic.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Version = "v1",
        Title = "Swift Pos",
        Description = "A simple demo for Web API + Swagger",
        Contact = new Microsoft.OpenApi.OpenApiContact
        {
            Name = "Musa Ndlala",
            Email = "usandlala@yahoo.com"
        }
    });
});
builder.Services.AddHttpClient<IChatService, OllamaChatService>(
    client =>
    {
        client.BaseAddress =
            new Uri("http://localhost:11434");
    });

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();