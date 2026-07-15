using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using task13.Converters;

namespace task13
{
    public class Student
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("birthDate")]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime BirthDate { get; set; }

        [JsonPropertyName("grades")]
        public List<Subject> Grades { get; set; }
    }
}
