using System.Net;

namespace MLG_TEST.Services
{
    public class ReqresClient : IReqresClient
    {
        private readonly HttpClient _httpClient;

        public ReqresClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ReqresResponse<List<ReqresUser>>> GetUsersAsync(int page = 1, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetFromJsonAsync<ReqresResponse<List<ReqresUser>>>(
                $"users?page={page}", cancellationToken);

            return response ?? throw new InvalidOperationException("Reqres returned an empty response.");
        }

        public async Task<ReqresUser?> GetUserAsync(int id, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.GetAsync($"users/{id}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<ReqresResponse<ReqresUser>>(cancellationToken);
            return body?.Data;
        }
    }
}
