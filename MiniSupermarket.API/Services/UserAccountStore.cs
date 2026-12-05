using Microsoft.AspNetCore.Identity;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Services
{
    // Dữ liệu tài khoản của bài thực hành được lưu In-Memory cùng hai phân hệ hiện có.
    public sealed class UserAccountStore
    {
        public const string AccountVersionClaim = "account_version";

        private readonly object _sync = new();
        private readonly Dictionary<int, Account> _accounts = new();
        private readonly PasswordHasher<Account> _hasher = new();
        private int _nextId = 1;

        public UserAccountStore(IWebHostEnvironment environment)
        {
            if (environment.IsDevelopment())
            {
                AddAccount("admin", "123456", "Admin");
                AddAccount("cashier", "123456", "Cashier");
            }
        }

        public AuthenticatedUser? Authenticate(string username, string password)
        {
            lock (_sync)
            {
                var account = FindByUsername(username.Trim());
                if (account is null || !account.IsActive ||
                    _hasher.VerifyHashedPassword(account, account.PasswordHash, password) == PasswordVerificationResult.Failed)
                {
                    return null;
                }

                return new AuthenticatedUser(account.ToSummary(), account.Version);
            }
        }

        public bool IsTokenCurrent(int id, string? role, string? version)
        {
            lock (_sync)
            {
                return _accounts.TryGetValue(id, out var account) && account.IsActive
                    && account.Role == role && account.Version == version;
            }
        }

        public List<UserSummary> GetAll(string? keyword)
        {
            string filter = keyword?.Trim() ?? string.Empty;
            lock (_sync)
            {
                return _accounts.Values
                    .Where(account => account.Username.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(account => account.Id)
                    .Select(account => account.ToSummary())
                    .ToList();
            }
        }

        public UserSummary? GetById(int id)
        {
            lock (_sync)
            {
                return _accounts.TryGetValue(id, out var account) ? account.ToSummary() : null;
            }
        }

        public UserSummary? Create(CreateUserRequest request)
        {
            lock (_sync)
            {
                if (FindByUsername(request.Username) is not null)
                {
                    return null;
                }

                return AddAccount(request.Username, request.Password, request.Role).ToSummary();
            }
        }

        public UpdateResult Update(int id, int currentAdminId, string role, bool isActive, string? password)
        {
            lock (_sync)
            {
                if (!_accounts.TryGetValue(currentAdminId, out var actor) || !actor.IsActive || actor.Role != "Admin")
                {
                    return UpdateResult.Forbidden;
                }

                if (!_accounts.TryGetValue(id, out var account))
                {
                    return UpdateResult.NotFound;
                }

                // Giữ lại ít nhất tài khoản Admin đang thực hiện thao tác để luôn quản trị được hệ thống.
                if (id == currentAdminId && (!isActive || role != "Admin"))
                {
                    return UpdateResult.CannotChangeOwnAccess;
                }

                bool accessChanged = account.Role != role || account.IsActive != isActive;
                if (password is not null)
                {
                    account.PasswordHash = _hasher.HashPassword(account, password);
                }
                account.Role = role;
                account.IsActive = isActive;

                if (accessChanged || password is not null)
                {
                    account.Version = Guid.NewGuid().ToString("N");
                }
                return UpdateResult.Success;
            }
        }

        private Account? FindByUsername(string username)
        {
            return _accounts.Values.FirstOrDefault(account =>
                account.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        private Account AddAccount(string username, string password, string role)
        {
            var account = new Account { Id = _nextId++, Username = username, Role = role };
            account.PasswordHash = _hasher.HashPassword(account, password);
            _accounts.Add(account.Id, account);
            return account;
        }

        public sealed record AuthenticatedUser(UserSummary User, string Version);

        public enum UpdateResult
        {
            Success,
            NotFound,
            Forbidden,
            CannotChangeOwnAccess
        }

        private sealed class Account
        {
            public int Id { get; init; }
            public string Username { get; init; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsActive { get; set; } = true;
            public string PasswordHash { get; set; } = string.Empty;
            public string Version { get; set; } = Guid.NewGuid().ToString("N");

            public UserSummary ToSummary() => new(Id, Username, Role, IsActive);
        }
    }
}
