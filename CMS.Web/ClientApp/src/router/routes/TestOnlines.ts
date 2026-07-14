import { RouteConfig } from "vue-router";
import DeThi from "@/components/TestOnline/DeThi.vue";
import IntroDeThi from "@/components/TestOnline/IntroDeThi.vue";
import KetQuaBaiThi from "@/components/TestOnline/KetQuaBaiThi.vue";
import QuanLyCauHoi from "@/components/TestOnline/QuanLyCauHoi.vue";
import QuanLyDeThi from "@/components/TestOnline/QuanLyDeThi.vue";
import QuanLyCaiDatTest from "@/components/TestOnline/QuanLyCaiDatTest.vue";
import ChamDiemManual from "@/components/TestOnline/ChamDiemManual.vue";
import DanhSachDeThiCuaToi from "@/components/TestOnline/DanhSachDeThiCuaToi.vue";
export default [
  {
    path: "/quanly/test-online/cai-dat",
    name: "QuanLyCaiDatTest",
    component: QuanLyCaiDatTest,
  },
  {
    path: "/quanly/dethi",
    name: "QuanLyDeThi",
    component: QuanLyDeThi,
  },
  {
    path: "/quanly/khocauhoi",
    name: "QuanLyCauHoi",
    component: QuanLyCauHoi,
  },
  {
    path: "/thu-vien-de-thi",
    name: "DanhSachDeThiCuaToi",
    component: DanhSachDeThiCuaToi,
  },
  {
    path: "/test-online/:deThiId/ketqua/:account",
    name: "ChamDiemManual",
    component: ChamDiemManual,
  },
  {
    path: "/test-online/:deThiId/ketqua",
    name: "KetQuaBaiThi",
    component: KetQuaBaiThi,
  },
  {
    path: "/test-online/:deThiId/details",
    name: "DeThi",
    component: DeThi,
  },
  {
    path: "/test-online/:deThiId",
    name: "IntroDeThi",
    component: IntroDeThi,
  },
] as Array<RouteConfig>;
