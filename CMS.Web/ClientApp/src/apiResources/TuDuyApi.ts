
import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ThuocTinhDanhGiaDTO } from '@/models/ThuocTinhDanhGiaDTO';
export interface GetTuDuyParams extends Pagination {
    keywords?: string
}
class TuDuyApi extends BaseApi {
    getTuDuy(getTuDuyParams: GetTuDuyParams) {
    return new Promise<PaginatedResponse<ThuocTinhDanhGiaDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/TuDuy`, { params: getTuDuyParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getTuDuyById(id: number) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TuDuy/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createTuDuy(tuDuyDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/TuDuy`, tuDuyDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateTuDuy(id: number, tuDuyDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/TuDuy/${id}`, tuDuyDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteTuDuy(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/TuDuy/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new TuDuyApi();
