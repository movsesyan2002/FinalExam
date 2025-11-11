using AutoMapper;
using TrackingServiceCore.Enums;
using TrackingServiceCore.Models;
using TrackingServiceShared.Dtos.Auth;
using TrackingServiceShared.Dtos.Carrier;
using TrackingServiceShared.Dtos.Role;
using TrackingServiceShared.Dtos.Shipment;
using TrackingServiceShared.Dtos.StatusUpdate;
using TrackingServiceShared.Dtos.User;
using TrackingServiceShared.Dtos.WareHouse;

namespace TrackingServiceApplication.Mapping;

public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ========== USER ==========
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.Roles,
                    opt => opt.MapFrom(src => src.UserRoles!.Select(ur => ur.Role!.Name).ToList()));

            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();

            // ========== ROLE ==========
            CreateMap<Role, string>().ConvertUsing(r => r.Name!);

            // ========== AUTH ==========
            CreateMap<RegisterDto, User>();

            // ========== SHIPMENT ==========
            CreateMap<Shipment, ShipmentDto>()
                .ForMember(dest => dest.CurrentStatus,
                    opt => opt.MapFrom(src => src.CurrentStatus.ToString()));

            CreateMap<CreateShipmentDto, Shipment>()
                .ForMember(dest => dest.CurrentStatus,
                    opt => opt.MapFrom(_ => ShipmentStatus.Created));

            CreateMap<UpdateShipmentDto, Shipment>()
                .ForMember(dest => dest.CurrentStatus,
                    opt => opt.MapFrom(src => ParseStatus(src.CurrentStatus)));

            // ========== STATUS UPDATE ==========
            CreateMap<StatusUpdate, StatusUpdateDto>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<CreateStatusUpdateDto, StatusUpdate>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => ParseStatus(src.Status)))
                .ForMember(dest => dest.Timestamp,
                    opt => opt.MapFrom(_ => DateTimeOffset.UtcNow));

            // ========== WAREHOUSE ==========
            CreateMap<Warehouse, WarehouseDto>().ReverseMap();
            CreateMap<CreateWarehouseDto, Warehouse>();

            // ========== CARRIER ==========
            CreateMap<Carrier, CarrierDto>().ReverseMap();
            CreateMap<CreateCarrierDto, Carrier>();
            
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<CreateRoleDto, Role>().ReverseMap();
            CreateMap<UpdateRoleDto, Role>().ReverseMap();
        }
        
        private static ShipmentStatus ParseStatus(string? status)
        {
            if (Enum.TryParse<ShipmentStatus>(status, true, out var parsed))
                return parsed;
            return ShipmentStatus.Created;
        }
    }
    