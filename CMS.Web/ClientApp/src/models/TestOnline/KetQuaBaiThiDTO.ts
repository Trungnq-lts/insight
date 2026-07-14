

import { BaiThiDTO } from '@/models/TestOnline/BaiThiDTO'; 

export interface KetQuaBaiThiDTO { 
    id: number;
    baiThiId: number;
    ngayCham: Date;
    tongDiemCham: number;
    tongDiemToiDa: number;
    baiThi: BaiThiDTO;
}