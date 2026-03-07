
namespace Teacher.Repositoryes
{
    public class TeachrRepository: ITeacherRepository
    {
        private static List<Entityes.Teacher> _teacher = new List<Entityes.Teacher>()
        {
            new Entityes.Teacher(){Id=101,TeacherName="Subham",School="GOVT Katni" },
            new Entityes.Teacher(){Id=102,TeacherName="Ramesh",School="GOVT Satna" },
            new Entityes.Teacher(){Id=103,TeacherName="Mahesh",School="GOVT Jabalpur" }
        };

        public Task<Entityes.Teacher> AddNewTeacher(Entityes.Teacher teacher)
        {
            teacher.Id = _teacher.Max(e => e.Id) + 1;
            _teacher.Add(teacher);
            return Task.FromResult(teacher);
        }

        public Task <List<Entityes.Teacher>> GetAllTeachers()
        {
           var Teachers=( from i in _teacher
                          select i).ToList();
            return Task.FromResult(Teachers);

        }

        public Task <Entityes.Teacher?> GetTeacherById(int id)
        {
          var teacher=  _teacher.Find(e => e.Id == id);
            return  Task.FromResult(teacher);
        }
    }
}
