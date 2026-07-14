import { LyDoThamGiaDTO } from '../models/LyDoThamGiaDTO';
import { HocVienDTO } from '../models/HocVienDTO';
export interface LyDoHocVienThamGiaDTO { 
    id: number;
    hocVienId: number;
    lyDoThamGiaId: number;
    mota: string;
    hocVien: HocVienDTO;
    lyDoThamGia: LyDoThamGiaDTO;
}