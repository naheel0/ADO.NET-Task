using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Task1.Model;

namespace Task1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly string _conStr;

        public StudentsController(IConfiguration configuration)
        {
            _conStr = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            List<Students> list = new List<Students>();

            using (SqlConnection con = new SqlConnection(_conStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Students", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Students
                    {
                        studentId = (int)dr["studentId"],
                        firstName = dr["firstName"].ToString(),
                        lastName = dr["lastName"].ToString(),
                        age = (int)dr["age"]
                    });
                }
            }
            return Ok(list);
        }

        [HttpPost]
        public IActionResult InsertStudent(Students s)
        {
            using (SqlConnection con = new SqlConnection(_conStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO student (firstName, lastName, age) VALUES (@firstName, @lastName, @age)", con);
                cmd.Parameters.AddWithValue("@firstName", s.firstName);
                cmd.Parameters.AddWithValue("@lastName", s.lastName);
                cmd.Parameters.AddWithValue("@age", s.age);
                cmd.ExecuteNonQuery();

            }
            return Ok("Student Inserted");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Students s)
        {
            using (SqlConnection con = new SqlConnection(_conStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE student SET firstName=@firstName, lastName=@lastName, age=@age WHERE studentId=@id", con);
                cmd.Parameters.AddWithValue("@firstName", s.firstName);
                cmd.Parameters.AddWithValue("@lastName", s.lastName);
                cmd.Parameters.AddWithValue("@age", s.age);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

            }
            return Ok("Student Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            using (SqlConnection con = new SqlConnection(_conStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM student WHERE studentId=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

            }
            return Ok("Student Deleted");
        }
    }
}

