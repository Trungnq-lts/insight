

import { DeThiDTO } from './DeThiDTO';
import { MucDoDTO } from './MucDoDTO'; 

export interface CauHinhDoKhoDTO { 
    id: number;
    deThiId: number;
    mucDoId: number;
    soLuongCauHoi: number;
    diem: number;
    daoDapAn: boolean;
    deThi: DeThiDTO;
    mucDo: MucDoDTO;
}