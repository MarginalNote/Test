using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace DriverMatching.Tests;

public class SettingsTests
{
    [TestCase("MapSettings:N", "0", TestName = "T2-46 Настройки – N равно 0 – сервис не запускается")]
    [TestCase("MapSettings:M", "0", TestName = "T2-47 Настройки – M равно 0 – сервис не запускается")]
    [TestCase("Settings:ParallelLimit", "0", TestName = "T2-48 Настройки – лимит запросов равен 0 – сервис не запускается")]
    [TestCase("RandomNumberApi:TimeoutSeconds", "0", TestName = "T2-49 Настройки – время ожидания равно 0 – сервис не запускается")]
    [TestCase("RandomNumberApi:BaseAddress", "", TestName = "T2-52 Настройки – адрес внешнего API пустой – сервис не запускается")]
    public void RejectsInvalidSetting(string key, string value)
    {
        using var factory = new ApiFactory().WithSetting(key, value);

        Assert.That(
            () => factory.CreateClient(),
            Throws.TypeOf<OptionsValidationException>().With.Message.Contains(key));
    }
}
