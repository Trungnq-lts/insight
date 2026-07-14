import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { HocVienDTO } from "@/models/HocVienDTO";
import { DiemDanhHocVienDTO } from "../models/DiemDanhHocVienDTO";
import { DangKyHocDTO } from "@/models/DangKyHocDTO";
import { HocVienDiemDanhDTO } from "../models/HocVienDiemDanhDTO";
import { HocLieuChiTietMonDTO } from "../models/HocLieuChiTietMonDTO";
import { TrangThaiHocVienDTO } from "../models/TrangThaiHocVienDTO";
import { ThongTinHocTapDTO } from "@/models/ThongTinHocTapDTO";
export interface GetHocVienParams extends Pagination {
  keywords?: string;
  trungTamId?: number;
  khoaHocId?: number;
  lopHocId?: number;
  trangThaiId?: number;
  goiHocChinhThuc?: any;
  hinhThucHocOnline?: any;
  goiHoc?: number;
  dotTuyenSinhId?: number;
}
export interface GetLichSuDiemDanhCaNhanParams extends Pagination {
  trangThaiDiemDanh?: number;
  tuNgay?: Date;
  denNgay?: Date;
}
export interface GetDanhSachDiemDanhParams extends Pagination {
  keywords: string;
  tuNgayDiemDanh: Date;
  denNgayDiemDanh: Date;
  trangThaiDiemDanh?: number;
  caHoc?: number;
  lopHocId?: number;
  hinhThucHoc?: number;
  trangThaiId?: number;
}
export interface GetDanhSachKhoaHocDangKyParams extends Pagination {
  trungTamId?: number;
}
export interface GetDanhSachTrangThaiHocVienParams extends Pagination {}
export interface GetHocLieuChiTietMonParams extends Pagination {
  dangKyHocId: number;
  keywords?: string;
}

class HocVienApi extends BaseApi {
  getHocVien(getHocVienParams: GetHocVienParams) {
    return new Promise<PaginatedResponse<HocVienDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien`, { params: getHocVienParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getHocVienById(id: number) {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/HocVien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getHocVienByUsername() {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/HocVien/gethocvienbyusername`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createHocVien(hocVienDTO: HocVienDTO) {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/HocVien`, hocVienDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateHocVien(id: number, hocVienDTO: HocVienDTO) {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/HocVien/${id}`, hocVienDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateThongTinCaNhanHocVien(id: number, hocVienDTO: HocVienDTO) {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/HocVien/capnhatthongtincanhan`, hocVienDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteHocVien(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/HocVien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getThongTinHocVien() {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/HocVien/thongtincanhan`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getThongTinHocTap() {
    return new Promise<ThongTinHocTapDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/HocVien/thongtinhoctap`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  //uploadAnh() {
  //    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
  //        HTTP.post(`api/fileupload/upload`, hocVienDTO)
  //            .then((response) => {
  //                resolve(response.data);
  //            }).catch((error) => {
  //                reject(error);
  //            })
  //    });
  //}
  getLichSuDiemDanhCaNhan(
    getLichSuDiemDanhCaNhanParams: GetLichSuDiemDanhCaNhanParams
  ) {
    return new Promise<PaginatedResponse<DiemDanhHocVienDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/lichsudiemdanh`, {
          params: getLichSuDiemDanhCaNhanParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhSachDiemDanh(getDanhSachDiemDanhParams: GetDanhSachDiemDanhParams) {
    return new Promise<PaginatedResponse<HocVienDiemDanhDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/diemdanhhocvien`, {
          params: getDanhSachDiemDanhParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhSachKhoaHocDangKy(
    getDanhSachKhoaHocDangKyParams: GetDanhSachKhoaHocDangKyParams
  ) {
    return new Promise<PaginatedResponse<DangKyHocDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/khoahocdangky`, {
          params: getDanhSachKhoaHocDangKyParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhSachKhoaHocChuaDangKy(
    getDanhSachKhoaHocDangKyParams: GetDanhSachKhoaHocDangKyParams
  ) {
    return new Promise<PaginatedResponse<DangKyHocDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/khoahocchuadangky`, {
          params: getDanhSachKhoaHocDangKyParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhSachKhoaHocHocVien(
    hocVienId: number,
    getDanhSachKhoaHocDangKyParams: GetDanhSachKhoaHocDangKyParams
  ) {
    return new Promise<PaginatedResponse<DangKyHocDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/${hocVienId}/khoahocdangky`, {
          params: getDanhSachKhoaHocDangKyParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhSachTrangThaiHocVien(
    hocVienId: number,
    getDanhSachTrangThaiHocVienParams: GetDanhSachTrangThaiHocVienParams
  ) {
    return new Promise<PaginatedResponse<TrangThaiHocVienDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/${hocVienId}/trangthaihocvien`, {
          params: getDanhSachTrangThaiHocVienParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getGiamSatDanhSachKhoaHocHocVien(
    hocVienId: number,
    getDanhSachKhoaHocDangKyParams: GetDanhSachKhoaHocDangKyParams
  ) {
    return new Promise<PaginatedResponse<DangKyHocDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/${hocVienId}/giamsat/khoahocdangky`, {
          params: getDanhSachKhoaHocDangKyParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  diemDanhHocVienAsync(diemDanhHocVien: DiemDanhHocVienDTO) {
    return new Promise<boolean>((resolve: any, reject: any) => {
      HTTP.post(`api/HocVien/diemdanhhocvien`, diemDanhHocVien)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getHocLieuChiTietMon(
    chiTietMonHocId: number,
    getHocLieuChiTietMonParams: GetHocLieuChiTietMonParams
  ) {
    return new Promise<PaginatedResponse<HocLieuChiTietMonDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/HocVien/hoclieumon/${chiTietMonHocId}`, {
          params: getHocLieuChiTietMonParams,
        })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  tuyenSinhHocVien(hocVienDTO: HocVienDTO) {
    return new Promise<HocVienDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/HocVien/dangkytuyensinh`, hocVienDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  passMonHoc(hocVienId: number, dangKyHocId: number, monHocId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.put(
        `api/HocVien/${hocVienId}/khoahoc/${dangKyHocId}/monhoc/${monHocId}/passmonhoc`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getTienDoMonHienTai(dangKyHocId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(`api/HocVien/khoahoc/${dangKyHocId}/tiendohientai`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new HocVienApi();
