using MeXtream.Hub.Data;
using Microsoft.EntityFrameworkCore;

namespace MeXtream.Hub.Tests;

public sealed class HubDbContextContractTests
{
    [Fact]
    public void Model_MapsSchemaMigrationsContract()
    {
        var options = new DbContextOptionsBuilder<HubDbContext>()
            .UseInMemoryDatabase($"mextream-model-{Guid.NewGuid():N}")
            .Options;
        using var context = new HubDbContext(options);

        var entity = context.Model.FindEntityType(typeof(SchemaMigration));
        Assert.NotNull(entity);
        Assert.Equal("schema_migrations", entity.GetTableName());
        var id = entity.FindProperty(nameof(SchemaMigration.Id));
        Assert.NotNull(id);
        Assert.Equal("id", id.GetColumnName());
        var appliedAt = entity.FindProperty(nameof(SchemaMigration.AppliedAt));
        Assert.NotNull(appliedAt);
        Assert.Equal("aplicada_en", appliedAt.GetColumnName());
    }
}
