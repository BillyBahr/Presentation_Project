
using Newtonsoft.Json.Linq;

namespace BigIronRail.Blazor.HelperClasses;
public class AppSettingsWriter
{
    private readonly string _filePath = "appsettings.json";

    public async Task UpdateTimerStatusAsync(string status)
    {
        var json = await File.ReadAllTextAsync(_filePath);


        var jObj = JObject.Parse(json);
        var appSettings = jObj["Appsettings"] as JObject;
        if (appSettings == null)
        {
            appSettings = new JObject();
            jObj["Appsettings"] = appSettings;
        }

        using var writer = new StreamWriter(_filePath);
        await writer.WriteAsync(jObj.ToString());
    }
}


