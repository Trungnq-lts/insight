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
        <span class="px-3 page-header__title">{{
          khoaHoc ? khoaHoc.tenKhoa : ""
        }}</span>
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
          <span>{{ language.intro }}</span>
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
              :height="isMobile ? 350 : 220"
              :width="isMobile ? 300 : 180"
            >
              <v-img
                height="100%"
                gradient="20deg, #000000 50px, rgba(97, 91, 87, 0.12) 100%"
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
                    <v-btn
                      v-if="getTrangThai(item).id === 0"
                      class=""
                      style="font-weight: 550; margin-top: 6px; color: #292929"
                      >{{ language.koBiet }}
                    </v-btn>
                    <v-btn
                      v-else-if="getTrangThai(item).id === 1"
                      :loading="loading"
                      color="#50B5FF"
                      class=""
                      style="font-weight: 550; margin-top: 6px; color: #292929"
                      @click="onClickBatDau(dangKyHocId, item.id)"
                      >{{ language.batDau }}
                    </v-btn>
                    <v-btn
                      v-else-if="getTrangThai(item).id === 4"
                      :loading="loading"
                      color="#FFBA68"
                      class=""
                      style="font-weight: 550; margin-top: 6px; color: #292929"
                      @click="onClickBatDau(dangKyHocId, item.id)"
                      >{{ language.tiepTuc }}
                    </v-btn>
                    <v-btn
                      v-else
                      :loading="loading"
                      :color="getTrangThai(item).color"
                      class=""
                      style="font-weight: 550; margin-top: 6px; color: #292929"
                      :to="`/hocvien/khoahoc/${dangKyHocId}/monhoc/${item.id}`"
                      :disabled="
                        getTrangThai(item) ? getTrangThai(item).disabled : false
                      "
                      >{{
                        getTrangThai(item)
                          ? getTrangThai(item).name
                          : language.kxd
                      }}</v-btn
                    >
                  </div>
                </v-expand-transition>
                <v-row
                  v-if="isExpired(item.tienDoHoc[0])"
                  align="center"
                  class="white--text px-3 fill-height"
                >
                  <v-col cols="12">
                    <div class="text-center" style="font-size: 18px">
                      {{ language.timeOut }}
                      {{ item.tenMon ? item.tenMon : "" }}
                    </div>
                  </v-col>
                </v-row>
                <v-row v-else align="end" class="white--text px-3 fill-height">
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
                        item.tiLeCanDat ? item.tiLeCanDat + " / 100%" : "KXĐ"
                      }}
                    </div>
                    <template
                      v-if="
                        item.tienDoHoc &&
                        item.tienDoHoc.length > 0 &&
                        item.tienDoHoc[0].thoiGianBatDau
                      "
                    >
                      <template v-if="item.tienDoHoc[0].thoiGianGioiHan">
                        <div class="mb-1" v-if="!isExpired(item.tienDoHoc[0])">
                          {{ language.conLai }}
                          {{
                            item.tienDoHoc &&
                            item.tienDoHoc.length !== 0 &&
                            calcThoiGianConLai(item.tienDoHoc[0])
                              ? calcThoiGianConLai(item.tienDoHoc[0])
                              : "Không xác định"
                          }}
                          {{ language.ngay }}
                        </div>
                        <div class="mb-1" v-else>
                          {{ language.daHetThoiGianGioiHan }}
                        </div>
                      </template>
                      <div class="mb-1" v-else>{{ language.gioiHanKo }}</div>
                    </template>
                    <div v-else class="mb-1">
                      {{ language.gioiHan }}
                      {{
                        item.soNgayHoanThanh
                          ? item.soNgayHoanThanh + language.ngay2
                          : language.ko
                      }}
                    </div>
                    <div v-if="getTrangThai(item).showTyLe">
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
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { MonHocDTO } from "@/models/MonHocDTO";
import { TienDoHocDTO } from "@/models/TienDoHocDTO";
import LamBaiTapApi from "@/apiResources/LamBaiTapApi";
import HocVienApi from "@/apiResources/HocVienApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().layout.caNhan.tienTrinhHoc,
      model: 0,
      loading: false,
      landing: false,
      khoaHoc: {} as KhoaHocDTO,
      lstMonHoc: [] as MonHocDTO[],
      dangKyHocId: undefined as any,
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
          text: this.$store.state.language().layout.caNhan.tienTrinhHoc
            .khoaHocCuaToi,
          disabled: false,
          href: "#/hocvien/khoahoc",
          exact: true,
        },
        {
          text: this.khoaHoc.kyHieu,
          disabled: true,
          href: `#/hocvien/khoahoc/${this.dangKyHocId}`,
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
    this.getDanhSachMonHoc();
    this.getKhoaHoc();
  },
  mounted() {},
  methods: {
    onClickBatDau(dangKyHocId: number, monHocId: number) {
      this.loading = true;
      LamBaiTapApi.updateThoiGianBatDauHoc(dangKyHocId, monHocId)
        .then((res) => {
          this.loading = false;
          window.location.href = `#/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}`;
          // this.$snotify.success("Oke");
        })
        .catch((err) => {
          this.loading = false;
          if (err.response && err.response.data) {
            this.$snotify.confirm(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.daCoLoi);
          }
        });
    },
    calcThoiGianConLai(item: TienDoHocDTO) {
      if (item && item.thoiGianBatDau && item.thoiGianGioiHan) {
        let start = this.$moment(item.thoiGianBatDau);
        let limit = this.$moment(item.thoiGianGioiHan);
        let totalDays = limit.diff(start, "days");
        return totalDays;
      }
      return undefined;
    },
    isDisabled(item: MonHocDTO) {
      if (item.tienDoHoc) {
        if (item.tienDoHoc.length === 0) return true;
        else {
          return this.isExpired(item.tienDoHoc[0]);
        }
      }
      return true;
    },
    isExpired(item: TienDoHocDTO) {
      if (item) {
        if (item.hocXong) return false;
        else {
          if (item.thoiGianGioiHan) {
            // debugger;
            let now = this.$moment();
            let limit = this.$moment(item.thoiGianGioiHan);
            let totalSeconds = limit.diff(now, "seconds");
            if (totalSeconds <= 0) return true;
            else return false;
          } else return false;
        }
      } else return false;
    },
    getTrangThai(item: MonHocDTO) {
      if (item.tienDoHoc && item.tienDoHoc.length > 0) {
        if (item.tienDoHoc[0].hocXong)
          return {
            id: 3,
            name: this.language.hoanThanh,
            disabled: false,
            showTyLe: true,
            color: "#1ee58e",
          };
        else {
          // debugger;
          if (item.tienDoHoc[0].thoiGianBatDau)
            return {
              id: 2,
              name: this.language.tiepTuc,
              disabled: false,
              showTyLe: true,
              color: "#FFBA68",
            };
          else {
            if (item.tienDoHoc[0].tyLeThanhTich > 0)
              return {
                id: 4,
                name:this.language.tiepTuc,
                disabled: false,
                showTyLe: true,
                color: "#FFBA68",
              };
            else
              return {
                id: 1,
                name: this.language.batDau,
                disabled: false,
                showTyLe: false,
                color: "#50B5FF",
              };
          }
        }
      } else
        return {
          id: 0,
          name: this.language.koXacDinh,
          disabled: true,
          showTyLe: false,
          color: "#50B5FF",
        };
    },
    getKhoaHoc() {
      KhoaHocApi.getKhoaHocHocVien(this.dangKyHocId)
        .then((res) => {
          this.khoaHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThongTinKhoaHocThatBai);
        });
    },
    getDanhSachMonHoc() {
      MonHocApi.getMonHocHocVien(this.dangKyHocId)
        .then((res) => {
          this.lstMonHoc = res;
          this.landing = false;
        })
        .catch((res) => {
          this.landing = false;
          this.$snotify.error(this.language.layThongTinKhoaHocThatBai);
        });
    },
  },
});
</script>
<style>
.subject-name {
  font-size: 19px;
  line-height: 26px;
}
.info-card {
  font-size: 14px;
}
.percentage-complete {
  font-size: 14px;
}
.v-card--reveal {
  align-items: center;
  bottom: 0;
  justify-content: center;
  position: absolute;
  width: 100%;
}
</style>
