
import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ThuocTinhDanhGiaDTO } from '@/models/ThuocTinhDanhGiaDTO';
export interface GetSuPhamParams extends Pagination {
    keywords?: string
}
class SuPhamApi extends BaseApi {
    getSuPham(getSuPhamParams: GetSuPhamParams) {
    return new Promise<PaginatedResponse<ThuocTinhDanhGiaDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/SuPham`, { params: getSuPhamParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getSuPhamById(id: number) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/SuPham/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createSuPham(suPhamDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/SuPham`, suPhamDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateSuPham(id: number, suPhamDTO: ThuocTinhDanhGiaDTO) {
    return new Promise<ThuocTinhDanhGiaDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/SuPham/${id}`, suPhamDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteSuPham(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/SuPham/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new SuPhamApi();
