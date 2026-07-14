import { RouteConfig } from "vue-router";
// import TinTucMoiNhat from "@/components/News/TinTucMoiNhat.vue";
import BangTin from "@/components/News/BangTin.vue";
import ChiTietBaiViet from "@/components/News/ChiTietBaiViet.vue";
export default [
  {
    path: "/",
    name: "home",
    component: BangTin,
  },
  {
    path: "/bangtin/:mucThongTinId",
    name: "tintuc",
    component: BangTin,
  },
  {
    path: "/baiviet/:id",
    name: "chi-tiet-bai-viet",
    component: ChiTietBaiViet,
  },
] as Array<RouteConfig>;
