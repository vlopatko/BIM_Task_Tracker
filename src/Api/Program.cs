using System.Text.Json.Serialization;
using Tracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tracker")
    ?? throw new InvalidOperationException("ConnectionStrings:Tracker is required."));
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
var app = builder.Build();
app.MapControllers();
app.Run();
