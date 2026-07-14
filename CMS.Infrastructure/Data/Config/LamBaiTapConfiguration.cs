using CMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Data.Config
{
    public class LamBaiTapConfiguration : IEntityTypeConfiguration<LamBaiTap>
    {
        public void Configure(EntityTypeBuilder<LamBaiTap> builder)
        {
            builder.ToTable("LamBaiTap");
            builder.HasKey(t => t.Id);
            builder.HasOne(t => t.BaiTap)
                .WithMany(t => t.LamBaiTap)
                .HasForeignKey(t => t.BaiTapId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.HocVien)
                .WithMany(t => t.LamBaiTap)
                .HasForeignKey(t => t.HocVienId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
