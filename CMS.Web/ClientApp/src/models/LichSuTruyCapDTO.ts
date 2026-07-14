import { HocVienDTO } from "@/models/HocVienDTO";

export interface LichSuTruyCapDTO {
  id: number;
  hocVienId: number;
  thoiGianBatDau: Date;
  thoiGianKetThuc: Date;
  clientIpAddress: string;
  browser: string;
  hocVien: HocVienDTO;
}
