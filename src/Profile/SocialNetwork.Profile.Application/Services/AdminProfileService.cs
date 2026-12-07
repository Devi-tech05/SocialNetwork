using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Application.Abstractions.Services;
using SocialNetwork.Profile.Application.Exceptions;
using SocialNetwork.Profile.Contracts.Responses;

namespace SocialNetwork.Profile.Application.Implementations
{
    internal sealed class AdminProfileService : IAdminProfileService
    {
        private const int SearchTermMinLength = 2;
        private const int PageSize = 20;

        private readonly IUnitOfWork _unitOfWork;

        public AdminProfileService(IUnitOfWork uow)
        {
            _unitOfWork = uow;
        }

        // ცარიელი term ყველა იუზერს აბრუნებს; isActive = null ორივე სტატუსს.
        public async Task<PagedResponse<AdminProfileSummaryResponse>> SearchAllAsync(string? term, bool? isActive, int page, CancellationToken ct = default)
        {
            term = term?.Trim();

            if (string.IsNullOrEmpty(term))
            {
                term = null;
            }
            else if (term.Length < SearchTermMinLength)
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

            var totalCount = await _unitOfWork.Profiles.CountAllAsync(term, isActive, ct);
            var skip = (long)(page - 1) * PageSize;

            if (skip >= totalCount)
            {
                return new PagedResponse<AdminProfileSummaryResponse>([], totalCount, page, PageSize);
            }

            var profiles = await _unitOfWork.Profiles.SearchAllAsync(term, isActive, (int)skip, PageSize, ct);

            var items = profiles
                .Select(p => new AdminProfileSummaryResponse(p.UserId, p.FirstName, p.LastName, p.AvatarUrl, p.IsActive, p.RegisteredAt))
                .ToList();

            return new PagedResponse<AdminProfileSummaryResponse>(items, totalCount, page, PageSize);
        }
    }
}
