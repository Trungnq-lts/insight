import { TrangThaiDTO } from '@/models/TrangThaiDTO';
import { HocVienDTO } from '@/models/HocVienDTO';
export interface TrangThaiHocVienDTO {
    id: number;
    hocVienId: number;
    trangThaiId: number;
    ngayTao: Date;
    ghiChu: string;
    hocVien: HocVienDTO;
    trangThai: TrangThaiDTO;
  }