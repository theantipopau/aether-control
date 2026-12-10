using System.Globalization;
using AetherControl.Core.Enums;
using AetherControl.Core.Models;
using Microsoft.Data.Sqlite;

namespace AetherControl.Data.Repositories;

public sealed class HistoryRepository(SqliteConnectionFactory connectionFactory)
{
    private const string IsoFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

    public async Task InsertAsync(IReadOnlyList<SensorSample> samples, CancellationToken ct = default)
    {
        if (samples.Count == 0)
        {
            return;
        }

        await using var connection = await connectionFactory.CreateConnectionAsync(ct).ConfigureAwait(false);
        await using var transaction = connection.BeginTransaction();

        // One prepared statement with re-bound parameters, not one command per sample — the
        // statement is compiled once and SQLite reuses the query plan for all 15 rows.
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO sensor_history (timestamp_utc, metric, value) VALUES ($ts, $metric, $value);";
        var ts = command.CreateParameter();
        ts.ParameterName = "$ts";
        command.Parameters.Add(ts);
        var metric = command.CreateParameter();
        metric.ParameterName = "$metric";
        command.Parameters.Add(metric);
        var value = command.CreateParameter();
        value.ParameterName = "$value";
        command.Parameters.Add(value);
        await command.PrepareAsync(ct).ConfigureAwait(false);

        foreach (var sample in samples)
        {
            ts.Value = sample.TimestampUtc.UtcDateTime.ToString(IsoFormat, CultureInfo.InvariantCulture);
            metric.Value = sample.Metric.ToString();
            value.Value = sample.Value;
            await command.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        await transaction.CommitAsync(ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<SensorSample>> QueryAsync(
        MetricKind metric,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        HistoryResolution resolution,
        CancellationToken ct = default)
    {
        await using var connection = await connectionFactory.CreateConnectionAsync(ct).ConfigureAwait(false);
        await using var command = connection.CreateCommand();

        // The History page's ranges are Daily (24 hours), Weekly (7 days) and Monthly (30 days).
        // The bucket size follows the range, not the enum name: a day needs hourly points, while a
        // week or month needs one point per day. The previous day/week/month buckets produced only
        // one or two points for the whole chart.
        var bucketExpression = resolution switch
        {
            HistoryResolution.Daily => "strftime('%Y-%m-%d %H', timestamp_utc)",
            HistoryResolution.Weekly => "strftime('%Y-%m-%d', timestamp_utc)",
            HistoryResolution.Monthly => "strftime('%Y-%m-%d', timestamp_utc)",
            _ => null
        };

        // Old rows already contain 0 for absent sensors. Filter them at read time too, so the
        // charts are correct without rewriting the user's recorded history.
        var zeroFilter = MetricReadings.ZeroIsReal(metric) ? string.Empty : "AND value > 0";

        if (bucketExpression is null)
        {
            command.CommandText = $"""
                SELECT timestamp_utc, value FROM sensor_history
                WHERE metric = $metric AND timestamp_utc BETWEEN $from AND $to {zeroFilter}
                ORDER BY timestamp_utc;
                """;
        }
        else
        {
            command.CommandText = $"""
                SELECT MIN(timestamp_utc) AS bucket_start, AVG(value) AS avg_value
                FROM sensor_history
                WHERE metric = $metric AND timestamp_utc BETWEEN $from AND $to {zeroFilter}
                GROUP BY {bucketExpression}
                ORDER BY bucket_start;
                """;
        }

        command.Parameters.AddWithValue("$metric", metric.ToString());
        command.Parameters.AddWithValue("$from", fromUtc.UtcDateTime.ToString(IsoFormat, CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$to", toUtc.UtcDateTime.ToString(IsoFormat, CultureInfo.InvariantCulture));

        var results = new List<SensorSample>();
        await using var reader = await command.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            results.Add(new SensorSample
            {
                TimestampUtc = DateTime.Parse(reader.GetString(0), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal),
                Metric = metric,
                Value = reader.GetDouble(1)
            });
        }

        return results;
    }

    public async Task PurgeOlderThanAsync(DateTimeOffset cutoffUtc, CancellationToken ct = default)
    {
        await using var connection = await connectionFactory.CreateConnectionAsync(ct).ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM sensor_history WHERE timestamp_utc < $cutoff;";
        command.Parameters.AddWithValue("$cutoff", cutoffUtc.UtcDateTime.ToString(IsoFormat, CultureInfo.InvariantCulture));
        await command.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }
}
