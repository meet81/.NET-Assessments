using AutoMapper;
using Ass9.Models;
using Ass9.DTOs;

namespace Ass9.Profiles
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, StudentDto>().ReverseMap();
        }
    }
}
