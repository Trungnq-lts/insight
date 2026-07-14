import { DangKyHocDTO } from "@/models/DangKyHocDTO";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { ThongTinDTO } from "@/models/ThongTinDTO";

export interface TrungTamDTO {
  id: number;
  tenTrungTam: string;
  diaChi: string;
  soDienThoai: string;
  moTaNganhNghe: string;
  linkAnhDaiDien: string;
  gioiThieu: string;
  linkFaceBook: string;
  linkSkype: string;
  linkYoutube: string;
  linkWebsite: string;
  linkKhac: string;
  tongSoHocVien: number;
  dangKyHoc: DangKyHocDTO[];
  khoaHoc: KhoaHocDTO[];
  thongTin: ThongTinDTO[];
}
