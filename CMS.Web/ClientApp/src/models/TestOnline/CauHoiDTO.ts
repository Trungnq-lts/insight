import { MucDoDTO } from "./MucDoDTO";
import { KhoCauHoiDTO } from "./KhoCauHoiDTO";
import { DangCauHoiDTO } from "./DangCauHoiDTO";
import { DapAnCauHoiDTO } from "./DapAnCauHoiDTO";

export interface CauHoiDTO {
  id: number;
  tenCauHoi: string;
  kyHieu: string;
  moTa: string;
  tienTo: string;
  hauTo: string;
  giaTriDapAn: string;
  dangCauHoiId: number;
  khoCauHoiId: number;
  mucDoId: number;
  showTenCauHoi: boolean;
  dangCauHoi: DangCauHoiDTO;
  khoCauHoi: KhoCauHoiDTO;
  mucDo: MucDoDTO;
  dapAnCauHoi: DapAnCauHoiDTO[];
}
