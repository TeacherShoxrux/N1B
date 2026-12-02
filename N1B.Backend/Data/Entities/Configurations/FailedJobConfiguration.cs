using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Configurations;

public class FailedJobConfiguration : IEntityTypeConfiguration<FailedJob>
{
    public void Configure(EntityTypeBuilder<FailedJob> builder)
    {
        builder.ToTable("failed_jobs");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(x => x.Connection)
            .HasColumnName("connection")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.Queue)
            .HasColumnName("queue")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.Payload)
            .HasColumnName("payload")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.Exception)
            .HasColumnName("exception")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.FailedAt)
            .HasColumnName("failed_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();
    }
}