import { HocVienDTO } from "@/models/HocVienDTO";
import { TrungTamDTO } from "@/models/TrungTamDTO";
import { MucThongTinDTO } from "@/models/MucThongTinDTO";
import { TuongTacDTO } from "@/models/TuongTacDTO";

export interface ThongTinDTO {
  id: number;
  trungTamId: number;
  hocVienId?: number;
  mucThongTinId?: number;
  tieuDe: string;
  metaDescription: string;
  metaImage: string;
  noiDungMobile: string;
  noiDung: string;
  nguoiTao: string;
  thoiGianTao: Date;
  thoiGianCapNhat: Date;
  trangThai: boolean;
  laNoiBat: boolean;
  laThongBao: boolean;
  ngayDang: Date;
  ngayHetHan: Date;
  hocVien: HocVienDTO;
  trungTam: TrungTamDTO;
  mucThongTin: MucThongTinDTO;
  tuongTac: TuongTacDTO[];
  readMore: boolean;
  showBinhLuan: boolean;
  totalBinhLuan: number;
  currPage: number | undefined;
  linkYoutube: string;
}
