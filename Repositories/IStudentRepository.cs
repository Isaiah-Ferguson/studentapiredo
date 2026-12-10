using studentapiredo.Models;

namespace studentapiredo.Repositories
{
    public interface IStudentRepository
    {
        // Task<T> means "a T that will be ready Later", once the Db Answers
        Task<List<Student>> GetAllAsync();
        Task<Student> AddAsync(Student student);
    }
}