import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { MauTinNhanDTO } from "@/models/MarketingTools/MauTinNhanDTO";
export interface GetMauTinNhanParams extends Pagination {
  keywords?: string;
}

class MauTinNhanApi extends BaseApi {
  getMauTinNhan(getMauTinNhanParams: GetMauTinNhanParams) {
    return new Promise<PaginatedResponse<MauTinNhanDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/MauTinNhan`, { params: getMauTinNhanParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getMauTinNhanById(id: number) {
    return new Promise<MauTinNhanDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/MauTinNhan/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createMauTinNhan(mauTinNhanDTO: MauTinNhanDTO) {
    return new Promise<MauTinNhanDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/MauTinNhan`, mauTinNhanDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateMauTinNhan(id: number, mauTinNhanDTO: MauTinNhanDTO) {
    return new Promise<MauTinNhanDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/MauTinNhan/${id}`, mauTinNhanDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteMauTinNhan(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/MauTinNhan/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new MauTinNhanApi();
