<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.hocVienCuaToi"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg">
        <v-card-text class="px-md-6">
          <div class="title black--text">
            {{ language.ngay }} {{ $moment().format("DD/MM/YYYY") }}
          </div>
          <v-list
            v-for="(caHoc, iCaHoc) in danhSachPhanCongCuaToi"
            :key="iCaHoc"
          >
            <div class="text-subtitle-1">
              {{ getCaHoc(caHoc.caHoc) }}
              {{
                caHoc.caHoc !== 0
                  ? `(${caHoc.hocViens.length} ${language.hocVien}`
                  : ""
              }}
            </div>
            <template v-for="(hocVien, iHocVien) in caHoc.hocViens">
              <v-list-item :key="iHocVien" class="px-0 pl-md-3" three-line>
                <v-badge
                  v-if="checkOnline(hocVien.id)"
                  bordered
                  bottom
                  color="success"
                  dot
                  offset-x="26"
                  offset-y="16"
                >
                  <v-list-item-avatar class="ml-0">
                    <v-img
                      class="border-img--1 grey"
                      :src="
                        hocVien.linkAnhCaNhan
                          ? HOST +
                            '/api/fileupload/download/' +
                            hocVien.linkAnhCaNhan
                          : '/static/img/default-avatar.png'
                      "
                    ></v-img>
                  </v-list-item-avatar>
                </v-badge>
                <v-list-item-avatar v-else>
                  <v-img
                    class="border-img--1 grey"
                    :src="
                      hocVien.linkAnhCaNhan
                        ? HOST +
                          '/api/fileupload/download/' +
                          hocVien.linkAnhCaNhan
                        : '/static/img/default-avatar.png'
                    "
                  ></v-img>
                </v-list-item-avatar>

                <v-list-item-content>
                  <v-list-item-title
                    style="color: #3f414d; font-weight: 600"
                    v-text="hocVien.hoTen"
                  ></v-list-item-title>
                  <v-list-item-subtitle class="black--text">
                    {{ hocVien.account + " · " + hocVien.sdt }}
                  </v-list-item-subtitle>
                  <v-list-item-subtitle
                    class="black--text"
                    v-if="hocVien.thongTinHocTap"
                  >
                    {{ language.tienDo }}
                    {{ hocVien.thongTinHocTap.tenMonHocHienTai }}
                    {{ language.soBai }}
                    {{ hocVien.thongTinHocTap.soBaiTapDaLamHomNay }}
                  </v-list-item-subtitle>
                </v-list-item-content>

                <v-list-item-icon>
                  <v-tooltip top>
                    <template v-slot:activator="{ on, attrs }">
                      <v-btn
                        fab
                        depressed
                        class="mx-1"
                        x-small
                        color="#e4e6eb"
                        :to="`/giamsat/hocvien/${hocVien.id}/khoahoc`"
                        v-bind="attrs"
                        v-on="on"
                      >
                        <v-icon color="#1D1F23">mdi-file-eye</v-icon>
                      </v-btn>
                    </template>
                    <span>{{ language.review }}</span>
                  </v-tooltip>
                  <v-tooltip top>
                    <template v-slot:activator="{ on, attrs }">
                      <v-btn
                        fab
                        depressed
                        class="mx-1"
                        x-small
                        color="#e4e6eb"
                        v-bind="attrs"
                        v-on="on"
                        @click="openChat(hocVien)"
                      >
                        <v-icon color="#1D1F23"
                          >mdi-message-text-outline</v-icon
                        >
                      </v-btn>
                    </template>
                    <span>{{ language.moHoiThoai }}</span>
                  </v-tooltip>
                  <v-tooltip top>
                    <template v-slot:activator="{ on, attrs }">
                      <v-btn
                        fab
                        depressed
                        class="mx-1"
                        x-small
                        color="#e4e6eb"
                        v-bind="attrs"
                        v-on="on"
                        @click="openDanhGiaHocVien(hocVien)"
                      >
                        <v-icon color="#1D1F23">mdi-alert-octagon</v-icon>
                      </v-btn>
                    </template>
                    <span>{{ language.danhGia }}</span>
                  </v-tooltip>
                  <template
                    v-if="hocVien.lichHoc && hocVien.lichHoc.length > 0"
                  >
                    <v-tooltip top>
                      <template v-slot:activator="{ on, attrs }">
                        <v-btn
                          fab
                          x-small
                          depressed
                          class="mx-1"
                          :color="
                            getMauTrangThaiDiemDanh(
                              hocVien.lichHoc[0].diemDanhHocVien
                            )
                          "
                          v-bind="attrs"
                          v-on="on"
                          @click="showModalDiemDanh(hocVien.lichHoc[0])"
                        >
                          <v-icon color="#1D1F23">mdi-clock-outline</v-icon>
                        </v-btn>
                      </template>
                      <span>{{ language.diemDanh }}</span>
                    </v-tooltip>
                    <template v-if="checkOnline(hocVien.id)">
                      <v-tooltip top>
                        <template v-slot:activator="{ on, attrs }">
                          <v-btn
                            fab
                            depressed
                            class="mx-1"
                            x-small
                            color="#e4e6eb"
                            v-bind="attrs"
                            v-on="on"
                            @click="voiceCall(hocVien.account)"
                          >
                            <v-icon color="#1D1F23">mdi-phone</v-icon>
                          </v-btn>
                        </template>
                        <span>{{ language.goi }}</span>
                      </v-tooltip>
                      <v-tooltip top>
                        <template v-slot:activator="{ on, attrs }">
                          <v-btn
                            fab
                            depressed
                            class="mx-1"
                            x-small
                            color="#e4e6eb"
                            v-bind="attrs"
                            v-on="on"
                            @click="showMonitor(hocVien)"
                          >
                            <v-icon color="#1D1F23">mdi-monitor</v-icon>
                          </v-btn>
                        </template>
                        <span>{{ language.xemChiaSe }}</span>
                      </v-tooltip>
                    </template>
                  </template>
                </v-list-item-icon>
              </v-list-item>
              <v-divider :key="hocVien.id" inset></v-divider>
            </template>
          </v-list>
        </v-card-text>
      </v-card>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <modal-diem-danh-hoc-vien
      ref="modalDiemDanhHocVien"
      @updated="getPhanCongCuaToi(filters)"
    ></modal-diem-danh-hoc-vien>
    <DanhGiaHocVien ref="danhGiaHocVien"></DanhGiaHocVien>
  </div>
