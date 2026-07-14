import { HocVienDTO } from "@/models/HocVienDTO";
import { DangKyHocDTO } from "@/models/DangKyHocDTO";

export interface LopHocDTO {
  id: number;
  tenLopHoc: string;
  ngayBatDau: Date;
  ngayKetThuc: Date;
  gioBatDau: string;
  gioKetThuc: string;
  troGiangId: number;
  isActive: boolean;
  troGiang: HocVienDTO;
  dangKyHoc: DangKyHocDTO[];
}
