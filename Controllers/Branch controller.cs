using jupiterGraduation.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace jupiterGraduation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // لازم Login
    public class BranchController : ControllerBase
    {
        // fake database
        private static List<Branch> branches = new List<Branch>();
        private static int id = 1;

        // ✅ Add Branch (Admin)
        [HttpPost]
        public IActionResult AddBranch(Branch branch)
        {
            branch.Id = id++;
            branches.Add(branch);

            return Ok(branch);
        }

        // ✅ Get All Branches
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(branches);
        }

        // ✅ Get By Id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var branch = branches.FirstOrDefault(x => x.Id == id);
            if (branch == null) return NotFound();

            return Ok(branch);
        }

        // ✅ Update Branch
        [HttpPut("{id}")]
        public IActionResult Update(int id, Branch updated)
        {
            var branch = branches.FirstOrDefault(x => x.Id == id);
            if (branch == null) return NotFound();

            branch.Name = updated.Name;
            branch.Address = updated.Address;

            return Ok(branch);
        }

        // ✅ Delete Branch
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var branch = branches.FirstOrDefault(x => x.Id == id);
            if (branch == null) return NotFound();

            branches.Remove(branch);
            return Ok("Deleted");
        }

    }
}