using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace CMS.Infrastructure.Migrations
{
    public partial class ver31 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BlackApps",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlackApps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Campaigns",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(nullable: true),
                    Subject = table.Column<string>(nullable: true),
                    Body = table.Column<string>(nullable: true),
                    CreatedOnUtc = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campaigns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(nullable: true),
                    Creator = table.Column<string>(nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    DeletedTime = table.Column<DateTime>(nullable: true),
                    AccountDelete = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DangCauHoi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangCauHoi = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangCauHoi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DangHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TienHocPhi = table.Column<int>(nullable: false),
                    TenDangHoc = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangHoc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DotTuyenSinh",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDotTuyenSinh = table.Column<string>(nullable: true),
                    TuNgay = table.Column<DateTime>(type: "Date", nullable: false),
                    DenNgay = table.Column<DateTime>(type: "Date", nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DotTuyenSinh", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(nullable: true),
                    DisplayName = table.Column<string>(nullable: true),
                    Host = table.Column<string>(nullable: true),
                    Port = table.Column<int>(nullable: false),
                    Username = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    EnableSsl = table.Column<bool>(nullable: false),
                    UseDefaultCredentials = table.Column<bool>(nullable: false),
                    Singnature = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileUpload",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(nullable: true),
                    FileType = table.Column<string>(nullable: true),
                    FileSize = table.Column<string>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    FileKey = table.Column<string>(nullable: true),
                    FileDescription = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoogleAppApi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppName = table.Column<string>(nullable: true),
                    ClientId = table.Column<string>(nullable: true),
                    ClientSecret = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoogleAppApi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhaoSat = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true),
                    ThoiGianKetThuc = table.Column<DateTime>(nullable: true),
                    HienThiSoThuTu = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhaoSat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiCongViec = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCongViec", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiHocLieu",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiHocLieu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiKyNang",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiKyNang = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiKyNang", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LyDoThamGia",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoiDungLyDo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LyDoThamGia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MediaFolders",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Slug = table.Column<string>(nullable: true),
                    CanDetectTracks = table.Column<bool>(nullable: false),
                    Metadata = table.Column<string>(nullable: true),
                    FilesCount = table.Column<int>(nullable: false),
                    Owner = table.Column<string>(nullable: true),
                    Deleted = table.Column<bool>(nullable: false),
                    IsPublic = table.Column<bool>(nullable: false),
                    IsProtected = table.Column<string>(nullable: true),
                    IsPrivate = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaFolders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediaFolders_MediaFolders_ParentId",
                        column: x => x.ParentId,
                        principalTable: "MediaFolders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MediaStorages",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaStorages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MessageTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(nullable: true),
                    To = table.Column<string>(maxLength: 500, nullable: false),
                    ReplyTo = table.Column<string>(maxLength: 500, nullable: true),
                    ModelTypes = table.Column<string>(maxLength: 500, nullable: true),
                    LastModelTree = table.Column<string>(nullable: true),
                    BccEmailAddresses = table.Column<string>(nullable: true),
                    Subject = table.Column<string>(nullable: true),
                    Body = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    EmailAccountId = table.Column<int>(nullable: false),
                    LimitedToStores = table.Column<bool>(nullable: false),
                    SendManually = table.Column<bool>(nullable: false),
                    Attachment1FileId = table.Column<int>(nullable: true),
                    Attachment2FileId = table.Column<int>(nullable: true),
                    Attachment3FileId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageTemplate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenMon = table.Column<string>(maxLength: 50, nullable: true),
                    KyHieu = table.Column<string>(maxLength: 20, nullable: true),
                    TiLeCanDat = table.Column<float>(nullable: false),
                    GioiThieu = table.Column<string>(nullable: true),
                    LinkIcon = table.Column<string>(nullable: true),
                    TrangThai = table.Column<bool>(nullable: false),
                    SoNgayHoanThanh = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHoc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MucThongTin",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenMuc = table.Column<string>(maxLength: 100, nullable: true),
                    Icon = table.Column<string>(nullable: true),
                    IsPublicCreate = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MucThongTin", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NewsLetterSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NewsLetterSubscriptionGuid = table.Column<Guid>(nullable: false),
                    Email = table.Column<string>(nullable: true),
                    Active = table.Column<bool>(nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(nullable: false),
                    StoreId = table.Column<int>(nullable: false),
                    WorkingLanguageId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsLetterSubscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDung",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoan = table.Column<string>(maxLength: 50, nullable: true),
                    MatKhau = table.Column<string>(maxLength: 50, nullable: true),
                    LoaiTaiKhoan = table.Column<int>(nullable: true),
                    TrangThai = table.Column<int>(nullable: true),
                    ThoiGianMoKhoa = table.Column<DateTime>(type: "Date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDung", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlexAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    AuthenticationToken = table.Column<string>(nullable: true),
                    ServerName = table.Column<string>(nullable: true),
                    AccessToken = table.Column<string>(nullable: true),
                    ServerFullUri = table.Column<string>(nullable: true),
                    IsDefault = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlexAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TinhThanh",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTinhThanh = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinhThanh", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrangThai",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTrangThai = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrangThai", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrungTam",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTrungTam = table.Column<string>(maxLength: 100, nullable: true),
                    DiaChi = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrungTam", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TruongDaiHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTruongDaiHoc = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruongDaiHoc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VanDePhongVan",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVanDe = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VanDePhongVan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VideoBaiGiang",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVideo = table.Column<string>(nullable: true),
                    ThoiLuong = table.Column<int>(nullable: false),
                    DefaultHostId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoBaiGiang", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VideoPlayerVersions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Version = table.Column<string>(nullable: true),
                    ReleaseDate = table.Column<DateTime>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    DownloadLink = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoPlayerVersions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(nullable: false),
                    ProviderKey = table.Column<string>(nullable: false),
                    ProviderDisplayName = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    RoleId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    LoginProvider = table.Column<string>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CauHoi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCauHoi = table.Column<string>(nullable: true),
                    MoTa = table.Column<string>(nullable: true),
                    TienTo = table.Column<string>(nullable: true),
                    HauTo = table.Column<string>(nullable: true),
                    DangCauHoiId = table.Column<int>(nullable: false),
                    GiaTriDapAn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CauHoi_DangCauHoi_DangCauHoiId",
                        column: x => x.DangCauHoiId,
                        principalTable: "DangCauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QueuedEmails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    From = table.Column<string>(nullable: true),
                    To = table.Column<string>(nullable: true),
                    ReplyTo = table.Column<string>(nullable: true),
                    CC = table.Column<string>(nullable: true),
                    Bcc = table.Column<string>(nullable: true),
                    Subject = table.Column<string>(nullable: true),
                    Body = table.Column<string>(nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    SentTries = table.Column<int>(nullable: false),
                    SentTime = table.Column<DateTime>(nullable: true),
                    EmailAccountId = table.Column<int>(nullable: false),
                    SendManually = table.Column<bool>(nullable: false),
                    Opened = table.Column<bool>(nullable: false),
                    OpenedTime = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QueuedEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QueuedEmails_EmailAccounts_EmailAccountId",
                        column: x => x.EmailAccountId,
                        principalTable: "EmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoanKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhaoSatId = table.Column<int>(nullable: false),
                    TaiKhoan = table.Column<string>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoanKhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiKhoanKhaoSat_KhaoSat_KhaoSatId",
                        column: x => x.KhaoSatId,
                        principalTable: "KhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MediaFiles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileKey = table.Column<Guid>(nullable: false),
                    FolderId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Alt = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    Extension = table.Column<string>(nullable: true),
                    MimeType = table.Column<string>(nullable: true),
                    MediaType = table.Column<string>(nullable: true),
                    Size = table.Column<int>(nullable: false),
                    PixelSize = table.Column<int>(nullable: true),
                    Metadata = table.Column<string>(nullable: true),
                    Width = table.Column<int>(nullable: true),
                    Height = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: false),
                    IsTransient = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Hidden = table.Column<bool>(nullable: false),
                    Version = table.Column<int>(nullable: false),
                    MediaStorageId = table.Column<int>(nullable: true),
                    Owner = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediaFiles_MediaFolders_FolderId",
                        column: x => x.FolderId,
                        principalTable: "MediaFolders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MediaFiles_MediaStorages_MediaStorageId",
                        column: x => x.MediaStorageId,
                        principalTable: "MediaStorages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoiCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiCongViecId = table.Column<int>(nullable: true),
                    TenGoiCongViec = table.Column<string>(maxLength: 200, nullable: true),
                    Account = table.Column<string>(maxLength: 50, nullable: true),
                    NgayHetHan = table.Column<DateTime>(type: "DateTime", nullable: true),
                    Gia = table.Column<float>(nullable: false),
                    CoNguoiNhan = table.Column<bool>(nullable: false),
                    NgayTao = table.Column<DateTime>(type: "DateTime", nullable: true),
                    NguoiDungId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoiCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoiCongViec_LoaiCongViec_LoaiCongViecId",
                        column: x => x.LoaiCongViecId,
                        principalTable: "LoaiCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoiCongViec_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuanHuyen",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinhThanhId = table.Column<int>(nullable: false),
                    TenQuanHuyen = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuanHuyen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuanHuyen_TinhThanh_TinhThanhId",
                        column: x => x.TinhThanhId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhoaHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrungTamId = table.Column<int>(nullable: true),
                    TenKhoa = table.Column<string>(nullable: true),
                    GioiThieu = table.Column<string>(nullable: true),
                    AnhDaiDien = table.Column<string>(nullable: true),
                    KyHieu = table.Column<string>(maxLength: 20, nullable: true),
                    HienThi = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoaHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KhoaHoc_TrungTam_TrungTamId",
                        column: x => x.TrungTamId,
                        principalTable: "TrungTam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CauHoiPhongVan",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VanDePhongVanId = table.Column<int>(nullable: true),
                    MonHocID = table.Column<int>(nullable: true),
                    CauHoi = table.Column<string>(nullable: true),
                    CauTraLoi = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoiPhongVan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CauHoiPhongVan_MonHoc_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CauHoiPhongVan_VanDePhongVan_VanDePhongVanId",
                        column: x => x.VanDePhongVanId,
                        principalTable: "VanDePhongVan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietMonHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MonHocId = table.Column<int>(nullable: false),
                    SoThuTuHoc = table.Column<int>(nullable: false),
                    TenChiTietMonHoc = table.Column<string>(maxLength: 50, nullable: true),
                    TongSoBaiTap = table.Column<int>(nullable: true),
                    TrangThai = table.Column<bool>(nullable: true),
                    SoBaiCanDat = table.Column<int>(nullable: true),
                    HocLieu = table.Column<string>(maxLength: 100, nullable: true),
                    VideoBaiGiangId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietMonHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietMonHoc_MonHoc_MonHocId",
                        column: x => x.MonHocId,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietMonHoc_VideoBaiGiang_VideoBaiGiangId",
                        column: x => x.VideoBaiGiangId,
                        principalTable: "VideoBaiGiang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LinkVideoBaiGiang",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VideoBaiGiangId = table.Column<int>(nullable: false),
                    Key = table.Column<string>(nullable: true),
                    HostId = table.Column<int>(nullable: false),
                    Server = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinkVideoBaiGiang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LinkVideoBaiGiang_VideoBaiGiang_VideoBaiGiangId",
                        column: x => x.VideoBaiGiangId,
                        principalTable: "VideoBaiGiang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CauHoiKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhaoSatId = table.Column<int>(nullable: false),
                    CauHoiId = table.Column<int>(nullable: false),
                    BatBuocTraLoi = table.Column<bool>(nullable: false),
                    ThuTu = table.Column<int>(nullable: false),
                    HienThiSoThuTu = table.Column<bool>(nullable: true),
                    PhuThuocVaoCauHoiId = table.Column<int>(nullable: true),
                    GiaTriPhuThuoc = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHoiKhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CauHoiKhaoSat_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CauHoiKhaoSat_KhaoSat_KhaoSatId",
                        column: x => x.KhaoSatId,
                        principalTable: "KhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DapAnCauHoi",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CauHoiId = table.Column<int>(nullable: false),
                    TenDapAn = table.Column<string>(nullable: true),
                    GiaTri = table.Column<string>(nullable: true),
                    ThuTu = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DapAnCauHoi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DapAnCauHoi_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QueuedEmailAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QueuedEmailId = table.Column<int>(nullable: false),
                    StorageLocation = table.Column<int>(nullable: false),
                    Path = table.Column<string>(nullable: true),
                    FileId = table.Column<int>(nullable: true),
                    Data = table.Column<byte[]>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    MimeType = table.Column<string>(nullable: true),
                    MediaStorageId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QueuedEmailAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QueuedEmailAttachments_QueuedEmails_QueuedEmailId",
                        column: x => x.QueuedEmailId,
                        principalTable: "QueuedEmails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoanDapAnKhaoSat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanKhaoSatId = table.Column<int>(nullable: false),
                    CauHoiId = table.Column<int>(nullable: false),
                    CauTraLoi = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoanDapAnKhaoSat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiKhoanDapAnKhaoSat_CauHoi_CauHoiId",
                        column: x => x.CauHoiId,
                        principalTable: "CauHoi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaiKhoanDapAnKhaoSat_TaiKhoanKhaoSat_TaiKhoanKhaoSatId",
                        column: x => x.TaiKhoanKhaoSatId,
                        principalTable: "TaiKhoanKhaoSat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KyNangCongViec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiKyNangId = table.Column<int>(nullable: true),
                    GoiCongViecId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyNangCongViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KyNangCongViec_GoiCongViec_GoiCongViecId",
                        column: x => x.GoiCongViecId,
                        principalTable: "GoiCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KyNangCongViec_LoaiKyNang_LoaiKyNangId",
                        column: x => x.LoaiKyNangId,
                        principalTable: "LoaiKyNang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "XaPhuong",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuanHuyenId = table.Column<int>(nullable: false),
                    TenXaPhuong = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XaPhuong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_XaPhuong_QuanHuyen_QuanHuyenId",
                        column: x => x.QuanHuyenId,
                        principalTable: "QuanHuyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhoaMonHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhoaHocId = table.Column<int>(nullable: false),
                    MonHocId = table.Column<int>(nullable: false),
                    SoThuTu = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoaMonHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KhoaMonHoc_KhoaHoc_KhoaHocId",
                        column: x => x.KhoaHocId,
                        principalTable: "KhoaHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KhoaMonHoc_MonHoc_MonHocId",
                        column: x => x.MonHocId,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiTap",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiTietMonHocId = table.Column<int>(nullable: false),
                    MucDo = table.Column<int>(nullable: true),
                    KyHieuBaiTap = table.Column<string>(maxLength: 20, nullable: true),
                    LinkVideoHuongDanLam = table.Column<string>(nullable: true),
                    TieuDe = table.Column<string>(nullable: true),
                    DeBai = table.Column<string>(nullable: true),
                    LaBatBuoc = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiTap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaiTap_ChiTietMonHoc_ChiTietMonHocId",
                        column: x => x.ChiTietMonHocId,
                        principalTable: "ChiTietMonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocLieuChiTietMon",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiHocLieuId = table.Column<int>(nullable: false),
                    ChiTietMonHocId = table.Column<int>(nullable: false),
                    LinkFile = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocLieuChiTietMon", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HocLieuChiTietMon_ChiTietMonHoc_ChiTietMonHocId",
                        column: x => x.ChiTietMonHocId,
                        principalTable: "ChiTietMonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HocLieuChiTietMon_LoaiHocLieu_LoaiHocLieuId",
                        column: x => x.LoaiHocLieuId,
                        principalTable: "LoaiHocLieu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VideoSessions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VideoBaiGiangId = table.Column<int>(nullable: false),
                    ChiTietMonHocId = table.Column<int>(nullable: false),
                    Guid = table.Column<Guid>(nullable: false),
                    HocVienId = table.Column<int>(nullable: false),
                    TroGiangId = table.Column<int>(nullable: true),
                    StartTime = table.Column<DateTime>(nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    ExpireTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VideoSessions_ChiTietMonHoc_ChiTietMonHocId",
                        column: x => x.ChiTietMonHocId,
                        principalTable: "ChiTietMonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VideoSessions_VideoBaiGiang_VideoBaiGiangId",
                        column: x => x.VideoBaiGiangId,
                        principalTable: "VideoBaiGiang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuanHuyenId = table.Column<int>(nullable: true),
                    TinhThanhId = table.Column<int>(nullable: true),
                    XaPhuongId = table.Column<int>(nullable: true),
                    TruongDaiHocId = table.Column<int>(nullable: true),
                    HoTen = table.Column<string>(maxLength: 50, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "Date", nullable: true),
                    Sdt = table.Column<string>(maxLength: 20, nullable: true),
                    Cmtnd = table.Column<string>(maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(maxLength: 500, nullable: true),
                    LinkAnhCaNhan = table.Column<string>(nullable: true),
                    LinkAnhMatTruoc = table.Column<string>(nullable: true),
                    LinkAnhMatSau = table.Column<string>(nullable: true),
                    BietQuaFaceBook = table.Column<bool>(nullable: false),
                    BietQuaWeb = table.Column<bool>(nullable: false),
                    BietQuaGioiThieu = table.Column<bool>(nullable: false),
                    TenNguoiGioiThieu = table.Column<string>(maxLength: 150, nullable: true),
                    Account = table.Column<string>(maxLength: 150, nullable: false),
                    Email = table.Column<string>(maxLength: 150, nullable: true),
                    LinkFaceBook = table.Column<string>(maxLength: 200, nullable: true),
                    LinkSkype = table.Column<string>(maxLength: 200, nullable: true),
                    LinkZalo = table.Column<string>(maxLength: 200, nullable: true),
                    DaDienDu = table.Column<bool>(nullable: false),
                    TenKhoa = table.Column<string>(nullable: true),
                    NamThu = table.Column<int>(nullable: true),
                    NguoiDungId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocVien", x => x.Id);
                    table.UniqueConstraint("AK_HocVien_Account", x => x.Account);
                    table.ForeignKey(
                        name: "FK_HocVien_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HocVien_QuanHuyen_QuanHuyenId",
                        column: x => x.QuanHuyenId,
                        principalTable: "QuanHuyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HocVien_TinhThanh_TinhThanhId",
                        column: x => x.TinhThanhId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HocVien_TruongDaiHoc_TruongDaiHocId",
                        column: x => x.TruongDaiHocId,
                        principalTable: "TruongDaiHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HocVien_XaPhuong_XaPhuongId",
                        column: x => x.XaPhuongId,
                        principalTable: "XaPhuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuanHuyenId = table.Column<int>(nullable: true),
                    TinhThanhId = table.Column<int>(nullable: true),
                    XaPhuongId = table.Column<int>(nullable: true),
                    TrungTamId = table.Column<int>(nullable: true),
                    TruongDaiHocId = table.Column<int>(nullable: true),
                    HoTen = table.Column<string>(maxLength: 50, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "Date", nullable: true),
                    Sdt = table.Column<string>(maxLength: 20, nullable: true),
                    Cmtnd = table.Column<string>(maxLength: 20, nullable: true),
                    Account = table.Column<string>(maxLength: 50, nullable: true),
                    DiaChi = table.Column<string>(maxLength: 500, nullable: true),
                    LinkAnhCaNhan = table.Column<string>(nullable: true),
                    LinkAnhMatTruoc = table.Column<string>(nullable: true),
                    LinkAnhMatSau = table.Column<string>(nullable: true),
                    BietQuaFaceBook = table.Column<bool>(nullable: false),
                    BietQuaWeb = table.Column<bool>(nullable: false),
                    BietQuaGioiThieu = table.Column<bool>(nullable: false),
                    TenNguoiGioiThieu = table.Column<string>(maxLength: 50, nullable: true),
                    Email = table.Column<string>(maxLength: 50, nullable: true),
                    LinkFaceBook = table.Column<string>(maxLength: 200, nullable: true),
                    LinkSkype = table.Column<string>(maxLength: 200, nullable: true),
                    LinkZalo = table.Column<string>(maxLength: 200, nullable: true),
                    LamSang = table.Column<bool>(nullable: false),
                    LamChieu = table.Column<bool>(nullable: false),
                    LamToi = table.Column<bool>(nullable: false),
                    NguoiDungId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhanVien_NguoiDung_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_QuanHuyen_QuanHuyenId",
                        column: x => x.QuanHuyenId,
                        principalTable: "QuanHuyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_TinhThanh_TinhThanhId",
                        column: x => x.TinhThanhId,
                        principalTable: "TinhThanh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_TrungTam_TrungTamId",
                        column: x => x.TrungTamId,
                        principalTable: "TrungTam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_TruongDaiHoc_TruongDaiHocId",
                        column: x => x.TruongDaiHocId,
                        principalTable: "TruongDaiHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhanVien_XaPhuong_XaPhuongId",
                        column: x => x.XaPhuongId,
                        principalTable: "XaPhuong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TepYeuCau",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaiTapId = table.Column<int>(nullable: false),
                    TenTep = table.Column<string>(maxLength: 50, nullable: true),
                    NgonNgu = table.Column<string>(maxLength: 20, nullable: true),
                    GoiYLam = table.Column<string>(nullable: true),
                    YeuCau = table.Column<string>(nullable: true),
                    BaiGiaiMau = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TepYeuCau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TepYeuCau_BaiTap_BaiTapId",
                        column: x => x.BaiTapId,
                        principalTable: "BaiTap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    Thu = table.Column<int>(nullable: false),
                    Ca = table.Column<int>(nullable: false),
                    ThoiGianDangKy = table.Column<DateTime>(nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichHoc_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LyDoHocVienThamGia",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    LyDoThamGiaId = table.Column<int>(nullable: false),
                    Mota = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LyDoHocVienThamGia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LyDoHocVienThamGia_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LyDoHocVienThamGia_LyDoThamGia_LyDoThamGiaId",
                        column: x => x.LyDoThamGiaId,
                        principalTable: "LyDoThamGia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<int>(nullable: false),
                    Account = table.Column<string>(maxLength: 150, nullable: true),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    IsCreator = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Participants_HocVien_Account",
                        column: x => x.Account,
                        principalTable: "HocVien",
                        principalColumn: "Account",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Participants_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrangThaiHocVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    TrangThaiId = table.Column<int>(nullable: false),
                    NgayTao = table.Column<DateTime>(type: "Date", nullable: false),
                    GhiChu = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrangThaiHocVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrangThaiHocVien_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrangThaiHocVien_TrangThai_TrangThaiId",
                        column: x => x.TrangThaiId,
                        principalTable: "TrangThai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiemDanhNhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienId = table.Column<int>(nullable: true),
                    NgayDiemDanh = table.Column<DateTime>(type: "Date", nullable: true),
                    GioDen = table.Column<DateTime>(type: "DateTime", nullable: true),
                    LaCoMat = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemDanhNhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiemDanhNhanVien_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoatDongNhanVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoiCongViecId = table.Column<int>(nullable: true),
                    NhanVienId = table.Column<int>(nullable: true),
                    NgayNhan = table.Column<DateTime>(type: "Date", nullable: true),
                    TrangThai = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoatDongNhanVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HoatDongNhanVien_GoiCongViec_GoiCongViecId",
                        column: x => x.GoiCongViecId,
                        principalTable: "GoiCongViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoatDongNhanVien_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LopHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLopHoc = table.Column<string>(nullable: true),
                    NgayBatDau = table.Column<DateTime>(type: "Date", nullable: false),
                    NgayKetThuc = table.Column<DateTime>(nullable: false),
                    GioBatDau = table.Column<TimeSpan>(nullable: false),
                    GioKetThuc = table.Column<TimeSpan>(nullable: false),
                    TroGiangId = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LopHoc_NhanVien_TroGiangId",
                        column: x => x.TroGiangId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoanMXH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: true),
                    NhanVienId = table.Column<int>(nullable: true),
                    TenTaiKhoan = table.Column<string>(nullable: true),
                    LinkAnhDaiDien = table.Column<string>(nullable: true),
                    LinkAnhBia = table.Column<string>(nullable: true),
                    BietDanh = table.Column<string>(nullable: true),
                    TieuSuCaNhan = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoanMXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiKhoanMXH_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaiKhoanMXH_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThongTin",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrungTamId = table.Column<int>(nullable: true),
                    NhanVienId = table.Column<int>(nullable: true),
                    HocVienId = table.Column<int>(nullable: true),
                    MucThongTinId = table.Column<int>(nullable: true),
                    TieuDe = table.Column<string>(maxLength: 200, nullable: true),
                    MetaImage = table.Column<string>(nullable: true),
                    NoiDung = table.Column<string>(nullable: true),
                    NguoiTao = table.Column<string>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: false),
                    TrangThai = table.Column<bool>(nullable: false),
                    LaNoiBat = table.Column<bool>(nullable: false),
                    LaThongBao = table.Column<bool>(nullable: false),
                    NgayDang = table.Column<DateTime>(type: "DateTime", nullable: true),
                    NgayHetHan = table.Column<DateTime>(type: "DateTime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongTin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThongTin_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThongTin_MucThongTin_MucThongTinId",
                        column: x => x.MucThongTinId,
                        principalTable: "MucThongTin",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThongTin_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThongTin_TrungTam_TrungTamId",
                        column: x => x.TrungTamId,
                        principalTable: "TrungTam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiemDanhHocVien",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MonHocId = table.Column<int>(nullable: true),
                    LichHocId = table.Column<int>(nullable: false),
                    TrangThaiDiemDanh = table.Column<int>(nullable: false),
                    ThoiGianDiemDanh = table.Column<DateTime>(nullable: true),
                    CaHoc = table.Column<int>(nullable: false),
                    LyDoNghi = table.Column<string>(maxLength: 500, nullable: true),
                    NguoiTaoId = table.Column<int>(nullable: false),
                    NguoiCapNhatId = table.Column<int>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: true),
                    HocVienId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemDanhHocVien", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiemDanhHocVien_LichHoc_LichHocId",
                        column: x => x.LichHocId,
                        principalTable: "LichHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DiemDanhHocVien_MonHoc_MonHocId",
                        column: x => x.MonHocId,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiemDanhHocVien_NhanVien_NguoiCapNhatId",
                        column: x => x.NguoiCapNhatId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiemDanhHocVien_NhanVien_NguoiTaoId",
                        column: x => x.NguoiTaoId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<int>(nullable: false),
                    Content = table.Column<string>(nullable: true),
                    CreatorId = table.Column<int>(nullable: false),
                    CreatedTime = table.Column<DateTime>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    DeletedTime = table.Column<DateTime>(nullable: true),
                    AccountDelete = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Participants_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DangKyHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    TrungTamId = table.Column<int>(nullable: false),
                    KhoaHocId = table.Column<int>(nullable: false),
                    DangHocId = table.Column<int>(nullable: true),
                    MonHienTaiId = table.Column<int>(nullable: true),
                    HocXong = table.Column<bool>(nullable: false),
                    NgayDangKy = table.Column<DateTime>(nullable: false),
                    NgayHoanThanh = table.Column<DateTime>(type: "Date", nullable: true),
                    NgayDuKienHoanThanh = table.Column<DateTime>(type: "Date", nullable: true),
                    DongHocPhi = table.Column<bool>(nullable: false),
                    SoTienDaDong = table.Column<float>(nullable: true),
                    NgayHenDong = table.Column<DateTime>(type: "Date", nullable: true),
                    NgayDongHocPhi = table.Column<DateTime>(type: "Date", nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    GhiChu = table.Column<string>(nullable: true),
                    DotTuyenSinhId = table.Column<int>(nullable: true),
                    LopHocId = table.Column<int>(nullable: true),
                    GiaGoiChuongTrinh = table.Column<int>(nullable: true),
                    LaChinhThuc = table.Column<bool>(nullable: true),
                    LaOnline = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_DangHoc_DangHocId",
                        column: x => x.DangHocId,
                        principalTable: "DangHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_DotTuyenSinh_DotTuyenSinhId",
                        column: x => x.DotTuyenSinhId,
                        principalTable: "DotTuyenSinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_KhoaHoc_KhoaHocId",
                        column: x => x.KhoaHocId,
                        principalTable: "KhoaHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_LopHoc_LopHocId",
                        column: x => x.LopHocId,
                        principalTable: "LopHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_MonHoc_MonHienTaiId",
                        column: x => x.MonHienTaiId,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DangKyHoc_TrungTam_TrungTamId",
                        column: x => x.TrungTamId,
                        principalTable: "TrungTam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BaiVietMXH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanMXHId = table.Column<int>(nullable: true),
                    LaBaiVietCaNhan = table.Column<bool>(nullable: false),
                    NoiDung = table.Column<string>(nullable: true),
                    LinkAnhBaiViet = table.Column<string>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: true),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: true),
                    SoLuongCamXuc = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiVietMXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaiVietMXH_TaiKhoanMXH_TaiKhoanMXHId",
                        column: x => x.TaiKhoanMXHId,
                        principalTable: "TaiKhoanMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TheoDoiThongTin",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThongTinId = table.Column<int>(nullable: true),
                    NhanVienId = table.Column<int>(nullable: true),
                    HocVienId = table.Column<int>(nullable: true),
                    NgayDangKy = table.Column<DateTime>(type: "DateTime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TheoDoiThongTin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TheoDoiThongTin_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TheoDoiThongTin_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TheoDoiThongTin_ThongTin_ThongTinId",
                        column: x => x.ThongTinId,
                        principalTable: "ThongTin",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TuongTac",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThongTinId = table.Column<int>(nullable: true),
                    NhanVienId = table.Column<int>(nullable: true),
                    HocVienId = table.Column<int>(nullable: true),
                    NoiDungBinhLuan = table.Column<string>(nullable: true),
                    isDelete = table.Column<bool>(nullable: false),
                    ThoiGianTao = table.Column<DateTime>(type: "DateTime", nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(type: "DateTime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuongTac", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TuongTac_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TuongTac_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TuongTac_ThongTin_ThongTinId",
                        column: x => x.ThongTinId,
                        principalTable: "ThongTin",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessageParticipantStates",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChatMessageId = table.Column<int>(nullable: false),
                    Seen = table.Column<bool>(nullable: false),
                    SeenTime = table.Column<DateTime>(nullable: true),
                    ParticipantId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessageParticipantStates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessageParticipantStates_ChatMessages_ChatMessageId",
                        column: x => x.ChatMessageId,
                        principalTable: "ChatMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatMessageParticipantStates_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LamBaiTap",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    BaiTapId = table.Column<int>(nullable: false),
                    SoLanSai = table.Column<int>(nullable: false),
                    TinhTrang = table.Column<int>(nullable: false),
                    HoanThanh = table.Column<bool>(nullable: false),
                    NgayHoanThanh = table.Column<DateTime>(nullable: true),
                    DangKyHocId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LamBaiTap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LamBaiTap_BaiTap_BaiTapId",
                        column: x => x.BaiTapId,
                        principalTable: "BaiTap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LamBaiTap_DangKyHoc_DangKyHocId",
                        column: x => x.DangKyHocId,
                        principalTable: "DangKyHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LamBaiTap_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TienDoHoc",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocVienId = table.Column<int>(nullable: false),
                    DangKyHocId = table.Column<int>(nullable: false),
                    MonHienTaiId = table.Column<int>(nullable: false),
                    HocXong = table.Column<bool>(nullable: false),
                    TyLeThanhTich = table.Column<float>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TienDoHoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TienDoHoc_DangKyHoc_DangKyHocId",
                        column: x => x.DangKyHocId,
                        principalTable: "DangKyHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TienDoHoc_HocVien_HocVienId",
                        column: x => x.HocVienId,
                        principalTable: "HocVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TienDoHoc_MonHoc_MonHienTaiId",
                        column: x => x.MonHienTaiId,
                        principalTable: "MonHoc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BinhLuanBaiVietMXH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanMXHId = table.Column<int>(nullable: true),
                    BaiVietMXHId = table.Column<int>(nullable: true),
                    NoiDungBinhLuan = table.Column<string>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: true),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: true),
                    SoLuongCamXuc = table.Column<int>(nullable: true),
                    Deleted = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BinhLuanBaiVietMXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BinhLuanBaiVietMXH_BaiVietMXH_BaiVietMXHId",
                        column: x => x.BaiVietMXHId,
                        principalTable: "BaiVietMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BinhLuanBaiVietMXH_TaiKhoanMXH_TaiKhoanMXHId",
                        column: x => x.TaiKhoanMXHId,
                        principalTable: "TaiKhoanMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CamXucBaiVietMXH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanMXHId = table.Column<int>(nullable: true),
                    BaiVietMXHId = table.Column<int>(nullable: true),
                    LoaiCamXuc = table.Column<int>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: true),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CamXucBaiVietMXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CamXucBaiVietMXH_BaiVietMXH_BaiVietMXHId",
                        column: x => x.BaiVietMXHId,
                        principalTable: "BaiVietMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CamXucBaiVietMXH_TaiKhoanMXH_TaiKhoanMXHId",
                        column: x => x.TaiKhoanMXHId,
                        principalTable: "TaiKhoanMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietTepLam",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LamBaiTapId = table.Column<int>(nullable: false),
                    TepYeuCauId = table.Column<int>(nullable: false),
                    NhanVienId = table.Column<int>(nullable: true),
                    BaiLam = table.Column<string>(nullable: true),
                    TrangThaiTepLamId = table.Column<int>(nullable: false),
                    ThoiGianTao = table.Column<DateTime>(nullable: false),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: false),
                    NhanXet = table.Column<string>(nullable: true),
                    ThoiGianNhanXet = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietTepLam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietTepLam_LamBaiTap_LamBaiTapId",
                        column: x => x.LamBaiTapId,
                        principalTable: "LamBaiTap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietTepLam_NhanVien_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NhanVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietTepLam_TepYeuCau_TepYeuCauId",
                        column: x => x.TepYeuCauId,
                        principalTable: "TepYeuCau",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CamXucBinhLuanMXH",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanMXHId = table.Column<int>(nullable: true),
                    BinhLuanBaiVietMXHId = table.Column<int>(nullable: true),
                    LoaiCamXuc = table.Column<int>(nullable: true),
                    ThoiGianTao = table.Column<DateTime>(nullable: true),
                    ThoiGianCapNhat = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CamXucBinhLuanMXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CamXucBinhLuanMXH_BinhLuanBaiVietMXH_BinhLuanBaiVietMXHId",
                        column: x => x.BinhLuanBaiVietMXHId,
                        principalTable: "BinhLuanBaiVietMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CamXucBinhLuanMXH_TaiKhoanMXH_TaiKhoanMXHId",
                        column: x => x.TaiKhoanMXHId,
                        principalTable: "TaiKhoanMXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BaiTap_ChiTietMonHocId",
                table: "BaiTap",
                column: "ChiTietMonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_BaiVietMXH_TaiKhoanMXHId",
                table: "BaiVietMXH",
                column: "TaiKhoanMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_BinhLuanBaiVietMXH_BaiVietMXHId",
                table: "BinhLuanBaiVietMXH",
                column: "BaiVietMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_BinhLuanBaiVietMXH_TaiKhoanMXHId",
                table: "BinhLuanBaiVietMXH",
                column: "TaiKhoanMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_CamXucBaiVietMXH_BaiVietMXHId",
                table: "CamXucBaiVietMXH",
                column: "BaiVietMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_CamXucBaiVietMXH_TaiKhoanMXHId",
                table: "CamXucBaiVietMXH",
                column: "TaiKhoanMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_CamXucBinhLuanMXH_BinhLuanBaiVietMXHId",
                table: "CamXucBinhLuanMXH",
                column: "BinhLuanBaiVietMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_CamXucBinhLuanMXH_TaiKhoanMXHId",
                table: "CamXucBinhLuanMXH",
                column: "TaiKhoanMXHId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoi_DangCauHoiId",
                table: "CauHoi",
                column: "DangCauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiKhaoSat_CauHoiId",
                table: "CauHoiKhaoSat",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiKhaoSat_KhaoSatId",
                table: "CauHoiKhaoSat",
                column: "KhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiPhongVan_MonHocID",
                table: "CauHoiPhongVan",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_CauHoiPhongVan_VanDePhongVanId",
                table: "CauHoiPhongVan",
                column: "VanDePhongVanId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessageParticipantStates_ChatMessageId",
                table: "ChatMessageParticipantStates",
                column: "ChatMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessageParticipantStates_ParticipantId",
                table: "ChatMessageParticipantStates",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ConversationId",
                table: "ChatMessages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_CreatorId",
                table: "ChatMessages",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietMonHoc_MonHocId",
                table: "ChiTietMonHoc",
                column: "MonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietMonHoc_VideoBaiGiangId",
                table: "ChiTietMonHoc",
                column: "VideoBaiGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietTepLam_LamBaiTapId",
                table: "ChiTietTepLam",
                column: "LamBaiTapId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietTepLam_NhanVienId",
                table: "ChiTietTepLam",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietTepLam_TepYeuCauId",
                table: "ChiTietTepLam",
                column: "TepYeuCauId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_DangHocId",
                table: "DangKyHoc",
                column: "DangHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_DotTuyenSinhId",
                table: "DangKyHoc",
                column: "DotTuyenSinhId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_HocVienId",
                table: "DangKyHoc",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_KhoaHocId",
                table: "DangKyHoc",
                column: "KhoaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_LopHocId",
                table: "DangKyHoc",
                column: "LopHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_MonHienTaiId",
                table: "DangKyHoc",
                column: "MonHienTaiId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHoc_TrungTamId",
                table: "DangKyHoc",
                column: "TrungTamId");

            migrationBuilder.CreateIndex(
                name: "IX_DapAnCauHoi_CauHoiId",
                table: "DapAnCauHoi",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanhHocVien_LichHocId",
                table: "DiemDanhHocVien",
                column: "LichHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanhHocVien_MonHocId",
                table: "DiemDanhHocVien",
                column: "MonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanhHocVien_NguoiCapNhatId",
                table: "DiemDanhHocVien",
                column: "NguoiCapNhatId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanhHocVien_NguoiTaoId",
                table: "DiemDanhHocVien",
                column: "NguoiTaoId");

            migrationBuilder.CreateIndex(
                name: "IX_DiemDanhNhanVien_NhanVienId",
                table: "DiemDanhNhanVien",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_GoiCongViec_LoaiCongViecId",
                table: "GoiCongViec",
                column: "LoaiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_GoiCongViec_NguoiDungId",
                table: "GoiCongViec",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_HoatDongNhanVien_GoiCongViecId",
                table: "HoatDongNhanVien",
                column: "GoiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_HoatDongNhanVien_NhanVienId",
                table: "HoatDongNhanVien",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_HocLieuChiTietMon_ChiTietMonHocId",
                table: "HocLieuChiTietMon",
                column: "ChiTietMonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_HocLieuChiTietMon_LoaiHocLieuId",
                table: "HocLieuChiTietMon",
                column: "LoaiHocLieuId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_NguoiDungId",
                table: "HocVien",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_QuanHuyenId",
                table: "HocVien",
                column: "QuanHuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_TinhThanhId",
                table: "HocVien",
                column: "TinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_TruongDaiHocId",
                table: "HocVien",
                column: "TruongDaiHocId");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_XaPhuongId",
                table: "HocVien",
                column: "XaPhuongId");

            migrationBuilder.CreateIndex(
                name: "IX_KhoaHoc_TrungTamId",
                table: "KhoaHoc",
                column: "TrungTamId");

            migrationBuilder.CreateIndex(
                name: "IX_KhoaMonHoc_KhoaHocId",
                table: "KhoaMonHoc",
                column: "KhoaHocId");

            migrationBuilder.CreateIndex(
                name: "IX_KhoaMonHoc_MonHocId",
                table: "KhoaMonHoc",
                column: "MonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_KyNangCongViec_GoiCongViecId",
                table: "KyNangCongViec",
                column: "GoiCongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_KyNangCongViec_LoaiKyNangId",
                table: "KyNangCongViec",
                column: "LoaiKyNangId");

            migrationBuilder.CreateIndex(
                name: "IX_LamBaiTap_BaiTapId",
                table: "LamBaiTap",
                column: "BaiTapId");

            migrationBuilder.CreateIndex(
                name: "IX_LamBaiTap_DangKyHocId",
                table: "LamBaiTap",
                column: "DangKyHocId");

            migrationBuilder.CreateIndex(
                name: "IX_LamBaiTap_HocVienId",
                table: "LamBaiTap",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_LichHoc_HocVienId",
                table: "LichHoc",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_LinkVideoBaiGiang_VideoBaiGiangId",
                table: "LinkVideoBaiGiang",
                column: "VideoBaiGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_LopHoc_TroGiangId",
                table: "LopHoc",
                column: "TroGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_LyDoHocVienThamGia_HocVienId",
                table: "LyDoHocVienThamGia",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_LyDoHocVienThamGia_LyDoThamGiaId",
                table: "LyDoHocVienThamGia",
                column: "LyDoThamGiaId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_FolderId",
                table: "MediaFiles",
                column: "FolderId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_MediaStorageId",
                table: "MediaFiles",
                column: "MediaStorageId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaFolders_ParentId",
                table: "MediaFolders",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_NguoiDungId",
                table: "NhanVien",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_QuanHuyenId",
                table: "NhanVien",
                column: "QuanHuyenId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TinhThanhId",
                table: "NhanVien",
                column: "TinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TrungTamId",
                table: "NhanVien",
                column: "TrungTamId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_TruongDaiHocId",
                table: "NhanVien",
                column: "TruongDaiHocId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_XaPhuongId",
                table: "NhanVien",
                column: "XaPhuongId");

            migrationBuilder.CreateIndex(
                name: "IX_Participants_Account",
                table: "Participants",
                column: "Account");

            migrationBuilder.CreateIndex(
                name: "IX_Participants_ConversationId",
                table: "Participants",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuanHuyen_TinhThanhId",
                table: "QuanHuyen",
                column: "TinhThanhId");

            migrationBuilder.CreateIndex(
                name: "IX_QueuedEmailAttachments_QueuedEmailId",
                table: "QueuedEmailAttachments",
                column: "QueuedEmailId");

            migrationBuilder.CreateIndex(
                name: "IX_QueuedEmails_EmailAccountId",
                table: "QueuedEmails",
                column: "EmailAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanDapAnKhaoSat_CauHoiId",
                table: "TaiKhoanDapAnKhaoSat",
                column: "CauHoiId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanDapAnKhaoSat_TaiKhoanKhaoSatId",
                table: "TaiKhoanDapAnKhaoSat",
                column: "TaiKhoanKhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanKhaoSat_KhaoSatId",
                table: "TaiKhoanKhaoSat",
                column: "KhaoSatId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanMXH_HocVienId",
                table: "TaiKhoanMXH",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoanMXH_NhanVienId",
                table: "TaiKhoanMXH",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TepYeuCau_BaiTapId",
                table: "TepYeuCau",
                column: "BaiTapId");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiThongTin_HocVienId",
                table: "TheoDoiThongTin",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiThongTin_NhanVienId",
                table: "TheoDoiThongTin",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiThongTin_ThongTinId",
                table: "TheoDoiThongTin",
                column: "ThongTinId");

            migrationBuilder.CreateIndex(
                name: "IX_ThongTin_HocVienId",
                table: "ThongTin",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_ThongTin_MucThongTinId",
                table: "ThongTin",
                column: "MucThongTinId");

            migrationBuilder.CreateIndex(
                name: "IX_ThongTin_NhanVienId",
                table: "ThongTin",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_ThongTin_TrungTamId",
                table: "ThongTin",
                column: "TrungTamId");

            migrationBuilder.CreateIndex(
                name: "IX_TienDoHoc_DangKyHocId",
                table: "TienDoHoc",
                column: "DangKyHocId");

            migrationBuilder.CreateIndex(
                name: "IX_TienDoHoc_HocVienId",
                table: "TienDoHoc",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TienDoHoc_MonHienTaiId",
                table: "TienDoHoc",
                column: "MonHienTaiId");

            migrationBuilder.CreateIndex(
                name: "IX_TrangThaiHocVien_HocVienId",
                table: "TrangThaiHocVien",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TrangThaiHocVien_TrangThaiId",
                table: "TrangThaiHocVien",
                column: "TrangThaiId");

            migrationBuilder.CreateIndex(
                name: "IX_TuongTac_HocVienId",
                table: "TuongTac",
                column: "HocVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TuongTac_NhanVienId",
                table: "TuongTac",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_TuongTac_ThongTinId",
                table: "TuongTac",
                column: "ThongTinId");

            migrationBuilder.CreateIndex(
                name: "IX_VideoSessions_ChiTietMonHocId",
                table: "VideoSessions",
                column: "ChiTietMonHocId");

            migrationBuilder.CreateIndex(
                name: "IX_VideoSessions_VideoBaiGiangId",
                table: "VideoSessions",
                column: "VideoBaiGiangId");

            migrationBuilder.CreateIndex(
                name: "IX_XaPhuong_QuanHuyenId",
                table: "XaPhuong",
                column: "QuanHuyenId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BlackApps");

            migrationBuilder.DropTable(
                name: "Campaigns");

            migrationBuilder.DropTable(
                name: "CamXucBaiVietMXH");

            migrationBuilder.DropTable(
                name: "CamXucBinhLuanMXH");

            migrationBuilder.DropTable(
                name: "CauHoiKhaoSat");

            migrationBuilder.DropTable(
                name: "CauHoiPhongVan");

            migrationBuilder.DropTable(
                name: "ChatMessageParticipantStates");

            migrationBuilder.DropTable(
                name: "ChiTietTepLam");

            migrationBuilder.DropTable(
                name: "DapAnCauHoi");

            migrationBuilder.DropTable(
                name: "DiemDanhHocVien");

            migrationBuilder.DropTable(
                name: "DiemDanhNhanVien");

            migrationBuilder.DropTable(
                name: "FileUpload");

            migrationBuilder.DropTable(
                name: "GoogleAppApi");

            migrationBuilder.DropTable(
                name: "HoatDongNhanVien");

            migrationBuilder.DropTable(
                name: "HocLieuChiTietMon");

            migrationBuilder.DropTable(
                name: "KhoaMonHoc");

            migrationBuilder.DropTable(
                name: "KyNangCongViec");

            migrationBuilder.DropTable(
                name: "LinkVideoBaiGiang");

            migrationBuilder.DropTable(
                name: "LyDoHocVienThamGia");

            migrationBuilder.DropTable(
                name: "MediaFiles");

            migrationBuilder.DropTable(
                name: "MessageTemplate");

            migrationBuilder.DropTable(
                name: "NewsLetterSubscriptions");

            migrationBuilder.DropTable(
                name: "PlexAccounts");

            migrationBuilder.DropTable(
                name: "QueuedEmailAttachments");

            migrationBuilder.DropTable(
                name: "TaiKhoanDapAnKhaoSat");

            migrationBuilder.DropTable(
                name: "TheoDoiThongTin");

            migrationBuilder.DropTable(
                name: "TienDoHoc");

            migrationBuilder.DropTable(
                name: "TrangThaiHocVien");

            migrationBuilder.DropTable(
                name: "TuongTac");

            migrationBuilder.DropTable(
                name: "VideoPlayerVersions");

            migrationBuilder.DropTable(
                name: "VideoSessions");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "BinhLuanBaiVietMXH");

            migrationBuilder.DropTable(
                name: "VanDePhongVan");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "LamBaiTap");

            migrationBuilder.DropTable(
                name: "TepYeuCau");

            migrationBuilder.DropTable(
                name: "LichHoc");

            migrationBuilder.DropTable(
                name: "LoaiHocLieu");

            migrationBuilder.DropTable(
                name: "GoiCongViec");

            migrationBuilder.DropTable(
                name: "LoaiKyNang");

            migrationBuilder.DropTable(
                name: "LyDoThamGia");

            migrationBuilder.DropTable(
                name: "MediaFolders");

            migrationBuilder.DropTable(
                name: "MediaStorages");

            migrationBuilder.DropTable(
                name: "QueuedEmails");

            migrationBuilder.DropTable(
                name: "CauHoi");

            migrationBuilder.DropTable(
                name: "TaiKhoanKhaoSat");

            migrationBuilder.DropTable(
                name: "TrangThai");

            migrationBuilder.DropTable(
                name: "ThongTin");

            migrationBuilder.DropTable(
                name: "BaiVietMXH");

            migrationBuilder.DropTable(
                name: "Participants");

            migrationBuilder.DropTable(
                name: "DangKyHoc");

            migrationBuilder.DropTable(
                name: "BaiTap");

            migrationBuilder.DropTable(
                name: "LoaiCongViec");

            migrationBuilder.DropTable(
                name: "EmailAccounts");

            migrationBuilder.DropTable(
                name: "DangCauHoi");

            migrationBuilder.DropTable(
                name: "KhaoSat");

            migrationBuilder.DropTable(
                name: "MucThongTin");

            migrationBuilder.DropTable(
                name: "TaiKhoanMXH");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "DangHoc");

            migrationBuilder.DropTable(
                name: "DotTuyenSinh");

            migrationBuilder.DropTable(
                name: "KhoaHoc");

            migrationBuilder.DropTable(
                name: "LopHoc");

            migrationBuilder.DropTable(
                name: "ChiTietMonHoc");

            migrationBuilder.DropTable(
                name: "HocVien");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "MonHoc");

            migrationBuilder.DropTable(
                name: "VideoBaiGiang");

            migrationBuilder.DropTable(
                name: "NguoiDung");

            migrationBuilder.DropTable(
                name: "TrungTam");

            migrationBuilder.DropTable(
                name: "TruongDaiHoc");

            migrationBuilder.DropTable(
                name: "XaPhuong");

            migrationBuilder.DropTable(
                name: "QuanHuyen");

            migrationBuilder.DropTable(
                name: "TinhThanh");
        }
    }
}
