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
        <template v-if="lstChiTietMonHoc.length !== 0">
          <div class="block__title font-weight-bold mb-3">
            {{ language.baiGiang }}
          </div>
          <v-slide-group class="box-slide mb-4" center-active mandatory>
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
          <div class="block__title font-weight-bold">
            {{ language.taiLieu }}
          </div>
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
          {{ language.baiTap }}
        </div>
        <v-row>
          <v-col cols="12" md="9" class="py-0 pr-md-0">
            <template v-if="lstLamBaiTap.length !== 0">
              <v-data-iterator
                :loading="loading"
                :items="lstLamBaiTap"
                @update:options="getDanhSachLamBaiTapHocVien"
                :options.sync="searchParamsGiamSatLamBaiTap"
                :server-items-length="totalItems"
                :page.sync="searchParamsGiamSatLamBaiTap.page"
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
                      :ripple="false"
                      @click.native="
                        item.tinhTrang !== 1
                          ? baiTapSelected(item.baiTap.id)
                          : ''
                      "
                    >
                      <v-card-text
                        class="px-6 px-md-8 py-5 py-md-7 d-block d-sm-flex align-center flex-wrap"
                      >
                        <template v-if="item.baiTap">
                          <div>
                            <v-checkbox
                              color="#5E9CF1"
                              class="mr-2 my-0 pa-0"
                              hide-details
                              @change.native="baiTapSelected(item.baiTap.id)"
                              :input-value="baiTapClicked(item.baiTap.id)"
                              :disabled="item.tinhTrang === 1"
                            ></v-checkbox>
                          </div>
                          <div
                            :style="`max-width: ${
                              $vuetify.breakpoint.smAndUp ? '55%' : '100%'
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
                              :to="`/giamsat/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/${item.baiTap.id}/lambaitap`"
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
                      v-model="searchParamsGiamSatLamBaiTap.page"
                      class="my-3"
                      :length="pageCount"
                      circle
                      total-visible="10"
                      @input="
                        getDanhSachLamBaiTapHocVien(
                          searchParamsGiamSatLamBaiTap
                        )
                      "
                    ></v-pagination>
                  </div>
                </template>
              </v-data-iterator>
              <!-- <v-card tile class="q-card-shadow">
                <v-data-table
                  :items="lstLamBaiTap"
                  v-model="selected"
                  :headers="tableHeader"
                  @update:options="getDanhSachLamBaiTapHocVien"
                  :options.sync="searchParamsGiamSatLamBaiTap"
                  :server-items-length="totalItems"
                  :loading="loading"
                  :page.sync="searchParamsGiamSatLamBaiTap.page"
                  hide-default-footer
                  @page-count="pageCount = $event"
                  show-select
                  item-key="baiTap.id"
                  class="q-datatable"
                >
                  <template v-slot:item.tenMon="{ item }"
                    >{{ item.baiTap.chiTietMonHoc.monHoc.tenMon }} -
                    {{ item.baiTap.chiTietMonHoc.soThuTuHoc }}</template
                  >
                  <template v-slot:item.kyHieuBaiTap="{ item }">
                    <router-link
                      :to="`/giamsat/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/${item.baiTap.id}/lambaitap`"
                      >{{ item.baiTap.kyHieuBaiTap }}</router-link
                    >
                  </template>
                  <template v-slot:item.laBatBuoc="{ item }">{{
                    item.baiTap.laBatBuoc ? "Có" : "Không"
                  }}</template>
                  <template v-slot:item.tinhTrang="{ item }">
                    <span
                      class="text-center"
                      v-if="item.tinhTrang == 1"
                      style="color: #1ba94c"
                    >
                      <b>Hoàn thành</b>
                    </span>
                    <span
                      class="text-center"
                      v-else-if="item.tinhTrang == 2"
                      style="color: red"
                    >
                      <b>Sai ({{ item.soLanSai }})</b>
                    </span>
                    <span
                      class="text-center"
                      v-else-if="item.tinhTrang == 3"
                      style="color: darkviolet"
                    >
                      <b>Đợi</b>
                    </span>
                    <span
                      class="text-center"
                      v-else-if="item.tinhTrang == 4"
                      style="color: black"
                    >
                      <b>Chưa hoàn thành</b>
                    </span>
                    <span class="text-center" v-else>Không xác định</span>
                  </template>
                  <template v-slot:footer>
                    <div
                      class="table__footer--pagination d-flex justify-center"
                    >
                      <v-pagination
                        v-model="searchParamsGiamSatLamBaiTap.page"
                        class="my-3"
                        :length="pageCount"
                        circle
                        total-visible="10"
                        @input="
                          getDanhSachLamBaiTapHocVien(
                            searchParamsGiamSatLamBaiTap
                          )
                        "
                      ></v-pagination>
                    </div>
                  </template>
                </v-data-table>
              </v-card> -->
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
                {{ language.thaoTac }}
              </div>
              <div class="my-4">
                <v-btn
                  class="mr-3 bg-gradient--lightblue"
                  depressed
                  dark
                  @click="updateDung"
                  :loading="loading"
                  :disabled="loading || selected.length <= 0"
                  >{{ language.dung }}</v-btn
                >
                <v-btn
                  class="bg-gradient--lightgreen"
                  depressed
                  dark
                  @click="passMonHoc"
                  :loading="loading"
                  >Pass</v-btn
                >
                <v-checkbox
                  v-model="selectedAll"
                  color="#5E9CF1"
                  class="mb-0 pa-0"
                  hide-details
                  label="Chọn tất cả"
                  @change="selectAll"
                  :disabled="baiTapAllDone"
                ></v-checkbox>
              </div>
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
                v-model="searchParamsGiamSatLamBaiTap.laBatBuoc"
                @change="
                  getDanhSachLamBaiTapHocVien(searchParamsGiamSatLamBaiTap)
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
              <div class="group-label">{{ language.tinhTrangLamBai }}</div>
              <v-radio-group
                class="mt-2"
                hide-details
                v-model="searchParamsGiamSatLamBaiTap.tinhTrang"
                @change="
                  getDanhSachLamBaiTapHocVien(searchParamsGiamSatLamBaiTap)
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
                  v-model="searchParamsGiamSatLamBaiTap.chiTietMonHocId"
                  @change="
                    getDanhSachLamBaiTapHocVien(searchParamsGiamSatLamBaiTap)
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
import ChiTietMonHocApi, {
  GetChiTietMonHocParams,
} from "@/apiResources/ChiTietMonHocApi";
import { BaiTapDTO } from "@/models/BaiTapDTO";
import ChiTietMonHoc from "../Commons/ChiTietMonHoc.vue";
import { LamBaiTapDTO } from "@/models/LamBaiTapDTO";
import LamBaiTapApi, {
  GetGiamSatLamBaiTapParams,
} from "@/apiResources/LamBaiTapApi";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import { MonHocDTO } from "../../models/MonHocDTO";
import { HocVienDTO } from "../../models/HocVienDTO";
import KhoaHocApi from "../../apiResources/KhoaHocApi";
import MonHocApi from "../../apiResources/MonHocApi";
import HocVienApi from "../../apiResources/HocVienApi";
import VideoPlayerApi from "../../apiResources/VideoPlayerApi";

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
  components: {
    ChiTietMonHoc,
  },
  data() {
    return {
      language: this.$store.state.language().component.giamSatVaoHoc,
      pageCount: 0 as number | any,
      icons: fileIcons,
      landing: false,
      hocVienId: undefined as any,
      dangKyHocId: undefined as any,
      monHocId: undefined as any,
      hocVien: {} as HocVienDTO,
      khoaHoc: {} as KhoaHocDTO,
      monHoc: {} as MonHocDTO,
      lstChiTietMonHoc: [] as ChiTietMonHocDTO[],
      lstLamBaiTap: [] as LamBaiTapDTO[],
      searchParamsGiamSatLamBaiTap: {
        itemsPerPage: 20,
        chiTietMonHocId: 0,
        tinhTrang: 0,
        laBatBuoc: 0,
      } as GetGiamSatLamBaiTapParams,
      loading: false,
      loadingVideo: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.giamSatVaoHoc.phan,
          value: "tenMon",
          align: "center",
          sortable: false,
        },
        { text: "No", value: "kyHieuBaiTap", align: "center", sortable: false },
        {
          text: this.$store.state.language().component.giamSatVaoHoc.tieuDe,
          value: "baiTap.tieuDe",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.giamSatVaoHoc.batBuocLam,
          value: "laBatBuoc",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.giamSatVaoHoc.tinhTrang,
          value: "tinhTrang",
          align: "center",
          sortable: false,
        },
      ],
      totalItems: 0 as number | undefined,
      selected: [] as any[],
      HOST: process.env.VUE_APP_ROOT_API,
      selectedAll: false,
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
        {
          text: this.monHoc.tenMon,
          disabled: true,
          href: `#/giamsat/hocvien/${this.hocVienId}/khoahoc/${this.dangKyHocId}/monhoc/${this.monHocId}`,
          exact: true,
        },
      ];
    },
    isHaveTaiLieu(): any {
      return this.lstChiTietMonHoc.some(
        (x) => x.hocLieuChiTietMon && x.hocLieuChiTietMon.length > 0
      );
    },
    changeFilters(): any {
      return `${this.searchParamsGiamSatLamBaiTap.tinhTrang}
             |${this.searchParamsGiamSatLamBaiTap.laBatBuoc}
             |${this.searchParamsGiamSatLamBaiTap.chiTietMonHocId}`;
    },
    baiTapAllDone(): any {
      return this.lstLamBaiTap.every((x) => x.tinhTrang === 1);
    },
  },
  watch: {
    changeFilters: function (newVal) {
      this.searchParamsGiamSatLamBaiTap.page = 1;
      this.$vuetify.goTo("#danhSachLamBaiTap", {
        duration: 500,
        easing: "easeInOutCubic",
      });
    },
  },
  created() {
    this.landing = true;
    this.dangKyHocId = this.$route.params.dangKyHocId;
    this.monHocId = this.$route.params.monHocId;
    this.hocVienId = this.$route.params.hocVienId;
    this.getKhoaHoc(this.dangKyHocId);
    this.getMonHoc(this.monHocId);
    this.getHocVien(this.hocVienId);
    this.getDanhSachChiTietMon(this.monHocId);
    this.getDanhSachLamBaiTapHocVien(this.searchParamsGiamSatLamBaiTap);
  },
  methods: {
    getKhoaHoc(id: number) {
      KhoaHocApi.getKhoaHocByDangKyHocId(id)
        .then((res) => {
          this.khoaHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getMonHoc(id: number) {
      MonHocApi.getMonHocById(id)
        .then((res) => {
          this.monHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getHocVien(id: number) {
      HocVienApi.getHocVienById(id)
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
    getDanhSachChiTietMon(id: number) {
      ChiTietMonHocApi.getGiamSatMonHoc(this.hocVienId, this.dangKyHocId, id)
        .then((res) => {
          this.lstChiTietMonHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai4);
        });
    },
    getDanhSachLamBaiTapHocVien(
      searchParamsGiamSatLamBaiTap: GetGiamSatLamBaiTapParams
    ) {
      this.loading = true;
      searchParamsGiamSatLamBaiTap.monHocId = this.monHocId;
      LamBaiTapApi.getGiamSatLamBaiTap(
        this.hocVienId,
        this.dangKyHocId,
        searchParamsGiamSatLamBaiTap
      )
        .then((res) => {
          this.lstLamBaiTap = res.data;
          this.totalItems = res.pagination.totalItems;
          this.landing = false;
          this.loading = false;
        })
        .catch((res) => {
          this.landing = false;
          this.loading = false;
          this.$snotify.error(this.language.thatBai5);
        });
    },
    playVideo(chiTietMonHocId: number, videoId: number) {
      if (videoId) {
        this.loadingVideo = true;
        VideoPlayerApi.playVideo(chiTietMonHocId, videoId)
          .then((res) => {
            if (res.videos && res.videos.length > 0) {
              window.open(res.videos[0].key);
            } else {
              window.location.href = `hvitvideoplayer:${res.guid}`;
            }
            this.loadingVideo = false;
          })
          .catch((res) => {
            this.$snotify.error(this.language.thatBai6);
            this.loadingVideo = false;
          });
      } else {
        this.$snotify.error(this.language.thatBai7);
      }
    },
    baiTapSelected(baiTapId: number) {
      let idx = this.selected.indexOf(baiTapId);
      if (idx !== -1) this.selected.splice(idx, 1);
      else this.selected.push(baiTapId);
    },
    baiTapClicked(baiTapId: number) {
      return this.selected.includes(baiTapId);
    },
    selectAll() {
      if (this.selected.length > 0) this.selected = [];
      else {
        this.selected = this.lstLamBaiTap
          .filter((x) => x.tinhTrang !== 1)
          .map((x) => x.baiTap.id);
      }
    },
    updateDung() {
      this.loading = true;
      LamBaiTapApi.updateDung(
        this.hocVienId,
        this.dangKyHocId,
        this.monHocId,
        this.selected
      )
        .then((res) => {
          this.selected = [];
          this.selectedAll = false;
          this.loading = false;
          this.$snotify.success(this.language.thatBai8);
          this.getDanhSachLamBaiTapHocVien(this.searchParamsGiamSatLamBaiTap);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai9);
          this.loading = false;
        });
    },
    passMonHoc() {
      this.loading = true;
      HocVienApi.passMonHoc(this.hocVienId, this.dangKyHocId, this.monHocId)
        .then((res) => {
          this.loading = false;
          this.$snotify.success(this.language.thatBai10);
          setTimeout(this.back, 2500);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai11);
        });
    },
    getTinhTrangBaiTap(lamBaiTap: LamBaiTapDTO) {
      if (lamBaiTap) {
        switch (lamBaiTap.tinhTrang) {
          case 1:
            return {
              text: this.language.hoanThanh,
              color: "#1ba94c",
            };
          case 2:
            return {
              text: `${this.language.sai2} (${lamBaiTap.soLanSai})`,
              color: "#E53935",
            };
          case 3:
            return {
              text: "Review",
              color: "#50B5FF",
            };
          case 4:
            return {
              text: this.language.chuaLam,
              color: "#1ba94c",
            };
          default:
            return {
              text: this.language.chuaLam,
              color: "#1ba94c",
            };
        }
      }
    },
    getTenMucDo(mucDo: number) {
      switch (mucDo) {
        case 1:
          return this.language.de;
        case 2:
          return this.language.trungBinh;
        case 3:
          return this.language.kho;
        case 4:
          return this.language.tongHop;
        default:
          return this.language.koXacDinh;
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
    back() {
      this.$router.go(-1);
    },
  },
});
</script>
