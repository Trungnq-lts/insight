

import { DeThiDTO } from './DeThiDTO';
import { KhoCauHoiDTO } from './KhoCauHoiDTO'; 

export interface NguonDeThiDTO { 
    id: number;
    deThiId: number;
    khoCauHoiId: number;
    deThi: DeThiDTO;
    khoCauHoi: KhoCauHoiDTO;
}