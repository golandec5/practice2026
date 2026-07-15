using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Xunit;
using task13;

namespace task13tests
{
    public class StudentServiceTests
    {
        private StudentService _service;
        private Student _testStudent;

        public StudentServiceTests()
        {
            _service = new StudentService();

            _testStudent = new Student
            {
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = new DateTime(2000, 1, 15),
                Grades = new List<Subject>
                {
                    new Subject { Name = "Математика", Grade = 5 },
                    new Subject { Name = "Физика", Grade = 4 },
                    new Subject { Name = "Программирование", Grade = 5 }
                }
            };
        }

        [Fact]
        public void SerializeStudent_ShouldReturnValidJson()
        {
            string json = _service.SerializeStudent(_testStudent);

            // Проверяем наличие ключей
            Assert.Contains("firstName", json);
            Assert.Contains("lastName", json);
            Assert.Contains("birthDate", json);
            Assert.Contains("grades", json);
            
            // Проверяем наличие значений (в Unicode-escape формате)
            Assert.Contains("\\u0418\\u0432\\u0430\\u043D", json); // Иван
            Assert.Contains("\\u041F\\u0435\\u0442\\u0440\\u043E\\u0432", json); // Петров
            Assert.Contains("15.01.2000", json);
            Assert.Contains("\\u041C\\u0430\\u0442\\u0435\\u043C\\u0430\\u0442\\u0438\\u043A\\u0430", json); // Математика
        }

        [Fact]
        public void DeserializeStudent_ShouldReturnValidStudent()
        {
            string json = _service.SerializeStudent(_testStudent);
            var student = _service.DeserializeStudent(json);

            Assert.Equal(_testStudent.FirstName, student.FirstName);
            Assert.Equal(_testStudent.LastName, student.LastName);
            Assert.Equal(_testStudent.BirthDate.Date, student.BirthDate.Date);
            Assert.Equal(_testStudent.Grades.Count, student.Grades.Count);
            Assert.Equal(_testStudent.Grades[0].Name, student.Grades[0].Name);
            Assert.Equal(_testStudent.Grades[0].Grade, student.Grades[0].Grade);
        }

        [Fact]
        public void SerializeAndDeserialize_ShouldPreserveAllData()
        {
            string json = _service.SerializeStudent(_testStudent);
            var deserialized = _service.DeserializeStudent(json);

            Assert.Equal(_testStudent.FirstName, deserialized.FirstName);
            Assert.Equal(_testStudent.LastName, deserialized.LastName);
            Assert.Equal(_testStudent.BirthDate.Date, deserialized.BirthDate.Date);
            Assert.Equal(_testStudent.Grades.Count, deserialized.Grades.Count);
            Assert.Equal(_testStudent.Grades[0].Name, deserialized.Grades[0].Name);
            Assert.Equal(_testStudent.Grades[0].Grade, deserialized.Grades[0].Grade);
        }

        [Fact]
        public void SaveToFile_ShouldCreateFile()
        {
            string tempFile = Path.GetTempFileName();

            try
            {
                _service.SaveToFile(_testStudent, tempFile);
                Assert.True(File.Exists(tempFile));
                string content = File.ReadAllText(tempFile);
                Assert.Contains("firstName", content);
                Assert.Contains("lastName", content);
                Assert.Contains("birthDate", content);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void LoadFromFile_ShouldReturnValidStudent()
        {
            string tempFile = Path.GetTempFileName();
            _service.SaveToFile(_testStudent, tempFile);

            try
            {
                var loaded = _service.LoadFromFile(tempFile);
                Assert.Equal(_testStudent.FirstName, loaded.FirstName);
                Assert.Equal(_testStudent.LastName, loaded.LastName);
                Assert.Equal(_testStudent.BirthDate.Date, loaded.BirthDate.Date);
                Assert.Equal(_testStudent.Grades.Count, loaded.Grades.Count);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void ValidateStudent_ValidStudent_ReturnsTrue()
        {
            bool result = _service.ValidateStudent(_testStudent);
            Assert.True(result);
        }

        [Fact]
        public void ValidateStudent_InvalidFirstName_ReturnsFalse()
        {
            var student = new Student
            {
                FirstName = "",
                LastName = "Петров",
                BirthDate = new DateTime(2000, 1, 15),
                Grades = new List<Subject>()
            };

            bool result = _service.ValidateStudent(student);
            Assert.False(result);
        }

        [Fact]
        public void ValidateStudent_NullStudent_ReturnsFalse()
        {
            bool result = _service.ValidateStudent(null);
            Assert.False(result);
        }

        [Fact]
        public void ValidateStudent_InvalidGrade_ReturnsFalse()
        {
            var student = new Student
            {
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = new DateTime(2000, 1, 15),
                Grades = new List<Subject>
                {
                    new Subject { Name = "Математика", Grade = 6 }
                }
            };

            bool result = _service.ValidateStudent(student);
            Assert.False(result);
        }

        [Fact]
        public void ValidateStudent_FutureBirthDate_ReturnsFalse()
        {
            var student = new Student
            {
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = DateTime.Now.AddYears(1),
                Grades = new List<Subject>()
            };

            bool result = _service.ValidateStudent(student);
            Assert.False(result);
        }

        [Fact]
        public void DeserializeStudent_InvalidJson_ThrowsException()
        {
            string invalidJson = "{ invalid json }";
            Assert.Throws<JsonException>(() => _service.DeserializeStudent(invalidJson));
        }

        [Fact]
        public void LoadFromFile_NonExistentFile_ThrowsException()
        {
            string fakePath = @"C:\NonExistentFile.json";
            Assert.Throws<FileNotFoundException>(() => _service.LoadFromFile(fakePath));
        }

        [Fact]
        public void SerializeStudent_NullStudent_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => _service.SerializeStudent(null));
        }

        [Fact]
        public void DeserializeStudent_EmptyString_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => _service.DeserializeStudent(""));
        }

        [Fact]
        public void SaveToFile_NullStudent_ThrowsException()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                Assert.Throws<ArgumentNullException>(() => _service.SaveToFile(null, tempFile));
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }
}
