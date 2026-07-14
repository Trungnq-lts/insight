

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { DanhGiaBaiTapDTO } from '@/models/DanhGiaBaiTapDTO';
export interface GetDanhGiaBaiTapParams extends Pagination {
   baiTapId: number
}

class DanhGiaBaiTapApi extends BaseApi {
    
    getDanhGiaBaiTap(getDanhGiaBaiTapParams: GetDanhGiaBaiTapParams) {
        return new Promise<PaginatedResponse<DanhGiaBaiTapDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/DanhGiaBaiTap`, { params: getDanhGiaBaiTapParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getDanhGiaBaiTapCuaToi(baiTapId: number) {
        return new Promise<DanhGiaBaiTapDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/DanhGiaBaiTap/${baiTapId}/myrating`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createDanhGiaBaiTap(danhGiaBaiTapDTO: DanhGiaBaiTapDTO) {
        return new Promise<DanhGiaBaiTapDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/DanhGiaBaiTap`,danhGiaBaiTapDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateDanhGiaBaiTap(id: number, danhGiaBaiTapDTO: DanhGiaBaiTapDTO) {
        return new Promise<DanhGiaBaiTapDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/DanhGiaBaiTap/${id}`,danhGiaBaiTapDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteDanhGiaBaiTap(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/DanhGiaBaiTap/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new DanhGiaBaiTapApi();
