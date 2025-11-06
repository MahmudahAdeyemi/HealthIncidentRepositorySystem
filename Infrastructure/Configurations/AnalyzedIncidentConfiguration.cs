using System.Text.Json;
using Domain.Entities;
using Domain.Enum;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Configurations;

public class AnalyzedIncidentConfiguration : IEntityTypeConfiguration<AnalyzedIncident>
{
    public void Configure(EntityTypeBuilder<AnalyzedIncident> builder)
    {
        builder.ToTable("AnalyzedIncidents");

        builder.HasKey(ai => ai.Id);

        builder.Property(ai => ai.Report)
            .IsRequired();

        builder.Property(ai => ai.ConfidentLevel)
            .IsRequired();

        builder.Property(ai => ai.Disease)
            .IsRequired()
            .HasMaxLength(200);
    }
}