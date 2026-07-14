import { HocVienDTO } from "@/models/HocVienDTO";
import { MauTinNhanDTO } from "./MauTinNhanDTO";

export interface TinNhanDTO {
  id: number;
  mauTinNhanId: number;
  creatorId: number;
  updaterId: number;
  createdTime: Date;
  updatedTime: Date;
  noiDung: string;
  thuTu: number;
  creator: HocVienDTO;
  updater: HocVienDTO;
  mauTinNhan: MauTinNhanDTO;
}
