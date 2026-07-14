using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping
{
    public class ItemProfile : Profile
    {
        public ItemProfile()
        {
            CreateMap<Item, ItemDto>()
                .ForMember(d => d.ProductName,
                    o => o.MapFrom(s => s.Product.ProductName));

            CreateMap<CreateItemDto, Item>();

            CreateMap<UpdateItemDto, Item>();
        }
    }
}
