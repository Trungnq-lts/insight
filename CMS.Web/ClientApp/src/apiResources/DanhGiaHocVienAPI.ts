import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { DanhGiaHocVienDTO } from "@/models/DanhGiaHocVienDTO";
import { ThuocTinhDanhGiaDTO } from "@/models/ThuocTinhDanhGiaDTO";
export interface GetDanhGiaHocVienParams extends Pagination {
  keywords?: string;
}
class DanhGiaHocVienApi extends BaseApi {
  getDanhGiaHocVien(getDanhGiaHocVienParams: GetDanhGiaHocVienParams) {
    return new Promise<PaginatedResponse<DanhGiaHocVienDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DanhGiaHocVien`, { params: getDanhGiaHocVienParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhGiaHocVienById(id: number) {
    return new Promise<DanhGiaHocVienDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DanhGiaHocVien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createDanhGiaHocVien(trangThaiDTO: DanhGiaHocVienDTO) {
    return new Promise<DanhGiaHocVienDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DanhGiaHocVien`, trangThaiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDanhGiaHocVien(id: number, trangThaiDTO: DanhGiaHocVienDTO) {
    return new Promise<DanhGiaHocVienDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/DanhGiaHocVien/${id}`, trangThaiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteDanhGiaHocVien(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/DanhGiaHocVien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getDanhGiaHocVienByHocVienId(hocVienId: number) {
    return new Promise<DanhGiaHocVienDTO>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaHocVien/danhgiahocvienbyhocvienid?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getDanhGiaTieuChuan() {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaHocVien/getganhgiatieuchuan`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getDanhGiaHocVienByHocVienIdForMonth(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaHocVien/getdanhgiahocvienbyhocvienidformonth?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getThuocTinhDanhGia(tenThuocTinh: string) {
    return new Promise<ThuocTinhDanhGiaDTO[]>((resolve: any, reject: any) => {
      HTTP.get(`api/DanhGiaHocVien/get${tenThuocTinh}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  giangVienDanhGiaHocVien(
    hocVienId: number,
    tapTrungId: number,
    maNguonId: number,
    chiuKhoId: number,
    tuDuyId: number,
    damMeId: number,
    hopTacId: number,
    tuHocId: number,
    tuongTacId: number,
    gioGiacId: number,
    suPhamId: number,
    tocDoId: number,
    nhanXetTroGiang: string,
    nhanXetEdu: string,
    month: number,
    year: number,
  ) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaHocVien/danhgiahocvien?hocVienId=${hocVienId}&tapTrungId=${tapTrungId}&maNguonId=${maNguonId}&chiuKhoId=${chiuKhoId}&tuDuyId=${tuDuyId}&damMeId=${damMeId}&hopTacId=${hopTacId}&tuHocId=${tuHocId}&tuongTacId=${tuongTacId}&gioGiacId=${gioGiacId}&suPhamId=${suPhamId}&tocDoId=${tocDoId}&nhanXetTroGiang=${nhanXetTroGiang}&nhanXetEdu=${nhanXetEdu}&month=${month}&year=${year}`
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
export default new DanhGiaHocVienApi();
