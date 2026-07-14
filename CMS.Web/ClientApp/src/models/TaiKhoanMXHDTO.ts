import { HocVienDTO } from "@/models/HocVienDTO";
import { BaiVietMXHDTO } from "@/models/BaiVietMXHDTO";
import { BinhLuanBaiVietMXHDTO } from "@/models/BinhLuanBaiVietMXHDTO";
import { CamXucBaiVietMXHDTO } from "@/models/CamXucBaiVietMXHDTO";
import { CamXucBinhLuanMXHDTO } from "@/models/CamXucBinhLuanMXHDTO";

export interface TaiKhoanMXHDTO {
  id: number;
  hocVienId: number;
  linkAnhDaiDien: string;
  linkAnhBia: string;
  bietDanh: string;
  tieuSuCaNhan: string;
  tenTaiKhoan: string;
  hocVien: HocVienDTO;
  baiVietMXH: BaiVietMXHDTO[];
  binhLuanBaiVietMXH: BinhLuanBaiVietMXHDTO[];
  camXucBaiVietMXH: CamXucBaiVietMXHDTO[];
  camXucBinhLuanMXH: CamXucBinhLuanMXHDTO[];
}
