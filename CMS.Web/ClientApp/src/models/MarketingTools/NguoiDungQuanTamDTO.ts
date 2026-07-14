import { HocVienDTO } from "../HocVienDTO";

export interface NguoiDungQuanTamDTO {
  id: number;
  creatorId: number;
  updaterId: number;
  createdTime: Date;
  updatedTime: Date;
  trangThaiSetTime: Date;
  linkFacebook: string;
  facebookUserId: string;
  hoTen: string;
  sdt: string;
  trangThaiHienTai: number;
  ghiChu: string;
  creator: HocVienDTO;
  updater: HocVienDTO;
}
