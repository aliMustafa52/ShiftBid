using Contracts;
using MassTransit;
using Mapster;
using SearchService.Models;
using MongoDB.Entities;

namespace SearchService.Consumers;

public class AuctionCreatedConsumer : IConsumer<AuctionCreated>
{
    public async Task Consume(ConsumeContext<AuctionCreated> context)
    {
        Console.WriteLine("--> Consuming auction created: " + context.Message.Id);

        var item = context.Message.Adapt<Item>();
        
        //if (item.Model == "Foo") throw new ArgumentException("Cannot sell cars with name of Foo");

        // MongoDB.Entities uses string ID
        item.ID = context.Message.Id.ToString();

        await item.SaveAsync();
    }
}
