using Lensophy.Extension;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var secret = builder.Configuration.GetSection("openaiconfig:secret").Value;
if (secret is not null)
{
    builder.Services.AddLensophy(secret);
}

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();