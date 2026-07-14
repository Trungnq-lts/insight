

import { CauHoiDTO } from './CauHoiDTO'; 

export interface MucDoDTO { 
    id: number;
    tenMucDo: string;
    cauHoi: CauHoiDTO[];
}