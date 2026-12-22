using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Ecommerce.Infrastructure.Services;

public class CitiesAndDistrictsProvider : ICitiesAndDistrictsProvider
{
    public List<City> Cities { get; }

    public CitiesAndDistrictsProvider(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
    {
        var configuredPath = configuration["CitiesAndDistrictsPath"];
        if (string.IsNullOrWhiteSpace(configuredPath))
            throw new ArgumentException("'CitiesAndDistrictsPath' is not configured.");

        var fullPath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(webHostEnvironment.ContentRootPath, configuredPath);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Cities and districts file not found at '{fullPath}'.", fullPath);

        var json = File.ReadAllText(fullPath);
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException($"{fullPath} is empty or unusable.");

        Cities = JsonConvert.DeserializeObject<List<City>>(json) ?? new List<City>();
    }

    public City? GetCity(int id) => Cities.FirstOrDefault(x => x.Id == id);

    public District? GetDistrict(int id) => Cities.SelectMany(x => x.Districts).FirstOrDefault(x => x.Id == id);
}
