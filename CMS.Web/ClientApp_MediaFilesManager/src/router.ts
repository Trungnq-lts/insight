import Vue from "vue";
import Router, { Route } from "vue-router";

Vue.use(Router);
export default new Router({
  routes: [
  ],
});

function guardRoute(to: Route, from: Route, next: any): void {
  next();
  //authService.getAccessToken().then(res => {
  //    next();
  //})
  //    .catch(err => {
  //        console.log('err');
  //        authService.login();
  //    })
}
