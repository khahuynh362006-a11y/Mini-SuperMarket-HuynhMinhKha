using Badminton.Contracts;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    internal static class ApiClientService
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new Uri("https://localhost:7174/api/")
        };

        public static async Task<bool> LoginAsync(string username, string password)
        {
            using var response = await _client.PostAsJsonAsync("auth/login", new { Username = username, Password = password });
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();
            var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (login is null || !login.Success || string.IsNullOrWhiteSpace(login.Token)
                || login.Role is not (BookingRoles.Admin or BookingRoles.Cashier or BookingRoles.Operations))
            {
                throw new InvalidOperationException("API không trả về phiên đăng nhập hợp lệ.");
            }

            SessionManager.Start(login.Token, login.Role, login.Username ?? username, login.FullName);
            return true;
        }

        public static async Task<T?> GetFromJsonAsync<T>(string endpoint)
        {
            using var response = await SendAsync(HttpMethod.Get, endpoint);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public static Task<HttpResponseMessage> PostAsJsonAsync<T>(string endpoint, T data)
        {
            return SendAsync(HttpMethod.Post, endpoint, JsonContent.Create(data));
        }

        public static Task<HttpResponseMessage> PutAsJsonAsync<T>(string endpoint, T data)
        {
            return SendAsync(HttpMethod.Put, endpoint, JsonContent.Create(data));
        }

        public static Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return SendAsync(HttpMethod.Delete, endpoint);
        }

        private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, string endpoint, HttpContent? content = null)
        {
            using var request = new HttpRequestMessage(method, endpoint) { Content = content };
            if (string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                throw new HttpRequestException("Chưa đăng nhập.", null, HttpStatusCode.Unauthorized);
            }

            // Gắn token vào từng yêu cầu để HttpClient không giữ token của tài khoản trước.
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            var response = await _client.SendAsync(request);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                var status = response.StatusCode;
                response.Dispose();
                throw new HttpRequestException("API từ chối yêu cầu.", null, status);
            }

            return response;
        }

        public static string GetErrorMessage(Exception error)
        {
            return error switch
            {
                HttpRequestException { StatusCode: HttpStatusCode.Unauthorized } =>
                    "Phiên làm việc không còn hợp lệ. Hãy đăng xuất và đăng nhập lại.",
                HttpRequestException { StatusCode: HttpStatusCode.Forbidden } =>
                    "Tài khoản hiện tại không có quyền thực hiện thao tác này.",
                HttpRequestException { StatusCode: null } =>
                    $"Không kết nối được API. Kiểm tra API chạy với profile https tại {_client.BaseAddress}.",
                TaskCanceledException => "API phản hồi quá lâu. Vui lòng thử lại.",
                _ => error.Message
            };
        }

        private sealed record LoginResponse(bool Success, string? Token, string? Role, string? Username, string? FullName);
    }
}
