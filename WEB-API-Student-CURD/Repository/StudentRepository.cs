using WEB_API_Student_CURD.Models;

namespace WEB_API_Student_CURD.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice Johnson", Course = "Mathematics" },
            new Student { Id = 2, Name = "Bob Smith", Course = "Physics" },
            new Student { Id = 3, Name = "Carol Lee", Course = "Chemistry" }
        };

        public void AddStudent(Student student)
        {
         
            _students.Add(student);
        }

        public int DeleteStudent(int id)
        {
            Student s = _students.FirstOrDefault(x => x.Id == id);
            int deletedId = s.Id;
            if(s == null)
            {
                return 0;
            }

            _students.Remove(s);
            return deletedId;
        }

        public List<Student> GetAllStudents()
        {
           return _students.ToList();
        }

        public Student GetStudentById(int id)
        {
            Student s = _students.FirstOrDefault(x => x.Id == id);

            if (s == null)
            {
                return null;
            }

            return s;
        }

        public int UpdateStudent(Student student)
        {
            Student s = _students.FirstOrDefault(x => x.Id == student.Id);

            if (s == null)
            {
                return 0;
            }

            s.Name = student.Name;
            s.Course = student.Course;
            return s.Id;
        }
    }
}
