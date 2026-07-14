import { HocVienDTO } from "@/models/HocVienDTO";
import { TinNhanDTO } from "./TinNhanDTO";

export interface MauTinNhanDTO {
  id: number;
  creatorId: number;
  updaterId: number;
  createdTime: Date;
  updatedTime: Date;
  tenMau: string;
  ghiChu: string;
  creator: HocVienDTO;
  updater: HocVienDTO;
  tinNhans: TinNhanDTO[];
  showPreview: Boolean;
}
