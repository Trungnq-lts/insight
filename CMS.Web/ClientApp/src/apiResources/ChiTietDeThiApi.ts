import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { ChiTietDeThiDTO } from "@/models/TestOnline/ChiTietDeThiDTO";
export interface GetChiTietDeThiParams extends Pagination {
  deThiId: number;
}

class ChiTietDeThiApi extends BaseApi {
  getChiTietDeThi(getChiTietDeThiParams: GetChiTietDeThiParams) {
    return new Promise<PaginatedResponse<ChiTietDeThiDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/ChiTietDeThi`, { params: getChiTietDeThiParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getChiTietDeThiById(id: number) {
    return new Promise<ChiTietDeThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/ChiTietDeThi/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createChiTietDeThi(chiTietDeThiDTO: ChiTietDeThiDTO) {
    return new Promise<ChiTietDeThiDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/ChiTietDeThi`, chiTietDeThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateChiTietDeThi(id: number, chiTietDeThiDTO: ChiTietDeThiDTO) {
    return new Promise<ChiTietDeThiDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/ChiTietDeThi/${id}`, chiTietDeThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteChiTietDeThi(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/ChiTietDeThi/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new ChiTietDeThiApi();
