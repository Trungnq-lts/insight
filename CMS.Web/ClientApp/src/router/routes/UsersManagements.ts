import { RouteConfig } from "vue-router";
import QuanLyTaiKhoan from "@/components/NguoiDung/QuanLyTaiKhoan.vue";
import QuanLyHocVien from "@/components/NguoiDung/QuanLyHocVien.vue";

export default [
  {
    path: "/nguoidung/quanlyhocvien",
    name: "quanlyhocvien",
    component: QuanLyHocVien,
  },
  {
    path: "/nguoidung/quanlytaikhoan",
    name: "quanlytaikhoan",
    component: QuanLyTaiKhoan,
  },

] as Array<RouteConfig>;
