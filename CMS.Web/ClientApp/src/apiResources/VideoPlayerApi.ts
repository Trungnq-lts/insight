

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';

class UserApi extends BaseApi {
    playVideo(chiTietMonHocId: number, videoId: number) {
        return new Promise<any>((resolve: any, reject: any) => {
            HTTP.get(`api/videoplayer/monhoc/${chiTietMonHocId}/videosession/${videoId}`)
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
    playVideoTroGiang(hocVienId: number, chiTietMonHocId: number, videoId: number) {
        return new Promise<any>((resolve: any, reject: any) => {
            HTTP.get(`api/videoplayer/giamsat/hocvien/${hocVienId}/monhoc/${chiTietMonHocId}/videosession/${videoId}`)
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
}
export default new UserApi();
