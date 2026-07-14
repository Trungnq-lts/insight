import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { BaiVietMXHDTO } from "@/models/BaiVietMXHDTO";
export interface GetBaiVietMXHParams extends Pagination {
  keywords?: string;
}
export interface GetBaiVietMXHByUsernameParams extends Pagination {
    username: string;
  }
class BaiVietMXHApi extends BaseApi {
  getBaiVietMXH(getBaiVietMXHParams: GetBaiVietMXHParams) {
    return new Promise<PaginatedResponse<BaiVietMXHDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/BaiVietMXH`, { params: getBaiVietMXHParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getBaiVietMXHByUsername(getBaiVietMXHByUsernameParams: GetBaiVietMXHByUsernameParams) {
    return new Promise<PaginatedResponse<BaiVietMXHDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/BaiVietMXH/user/${getBaiVietMXHByUsernameParams.username}`, { params: getBaiVietMXHByUsernameParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getBaiVietMXHById(id: number) {
    return new Promise<BaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/BaiVietMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createBaiVietMXH(baiVietMXHDTO: BaiVietMXHDTO) {
    return new Promise<BaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/BaiVietMXH`, baiVietMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateBaiVietMXH(id: number, baiVietMXHDTO: BaiVietMXHDTO) {
    return new Promise<BaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/BaiVietMXH/${id}`, baiVietMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteBaiVietMXH(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/BaiVietMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new BaiVietMXHApi();
