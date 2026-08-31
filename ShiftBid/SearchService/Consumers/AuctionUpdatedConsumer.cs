using Contracts;
using MassTransit;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.Consumers;

public class AuctionUpdatedConsumer : IConsumer<AuctionUpdated>
{
    public async Task Consume(ConsumeContext<AuctionUpdated> context)
    {
        Console.WriteLine("--> Consuming auction updated: " + context.Message.Id);

        var item = await DB.Find<Item>().OneAsync(context.Message.Id) 
            ?? throw new Exception("Cannot find item in mongodb to update");

        item.Make = context.Message.Make ?? item.Make;
        item.Model = context.Message.Model ?? item.Model;
        item.Year = context.Message.Year ?? item.Year;
        item.Color = context.Message.Color ?? item.Color;
        item.Mileage = context.Message.Mileage ?? item.Mileage;

        await item.SaveAsync();
    }
}
