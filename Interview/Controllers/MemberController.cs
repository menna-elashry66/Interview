using Interview.Entities;
using Interview.Services;
using Microsoft.AspNetCore.Mvc;

namespace Interview.Controllers
{
    public class MemberController : Controller
    {

        private readonly IMemberService _service;

        public MemberController(IMemberService service)
        {
            _service = service;
        }


        //

        [HttpGet]
        public IActionResult GetAll()
        {
            var members = _service.GetAll();
            return Json(members);
        }

        [HttpGet]
        public IActionResult GetById(int id)
        {
            var member = _service.GetById(id);

            if (member == null)
                return NotFound();

            return Json(member);
        }

        [HttpPost]
        public IActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _service.Add(member);
                return Json(member);
            }

            return BadRequest(ModelState);
        }

        [HttpPut]
        public IActionResult Update(Member member)
        {
            if (ModelState.IsValid)
            {
                _service.Update(member);
                return Json(member);
            }

            return BadRequest(ModelState);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var member = _service.GetById(id);

            if (member == null)
                return NotFound();

            _service.Delete(id);

            return Ok(new { message = "Member deleted successfully" });
        }



    }
}
