using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Frends.Slack.DeleteMessage.Definitions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.Slack.DeleteMessage.Tests;

[TestClass]
public class OptionsTests
{
    [TestMethod]
    public void ErrorMessageOnFailureDefaultsToEmptyString()
    {
        var options = new Options();
        var property = TypeDescriptor.GetProperties(options)[nameof(Options.ErrorMessageOnFailure)];

        Assert.AreEqual(string.Empty, options.ErrorMessageOnFailure);
        Assert.AreEqual(string.Empty, ((DefaultValueAttribute)property.Attributes[typeof(DefaultValueAttribute)]).Value);
    }

    [TestMethod]
    public async Task MissingMessageTimestampReturnsOriginalErrorWithoutOverride()
    {
        var result = await Slack.DeleteMessage(
            new Input { ChannelId = "C123", MessageTs = string.Empty },
            new Connection { Token = "test-token" },
            new Options { ThrowErrorOnFailure = false },
            CancellationToken.None);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "Message timestamp is required");
        Assert.IsInstanceOfType<ArgumentException>(result.Error.AdditionalInfo);
    }

    [TestMethod]
    public async Task CustomErrorMessageOverridesThrownFailure()
    {
        var exception = await Assert.ThrowsExceptionAsync<Exception>(() => Slack.DeleteMessage(
            new Input { ChannelId = "C123", MessageTs = string.Empty },
            new Connection { Token = "test-token" },
            new Options { ErrorMessageOnFailure = "Unable to delete Slack message" },
            CancellationToken.None));

        Assert.AreEqual("Unable to delete Slack message", exception.Message);
        Assert.IsInstanceOfType<ArgumentException>(exception.InnerException);
    }
}
