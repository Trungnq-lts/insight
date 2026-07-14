import { TaiKhoanMXHDTO } from "@/models/TaiKhoanMXHDTO";
import { BinhLuanBaiVietMXHDTO } from "@/models/BinhLuanBaiVietMXHDTO";
import { CamXucBaiVietMXHDTO } from "@/models/CamXucBaiVietMXHDTO";

export interface BaiVietMXHDTO {
  id: number;
  taiKhoanMXHId: number;
  laBaiVietCaNhan: boolean;
  noiDung: string;
  linkAnhBaiViet: string;
  thoiGianTao: Date;
  thoiGianCapNhat: Date;
  soLuongCamXuc: number;
  taiKhoanMXH: TaiKhoanMXHDTO;
  binhLuanBaiVietMXH: BinhLuanBaiVietMXHDTO[];
  camXucBaiVietMXH: CamXucBaiVietMXHDTO[];
  readMore: boolean;
  showBinhLuan: boolean;
  totalBinhLuan: number;
  currPage: number | undefined;
  liked: boolean
}
