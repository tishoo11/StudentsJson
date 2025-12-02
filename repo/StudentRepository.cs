using StudentsJson.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentsJson.Repositories
{
    internal class StudentRepository
    {
        private readonly string _filePath;
        public StudentRepository(string filePath = "students.txt")
        {
            _filePath = filePath;
        }

        public void Save(List<Student> students)
        {
            var lines = new List<string>();
            foreach (var s in students)
            {
                lines.Add($"{s.Name};{s.Grade}");
            }

            File.WriteAllLines(_filePath, lines);
        }

        public List<Student> Load()
        {
            var students = new List<Student>();

            if (!File.Exists(_filePath))
                return students;

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    var parts = line.Split(';');

                    if (parts.Length >= 2)
                    {
                        string name = parts[0];
                        int grade = int.Parse(parts[1]);

                        var student = new Student(name, grade);
                        students.Add(student);
                    }
                }
            }

            return students;
        }




    }
}
