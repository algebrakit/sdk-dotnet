using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using AlgebrakitSDK;
using AlgebrakitSDK.Enums;
using AlgebrakitSDK.Models.Requests;
using AlgebrakitSDK.Models.Responses;
using AlgebrakitSDK.Models.Shared;
using AlgebrakitSDK.Services;

namespace AlgebrakitSDK.Tests;

public class SessionServiceTests
{
    /// <summary>Answers every request with the next response, and records the requests.</summary>
    private sealed class FakeHandler(params Func<HttpRequestMessage, Task<HttpResponseMessage>>[] responses) : HttpMessageHandler
    {
        private int _next;
        public List<(HttpRequestMessage Request, string Body)> Requests { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add((request, body));
            var response = await responses[Math.Min(_next++, responses.Length - 1)](request);
            await Task.Delay(0, cancellationToken);
            return response;
        }
    }

    private static Func<HttpRequestMessage, Task<HttpResponseMessage>> Json(string json, HttpStatusCode status = HttpStatusCode.OK)
        => _ => Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") });

    private static string Key(HttpRequestMessage request) => string.Join(",", request.Headers.GetValues("X-API-KEY"));

    [Fact]
    public async Task UsesTheProductionApiWhenTheClientHasNoBaseAddress()
    {
        var handler = new FakeHandler(Json("{}"));
        await new SessionService(new HttpClient(handler), "my-key").GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" });

        Assert.Equal("https://api.algebrakit.com/session/info", handler.Requests[0].Request.RequestUri!.ToString());
        Assert.Equal("my-key", Key(handler.Requests[0].Request));
    }

