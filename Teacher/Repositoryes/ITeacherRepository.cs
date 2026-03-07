
namespace Teacher.Repositoryes
{
    public interface ITeacherRepository
    {
        Task<List<Entityes.Teacher>>  GetAllTeachers();
        Task<Entityes.Teacher?> GetTeacherById(int id);
        Task<Entityes.Teacher> AddNewTeacher(Entityes.Teacher teacher);
    }
}
