import { TrangThaiHocVienDTO } from "@/models/TrangThaiHocVienDTO";
export interface TrangThaiDTO {
  id: number;
  tenTrangThai: string;
  trangThaiHocVien: TrangThaiHocVienDTO[];
}
