using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using dotenv.net;
using Frends.Slack.SendMessage.Definitions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.Slack.SendMessage.Tests;

[TestClass]
public class UnitTests
{
    private readonly string token = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_TOKEN");
    private readonly string channelId = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_CHANNEL_ID");

    private Connection connection;
    private Options defaultOptions;
    private Input textInput;
    private Input blocksInput;

    [AssemblyInitialize]
    public static void AssemblyInit(TestContext context)
    {
        var root = Directory.GetCurrentDirectory();
        string projDir = Directory.GetParent(root).Parent.Parent.FullName;
        DotEnv.Load(options: new DotEnvOptions(envFilePaths: new[] { $"{projDir}/.env.local" }));
    }

    [TestInitialize]
    public void TestInitialize()
    {
        connection = new Connection
        {
            Token = token,
        };

        defaultOptions = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Test error occurred",
            UnfurlLinks = true,
            UnfurlMedia = true,
        };

        textInput = new Input
        {
            ChannelId = channelId,
            Mode = MessageMode.PlainText,
            Text = "Hello from unit tests!",
        };

        blocksInput = new Input
        {
            ChannelId = channelId,
            Mode = MessageMode.Blocks,
            Blocks = @"[{
                ""type"": ""section"",
                ""text"": {
                    ""type"": ""mrkdwn"",
                    ""text"": ""*Hello* from unit tests!""
                }
            }]",
        };
    }

    [TestMethod]
    public void ShouldDefaultToOriginalErrorMessage()
    {
        var options = new Options();

        Assert.AreEqual(string.Empty, options.ErrorMessageOnFailure);
        Assert.IsTrue(options.ThrowErrorOnFailure);
    }

    [TestMethod]
    public async Task ShouldReturnOriginalErrorWhenCustomMessageIsEmpty()
    {
        var options = new Options { ThrowErrorOnFailure = false };
        var invalidConnection = new Connection { Token = string.Empty };

        var result = await Slack.SendMessage(textInput, invalidConnection, options, CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "Slack token is required");
        Assert.IsInstanceOfType<ArgumentException>(result.Error.AdditionalInfo);
    }

    [TestMethod]
    public async Task ShouldRethrowOriginalErrorWhenCustomMessageIsEmpty()
    {
        var invalidConnection = new Connection { Token = string.Empty };

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            Slack.SendMessage(textInput, invalidConnection, new Options(), CancellationToken.None));
    }

    [TestMethod]
    public async Task ShouldSendPlainTextMessage()
    {
        var result = await SendMessage.Slack.SendMessage(textInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsTrue(result.Success);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.MessageTs));
    }

    [TestMethod]
    public async Task ShouldSendBlocksMessage()
    {
        var result = await SendMessage.Slack.SendMessage(blocksInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsTrue(result.Success);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.MessageTs));
    }

    [TestMethod]
    public async Task ShouldReplyInThreadWhenThreadTsProvided()
    {
        var parentInput = new Input
        {
            ChannelId = channelId,
            Mode = MessageMode.PlainText,
            Text = "Parent message for thread test",
        };

        var parentResult = await SendMessage.Slack.SendMessage(parentInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsTrue(parentResult.Success);
        Assert.IsFalse(string.IsNullOrWhiteSpace(parentResult.MessageTs));

        var replyInput = new Input
        {
            ChannelId = channelId,
            Mode = MessageMode.PlainText,
            Text = "Replay message",
            ThreadTs = parentResult.MessageTs,
        };

        var result = await SendMessage.Slack.SendMessage(replyInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsTrue(result.Success);
    }

    [TestMethod]
    public async Task ShouldFailWhenTokenMissing()
    {
        var invalidConnection = new Connection { Token = string.Empty };

        var result = await SendMessage.Slack.SendMessage(textInput, invalidConnection, defaultOptions, CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "Slack token is required");
    }

    [TestMethod]
    public async Task ShouldThrowWhenTokenMissingAndThrowOnFailureEnabled()
    {
        var invalidConnection = new Connection { Token = string.Empty };
        var options = new Options
        {
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = "Test error occurred",
        };

        await Assert.ThrowsExceptionAsync<Exception>(async () =>
        {
            await SendMessage.Slack.SendMessage(textInput, invalidConnection, options, CancellationToken.None);
        });
    }

    // Confirm test behavior visually in Slack � link previews depend on UnfurlLinks and UnfurlMedia settings.
    // Note: Slack may unfurl a link only the first time it's posted in a channel to avoid duplication.
    [TestMethod]
    public async Task ShouldRespectUnfurlOptions()
    {
        var optionsUnfurlFalse = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Test error occurred",
            UnfurlLinks = false,
            UnfurlMedia = false,
        };

        var optionsUnfurlTrue = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Test error occurred",
            UnfurlLinks = true,
            UnfurlMedia = true,
        };

        var inputUnfurlFalse = new Input
        {
            ChannelId = channelId,
            Mode = MessageMode.PlainText,
            Text = "Unfurl false https://www.youtube.com/watch?v=-ZaXNJ5fuas",
        };

        var inputUnfurlTrue = new Input
        {
            ChannelId = channelId,
            Mode = MessageMode.PlainText,
            Text = "Unfurl true https://www.youtube.com/watch?v=-ZaXNJ5fuas",
        };

        var resultUnfurlFalse = await Slack.SendMessage(inputUnfurlFalse, connection, optionsUnfurlFalse, CancellationToken.None);
        Assert.IsTrue(resultUnfurlFalse.Success);
        var resultUnfurlTrue = await Slack.SendMessage(inputUnfurlTrue, connection, optionsUnfurlTrue, CancellationToken.None);
        Assert.IsTrue(resultUnfurlTrue.Success);
    }
}
