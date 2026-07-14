import { RouteConfig } from "vue-router";
import QuanLyMauTinNhan from "@/components/MarketingTools/QuanLyMauTinNhan.vue";
import QuanLyHocVienQuanTam from "@/components/MarketingTools/QuanLyHocVienQuanTam.vue";
export default [
  {
    path: "/marketing-tools/hoc-vien-quan-tam",
    name: "QuanLyHocVienQuanTam",
    component: QuanLyHocVienQuanTam,
  },
  {
    path: "/marketing-tools/mau-tin-nhan",
    name: "QuanLyMauTinNhan",
    component: QuanLyMauTinNhan,
  },
] as Array<RouteConfig>;
