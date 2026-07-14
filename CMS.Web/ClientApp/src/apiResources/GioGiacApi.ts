
import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ThuocTinhDanhGiaDTO } from '@/models/ThuocTinhDanhGiaDTO';
export interface GetGioGiacParams extends Pagination {
    keywords?: string
}
class GioGiacApi extends BaseApi {
    getGioGiac(getGioGiacParams: GetGioGiacParams) {
    return new Promise<PaginatedResponse<ThuocTinhDanhGiaDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/GioGiac`, { params: getGioGiacParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getGioGiacById(id: number) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/GioGiac/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createGioGiac(gioGiacDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/GioGiac`, gioGiacDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateGioGiac(id: number, gioGiacDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/GioGiac/${id}`, gioGiacDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteGioGiac(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/GioGiac/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new GioGiacApi();
