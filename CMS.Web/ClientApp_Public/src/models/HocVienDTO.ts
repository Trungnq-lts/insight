
import { DangKyHocDTO } from '@/models/DangKyHocDTO';
import { TruongDaiHocDTO } from '@/models/TruongDaiHocDTO';
import { LichHocDTO } from '@/models/LichHocDTO';
import { LyDoHocVienThamGiaDTO } from '@/models/LyDoHocVienThamGiaDTO'; 

export interface HocVienDTO { 
    id: number;
    nguoiDungId: number;
    tinhThanhId?: number;
    quanHuyenId?: number;
    xaPhuongId?: number;
    truongDaiHocId: number;
    hoTen: string;
    ngaySinh: Date;
    sdt: string;
    cmtnd: string;
    diaChi: string;
    linkAnhCaNhan: string;
    linkAnhMatTruoc: string;
    linkAnhMatSau: string;
    account: string;
    bietQuaFaceBook: boolean;
    bietQuaWeb: boolean;
    bietQuaGioiThieu: boolean;
    tenNguoiGioiThieu: string;
    email: string;
    linkFaceBook: string;
    linkSkype: string;
    linkZalo: string;
    daDienDu: boolean;
    tenKhoa: string;
    namThu: number;
    dangKyHoc: DangKyHocDTO[];
    truongDaiHoc: TruongDaiHocDTO;
    lichHoc: LichHocDTO[];
    lyDoHocVienThamGia: LyDoHocVienThamGiaDTO[];
}