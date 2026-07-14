import { RouteConfig } from "vue-router";
import LichSuTruyCap from "@/components/NguoiDung/LichSuTruyCap.vue";
import ChiTietLichSuTruyCap from "@/components/NguoiDung/ChiTietLichSuTruyCap.vue";
export default [
  {
    path: "/lich-su-truy-cap",
    name: "LichSuTruyCap",
    component: LichSuTruyCap,
  },
  {
    path: "/lich-su-truy-cap/:hocVienId",
    name: "ChiTietLichSuTruyCap",
    component: ChiTietLichSuTruyCap,
  },
] as Array<RouteConfig>;
