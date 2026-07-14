import { MonHocDTO } from "@/models/MonHocDTO";

export interface TienDoHocDTO {
  id: number;
  dangKyHocId: number;
  monHienTaiId: number;
  hocVienId: number;
  hocXong: boolean;
  tyLeThanhTich: number;
  thoiGianBatDau?: Date;
  thoiGianGioiHan?: Date;
  thoiGianHoanThanh?: Date;
  soLanDaGiaHan?: number;
  monHienTai: MonHocDTO;
}
