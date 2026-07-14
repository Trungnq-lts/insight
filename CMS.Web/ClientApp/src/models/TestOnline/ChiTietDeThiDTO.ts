

import { DeThiDTO } from './DeThiDTO';
import { CauHoiDTO } from './CauHoiDTO'; 

export interface ChiTietDeThiDTO { 
    id: number;
    deThiId: number;
    cauHoiId: number;
    batBuocTraLoi: boolean;
    thuTu: number;
    hienThiSoThuTu: boolean;
    phuThuocVaoCauHoiId: number;
    giaTriPhuThuoc: string;
    diemToiDa: number;
    daoDapAn: boolean;
    deThi: DeThiDTO;
    cauHoi: CauHoiDTO;
}