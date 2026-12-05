## Commit messages

Use the Conventional Commits format:

<type>(<scope>): <description> (#<issue-number>)

[optional body]

[optional footer(s)]

Types:
- feat: a new feature
- fix: a bug fix
- refactor: code change that neither fixes a bug nor adds a feature
- test: adding or changing tests
- docs: documentation only
- chore: maintenance (packages, config, cleanup)
- build: build system or project files (.csproj, .sln)
- ci: CI pipelines
- perf: performance improvement
- style: formatting only, no code change

Scopes (the service that changed): auth, profile, messaging, eventbus, web.
If several services changed, omit the scope.

Rules:
- The subject line MUST end with the GitHub issue number in parentheses: (#<number>).
- If the issue number is unknown, end the subject with (#??) so I can fill it in.
- Do not add a "Refs:" footer; the issue number is only in the subject.
- Description: imperative mood, lowercase first letter, no period, under 60 characters
  (not counting the issue number).
- Body: only if the change needs explanation; short "- " bullets, wrap at 72 characters.
- Breaking API or contract change: add "!" after the type/scope and a
  "BREAKING CHANGE: <what breaks>" footer.

Examples:
test(auth): add BaseRepository integration tests (#57)

refactor(auth): rename RegisterFailedLoginAsync to AccessFailedAsync (#61)

test(profile): add SQL-backed repository tests (#62)

- replace DbContextMock with a SQL Server Testcontainer
- apply EF Core migrations and use isolated contexts

feat(profile)!: require authentication for profile endpoint (#64)

BREAKING CHANGE: GET /api/profiles/{id} now returns 401 without a session