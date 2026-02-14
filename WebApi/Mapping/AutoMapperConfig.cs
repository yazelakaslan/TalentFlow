using AutoMapper;
using Entity.Concrete;
using Dto.ApplicantDto;
using Dto.JobPostingDto;

namespace WebAPI.Mapping
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<Applicant, ApplicantListDto>().ReverseMap();
            CreateMap<JobPosting, ResultJobPostingDto>().ReverseMap();
        }
    }
}