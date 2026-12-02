using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp5
{
    internal class Record
    {
        public Student SelectedStudent { get; set; }
        public Course SelectedCourse { get; set; }
        public bool Equals(Record recoed)
        {
            return SelectedStudent.StudentId == recoed.SelectedStudent.StudentId &&
                   SelectedCourse.CourseName == recoed.SelectedCourse.CourseName;
        }

        public override string ToString()
        {
            return $"{SelectedStudent.StudentName} / {SelectedCourse.CourseName} {SelectedCourse.Points} {SelectedCourse.Tutor.TeacherName}";
        }
    }
}
