import { HocVienDTO } from "./../HocVienDTO";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { ChiTietBaiThiDTO } from "./ChiTietBaiThiDTO";

export interface BaiThiDTO {
  id: number;
  taiKhoan: String;
  deThiId: number;
  thoiGianTao: Date;
  thoiGianHoanThanh?: Date;
  ngayCham?: Date;
  tongDiemCham?: number;
  tongDiemToiDa?: number;
  daNopBai?: boolean;
  daChamDiem: boolean;
  daBaoKetQua: boolean;
  thuHang: number;
  thoiGianLamBai: number;
  deThi: DeThiDTO;
  hoTen: string;
  linkAnhCaNhan: string;
  chiTietBaiThi: ChiTietBaiThiDTO[];
}
