import { ThongTinDTO } from "@/models/ThongTinDTO";
import { HocVienDTO } from "@/models/HocVienDTO";

export interface TuongTacDTO {
  id: number;
  hocVienId?: number;
  thongTinId?: number;
  noiDungBinhLuan: string;
  isDelete: boolean;
  thoiGianCapNhat: Date;
  thoiGianTao: Date;
  hocVien: HocVienDTO;
  thongTin: ThongTinDTO;
  //readMore: boolean;
}
