namespace Student.Service
{
    public class StudentService: IStudentService
    {
        private readonly Repository.IStudentRepository _studentRepository;
        public StudentService(Repository.IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        public async Task<List<Entityes.Student>> GetAllStudents()
        {
            return await _studentRepository.GetAllStudents();
        }
        public async Task<Entityes.Student?> GetStudentById(int id)
        {
            return await _studentRepository.GetStudentById(id);
        }
        public async Task<Entityes.Student> AddNewStudent(Entityes.Student student)
        {
            return await _studentRepository.AddNewStudent(student);
        }
    }
}
