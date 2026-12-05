using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public sealed class UsersController : ControllerBase
    {
        private readonly UserAccountStore _users;

        public UsersController(UserAccountStore users)
        {
            _users = users;
        }

        [HttpGet]
        public ActionResult<List<UserSummary>> GetAll([FromQuery] string? keyword = null)
        {
            return Ok(_users.GetAll(keyword));
        }

        [HttpGet("{id:int}")]
        public ActionResult<UserSummary> GetById(int id)
        {
            var account = _users.GetById(id);
            return account is null ? NotFound(new { message = "Không tìm thấy tài khoản." }) : Ok(account);
        }

        [HttpPost]
        public ActionResult<UserSummary> Create(CreateUserRequest request)
        {
            var account = _users.Create(request);
            return account is null
                ? Conflict(new { message = "Tên tài khoản đã tồn tại." })
                : CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateUserRequest request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int adminId))
            {
                return Forbid();
            }

            var result = _users.Update(id, adminId, request.Role, request.IsActive!.Value, request.Password);
            return result switch
            {
                UserAccountStore.UpdateResult.NotFound => NotFound(new { message = "Không tìm thấy tài khoản." }),
                UserAccountStore.UpdateResult.Forbidden => Forbid(),
                UserAccountStore.UpdateResult.CannotChangeOwnAccess =>
                    BadRequest(new { message = "Không thể khóa hoặc hạ quyền tài khoản Admin đang đăng nhập." }),
                _ => NoContent()
            };
        }
    }
}
