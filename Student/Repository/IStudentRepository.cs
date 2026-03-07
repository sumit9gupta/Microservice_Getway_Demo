namespace Student.Repository
{
    public interface IStudentRepository
    {
        Task<List<Entityes.Student>> GetAllStudents();
        Task<Entityes.Student?> GetStudentById(int id);
        Task<Entityes.Student> AddNewStudent(Entityes.Student student);
    }
}
