<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <div>
        <v-breadcrumbs class="px-3 py-0 item-bread" :items="breadcrumbs">
          <template v-slot:divider>
            <v-icon>mdi-chevron-right</v-icon>
          </template>
          <template v-slot:item="{ item }">
            <v-breadcrumbs-item :href="item.href" :disabled="item.disabled">{{
              item.text
            }}</v-breadcrumbs-item>
          </template>
        </v-breadcrumbs>
      </div>
      <div class="mb-3 d-flex">
        <span class="px-3 page-header__title">
          {{ khoaHoc ? khoaHoc.tenKhoa : "" }}</span
        >
        <v-spacer></v-spacer>
        <v-tooltip top>
          <template v-slot:activator="{ on, attrs }">
            <router-link
              style="text-decoration: none"
              :to="`/thongtin/khoahoc/${khoaHoc.id}`"
            >
              <v-icon
                class="mr-md-2"
                v-bind="attrs"
                v-on="on"
                size="34"
                color="#b4b4b4"
                >mdi-information-outline</v-icon
              ></router-link
            >
          </template>
          <span>{{ language.gioiThieu }}</span>
        </v-tooltip>
      </div>
      <template v-if="lstMonHoc.length !== 0">
        <div class="d-flex justify-center flex-wrap">
          <v-hover
            v-for="(item, index) in lstMonHoc"
            :key="index"
            v-slot="{ hover }"
          >
            <v-card
              :disabled="isDisabled(item)"
              :ripple="false"
              class="ma-3 q-card-shadow"
              style="border-radius: 12px"
              :height="isMobile ? 350 : 270"
              :width="isMobile ? 300 : 220"
            >
              <v-img
                height="100%"
                gradient="20deg, #000000 60px, rgba(97, 91, 87, 0.12) 100%"
                :src="
                  item.linkIcon
                    ? HOST + '/api/fileupload/download/' + item.linkIcon
                    : 'static/img/logo.png'
                "
              >
                <v-expand-transition>
                  <div
                    v-if="hover"
                    class="d-flex transition-fast-in-fast-out v-card--reveal"
                    style="height: 100%"
                  >
                    <div
                      v-if="
                        item.tienDoHoc &&
                        item.tienDoHoc.length > 0 &&
                        item.tienDoHoc[0].thoiGianBatDau
                      "
                      class="d-flex flex-column"
                    >
                      <v-btn
                        dark
                        class="bg-gradient--lightblue"
                        style="font-weight: 550; margin-top: 6px"
                        @click="showModalGiaHan(item.tienDoHoc[0].id)"
                        >{{ language.giaHan }}</v-btn
                      >
                      <v-btn
                        dark
                        class="bg-gradient--lightblue"
                        style="font-weight: 550; margin-top: 6px"
                        :to="`/giamsat/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/monhoc/${item.id}`"
                        >{{ language.review }}</v-btn
                      >
                    </div>
                    <div v-else>
                      <v-btn
                        dark
                        class="bg-gradient--lightblue"
                        style="font-weight: 550; margin-top: 6px"
                        :to="`/giamsat/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/monhoc/${item.id}`"
                        >{{ language.review }}</v-btn
                      >
                    </div>
                  </div>
                </v-expand-transition>
                <v-row align="end" class="white--text px-3 fill-height">
                  <v-col cols="12" class="info-card pb-2">
                    <div class="mb-2">
                      <span v-if="isDisabled(item)" class="subject-name">
                        {{ item.tenMon ? item.tenMon : "" }}
                      </span>
                      <router-link
                        v-else
                        :to="`/hocvien/khoahoc/${dangKyHocId}/monhoc/${item.id}`"
                        class="white--text text-decoration--none"
                      >
                        <span class="subject-name">{{
                          item.tenMon ? item.tenMon : ""
                        }}</span>
                      </router-link>
                    </div>
                    <div class="mt-n1">
                      {{ language.mucTieu }}
                      {{
                        item.tiLeCanDat
                          ? item.tiLeCanDat + " / 100%"
                          : language.kxd
                      }}
                    </div>
                    <div>
                      {{ language.gioiHan }}
                      {{
                        item.soNgayHoanThanh
                          ? item.soNgayHoanThanh + language.ngay
                          : language.khong
                      }}
                    </div>
                    <template
                      v-if="item.tienDoHoc && item.tienDoHoc.length > 0"
                    >
                      <div v-if="item.tienDoHoc[0].thoiGianBatDau">
                        {{ language.tgBatDau }}
                        {{ formatDate(item.tienDoHoc[0].thoiGianBatDau) }}
                      </div>
                      <div v-if="item.tienDoHoc[0].thoiGianHoanThanh">
                        {{ language.thoiGianHoanThanh }}
                        {{ formatDate(item.tienDoHoc[0].thoiGianHoanThanh) }}
                      </div>
                      <div class="mb-2">
                        {{ language.trangThai }}
                        {{ getTrangThai(item.tienDoHoc[0]) }}
                      </div>
                    </template>
                    <div>
                      <v-progress-linear
                        :value="
                          item.tienDoHoc && item.tienDoHoc.length > 0
                            ? item.tienDoHoc[0].tyLeThanhTich
                            : 0
                        "
                        :color="
                          item.tienDoHoc && item.tienDoHoc.length > 0
                            ? item.tienDoHoc[0].hocXong
                              ? '#1ee58e'
                              : '#FF9B8A'
                            : 'black'
                        "
                        height="6"
                        rounded
                      >
                      </v-progress-linear>
                      <span class="white--text percentage-complete"
                        >{{
                          item.tienDoHoc && item.tienDoHoc.length > 0
                            ? item.tienDoHoc[0].tyLeThanhTich
                            : 0
                        }}{{ language.phanTramHoanThanh }}</span
                      >
                    </div>
                  </v-col>
                </v-row>
              </v-img>
            </v-card>
          </v-hover>
        </div>
      </template>
      <template v-else>
        <v-card
          flat
          class="d-flex justify-center align-center"
          height="calc(100vh - 220px)"
          color="transparent"
          style="font-size: 30px; color: #636363"
        >
          {{ language.chuaCoMonHoc }}
        </v-card>
      </template>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <modal-gia-han-thoi-gian
      ref="modalGiaHanThoiGian"
      @updated="getDanhSachMonHoc(dangKyHocId)"
    ></modal-gia-han-thoi-gian>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import DangKyHocApi from "@/apiResources/DangKyHocApi";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { DangKyHocDTO } from "@/models/DangKyHocDTO";
