using System.Text.Json.Serialization;

namespace MLG_TEST.Services
{
    // T is List<ReqresUser> for a page of users, or ReqresUser for a single user.
    // The paging properties are only sent with a page of users.
    public class ReqresResponse<T>
    {
        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("per_page")]
        public int PerPage { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("total_pages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }
}
