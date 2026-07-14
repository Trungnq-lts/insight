import { ChiTietMonHocDTO } from "@/models/ChiTietMonHocDTO";
import { DangKyHocDTO } from "@/models/DangKyHocDTO";
import { DiemDanhHocVienDTO } from "@/models/DiemDanhHocVienDTO";
import { KhoaMonHocDTO } from "@/models/KhoaMonHocDTO";
import { TienDoHocDTO } from "@/models/TienDoHocDTO";

export interface MonHocDTO {
  id: number;
  tenMon: string;
  kyHieu: string;
  tiLeCanDat: number;
  gioiThieu: string;
  trangThai: boolean;
  tongSoBaiTap: number;
  cauHoi: number;
  linkIcon: string;
  soNgayHoanThanh?: number;
  tenChiTietMonHoc: string;
  tenKhoaHoc: string[];
  khoaHocId: number;
  chiTietMonHoc: ChiTietMonHocDTO[];
  dangKyHoc: DangKyHocDTO[];
  diemDanhHocVien: DiemDanhHocVienDTO[];
  khoaMonHoc: KhoaMonHocDTO[];
  tienDoHoc: TienDoHocDTO[];
}
