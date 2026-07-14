import { MonHocDTO } from "@/models/MonHocDTO";
import { HocVienDTO } from "./HocVienDTO";

export interface GiamSatHocTapDTO {
  id: number;
  khoaHocId: number;
  hocVienId: number;
  tenHocVien: string;
  linkAnhCaNhan: string;
  account: string;
  tenKhoaHoc: string;
  soBaiDung: number;
  soBaiSai: number;
  soBaiDoi: number;
  soBaiChuaLam: number;
  soBaiDaLam: number;
  troGiang: HocVienDTO;
  monHoc: MonHocDTO[];
  trungTam: string;
}
