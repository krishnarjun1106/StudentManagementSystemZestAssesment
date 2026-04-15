using AutoMapper;
using StudentManagementSystemZest.DTOs;
using StudentManagementSystemZest.Models;

namespace StudentManagementSystemZest.Mappings
{
    /// This profile tells AutoMapper how to translate between our Database Entities and our DTOs.
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // Map Entity -> DTO (Used when retrieving data from the DB to send to the user)
            CreateMap<Student, StudentDto>();

            // Map DTO -> Entity (Used when receiving data from the user to save to the DB)
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();
        }
    }
}
