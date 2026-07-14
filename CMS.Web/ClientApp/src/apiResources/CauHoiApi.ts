import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { CauHoiDTO } from "@/models/TestOnline/CauHoiDTO";
export interface GetCauHoiParams extends Pagination {
  keywords?: string;
  dangCauHoiId?: number;
  dsKhoCauHoiId?: any[];
  mucDoId?: number;
}

class CauHoiApi extends BaseApi {
  getCauHoi(getCauHoiParams: GetCauHoiParams) {
    return new Promise<PaginatedResponse<CauHoiDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/CauHoi`, { params: getCauHoiParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getSuggestKyHieu(khoCauHoiId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(`api/CauHoi/goiykyhieu/${khoCauHoiId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getCauHoiById(id: number) {
    return new Promise<CauHoiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/CauHoi/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createCauHoi(cauHoiDTO: CauHoiDTO) {
    return new Promise<CauHoiDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/CauHoi`, cauHoiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateCauHoi(id: number, cauHoiDTO: CauHoiDTO) {
    return new Promise<CauHoiDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/CauHoi/${id}`, cauHoiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteCauHoi(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/CauHoi/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new CauHoiApi();
