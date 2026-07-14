import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { MonHocDTO } from "@/models/MonHocDTO";
export interface GetMonHocParams extends Pagination {
  keywords?: string;
  isInclude: boolean;
  khoaHocId?: number;
}

class MonHocApi extends BaseApi {
  getMonHoc(getMonHocParams: GetMonHocParams) {
    return new Promise<PaginatedResponse<MonHocDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/MonHoc`, { params: getMonHocParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getMonHocById(id: number) {
    return new Promise<MonHocDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/MonHoc/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createMonHoc(monHocDTO: MonHocDTO) {
    return new Promise<MonHocDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/MonHoc`, monHocDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateMonHoc(id: number, monHocDTO: MonHocDTO) {
    return new Promise<MonHocDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/MonHoc/${id}`, monHocDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteMonHoc(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/MonHoc/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getMonHocHocVien(dangKyHocId: number) {
    return new Promise<MonHocDTO[]>((resolve: any, reject: any) => {
      HTTP.get(`api/MonHoc/hocvien/${dangKyHocId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getChiTietMonHocHocVien(dangKyHocId: number, monHocId: number) {
    return new Promise<MonHocDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/MonHoc/hocvien/${dangKyHocId}/monhoc/${monHocId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getGiamSatMonHoc(dangKyHocId: number) {
    return new Promise<MonHocDTO[]>((resolve: any, reject: any) => {
      HTTP.get(`api/MonHoc/giamsat/${dangKyHocId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new MonHocApi();