</template>
<script lang="ts">
import { CaHoc } from "@/models/CaHoc";
import { DiemDanhHocVienDTO } from "@/models/DiemDanhHocVienDTO";
import { HocVienDiemDanhDTO } from "@/models/HocVienDiemDanhDTO";
import { HocVienDTO } from "@/models/HocVienDTO";
import { LichHocDTO } from "@/models/LichHocDTO";
import { TrangThaiDiemDanh } from "@/models/TrangThaiDiemDanh";
import { Vue } from "vue-property-decorator";
import PhanCongTroGiangApi, {
  GetDanhSachDiemDanhByTroGiangParams,
} from "../../apiResources/PhanCongTroGiangApi";
import ModalDiemDanhHocVien from "./ModalDiemDanhHocVien.vue";
import DanhGiaHocVien from "./DanhGiaHocVien.vue";
export default Vue.extend({
  components: { ModalDiemDanhHocVien, DanhGiaHocVien },
  data() {
    return {
      language: this.$store.state.language().component.danhSachPhanCongCuaToi,
      pageCount: 0 as number | any,
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: -1,
        ngayDiemDanh: this.$moment().format(),
      } as GetDanhSachDiemDanhByTroGiangParams,
      totalItems: 0 as number | undefined,
      danhSachPhanCongCuaToi: [] as any[],
      keywords: null as any,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: "Home",
          disabled: false,
          href: "#/",
          exact: true,
        },
        {
          text: this.$store.state.language().component.danhSachPhanCongCuaToi
            .hocVienCuaToi,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.smAndDown;
    },
    getUserOnlines(): any[] {
      return this.$store.state.userOnlines;
    },
  },
  created() {
    this.landing = true;
    this.getPhanCongCuaToi(this.filters);
  },
  methods: {
    getCaHoc(caHoc: number) {
      if (caHoc === CaHoc.SANG) return this.language.sang;
      else if (caHoc === CaHoc.CHIEU) return this.language.chieu;
      else if (caHoc === CaHoc.TOI) return this.language.toi;
      else return this.language.khongCoLichHoc;
    },
    getPhanCongCuaToi(filters: GetDanhSachDiemDanhByTroGiangParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      PhanCongTroGiangApi.getDanhSachDiemDanhByTroGiang(filters)
        .then((res) => {
          this.handleOnGetDanhSachPhanCong(res.data);
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    handleOnGetDanhSachPhanCong(hocVienDiemDanhs: HocVienDiemDanhDTO[]) {
      this.danhSachPhanCongCuaToi = [
        {
          caHoc: CaHoc.SANG,
          hocViens: [],
        },
        {
          caHoc: CaHoc.CHIEU,
          hocViens: [],
        },
        {
          caHoc: CaHoc.TOI,
          hocViens: [],
        },
        {
          caHoc: 0,
          hocViens: [],
        },
      ] as any[];
      hocVienDiemDanhs.forEach((hocVien) => {
        if (hocVien.lichHoc.length <= 0) {
          this.danhSachPhanCongCuaToi[3].hocViens.push(hocVien);
        } else {
          hocVien.lichHoc.forEach((lh) => {
            let tmp = Object.assign({}, hocVien);
            tmp.lichHoc = [lh];
            this.danhSachPhanCongCuaToi[lh.ca - 1].hocViens.push(tmp);
          });
        }
      });
    },
    getMauTrangThaiDiemDanh(diemDanhHocViens: DiemDanhHocVienDTO[]) {
      if (diemDanhHocViens && diemDanhHocViens.length > 0) {
        switch (diemDanhHocViens[0].trangThaiDiemDanh) {
          case TrangThaiDiemDanh.DUNG_GIO:
            return "#1ee58e";
          case TrangThaiDiemDanh.MUON:
            return "#FFBA68";
          case TrangThaiDiemDanh.XIN_NGHI:
            return "#FF9B8A";
          default:
            return "#e4e6eb";
        }
      } else return "#e4e6eb";
    },
    checkOnline(hocVienId: number) {
      return (
        this.getUserOnlines &&
        this.getUserOnlines.findIndex((x) => x.id === hocVienId) !== -1
      );
    },
    showModalDiemDanh(lichHoc: LichHocDTO) {
      (this.$refs.modalDiemDanhHocVien as any).show(lichHoc);
    },
    voiceCall(account: any) {
      this.$eventBus.$emit("voiceCallExternal", account);
    },
    showMonitor(item: HocVienDiemDanhDTO) {
      let user = {
        id: item.id,
        hoTen: item.hoTen,
        account: item.account,
        email: item.email,
        sdt: item.sdt,
      } as HocVienDTO;
      this.$eventBus.$emit("showMonitorExternal", user);
    },
    openChat(item: HocVienDiemDanhDTO) {
      let user = {
        id: item.id,
        hoTen: item.hoTen,
        account: item.account,
        email: item.email,
        sdt: item.sdt,
      } as HocVienDTO;
      this.$eventBus.$emit("openChatExternal", user);
    },
    async openDanhGiaHocVien(item: HocVienDiemDanhDTO) {
      await (this.$refs.danhGiaHocVien as any).show(item.id, false);
    },
  },
});
</script>
<style scoped>
.btn-shadow {
  box-shadow: rgba(0, 0, 0, 0.12) 0px 4px 12px !important;
}
</style>
