using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AspNetWebApi_learning.Models;
using AspNetWebApi_learning.Models1;


namespace AspNetWebApi_learning.Controllers
{
    
    public class StudentController : ApiController
    {
        private test_DBEntities db = new test_DBEntities();

        [HttpGet]
        // public IEnumerable<Student> Get() => _students;
        public IEnumerable<student> Get()
        {
           return (IEnumerable<student>)db.students.ToList();
        }

        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            var student = db.students.Find(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }
        [HttpPut]

        public IHttpActionResult Put (int id , student student)
        {
            var studentData = db.students.Find(id);
            if (student == null)
                return NotFound();
            student.id = id;
            studentData.stud_name = student.stud_name;
            studentData.stud_city = student.stud_city;
            studentData.stud_address = student.stud_address;
            db.SaveChanges();
            return Ok(student);
        }

        [HttpPost]

        public IHttpActionResult Post(student studentData)
        {
            // studentData = db.students.FirstOrDefault().id + 1;
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.students.Add(studentData);
            db.SaveChanges();
            return Created($"api/studentdata/{studentData.id}", studentData);

        }

        [HttpDelete]
        public IHttpActionResult Delete (int id)
        {
            var StudentData = db.students.Find(id);
            if (StudentData == null)
                return NotFound();
            
                db.students.Remove(StudentData);
                db.SaveChanges();
            
            return Ok();
        }


        //[HttpGet]
        //public IHttpActionResult Get(int id)
        //{
        //    // var student = _students.FirstOrDefault(x => x.Id == id);
        //    var student = db.students.FirstOrDefault(x=>x.id == id);
        //    if (student == null) return NotFound();
        //    return Ok(student);
        //}
        //[HttpPost]
        //public IHttpActionResult Post(Student student)
        //{
        //    student.Id = _students.Max(x => x.Id) +1;
        //    _students.Add(student);
        //    return Created($"api/student/{student.Id}", student);
        //}

        //[HttpPut]
        //public IHttpActionResult Put(int id , Student updatedStudent)
        //{
        //    var student = _students.FirstOrDefault(x => x.Id == id);
        //    if (student == null) return NotFound();
        //        student.Name = updatedStudent.Name;
        //        student.Email = updatedStudent.Email;
        //    return Ok(student);
        //}

        //[HttpDelete]
        //public IHttpActionResult Delete(int id)
        //{
        //    var student = _students.FirstOrDefault(x => x.Id == id);
        //    if (student == null) return NotFound();
        //    _students.Remove(student);
        //    return Ok(student);
        //}
    }
}
