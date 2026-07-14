import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { TaiKhoanMXHDTO } from "@/models/TaiKhoanMXHDTO";
export interface GetTaiKhoanMXHParams extends Pagination {
  keywords?: string;
}
class TaiKhoanMXHApi extends BaseApi {
  getTaiKhoanMXH(getTaiKhoanMXHParams: GetTaiKhoanMXHParams) {
    return new Promise<PaginatedResponse<TaiKhoanMXHDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/TaiKhoanMXH`, { params: getTaiKhoanMXHParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getTaiKhoanMXHByUsername(username: string) {
    return new Promise<TaiKhoanMXHDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TaiKhoanMXH/profile/${username}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getTaiKhoanMXHCuaToi() {
    return new Promise<TaiKhoanMXHDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TaiKhoanMXH/myaccount`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getTaiKhoanMXHById(id: number) {
    return new Promise<TaiKhoanMXHDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TaiKhoanMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createTaiKhoanMXH(taiKhoanMXHDTO: TaiKhoanMXHDTO) {
    return new Promise<TaiKhoanMXHDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/TaiKhoanMXH`, taiKhoanMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateTaiKhoanMXH(id: number, taiKhoanMXHDTO: TaiKhoanMXHDTO) {
    return new Promise<TaiKhoanMXHDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/TaiKhoanMXH/${id}`, taiKhoanMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteTaiKhoanMXH(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/TaiKhoanMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new TaiKhoanMXHApi();
