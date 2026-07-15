using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13
{
    public class StudentService
    {
        private static JsonSerializerOptions GetJsonOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters =
                {
                    new Converters.DateTimeConverter()
                }
            };
        }

        public string SerializeStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            var options = GetJsonOptions();
            return JsonSerializer.Serialize(student, options);
        }

        public Student DeserializeStudent(string json)
        {
            if (string.IsNullOrEmpty(json))
                throw new ArgumentException("JSON не может быть пустым");

            var options = GetJsonOptions();
            return JsonSerializer.Deserialize<Student>(json, options);
        }

        public void SaveToFile(Student student, string filePath)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым");

            string json = SerializeStudent(student);
            File.WriteAllText(filePath, json);
        }

        public Student LoadFromFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым");

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл '{filePath}' не найден");

            string json = File.ReadAllText(filePath);
            return DeserializeStudent(json);
        }

        public bool ValidateStudent(Student student)
        {
            if (student == null)
                return false;

            if (string.IsNullOrWhiteSpace(student.FirstName))
                return false;

            if (string.IsNullOrWhiteSpace(student.LastName))
                return false;

            if (student.BirthDate == DateTime.MinValue || student.BirthDate > DateTime.Now)
                return false;

            if (student.Grades != null)
            {
                foreach (var grade in student.Grades)
                {
                    if (string.IsNullOrWhiteSpace(grade.Name))
                        return false;

                    if (grade.Grade < 1 || grade.Grade > 5)
                        return false;
                }
            }

            return true;
        }
    }
}
