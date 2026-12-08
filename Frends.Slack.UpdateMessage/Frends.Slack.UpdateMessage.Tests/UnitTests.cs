using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using dotenv.net;
using Frends.Slack.UpdateMessage.Definitions;
using Frends.Slack.UpdateMessage.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.Slack.UpdateMessage.Tests;

[TestClass]
public class UnitTests
{
    private readonly string token = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_TOKEN");
    private readonly string channelId = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_CHANNEL_ID");

    private Connection connection;
    private Options defaultOptions;
    private Input textInput;
    private Input blocksInput;
    private string existingMessageTs; // Track message timestamp for updates

    [AssemblyInitialize]
    public static void AssemblyInit(TestContext context)
    {
        var root = Directory.GetCurrentDirectory();
        string projDir = Directory.GetParent(root).Parent.Parent.FullName;
        DotEnv.Load(options: new DotEnvOptions(envFilePaths: new[] { $"{projDir}/.env.local" }));
    }

    [TestInitialize]
    public async Task TestInitialize()
    {
        connection = new Connection { Token = token };

        defaultOptions = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Test error occurred",
            UnfurlLinks = true,
            UnfurlMedia = true,
        };

        var existingMessageTs = await SlackSendMessage.SendMessage(
            "Initial message to be updated",
            channelId,
            token,
            CancellationToken.None);

        this.existingMessageTs = existingMessageTs;

        textInput = new Input
        {
            ChannelId = channelId,
            MessageTs = existingMessageTs,
            Mode = MessageMode.PlainText,
            Text = "Updated plain text content",
        };

        blocksInput = new Input
        {
            ChannelId = channelId,
            MessageTs = existingMessageTs,
            Mode = MessageMode.Blocks,
            Blocks = @"[{
                'type': 'section',
                'text': {
                    'type': 'mrkdwn',
                    'text': '*Updated* Block Kit content'
                }
            }]",
        };
    }

    [TestMethod]
    public async Task ShouldUpdatePlainTextMessage()
    {
        var result = await Slack.UpdateMessage(
            textInput,
            connection,
            defaultOptions,
            CancellationToken.None);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(existingMessageTs, result.MessageTs);
    }

    [TestMethod]
    public async Task ShouldUpdateBlocksMessage()
    {
        var result = await Slack.UpdateMessage(
            blocksInput,
            connection,
            defaultOptions,
            CancellationToken.None);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(existingMessageTs, result.MessageTs);
    }

    [TestMethod]
    public async Task ShouldFailWhenMessageTsMissing()
    {
        var invalidInput = new Input
        {
            ChannelId = channelId,
            MessageTs = string.Empty,
            Mode = MessageMode.PlainText,
            Text = "This should fail",
        };

        var result = await Slack.UpdateMessage(
            invalidInput,
            connection,
            defaultOptions,
            CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "Message timestamp is required");
    }

    [TestMethod]
    public async Task ShouldRespectUnfurlOptionsWhenUpdating()
    {
        var options = new Options
        {
            UnfurlLinks = false,
            UnfurlMedia = false,
        };

        var input = new Input
        {
            ChannelId = channelId,
            MessageTs = existingMessageTs,
            Mode = MessageMode.PlainText,
            Text = "Updated with unfurl disabled https://example.com",
        };

        var result = await Slack.UpdateMessage(
            input,
            connection,
            options,
            CancellationToken.None);

        Assert.IsTrue(result.Success);
    }

    [TestMethod]
    public async Task ShouldFailWhenUpdatingNonexistentMessage()
    {
        var invalidInput = new Input
        {
            ChannelId = channelId,
            MessageTs = "1234567890.000000",
            Mode = MessageMode.PlainText,
            Text = "This message doesn't exist",
        };

        var result = await Slack.UpdateMessage(
            invalidInput,
            connection,
            defaultOptions,
            CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "message_not_found");
    }
}
