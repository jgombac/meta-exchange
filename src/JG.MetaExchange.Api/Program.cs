using JG.MetaExchange.Core.Interfaces;
using JG.MetaExchange.Core.OrderMatchers;
using JG.MetaExchange.DataAccess;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MetaExchange API", Version = "v1" });
});

builder.Services.AddSingleton<IOrderBookProvider, OrderBookProvider>(_ => new OrderBookProvider(1));
builder.Services.AddScoped<IOrderMatcher>(provider =>
{
    var dataProvider = provider.GetRequiredService<IOrderBookProvider>();
    return new OrderMatcher(
        [
            new BuyOrderMatchingStrategy(),
            new SellOrderMatchingStrategy()
        ],
        dataProvider
    );
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
