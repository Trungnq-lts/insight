import { RouteConfig } from "vue-router";
import DiemDanh from "@/components/CaNhan/DiemDanh.vue";
import ChatBot from "@/components/HocVien/ChatBot.vue";
import DanhGiaCuaToi from "@/components/HocVien/DanhGiaCuaToi.vue";
import UserInfoPage from "@/components/CaNhan/UserInfoPage.vue";
import TienTrinhHoc from "@/components/CaNhan/TienTrinhHoc.vue";
import DanhSachKhoaHocDaDangKy from "@/components/CaNhan/DanhSachKhoaHocDaDangKy.vue";
import VaoHoc from "@/components/CaNhan/VaoHoc.vue";
import LamBaiTap from "@/components/LamBai/LamBaiTap.vue";
export default [
  {
    path: "/hocvien/thongtincanhan",
    name: "thongtincanhan",
    component: UserInfoPage,
  },
  {
    path: "/hocvien/diemdanh",
    name: "diemdanh",
    component: DiemDanh,
  },
  {
    path: "/hocvien/chatbot",
    name: "chatbot",
    component: ChatBot,
  },
  {
    path: "/hocvien/chatbot/:baiTapId",
    name: "chatbot",
    component: ChatBot,
  },
  {
    path: "/hocvien/danhgiacuatoi",
    name: "danhgiacuatoi",
    component: DanhGiaCuaToi,
  },
  {
    path: "/hocvien/:hocVienId/danhgiacuatoi",
    name: "danhgiacuatoi",
    component: DanhGiaCuaToi,
  },
  {
    path: "/hocvien/khoahoc",
    name: "danhSachKhoaHocDaDangKy",
    component: DanhSachKhoaHocDaDangKy,
  },
  {
    path: "/hocvien/khoahoc/:dangKyHocId/monhoc/:monHocId/baitap/:baiTapId/lambaitap",
    name: "lambaitap",
    component: LamBaiTap,
  },
  {
    path: "/hocvien/khoahoc/:dangKyHocId/monhoc/:monHocId",
    name: "vaohoc",
    component: VaoHoc,
  },
  {
    path: "/hocvien/khoahoc/:dangKyHocId",
    name: "tientrinhhoc",
    component: TienTrinhHoc,
  },
] as Array<RouteConfig>;
