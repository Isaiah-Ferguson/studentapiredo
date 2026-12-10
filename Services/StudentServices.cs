using studentapiredo.Models;
using studentapiredo.Repositories;

namespace studentapiredo.Services
{
    public class StudentServices : IStudentServices
    {

        private readonly IStudentRepository _repository;

        public StudentServices(IStudentRepository repository)
        {
            _repository = repository;
        }


        public async Task<Student> CreateAsync(Student student)
        {
            return await _repository.AddAsync(student);
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}