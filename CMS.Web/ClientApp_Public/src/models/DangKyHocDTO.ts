

import { HocVienDTO } from '@/models/HocVienDTO';
import { KhoaHocDTO } from '@/models/KhoaHocDTO';
import { DangHocDTO } from './DangHocDTO';

export interface DangKyHocDTO { 
    id: number;
    hocvienId: number;
    trungTamId: number;
    khoaHocId: number;
    tenKhoa?: string;
    anhDaiDien?: string;
    dangHocId: number;
    monHienTaiId: number;
    nguyenVong: string;
    hocXong: boolean;
    soTienDaDong: number;
    ngayDangKy: Date;
    dongHocPhi: boolean;
    ngayHenDong: Date;
    ngayHoanThanh: Date;
    isActive: boolean;
    ghiChu: string;
    giaGoiChuongTrinh?: number;
    laChinhThuc?: boolean;
    laOnline: boolean;
    dangHoc: DangHocDTO;
    hocVien?: HocVienDTO;
    khoaHoc?: KhoaHocDTO;
}