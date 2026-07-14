import { LichHocDTO } from "./LichHocDTO";
import { HocVienDTO } from "@/models/HocVienDTO";
import { MonHocDTO } from "@/models/MonHocDTO";

export interface DiemDanhHocVienDTO {
  id: number;
  lichHocId: number;
  monHocId: number;
  tenMon: string;
  trangThaiDiemDanh?: number;
  thoiGianDiemDanh: Date;
  caHoc: number;
  lyDoNghi: string;
  ghiChu: string;
  tenHocVien: string;
  linkAnhDaiDienHocVien: string;
  isOnline: boolean;
  linkAnhChungNhan: string;
  lichHoc: LichHocDTO;
  monHoc: MonHocDTO;
  nguoiTaoId: number;
  nguoiCapNhatId?: number;
  thoiGianTao: Date;
  thoiGianCapNhat?: Date;
  nguoiTao: HocVienDTO;
  nguoiCapNhat: HocVienDTO;
  showGhiChu: boolean;
  showLyDoNghi: boolean;
}
