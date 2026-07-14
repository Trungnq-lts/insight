import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { NguoiDungQuanTamDTO } from "@/models/MarketingTools/NguoiDungQuanTamDTO";
import { CongViecDTO } from "@/models/TaskManagement/CongViecDTO";
export interface GetNguoiDungQuanTamParams extends Pagination {
  keywords?: string;
  creatorId: number;
  trangThaiHienTai?: number;
  ngayCapNhatTrangThai?: Date;
}

class NguoiDungQuanTamApi extends BaseApi {
  getNguoiDungQuanTam(getNguoiDungQuanTamParams: GetNguoiDungQuanTamParams) {
    return new Promise<PaginatedResponse<NguoiDungQuanTamDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/NguoiDungQuanTam`, { params: getNguoiDungQuanTamParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getNguoiDungQuanTamById(id: number) {
    return new Promise<NguoiDungQuanTamDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/NguoiDungQuanTam/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createNguoiDungQuanTam(nguoiDungQuanTamDTO: NguoiDungQuanTamDTO) {
    return new Promise<NguoiDungQuanTamDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/NguoiDungQuanTam`, nguoiDungQuanTamDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateNguoiDungQuanTam(id: number, nguoiDungQuanTamDTO: NguoiDungQuanTamDTO) {
    return new Promise<NguoiDungQuanTamDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/NguoiDungQuanTam/${id}`, nguoiDungQuanTamDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteNguoiDungQuanTam(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/NguoiDungQuanTam/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createCongViecMarketing(
    nguoiDungQuanTamId: number,
    congViecDTO: CongViecDTO
  ) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.post(
        `api/NguoiDungQuanTam/moveToCongViec/${nguoiDungQuanTamId}`,
        congViecDTO
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new NguoiDungQuanTamApi();
