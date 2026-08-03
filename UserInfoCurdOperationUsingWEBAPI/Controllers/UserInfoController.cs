using Microsoft.AspNetCore.Mvc;
using UserInfoCurdOperationUsingWEBAPI.Model;

namespace UserInfoCurdOperationUsingWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserInfoController : ControllerBase
    {
        private readonly AppUserContext _context;
        public UserInfoController(AppUserContext context)
        {
            _context = context;
        }

        //Get
        [HttpGet]
        public IActionResult GetDetails()
        {
            var users = _context.users.ToList();
            return Ok(users);
        }

        //Get By Id
        [HttpGet("{id}")]
        public IActionResult GetDetails(int id)
        {
            var user = _context.users.Find(id);
            if (user == null)
            {
                return NotFound("User Not Found");
            }
            else
            {
                return Ok(user);
            }

        }

        //Post
        [HttpPost]
        public IActionResult Insert(UserInfo user)
        {
            if (user == null) 
            {
                return BadRequest("User Data is Null");
            }
            _context.users.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }

        //Put
        [HttpPut("{id}")]

        public IActionResult Update(int id,UserInfo user)
        {
            var existingUser = _context.users.Find(id);
            if (existingUser == null)
            {
                return NotFound("User Not Found");
            }
            existingUser.firstName= user.firstName;
            existingUser.lastName = user.lastName;
            existingUser.phone= user.phone;
            existingUser.email= user.email;
            existingUser.address= user.address;
            _context.SaveChanges();
            return Ok(user);
        }

        //Delete
        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
             var user= _context.users.Find(id);
            if(user == null)
            {
                return NotFound("User Not Found");
            }
            _context.users.Remove(user);
            _context.SaveChanges( );
            return Ok("User Deleted Sucessfully");
        }
                
    }
}
