import { LyDoHocVienThamGiaDTO } from '@/models/LyDoHocVienThamGiaDTO'; 

export interface LyDoThamGiaDTO { 
    id: number;
    noiDungLyDo: string;
    lyDoHocVienThamGia: LyDoHocVienThamGiaDTO[];
}