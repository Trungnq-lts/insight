import { NguonDeThiDTO } from "./NguonDeThiDTO";
import { CauHinhDoKhoDTO } from "./CauHinhDoKhoDTO";
import { HienThiDeThiDTO } from "./HienThiDeThiDTO";
import { BaiThiDTO } from "./BaiThiDTO";
import { TrangThaiDeThi } from "./TrangThaiDeThi";
import { LinhVucThiDTO } from "./LinhVucThiDTO";
import { ChiTietDeThiDTO } from "./ChiTietDeThiDTO";

export interface DeThiDTO {
  id: number;
  guid: string;
  tenDeThi: string;
  linhVucThiId: number;
  moTa: string;
  thoiGianHieuLuc?: Date;
  ngayTao: Date;
  hienThiSoThuTu: boolean;
  isActive: boolean;
  isShowPublic: boolean;
  soCau: number;
  thoiGianLamBai: number;
  laVoHanHieuLuc: boolean;
  phuongThucTao: number;
  baoNgayKetQua: boolean;
  metaTitle: string;
  metaDescription: string;
  metaRobots: string;
  metaUrl: string;
  metaImage: string;
  trangThaiXuatBan: TrangThaiDeThi;
  trangThaiDeThi: TrangThaiDeThi;
  linhVucThi: LinhVucThiDTO;
  chiTietDeThi: ChiTietDeThiDTO[];
  baiThi: BaiThiDTO[];
  hienThiDeThi: HienThiDeThiDTO[];
  cauHinhDoKho: CauHinhDoKhoDTO[];
  nguonDeThi: NguonDeThiDTO[];
}
