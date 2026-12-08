using System.Text;
using DatabaseCrudUtility;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

string connectionString = AppSettings.GetConnectionString();
var app = new ConsoleApp(connectionString);

await app.RunAsync();