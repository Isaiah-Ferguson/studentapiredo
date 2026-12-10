using studentapiredo.Models;

namespace studentapiredo.Services
{
    public interface IStudentServices
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> CreateAsync(Student student);
    }
}