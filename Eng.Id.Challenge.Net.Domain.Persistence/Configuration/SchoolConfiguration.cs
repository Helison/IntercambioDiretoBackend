using Eng.Id.Challenge.Net.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Eng.Id.Challenge.Net.Domain.Persistence.Configuration
{
    public class SchoolConfiguration : IEntityTypeConfiguration<School>
    {
        public void Configure(EntityTypeBuilder<School> builder)
        {
            builder
               .Property(e => e.WhyPayFromID)
               .HasConversion(
                   v => string.Join('&', v),
                   v => v.Split('&', StringSplitOptions.RemoveEmptyEntries));

            builder
                .Property(e => e.WhyStudyAtThisSchool)
                .HasConversion(
                    v => string.Join('&', v),
                    v => v.Split('&', StringSplitOptions.RemoveEmptyEntries));

            builder
                .Property(e => e.ImagesUrl)
                .HasConversion(
                    v => string.Join('&', v),
                    v => v.Split('&', StringSplitOptions.RemoveEmptyEntries));
        }
    }
}