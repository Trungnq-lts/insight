import { HocVienDTO } from "./../models/HocVienDTO";
import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { ThongTinDTO } from "@/models/ThongTinDTO";
export interface GetThongTinParams extends Pagination {
  keyword?: string;
  mucThongTinId?: number;
}
class ThongTinApi extends BaseApi {
  getThongTin(getThongTinParams: GetThongTinParams) {
    return new Promise<PaginatedResponse<ThongTinDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/ThongTin`, { params: getThongTinParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getAllThongTin(getThongTinParams: GetThongTinParams) {
    return new Promise<PaginatedResponse<ThongTinDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/ThongTin/all`, { params: getThongTinParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getThongTinNoiBat() {
    return new Promise<PaginatedResponse<ThongTinDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/ThongTin/thongtinnoibat`)
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getThongTinThongBao() {
    return new Promise<PaginatedResponse<ThongTinDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/ThongTin/thongbao`)
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getThongTinById(id: number) {
    return new Promise<ThongTinDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/ThongTin/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createThongTin(thongTinDTO: ThongTinDTO) {
    return new Promise<ThongTinDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/ThongTin`, thongTinDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createCauHoi(thongTinDTO: ThongTinDTO) {
    return new Promise<ThongTinDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/ThongTin/cauhoihocvien`, thongTinDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateThongTin(id: number, thongTinDTO: ThongTinDTO) {
    return new Promise<ThongTinDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/ThongTin/${id}`, thongTinDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteThongTin(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/ThongTin/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new ThongTinApi();
