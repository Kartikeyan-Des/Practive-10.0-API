using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Practive_10._0_API.Models;
using System.Data;

namespace Practive_10._0_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactPersonsController : ControllerBase
    {
        private readonly string _connectionString;
        
        public ContactPersonsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        [Route("api/contactperson/get")]
        public IActionResult GetContact()
        {
            var list = new List<ContactPersonModel>();
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("uspGetContactPerson", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }
            foreach(DataRow row in dt.Rows)
            {
                list.Add(new ContactPersonModel
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Name = row["Name"].ToString(),
                    Email = row["Email"].ToString(),
                    MobileNo = row["MobileNo"].ToString()
                });
            }
                return Ok(list);
        }

    }
}
