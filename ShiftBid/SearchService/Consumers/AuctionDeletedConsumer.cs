using Contracts;
using MassTransit;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.Consumers;

public class AuctionDeletedConsumer : IConsumer<AuctionDeleted>
{
    public async Task Consume(ConsumeContext<AuctionDeleted> context)
    {
        Console.WriteLine("--> Consuming AuctionDeleted: " + context.Message.Id);

        // Delete the item directly from MongoDB by its ID
        var result = await DB.DeleteAsync<Item>(context.Message.Id);

        // Optional: Throw an exception if nothing was deleted so MassTransit can retry or fault it
        if (!result.IsAcknowledged)
        {
            throw new Exception("Problem deleting auction from MongoDB");
        }
    }
}
