import { ThuocTinhDanhGiaDTO } from "./ThuocTinhDanhGiaDTO";

export interface DanhGiaHocVienDTO {
  id: number;
  tapTrungId: number;
  chiuKhoId: number;
  damMeId: number;
  tuHocId: number;
  gioGiacId: number;
  tocDoId: number;
  maNguonId: number;
  tuDuyId: number;
  hopTacId: number;
  khaNangTuongTacId: number;
  suPhamId: number;
  thoiGian: string;
  nhanXetTroGiang: string;
  nhanXetEdu: string;
  tapTrung: ThuocTinhDanhGiaDTO;
  chiuKho: ThuocTinhDanhGiaDTO;
  damMe: ThuocTinhDanhGiaDTO;
  tuHoc: ThuocTinhDanhGiaDTO;
  gioGiac: ThuocTinhDanhGiaDTO;
  tocDo: ThuocTinhDanhGiaDTO;
  maNguon: ThuocTinhDanhGiaDTO;
  tuDuy: ThuocTinhDanhGiaDTO;
  hopTac: ThuocTinhDanhGiaDTO;
  khaNangTuongTac: ThuocTinhDanhGiaDTO;
  suPham: ThuocTinhDanhGiaDTO;
}
