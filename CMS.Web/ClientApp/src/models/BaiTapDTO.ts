import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { ChiTietMonHocDTO } from "@/models/ChiTietMonHocDTO";
import { LamBaiTapDTO } from "@/models/LamBaiTapDTO";
import { TepYeuCauDTO } from "@/models/TepYeuCauDTO";

export interface BaiTapDTO {
  id: number;
  deThiId?: number;
  chiTietMonHocId: number;
  kyHieuBaiTap: string;
  tieuDe: string;
  mucDo?: number;
  diemDanhGiaTrungBinh?: number;
  deBai: string;
  laBatBuoc: boolean;
  showBaiGiaiMau: boolean;
  deleted: boolean;
  linkVideoHuongDanLam: string;
  chiTietMonHoc: ChiTietMonHocDTO;
  lamBaiTap: LamBaiTapDTO[];
  tepYeuCau: TepYeuCauDTO[];
  deThi: DeThiDTO;
}
