import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { LichSuTruyCapDTO } from "@/models/LichSuTruyCapDTO";
export interface GetLichSuTruyCapParams extends Pagination {
  keywords?: string;
  hocVienId?: number;
  ngay?: Date;
}

class LichSuTruyCapApi extends BaseApi {
  getLichSuTruyCap(getLichSuTruyCapParams: GetLichSuTruyCapParams) {
    return new Promise<PaginatedResponse<LichSuTruyCapDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/LichSuTruyCap`, { params: getLichSuTruyCapParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getLichSuTruyCapById(id: number) {
    return new Promise<LichSuTruyCapDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/LichSuTruyCap/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createLichSuTruyCap(lichSuTruyCapDTO: LichSuTruyCapDTO) {
    return new Promise<LichSuTruyCapDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/LichSuTruyCap`, lichSuTruyCapDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateLichSuTruyCap(id: number, lichSuTruyCapDTO: LichSuTruyCapDTO) {
    return new Promise<LichSuTruyCapDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/LichSuTruyCap/${id}`, lichSuTruyCapDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteLichSuTruyCap(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/LichSuTruyCap/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new LichSuTruyCapApi();
