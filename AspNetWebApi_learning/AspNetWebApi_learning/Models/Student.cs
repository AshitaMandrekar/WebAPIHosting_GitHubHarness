using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AspNetWebApi_learning.Models
{
    //public class Student
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string Email { get; set; }

    //}

    public class Student
    {
        public int id { get; set; }
        public string stud_name { get; set; }
        public string stud_city { get; set; }
        public string stud_address { get; set; }
        public List<Student> Students { get; set; }
       // public List<StudentList> Student { get; set; }


    }

}