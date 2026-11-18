//using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow.CopyAnalysis;
#if NET8_0
using MySqlConnector;
#endif

using Microsoft.Data.Sqlite;
using System.Data;
using System.Data.Common;

namespace HomeCentral.Services;

public class DatabaseServicecs
{
    public DatabaseServicecs()
    {
    }
    public async Task<List<string>> CopyFromMariaDb(string source, string destination)
    {

        List<string> result = new List<string>();
#if NET8_0
        ///string sqInsertString = "";
        string sqInsertStringFront = "";
        string sqInsertStringBack = "";
        //SqliteCommand dbInsertCmd = null;

        result.Add("Initializing database copy from MariaDB to SQLite...");
        await using var mariadbConnection = new MySqlConnection(source);
        await using var sqliteConnection = new SqliteConnection(destination);

        await mariadbConnection.OpenAsync();
        await sqliteConnection.OpenAsync();
        MySqlCommand DbSourceCmd = new MySqlCommand("SELECT * FROM HomeTexts", mariadbConnection);
        var  dbSourceData = await DbSourceCmd.ExecuteReaderAsync();        
        var dbSourceSchema =  dbSourceData.GetSchemaTable();
        List<string> fields = new();
        List<string> values = new();
        foreach (var field in dbSourceData.GetColumnSchema())
        {
            if (field.IsAutoIncrement==false)
            {
                fields.Add(field.ColumnName);
                values.Add($"@{field.ColumnName}");
            }            
        }
        sqInsertStringFront = string.Join(",", fields);
        sqInsertStringBack = string.Join(",", values);
        string SqInsertString = $"INSERT INTO HomeTexts ({sqInsertStringFront}) VALUES ({sqInsertStringBack})";
        var dbInsertCmd = new SqliteCommand(SqInsertString, sqliteConnection);
        bool  data = dbSourceData.Read();
        
        while (data == true)
        {
            List<SqliteParameter> parameters = new();
            dbInsertCmd.Parameters.Clear();
            foreach (var field in  dbSourceData.GetColumnSchema())
            {
                if (field.IsAutoIncrement ==false)
                {
                    parameters.Add(new SqliteParameter(field.ColumnName, dbSourceData.GetValue(field.ColumnName)));
                }
                
            }
            dbInsertCmd.Parameters.AddRange(parameters.ToArray());
            dbInsertCmd.ExecuteNonQuery();
            data = dbSourceData.Read();
        }
#endif
        return result;
    }   
}
