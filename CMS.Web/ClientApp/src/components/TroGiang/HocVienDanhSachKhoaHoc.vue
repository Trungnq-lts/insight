<template>
  <div class="page-giam-sat-hoc-vien">
    <template v-if="!landing">
      <v-row>
        <v-col cols="12" class="pa-0">
          <v-toolbar
            height="160"
            color="#505763"
            class="my-courses-bar--shadow"
            dark
          >
            <v-container class="tab__container">
              <div class="page-header__breadcrumbs">
                <v-breadcrumbs class="pa-0" :items="breadcrumbs">
                  <template v-slot:divider>
                    <v-icon>mdi-chevron-right</v-icon>
                  </template>
                  <template v-slot:item="{ item }">
                    <v-breadcrumbs-item
                      :href="item.href"
                      :disabled="item.disabled"
                      >{{ item.text }}</v-breadcrumbs-item
                    >
                  </template>
                </v-breadcrumbs>
              </div>
              <div style="color: #ffffff; font-size: 26px; letter-spacing: 1px">
                {{ hocVien.hoTen }}
              </div>
            </v-container>
          </v-toolbar>
        </v-col>
      </v-row>
      <v-container class="tab__container pt-0 px-0 px-sm-3">
        <template v-if="danhSachKhoaHoc && danhSachKhoaHoc.length !== 0">
          <v-card
            v-for="(dangKyHoc, i) in danhSachKhoaHoc"
            :key="i"
            :height="isMobile ? 'auto' : 180"
            :max-width="$vuetify.breakpoint.smOnly ? 800 : 880"
            class="q-card-shadow rounded-20 mt-sm-6 mt-4 mx-auto courses-card"
            :ripple="false"
          >
            <v-row>
              <v-col cols="12" sm="4" class="py-0 pr-md-0">
                <v-img
                  class="rounded-15 courses-card__image"
                  :src="
                    dangKyHoc.anhDaiDien
                      ? HOST +
                        '/api/fileupload/download/' +
                        dangKyHoc.anhDaiDien
                      : '/static/img/logo.png'
                  "
                  :height="isMobile ? 220 : 180"
                  :width="isMobile ? '100%' : 250"
                >
                </v-img>
              </v-col>
              <v-col
                cols="12"
                sm="8"
                class="ml-sm-n6 ml-md-n8 px-8 pt-2 pa-md-3"
              >
                <div class="courses-card__title mt-2">
                  {{ dangKyHoc.tenKhoa }}
                </div>
                <div class="d-flex align-center">
                  <v-divider vertical class="grey my-1 mr-2"></v-divider>
                  <router-link
                    class="courses-card__author"
                    :to="`/trung-tam/${dangKyHoc.trungTamId}`"
                  >
                    <div>
                      {{
                        dangKyHoc.trungTam
                          ? dangKyHoc.trungTam.tenTrungTam
                          : "Lotus Academy"
                      }}
                    </div>
                  </router-link>
                </div>
                <div class="courses-card__info mt-2">
                  {{ language.loTrinh }}
                  {{ dangKyHoc.soMonHoc ? dangKyHoc.soMonHoc : 0 }}
                  {{ language.monHoc }}
                  <a
                    class="text-decoration--none"
                    style="font-size: 15px; color: #686868"
                    @click="
                      showModalShowAnhMinhHoa(dangKyHoc.linkAnhMinhHoaKhoaHoc)
                    "
                    >{{ language.xemThem }}</a
                  >
                </div>
                <div
                  :class="
                    !isMobile
                      ? 'courses-card__actions d-flex'
                      : 'mt-3 mb-1 d-flex'
                  "
                  :style="`right:${
                    $vuetify.breakpoint.smOnly ? '-18px' : '-10px'
                  }`"
                >
                  <v-spacer></v-spacer>
                  <v-btn
                    depressed
                    class="bg-gradient--lightblue pl-5"
                    dark
                    rounded
                    :to="`/giamsat/hocvien/${dangKyHoc.hocVienId}/khoahoc/${dangKyHoc.id}`"
                    >Review
                    <v-icon size="20" right>mdi-arrow-right</v-icon></v-btn
                  >
                </div>
              </v-col>
            </v-row>
          </v-card>
        </template>
        <template v-else>
          <div class="tab__nocontent">{{ language.des }}</div>
        </template>
        <modal-show-anh-minh-hoa
          ref="modalShowAnhMinhHoa"
        ></modal-show-anh-minh-hoa>
      </v-container>
    </template>
    <template v-else>
      <div class="pa-0 pa-sm-2 mt-sm-3">
        <circle-loading></circle-loading>
      </div>
    </template>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import HocVienApi from "../../apiResources/HocVienApi";
import { DangKyHocDTO } from "../../models/DangKyHocDTO";
import { HocVienDTO } from "../../models/HocVienDTO";
import ModalShowAnhMinhHoa from "../CaNhan/ModalShowAnhMinhHoa.vue";
export default Vue.extend({
  components: { ModalShowAnhMinhHoa },
  data() {
    return {
      language: this.$store.state.language().component.hocVienDanhSach,
      landing: false,
      HOST: process.env.VUE_APP_ROOT_API,
      hocVienId: 0 as any,
      hocVien: {} as HocVienDTO,
      danhSachKhoaHoc: {} as DangKyHocDTO[],
      loading: false,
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
          text: this.language.giamSat,
          disabled: false,
          href: "#/giamsat/hocvien",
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
    this.hocVienId = this.$route.params.hocVienId;
    this.getHocVien(this.hocVienId);
    this.getDanhSachKhoaHoc();
  },
  methods: {
    getHocVien(id: number) {
      HocVienApi.getHocVienById(id)
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDanhSachKhoaHoc() {
      this.loading = true;
      HocVienApi.getGiamSatDanhSachKhoaHocHocVien(this.hocVienId, {
        itemsPerPage: -1,
      })
        .then((res) => {
          this.danhSachKhoaHoc = res.data;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    showModalShowAnhMinhHoa(linkAnhMinhHoa: string) {
      (this.$refs.modalShowAnhMinhHoa as any).show(linkAnhMinhHoa);
    },
  },
});
</script>
<style>
.page-giam-sat-hoc-vien .v-breadcrumbs__item {
  color: #fff;
}
</style>
