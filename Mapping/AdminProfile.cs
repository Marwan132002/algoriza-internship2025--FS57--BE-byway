using AutoMapper;
using Bachend.Models.DTOs;
using Bachend.Models.Entities;

namespace Bachend.Mapping;

public class AdminProfile : Profile
{
    public AdminProfile()
    {
        CreateMap<InstructorCreateDto, Instructor>();
        CreateMap<Instructor, InstructorReadDto>();

        CreateMap<CourseCreateDto, Course>();
        CreateMap<Course, CourseReadDto>();
    }
}


