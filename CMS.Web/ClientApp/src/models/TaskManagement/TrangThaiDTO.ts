import { CongViecDTO } from "./CongViecDTO";
export interface TrangThaiDTO {
  id: number;
  tenTrangThai: string;
  congViec: CongViecDTO[];
}
