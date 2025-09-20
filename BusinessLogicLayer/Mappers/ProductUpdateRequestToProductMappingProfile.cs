using AutoMapper;
using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Mappers;
public class ProductUpdateRequestToProductMappingProfile:Profile
{
    public ProductUpdateRequestToProductMappingProfile()
    {
        CreateMap<ProductUpdateRequest, Product>()
            .ForMember(de => de.ProductName, opt => opt.MapFrom(src => src.ProductName))
                    .ForMember(de => de.Category, opt => opt.MapFrom(src => src.Category))
                    .ForMember(de => de.QuantityInStock, opt => opt.MapFrom(src => src.QuantityInStock))
                    .ForMember(de => de.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                    .ForMember(de => de.ProductID, opt => opt.MapFrom(src => src.ProductID));
    }
}
