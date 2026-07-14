import { RouteConfig } from "vue-router";
import GiamSatTienTrinhHoc from "@/components/TroGiang/GiamSatTienTrinhHoc.vue";
import GiamSatVaoHoc from "@/components/TroGiang/GiamSatVaoHoc.vue";
import ReviewLamBaiTap from "@/components/LamBai/ReviewLamBaiTap.vue";
import GiamSatHocTap from "@/components/TroGiang/GiamSatHocTap.vue";
import HocVienDanhSachKhoaHoc from "@/components/TroGiang/HocVienDanhSachKhoaHoc.vue";
import DiemDanhHocVien from "@/components/TroGiang/DiemDanhHocVien.vue";
import GiamSatDiemDanh from "@/components/TroGiang/GiamSatDiemDanh.vue";
import TongKetHocVien from "@/components/TroGiang/TongKetHocVien.vue";
import PhanCongHocVien from "@/components/TroGiang/PhanCongHocVien.vue";

export default [
  {
    path: "/giamsat/diemdanh",
    name: "giam-sat-diem-danh",
    component: GiamSatDiemDanh,
  },
  {
    path: "/giamsat/hocvien/:hocVienId/khoahoc",
    name: "danhDachKhoaHocHocVien",
    component: HocVienDanhSachKhoaHoc,
  },
  {
    path: "/giamsat/hocvien",
    name: "giamsathoctap",
    component: GiamSatHocTap,
  },
  {
    path: "/giamsat/hocvien/:hocVienId/khoahoc/:dangKyHocId",
    name: "giamsattientrinhhoc",
    component: GiamSatTienTrinhHoc,
  },
  {
    path: "/giamsat/hocvien/:hocVienId/khoahoc/:dangKyHocId/monhoc/:monHocId",
    name: "giamsatvaohoc",
    component: GiamSatVaoHoc,
  },
  {
    path: "/giamsat/hocvien/:hocVienId/khoahoc/:dangKyHocId/monhoc/:monHocId/baitap/:baiTapId/lambaitap",
    name: "reviewLamBaiTap",
    component: ReviewLamBaiTap,
  },
  {
    path: "/giamsat/diemdanhhocvien",
    name: "diemdanhhocvien",
    component: DiemDanhHocVien,
  },
  {
    path: "/giamsat/tongkethocvien",
    name: "tongkethocvien",
    component: TongKetHocVien,
  },
  {
    path: "/giamsat/phanconghocvien",
    name: "phanconghocvien",
    component: PhanCongHocVien,
  },
] as Array<RouteConfig>;
