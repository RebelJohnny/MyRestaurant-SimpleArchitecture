using MyRestaurant.DAL.Connection;
using MyRestaurant.Framework.Helpers;
using MyRestaurant.Framework.HttpContext;
using MyRestaurant.Framework.Querying.Filters;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter<FilterFn>());
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IContextAccessor, ContextAccessor>();
builder.Services.AddSingleton<ITimestampIdGenerator, TimestampIdGenerator>();
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>(_ => new SqlConnectionFactory(builder.Configuration.GetConnectionString("Restaurant") ?? throw new ArgumentNullException("Connection string is missing!")));
builder.Services.AddSwaggerGen();
builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(builder =>
    {
        builder
        .WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithExposedHeaders("X-Total-Count", "X-Page-Index", "X-Page-Size", "X-Total-Pages");
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Restaurant API");
    });
}
app.UseCors(opt =>
{
    opt.SetIsOriginAllowed(origin => true)
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials();
});
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
