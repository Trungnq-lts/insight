import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { DiemDanhHocVienDTO } from "@/models/DiemDanhHocVienDTO";
export interface GetDiemDanhHocVienParams extends Pagination {
  trangThaiDiemDanh?: number;
  tuNgay?: Date;
  denNgay?: Date;
}
export interface GetTongHopDiemDanhHocVienParams extends Pagination {
  keywords: string;
  ngayDiemDanh?: Date;
  caHoc?: number;
}
class DiemDanhHocVienApi extends BaseApi {
  getDiemDanhHocVien(
    getDiemDanhHocVienParams: GetTongHopDiemDanhHocVienParams
  ) {
    return new Promise<PaginatedResponse<DiemDanhHocVienDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DiemDanhHocVien`, { params: getDiemDanhHocVienParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDiemDanhHocVienById(id: number) {
    return new Promise<DiemDanhHocVienDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DiemDanhHocVien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createDiemDanhHocVien(diemDanhHocVienDTO: DiemDanhHocVienDTO) {
    return new Promise<DiemDanhHocVienDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DiemDanhHocVien`, diemDanhHocVienDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDiemDanhHocVien(id: number, diemDanhHocVienDTO: DiemDanhHocVienDTO) {
    return new Promise<DiemDanhHocVienDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/DiemDanhHocVien/${id}`, diemDanhHocVienDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteDiemDanhHocVien(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/DiemDanhHocVien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new DiemDanhHocVienApi();
