using FailSafeWeatherMonitor.Data;
using Spectre.Console;

namespace FailSafeWeatherMonitor.Models;

public record TemperatureStatistics(double Max, double Min, double Average);

