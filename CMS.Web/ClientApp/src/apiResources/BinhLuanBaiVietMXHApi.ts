import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { BinhLuanBaiVietMXHDTO } from "@/models/BinhLuanBaiVietMXHDTO";
export interface GetBinhLuanBaiVietMXHParams extends Pagination {
  keywords?: string;
}
export interface GetBinhLuanByBaiVietMXHParams extends Pagination {
//   baiVietId?: number;
}
class BinhLuanBaiVietMXHApi extends BaseApi {
  getBinhLuanBaiVietMXH(
    getBinhLuanBaiVietMXHParams: GetBinhLuanBaiVietMXHParams
  ) {
    return new Promise<PaginatedResponse<BinhLuanBaiVietMXHDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/BinhLuanBaiVietMXH`, {
          params: getBinhLuanBaiVietMXHParams,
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
  getBinhLuanByBaiVietMXHId(
    baiVietId: number,
    getBinhLuanByBaiVietMXHParams: GetBinhLuanByBaiVietMXHParams
  ) {
    return new Promise<PaginatedResponse<BinhLuanBaiVietMXHDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(
          `api/BinhLuanBaiVietMXH/dsBinhLuan/${baiVietId}`,
          { params: getBinhLuanByBaiVietMXHParams }
        )
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getBinhLuanBaiVietMXHById(id: number) {
    return new Promise<BinhLuanBaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/BinhLuanBaiVietMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createBinhLuanBaiVietMXH(binhLuanBaiVietMXHDTO: BinhLuanBaiVietMXHDTO) {
    return new Promise<BinhLuanBaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/BinhLuanBaiVietMXH`, binhLuanBaiVietMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateBinhLuanBaiVietMXH(
    id: number,
    binhLuanBaiVietMXHDTO: BinhLuanBaiVietMXHDTO
  ) {
    return new Promise<BinhLuanBaiVietMXHDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/BinhLuanBaiVietMXH/${id}`, binhLuanBaiVietMXHDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteBinhLuanBaiVietMXH(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/BinhLuanBaiVietMXH/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new BinhLuanBaiVietMXHApi();
