using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lưu phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty; // Buổi 4: hiển thị trên header FormMainShell

        public static bool IsAdmin => CurrentRole == "Admin";
        public static bool IsCashier => CurrentRole == "Cashier";
        public static bool IsCustomer => CurrentRole == "Customer";
        public static bool IsWarehouse => CurrentRole == "Warehouse";

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
        }
    }

    // Dịch vụ gọi API đăng nhập và gọi dữ liệu có gắn Bearer Token
    public static class ApiClientService
    {
        // Chỉnh số Port khớp với API của bạn (xem launchSettings.json / thanh địa chỉ Swagger)
        public const string BaseUrl = "https://localhost:7123/api/";

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        // Buổi 4: HttpClient dùng chung (gắn Bearer Token mới nhất mỗi lần truy cập) cho các Form con mới
        private static readonly HttpClient _sharedClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        public static HttpClient Client
        {
            get
            {
                _sharedClient.DefaultRequestHeaders.Authorization =
                    string.IsNullOrEmpty(SessionManager.JwtToken)
                        ? null
                        : new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
                return _sharedClient;
            }
        }

        // Tạo HttpClient gắn sẵn Bearer Token (dùng trong các Form quản lý)
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient { BaseAddress = new Uri(BaseUrl) };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Chuyển phản hồi lỗi của API (401 / 403 / 400 / ...) thành thông báo tiếng Việt
        public static async Task<string> DescribeErrorAsync(HttpResponseMessage res, string fallback)
        {
            switch (res.StatusCode)
            {
                case System.Net.HttpStatusCode.Unauthorized:
                    return "Phiên làm việc hết hạn hoặc chưa đăng nhập! Vui lòng đăng nhập lại.";
                case System.Net.HttpStatusCode.Forbidden:
                    return "Bạn không có quyền thực hiện thao tác này (403 Forbidden)!";
                case System.Net.HttpStatusCode.BadRequest:
                    try
                    {
                        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
                        if (doc.RootElement.TryGetProperty("errors", out var errs))
                        {
                            var lines = errs.EnumerateObject()
                                .SelectMany(p => p.Value.EnumerateArray().Select(v => "• " + v.GetString()));
                            return "Dữ liệu không hợp lệ:\n" + string.Join("\n", lines);
                        }
                        if (doc.RootElement.TryGetProperty("message", out var m))
                            return m.GetString() ?? fallback;
                    }
                    catch { }
                    return fallback;
                case System.Net.HttpStatusCode.Conflict:
                    return "Dữ liệu bị trùng (409 Conflict): số điện thoại đã tồn tại!";
                default:
                    return fallback;
            }
        }

        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = username;
                return true;
            }
            return false;
        }

        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            var response = await _client.SendAsync(request);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadAsStringAsync();
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                throw new Exception("Bạn không có quyền thực hiện chức năng này!");
            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
