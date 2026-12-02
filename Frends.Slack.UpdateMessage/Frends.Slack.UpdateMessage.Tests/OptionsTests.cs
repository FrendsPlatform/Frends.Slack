using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Frends.Slack.UpdateMessage.Definitions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.Slack.UpdateMessage.Tests;

[TestClass]
public class OptionsTests
{
    [TestMethod]
    public void ErrorMessageDefaultsToEmpty()
    {
        var options = new Options();

        Assert.AreEqual(string.Empty, options.ErrorMessageOnFailure);
        var attribute = (DefaultValueAttribute)Attribute.GetCustomAttribute(
            typeof(Options).GetProperty(nameof(Options.ErrorMessageOnFailure)),
            typeof(DefaultValueAttribute));
        Assert.AreEqual(string.Empty, attribute.Value);
    }

    [TestMethod]
    public async Task OriginalErrorIsReturnedWhenNoCustomMessageIsProvided()
    {
        var result = await Slack.UpdateMessage(
            new Input { MessageTs = string.Empty },
            new Connection { Token = "test-token" },
            new Options { ThrowErrorOnFailure = false },
            CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "Channel ID is required");
        Assert.IsInstanceOfType<ArgumentException>(result.Error.AdditionalInfo);
    }

    [TestMethod]
    public async Task OriginalExceptionIsRethrownWhenNoCustomMessageIsProvided()
    {
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => Slack.UpdateMessage(
            new Input { MessageTs = string.Empty },
            new Connection { Token = "test-token" },
            new Options(),
            CancellationToken.None));
    }
}
