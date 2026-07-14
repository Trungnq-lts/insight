

import { CauHoiDTO } from '@/models/TestOnline/CauHoiDTO'; 

export interface ChiTietBaiThiDTO { 
    id: number;
    baiThiId: number;
    cauHoiId: number;
    cauTraLoi: string;
    diemCham: number;
    cauHoi: CauHoiDTO;
}