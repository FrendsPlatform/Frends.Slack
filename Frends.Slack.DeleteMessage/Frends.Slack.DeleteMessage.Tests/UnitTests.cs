namespace Frends.Slack.DeleteMessage.Tests;

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using dotenv.net;
using Frends.Slack.DeleteMessage.Definitions;
using Frends.Slack.DeleteMessage.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class UnitTests
{
    private readonly string token = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_TOKEN");
    private readonly string channelId = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_CHANNEL_ID");

    private Connection connection;
    private Options defaultOptions;
    private string existingMessageTs;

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
        defaultOptions = new Options { ThrowErrorOnFailure = false };

        var existingMessageTs = await SlackSendMessage.SendMessage(
            "Message to be deleted",
            channelId,
            token,
            CancellationToken.None);

        this.existingMessageTs = existingMessageTs;
    }

    [TestMethod]
    public async Task ShouldDeleteExistingMessage()
    {
        var input = new Input
        {
            ChannelId = channelId,
            MessageTs = existingMessageTs,
        };

        var result = await Slack.DeleteMessage(
            input, connection, defaultOptions, CancellationToken.None);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(existingMessageTs, result.MessageTs);
    }

    [TestMethod]
    public async Task ShouldFailWhenMessageTsMissing()
    {
        var input = new Input
        {
            ChannelId = channelId,
            MessageTs = string.Empty,
        };

        var result = await Slack.DeleteMessage(
            input, connection, defaultOptions, CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "Message timestamp is required");
    }

    [TestMethod]
    public async Task ShouldFailWhenDeletingNonexistentMessage()
    {
        var input = new Input
        {
            ChannelId = channelId,
            MessageTs = "1234567890.000000",
        };

        var result = await Slack.DeleteMessage(
            input, connection, defaultOptions, CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "message_not_found");
    }
}
