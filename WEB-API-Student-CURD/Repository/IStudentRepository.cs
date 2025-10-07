using WEB_API_Student_CURD.Models;

namespace WEB_API_Student_CURD.Repository
{
    public interface IStudentRepository
    {

        List<Student> GetAllStudents();
        Student GetStudentById(int id);

       void AddStudent(Student student); 

       int UpdateStudent(Student student);
        int DeleteStudent(int id);
    }
}
