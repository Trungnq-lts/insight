<template>
  <div class="page-vao-hoc">
    <template v-if="!landing">
      <v-row>
        <v-col cols="12" class="pa-0">
          <v-toolbar height="90" class="toolbar-tenbaitap">
            <v-container class="container--wrap">
              <div>
                <v-breadcrumbs
                  class="px-0 py-0 item-bread"
                  :items="breadcrumbs"
                >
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
              <v-toolbar-title class="mt-1 toolbar__title--tenbaitap">{{
                monHoc ? monHoc.tenMon : ""
              }}</v-toolbar-title>
            </v-container>
          </v-toolbar>
        </v-col>
      </v-row>
      <v-container class="container--wrap pb-0 mt-2">
        <!-- <template v-if="monHoc.gioiThieu">
          <div class="font-weight-bold mb-3">Giới thiệu</div>
          <div v-html="monHoc.gioiThieu"></div>
        </template> -->

        <template v-if="lstChiTietMonHoc.length !== 0">
          <div class="block__title font-weight-bold mb-3">Bài giảng</div>
          <v-slide-group
            class="box-slide mb-4"
            v-model="model"
            center-active
            mandatory
          >
            <template v-slot:prev>
              <v-btn class="btn-control-prev" color="white" fab small
                ><v-icon>mdi-chevron-left</v-icon></v-btn
              >
            </template>
            <template v-slot:next>
              <v-btn class="btn-control-next" color="white" fab small
                ><v-icon>mdi-chevron-right</v-icon></v-btn
              >
            </template>
            <v-slide-item
              v-for="(chiTiet, indexCTMH) in lstChiTietMonHoc"
              :key="indexCTMH"
              v-slot="{ toggle }"
              :value="indexCTMH"
            >
              <v-card
                :ripple="false"
                class="q-card-shadow rounded-15 ma-2"
                width="267"
                @click="toggle"
              >
                <v-hover v-slot="{ hover }">
                  <v-img
                    height="150"
                    contain
                    class="white bai-giang__image"
                    :aspect-ratio="16 / 9"
                    src="static/img/logo.png"
                    @click="playVideo(chiTiet.id, chiTiet.videoBaiGiangId)"
                    :title="language.clickDeXem"
                  >
                    <div
                      class="fill-height d-flex justify-center align-center bai-giang__image--bg"
                    >
                      <v-btn
                        :class="{ 'show-btns': hover }"
                        color="rgba(255, 255, 255, 0)"
                        icon
                        x-large
                        :loading="loadingVideo"
                      >
                        <v-icon
                          :class="{ 'show-btns': hover }"
                          color="rgba(255, 255, 255, 0)"
                          x-large
                        >
                          mdi-play
                        </v-icon>
                      </v-btn>
                    </div>
                  </v-img>
                </v-hover>
                <v-divider class="grey lighten-2"></v-divider>
                <div
                  class="bai-giang__title pa-4 text-decoration--none"
                  @click="playVideo(chiTiet.id, chiTiet.videoBaiGiangId)"
                  :title="`${chiTiet.kyHieu} - ${chiTiet.soThuTuHoc}: ${chiTiet.tenChiTietMonHoc}`"
                >
                  {{ chiTiet.kyHieu }} - {{ chiTiet.soThuTuHoc }}:
                  {{
                    chiTiet.tenChiTietMonHoc
                      ? trimWord(chiTiet.tenChiTietMonHoc, 20)
                      : ""
                  }}
                </div>
              </v-card>
            </v-slide-item>
          </v-slide-group>
        </template>

        <template v-if="isHaveTaiLieu">
          <div class="block__title font-weight-bold">Tài liệu</div>
          <div class="mb-4 d-flex flex-wrap">
            <template v-for="(chiTietTaiLieu, indexCTTL) in lstChiTietMonHoc">
              <template
                v-if="
                  chiTietTaiLieu.hocLieuChiTietMon &&
                  chiTietTaiLieu.hocLieuChiTietMon.length > 0
                "
              >
                <div :key="`hoc-lieu-${indexCTTL}`">
                  <div class="mx-2 mt-3" style="color: #73726c">
                    {{ chiTietTaiLieu.kyHieu }} -
                    {{ chiTietTaiLieu.soThuTuHoc }}:
                    {{
                      chiTietTaiLieu.tenChiTietMonHoc
                        ? chiTietTaiLieu.tenChiTietMonHoc
                        : ""
                    }}
                  </div>
                  <div :key="indexCTTL" class="d-flex flex-wrap">
                    <v-card
                      v-for="hocLieu in chiTietTaiLieu.hocLieuChiTietMon"
                      :key="hocLieu.id"
                      class="q-card-shadow rounded-lg ma-2"
                      width="250"
                    >
                      <div class="px-4 py-3 d-flex align-center">
                        <v-avatar rounded="lg" size="48" class="mr-3">
                          <v-img
                            :src="getIconFile(hocLieu.loaiHocLieuId)"
                            style="background: transparent"
                          >
                          </v-img>
                        </v-avatar>
                        <div
                          :title="hocLieu.linkFile"
                          class="hoc-lieu__title d-flex align-center"
                        >
                          {{ trimWord(hocLieu.linkFile, 12) }}
                        </div>
                        <v-spacer></v-spacer>
                        <v-btn
                          v-if="laHocVienChinhThuc"
                          :title="language.taiXuong"
                          icon
                          small
                          absolute
                          right
                          :href="
                            HOST +
                            '/api/fileupload/download/' +
                            hocLieu.linkFile
                          "
                          target="_blank"
                        >
                          <v-icon size="20" color="grey">mdi-download</v-icon>
                        </v-btn>
                      </div>
                    </v-card>
                  </div>
                </div>
              </template>
            </template>
          </div>
        </template>

        <div class="block__title font-weight-bold mb-3" id="danhSachLamBaiTap">
          Bài tập
        </div>
        <v-row>
          <v-col cols="12" md="9" class="py-0 pr-md-0">
            <template v-if="lstLamBaiTap.length !== 0">
              <v-data-iterator
                :loading="loading"
                :items="lstLamBaiTap"
                @update:options="getDanhSachLamBaiTapHocVien"
                :options.sync="searchParamsLamBaiTapHocVien"
                :server-items-length="totalItems"
                :page.sync="searchParamsLamBaiTapHocVien.page"
                hide-default-footer
                @page-count="pageCount = $event"
                locale="vi-Vi"
              >
                <template v-slot:default="props">
                  <template v-if="loading">
                    <v-card
                      v-for="n in 10"
                      :key="`loader-${n}`"
                      width="100%"
                      tile
                      class="q-card-shadow"
                    >
                      <v-skeleton-loader
                        class="px-4 py-3"
                        type="list-item-two-line"
                      ></v-skeleton-loader>
                      <v-divider class="grey lighten-4"></v-divider>
                    </v-card>
                  </template>
                  <template v-else>
                    <v-card
                      v-for="(item, idxBaiTap) in props.items"
                      :key="idxBaiTap"
                      width="100%"
                      tile
                      class="q-card-shadow card-bai-tap"
                      :to="`/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/${item.baiTap.id}/lambaitap`"
                      :ripple="false"
                    >
                      <v-card-text
                        class="px-6 px-md-8 py-5 py-md-7 d-block d-sm-flex align-center flex-wrap"
                      >
                        <template v-if="item.baiTap">
                          <div
                            :style="`max-width: ${
                              $vuetify.breakpoint.smAndUp ? '70%' : '100%'
                            }`"
                          >
                            <div class="bai-tap__title">
                              {{
                                `${
                                  item.baiTap.kyHieuBaiTap +
                                  ": " +
                                  item.baiTap.tieuDe
                                }`
                              }}
                            </div>
                            <div class="bai-tap__subtitle d-flex">
                              <span style="color: #738f93">
                                {{
                                  item.baiTap.chiTietMonHoc.tenChiTietMonHoc
                                }}</span
                              >
                              <v-divider
                                class="mx-2 my-1"
                                style="background-color: #738f93"
                                vertical
                              ></v-divider>
                              <span :style="getColorMucDo(item.baiTap.mucDo)">
                                {{ getTenMucDo(item.baiTap.mucDo) }}</span
                              >
                            </div>
                          </div>
                          <v-spacer></v-spacer>
                          <div class="d-flex align-center">
                            <v-spacer></v-spacer>
                            <v-tooltip v-if="item.baiTap.laBatBuoc" top>
                              <template v-slot:activator="{ on, attrs }">
                                <v-avatar
                                  size="24"
                                  class="mr-3"
                                  v-bind="attrs"
                                  v-on="on"
                                >
                                  <v-img
                                    src="https://img.icons8.com/fluent/48/000000/star.png"
                                  ></v-img>
                                </v-avatar>
                              </template>
                              <span>{{ language.batBuocLam }}</span>
                            </v-tooltip>
                            <v-btn
                              class="px-6 mt-2 mt-sm-0"
                              height="40"
                              :color="getTinhTrangBaiTap(item).color"
                              depressed
                              outlined
                              :to="`/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/${item.baiTap.id}/lambaitap`"
                              >{{ getTinhTrangBaiTap(item).text }}</v-btn
                            >
                          </div>
                        </template>
                      </v-card-text>
                      <v-divider class="grey lighten-4"></v-divider>
                    </v-card>
                  </template>
                </template>
                <template v-slot:footer>
                  <div class="table__footer--pagination d-flex justify-center">
                    <v-pagination
                      v-model="searchParamsLamBaiTapHocVien.page"
                      class="my-3"
                      :length="pageCount"
                      circle
                      total-visible="10"
                      @input="
                        getDanhSachLamBaiTapHocVien(
                          searchParamsLamBaiTapHocVien
                        )
                      "
                    ></v-pagination>
                  </div>
                </template>
              </v-data-iterator>
            </template>
            <template v-else>
              <v-card width="100%" tile class="q-card-shadow">
                <v-card-text
                  class="px-8 py-7 d-flex align-center justify-center"
                  style="color: #0e141e; font-size: 20px"
                >
                  {{ language.koTimThayBaiTap }}
                </v-card-text>
              </v-card>
            </template>
          </v-col>
          <v-col cols="12" md="3" class="py-md-0 pr-md-0 pl-md-7">
            <div class="bai-tap__box-filters">
              <div
                style="
                  color: #5d6b79;
                  font-family: 'IBM Plex Sans', 'Roboto', sans-serif;
                  font-size: 28px;
                "
              >
                Filter
              </div>
              <div class="group-label">{{ language.uuTien }}</div>
              <v-radio-group
                class="mt-2"
                hide-details
                v-model="searchParamsLamBaiTapHocVien.laBatBuoc"
                @change="
                  getDanhSachLamBaiTapHocVien(searchParamsLamBaiTapHocVien)
                "
                :disabled="loading"
              >
                <v-radio
                  :label="language.tatCa"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="0"
                ></v-radio>
                <v-radio
                  :label="language.batBuocLam"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="1"
                ></v-radio>
                <v-radio
                  :label="language.koBatBuocLam"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="2"
                ></v-radio>
              </v-radio-group>
              <v-divider class="grey lighten-2 mt-4"></v-divider>
              <div class="group-label">{{ language.tinhTrangLamBaiTap }}</div>
              <v-radio-group
                class="mt-2"
                hide-details
                v-model="searchParamsLamBaiTapHocVien.tinhTrang"
                @change="
                  getDanhSachLamBaiTapHocVien(searchParamsLamBaiTapHocVien)
                "
                :disabled="loading"
              >
                <v-radio
                  :label="language.tatCa"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="0"
                ></v-radio>
                <v-radio
                  :label="language.dung"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="1"
                ></v-radio>
                <v-radio
                  :label="language.sai"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="2"
                ></v-radio>
                <v-radio
                  :label="language.doi"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="3"
                ></v-radio>
                <v-radio
                  :label="language.chuaHoanThanh"
                  on-icon="$checkboxOn"
                  off-icon="$checkboxOff"
                  color="#5E9CF1"
                  :value="4"
                ></v-radio>
              </v-radio-group>
              <template v-if="lstChiTietMonHoc.length > 0">
                <v-divider class="grey lighten-2 mt-4"></v-divider>
                <div class="group-label">{{ language.phanHoc }}</div>
                <v-radio-group
                  class="mt-2"
                  hide-details
                  v-model="searchParamsLamBaiTapHocVien.chiTietMonHocId"
                  @change="
                    getDanhSachLamBaiTapHocVien(searchParamsLamBaiTapHocVien)
                  "
                  :disabled="loading"
                >
                  <v-radio
                    :label="language.tatCa"
                    on-icon="$checkboxOn"
                    off-icon="$checkboxOff"
                    color="#5E9CF1"
                    :value="0"
                  ></v-radio>
                  <v-radio
                    v-for="(item, index) in lstChiTietMonHoc"
                    :key="index"
                    :label="item.tenChiTietMonHoc"
                    :value="item.id"
                    on-icon="$checkboxOn"
                    off-icon="$checkboxOff"
                    color="#5E9CF1"
                  ></v-radio>
                </v-radio-group>
              </template>
            </div>
          </v-col>
        </v-row>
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
import { ChiTietMonHocDTO } from "@/models/ChiTietMonHocDTO";
import ChiTietMonHocApi from "@/apiResources/ChiTietMonHocApi";
import KhoaHocApi from "@/apiResources/KhoaHocApi";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { LamBaiTapDTO } from "@/models/LamBaiTapDTO";
import LamBaiTapApi, {
  GetLamBaiTapHocVienParams,
} from "@/apiResources/LamBaiTapApi";
import VideoPlayerApi from "../../apiResources/VideoPlayerApi";
import MonHocApi from "@/apiResources/MonHocApi";
import { MonHocDTO } from "@/models/MonHocDTO";
import DangKyHocApi from "@/apiResources/DangKyHocApi";
import { DangKyHocDTO } from "@/models/DangKyHocDTO";

const fileIcons = {
  zip: "static/img/Icons/winrar.png",
  rar: "static/img/Icons/winrar.png",
  pdf: "static/img/Icons/pdf.png",
  xls: "static/img/Icons/xlsx.png",
  xlsx: "static/img/Icons/xlsx.png",
  doc: "static/img/Icons/docx.png",
  docx: "static/img/Icons/docx.png",
  ppt: "static/img/Icons/pptx.png",
  pptx: "static/img/Icons/pptx.png",
  other: "static/img/Icons/file.png",
  htm: "static/img/Icons/html.png",
  html: "static/img/Icons/html.png",
  css: "static/img/Icons/css.png",
  cs: "static/img/Icons/cs.png",
  cpp: "static/img/Icons/cpp.png",
  java: "static/img/Icons/java.png",
  jpa: "static/img/Icons/spring.png",
  vue: "static/img/Icons/vue.png",
  js: "static/img/Icons/js.png",
  ts: "static/img/Icons/ts.png",
  json: "static/img/Icons/code.png",
  mp4: "static/img/Icons/video.png",
  mkv: "static/img/Icons/video.png",
  avi: "static/img/Icons/video.png",
  wmv: "static/img/Icons/video.png",
  mov: "static/img/Icons/video.png",
};

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().layout.caNhan.vaoHoc,
      pageCount: 0 as number | any,
      icons: fileIcons,
      model: 0,
      landing: false,
      khoaHoc: {} as KhoaHocDTO,
      monHoc: {} as MonHocDTO,
      lstChiTietMonHoc: [] as ChiTietMonHocDTO[],
      lstLamBaiTap: [] as LamBaiTapDTO[],
      searchParamsLamBaiTapHocVien: {
        itemsPerPage: 10,
        chiTietMonHocId: 0,
        tinhTrang: 0,
        laBatBuoc: 0,
      } as GetLamBaiTapHocVienParams,
      loading: false,
      dangKyHocId: parseInt(this.$route.params.dangKyHocId),
      monHocId: parseInt(this.$route.params.monHocId),
      loadingVideo: false,
      HOST: process.env.VUE_APP_ROOT_API,
      totalItems: 0 as number | undefined,
      dangKyHoc: {} as DangKyHocDTO,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: this.language.khoaHocCuaToi,
          disabled: false,
          href: "#/hocvien/khoahoc",
          exact: true,
        },
        {
          text: this.khoaHoc.tenKhoa,
          disabled: false,
          href: `#/hocvien/khoahoc/${this.dangKyHocId}`,
          exact: true,
        },
        {
          text: this.monHoc.tenMon,
          disabled: true,
          href: `#/`,
          exact: true,
        },
      ];
    },
    isHaveTaiLieu(): any {
      return this.lstChiTietMonHoc.some(
        (x) => x.hocLieuChiTietMon && x.hocLieuChiTietMon.length > 0
      );
    },
    laHocVienChinhThuc(): any {
      return this.dangKyHoc.laChinhThuc ? true : false;
    },
    changeFilters(): any {
      return `${this.searchParamsLamBaiTapHocVien.tinhTrang}
             |${this.searchParamsLamBaiTapHocVien.laBatBuoc}
             |${this.searchParamsLamBaiTapHocVien.chiTietMonHocId}`;
    },
  },
  watch: {
    changeFilters: function (newVal) {
      this.searchParamsLamBaiTapHocVien.page = 1;
      this.$vuetify.goTo("#danhSachLamBaiTap", {
        duration: 500,
        easing: "easeInOutCubic",
      });
    },
  },
  created() {
    this.landing = true;
    this.getDanhSachChiTietMon(this.monHocId);
    this.getKhoaHoc(this.dangKyHocId);
    this.getDangKyHoc(this.dangKyHocId);
    this.getMonHoc(this.monHocId);
    this.getDanhSachLamBaiTapHocVien(this.searchParamsLamBaiTapHocVien);
  },
  methods: {
    getDangKyHoc(dangKyHocId: number) {
      DangKyHocApi.getDangKyHocById(dangKyHocId)
        .then((res) => {
          this.dangKyHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai);
        });
    },
    getKhoaHoc(Id: number) {
      KhoaHocApi.getKhoaHocHocVien(Id)
        .then((res) => {
          this.khoaHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai2);
        });
    },
    getMonHoc(monHocId: number) {
      MonHocApi.getMonHocById(monHocId)
        .then((res) => {
          this.monHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai3);
        });
    },
    getDanhSachChiTietMon(id: number) {
      ChiTietMonHocApi.getChiTietMonHocVien(this.dangKyHocId, id)
        .then((res) => {
          this.lstChiTietMonHoc = res;
        })
        .catch((err) => {
          this.$snotify.error(this.language.layThatBai4);
        });
    },
    getDanhSachLamBaiTapHocVien(
      searchParamsLamBaiTapHocVien: GetLamBaiTapHocVienParams
    ) {
      this.loading = true;
      LamBaiTapApi.getLamBaiTapHocVien(
        this.dangKyHocId,
        this.monHocId,
        searchParamsLamBaiTapHocVien
      )
        .then((res) => {
          this.lstLamBaiTap = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.layThatBai3);
        });
    },
    playVideo(chiTietMonHocId: number, videoId: number) {
      if (videoId) {
        this.loadingVideo = true;
        VideoPlayerApi.playVideo(chiTietMonHocId, videoId)
          .then((res) => {
            if (res.videos && res.videos.length > 0) {
              //(this.$refs.modalXemVideo as any).show(res.videos[0].key);
              window.open(res.videos[0].key, "_blank");
            } else {
              window.location.href = `hvitvideoplayer:${res.guid}`;
            }
            this.loadingVideo = false;
          })
          .catch((res) => {
            this.$snotify.error(this.language.layThatBai6);
            this.loadingVideo = false;
          });
      } else {
        this.$snotify.error(this.language.layThatBai7);
      }
    },
    getTinhTrangBaiTap(lamBaiTap: LamBaiTapDTO) {
      if (lamBaiTap) {
        switch (lamBaiTap.tinhTrang) {
          case 1:
            return {
              text: this.language.tinhTrangLamBaiTap2.hoanThanh,
              color: "#1ba94c",
            };
          case 2:
            return {
              text:
                this.language.tinhTrangLamBaiTap2.sai +
                `(${lamBaiTap.soLanSai})`,
              color: "#E53935",
            };
          case 3:
            return {
              text: this.language.tinhTrangLamBaiTap2.doiReview,
              color: "#F9A825",
            };
          case 4:
            return {
              text: this.language.tinhTrangLamBaiTap2.lamBai,
              color: "#1ba94c",
            };
          default:
            return {
              text: this.language.tinhTrangLamBaiTap2.lamBai,
              color: "#1ba94c",
            };
        }
      }
    },
    getTenMucDo(mucDo: number) {
      switch (mucDo) {
        case 1:
          return this.language.doKho.de;
        case 2:
          return this.language.doKho.trungBinh;
        case 3:
          return this.language.doKho.kho;
        case 4:
          return this.language.doKho.tongHop;
        default:
          return this.language.doKho.koXacDinh;
      }
    },
    getColorMucDo(mucDo: number) {
      switch (mucDo) {
        case 1:
          return "color:#1ba94c;";
        case 2:
          return "color:#F9A825;";
        case 3:
          return "color:#E53935;";
        case 4:
          return "color:#5E35B1;";
        default:
          return "color:#030303;";
      }
    },
    getIconFile(loaiHocLieuId: number) {
      switch (loaiHocLieuId) {
        case 1:
          return this.icons["pptx"];
        case 2:
          return this.icons["docx"];
        case 3:
          return this.icons["xlsx"];
        default:
          return this.icons["other"];
      }
    },
    trimWord(s: string, length: number) {
      return s.length > length ? s.slice(0, length) + "..." : s;
    },
  },
});
</script>
<style>
.page-vao-hoc {
  color: #3c3b37;
}
.page-vao-hoc--label-color {
  color: #73726c;
}
.btn-control-prev,
.btn-control-next {
  box-shadow: 0 3px 10px 0 rgba(0, 0, 0, 0.1) !important;
}
.btn-control-prev:hover {
  transform: translateX(-10px);
}
.btn-control-next:hover {
  transform: translateX(10px);
}
.box-slide .v-slide-group__wrapper .v-slide-group__content {
  align-items: center;
}
.bai-giang__title {
  color: #0e141e;
  font-weight: 500;
  line-height: 18px;
  font-size: 15px;
}
.show-btns {
  color: rgba(255, 255, 255, 1) !important;
}
.bai-giang__image .v-image__image {
  transition: all 0.3s ease-in-out;
}
.bai-giang__image:hover .v-image__image {
  transition: all 0.3s ease-in-out;
  transform: scale(1.2);
}

.bai-giang__image--bg {
  transition: all 0.3s ease-in-out;
}
.bai-giang__image--bg:hover {
  transition: all 0.3s ease-in-out;
  background-color: rgba(0, 0, 0, 0.5) !important;
}
.bai-tap__title {
  font-size: 20px;
  color: #0e141e;
  line-height: 1.2;
}
.card-bai-tap:hover .bai-tap__title {
  color: #1ba94c;
}
.bai-tap__subtitle {
  font-size: 16px;
  padding-top: 6px;
}
.group-label {
  margin-top: 16px;
  color: #979faf;
  text-transform: uppercase;
}
.bai-tap__box-filters {
  position: sticky;
  top: 75px;
}
.hoc-lieu__title {
  font-size: 14px;
  color: #0e141e;
}
.block__title {
  font-size: 18px;
}
</style>
