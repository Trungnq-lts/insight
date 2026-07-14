

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { HienThiDeThiDTO } from '@/models/TestOnline/HienThiDeThiDTO';
export interface GetHienThiDeThiParams extends Pagination {
   keywords: string,
   khoaHocId: number,
   deThiId: number
}

class HienThiDeThiApi extends BaseApi {
    
    // getHienThiDeThi(getHienThiDeThiParams: GetHienThiDeThiParams) {
    //     return new Promise<PaginatedResponse<HienThiDeThiDTO>>((resolve: any, reject: any) => {
    //         HTTP.get(`api/HienThiDeThi`, { params: getHienThiDeThiParams })
    //         .then((response) => {
    //             resolve(response.data);
    //         }).catch((error) => {
    //             reject(error);
    //         })
    //     });
    // }
    // getHienThiDeThiById(id: number) {
    //     return new Promise<HienThiDeThiDTO>((resolve: any, reject: any) => {
    //         HTTP.get(`api/HienThiDeThi/${id}`)
    //         .then((response) => {
    //             resolve(response.data);
    //         }).catch((error) => {
    //             reject(error);
    //         })
    //     });
    // }
    createHienThiDeThi(hienThiDeThiDTO: HienThiDeThiDTO) {
        return new Promise<HienThiDeThiDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/HienThiDeThi`,hienThiDeThiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateHienThiDeThi(id: number, hienThiDeThiDTO: HienThiDeThiDTO) {
        return new Promise<HienThiDeThiDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/HienThiDeThi/${id}`,hienThiDeThiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteHienThiDeThi(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/HienThiDeThi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new HienThiDeThiApi();
