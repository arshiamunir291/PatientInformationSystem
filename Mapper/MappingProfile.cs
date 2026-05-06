using AutoMapper;
using PatientInformationSystem.Entities;
using PatientInformationSystem.Models;
namespace PatientInformationSystem.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Patient, PatientList>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));
            CreateMap<Patient, PatientDetail>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));
            CreateMap<AddPatient, Patient>();
            CreateMap<UpdatePatient, Patient>();
        }
    }
}
