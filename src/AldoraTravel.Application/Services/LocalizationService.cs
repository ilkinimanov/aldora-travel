using AldoraTravel.Domain.Interfaces;
using Microsoft.Extensions.Localization;

namespace AldoraTravel.Application.Services;

public class LocalizationService : ILocalizationService
{
    private readonly IStringLocalizer _localizer;
    public LocalizationService(IStringLocalizer localizer)
    {
        _localizer = localizer;
    }

    public string GetValue(string key)
    {
        return _localizer[key].Value;
    }
}