    [Fact]
    public void SimpleConstructorUsesTheGivenBaseUrl()
    {
        var service = new SessionService("key", baseUrl: "https://prod.api.sg-1.algebrakit.com");
        var baseAddress = typeof(SessionService).GetField("_baseAddress", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(service);

        Assert.Equal(new Uri("https://prod.api.sg-1.algebrakit.com"), baseAddress);
    }

    [Fact]
    public async Task ASharedHttpClientSendsTheKeyOnceAndIsNotModified()
    {
        // 1.0.0 added the key to the client's default headers, so a second service sent it twice (401)
        var handler = new FakeHandler(Json("{}"));
        var shared = new HttpClient(handler) { BaseAddress = new Uri("https://api.test") };
        var first = new SessionService(shared, "key");
        _ = new SessionService(shared, "key");

        await first.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" });

        Assert.Equal("key", Key(handler.Requests[0].Request));
        Assert.Empty(shared.DefaultRequestHeaders);
    }

    [Fact]
    public async Task CallsTheRightEndpointForEachMethod()
    {
        var handler = new FakeHandler(
            Json("""[{"success":true,"sessions":[]}]"""), Json("{}"), Json("{}"), Json("{}"), Json("[]"), Json("""{"success":true,"valid":true}"""), Json("{}"));
        var service = new SessionService(new HttpClient(handler) { BaseAddress = new Uri("https://api.test") }, "key");

        await service.CreateSessionAsync(new CreateSessionRequest { Exercises = [new ExerciseById { ExerciseId = "e1" }] });
        await service.GetSessionScoreAsync(new SessionScoreRequest { SessionId = "s1" });
        await service.LockOrUnlockSessionAsync(new SessionLockRequest { Action = "LOCK", SessionIds = ["s1"] });
        await service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" });
        await service.RetrieveSessionsAsync(new SessionRetrieveRequest { SessionIds = ["s1"] });
        await service.ValidateExerciseAsync(new ExerciseValidateRequest { ExerciseId = "e1" });
        await service.GetExerciseInfoAsync(new ExerciseInfoRequest { Id = "e1" });

        Assert.Equal(
            [
                "POST /session/create",
                "POST /session/score",
                "POST /sessions/lock",
                "POST /session/info",
                "POST /session/retrieve",
                "POST /exercise/validate",
                "POST /exercise/published-info",
            ],
            handler.Requests.Select(r => $"{r.Request.Method} {r.Request.RequestUri!.AbsolutePath}"));
    }

    [Fact]
    public async Task CreateSessionSendsApiVersion2AndNoEmptyScoringModel()
    {
        var handler = new FakeHandler(Json("""[{"success":true,"sessions":[]}]"""));
        await new SessionService(new HttpClient(handler), "key")
            .CreateSessionAsync(new CreateSessionRequest { Exercises = [new ExerciseById { ExerciseId = "e1" }] });

        var body = JsonDocument.Parse(handler.Requests[0].Body).RootElement;
        Assert.Equal(2, body.GetProperty("apiVersion").GetInt32());
        Assert.Equal("e1", body.GetProperty("exercises")[0].GetProperty("exerciseId").GetString());
        Assert.Equal("latest", body.GetProperty("exercises")[0].GetProperty("version").GetString());
        Assert.False(body.TryGetProperty("scoringModel", out _));
    }

    [Fact]
    public async Task ErrorsIncludeTheApiMessageAndStatusCode()
    {
        var handler = new FakeHandler(Json(
            """{"success":false,"error":"Could not validate credentials: the provided api-key is not valid"}""",
            HttpStatusCode.Unauthorized));
        var service = new SessionService(new HttpClient(handler), "wrong");

        var e = await Assert.ThrowsAsync<AlgebrakitApiException>(() => service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" }));
        Assert.Equal("Algebrakit API error 401: Could not validate credentials: the provided api-key is not valid", e.Message);
        Assert.Equal(HttpStatusCode.Unauthorized, e.StatusCode);
    }

    [Fact]
    public async Task NetworkErrorsHaveNoStatusCode()
    {
        var handler = new FakeHandler(_ => throw new HttpRequestException("Connection refused"));
        var service = new SessionService(new HttpClient(handler), "key");

        var e = await Assert.ThrowsAsync<AlgebrakitApiException>(() => service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" }));
        Assert.Equal("Algebrakit API request failed: Connection refused", e.Message);
        Assert.Null(e.StatusCode);
    }

    [Fact]
    public async Task TimeoutsAreReportedAsApiExceptions()
    {
        var handler = new FakeHandler(async _ => { await Task.Delay(1000); return new HttpResponseMessage(HttpStatusCode.OK); });
        var service = new SessionService(new HttpClient(handler) { Timeout = TimeSpan.FromMilliseconds(50) }, "key");

        var e = await Assert.ThrowsAsync<AlgebrakitApiException>(() => service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" }));
        Assert.Equal("Algebrakit API request timed out.", e.Message);
    }

    [Fact]
    public async Task CancellingTheRequestThrowsOperationCanceled()
    {
        var handler = new FakeHandler(async _ => { await Task.Delay(1000); return new HttpResponseMessage(HttpStatusCode.OK); });
        var service = new SessionService(new HttpClient(handler), "key");
        using var cancellation = new CancellationTokenSource(50);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" }, cancellation.Token));
    }

    /// <summary>A session info response with one interaction, and one event with the given extra fields.</summary>
    private static string InfoJson(string eventFields, string interactionType = "MULTISTEP") => $$$"""
        {"success":true,"skillTaxonomyVersion":"akit.skill-taxonomy.v2.0","skillMapping":"acme.algebra.v3","tagDescriptions":{},
         "elements":[{"id":"e1","type":"QUESTION","items":[
           {"itemType":"IMAGE","data":"data:image/png;base64,"},
           {"id":"i1","itemType":"INTERACTION","interactionType":"{{{interactionType}}}","result":{"status":"CORRECT","progress":0,
             "tags":[{"id":"FactorDoubleSumProduct","source":"NEXT_STEP"}],
             "events":[{"timestamp":1,"event":"EVALUATE","exerciseStatus":"CORRECT",{{{eventFields}}} }]}}]}]}
        """;

    private static async Task<SessionInfoResponse> GetInfo(string json)
        => await new SessionService(new HttpClient(new FakeHandler(Json(json))), "key").GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" });

    [Fact]
    public async Task ReadsAllInputStatuses()
    {
        foreach (InputStatus status in Enum.GetValues(typeof(InputStatus)))
        {
            var info = await GetInfo(InfoJson($"\"inputStatus\":\"{status}\""));
            Assert.Equal(status, info.Elements[0].Items[1].Result!.Events[0].InputStatus);
        }
    }

    [Fact]
    public async Task ReadsNextStepsImagesAndTaxonomyInSessionInfo()
    {
        var info = await GetInfo(InfoJson("""
            "annotations":[{"type":"NEXT_STEP","content":"Factor","expression":"x"},{"type":"INPUT","answer":true}]
            """, "ARITHMETIC_STRATEGIES"));

        Assert.Equal("akit.skill-taxonomy.v2.0", info.SkillTaxonomyVersion);
        Assert.Equal("acme.algebra.v3", info.SkillMapping);
        Assert.Equal("data:image/png;base64,", info.Elements[0].Items[0].Data);
        var item = info.Elements[0].Items[1];
        Assert.Equal(InteractionType.ARITHMETIC_STRATEGIES, item.InteractionType);
        Assert.Equal("NEXT_STEP", item.Result!.Tags[0].Source);
        Assert.Null(item.Result.Tags[0].Weight);
        Assert.Null(item.Result.Events[0].InputStatus);
        Assert.Equal(AnnotationType.NEXT_STEP, item.Result.Events[0].Annotations![0].Type);
        Assert.True(item.Result.Events[0].Annotations![1].Answer);
    }

    [Fact]
    public async Task ReadsUnknownEnumValuesAsUnknown()
    {
        var info = await GetInfo(InfoJson("""
            "inputStatus":"NEW_STATUS","annotations":[{"type":"NEW_ANNOTATION"}]
            """, "NEW_INTERACTION"));

        var item = info.Elements[0].Items[1];
        Assert.Equal(InteractionType.UNKNOWN, item.InteractionType);
        Assert.Equal(InputStatus.UNKNOWN, item.Result!.Events[0].InputStatus);
        Assert.Equal(AnnotationType.UNKNOWN, item.Result.Events[0].Annotations![0].Type);
    }

    [Fact]
    public async Task ReadsTheInteractionsInTheSessionScore()
    {
        var handler = new FakeHandler(Json("""
            {"scoring":{"finished":false,"marksTotal":1,"marksEarned":0},"questions":[{"id":"e1","interactions":[
              {"id":"i1","type":"MULTISTEP","status":"CORRECT","progress":0.5,"tags":[{"id":"t1","source":"HINT"}],"events":[
                {"timestamp":1,"event":"EVALUATE","exerciseStatus":"ERROR","inputStatus":"NO_MATCH","progress":0.5,"skillsTodo":["t2"],
                 "annotations":[{"type":"SELECTED_OPTIONS","text":"A,C","gapIndex":1,"row":2,"col":3,"answer":true}]}]}]}]}
            """));
        var score = await new SessionService(new HttpClient(handler), "key").GetSessionScoreAsync(new SessionScoreRequest { SessionId = "s1" });

        var interaction = Assert.Single(score.Questions[0].Interactions);
        Assert.Equal(InteractionType.MULTISTEP, interaction.Type);
        Assert.Equal(ExerciseStatus.CORRECT, interaction.Status);
        Assert.Null(interaction.Scoring);
        Assert.Equal("t1", interaction.Tags[0].Id);
        var evt = Assert.Single(interaction.Events);
        Assert.Equal(InputStatus.NO_MATCH, evt.InputStatus);
        Assert.Equal(["t2"], evt.SkillsTodo!);
        var annotation = Assert.Single(evt.Annotations!);
        Assert.Equal(("A,C", 1, 2, 3, true), (annotation.Text, annotation.GapIndex, annotation.Row, annotation.Col, annotation.Answer));
    }

    [Fact]
    public async Task SendsOnlyTheRequestOptionsThatAreSet()
    {
        var handler = new FakeHandler(Json("{}"));
        var service = new SessionService(new HttpClient(handler), "key");

        await service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1" });
        await service.GetSessionInfoAsync(new SessionInfoRequest
        {
            SessionId = "s1", WithDerivations = false, WithEvents = true, WithEventAnnotations = false, WithTags = true,
            WithTagDescriptions = false, WithScoring = false, SkillMapping = "skill-map",
        });
        await service.GetSessionInfoAsync(new SessionInfoRequest { SessionId = "s1", SkillTaxonomyVersion = "akit.skill-taxonomy.v1" });
        await service.GetSessionScoreAsync(new SessionScoreRequest
        {
            SessionId = "s1", WithEvents = false, WithEventAnnotations = false, WithTags = false, WithTagDescriptions = true,
        });

        Assert.Equal(
            [
                """{"sessionId":"s1"}""",
                """{"sessionId":"s1","withDerivations":false,"withEvents":true,"withEventAnnotations":false,"withTags":true,"withTagDescriptions":false,"withScoring":false,"skillMapping":"skill-map"}""",
                """{"sessionId":"s1","skillTaxonomyVersion":"akit.skill-taxonomy.v1"}""",
                """{"sessionId":"s1","lockSession":false,"withEvents":false,"withEventAnnotations":false,"withTags":false,"withTagDescriptions":true}""",
            ],
            handler.Requests.Select(r => r.Body));
    }

    [Fact]
    public void TheApiKeyIsRequired()
    {
        Assert.Throws<ArgumentException>(() => new SessionService(""));
    }
}
