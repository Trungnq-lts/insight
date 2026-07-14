

import { HocVienDTO } from '@/models/HocVienDTO'; 

export interface PhanCongTroGiangDTO { 
    id: number;
    hocVienId: number;
    troGiangId: number;
    hocVien: HocVienDTO;
    troGiang: HocVienDTO;
}