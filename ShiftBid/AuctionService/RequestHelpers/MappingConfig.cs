using AuctionService.DTOs;
using AuctionService.Entities;
using Contracts;
using Mapster;

namespace AuctionService.RequestHelpers;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Auction, AuctionDto>()
            .Map(dest => dest, src => src.Item)
            .Map(dest => dest.Id, src => src.Id);

        config.NewConfig<CreateAuctionDto, Auction>()
            .Map(dest => dest.Item, src => src.Adapt<Item>());

        config.NewConfig<CreateAuctionDto, Item>();

        config.NewConfig<UpdateAuctionDto, Item>();

        config.NewConfig<Auction, AuctionUpdated>()
            .Map(dest => dest, src => src.Item)
            .Map(dest => dest.Id, src => src.Id.ToString());
    }
}
