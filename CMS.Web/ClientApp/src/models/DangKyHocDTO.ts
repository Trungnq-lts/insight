import { HocVienDTO } from "@/models/HocVienDTO";
import { TrungTamDTO } from "@/models/TrungTamDTO";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { MonHocDTO } from "@/models/MonHocDTO";
import { DangHocDTO } from "./DangHocDTO";

export interface DangKyHocDTO {
  id: number;
  hocvienId: number;
  trungTamId: number;
  khoaHocId: number;
  tenKhoa?: string;
  anhDaiDien?: string;
  dangHocId: number;
  monHienTaiId: number;
  nguyenVong: string;
  hocXong: boolean;
  soTienDaDong: number;
  ngayDangKy: Date;
  dongHocPhi: boolean;
  ngayHenDong: Date;
  ngayHoanThanh: Date;
  isActive: boolean;
  ghiChu: string;
  giaGoiChuongTrinh?: number;
  laChinhThuc?: boolean;
  laOnline: boolean;
  tyLeHoanThanh: number;
  linkAnhMinhHoaKhoaHoc: string;
  soMonHoc?: number;
  dangHoc: DangHocDTO;
  hocVien?: HocVienDTO;
  trungTam?: TrungTamDTO;
  khoaHoc?: KhoaHocDTO;
  monHienTai?: MonHocDTO;
}
