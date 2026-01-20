using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using Domain.Models;
using BussinesLayer.Dto;
using Domains.Models;
using Domains;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TbCarrier, DtoCarrier>().ReverseMap();
        CreateMap<TbRefreshToken,RefreshTokensDto>().ReverseMap();
        CreateMap<VwCities, DtoCity>().ReverseMap();
        CreateMap<TbCity, DtoCity>().ReverseMap();
        CreateMap<TbCountry, DtoCountry>().ReverseMap();
        CreateMap<TbPaymentMethod, DtoPaymentMethod>().ReverseMap();
        CreateMap<TbSetting, DtoSetting>().ReverseMap();
        CreateMap<TbShippingType, DtoShippingType>().ReverseMap();
        CreateMap<DtoShippment, TbShippment>()
             .ForMember(
                dest => dest.ShipingDate,  
                opt => opt.MapFrom(src => src.ShipingDate)  
            )
     
            .ForMember(
                dest => dest.ShipingPackgingId, 
                opt => opt.MapFrom(src => src.ShippingPackgingId)  
            )
             .ReverseMap();

       
        CreateMap<TbShippmentStatus, DtoShippmentStatus>().ReverseMap();
        CreateMap<TbSubscriptionPackage, DtoSubscriptionPackage>().ReverseMap();
        CreateMap<TbUserReceiver, DtoUserReceiver>().ReverseMap();
        CreateMap<TbUserSender, DtoUserSender>().ReverseMap();
         CreateMap<TbShippingPackging, DtoShipingPackging>().ReverseMap();





    }
}
