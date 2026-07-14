import { RouteConfig } from "vue-router";
import QuanLyDuAn from "@/components/TaskManagement/QuanLyDuAn.vue";
import QuanLyCongViec from "@/components/TaskManagement/QuanLyCongViec.vue";
import CauHinh from "@/components/TaskManagement/CauHinh.vue";
import DuAnCuaToi from "@/components/TaskManagement/DuAnCuaToi.vue";
export default [
  {
    path: "/congviec/quanlynhomviec",
    name: "quanlynhomviec",
    component: QuanLyDuAn,
  },
  {
    path: "/congviec/quanlynhomviec/:nhomViecId",
    name: "quanlycongviec",
    component: QuanLyCongViec,
  },
  {
    path: "/congviec/cauhinh",
    name: "cauhinh",
    component: CauHinh,
  },
  {
    path: "/congviec/nhomvieccuatoi",
    name: "duancuatoi",
    component: DuAnCuaToi,
  },
] as Array<RouteConfig>;
