using Umbraco.Cms.Infrastructure.Migrations;

namespace Umbraco.Cms.Search.Core.Persistence.Migration;

/// <summary>
/// Adds the index that documents are looked up by to tables created before it was part of <see cref="IndexDocumentDto"/>.
/// </summary>
public class AddIndexDocumentKeyPublishedIndex : AsyncMigrationBase
{
    public AddIndexDocumentKeyPublishedIndex(IMigrationContext context)
        : base(context)
    {
    }

    protected override Task MigrateAsync()
    {
        if (IndexExists(Constants.Persistence.IndexDocumentKeyPublishedIndexName) == false)
        {
            CreateIndex<IndexDocumentDto>(Constants.Persistence.IndexDocumentKeyPublishedIndexName);
        }

        return Task.CompletedTask;
    }
}
