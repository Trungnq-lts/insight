import { RouteConfig } from "vue-router";
import TrungTam from "@/components/QuanLy/TrungTam.vue";
import QuanLyChung from "@/components/QuanLy/QuanLyChung.vue";
import MonHoc from "@/components/NoiDung/MonHoc.vue";
import ThongTin from "@/components/NoiDung/ThongTin.vue";
import KhoaHoc from "@/components/NoiDung/KhoaHoc.vue";
import QuanLyVideoBaiGiang from "@/components/VideoBaiGiang/QuanLyVideoBaiGiang.vue";
import GioiThieuTrungTam from "@/components/TrungTam/GioiThieuTrungTam.vue";
import TrangCaNhan from "@/components/HocVien/TrangCaNhan.vue";
import ChiTietThongTin from "@/components/Commons/ChiTietThongTin.vue";
import ChatBot from "@/components/QuanLy/ChatBot.vue";
import ChatBotFeedBack from "@/components/QuanLy/ChatBotFeedBack.vue";
export default [
  {
    path: "/quanly/trungtam",
    name: "quanlytrungtam",
    component: TrungTam,
  },
  {
    path: "/quanly/quanlychung",
    name: "quanlychung",
    component: QuanLyChung,
  },
  {
    path: "/quanly/chatbot",
    name: "quanlychatbot",
    component: ChatBot,
  },
  {
    path: "/quanly/chatbotfeedback",
    name: "quanlychatbotfeedback",
    component: ChatBotFeedBack,
  },
  {
    path: "/noidung/monhoc",
    name: "monhoc",
    component: MonHoc,
  },
  {
    path: "/noidung/thongtin",
    name: "thongtin",
    component: ThongTin,
  },
  {
    path: "/noidung/khoahoc",
    name: "khoahoc",
    component: KhoaHoc,
  },
  {
    path: "/noidung/videobaigiang",
    name: "videobaigiang",
    component: QuanLyVideoBaiGiang,
  },
  {
    path: "/trung-tam/:trungTamId",
    name: "GioiThieuTrungTam",
    component: GioiThieuTrungTam,
  },
  {
    path: "/profile/:username",
    name: "TrangCaNhan",
    component: TrangCaNhan,
  },
  {
    path: "/thongtin/khoahoc/:khoaHocId",
    name: "chitietthongtinkhoahoc",
    component: ChiTietThongTin,
  },
  {
    path: "/thongtin/monHoc/:monHocId",
    name: "chitietthongtinmonhoc",
    component: ChiTietThongTin,
  },
  {
    path: "/thongtin/:thongTinId",
    name: "chitietthongtinbaiviet",
    component: ChiTietThongTin,
  },
] as Array<RouteConfig>;
