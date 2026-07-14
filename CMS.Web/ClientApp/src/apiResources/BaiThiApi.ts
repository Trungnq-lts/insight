import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { BaiThiDTO } from "@/models/TestOnline/BaiThiDTO";
export interface GetBaiThiParams extends Pagination {
  keywords?: string;
}

class BaiThiApi extends BaseApi {
  getBaiThi(deThiId: number, getBaiThiParams: GetBaiThiParams) {
    return new Promise<PaginatedResponse<BaiThiDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/BaiThi/dethi/${deThiId}`, { params: getBaiThiParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  // getBaiThiById(id: number) {
  //   return new Promise<BaiThiDTO>((resolve: any, reject: any) => {
  //     HTTP.get(`api/BaiThi/${id}`)
  //       .then((response) => {
  //         resolve(response.data);
  //       })
  //       .catch((error) => {
  //         reject(error);
  //       });
  //   });
  // }
  // createBaiThi(BaiThiDTO: BaiThiDTO) {
  //   return new Promise<BaiThiDTO>((resolve: any, reject: any) => {
  //     HTTP.post(`api/BaiThi`, BaiThiDTO)
  //       .then((response) => {
  //         resolve(response.data);
  //       })
  //       .catch((error) => {
  //         reject(error);
  //       });
  //   });
  // }
  // updateBaiThi(id: number, BaiThiDTO: BaiThiDTO) {
  //   return new Promise<BaiThiDTO>((resolve: any, reject: any) => {
  //     HTTP.put(`api/BaiThi/${id}`, BaiThiDTO)
  //       .then((response) => {
  //         resolve(response.data);
  //       })
  //       .catch((error) => {
  //         reject(error);
  //       });
  //   });
  // }
  deleteBaiThi(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/BaiThi/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new BaiThiApi();
