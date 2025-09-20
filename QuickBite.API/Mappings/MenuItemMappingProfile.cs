using AutoMapper;
using QuickBite.API.Models;
using QuickBite.API.Models.DTOs;

namespace QuickBite.API.Mappings
{
    /// <summary>
    /// AutoMapper profile for mapping between entities and DTOs
    /// </summary>
    public class MenuItemMappingProfile : Profile
    {
        public MenuItemMappingProfile()
        {
            // MenuItem to MenuItemResponseDto
            CreateMap<MenuItem, MenuItemResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.DietaryTag, opt => opt.MapFrom(src => src.DietaryTag))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));

            // CreateMenuItemDto to MenuItem
            CreateMap<CreateMenuItemDto, MenuItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // Auto-generated
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.DietaryTag, opt => opt.MapFrom(src => src.DietaryTag))
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => true)) // Default to available
                .ForMember(dest => dest.OrderCount, opt => opt.MapFrom(src => 0)) // Default to 0
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => (decimal?)null)) // Default to null
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // UpdateMenuItemDto to MenuItem (for updating existing entity)
            CreateMap<UpdateMenuItemDto, MenuItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't update ID
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.DietaryTag, opt => opt.MapFrom(src => src.DietaryTag))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Don't update creation time
                .ForMember(dest => dest.IsAvailable, opt => opt.Ignore()) // Don't update via this DTO
                .ForMember(dest => dest.OrderCount, opt => opt.Ignore()) // Don't update via this DTO
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore()); // Don't update via this DTO
        }
    }
}