import { MonHocDTO } from "@/models/MonHocDTO";
import { HocVienDTO } from "../../models/HocVienDTO";
import HocVienApi from "../../apiResources/HocVienApi";
import { TienDoHocDTO } from "@/models/TienDoHocDTO";
import LamBaiTapApi from "@/apiResources/LamBaiTapApi";
import ModalGiaHanThoiGian from "./ModalGiaHanThoiGian.vue";
export default Vue.extend({
  components: { ModalGiaHanThoiGian },
  data() {
    return {
      language: this.$store.state.language().component.giamSatTienTrinhHoc,
      model: 0,
      landing: false,
      loading: false,
      hocVienId: undefined as any,
      dangKyHocId: undefined as any,
      hocVien: {} as HocVienDTO,
      khoaHoc: {} as KhoaHocDTO,
      lstMonHoc: [] as MonHocDTO[],
      dangKyHoc: {} as DangKyHocDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: this.language.giamSat,
          disabled: false,
          href: "#/giamsat/hocvien",
          exact: true,
        },
        {
          text: this.hocVien.hoTen,
          disabled: false,
          href: `#/giamsat/hocvien/${this.hocVienId}/khoahoc`,
          exact: true,
        },
        {
          text: this.khoaHoc.kyHieu,
          disabled: false,
          href: `#/giamsat/hocvien/${this.hocVienId}/khoahoc/${this.dangKyHocId}`,
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  created() {
    this.landing = true;
    this.dangKyHocId = this.$route.params.dangKyHocId;
    this.hocVienId = this.$route.params.hocVienId;
    this.getKhoaHoc(this.dangKyHocId);
    this.getHocVien(this.hocVienId);
    this.getDanhSachMonHoc(this.dangKyHocId);
  },
  methods: {
    getTrangThai(item: TienDoHocDTO) {
      // debugger;
      if (item.hocXong) {
        if (!item.thoiGianBatDau || !item.thoiGianHoanThanh)
          return this.language.hoanThanh;
      }

      if (item.thoiGianBatDau) {
        if (item.thoiGianGioiHan) {
          let start = this.$moment(item.thoiGianBatDau);
          let limit = this.$moment(item.thoiGianGioiHan);
          if (item.thoiGianHoanThanh) {
            let complete = this.$moment(item.thoiGianHoanThanh);
            let totalThoiGianLam = complete.diff(start, "seconds");
            let totalNgayLam = complete.diff(start, "days");
            let totalThoiGianChoPhep = limit.diff(start, "seconds");
            if (totalThoiGianLam <= totalThoiGianChoPhep)
              return `${this.language.hoanThanh2}${totalNgayLam}${this.language.ngay2}`;
          } else {
            let now = this.$moment();
            let totalSeconds = limit.diff(now, "seconds");
            if (totalSeconds <= 0) return this.language.quaHan;
            else {
              let totalDays = limit.diff(now, "days");
              let totalHours = limit.diff(now, "hours");
              let totalMinutes = limit.diff(now, "minutes");
              if (totalDays > 0)
                return `${this.language.conHon} ${totalDays} ${this.language.ngay}`;
              else
                return `${this.language.con} ${totalHours}${this.language.h} ${totalMinutes}${this.language.ph}`;
            }
          }
        } else return this.language.koGioiHan;
      } else return this.language.chuaBatDau;
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    isDisabled(item: MonHocDTO) {
      // debugger;
      if (item.tienDoHoc && item.tienDoHoc.length !== 0) {
        return false;
      }
      return true;
    },
    getKhoaHoc(id: number) {
      KhoaHocApi.getKhoaHocByDangKyHocId(id)
        .then((res) => {
          this.khoaHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getHocVien(id: number) {
      HocVienApi.getHocVienById(id)
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDanhSachMonHoc(dangKyHocId: number) {
      MonHocApi.getGiamSatMonHoc(dangKyHocId)
        .then((res) => {
          this.lstMonHoc = res;
          this.landing = false;
        })
        .catch((res) => {
          this.landing = false;
          this.$snotify.error(this.language.thatBai3);
        });
    },
    showModalGiaHan(tienDoHocId: number) {
      (this.$refs.modalGiaHanThoiGian as any).show(tienDoHocId);
    },
  },
});
</script>
<style>
element.style {
  width: 100px;
  height: 100px;
  margin-right: 20px;
}
</style>
