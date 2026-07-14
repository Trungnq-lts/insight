import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { KhoaHocDTO } from '@/models/KhoaHocDTO';
export interface GetKhoaHocParams extends Pagination {
  keywords?: string;
  trungTamId?: number;
  hienThiTrongDangKy?: boolean;
}

class KhoaHocApi extends BaseApi {
    
    getKhoaHoc(getKhoaHocParams: GetKhoaHocParams) {
        return new Promise<PaginatedResponse<KhoaHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaHoc`, { params: getKhoaHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getKhoaHocX(getKhoaHocParams: GetKhoaHocParams) {
        return new Promise<PaginatedResponse<KhoaHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaHoc/danhsach`, { params: getKhoaHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getKhoaHocById(id: number) {
        return new Promise<KhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getKhoaHocByDangKyHocId(id: number) {
        return new Promise<KhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaHoc/dangkyhoc/${id}`)
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
    getKhoaHocHocVien(dangKyHocId: number) {
        return new Promise<KhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaHoc/hocvien/${dangKyHocId}`)
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
    createKhoaHoc(khoaHocDTO: KhoaHocDTO) {
        return new Promise<KhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/KhoaHoc`,khoaHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateKhoaHoc(id: number, khoaHocDTO: KhoaHocDTO) {
        return new Promise<KhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/KhoaHoc/${id}`,khoaHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteKhoaHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/KhoaHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new KhoaHocApi();
