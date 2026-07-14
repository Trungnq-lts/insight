import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { PhanCongTroGiangDTO } from "@/models/PhanCongTroGiangDTO";
import { HocVienDiemDanhDTO } from "@/models/HocVienDiemDanhDTO";
export interface GetPhanCongTroGiangParams extends Pagination {
  keywords?: string;
  troGiangId?: number;
}
export interface GetDanhSachDiemDanhByTroGiangParams extends Pagination {
  keywords?: string;
  ngayDiemDanh: Date;
}
class PhanCongTroGiangApi extends BaseApi {
  getPhanCongTroGiang(getPhanCongTroGiangParams: GetPhanCongTroGiangParams) {
    return new Promise<PaginatedResponse<PhanCongTroGiangDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/PhanCongTroGiang`, { params: getPhanCongTroGiangParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhSachDiemDanhByTroGiang(
    getDiemDanhByTroGiangParams: GetDanhSachDiemDanhByTroGiangParams
  ) {
    return new Promise<PaginatedResponse<HocVienDiemDanhDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/PhanCongTroGiang/my-students`, {
          params: getDiemDanhByTroGiangParams,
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
  getPhanCongTroGiangByHocVienId(hocVienId: number) {
    return new Promise<PhanCongTroGiangDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/PhanCongTroGiang/hocvien/${hocVienId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createPhanCongTroGiang(phanCongTroGiangDTO: PhanCongTroGiangDTO) {
    return new Promise<PhanCongTroGiangDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/PhanCongTroGiang`, phanCongTroGiangDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updatePhanCongTroGiang(id: number, phanCongTroGiangDTO: PhanCongTroGiangDTO) {
    return new Promise<PhanCongTroGiangDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/PhanCongTroGiang/${id}`, phanCongTroGiangDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deletePhanCongTroGiang(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/PhanCongTroGiang/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new PhanCongTroGiangApi();
