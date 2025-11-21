using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static readonly object _lock = new();
        private static readonly List<User> Users = new();

        // GET: api/User
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                List<User> usersCopy;
                lock (_lock)
                {
                    usersCopy = Users.ToList();
                }

                var pagedUsers = usersCopy
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(pagedUsers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        // GET: api/User/{id}
        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            try
            {
                User? user;
                lock (_lock)
                {
                    user = Users.FirstOrDefault(u => u.Id == id);
                }
                if (user == null)
                    return NotFound($"User with ID {id} not found.");
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        // POST: api/User
        [HttpPost]
        public ActionResult<User> Add([FromBody] User user)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                lock (_lock)
                {
                    if (Users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                        return BadRequest("A user with this email already exists.");

                    user.Id = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 1;
                    Users.Add(user);
                }
                return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        // PUT: api/User/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] User updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                lock (_lock)
                {
                    var user = Users.FirstOrDefault(u => u.Id == id);
                    if (user == null)
                        return NotFound($"User with ID {id} not found.");

                    if (Users.Any(u => u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase) && u.Id != id))
                        return BadRequest("A user with this email already exists.");

                    user.Name = updatedUser.Name;
                    user.Email = updatedUser.Email;
                    user.Age = updatedUser.Age;
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        // DELETE: api/User/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                lock (_lock)
                {
                    var user = Users.FirstOrDefault(u => u.Id == id);
                    if (user == null)
                        return NotFound($"User with ID {id} not found.");

                    Users.Remove(user);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
