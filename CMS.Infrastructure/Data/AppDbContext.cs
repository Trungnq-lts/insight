using CMS.Core.Entities;
using CMS.Core.Entities.Chat;
using CMS.Core.Entities.Media;
using CMS.Core.Entities.Messages;
using CMS.Core.Entities.TaskManagement;
using CMS.Core.Entities.ThiDau;
using CMS.Core.Entities.VideoPlayer;
using CMS.Core.Interfaces;
using CMS.Core.SharedKernel;
using CMS.Infrastructure.Data.Config;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

//add-migration -Context AppDbContext
namespace CMS.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string, IdentityUserClaim<string>,
        ApplicationUserRole, IdentityUserLogin<string>,
        IdentityRoleClaim<string>, IdentityUserToken<string>>
    {
        private readonly IDomainEventDispatcher _dispatcher;
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventDispatcher dispatcher)
               : base(options)
        {
            _dispatcher = dispatcher;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseLazyLoadingProxies();
        }
        #region Core
        public DbSet<BaiTap> BaiTap { get; set; }
        public DbSet<ChiTietMonHoc> ChiTietMonHoc { get; set; }
        public DbSet<ChiTietTepLam> ChiTietTepLam { get; set; }
        public DbSet<DangKyHoc> DangKyHoc { get; set; }
        public DbSet<DiemDanhHocVien> DiemDanhHocVien { get; set; }
        public DbSet<HocVien> HocVien { get; set; }
        public DbSet<KhoaHoc> KhoaHoc { get; set; }
        public DbSet<KhoaMonHoc> KhoaMonHoc { get; set; }
        public DbSet<LamBaiTap> LamBaiTap { get; set; }
        public DbSet<LichHoc> LichHoc { get; set; }
        public DbSet<MonHoc> MonHoc { get; set; }
        public DbSet<MucThongTin> MucThongTin { get; set; }
        public DbSet<TepYeuCau> TepYeuCau { get; set; }
        public DbSet<ThongTin> ThongTin { get; set; }
        public DbSet<Core.Entities.TuongTac> TuongTac { get; set; }
        public DbSet<TienDoHoc> TienDoHoc { get; set; }
        public DbSet<TrungTam> TrungTam { get; set; }
        public DbSet<TruongDaiHoc> TruongDaiHoc { get; set; }
        public DbSet<TinhThanh> TinhThanh { get; set; }
        public DbSet<QuanHuyen> QuanHuyen { get; set; }
        public DbSet<XaPhuong> XaPhuong { get; set; }
        public DbSet<FileUpload> FileUpload { get; set; }
        public DbSet<BlackApp> BlackApps { get; set; }
        public DbSet<PlexAccount> PlexAccounts { get; set; }
        public DbSet<VideoPlayerVersion> VideoPlayerVersions { get; set; }
        public DbSet<VideoSession> VideoSessions { get; set; }
        public DbSet<VideoBaiGiang> VideoBaiGiang { get; set; }
        public DbSet<LoaiHocLieu> LoaiHocLieu { get; set; }
        public DbSet<HocLieuChiTietMon> HocLieuChiTietMon { get; set; }
        public DbSet<LinkVideoBaiGiang> LinkVideoBaiGiang { get; set; }
        public DbSet<GoogleAppApi> GoogleAppApi { get; set; }
        public DbSet<DotTuyenSinh> DotTuyenSinh { get; set; }
        public DbSet<LopHoc> LopHoc { get; set; }
        public DbSet<Core.Entities.TrangThai> TrangThai { get; set; }
        public DbSet<TrangThaiHocVien> TrangThaiHocVien { get; set; }
        public DbSet<DanhGiaBaiTap> DanhGiaBaiTap { get; set; }
        public DbSet<GoiChuongTrinh> GoiChuongTrinh { get; set; }
        public DbSet<GoiKhoaHoc> GoiKhoaHoc { get; set; }
        public DbSet<LichSuTruyCap> LichSuTruyCap { get; set; }
        public DbSet<PhanCongTroGiang> PhanCongTroGiang { get; set; }
        #endregion
        #region Social
        public DbSet<TaiKhoanMXH> TaiKhoanMXH { get; set; }
        public DbSet<BaiVietMXH> BaiVietMXH { get; set; }
        public DbSet<BinhLuanBaiVietMXH> BinhLuanBaiVietMXH { get; set; }
        public DbSet<CamXucBaiVietMXH> CamXucBaiVietMXH { get; set; }
        public DbSet<CamXucBinhLuanMXH> CamXucBinhLuanMXH { get; set; }
        #endregion
        #region Commons
        //public DbSet<ScheduleTask> ScheduleTasks { get; set; }
        //public DbSet<ScheduleTaskHistory> ScheduleTaskHistories { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<EmailAccount> EmailAccounts { get; set; }
        public DbSet<MessageTemplate> MessageTemplate { get; set; }
        public DbSet<NewsLetterSubscription> NewsLetterSubscriptions { get; set; }
        public DbSet<QueuedEmail> QueuedEmails { get; set; }
        public DbSet<QueuedEmailAttachment> QueuedEmailAttachments { get; set; }

        public DbSet<MediaFile> MediaFiles { get; set; }
        public DbSet<MediaFolder> MediaFolders { get; set; }
        public DbSet<MediaStorage> MediaStorages { get; set; }
        #endregion
        #region Khao sat
        public DbSet<DeThi> DeThi { get; set; }
        public DbSet<LinhVucThi> LinhVucThi { get; set; }
        public DbSet<CauHoi> CauHoi { get; set; }
        public DbSet<ChiTietDeThi> ChiTietDeThi { get; set; }
        public DbSet<DangCauHoi> DangCauHoi { get; set; }
        public DbSet<KhoCauHoi> KhoCauHoi { get; set; }
        public DbSet<DapAnCauHoi> DapAnCauHoi { get; set; }
        public DbSet<BaiThi> BaiThi { get; set; }
        public DbSet<ChiTietBaiThi> ChiTietBaiThi { get; set; }
        public DbSet<MucDo> MucDo { get; set; }
        public DbSet<HienThiDeThi> HienThiDeThi { get; set; }
        public DbSet<NguonDeThi> NguonDeThi { get; set; }
        public DbSet<CauHinhDoKho> CauHinhDoKho { get; set; }
        #endregion
        #region Chat messges
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatMessageParticipantState> ChatMessageParticipantStates { get; set; }
        #endregion
        #region TaskManagement
        public DbSet<DuAn> DuAn { get; set; }
        public DbSet<TrangThaiDuAn> TrangThaiDuAn { get; set; }
        public DbSet<Core.Entities.TaskManagement.TrangThai> TrangThaiTask { get; set; }
        public DbSet<Quyen> Quyen { get; set; }
        public DbSet<LichSuChiTietCongViec> LichSuChiTietCongViec { get; set; }
        public DbSet<QuyenDuAn> QuyenDuAn { get; set; }
        public DbSet<CongViec> CongViec { get; set; }
        public DbSet<ChiTietCongViec> ChiTietCongViec { get; set; }
        public DbSet<ThanhVienDuAn> ThanhVienDuAn { get; set; }
        public DbSet<PhanViec> PhanViec { get; set; }
        public DbSet<BaoCao> BaoCao { get; set; }
        public DbSet<Core.Entities.TaskManagement.LoaiCongViec> LoaiCongViecTask { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TagCongViec> TagCongViec { get; set; }
        #endregion
        #region Marketing Tools
        public DbSet<MauTinNhan> MauTinNhan { get; set; }
        public DbSet<TinNhan> TinNhan { get; set; }
        public DbSet<NguoiDungQuanTam> NguoiDungQuanTam { get; set; }
        #endregion
        #region Ver2.0
        public DbSet<NhanVienTrungTam> NhanVienTrungTam { get; set; }
        public DbSet<HocVienCongViec> HocVienCongViec { get; set; }
        public DbSet<DanhGiaHocPhan> DanhGiaHocPhan { get; set; }
        public DbSet<MauCanhBao> MauCanhBao { get; set; }
        public DbSet<TapTrung> TapTrung { get; set; }
        public DbSet<ChiuKho> ChiuKho { get; set; }
        public DbSet<DamMe> DamMe { get; set; }
        public DbSet<TuHoc> TuHoc { get; set; }
        public DbSet<GioGiac> GioGiac { get; set; }
        public DbSet<TocDo> TocDo { get; set; }
        public DbSet<MaNguon> MaNguon { get; set; }
        public DbSet<TuDuy> TuDuy { get; set; }
        public DbSet<HopTac> HopTac { get; set; }
        public DbSet<KhaNangTuongTac> KhaNangTuongTac { get; set; }
        public DbSet<SuPham> SuPham { get; set; }
        public DbSet<DanhGiaHocVien> DanhGiaHocVien { get; set; }
        public DbSet<CanhCao> CanhCao { get; set; }
        public DbSet<LoaiCanhCao> LoaiCanhCao { get; set; }
        public DbSet<ChatBot> ChatBot { get; set; }
        public DbSet<ConversationData> ConversationData { get; set; }
        public DbSet<ChatBotFeedBack> ChatBotFeedBack { get; set; }
        public DbSet<DanhGiaLamBaiTap> DanhGiaLamBaiTap { get; set; }
        public DbSet<ThanhTich> ThanhTich { get; set; }
        public DbSet<NgonNguLapTrinh> NgonNguLapTrinh { get; set; }
        public DbSet<ThanhTichGiaiDau> ThanhTichGiaiDau { get; set; }
        public DbSet<NgonNguDau> NgonNguDau { get; set; }
        public DbSet<CapDoBaiDau> CapDoBaiDau { get; set; }
        public DbSet<TheThucThiDau> TheThucThiDau { get; set; }
        public DbSet<GiaiDau> GiaiDau { get; set; }
        public DbSet<BaiDau> BaiDau { get; set; }
        public DbSet<TestCase> TestCase { get; set; }
        public DbSet<LuatTinhDiem> LuatTinhDiem { get; set; }
        public DbSet<VongDau> VongDau { get; set; }
        public DbSet<BaiThiDau> BaiThiDau { get; set; }
        public DbSet<DuVongDau> DuVongDau { get; set; }
        public DbSet<BaiLam> BaiLam { get; set; }
        public DbSet<ChayTestCase> ChayTestCase { get; set; }
        public DbSet<DangKyThiDau> DangKyThiDau { get; set; }
        public DbSet<DoiThu> DoiThu { get; set; }
        public DbSet<EloRank> EloRank { get; set; }
        public DbSet<LichSuThiDau> LichSuThiDau { get; set; }
        public DbSet<CodeMau> CodeMau { get; set; }
        public DbSet<ThanhTichDatDuoc> ThanhTichDatDuoc { get; set; }
        public DbSet<Argument> Argument { get; set; }
        public DbSet<CapDoTestCase> CapDoTestCase { get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new LamBaiTapConfiguration());
            modelBuilder.Entity<ApplicationUserRole>(userRole =>
            {
                userRole.HasKey(ur => new { ur.UserId, ur.RoleId });

                userRole.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();

                userRole.HasOne(ur => ur.User)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();
            });
            modelBuilder.Entity<ChatMessage>(chatMessage =>
            {
                chatMessage.HasOne(x => x.Creator)
                    .WithMany(r => r.ChatMessages)
                    .HasForeignKey(ur => ur.CreatorId)
                    .OnDelete(DeleteBehavior.Restrict);
                chatMessage.HasMany(x => x.ChatMessageParticipantStates)
                    .WithOne(r => r.ChatMessage)
                    .HasForeignKey(ur => ur.ChatMessageId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Participant>(participant =>
            {
                participant.HasOne(x => x.HocVien)
                    .WithMany(r => r.Participants)
                    .HasPrincipalKey(x => x.Account)
                    .HasForeignKey(ur => ur.Account)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<TienDoHoc>(tienDoHoc =>
            {
                tienDoHoc.HasOne(x => x.HocVien)
                    .WithMany(r => r.TienDoHoc)
                    .HasForeignKey(ur => ur.HocVienId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<BaiThi>(baiThi =>
            {
                baiThi.HasOne(x => x.HocVien)
                    .WithMany(r => r.BaiThis)
                    .HasPrincipalKey(x => x.Account)
                    .HasForeignKey(ur => ur.TaiKhoan)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<GiamSatDiemDanh>(x =>
            {
                x.HasIndex(x => x.NgayDiemDanh).IsUnique();
            });
            modelBuilder.Entity<HocVien>(hocVien =>
            {
                hocVien.HasMany(x => x.PhanCongTroGiangs)
                    .WithOne(r => r.HocVien)
                    .HasForeignKey(ur => ur.HocVienId)
                    .OnDelete(DeleteBehavior.Restrict);
                hocVien.HasMany(x => x.PhanCongHocViens)
                    .WithOne(r => r.TroGiang)
                    .HasForeignKey(ur => ur.TroGiangId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<LamBaiTap>(lamBaiTap =>
            {
                lamBaiTap.HasMany(x => x.DanhGiaLamBaiTap)
                    .WithOne(r => r.LamBaiTap)
                    .HasForeignKey(ur => ur.LamBaiTapId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<VongDau>(vongDau =>
            {
                vongDau.HasMany(x => x.BaiThiDau)
                    .WithOne(r => r.VongDau)
                    .HasForeignKey(ur => ur.VongDauID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<TestCase>(testCase =>
            {
                testCase.HasMany(x => x.ChayTestCase)
                    .WithOne(r => r.TestCase)
                    .HasForeignKey(ur => ur.TestCaseID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<NgonNguLapTrinh>(ngonNguLapTrinh =>
            {
                ngonNguLapTrinh.HasMany(x => x.CodeMau)
                    .WithOne(r => r.NgonNguLapTrinh)
                    .HasForeignKey(ur => ur.NgonNguLapTrinhID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
        private void Dispatch()
        {
            // ignore events if no dispatcher provided
            if (_dispatcher == null) return;
            // dispatch events only if save was successful
            var entitiesWithEvents = ChangeTracker.Entries<BaseEntity>()
                .Select(e => e.Entity)
                .Where(e => e.Events.Any())
                .ToArray();

            foreach (var entity in entitiesWithEvents)
            {
                var events = entity.Events.ToArray();
                entity.Events.Clear();
                foreach (var domainEvent in events)
                {
                    _dispatcher.Dispatch(domainEvent);
                }
            }

        }
        public override int SaveChanges()
        {
            int result = base.SaveChanges();
            Dispatch();
            return result;
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            int result = await base.SaveChangesAsync();

            Dispatch();

            return result;
        }
    }
}
