import { HocVienDTO } from "./HocVienDTO";
import { MediaFileBaiLamDTO } from "@/models/Media/MediaFileBaiLamDTO";
import { LamBaiTapDTO } from "@/models/LamBaiTapDTO";
import { TepYeuCauDTO } from "@/models/TepYeuCauDTO";

export interface ChiTietTepLamDTO {
  id: number;
  lamBaiTapId: number;
  tepYeuCauId: number;
  troGiangId: number;
  baiLam: string;
  trangThaiTepLamId: number;
  thoiGianTao: Date;
  thoiGianCapNhat: Date;
  nhanXet: string;
  thoiGianNhanXet: Date;
  isActive: boolean;
  lamBaiTap: LamBaiTapDTO;
  tepYeuCau: TepYeuCauDTO;
  troGiang: HocVienDTO;
  mediaFileBaiLams: MediaFileBaiLamDTO[];
}
