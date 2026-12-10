using Microsoft.EntityFrameworkCore;
using studentapiredo.Data;
using studentapiredo.Models;

namespace studentapiredo.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _db;

        public StudentRepository(AppDbContext db)
        {
            _db = db;
        }


        public async Task<Student> AddAsync(Student student)
        {
            _db.Students.Add(student);

            await _db.SaveChangesAsync();
            return student;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            // SELECT * FROM Students, as a list.
            return await _db.Students.ToListAsync();
        }
    }
}