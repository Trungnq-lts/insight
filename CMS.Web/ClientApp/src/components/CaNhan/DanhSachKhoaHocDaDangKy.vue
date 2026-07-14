<template>
  <div class="page-my-courses">
    <template v-if="!landing">
      <v-row>
        <v-col cols="12" class="pa-0">
          <v-toolbar height="90" color="#505763" class="my-courses-bar--shadow" dark>
            <v-container class="tab__container">
              <div class="my-courses__title">{{ language.myCourse }}</div>
            </v-container>
            <template v-slot:extension>
              <v-container class="tab__container py-0">
                <v-tabs class="tab-header" background-color="transparent" v-model="tab">
                  <v-tab class="tab-header__title" href="#tab-registered">{{ language.registered }}</v-tab>
                  <v-tab class="tab-header__title" href="#tab-unregistered">{{ language.unregistered }}</v-tab>
                  <v-tabs-slider color="rgba(255,255,255,.7)"></v-tabs-slider>
                </v-tabs>
              </v-container>
            </template>
          </v-toolbar>
        </v-col>
      </v-row>
      <v-container class="tab__container pt-0 px-0 px-sm-3">
        <v-tabs-items v-model="tab">
          <v-tab-item value="tab-registered">
            <template v-if="danhSachKhoaHoc && danhSachKhoaHoc.length !== 0">
              <v-card v-for="(dangKyHoc, i) in danhSachKhoaHoc" :key="i" :height="isMobile ? 'auto' : 180"
                :max-width="$vuetify.breakpoint.smOnly ? 800 : 880" class="
                  q-card-shadow
                  rounded-20
                  mt-sm-6 mt-4
                  mx-auto
                  courses-card
                " :ripple="false">
                <v-row>
                  <v-col cols="12" sm="4" class="py-0 pr-md-0">
                    <v-img class="rounded-15 courses-card__image" :src="dangKyHoc.anhDaiDien
                      ? HOST +
                      '/api/fileupload/download/' +
                      dangKyHoc.anhDaiDien
                      : '/static/img/logo.png'
                      " :height="isMobile ? 220 : 180" :width="isMobile ? '100%' : 250">
                    </v-img>
                  </v-col>
                  <v-col cols="12" sm="8" class="ml-sm-n6 ml-md-n8 px-8 pt-2 pa-md-3">
                    <div class="courses-card__title mt-2">
                      {{ dangKyHoc.tenKhoa }}
                    </div>
                    <div class="d-flex align-center">
                      <v-divider vertical class="grey my-1 mr-2"></v-divider>
                      <router-link class="courses-card__author" :to="`/trung-tam/${dangKyHoc.trungTamId ? dangKyHoc.trungTamId : 1
                        }`">
                        <div>
                          {{
                            dangKyHoc.trungTam
                            ? dangKyHoc.trungTam.tenTrungTam
                            : "Lotus Academy"
                          }}
                        </div>
                      </router-link>
                    </div>
                    <!-- <div class="d-flex align-center mt-2">
                    <b style="color: #fbc02d">4.8</b>
                    <v-rating
                      size="17"
                      dense
                      :value="4.8"
                      half-increments
                      color="yellow darken-2"
                      class="mx-1 mb-1 d-flex"
                    ></v-rating>
                    <div class="courses-card__info">(100)</div>
                  </div> -->
                    <div class="courses-card__info mt-2">
                      {{ language.timeLine }}
                      {{ dangKyHoc.soMonHoc ? dangKyHoc.soMonHoc : 0 }} {{ language.subject }}
                      <a class="text-decoration--none" style="font-size: 15px; color: #686868" @click="
                        showModalShowAnhMinhHoa(
                          dangKyHoc.linkAnhMinhHoaKhoaHoc
                        )
                        ">{{ language.more }}</a>
                    </div>
                    <div :class="!isMobile
                      ? 'courses-card__actions d-flex'
                      : 'mt-3 mb-1 d-flex'
                      " :style="`right:${$vuetify.breakpoint.smOnly ? '-18px' : '-10px'
    }`">
                      <v-spacer></v-spacer>
                      <v-btn depressed class="bg-gradient--lightblue pl-5" dark rounded
                        :to="'/hocvien/khoahoc/' + dangKyHoc.id">{{ language.getIn }}
                        <v-icon size="20" right>mdi-arrow-right</v-icon></v-btn>
                    </div>
                  </v-col>
                </v-row>
              </v-card>
            </template>
            <template v-else>
              <div class="tab__nocontent">{{ language.notRegistered }}</div>
            </template>
          </v-tab-item>
          <v-tab-item value="tab-unregistered">
            <template v-if="danhSachKhoaHocChuaDangKy &&
              danhSachKhoaHocChuaDangKy.length !== 0
              ">
              <v-card v-for="(dangKyHoc, i) in danhSachKhoaHocChuaDangKy" :key="i" :height="isMobile ? 'auto' : 180"
                :max-width="$vuetify.breakpoint.smOnly ? 800 : 880" class="
                  q-card-shadow
                  rounded-20
                  mt-sm-6 mt-4
                  mx-auto
                  courses-card
                " :ripple="false">
                <v-row>
                  <v-col cols="12" sm="4" class="py-0 pr-md-0">
                    <v-img class="rounded-15 courses-card__image" :src="dangKyHoc.anhDaiDien
                      ? HOST +
                      '/api/fileupload/download/' +
                      dangKyHoc.anhDaiDien
                      : '/static/img/logo.png'
                      " :height="isMobile ? 220 : 180" :width="isMobile ? '100%' : 250">
                    </v-img>
                  </v-col>
                  <v-col cols="12" sm="8" class="ml-sm-n6 ml-md-n8 px-8 pt-2 pa-md-3">
                    <div class="courses-card__title mt-2">
                      {{ dangKyHoc.tenKhoa }}
                    </div>
                    <div class="d-flex align-center">
                      <v-divider vertical class="grey my-1 mr-2"></v-divider>
                      <router-link class="text-decoration--none" :to="`/trung-tam/${dangKyHoc.trungTamId}`">
                        <div class="courses-card__author">
                          {{
                            dangKyHoc.trungTam
                            ? dangKyHoc.trungTam.tenTrungTam
                            : "Lotus Academy"
                          }}
                        </div>
                      </router-link>
                    </div>
                    <div class="courses-card__info mt-2">
                      Lộ trình ·
                      {{ dangKyHoc.soMonHoc ? dangKyHoc.soMonHoc : 0 }} môn học
                      <a class="text-decoration--none" style="font-size: 15px; color: #686868" @click="
                        showModalShowAnhMinhHoa(
                          dangKyHoc.linkAnhMinhHoaKhoaHoc
                        )
                        ">{{ language.more }}</a>
                    </div>
                    <div :class="!isMobile
                      ? 'courses-card__actions d-flex'
                      : 'mt-3 mb-1 d-flex'
                      " :style="`right:${$vuetify.breakpoint.smOnly ? '-18px' : '-10px'
    }`">
                      <v-spacer></v-spacer>
                      <v-btn depressed class="bg-gradient--lightblue px-5" dark rounded
                        @click="showModalDangKyKhoaHoc(dangKyHoc)">{{ language.register }}</v-btn>
                    </div>
                  </v-col>
                </v-row>
              </v-card>
            </template>
            <template v-else>
              <div class="tab__nocontent">{{ language.emptCourse }}</div>
            </template>
          </v-tab-item>
        </v-tabs-items>
      </v-container>
    </template>
    <template v-else>
      <div class="pa-0 pa-sm-2 mt-sm-3">
        <circle-loading></circle-loading>
      </div>
    </template>
    <modal-dang-ky-khoa-hoc ref="modalDangKyKhoaHoc" @registed="registed"></modal-dang-ky-khoa-hoc>
    <modal-show-anh-minh-hoa ref="modalShowAnhMinhHoa"></modal-show-anh-minh-hoa>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import HocVienApi from "../../apiResources/HocVienApi";
import { DangKyHocDTO } from "../../models/DangKyHocDTO";
import ModalDangKyKhoaHoc from "./ModalDangKyKhoaHoc.vue";
import ModalShowAnhMinhHoa from "./ModalShowAnhMinhHoa.vue";
export default Vue.extend({
  components: { ModalDangKyKhoaHoc, ModalShowAnhMinhHoa },
  data() {
    return {
      tab: 0,
      landing: false,
      HOST: process.env.VUE_APP_ROOT_API,
      danhSachKhoaHoc: [] as DangKyHocDTO[],
      loading: false,
      danhSachKhoaHocChuaDangKy: [] as DangKyHocDTO[],
      language: this.$store.state.language().layout.caNhan.danhSachKhoaHocDaDangKy
    };
  },
  computed: {
    // breadcrumbs(): any {
    //   return [
    //     {
    //       text: "Home",
    //       disabled: false,
    //       href: "#/",
    //       exact: true,
    //     },
    //     {
    //       text: "Khóa học của tôi",
    //       disabled: true,
    //       href: "#/hocvien/khoahoc",
    //       exact: true,
    //     },
    //   ];
    // },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  created() {
    this.landing = true;
    this.getDanhSachKhoaHoc();
  },
  methods: {
    registed(dangKyHocId: number) {
      window.location.href = `#/hocvien/khoahoc/${dangKyHocId}`;
    },
    getDanhSachKhoaHoc() {
      this.loading = true;
      HocVienApi.getDanhSachKhoaHocDangKy({ itemsPerPage: -1 })
        .then((res) => {
          this.danhSachKhoaHoc = res.data;
          this.getDanhSachKhoaHocChuaDangKy();
        })
        .catch((res) => {
          this.landing = false;
          this.loading = false;
          this.$snotify.error("Lấy danh sách khóa học thất bại!");
        });
    },
    getDanhSachKhoaHocChuaDangKy() {
      HocVienApi.getDanhSachKhoaHocChuaDangKy({ itemsPerPage: -1 })
        .then((res) => {
          this.danhSachKhoaHocChuaDangKy = res.data;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error("Lấy danh sách khóa học thất bại!");
        });
    },
    showModalDangKyKhoaHoc(dangKyHoc: any) {
      (this.$refs.modalDangKyKhoaHoc as any).show(dangKyHoc);
    },
    showModalShowAnhMinhHoa(linkAnhMinhHoa: string) {
      (this.$refs.modalShowAnhMinhHoa as any).show(linkAnhMinhHoa);
    },
  },
});
</script>
<style>
.page-my-courses .theme--light.v-tabs-items {
  background-color: transparent;
}

