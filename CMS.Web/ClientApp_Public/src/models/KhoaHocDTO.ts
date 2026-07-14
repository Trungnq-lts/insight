

import { DangKyHocDTO } from '@/models/DangKyHocDTO';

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
}