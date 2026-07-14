import Vue from "vue";
import VueRouter, { RouteConfig } from "vue-router";
import TasksManagements from "./routes/TasksManagements";
import LichSuTruyCaps from "./routes/LichSuTruyCaps";
import MarketingTools from "./routes/MarketingTools";
import GeneralManagements from "./routes/GeneralManagements";
import TestOnlines from "./routes/TestOnlines";
import UsersManagements from "./routes/UsersManagements";
import BaiViets from "./routes/BaiViets";
import HocVienManagements from "./routes/HocVienManagements";
import TroGiangManagements from "./routes/TroGiangManagements";
import UserApi from "@/apiResources/UserApi";
import PhanCongTroGiang from "./routes/PhanCongTroGiang";
import store from "@/store/store";
import NotFound from "../components/NotFound.vue";
Vue.use(VueRouter);

const routes: Array<RouteConfig> = [
  ...HocVienManagements,
  ...TroGiangManagements,
  ...BaiViets,
  ...TasksManagements,
  ...LichSuTruyCaps,
  ...MarketingTools,
  ...GeneralManagements,
  ...TestOnlines,
  ...UsersManagements,
  ...PhanCongTroGiang,
  {
    path: "*",
    component: NotFound,
  },
];

const router = new VueRouter({
  routes,
});

router.beforeEach((to, _, next) => {
  UserApi.getMyRoles()
    .then((res) => {
      if (res.length > 0) {
        store.commit("UPDATE_USER_ROLES", res);
        return next();
      } else {
        window.location.href = "/Identity/Account/Login";
      }
    })
    .catch((err) => {
      window.location.href = "/Identity/Account/Login";
    });
});

export default router;
