using Teacher.Repositoryes;

namespace Teacher.Services
{
    public class TeacherService: ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        
        public TeacherService(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public Task<Entityes.Teacher> AddNewTeacher(Entityes.Teacher teacher)
        {
           var addteacher=_teacherRepository.AddNewTeacher(teacher);
            if (addteacher == null) { return null; }
                return addteacher;
        }

        public Task<List<Entityes.Teacher>> GetAllTeachers()
        {
            var Teachers=_teacherRepository.GetAllTeachers();
            if (Teachers ==null)
            {
               return  null;
            }
            return Teachers;

        }

        public Task<Entityes.Teacher?> GetTeacherById(int id)
        {
            var Teacher= _teacherRepository.GetTeacherById(id);
            if (Teacher ==null)
            {
               return  null;
            }
            return Teacher;

        }
    }
}
