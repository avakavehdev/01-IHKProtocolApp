namespace Kvno.ProtokollApp.DL.Database.Configuration;

public class CacheConfiguration(IOptions<SqlServerCacheOptions> options) : IEntityTypeConfiguration<Cache>
{
    private readonly SqlServerCacheOptions _options = options.Value;

    public void Configure(EntityTypeBuilder<Cache> builder)
    {
        builder.ToTable(name: _options.TableName ?? "Cache", schema: _options.SchemaName);

        builder.HasIndex(e => e.ExpiresAtTime);

        builder.Property(e => e.Id)
            .IsRequired()
            .HasMaxLength(449);

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Value).IsRequired();
    }
}
