using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    internal class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
    {
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            builder.HasKey(x => x.TaskId);
            builder.Property(b => b.TaskDate)
                .IsRequired();
            builder.Property(b => b.TaskName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(b => b.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);
        }
    }
}
