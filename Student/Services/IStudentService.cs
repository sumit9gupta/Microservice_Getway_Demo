namespace Student.Service
{
    public interface IStudentService
    {
        Task<List<Entityes.Student>> GetAllStudents();
        Task<Entityes.Student?> GetStudentById(int id);
        Task<Entityes.Student> AddNewStudent(Entityes.Student student);
    }
}
