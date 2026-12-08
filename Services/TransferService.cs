using System.IO;
using System.Transactions;
using Microsoft.Data.Sqlite;
using Wiremit.Models;

namespace Wiremit.Services;

public class TransferService()
{
    IConfigurationRoot config;
    string dbpath;

    public void initialiaseDatabase()
    {
        config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", false, true)
            .AddEnvironmentVariables()
            .Build();

        dbpath = Path.Combine(Directory.GetCurrentDirectory(), "wiremit.db");
        using (File.Create(dbpath, 4096, FileOptions.Asynchronous))
            ;

        string schemaScript = config.GetValue<string>("Files:schema_script");
        string queriesScript = config.GetValue<string>("Files:queries_script");

        using StreamReader sr = new StreamReader(schemaScript);
        string script = sr.ReadToEnd();

        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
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

    public async Task Transfer(Wiremit.Models.Transaction transaction)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = $"""
                    INSERT INTO transfers
                    VALUES($id, $customer_id, $recipient_id, $amount, $fee, $total, $status, $created_at);
                """;

            command.Parameters.AddWithValue("$id", transaction.id);
            command.Parameters.AddWithValue("$customer_id", transaction.customerId);
            command.Parameters.AddWithValue("$recipient_id", transaction.recipientId);
            command.Parameters.AddWithValue("$amount", transaction.amount);
            command.Parameters.AddWithValue("$fee", transaction.fee);
            command.Parameters.AddWithValue("$total", transaction.total);
            command.Parameters.AddWithValue("$status", transaction.status);
            command.Parameters.AddWithValue("$created_at", transaction.createdAt);

            int rows = command.ExecuteNonQuery();
            Console.WriteLine($"Affected rows: {rows}");
        }
        catch (SqliteException e)
        {
            Console.WriteLine(e);
        }
    }

    public async Task<bool> GetCustomer(long id)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                @$"
                SELECT * FROM customers
                WHERE id = {id};
            ";

            using var reader = command.ExecuteReader();

            return reader.HasRows;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public async Task<bool> GetCustomerAndRecipient(Transfer transfer)
    {
        try
        {
            using var connection = new SqliteConnection($"Filename={dbpath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                @$"
                SELECT customer_id FROM recipients
                WHERE id = {transfer.recipientId} AND customer_id = {transfer.customerId};
            ";

            using var reader = command.ExecuteReader();

            return reader.HasRows;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
}
