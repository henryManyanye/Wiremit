using Microsoft.Data.Sqlite;

namespace Wiremit.Services;

public class TransferService()
{
    IConfigurationRoot config;

    public void initialiaseDatabase()
    {
        config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", false, true)
            .AddEnvironmentVariables()
            .Build();

        string schemaScript = config.GetValue<string>("Files:schema_script");
        string queriesScript = config.GetValue<string>("Files:queries_script");

        using StreamReader sr = new StreamReader(schemaScript);
        string script = sr.ReadToEnd();

        try
        {
            using var connection = new SqliteConnection("Data Source=wiremit.db");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = script;

            command.ExecuteNonQuery();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    public async Task Transfer() { }
}
