using SocialNetwork.Profile.Contracts.Responses;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Application.Abstractions.Services;
using SocialNetwork.Profile.Application.Exceptions;

namespace SocialNetwork.Profile.Application.Implementations
{
    internal sealed class ProfileSearchService : IProfileSearchService
    {
        private const int SearchTermMinLength = 2;
        private const int PageSize = 20;

        private readonly IUnitOfWork _uow;

        public ProfileSearchService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResponse<ProfileSummaryResponse>> SearchAsync(string? term, int page, CancellationToken ct)
        {
            term = term?.Trim() ?? string.Empty;

            if (term.Length < SearchTermMinLength)
            {
                throw new RequestValidateException(new Dictionary<string, string[]>
                {
                    [nameof(term)] = [$"Search term must be at least {SearchTermMinLength} characters long."]
                });
            }

            if (page < 1)
            {
                page = 1;
            }

            var totalCount = await _uow.Profiles.CountActiveAsync(term, ct);
            var skip = (long)(page - 1) * PageSize;

            if (skip >= totalCount)
            {
                return new PagedResponse<ProfileSummaryResponse>([], totalCount, page, PageSize);
            }

            var profiles = await _uow.Profiles.SearchActiveAsync(term, (int)skip, PageSize, ct);

            var items = profiles
                .Select(p => new ProfileSummaryResponse(p.UserId, p.FirstName, p.LastName, p.AvatarUrl, p.Location.City))
                .ToList();

            return new PagedResponse<ProfileSummaryResponse>(items, totalCount, page, PageSize);
        }
    }
}
