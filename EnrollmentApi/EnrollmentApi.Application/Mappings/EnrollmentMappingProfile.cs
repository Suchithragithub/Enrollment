using AutoMapper;
using EnrollmentApi.Application.Models;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for Enrollment DTO mappings.
    /// </summary>
    public class EnrollmentMappingProfile : Profile
    {
        public EnrollmentMappingProfile()
        {
            // Map from EnrollmentRequest to Enrollment entity
            CreateMap<EnrollmentRequest, Enrollment>()
                .ForMember(dest => dest.EnrollmentId, opt => opt.Ignore()) // Id is managed by the database
                .ForMember(dest => dest.CreatedUtc, opt => opt.Ignore()); // CreatedUtc is managed by the database

            // Map from Enrollment entity to EnrollmentRecord
            CreateMap<Enrollment, EnrollmentRecord>();

            // Map from Enrollment entity to EnrollmentResponse
            CreateMap<Enrollment, EnrollmentResponse>()
                .ForMember(dest => dest.Success, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.Message, opt => opt.Ignore()) // Message is set manually
                .ForMember(dest => dest.EnrollmentId, opt => opt.MapFrom(src => src.EnrollmentId))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src));
        }
    }
}