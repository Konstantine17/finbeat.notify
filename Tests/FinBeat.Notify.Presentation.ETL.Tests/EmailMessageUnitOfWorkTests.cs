using Moq;

namespace FinBeat.Notify.Application.Tests;

using Domain.Database.Repositories;
using Domain.Models.Entities.Email;
using Events;
using Infrastructure.Messaging.ETL.Application.Services.Email;
using Infrastructure.Messaging.ETL.Domain.Database;
using Infrastructure.Messaging.ETL.Domain.Models.Entities.Email;


public class EmailMessageUnitOfWorkTests
{
    private readonly Mock<IEmailRepository> _emailRepositoryMock = new();
    private readonly Mock<IEmailTemplateRepository> _emailTemplateRepositoryMock = new();
    private readonly Mock<IEventRepository> _eventRepositoryMock = new();
    private readonly EmailMessageUnitOfWork _unitOfWork;

    public EmailMessageUnitOfWorkTests()
    {
        _unitOfWork = new EmailMessageUnitOfWork(_emailRepositoryMock.Object, _emailTemplateRepositoryMock.Object,_eventRepositoryMock.Object);
    }

    [Fact]
    public async Task GetEmailQueueAsync_ReturnsMessages()
    {
        var emailEntity = new EmailEntity
        {
            Id = 1,
            Subject = "Test Subject",
            Sender = "from@test.com",
            Recipient = "to@test.com",
            Bcc = "bcc1@test.com, bcc2@test.com",
            Message = "Test Body",
            IsHtml = true
        };
        _emailRepositoryMock.Setup(r => r.GetQueueAsync(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([emailEntity]);

        var result = await _unitOfWork.GetQueueAsync();

        Assert.Single(result);
        var msg = Assert.Single(result);
        Assert.Equal(emailEntity.Subject, msg.Subject);
        Assert.Equal(emailEntity.Sender, msg.From);
        Assert.Equal(emailEntity.Recipient, msg.To);
        Assert.Equal(["bcc1@test.com", "bcc2@test.com"], msg.Bcc);
        Assert.Equal(emailEntity.Message, msg.Message);
        Assert.Equal(ContentType.Html, msg.ContentType);
    }

    [Fact]
    public async Task GetEmailQueueAsync_TemplateNotFound_SetsStatusFailed()
    {
        var emailEntity = new EmailEntity
        {
            Id = 2,
            Subject = "Test Subject",
            Sender = "from@test.com",
            Recipient = "to@test.com",
            TemplateId = "123"
        };
        _emailRepositoryMock.Setup(r => r.GetQueueAsync(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { emailEntity });
        _emailTemplateRepositoryMock.Setup(r => r.FindValueByTemplateIdAsync(emailEntity.TemplateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmailTemplateEntity?)null);

        var result = await _unitOfWork.GetQueueAsync();

        Assert.Empty(result);
        _emailRepositoryMock.Verify(r => r.SetMessageStatusAsync(emailEntity.Id, NotifyStatus.Failed, It.Is<string>(s => s.Contains("not found")), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetEmailQueueAsync_MessageBodyIsEmpty_SetsStatusFailed()
    {
        var emailEntity = new EmailEntity
        {
            Id = 3,
            Subject = "Test Subject",
            Sender = "from@test.com",
            Recipient = "to@test.com",
            Message = null,
            TemplateId = null
        };
        _emailRepositoryMock.Setup(r => r.GetQueueAsync(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([emailEntity]);

        var result = await _unitOfWork.GetQueueAsync();

        Assert.Empty(result);
        _emailRepositoryMock.Verify(r => r.SetMessageStatusAsync(emailEntity.Id, NotifyStatus.Failed, It.Is<string>(s => s.Contains("empty")), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetEmailQueueAsync_WithTemplateMessage_SetsBodyAndContentType()
    {
        var emailEntity = new EmailEntity
        {
            Id = 4,
            Subject = "Template Subject",
            Sender = "from@test.com",
            Recipient = "to@test.com",
            TemplateId = "tpl-1"
        };
        var templateEntity = new EmailTemplateEntity
        {
            Id = Ulid.NewUlid().ToGuid(),
            TemplateId = "tpl-1",
            Subject = "Template Subject",
            Text = "Hello {{name}}! Your code is {{code}}.",
            IsHtml = true
        };
        var templateParams = new Dictionary<string, string>
        {
            { "name", "John" },
            { "code", "12345" }
        };
        _emailRepositoryMock.Setup(r => r.GetQueueAsync(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([emailEntity]);
        _emailTemplateRepositoryMock.Setup(r => r.FindValueByTemplateIdAsync(emailEntity.TemplateId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(templateEntity);
        _emailRepositoryMock.Setup(r => r.GetTemplateParameters(emailEntity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(templateParams);

        var result = await _unitOfWork.GetQueueAsync();

        var msg = Assert.Single(result);
        Assert.Equal(templateEntity.Text, msg.Message);
        Assert.Equal(ContentType.Html, msg.ContentType);
        Assert.Equal(emailEntity.Subject, msg.Subject);
    }
}
