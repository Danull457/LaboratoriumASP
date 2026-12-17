using Lab_APP.Areas.Gravity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Lab_APP.Areas.Gravity.Controllers;

[Area("Gravity")]


public class PublisherReportController : Controller
{
    [HttpGet]
    public IActionResult Merge()
    {
        var publishers = new List<PublisherReport>();

        string connectionString = _configuration.GetConnectionString("Gravity")!;

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT publisher_id, publisher_name FROM publisher";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                publishers.Add(new PublisherReport
                {
                    PublisherId = reader.GetInt32(0),
                    PublisherName = reader.GetString(1)
                });
            }
        }

        return View(publishers);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Merge(int sourceId, int targetId)
    {
        if (sourceId == targetId)
        {
            TempData["ErrorMessage"] = "Wybierz dwóch różnych wydawców.";
            return RedirectToAction(nameof(Merge));
        }

        string connectionString = _configuration.GetConnectionString("Gravity")!;

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string updateSql =
                    "UPDATE book SET publisher_id = @targetId WHERE publisher_id = @sourceId";

                using (var command = new SqliteCommand(updateSql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@targetId", targetId);
                    command.Parameters.AddWithValue("@sourceId", sourceId);
                    command.ExecuteNonQuery();
                }

                string deleteSql =
                    "DELETE FROM publisher WHERE publisher_id = @sourceId";

                using (var command = new SqliteCommand(deleteSql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@sourceId", sourceId);

                    if (command.ExecuteNonQuery() == 0)
                        throw new Exception("Nie znaleziono wydawcy.");
                }

                transaction.Commit();

                TempData["SuccessMessage"] = "Wydawcy zostali połączeni.";
            }
            catch (Exception)
            {
                transaction.Rollback();
                TempData["ErrorMessage"] = "Nie udało się połączyć wydawców.";
            }
        }

        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult Index()
    {
        var publishers = new List<PublisherReport>();

        string connectionString =
            _configuration.GetConnectionString("Gravity");

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT p.publisher_id, p.publisher_name,
                   COUNT(b.book_id) AS BookCount
            FROM publisher p
            LEFT JOIN book b ON p.publisher_id = b.publisher_id
            GROUP BY p.publisher_id, p.publisher_name
            ORDER BY p.publisher_name;
        ";

            using (var command = new SqliteCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    publishers.Add(new PublisherReport
                    {
                        PublisherId = reader.GetInt32(0),
                        PublisherName = reader.GetString(1),
                        BookCount = reader.GetInt32(2)
                    });
                }
            }
        }

        return View(publishers);
    }
    private readonly IConfiguration _configuration;

    public PublisherReportController(IConfiguration configuration)
    {
        _configuration = configuration;
    }
}