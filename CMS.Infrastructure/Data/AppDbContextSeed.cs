using CMS.Core.Entities;
using CMS.Core.Entities.Messages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Infrastructure.Data
{
    public class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext dbContext,
            UserManager<ApplicationUser> userManager,
             ILoggerFactory loggerFactory, int? retry = 0)
        {
            int retryForAvailability = retry.Value;
            try
            {
                dbContext.Database.Migrate();
                //if (!dbContext.Users.Any())
                //{
                //    var adminUser = new ApplicationUser { UserName = "admin@hvitclan.vn", Email = "admin@hvitclan.vn" };
                //    var troGiangUser = new ApplicationUser { UserName = "trogiang@hvitclan.vn", Email = "trogiang@hvitclan.vn" };
                //    var hocVienUser = new ApplicationUser { UserName = "hocvien@hvitclan.vn", Email = "hocvien@hvitclan.vn" };
                //    var hocVienUser2 = new ApplicationUser { UserName = "hocvien2@hvitclan.vn", Email = "hocvien2@hvitclan.vn" };
                //    var hocVienUser3 = new ApplicationUser { UserName = "hocvien3@hvitclan.vn", Email = "hocvien3@hvitclan.vn" };
                //    var hocVienUser4 = new ApplicationUser { UserName = "hocvien4@hvitclan.vn", Email = "hocvien4@hvitclan.vn" };
                //    var hocVienUser5 = new ApplicationUser { UserName = "hocvien5@hvitclan.vn", Email = "hocvien5@hvitclan.vn" };
                //    var hocVienUser6 = new ApplicationUser { UserName = "hocvien6@hvitclan.vn", Email = "hocvien6@hvitclan.vn" };
                //    var hocVienUser7 = new ApplicationUser { UserName = "hocvien7@hvitclan.vn", Email = "hocvien7@hvitclan.vn" };
                //    var hocVienUser8 = new ApplicationUser { UserName = "hocvien8@hvitclan.vn", Email = "hocvien8@hvitclan.vn" };
                //    var hocVienUser9 = new ApplicationUser { UserName = "hocvien9@hvitclan.vn", Email = "hocvien9@hvitclan.vn" };
                //    var hocVienUser10 = new ApplicationUser { UserName = "hocvien10@hvitclan.vn", Email = "hocvien10@hvitclan.vn" };
                //    await userManager.CreateAsync(adminUser, "HvitClan@2019");
                //    await userManager.CreateAsync(troGiangUser, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser2, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser3, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser4, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser5, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser6, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser7, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser8, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser9, "HvitClan@2019");
                //    await userManager.CreateAsync(hocVienUser10, "HvitClan@2019");
                //}
                //if (!dbContext.Roles.Any())
                //{
                //    await dbContext.Roles.AddAsync(new ApplicationRole() { Name = "Admin", NormalizedName = "ADMIN" });
                //    await dbContext.Roles.AddAsync(new ApplicationRole() { Name = "TroGiang", NormalizedName = "TROGIANG" });
                //    await dbContext.Roles.AddAsync(new ApplicationRole() { Name = "HocVien", NormalizedName = "HOCVIEN" });
                //    dbContext.SaveChanges();
                //}
                //if (!dbContext.UserRoles.Any())
                //{
                //    var adminUser = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "admin@hvitclan.vn");
                //    var troGiangUser = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "trogiang@hvitclan.vn");
                //    var hocVienUser = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien@hvitclan.vn");
                //    var hocVienUser2 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien2@hvitclan.vn");
                //    var hocVienUser3 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien3@hvitclan.vn");
                //    var hocVienUser4 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien4@hvitclan.vn");
                //    var hocVienUser5 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien5@hvitclan.vn");
                //    var hocVienUser6 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien6@hvitclan.vn");
                //    var hocVienUser7 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien7@hvitclan.vn");
                //    var hocVienUser8 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien8@hvitclan.vn");
                //    var hocVienUser9 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien9@hvitclan.vn");
                //    var hocVienUser10 = await dbContext.Users.FirstOrDefaultAsync(x => x.UserName == "hocvien10@hvitclan.vn");
                //    await userManager.AddToRolesAsync(adminUser, new List<string> { "Admin", "TroGiang" });
                //    await userManager.AddToRolesAsync(troGiangUser, new List<string> { "TroGiang" });
                //    await userManager.AddToRolesAsync(hocVienUser, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser2, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser3, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser4, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser5, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser6, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser7, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser8, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser9, new List<string> { "HocVien" });
                //    await userManager.AddToRolesAsync(hocVienUser10, new List<string> { "HocVien" });
                //    dbContext.SaveChanges();
                //}

                //dbContext.Database.OpenConnection();
                //var baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Migrations\\SqlScripts");
                //if (!dbContext.TrungTam.Any())
                //{
                //    dbContext.Database.ExecuteSqlRaw(File.ReadAllText(baseDir + "\\dbInsightHVIT.sql"));
                //}

                //if (!dbContext.DangCauHoi.Any())
                //{
                //    dbContext.DangCauHoi.AddRange(
                //        DanhSachDangCauHoi());
                //    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT DangCauHoi ON");
                //    dbContext.SaveChanges();
                //    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT DangCauHoi OFF");
                //}
                //if (!dbContext.EmailAccounts.Any())
                //{
                //    dbContext.EmailAccounts.AddRange(
                //        DanhSachEmailAccount());
                //    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT EmailAccounts ON");
                //    dbContext.SaveChanges();
                //    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT EmailAccounts OFF");
                //}
                ////if (!dbContext.TruongDaiHoc.Any())
                ////{
                ////    dbContext.Database.ExecuteSqlRaw(File.ReadAllText(baseDir + "\\dbTruongDaiHoc.sql"));
                ////}
                ////if (!dbContext.TinhThanh.Any())
                ////{
                ////    dbContext.Database.ExecuteSqlRaw(File.ReadAllText(baseDir + "\\dbTinhThanh.sql"));
                ////}
                ////if (!dbContext.QuanHuyen.Any())
                ////{
                ////    dbContext.Database.ExecuteSqlRaw(File.ReadAllText(baseDir + "\\dbQuanHuyen.sql"));
                ////}
                ////if (!dbContext.XaPhuong.Any())
                ////{
                ////    dbContext.Database.ExecuteSqlRaw(File.ReadAllText(baseDir + "\\dbXaPhuong.sql"));
                ////}
                ////if (!dbContext.TrungTam.Any())
                ////{
                ////    dbContext.TrungTam.AddRange(
                ////        DanhSachTrungTam());
                ////    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT TrungTam ON");
                ////    dbContext.SaveChanges();
                ////    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT TrungTam OFF");
                ////}
                ////if (!dbContext.HocVien.Any())
                ////{
                ////    dbContext.HocVien.AddRange(
                ////        DanhSachHocVien());
                ////    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT HocVien ON");
                ////    dbContext.SaveChanges();
                ////    dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT HocVien OFF");
                ////}
                //dbContext.Database.CloseConnection();
                if (!dbContext.Roles.Any(x => x.Name == "Marketing"))
                {
                    await dbContext.Roles.AddAsync(new ApplicationRole() { Name = "Marketing", NormalizedName = "MARKETING" });
                    dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                if (retryForAvailability < 10)
                {
                    dbContext.Database.CloseConnection();
                    retryForAvailability++;
                    var log = loggerFactory.CreateLogger<AppDbContextSeed>();
                    log.LogError(ex.Message);
                    await SeedAsync(dbContext, userManager, loggerFactory, retryForAvailability);
                }
            }
        }
        static IEnumerable<TrungTam> DanhSachTrungTam()
        {
            return new List<TrungTam>()
            {
                new TrungTam() { Id =1, DiaChi = "Chùa Hà", TenTrungTam = "Chùa Hà" },
            };
        }
        static IEnumerable<HocVien> DanhSachHocVien()
        {
            return new List<HocVien>()
            {
                new HocVien() {
                    Id =3, Account="admin@hvitclan.vn",
                    BietQuaFaceBook = true, BietQuaGioiThieu =false, BietQuaWeb = false,
                    Cmtnd = "123",
                    DaDienDu = true,
                    DiaChi ="Hà Nội",
                    Email = "admin@hvitclan.vn",
                    HoTen = "Trần Văn A",
                },
                new HocVien() {
                    Id =2, Account="trogiang@hvitclan.vn",
                    BietQuaFaceBook = true, BietQuaGioiThieu =false, BietQuaWeb = false,
                    Cmtnd = "123",
                    DaDienDu = true,
                    DiaChi ="Hà Nội",
                    Email = "trogiang@hvitclan.vn",
                    HoTen = "Trần Văn A",
                },
                new HocVien() {
                    Id =1, Account="hocvien@hvitclan.vn",
                    BietQuaFaceBook = true, BietQuaGioiThieu =false, BietQuaWeb = false,
                    Cmtnd = "123",
                    DaDienDu = true,
                    DiaChi ="Hà Nội",
                    Email = "hocvien@hvitclan.vn",
                    HoTen = "Trần Văn A",
                },
            };
        }

        static IEnumerable<DangCauHoi> DanhSachDangCauHoi()
        {
            return new List<DangCauHoi>()
            {
                new DangCauHoi() { Id = 1, TenDangCauHoi = "text" },
                new DangCauHoi() { Id = 2, TenDangCauHoi = "checkbox" },
                new DangCauHoi() { Id = 3, TenDangCauHoi = "select" },
                new DangCauHoi() { Id = 4, TenDangCauHoi = "multil-select" },
                new DangCauHoi() { Id = 5, TenDangCauHoi = "radio" },
                new DangCauHoi() { Id = 6, TenDangCauHoi = "slider" },
                new DangCauHoi() { Id = 7, TenDangCauHoi = "title" },
                new DangCauHoi() { Id = 8, TenDangCauHoi = "description" },
            };
        }
        static IEnumerable<EmailAccount> DanhSachEmailAccount()
        {
            return new List<EmailAccount>()
            {
                new EmailAccount() {
                    Id = 1,
                    DisplayName = "HVIT Clan",
                    Email = "admin@hvitclan.vn",
                    EnableSsl = true,
                    Host = "smtp.office365.com",
                    Password = "123456",
                    Port = 587,
                    UseDefaultCredentials = false,
                    Username = "admin@hvitclan.vn"
                }
            };
        }
    }

}
