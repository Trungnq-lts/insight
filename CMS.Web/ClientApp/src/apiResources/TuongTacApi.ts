import { HocVienDTO } from "./../models/HocVienDTO";
import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { TuongTacDTO } from "@/models/TuongTacDTO";
export interface GetTuongTacParams extends Pagination {
  thongTinId?: number;
}
class TuongTacApi extends BaseApi {
  getTuongTacByThongTinId(
    thongTinId: number,
    getTuongTacParams: GetTuongTacParams
  ) {
    return new Promise<PaginatedResponse<TuongTacDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/TuongTac/dsbinhluan/${thongTinId}`, {
          params: getTuongTacParams,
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

  getTuongTacById(id: number) {
    return new Promise<TuongTacDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TuongTac/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createTuongTac(TuongTacDTO: TuongTacDTO) {
    return new Promise<TuongTacDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/TuongTac`, TuongTacDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateTuongTac(id: number, TuongTacDTO: TuongTacDTO) {
    return new Promise<TuongTacDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/TuongTac/${id}`, TuongTacDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteTuongTac(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/TuongTac/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new TuongTacApi();
