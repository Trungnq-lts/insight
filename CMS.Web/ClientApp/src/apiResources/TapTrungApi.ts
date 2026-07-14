
import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ThuocTinhDanhGiaDTO } from '@/models/ThuocTinhDanhGiaDTO';
export interface GetTapTrungParams extends Pagination {
    keywords?: string
}
class TapTrungApi extends BaseApi {
    getTapTrung(getTapTrungParams: GetTapTrungParams) {
    return new Promise<PaginatedResponse<ThuocTinhDanhGiaDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/TapTrung`, { params: getTapTrungParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getTapTrungById(id: number) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TapTrung/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createTapTrung(tapTrungDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/TapTrung`, tapTrungDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateTapTrung(id: number, tapTrungDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/TapTrung/${id}`, tapTrungDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteTapTrung(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/TapTrung/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new TapTrungApi();
