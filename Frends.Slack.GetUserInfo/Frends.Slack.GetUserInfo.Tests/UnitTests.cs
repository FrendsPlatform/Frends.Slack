using System;
using System.Threading;
using System.Threading.Tasks;
using Frends.Slack.GetUserInfo.Definitions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.Slack.GetUserInfo.Tests;

[TestClass]
public class GetUserInfoTests
{
    private readonly string token = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_TOKEN");
    private readonly string validUserId = Environment.GetEnvironmentVariable("FRENDS_SLACK_TEST_USER_ID");

    private Connection connection;

    [AssemblyInitialize]
    public static void AssemblyInit(TestContext context)
    {
        DotNetEnv.Env.TraversePath().Load("./.env.local");
    }

    [TestInitialize]
    public void Setup()
    {
        connection = new Connection { Token = token };
    }

    [TestMethod]
    public async Task ShouldFetchUserInfo_ValidUserId()
    {
        var input = new Input
        {
            UserId = validUserId,
        };

        var options = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Failed to get user info",
        };

        var result = await Slack.GetUserInfo(input, connection, options, CancellationToken.None);

        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.User);
        Assert.AreEqual(validUserId, result.User.Id);
        Assert.IsFalse(string.IsNullOrEmpty(result.User.Name));
    }

    [TestMethod]
    public async Task ShouldFailWithInvalidUserId()
    {
        var input = new Input
        {
            UserId = "INVALIDUSERID",
        };

        var options = new Options
        {
            ThrowErrorOnFailure = false,
        };

        var result = await Slack.GetUserInfo(input, connection, options, CancellationToken.None);

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("user_not_found") || result.Error.Message.Contains("Slack API error"));
    }

    [TestMethod]
    public async Task ShouldFailWithMissingUserId()
    {
        var input = new Input
        {
            UserId = null,
        };

        var options = new Options
        {
            ThrowErrorOnFailure = false,
        };

        var result = await Slack.GetUserInfo(input, connection, options, CancellationToken.None);

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("User ID is required"));
    }

    [TestMethod]
    public async Task ShouldFailWithMissingToken()
    {
        var input = new Input
        {
            UserId = validUserId,
        };

        var badConnection = new Connection { Token = null };

        var options = new Options
        {
            ThrowErrorOnFailure = false,
        };

        var result = await Slack.GetUserInfo(input, badConnection, options, CancellationToken.None);

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("Slack token is required"));
    }

    [TestMethod]
    public async Task ShouldReturnCustomMessageAndOriginalErrorWhenUserIdIsMissing()
    {
        var options = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Failed to get user info",
        };

        var result = await Slack.GetUserInfo(
            new Input { UserId = null },
            new Connection { Token = "test-token" },
            options,
            CancellationToken.None);

        Assert.IsFalse(result.Success);
        Assert.IsNull(result.User);
        StringAssert.StartsWith(result.Error.Message, "Failed to get user info: User ID is required");
        Assert.IsInstanceOfType<ArgumentException>(result.Error.AdditionalInfo);
    }

    [TestMethod]
    public async Task ShouldThrowOriginalValidationErrorWhenThrowOnFailureIsEnabled()
    {
        var exception = await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => Slack.GetUserInfo(
                new Input { UserId = null },
                new Connection { Token = "test-token" },
                new Options { ThrowErrorOnFailure = true },
                CancellationToken.None));

        StringAssert.Contains(exception.Message, "User ID is required");
    }
}
