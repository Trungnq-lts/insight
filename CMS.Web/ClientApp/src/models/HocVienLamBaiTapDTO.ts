import { LamBaiTapDTO } from "@/models/LamBaiTapDTO";
import { TepYeuCauDTO } from "@/models/TepYeuCauDTO";

export interface HocVienLamBaiTapDTO {
  baiTapId: number;
  baiTapIdPrev?: number;
  baiTapIdNext?: number;
  deThiId?: number;
  chiTietMonHocId: number;
  kyHieuBaiTap: string;
  tieuDe: string;
  deBai: string;
  mucDo: number;
  showBaiGiaiMau: boolean;
  diemDanhGiaTrungBinh?: number;
  tenChiTietMonHoc: string;
  linkVideoHuongDanLam: string;
  lamBaiTap: LamBaiTapDTO;
  tepYeuCau: TepYeuCauDTO[];
}
