namespace Umbraco.Cms.Search.Provider.Examine.Models.Searching.Filtering;

public record FilterRange<T>(T MinValue, T MaxValue)
    where T : struct
{
}
