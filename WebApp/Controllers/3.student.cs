using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    //https://localhost:7103/api/studentv1/Getstudents
    //
    public class studentv2controller : ControllerBase
    {
        public studentv2controller()
        {
        }

        [HttpGet]
        [Route("Getstudents")]
        public async Task<IActionResult> Getstudents()
        {

            var students = await getstudentlist();

            if (students == null || students.Count == 0)
            {
                return NotFound("No students found");
            }
            else
            {
                return Ok(students);
            }
        }


        [HttpGet]
        [Route("list/{id:int}")]
        //https://localhost:7103/api/studentv2/list/1
        public async Task<IActionResult> Getstudentswithparms(int id)
        {

            var students = await getstudentlist();

            var stu = students.Where(stu => stu.Id == id);
            if (stu == null)
            {
                return NotFound("no studentid");

            }
            else
            {
                return Ok(stu);
            }


        }


        //[HttpGet]
        //[Route("listbyidandbykocation/{id:int}/{Location:string}")]
        ////https://localhost:7103/api/studentv1/listbyidandbykocation/1/UK
        //public async Task<IActionResult> Getstudentsbyidbylocation(int id, string Location)
        //{

        //    var students = await getstudentlist();

        //    var stu = students.Where(stu => stu.Id == id && stu.location == Location);
        //    if (stu == null || stu.Count() == 0)
        //    {
        //        return NotFound("no studentid");

        //    }
        //    else
        //    {
        //        return Ok(stu);
        //    }


        //}






        [HttpGet]
        [Route("listbyidandbykocation/{id:int}/{Location}")]
        // https://localhost:7103/api/studentv2/listbyidandbykocation/1/UK
        public async Task<IActionResult> Getstudentsbyidbylocation(int id, string Location)
        {
            var students = await getstudentlist();

            var stu = students.Where(stu => stu.Id == id && stu.location == Location);

            if (!stu.Any())
            {
                return NotFound("no studentid");
            }

            return Ok(stu);
        }









        [HttpGet]
        [Route("Getstudentswithquerys")]
        //https://localhost:7103/api/studentv2/Getstudentswithquerys?id=1&location=USA
        public async Task<IActionResult> Getstudentswithquerys([FromQuery] int id, [FromQuery]string location)
        {

            var students = await getstudentlist();

            var stu = students.Where(stu => stu.Id == id && stu.location==location);
            if (stu == null)
            {
                return NotFound("no studentid");

            }
            else
            {
                return Ok(stu);
            }


        }






















        private async Task<List<student>> getstudentlist()
        {
            List<student> students = new List<student>()
            {
            new student() { Id = 1, Name = "John", IsMarried = false, location = "USA" },
            new student() { Id = 2, Name = "Sara", IsMarried = true, location = "UK" },
            new student() { Id = 3, Name = "Mike", IsMarried = false, location = "Canada" },

            };
            return students;

        }
        public class student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public bool IsMarried { get; set; }

            public string location { get; set; }
        }
    }
}