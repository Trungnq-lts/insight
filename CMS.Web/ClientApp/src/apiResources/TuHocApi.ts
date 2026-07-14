
import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ThuocTinhDanhGiaDTO } from '@/models/ThuocTinhDanhGiaDTO';
export interface GetTuHocParams extends Pagination {
    keywords?: string
}
class TuHocApi extends BaseApi {
    getTuHoc(getTuHocParams: GetTuHocParams) {
    return new Promise<PaginatedResponse<ThuocTinhDanhGiaDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/TuHoc`, { params: getTuHocParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getTuHocById(id: number) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/TuHoc/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createTuHoc(tuHocDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/TuHoc`, tuHocDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateTuHoc(id: number, tuHocDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/TuHoc/${id}`, tuHocDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteTuHoc(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/TuHoc/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new TuHocApi();
