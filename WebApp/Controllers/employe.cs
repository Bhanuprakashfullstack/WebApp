using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;
using System.Reflection.Metadata;

namespace WebApp.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class employeController : ControllerBase

    {
        //https://localhost:7103/api/employe/Getemployes

        [HttpGet]
        [Route("Getemployes")]

        public async Task<IActionResult> Getemployes()
        {
            var employees = await getemploylist();
            if (employees == null || employees.Count == 0)
            {
                return NotFound("No employees found");
            }
            else
            {
                return Ok(employees);
            }
        }






        [HttpGet]
        [Route("list/{id:int}")]
        //https://localhost:7103/api/employe/list/2
        public async Task<IActionResult> Getemployewithparms(int id)
        {
            var employees = await getemploylist();
            var emp = employees.Where(emp => emp.Id == id);
            if (emp == null)
            {
                return NotFound("no employeeid");
            }
            else
            {
                return Ok(emp);
            }
        }

        [HttpGet]
        [Route("listbyidandbyposition/{id}/{position}")]
        //https://localhost:7103/api/employe/listbyidandbyposition/2/Developer
        public async Task<IActionResult> Getemployeebyidbyposition(int id, string position)
        {
            var employees = await getemploylist();
            var emp = employees.Where(emp => emp.Id == id && emp.Position == position);
            if (emp == null || emp.Count() == 0)
            {
                return NotFound("no employeeid");
            }
            else
            {
                return Ok(emp);
            }
        }

        //queryparams


        [HttpGet]
        [Route("Getemployeebyquerys")]
        ///https://localhost:7103/api/employe/Getemployeebyquerys?id=1&position=Manager
        ///
        public async Task<IActionResult> Getemployeebyquerys([FromQuery] int id, [FromQuery] string position)
        {
            var employees = await getemploylist();
            var emp = employees.Where(emp => emp.Id == id && emp.Position == position);
            if (emp == null || emp.Count() == 0)
            {
                return NotFound("no employeeid");
            }
            else
            {
                return Ok(emp);
            }
        }

        public class EmployeeDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Position { get; set; }
        }

        [HttpGet]
        [Route("employeeDTO")]
        //https://localhost:7103/api/employe/employeeDTO?Id=1&Name=JohnDoe&Position=Manager
        ///

        public async Task<IActionResult> employeeDTO([FromQuery] EmployeeDTO empDTO)
        {
            var employelist = await getemploylist();
            var result = employelist.Where(emp => emp.Id == empDTO.Id && emp.Name == empDTO.Name && emp.Position == empDTO.Position);
            if (!result.Any())
            {
                return NotFound("not found");
            }
            else
            {
                return Ok(result);
            }
        }




        [HttpPost]
        [Route("ALLEmployeeDTO")]
        // https://localhost:7103/api/employe/ALLEmployeeDTO
        public async Task<IActionResult> ALLEmployeeDTO([FromBody] EmployeeDTO empDTO)
        {
            await Task.Delay(1000);
            if (empDTO == null)
            {
                return BadRequest("Employe data is null");

            }

            ResponsceemployeeDTO empdto = new ResponsceemployeeDTO()
            {
                Id = new Random().Next(1, 100),
                Name = "Bhanu",
                Position = "Manager"



            };




            return Created("https://localhost:7103/api/employe/ALLEmployeeDTO", empdto);

        }

        [HttpPut]
        [Route("UpdateEmployee/{Id}")]
        //https://localhost:7103/api/employe/UpdateEmployee/1

        public async Task<IActionResult> UpdateEmployee([FromRoute] int Id, [FromBody] employeedtoresponse empDTO)
        {
            var employees = await getemploylist();
            var emp = employees.FirstOrDefault(e => e.Id == Id);
            if (emp == null)
            {
                return NotFound("Employee not found");
            }
            emp.Name = empDTO.Name;
            emp.Position = empDTO.Position;
            return Ok(emp);
        }








        [HttpPatch]
        [Route("getpatchmethod/{Id}")]
        //https://localhost:7103/api/employe/getpatchmethod/2

        public async Task<IActionResult> getpatchmethod([FromRoute] int Id, [FromBody] ResponsceemployeeDTO empe)
        {
            var employee = await getemploylist();
            var emp = employee.FirstOrDefault(e => e.Id == Id);
            if (empe == null) 
            {
                return NotFound("not found");
            }
            empe.Name = empe.Name;
            return Ok(empe);
        }

        [HttpDelete]
        [Route("delmethod/{Id}")]
        //https://localhost:7103/api/employe/delmethod/3



        public async Task<IActionResult> delmethod([FromRoute] int Id)
        {
            var employee = await getemploylist();
            var emp = employee.FirstOrDefault(e => e.Id == Id);
            if (emp != null)
            {
                employee.Remove(emp);

                return Ok(employee);
            }
            
            return BadRequest("not found");
        }








        private async Task<List<employee>> getemploylist()
        {

            List<employee> employee = new List<employee>()
            {
                new employee() { Id = 1, Name = "John Doe", Position = "Manager" },
                new employee() { Id = 2, Name = "Jane Smith", Position = "Developer" },
                new employee() { Id = 3, Name = "Sam Brown", Position = "Designer" },
            };
            return employee;
        }




        public class employeedtoresponse
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Position { get; set; }
        }



        public class ResponsceemployeeDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public string Position { get; set; }
        }


        class employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Position { get; set; }
        }
    }
}

