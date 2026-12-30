namespace Persistence.MariaDB;

public class MariaDbSettings
{
    public required string Server { get; set; }
    public required uint Port { get; set; }
    public required string Database { get; set; }
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public string? ConnectionString { get; set; }
}
