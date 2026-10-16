namespace TSB.RODS.Data.Repositories;

public class BaseRepository
{
    public string GetAppVersion()
    {
        var systemVersion = GetType().Assembly.GetName().Version;
        var version = $"{systemVersion.Major}.{systemVersion.Minor}.{systemVersion.Build}";

        return systemVersion.Revision != 0 ? $"{version}.{systemVersion.Revision}" : version;
    }
}