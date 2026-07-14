import { DiemDanhHocVienDTO } from "@/models/DiemDanhHocVienDTO";
import { LichHocDTO } from "@/models/LichHocDTO";
import { LamBaiTapDTO } from "./LamBaiTapDTO";
import { ThongTinHocTapDTO } from "./ThongTinHocTapDTO";

export interface HocVienDiemDanhDTO {
  id: number;
  hoTen: string;
  ngaySinh: Date;
  sdt: string;
  linkAnhCaNhan: string;
  email: string;
  account: string;
  diemDanhHocVien: DiemDanhHocVienDTO[];
  lichHoc: LichHocDTO[];
  lamBaiTap: LamBaiTapDTO[];
  thongTinHocTap: ThongTinHocTapDTO;
}
