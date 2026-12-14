namespace MLG_TEST.Services
{
    public interface IReqresClient
    {
        Task<ReqresResponse<List<ReqresUser>>> GetUsersAsync(int page = 1, CancellationToken cancellationToken = default);

        // Returns null when the user does not exist.
        Task<ReqresUser?> GetUserAsync(int id, CancellationToken cancellationToken = default);
    }
}
