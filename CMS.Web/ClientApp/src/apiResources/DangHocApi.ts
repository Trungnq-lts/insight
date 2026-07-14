import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { DangHocDTO } from '@/models/DangHocDTO';
export interface GetDangHocParams extends Pagination {
   keywords? : string
}

class DangHocApi extends BaseApi {
    
    getDangHoc(getDangHocParams: GetDangHocParams) {
        return new Promise<PaginatedResponse<DangHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/DangHoc`, { params: getDangHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getDangHocById(id: number) {
        return new Promise<DangHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/DangHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createDangHoc(dangHocDTO: DangHocDTO) {
        return new Promise<DangHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/DangHoc`,dangHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateDangHoc(id: number, dangHocDTO: DangHocDTO) {
        return new Promise<DangHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/DangHoc/${id}`,dangHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteDangHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/DangHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new DangHocApi();
