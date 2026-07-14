import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { CamXucBaiVietMXHDTO } from "@/models/CamXucBaiVietMXHDTO";
export interface GetCamXucBaiVietMXHParams extends Pagination {
  keywords?: string;
}

class CamXucBaiVietMXHApi extends BaseApi {
  getCamXucBaiVietMXH(getCamXucBaiVietMXHParams: GetCamXucBaiVietMXHParams) {
    return new Promise<PaginatedResponse<CamXucBaiVietMXHDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/CamXucBaiVietMXH`, { params: getCamXucBaiVietMXHParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getCamXucBaiVietMXHById(id: number) {
    return new Promise<CamXucBaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/CamXucBaiVietMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createCamXucBaiVietMXH(
    baiVietId: number,
    camXucBaiVietMXHDTO: CamXucBaiVietMXHDTO
  ) {
    return new Promise<CamXucBaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/CamXucBaiVietMXH/${baiVietId}`, camXucBaiVietMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateCamXucBaiVietMXH(id: number, camXucBaiVietMXHDTO: CamXucBaiVietMXHDTO) {
    return new Promise<CamXucBaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/CamXucBaiVietMXH/${id}`, camXucBaiVietMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteCamXucBaiVietMXH(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/CamXucBaiVietMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new CamXucBaiVietMXHApi();
