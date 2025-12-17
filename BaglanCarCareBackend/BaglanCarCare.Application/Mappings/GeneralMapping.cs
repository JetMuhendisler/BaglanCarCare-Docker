using AutoMapper;
using BaglanCarCare.Application.DTOs;
using BaglanCarCare.Domain.Entities;
using System.Linq;

namespace BaglanCarCare.Application.Mappings
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            // Constructor içine ekle:

            CreateMap<ExpenseRecord, ExpenseDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.IsIncome ? 1 : 0)); // Bool -> Int dönüşümü

            CreateMap<CreateExpenseDto, ExpenseRecord>()
                .ForMember(dest => dest.IsIncome, opt => opt.MapFrom(src => src.Type == 1)); // Int -> Bool dönüşümü

            CreateMap<UpdateExpenseDto, ExpenseRecord>()
                .ForMember(dest => dest.IsIncome, opt => opt.MapFrom(src => src.Type == 1));
            // Transaction -> DTO Çevrimi
            CreateMap<ServiceTransaction, ServiceTransactionDto>()
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.ServiceDefinition != null ? src.ServiceDefinition.Name : "Özel İşlem"))
                .ForMember(dest => dest.VehiclePlate, opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.PlateNumber : ""))
                // DÜZELTME: Personel listesini isme çeviriyoruz. Eski Personnel.FirstName kodu HATA VERİR.
                .ForMember(dest => dest.PersonnelNames, opt => opt.MapFrom(src =>
                    src.Personnels != null ? string.Join(", ", src.Personnels.Select(p => p.FirstName + " " + p.LastName)) : ""))
                .ReverseMap();

            CreateMap<CreateTransactionDto, ServiceTransaction>()
                .ForMember(dest => dest.TransactionItems, opt => opt.MapFrom(src => src.Items));

            CreateMap<TransactionItemDto, ServiceTransactionItem>().ReverseMap();

            // Diğer Mappingler
            CreateMap<Personnel, PersonnelDto>()
     .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
     .ReverseMap();
            CreateMap<CreatePersonnelDto, Personnel>();
            CreateMap<UpdatePersonnelDto, Personnel>();

            CreateMap<Material, MaterialDto>().ReverseMap();
            CreateMap<CreateMaterialDto, Material>();

            CreateMap<ServiceDefinition, ServiceDefinitionDto>().ReverseMap();
            CreateMap<CreateServiceDefDto, ServiceDefinition>();

            CreateMap<Vehicle, VehicleDto>().ReverseMap();
            CreateMap<CreateVehicleDto, Vehicle>();

            CreateMap<Customer, CustomerDto>().ReverseMap();
            CreateMap<CreateCustomerDto, Customer>();
            // Transaction -> DTO
            CreateMap<ServiceTransaction, ServiceTransactionDto>()
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.ServiceDefinition != null ? src.ServiceDefinition.Name : "Özel İşlem"))
                .ForMember(dest => dest.VehiclePlate, opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.PlateNumber : ""))
                .ForMember(dest => dest.PersonnelNames, opt => opt.MapFrom(src =>
                    src.Personnels != null ? string.Join(", ", src.Personnels.Select(p => p.FirstName + " " + p.LastName)) : ""))
                .ReverseMap();

            CreateMap<CreateTransactionDto, ServiceTransaction>()
                .ForMember(dest => dest.TransactionItems, opt => opt.MapFrom(src => src.Items));

            CreateMap<TransactionItemDto, ServiceTransactionItem>().ReverseMap();
        }
    }
}