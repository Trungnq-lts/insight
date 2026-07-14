import Vue from "vue";
import Router, { Route } from "vue-router";
import DangKyTuyenSinh from "./components/Register/DangKyTuyenSinh.vue";

Vue.use(Router);
export default new Router({
  routes: [
    {
      path: "/",
      name: "Home",
      component: DangKyTuyenSinh,
      beforeEnter: guardRoute,
    },
  ],
});

function guardRoute(to: Route, from: Route, next: any): void {
  next();
}
