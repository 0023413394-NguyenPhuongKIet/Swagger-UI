using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services
{
    public interface IClassService
    {
        List<ClassDto> GetAllClasses();
        ClassDetailDto? GetClassById(int id);
        ClassDto CreateClass(CreateClassDto createClassDto);
        ClassDto? UpdateClass(int id, CreateClassDto updateClassDto);
        bool DeleteClass(int id);
    }

    public interface IStudentService
    {
        List<StudentDto> GetAllStudents();
        StudentDto? GetStudentById(int id);
        StudentDto CreateStudent(CreateStudentDto createStudentDto);
        StudentDto? UpdateStudent(int id, UpdateStudentDto updateStudentDto);
        bool DeleteStudent(int id);
    }

    public class ClassService : IClassService
    {
        private readonly IClassRepository _classRepository;
        private readonly IStudentRepository _studentRepository;

        public ClassService(IClassRepository classRepository, IStudentRepository studentRepository)
        {
            _classRepository = classRepository;
            _studentRepository = studentRepository;
        }

        public List<ClassDto> GetAllClasses()
        {
            var classes = _classRepository.GetAll();
            return classes.Select(c => new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();
        }

        public ClassDetailDto? GetClassById(int id)
        {
            var classEntity = _classRepository.GetById(id);
            if (classEntity == null) return null;

            var students = _studentRepository.GetAll()
                .Where(s => s.ClassId == id)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth,
                    ClassId = s.ClassId
                }).ToList();

            return new ClassDetailDto
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                Description = classEntity.Description,
                Students = students
            };
        }

        public ClassDto CreateClass(CreateClassDto createClassDto)
        {
            var classEntity = new Class
            {
                Name = createClassDto.Name,
                Description = createClassDto.Description
            };

            var created = _classRepository.Create(classEntity);

            return new ClassDto
            {
                Id = created.Id,
                Name = created.Name,
                Description = created.Description
            };
        }

        public ClassDto? UpdateClass(int id, CreateClassDto updateClassDto)
        {
            var classEntity = _classRepository.GetById(id);
            if (classEntity == null) return null;

            classEntity.Name = updateClassDto.Name;
            classEntity.Description = updateClassDto.Description;

            var updated = _classRepository.Update(id, classEntity);
            if (updated == null) return null;

            return new ClassDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description
            };
        }

        public bool DeleteClass(int id)
        {
            return _classRepository.Delete(id);
        }
    }

    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;

        public StudentService(IStudentRepository studentRepository, IClassRepository classRepository)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
        }

        public List<StudentDto> GetAllStudents()
        {
            var students = _studentRepository.GetAll();
            var classes = _classRepository.GetAll();

            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                ClassId = s.ClassId,
                ClassName = classes.FirstOrDefault(c => c.Id == s.ClassId)?.Name
            }).ToList();
        }

        public StudentDto? GetStudentById(int id)
        {
            var student = _studentRepository.GetById(id);
            if (student == null) return null;

            var className = _classRepository.GetById(student.ClassId)?.Name;

            return new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                ClassId = student.ClassId,
                ClassName = className
            };
        }

        public StudentDto CreateStudent(CreateStudentDto createStudentDto)
        {
            var student = new Student
            {
                FullName = createStudentDto.FullName,
                Email = createStudentDto.Email,
                DateOfBirth = createStudentDto.DateOfBirth,
                ClassId = createStudentDto.ClassId
            };

            var created = _studentRepository.Create(student);

            return new StudentDto
            {
                Id = created.Id,
                FullName = created.FullName,
                Email = created.Email,
                DateOfBirth = created.DateOfBirth,
                ClassId = created.ClassId
            };
        }

        public StudentDto? UpdateStudent(int id, UpdateStudentDto updateStudentDto)
        {
            var student = new Student
            {
                FullName = updateStudentDto.FullName,
                Email = updateStudentDto.Email,
                DateOfBirth = updateStudentDto.DateOfBirth,
                ClassId = updateStudentDto.ClassId
            };

            var updated = _studentRepository.Update(id, student);
            if (updated == null) return null;

            return new StudentDto
            {
                Id = updated.Id,
                FullName = updated.FullName,
                Email = updated.Email,
                DateOfBirth = updated.DateOfBirth,
                ClassId = updated.ClassId
            };
        }

        public bool DeleteStudent(int id)
        {
            return _studentRepository.Delete(id);
        }
    }
}