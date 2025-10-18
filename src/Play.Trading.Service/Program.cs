using common.Authentication;
using common.Filters.Swashbuckle;
using common.MassTransit;
using common.MongoDB;
using common.Settings;
using common.Swagger;
using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Order.Contracts;
using Play.Trading.Service.Settings;
using Play.Trading.Service.StateMachines;
using System;
using System.Reflection;
using User.Contracts;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddMongo();
builder.Services.AddMassTransit(configure =>
{
    configure.UsingPlayRabbitMq();
    configure.AddSagaStateMachine<PurchaseStateMachine, PurchaseState>()
    .MongoDbRepository(r =>
    {
        var serviceSettings = builder.Configuration.GetSection(nameof(ServiceSettings))
                                                            .Get<ServiceSettings>();
        var mongoSettings = builder.Configuration.GetSection(nameof(MongoDbSettings))
                                                           .Get<MongoDbSettings>();

        r.Connection = mongoSettings.ConnectionString;
        r.DatabaseName = serviceSettings.ServiceName;
    });
});

var queueSettings = builder.Configuration.GetSection(nameof(QueueSettings))
                                                          .Get<QueueSettings>();
EndpointConvention.Map<GrantItem>(new Uri(queueSettings.GrantItemsQueueAddress));
EndpointConvention.Map<DebitGil>(new Uri(queueSettings.DebitGilQueueAddress));
EndpointConvention.Map<SubtractItems>(new Uri(queueSettings.SubtractItemsQueueAddress));
builder.Services.AddApplicationConfig(builder.Configuration);

builder.Services.AddSeqLogging();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerDocs(
    title: "Trading Microservice API",
    description: "Handles Purchase management",
    version: "v1"
);
builder.Services.AddSwaggerGen(c =>
{
    c.SchemaFilter<SnakeCaseDictionaryFilter>();
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);

    c.CustomSchemaIds(type => type.FullName);

    c.SchemaFilter<SnakeCaseDictionaryFilter>();
});
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(
     options =>
     {
         options.SwaggerEndpoint("/swagger/v1/swagger.json", "Trading Service API");
     });

app.UseHttpsRedirection();
app.UseCors("AllowAllOrigins");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
