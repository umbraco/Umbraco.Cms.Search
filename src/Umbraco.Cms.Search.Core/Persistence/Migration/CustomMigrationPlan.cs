using Umbraco.Cms.Core.Packaging;

namespace Umbraco.Cms.Search.Core.Persistence.Migration;

public class CustomPackageMigrationPlan : PackageMigrationPlan
{
    public CustomPackageMigrationPlan() : base("Umbraco CMS Search")
    {
    }

    protected override void DefinePlan()
    {
        To<CustomPackageMigration>(new Guid("4FD681BE-E27E-4688-922B-29EDCDCB8A49"));
        To<AddIndexDocumentKeyPublishedIndex>(new Guid("8C2E6F0A-3B7D-4E51-9A64-2D1F5C8B7E93"));
        To<AddIndexDocumentContentUpdateDateColumn>(new Guid("D4B9A1E7-6C2F-4F83-8E15-7A3C9B0D2F64"));
    }
}
