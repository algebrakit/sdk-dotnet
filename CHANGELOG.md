# Changelog

All notable changes to the `Algebrakit.Sdk` NuGet package are listed here. The project follows [semantic versioning](https://semver.org).

## 1.2.0

Upgrade before the API starts to return `NEXT_STEP` annotations: with older versions, `GetSessionInfoAsync` then fails for sessions that contain one.

### Fixed
- `GetSessionInfoAsync` failed when the response had an `inputStatus` such as `PARSE_ERROR`, a `NEXT_STEP` annotation or an `ARITHMETIC_STRATEGIES` interaction. These values are now supported.
- An enum value that this version doesn't know is now read as `UNKNOWN`, instead of failing on the whole response.

### Added
- `QuestionResult.Interactions`: the results of each interaction in the session score, with its events and skill tags.
- Request options for `GetSessionScoreAsync` and `GetSessionInfoAsync`: `WithEvents`, `WithEventAnnotations`, `WithTags` and `WithTagDescriptions`.
- Request options for `GetSessionInfoAsync`: `WithDerivations`, `WithScoring`, `SkillMapping` and `SkillTaxonomyVersion`.
- `Data` in `ElementItemInfo`, for images.
- `SkillTaxonomyVersion` and `SkillMapping` in `SessionInfoResponse`, and `Answer` in `InfoAnnotation`.
- `Text`, `GapIndex`, `Row`, `Col` and `Answer` in `Annotation`.

### Changed
- `EventResultInfo.InputStatus` is now an `InputStatus`, the engine's result for the input, instead of an `ExerciseStatus`. Code that uses it as an `ExerciseStatus` needs to be changed.

## 1.1.0

Code compiled against 1.0.0 needs to be recompiled: the methods have a new optional parameter, and errors are reported with a new exception type.

### Fixed
- Using one `HttpClient` for more than one `SessionService` sent the API key twice, and the API answered 401. The API key is now sent with each request, and your `HttpClient` is no longer changed.
- A request without `ScoringModel` sent `"scoringModel": ""`. It's now left out.

### Added
- `new SessionService(apiKey)`, with optional `baseUrl` and `timeout` (30 seconds by default). `SessionService.DefaultBaseUrl` is the default region.
- An `HttpClient` without a `BaseAddress` now uses the default region, instead of failing.
- An optional `CancellationToken` on every method.
- `AlgebrakitApiException`, thrown when a request fails. Its message includes the API's explanation, for example `Algebrakit API error 401: Could not validate credentials: the provided api-key is not valid`, and `StatusCode` holds the HTTP status. It replaces the `HttpRequestException` from 1.0.0.
- Unit tests and CI.

### Changed
- One README for GitHub and nuget.org. It covers how to show a session in a web page, all API methods, regions and error handling, and its code samples compile (the 1.0.0 quick start didn't).

### Removed
- The web demo `PlayExercise`, replaced by the [minimal .NET example](https://github.com/algebrakit/algebrakit-examples/tree/main/minimal/dotnet) in algebrakit-examples. `DemoApp` is replaced by `demo/Tour`.

## 1.0.0

- First release on NuGet: `CreateSessionAsync`, `GetSessionScoreAsync`, `LockOrUnlockSessionAsync`, `GetSessionInfoAsync`, `RetrieveSessionsAsync`, `ValidateExerciseAsync` and `GetExerciseInfoAsync`.
- Targets .NET Standard 2.0 and .NET 8, with XML documentation and a symbol package for debugging.
