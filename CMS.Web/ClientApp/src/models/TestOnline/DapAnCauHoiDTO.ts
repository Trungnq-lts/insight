

import { CauHoiDTO } from './CauHoiDTO'; 

export interface DapAnCauHoiDTO { 
    id: number;
    cauHoiId: number;
    tenDapAn: string;
    giaTri: string;
    thuTu: number;
    cauHoi: CauHoiDTO;
}