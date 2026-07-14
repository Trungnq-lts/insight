import { HocVienDTO } from "@/models/HocVienDTO";

export interface ChatBotDTO {
  id: number;
  maChatBot: string;
  hocVienId: number;
  ngayTao: Date;
  trangThai: number;
  soLuotDaDung: number;
  hocVien: HocVienDTO;
}
