using System.Text.Json;
using Domain.Entities;
using Domain.Enum;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Configurations;

public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("Incidents");

        builder.HasKey(x => x.Id);

        builder.Property(i => i.Type)
            .HasConversion<EnumToStringConverter<ReportType>>()
            .IsRequired();
        builder.Property(i => i.Status)
            .HasConversion<EnumToStringConverter<IncidentStatus>>()
            .IsRequired();
        builder.Property(x => x.Notes)
            .HasMaxLength(int.MaxValue)
            .IsRequired(false);
        builder.Property(i => i.MediaUrl)
            .IsRequired()
            .HasMaxLength(1000);
        builder.Property(i => i.Name)
            .HasMaxLength(1000);
        builder.Property(i => i.Description)
            .HasMaxLength(1000);
        builder.Property(i => i.Symptoms)
            .HasMaxLength(1000)
            .IsRequired(true);
        builder.Property(i => i.DeviceToken)
            .IsRequired(true);
        builder.Property(i => i.Coordinate)
            .HasConversion(
                v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                v => JsonSerializer.Deserialize<Coordinate>(v, new JsonSerializerOptions())
            )
            .HasColumnType("jsonb");
    }
}