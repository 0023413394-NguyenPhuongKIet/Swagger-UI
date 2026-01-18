using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IClassRepository
    {
        List<Class> GetAll();
        Class? GetById(int id);
        Class Create(Class classEntity);
        Class? Update(int id, Class classEntity);
        bool Delete(int id);
    }

    public interface IStudentRepository
    {
        List<Student> GetAll();
        Student? GetById(int id);
        Student Create(Student student);
        Student? Update(int id, Student student);
        bool Delete(int id);
    }

    public class ClassRepository : IClassRepository
    {
        private static List<Class> _classes = new()
        {
            new Class { Id = 1, Name = "Lớp A1", Description = "Lớp học backend" },
            new Class { Id = 2, Name = "Lớp B2", Description = "Lớp học frontend" }
        };
        private static int _nextId = 3;

        public List<Class> GetAll()
        {
            return _classes;
        }

        public Class? GetById(int id)
        {
            return _classes.FirstOrDefault(c => c.Id == id);
        }

        public Class Create(Class classEntity)
        {
            classEntity.Id = _nextId++;
            _classes.Add(classEntity);
            return classEntity;
        }

        public Class? Update(int id, Class classEntity)
        {
            var existing = _classes.FirstOrDefault(c => c.Id == id);
            if (existing == null) return null;

            existing.Name = classEntity.Name;
            existing.Description = classEntity.Description;

            return existing;
        }

        public bool Delete(int id)
        {
            var classEntity = _classes.FirstOrDefault(c => c.Id == id);
            if (classEntity == null) return false;

            _classes.Remove(classEntity);
            return true;
        }
    }

    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new()
        {
            new Student 
            { 
                Id = 1, 
                FullName = "Nguyễn Văn A", 
                Email = "nva@example.com", 
                DateOfBirth = new DateTime(2000, 1, 1), 
                ClassId = 1 
            },
            new Student 
            { 
                Id = 2, 
                FullName = "Trần Thị B", 
                Email = "ttb@example.com", 
                DateOfBirth = new DateTime(2001, 5, 15), 
                ClassId = 1 
            },
            new Student 
            { 
                Id = 3, 
                FullName = "Lê Văn C", 
                Email = "lvc@example.com", 
                DateOfBirth = new DateTime(2002, 3, 20), 
                ClassId = 2 
            }
        };
        private static int _nextId = 4;

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public Student Create(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
            return student;
        }

        public Student? Update(int id, Student student)
        {
            var existing = _students.FirstOrDefault(s => s.Id == id);
            if (existing == null) return null;

            existing.FullName = student.FullName;
            existing.Email = student.Email;
            existing.DateOfBirth = student.DateOfBirth;
            existing.ClassId = student.ClassId;

            return existing;
        }

        public bool Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return false;

            _students.Remove(student);
            return true;
        }
    }
}