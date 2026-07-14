import { LoaiCongViecDTO } from "./LoaiCongViecDTO";
import { PhanViecDTO } from "./PhanViecDTO";
import { TagCongViecDTO } from "./TagCongViecDTO";

export interface CongViecDTO {
  id: number;
  duAnId?: number;
  trangThaiId?: number;
  loaiCongViecId?: number;
  tenCongViec: string;
  lienHe: string;
  ngayTao: Date;
  ngayHetHan: Date;
  tyLeHoanThanh: number;
  moTaCongViec: string;
  doUuTien: string;
  ngayHoanThanh?: Date;
  ngayCapNhat?: Date;
  isActive: boolean;
  thanhVienDuAnId?: number;
  soLuongChiTietCongViec?: number;
  soLuongChiTietCongViecHoanThanh?: number;
  phanViec: PhanViecDTO[];
  loaiCongViec: LoaiCongViecDTO;
  isOverdue: boolean;
  tagCongViec: TagCongViecDTO[];
}
