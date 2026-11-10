using System.Text.Json;
using SocialNetwork.Profile.Contracts.Events;
using SocialNetwork.Profile.Contracts.Requests;
using SocialNetwork.Profile.Contracts.Responses;
using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Application.Abstractions.Services;
using SocialNetwork.Profile.Application.Exceptions;

namespace SocialNetwork.Profile.Application.Implementations
{
    internal sealed class ProfileService : IProfileService
    {
        private const int NameMinLength = 2;
        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 300;
        private const int AvatarUrlMaxLength = 500;
        private const int LocationMaxLength = 100;

        private readonly IUnitOfWork _uow;
        private readonly TimeProvider _timeProvider;

        public ProfileService(IUnitOfWork uow, TimeProvider timeProvider)
        {
            _uow = uow;
            _timeProvider = timeProvider;
        }

        public async Task<UserProfileResponse> GetUserProfileAsync(Guid userId, CancellationToken ct)
        {
            var profile = await _uow.Profiles.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Profile not found.");

            return Map(profile);
        }

        public async Task<UserProfileResponse> UpdateMyAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct)
        {
            var normalized = Normalize(request);
            var now = _timeProvider.GetUtcNow().UtcDateTime;

            Validate(normalized, DateOnly.FromDateTime(now));

            var profile = await _uow.Profiles.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Profile not found.");

            var publicDataChanged = HasPublicDataChanged(profile, normalized);

            ApplyChanges(profile, normalized);

            if (publicDataChanged)
            {
                await _uow.OutboxMessages.AddAsync(CreateProfileUpdatedMessage(profile, now), ct);
            }

            await _uow.SaveChangesAsync(ct);

            return Map(profile);
        }

        private static UpdateProfileRequest Normalize(UpdateProfileRequest request) =>
            request with
            {
                FirstName = request.FirstName?.Trim() ?? string.Empty,
                LastName = request.LastName?.Trim() ?? string.Empty,
                Description = NullIfEmpty(request.Description),
                AvatarUrl = NullIfEmpty(request.AvatarUrl),
                City = NullIfEmpty(request.City),
                Country = NullIfEmpty(request.Country)
            };

        private static void Validate(UpdateProfileRequest request, DateOnly today)
        {
            var (firstName, lastName, description, avatarUrl, dateOfBirth, city, country) = request;
            var errors = new Dictionary<string, string[]>();

            if (firstName.Length is < NameMinLength or > NameMaxLength)
            {
                errors[nameof(UpdateProfileRequest.FirstName)] = [$"First name must be between {NameMinLength} and {NameMaxLength} characters long."];
            }

            if (lastName.Length is < NameMinLength or > NameMaxLength)
            {
                errors[nameof(UpdateProfileRequest.LastName)] = [$"Last name must be between {NameMinLength} and {NameMaxLength} characters long."];
            }

            if (description?.Length > DescriptionMaxLength)
            {
                errors[nameof(UpdateProfileRequest.Description)] = [$"Description must be at most {DescriptionMaxLength} characters long."];
            }

            if (avatarUrl is not null
                && (avatarUrl.Length > AvatarUrlMaxLength
                    || !Uri.TryCreate(avatarUrl, UriKind.Absolute, out var uri)
                    || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
            {
                errors[nameof(UpdateProfileRequest.AvatarUrl)] = ["Avatar must be a valid http or https URL."];
            }

            if (dateOfBirth > today)
            {
                errors[nameof(UpdateProfileRequest.DateOfBirth)] = ["Date of birth cannot be in the future."];
            }

            if (city?.Length > LocationMaxLength)
            {
                errors[nameof(UpdateProfileRequest.City)] = [$"City must be at most {LocationMaxLength} characters long."];
            }

            if (country?.Length > LocationMaxLength)
            {
                errors[nameof(UpdateProfileRequest.Country)] = [$"Country must be at most {LocationMaxLength} characters long."];
            }

            if (errors.Count > 0)
            {
                throw new RequestValidateException(errors);
            }
        }

        private static string? NullIfEmpty(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static UserProfileResponse Map(UserProfile profile) =>
            new(
                profile.FirstName,
                profile.LastName,
                profile.Description,
                profile.AvatarUrl,
                profile.DateOfBirth,
                profile.Location.City,
                profile.Location.Country,
                profile.IsActive,
                profile.RegisteredAt);

        private static bool HasPublicDataChanged(UserProfile profile, UpdateProfileRequest request) =>
            profile.FirstName != request.FirstName
            || profile.LastName != request.LastName
            || profile.AvatarUrl != request.AvatarUrl;

        private static void ApplyChanges(UserProfile profile, UpdateProfileRequest request)
        {
            profile.FirstName = request.FirstName;
            profile.LastName = request.LastName;
            profile.Description = request.Description;
            profile.AvatarUrl = request.AvatarUrl;
            profile.DateOfBirth = request.DateOfBirth;
            profile.Location.City = request.City;
            profile.Location.Country = request.Country;
        }

        private static OutboxMessage CreateProfileUpdatedMessage(UserProfile profile, DateTime now) =>
            new()
            {
                Type = ProfileEvents.ProfileUpdated,
                UserId = profile.UserId,
                Payload = JsonSerializer.Serialize(new ProfileUpdatedEvent(
                    profile.UserId, profile.FirstName, profile.LastName, profile.AvatarUrl, now)),
                OccurredAt = now
            };
    }
}
