import { RouteConfig } from "vue-router";
import DanhSachPhanCongTroGiang from "@/components/TroGiang/DanhSachPhanCongTroGiang.vue";
import DanhSachPhanCongCuaToi from "@/components/TroGiang/DanhSachPhanCongCuaToi.vue";
export default [
  {
    path: "/assignments",
    name: "PhanCongTroGiangManagements",
    component: DanhSachPhanCongTroGiang,
  },
  {
    path: "/my-students",
    name: "PhanCongTroGiangByTroGiang",
    component: DanhSachPhanCongCuaToi,
  },
] as Array<RouteConfig>;
