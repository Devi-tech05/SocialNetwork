# Attribution

This branch (`SocialNetwork-develop/team3`) combines work from different authors.
This file records where each part came from.

## Profile — authored by Besarion Devdariani

The following projects are **Besarion Devdariani's work**, not original work of team 3.
They were copied **unchanged** (byte-identical Git blobs) from his branch:

- Source branch: `SocialNetwork-develop/bd` (also `origin/SocialNetwork-develop/bd`)
- Source commit: `3afcab63b38adc631d9e3cc9e466b2aea24a340e`
- Projects:
  - `SocialNetwork.Profile.Api`
  - `SocialNetwork.Profile.Contracts`
  - `SocialNetwork.Profile.Entities`
  - `SocialNetwork.Profile.Repositories`
  - `SocialNetwork.Profile.Services`
  - `SocialNetwork.Profile.Services.Tests`
  - `SocialNetwork.Profile.Api.IntegrationTests`

His original commits that created these projects (full history is on his branch):

| Commit | Message |
|---|---|
| `8bb9a4f` | Add Profile microservice and restructure Auth projects |
| `e8184ef` | Add Location owned type to UserProfile |
| `8c39d94` | Add Req-Res contracts and ProfileServices |
| `8d324ac` | Change Architecture |
| `3afcab6` | move repository interfaces into Services. Service here is Application Layer, so every abstraction should be here |

The layered architecture (Api / Contracts / Entities / Repositories / Services, with the
Services layer owning the persistence abstractions) was also designed by Besarion in these
commits. Team 3's Messaging module follows that pattern.

The solution file `Messenger.sln` was originally created on his branch; team 3 removed the
Auth projects from it and added the Messaging projects.

Auth (`SocialNetwork.Auth.*`) is intentionally **not** part of this branch. It remains
unchanged on `SocialNetwork-develop/bd`.

## Messaging — team 3

- `SocialNetwork.Messaging.*` projects and `dotnet-tools.json`.
- Originally implemented on `messenger-develop/GG` (commit `16364fe`, "Add private
  messaging solution and API"), then restructured on this branch to follow Besarion's
  Profile architecture.
