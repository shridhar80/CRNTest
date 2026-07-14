using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Mapping
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // Entity -> DTO
            CreateMap<Product, ProductDto>();

            // DTO -> Entity (Create)
            CreateMap<CreateProductDto, Product>();

            // DTO -> Entity (Update)
            CreateMap<UpdateProductDto, Product>();

            // Entity -> Update DTO (Optional)
            CreateMap<Product, UpdateProductDto>();

            // Entity -> Create DTO (Optional)
            CreateMap<Product, CreateProductDto>();
        }
    }
}
