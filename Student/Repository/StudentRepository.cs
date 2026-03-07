namespace Student.Repository
{
    public class StudentRepository: IStudentRepository
    {
        private static List<Entityes.Student> _students = new List<Entityes.Student>()
        {
            new Entityes.Student{ Id=1, Name="Alice", Class=10 },
            new Entityes.Student{ Id=2, Name="Bob", Class=9 },
            new Entityes.Student{ Id=3, Name="Charlie", Class=10 }
        };
        public async Task<List<Entityes.Student>> GetAllStudents()
        {
            return await Task.FromResult(_students);
        }
        public async Task<Entityes.Student?> GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            return await Task.FromResult(student);
        }
        public async Task<Entityes.Student> AddNewStudent(Entityes.Student student)
        {
            student.Id = _students.Max(s => s.Id) + 1;
            _students.Add(student);
            return await Task.FromResult(student);
        }
    }
}
