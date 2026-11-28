using System.Net;
using DocuVault.Api.Tests.Support;
using DocuVault.Infrastructure.Email;
using Microsoft.Extensions.Logging.Abstractions;

namespace DocuVault.Api.Tests;

public sealed class SendGridEmailTests : IClassFixture<DocuVaultFactory>
{
    private readonly DocuVaultFactory _factory;

    public SendGridEmailTests(DocuVaultFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Sends_the_invitation_link_to_the_sendgrid_api()
    {
        var handler = new StubHandler(HttpStatusCode.Accepted);
        var sender = BuildSender(handler);

        var sent = await sender.SendAsync("new@example.com", "a+b", new DateTime(2030, 1, 2, 0, 0, 0, DateTimeKind.Utc), CancellationToken.None);

        Assert.True(sent);
        Assert.Equal(SendGridInvitationEmailSender.SendPath, handler.Request!.RequestUri!.ToString());
        Assert.Equal("Bearer test-key", handler.Request.Headers.Authorization!.ToString());
        Assert.Contains("new@example.com", handler.Body);
        Assert.Contains("https://docs.example.com/auth/accept-invitation?token=a%2Bb", handler.Body);
    }

    [Fact]
    public async Task A_rejected_email_is_reported_without_throwing()
    {
        var sender = BuildSender(new StubHandler(HttpStatusCode.Unauthorized));

        var sent = await sender.SendAsync("new@example.com", "token", DateTime.UtcNow, CancellationToken.None);

        Assert.False(sent);
    }

    [Fact]
    public async Task Invitations_still_work_when_email_is_not_configured()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);

        var response = await admin.PostAsync("/api/invitations", new { email = $"plain-{Guid.NewGuid():N}@example.com", role = "User" });
        var body = await ApiSession.JsonOf(response);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(body.GetProperty("emailSent").GetBoolean());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("token").GetString()));
    }

    private static SendGridInvitationEmailSender BuildSender(StubHandler handler)
    {
        var options = new SendGridOptions
        {
            ApiKey = "test-key",
            FromEmail = "from@example.com",
            PublicBaseUrl = "https://docs.example.com/"
        };

        return new SendGridInvitationEmailSender(new HttpClient(handler), options, NullLogger<SendGridInvitationEmailSender>.Instance);
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;

        public StubHandler(HttpStatusCode status)
        {
            _status = status;
        }

        public HttpRequestMessage? Request { get; private set; }

        public string Body { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(_status);
        }
    }
}
