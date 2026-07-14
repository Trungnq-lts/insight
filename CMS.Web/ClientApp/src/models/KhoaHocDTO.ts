

import { DangKyHocDTO } from '@/models/DangKyHocDTO';
import { KhoaMonHocDTO } from '@/models/KhoaMonHocDTO';
import { TrungTamDTO } from '@/models/TrungTamDTO'; 

export interface KhoaHocDTO { 
    id: number;
    trungTamId: number;
    tenKhoa: string;
    anhDaiDien: string;
    kyHieu: string;
    gioiThieu: string;
    linkAnhMinhHoa: string;
    tenMonHoc: string[];
    monHocId: number,
    hienThi: boolean;
    dangKyHoc: DangKyHocDTO[];
    khoaMonHoc: KhoaMonHocDTO[];
    trungTam: TrungTamDTO;
}