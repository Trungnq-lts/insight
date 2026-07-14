import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { DangKyHocDTO } from "@/models/DangKyHocDTO";
import { GiamSatHocTapDTO } from "@/models/GiamSatHocTapDTO";
export interface GetDangKyHocParams extends Pagination {
  keywords?: string;
}

export interface GetGiamSatHocTapParams extends Pagination {
  tenHocVien?: string;
  khoaHocId?: number;
  caHoc?: number;
  tinhTrangBaiTap?: number;
  lopHocId?: number;
  baiTapDaLamTu?: number;
  baiTapDaLamDen?: number;
  sortType?: number;
  trangThaiId?: number;
  trungTamId?: number;
  troGiangId?: string
}

class DangKyHocApi extends BaseApi {
  getDangKyHoc(getDangKyHocParams: GetDangKyHocParams) {
    return new Promise<PaginatedResponse<DangKyHocDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DangKyHoc`, { params: getDangKyHocParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getGiamSatHocTap(getGiamSatHocTapParams: GetGiamSatHocTapParams) {
    return new Promise<PaginatedResponse<GiamSatHocTapDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DangKyHoc/giamsathoctap`, {
          params: getGiamSatHocTapParams,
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
  getDangKyHocById(id: number) {
    return new Promise<DangKyHocDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DangKyHoc/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createDangKyHoc(dangKyHocDTO: DangKyHocDTO) {
    return new Promise<DangKyHocDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DangKyHoc`, dangKyHocDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDangKyHoc(id: number, dangKyHocDTO: DangKyHocDTO) {
    return new Promise<DangKyHocDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/DangKyHoc/${id}`, dangKyHocDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteDangKyHoc(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/DangKyHoc/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new DangKyHocApi();
