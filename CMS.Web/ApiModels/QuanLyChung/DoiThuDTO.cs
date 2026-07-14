using CMS.Core.Entities;
using CMS.Core.Entities.ThiDau;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class DoiThuDTO
    {
        public int Id { get; set; }
        public int HocVienID { get; set; }
        public int DangKyThiDauID { get; set; }
        public int EloRankID { get; set; }
        public int SoEloHienTai { get; set; }
        public DangKyThiDauDTO DangKyThiDau { get; set; }
        public HocVienDTO HocVien { get; set; }
        public static DoiThuDTO FromEntity(DoiThu doiThu)
        {
            return new DoiThuDTO
            {
                Id = doiThu.Id,
                HocVienID = doiThu.HocVienID,
                DangKyThiDauID = doiThu.DangKyThiDauID,
                EloRankID = doiThu.EloRankID,
                SoEloHienTai = doiThu.SoEloHienTai,
                HocVien = HocVienDTO.FromEntity(doiThu.HocVien),
                DangKyThiDau = DangKyThiDauDTO.FromEntity(doiThu.DangKyThiDau)
            };
        }

        public DoiThu ToEntity()
        {
            return new DoiThu
            {
                Id = this.Id,
                HocVienID = this.HocVienID,
                DangKyThiDauID = this.DangKyThiDauID,
                EloRankID = this.EloRankID,
                SoEloHienTai = this.SoEloHienTai,
                HocVien = this.HocVien.ToEntity()
            };
        }
    }
}
