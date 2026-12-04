using Umbraco.Cms.Search.Core.Models.Indexing;

namespace Umbraco.Cms.Search.Core.Models.Persistence;

public class IndexDocument
{
    public required Guid Key { get; init; }

    public required IndexField[] Fields { get; init; }

    public required bool Published { get; init; }

    /// <summary>
    /// The update date of the content the fields were collected from. An entry whose update date differs from the content's is stale.
    /// </summary>
    public DateTime? ContentUpdateDate { get; init; }
}
