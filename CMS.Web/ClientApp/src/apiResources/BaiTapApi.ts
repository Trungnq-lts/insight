

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { BaiTapDTO } from '@/models/BaiTapDTO';
export interface GetBaiTapParams extends Pagination {
    keywords?: string,
    chiTietMonHocId?: number,
    monHocId?: number
}

class BaiTapApi extends BaseApi {
    
    getBaiTap(getBaiTapParams: GetBaiTapParams) {
        return new Promise<PaginatedResponse<BaiTapDTO>>((resolve: any, reject: any) => {
            
            HTTP.get(`api/BaiTap`, { params: getBaiTapParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getBaiTapById(id: number) {
        return new Promise<BaiTapDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/BaiTap/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createBaiTap(baiTapDTO: BaiTapDTO) {
        return new Promise<BaiTapDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/BaiTap`,baiTapDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateBaiTap(id: number, baiTapDTO: BaiTapDTO) {
        return new Promise<BaiTapDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/BaiTap/${id}`,baiTapDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteBaiTap(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/BaiTap/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new BaiTapApi();