.tab__container {
  max-width: 1010px;
}

.courses-card {
  transition: all 0.3s ease-in-out;
}

.courses-card:hover {
  transform: translateY(-10px);
  transition: all 0.3s ease-in-out;
}

.courses-card__image {
  border: 0.5px solid #eeeeee !important;
}

.courses-card__title {
  font-size: 22px;
  color: #3c3b37;
}

.courses-card__author {
  font-size: 18px;
  color: #1876f2;
  text-decoration: none;
}

.courses-card__author:hover {
  text-decoration: underline;
}

.courses-card__info {
  color: #686868 !important;
}

.courses-card__actions {
  position: relative;
  top: 15px;
}

.my-courses__title {
  color: #ffffff;
  font-size: 26px;
  margin-top: 40px;
  letter-spacing: 1px;
}

.tab-header .v-tabs-slider-wrapper {
  height: 6px !important;
}

.tab-header .v-slide-group__prev {
  flex: 0 1 !important;
  min-width: 0px !important;
}

.my-courses-bar--shadow {
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.3) !important;
}

.tab-header__title {
  font-size: 15px;
  text-transform: capitalize !important;
}

.tab__nocontent {
  font-size: 26px;
  display: flex;
  justify-content: center;
  height: 300px;
  align-items: center;
  color: #3c3b37;
}
</style>