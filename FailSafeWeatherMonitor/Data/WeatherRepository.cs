using FailSafeWeatherMonitor.Models;
using Microsoft.EntityFrameworkCore;

namespace FailSafeWeatherMonitor.Data;

public class WeatherRepository(WeatherDbContext _db)
{
    public async Task<int> AddNewAsync(List<WeatherDataPoint> points)
    {
        var existingKeys = (await _db.WeatherDataPoints
                .Select(w => new { w.StationName, w.Timestamp })
                .ToListAsync())
            .Select(key => (key.StationName, key.Timestamp))
            .ToHashSet();

        List<WeatherDataPoint> newPoints = points
            .Where(point => existingKeys.Add((point.StationName, point.Timestamp)))
            .ToList();

        await _db.WeatherDataPoints.AddRangeAsync(newPoints);
        await _db.SaveChangesAsync();

        return newPoints.Count;
    }

    public async Task<List<string>> GetStationNamesAsync()
    {
        return await _db.WeatherDataPoints
            .Select(w => w.StationName)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync();
    }

    public async Task<List<WeatherDataPoint>> GetMeasurementsAsync(string stationName)
    {
        return await _db.WeatherDataPoints
            .AsNoTracking()
            .Where(w => w.StationName == stationName)
            .OrderBy(w => w.Timestamp)
            .ToListAsync();
    }

    public async Task<TemperatureStatistics> GetTemperatureStatisticsAsync(string stationName)
    {
        var measurements = _db.WeatherDataPoints.Where(w => w.StationName == stationName);

        double max = await measurements.MaxAsync(w => w.Temperature);
        double min = await measurements.MinAsync(w => w.Temperature);
        double average = await measurements.AverageAsync(w => w.Temperature);

        return new TemperatureStatistics(max, min, average);
    }
}