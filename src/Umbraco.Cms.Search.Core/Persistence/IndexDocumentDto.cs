using NPoco;
using Umbraco.Cms.Infrastructure.Persistence.DatabaseAnnotations;

namespace Umbraco.Cms.Search.Core.Persistence;

[TableName(Constants.Persistence.IndexDocumentTableName)]
[PrimaryKey("id")]
[ExplicitColumns]
public class IndexDocumentDto
{
    [Column("id")]
    [PrimaryKeyColumn(AutoIncrement = true)]
    public int Id { get; set; }

    [Column("key")]
    [Index(IndexTypes.NonClustered, Name = Constants.Persistence.IndexDocumentKeyPublishedIndexName, ForColumns = "key,published")]
    public required Guid Key { get; set; }

    [Column("published")]
    public required bool Published { get; set; }

    [Column("fields")]
    public required byte[] Fields { get; set; }

    [Column(Constants.Persistence.IndexDocumentContentUpdateDateTicksColumnName)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public long? ContentUpdateDateTicks { get; set; }
}
