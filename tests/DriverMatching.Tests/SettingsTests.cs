using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace DriverMatching.Tests;

public class SettingsTests
{
    [TestCase("MapSettings:N", TestName = "T2-46 Настройки – N равно 0 – сервис не запускается")]
    [TestCase("MapSettings:M", TestName = "T2-47 Настройки – M равно 0 – сервис не запускается")]
    [TestCase("Settings:ParallelLimit", TestName = "T2-48 Настройки – лимит запросов равен 0 – сервис не запускается")]
    [TestCase("RandomNumberApi:TimeoutSeconds", TestName = "T2-49 Настройки – время ожидания равно 0 – сервис не запускается")]
    public void RejectsZeroSetting(string key)
    {
        using var factory = new ApiFactory().WithSetting(key, "0");

        Assert.That(
            () => factory.CreateClient(),
            Throws.TypeOf<OptionsValidationException>().With.Message.Contains(key));
    }
}
