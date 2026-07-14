import { TienDoHocDTO } from "@/models/TienDoHocDTO";
import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { LamBaiTapDTO } from "@/models/LamBaiTapDTO";
import { HocVienLamBaiTapDTO } from "@/models/HocVienLamBaiTapDTO";
import { LuuBaiLamDTO } from "@/models/LuuBaiLamDTO";
import { ReviewBaiLamDTO } from "@/models/ReviewBaiLamDTO";
export interface GetLamBaiTapParams extends Pagination {
  keywords?: string;
}
export interface GetLamBaiTapHocVienParams extends Pagination {
  chiTietMonHocId?: number;
  tinhTrang?: number;
  laBatBuoc?: number;
}
export interface GetGiamSatLamBaiTapParams extends Pagination {
  monHocId: number;
  chiTietMonHocId?: number;
  tinhTrang?: number;
  laBatBuoc?: number;
}
class LamBaiTapApi extends BaseApi {
  getLamBaiTap(getLamBaiTapParams: GetLamBaiTapParams) {
    return new Promise<PaginatedResponse<LamBaiTapDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/LamBaiTap`, { params: getLamBaiTapParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getLamBaiTapById(id: number) {
    return new Promise<LamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/LamBaiTap/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createLamBaiTap(lamBaiTapDTO: LamBaiTapDTO) {
    return new Promise<LamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/LamBaiTap`, lamBaiTapDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateLamBaiTap(id: number, lamBaiTapDTO: LamBaiTapDTO) {
    return new Promise<LamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/LamBaiTap/${id}`, lamBaiTapDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteLamBaiTap(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/LamBaiTap/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getChiTietBaiTap(dangKyHocId: number, baiTapId: number) {
    return new Promise<HocVienLamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/LamBaiTap/khoahoc/${dangKyHocId}/baitap/${baiTapId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getChiTietBaiLam(dangKyHocId: number, baiTapId: number) {
    return new Promise<LamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/LamBaiTap/khoahoc/${dangKyHocId}/baitap/${baiTapId}/bailam`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  luuNhapBaiLam(
    dangKyHocId: number,
    baiTapId: number,
    tepYeuCauId: number,
    luuBaiLam: LuuBaiLamDTO
  ) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.post(
        `api/LamBaiTap/khoahoc/${dangKyHocId}/baitap/${baiTapId}/tepyeucau/${tepYeuCauId}/luunhap`,
        luuBaiLam
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  submitBaiLam(
    dangKyHocId: number,
    baiTapId: number,
    tepYeuCauId: number,
    luuBaiLam: LuuBaiLamDTO
  ) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.post(
        `api/LamBaiTap/khoahoc/${dangKyHocId}/baitap/${baiTapId}/tepyeucau/${tepYeuCauId}/submit`,
        luuBaiLam
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getChiTietBaiTapHocVien(
    hocVienId: number,
    dangKyHocId: number,
    baiTapId: number
  ) {
    return new Promise<HocVienLamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.get(
        `api/LamBaiTap/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/baitap/${baiTapId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getChiTietBaiLamHocVien(
    hocVienId: number,
    dangKyHocId: number,
    baiTapId: number
  ) {
    return new Promise<LamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.get(
        `api/LamBaiTap/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/baitap/${baiTapId}/bailam`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  reviewBaiLam(
    dangKyHocId: number,
    baiTapId: number,
    tepYeuCauId: number,
    reviewBaiLam: ReviewBaiLamDTO
  ) {
    return new Promise<LamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.post(
        `api/LamBaiTap/khoahoc/${dangKyHocId}/baitap/${baiTapId}/tepyeucau/${tepYeuCauId}/review`,
        reviewBaiLam
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getLamBaiTapHocVien(
    dangKyHocId: number,
    monHocId: number,
    getLamBaiTapHocVienParams: GetLamBaiTapHocVienParams
  ) {
    return new Promise<PaginatedResponse<LamBaiTapDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(
          `api/LamBaiTap/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}`,
          { params: getLamBaiTapHocVienParams }
        )
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getGiamSatLamBaiTap(
    hocVienId: number,
    dangKyHocId: number,
    getGiamSatLamBaiTapParams: GetGiamSatLamBaiTapParams
  ) {
    return new Promise<PaginatedResponse<LamBaiTapDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/LamBaiTap/hocvien/${hocVienId}/khoahoc/${dangKyHocId}`, {
          params: getGiamSatLamBaiTapParams,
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
  getBaiGiaiMau(dangKyHocId: number, baiTapId: number, tepYeuCauId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/LamBaiTap/khoahoc/${dangKyHocId}/baitap/${baiTapId}/tepyeucau/${tepYeuCauId}/baigiaimau`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDung(
    hocVienId: number,
    dangKyHocId: number,
    monHocId: number,
    danhSachBaiTapId: any[]
  ) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.put(
        `api/LamBaiTap/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/updateDung`,
        danhSachBaiTapId
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateThoiGianBatDauHoc(dangKyHocId: number, monHocId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.put(`api/LamBaiTap/khoahoc/${dangKyHocId}/monhoc/${monHocId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new LamBaiTapApi();
