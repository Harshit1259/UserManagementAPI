using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Data;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAllUsers()
        {
            return Ok(UserStore.Users);
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUserById(int id)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            return Ok(user);
        }

        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (UserStore.Users.Any(u => u.Id == newUser.Id))
            {
                return BadRequest(new { message = "A user with this ID already exists." });
            }

            UserStore.Users.Add(newUser);

            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingUser = UserStore.Users.FirstOrDefault(u => u.Id == id);

            if (existingUser == null)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;
            existingUser.Age = updatedUser.Age;

            return Ok(new { message = "User updated successfully.", user = existingUser });
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            UserStore.Users.Remove(user);

            return Ok(new { message = "User deleted successfully." });
        }
    }
}
