using Umbraco.Cms.Infrastructure.Migrations;

namespace Umbraco.Cms.Search.Core.Persistence.Migration;

/// <summary>
/// Adds the column that stamps each stored document with the update date of the content it was collected from,
/// to tables created before it was part of <see cref="IndexDocumentDto"/>. Existing rows are left unstamped,
/// so they are treated as stale and collected again the next time they are needed.
/// </summary>
public class AddIndexDocumentContentUpdateDateColumn : AsyncMigrationBase
{
    public AddIndexDocumentContentUpdateDateColumn(IMigrationContext context)
        : base(context)
    {
    }

    protected override Task MigrateAsync()
    {
        if (ColumnExists(Constants.Persistence.IndexDocumentTableName, Constants.Persistence.IndexDocumentContentUpdateDateTicksColumnName) == false)
        {
            AddColumn<IndexDocumentDto>(Constants.Persistence.IndexDocumentContentUpdateDateTicksColumnName);
        }

        return Task.CompletedTask;
    }
}
