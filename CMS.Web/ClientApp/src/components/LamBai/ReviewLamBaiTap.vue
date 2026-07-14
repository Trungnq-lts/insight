<template>
  <div>
    <v-row>
      <v-col cols="12" class="pa-0">
        <v-toolbar height="90" class="toolbar-tenbaitap">
          <v-container class="container--wrap">
            <div>
              <v-breadcrumbs class="px-0 py-0 item-bread" :items="breadcrumbs">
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
            <v-toolbar-title class="mt-1 toolbar__title--tenbaitap"
              >{{ baiTap.kyHieuBaiTap }}: {{ baiTap.tieuDe }}</v-toolbar-title
            >
          </v-container>
        </v-toolbar>
      </v-col>
    </v-row>
    <v-container class="mt-2 container--wrap">
      <v-row>
        <v-col cols="12" md="8" class="px-0 px-md-3 pt-1 pb-0 pr-md-1">
          <v-tabs v-model="tab1" background-color="#F0F2F5" class="box-tab">
            <v-tab style="width: 120px" href="#tab-debai">
              <span class="tab__title">{{language.deBai}}</span>
            </v-tab>
            <v-divider class="mx-2 grey lighten-1" inset vertical></v-divider>
            <v-tabs-slider color="white"></v-tabs-slider>
            <v-tab-item style="background: none" value="tab-debai">
              <v-card tile flat class="mb-6 tab__card">
                <v-card-text class="px-6 pt-5 pb-0 box-debai">
                  <div class="header-debai mt-1">{{language.deBai}}</div>
                  <div class="noidung-debai" v-html="baiTap.deBai"></div>
                </v-card-text>
                <v-card-text class="px-6 pt-0 pb-5 mt-n1" v-if="baiTap.deThiId">
                  <router-link
                    :to="`/test-online/${baiTap.deThiId}`"
                    style="text-decoration: none"
                  >
                    <span style="font-size: 16px"
                      >{{language.clickDeChuyenDenBaiTap}}</span
                    >
                  </router-link>
                </v-card-text>
                <v-card-text class="px-6 pt-0 box-debai" v-else>
                  <div class="d-flex">
                    <div class="header-debai mt-1">{{language.goiY}}</div>
                    <div class="mt-1">
                      <a @click="showGoiYLam = !showGoiYLam">
                        <v-icon v-if="!showGoiYLam">mdi-chevron-down</v-icon>
                        <v-icon v-else>mdi-chevron-up</v-icon>
                      </a>
                    </div>
                  </div>
                  <template v-if="showGoiYLam">
                    <div v-for="(goiY, i) in baiTap.tepYeuCau" :key="i">
                      <div class="subheader-debai">
                        {{ language.goiYChoFile }} {{ goiY.tenTep ? goiY.tenTep : "" }}
                      </div>
                      <div
                        class="noidung-debai"
                        v-if="goiY.goiYLam"
                        v-html="goiY.goiYLam"
                      ></div>
                      <div v-else class="noidung-debai">
                        {{ language.chuaCoGoiYChoFileNay }}
                      </div>
                    </div>
                  </template>
                </v-card-text>
              </v-card>
            </v-tab-item>
            <v-tab style="width: 140px" href="#tab-rating">
              <span class="tab__title">{{ language.danhGia }}</span>
            </v-tab>
            <v-divider class="mx-2 grey lighten-1" inset vertical></v-divider>
            <v-tabs-slider color="white"></v-tabs-slider>
            <v-tab-item style="background: none" value="tab-rating">
              <v-card tile flat class="tab__card mb-6">
                <v-card-text class="px-5 pb-0 box-debai">
                  <div class="header-debai mt-1">{{ language.danhGiaCuaHocVien }}</div>
                  <v-card flat outlined class="px-4 pb-2 pt-6 mb-1">
                    <div class="d-flex align-baseline box-diemTrungBinh">
                      <span class="diemTrungBinh mr-1 ml-1">{{
                        baiTap.diemDanhGiaTrungBinh
                          ? baiTap.diemDanhGiaTrungBinh
                          : 0
                      }}</span>
                      <span style="font-size: 18px">/ 5</span>
                      <span style="font-size: 15px" class="ml-1"
                        >({{
                          dsDanhGiaBaiTap ? dsDanhGiaBaiTap.length : "0"
                        }}
                        nhận xét)</span
                      >
                    </div>
                    <v-rating
                      readonly
                      :value="
                        baiTap.diemDanhGiaTrungBinh
                          ? baiTap.diemDanhGiaTrungBinh
                          : 0
                      "
                      half-increments
                      background-color="#FC8712"
                      dense
                      color="#FC8712"
                      size="28"
                      class="mb-1"
                    ></v-rating>
                  </v-card>
                </v-card-text>
                <v-card-text
                  class="px-2 pt-0"
                  v-if="dsDanhGiaBaiTap && dsDanhGiaBaiTap.length !== 0"
                >
                  <div v-for="(rate, iRate) in dsDanhGiaBaiTap" :key="iRate">
                    <div class="box-rating d-flex px-4 py-3">
                      <template>
                        <div class="mr-0 avaBinhLuan">
                          <v-avatar size="48">
                            <v-img
                              :src="
                                rate.hocVien.linkAnhCaNhan
                                  ? HOST +
                                    '/api/fileupload/download/' +
                                    rate.hocVien.linkAnhCaNhan
                                  : '/static/img/default-avatar.png'
                              "
                            ></v-img>
                          </v-avatar>
                        </div>
                        <div>
                          <div class="box-content">
                            <div class="ten-rating">
                              {{ rate.hocVien ? rate.hocVien.hoTen : "" }}
                            </div>
                            <div class="mb-4 time-rating">
                              {{ formatTime(rate.thoiGianDanhGia) }}
                            </div>
                            <div class="title-rating mb-1">
                              {{ rate.tieuDe ? rate.tieuDe : "" }}
                            </div>
                            <v-rating
                              readonly
                              :value="rate.diemDanhGia ? rate.diemDanhGia : 0"
                              half-increments
                              background-color="#FC8712"
                              dense
                              color="#FC8712"
                              size="20"
                              class="mb-1"
                            ></v-rating>
                            <pre class="content-rating">{{
                              rate.noiDung ? rate.noiDung : ""
                            }}</pre>
                          </div>
                        </div>
                      </template>
                    </div>
                    <v-divider
                      class="grey lighten-2 mr-3"
                      style="margin-left: 75px"
                    ></v-divider>
                  </div>
                </v-card-text>
                <v-card-text v-else class="px-5 pt-3 pb-5">
                  <div style="font-size: 16px; color: #030303">
                   {{ language.chuaCoDanhGiaChoBaiNay }}
                  </div>
                </v-card-text>
              </v-card>
            </v-tab-item>
            <v-tab style="width: 150px" href="#tab-guide">
              <span class="tab__title">{{ language.huongDan }}</span>
            </v-tab>
            <v-tabs-slider color="white"></v-tabs-slider>
            <v-tab-item style="background: none" value="tab-guide">
              <v-card tile flat class="tab__card mb-6">
                <v-card-text class="px-5 pb-0 box-debai">
                  <div class="header-debai mt-1">{{ language.huongDanLam }}</div>
                </v-card-text>
                <v-card-text class="pa-0" v-if="baiTap.linkVideoHuongDanLam">
                  <div>
                    <iframe
                      allowfullscreen
                      :src="baiTap.linkVideoHuongDanLam"
                      style="width: 100%; height: 450px; border: none"
                    ></iframe>
                  </div>
                </v-card-text>
                <v-card-text
                  v-else
                  class="px-5 pt-0 pb-4"
                  style="height: 120px"
                >
                  <div style="font-size: 16px; color: #030303">
                   {{ language.chuaCoVideoHuongDanChoBaiNay }}
                  </div>
                </v-card-text>
              </v-card>
            </v-tab-item>
          </v-tabs>
        </v-col>
        <v-col cols="12" md="4" class="px-0 px-md-3 py-1 pl-md-0">
          <!-- <v-sheet v-if="loadingGetBaiTap">
            <v-skeleton-loader class="mx-auto" type="card"></v-skeleton-loader>
          </v-sheet>-->
          <v-card flat style="background: none" class="mt-md-8">
            <v-card-text class="pr-md-0 pl-md-5">
              <div class="d-flex mb-2">
                <span class="content-right">{{ language.tacGia }}</span>
                <v-spacer></v-spacer>
                <b style="font-size: 16px">{{ language.trungTam }}</b>
              </div>
              <div class="d-flex mb-5">
                <span class="content-right">{{ language.mucDo }}</span>
                <v-spacer></v-spacer>
                <span
                  class="content-right"
                  :style="getColorMucDo(baiTap.mucDo)"
                  >{{ getTenMucDo(baiTap.mucDo) }}</span
                >
              </div>
              <div class="mb-2">
                <div class="title-contentRight">{{ language.danhGiaCuaHocVien }}</div>
                <div class="d-flex align-baseline box-diemTrungBinh mt-3">
                  <span class="diemTrungBinh mr-1">{{
                    baiTap.diemDanhGiaTrungBinh
                      ? baiTap.diemDanhGiaTrungBinh
                      : 0
                  }}</span>
                  <span style="font-size: 18px">/ 5</span>
                  <span style="font-size: 15px" class="ml-1"
                    >({{ dsDanhGiaBaiTap ? dsDanhGiaBaiTap.length : "0" }} nhận
                    xét)</span
                  >
                </div>
                <div class="mb-1">
                  <v-rating
                    readonly
                    :value="
                      baiTap.diemDanhGiaTrungBinh
                        ? baiTap.diemDanhGiaTrungBinh
                        : 0
                    "
                    half-increments
                    background-color="#FC8712"
                    color="#FC8712"
                    dense
                    size="28"
                    class="mb-3 ml-n1"
                  ></v-rating>
                </div>
              </div>
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>
      <v-row>
        <v-col cols="12" class="py-0">
          <v-card tile flat class="tab__card">
            <v-tabs v-model="tab">
              <v-tab
                v-for="item in baiTap.tepYeuCau"
                @click="onTepYeuCauChanged(item.id)"
                :key="item.id"
              >
                <v-icon
                  v-if="getTrangThaiTepYeuCau(item.id) == TrangThaiTepLam.NHAP"
                  small
                  class="mr-1"
                  color="red"
                  >save</v-icon
                >
                <v-icon
                  v-if="
                    getTrangThaiTepYeuCau(item.id) == TrangThaiTepLam.DOI_REVIEW
                  "
                  small
                  class="mr-1"
                  color="warning"
                  >hourglass_empty</v-icon
                >
                <v-icon
                  v-if="
                    getTrangThaiTepYeuCau(item.id) == TrangThaiTepLam.REVIEW_SAI
                  "
                  small
                  class="mr-1"
                  color="error"
                  >cancel</v-icon
                >
                <v-icon
                  v-if="
                    getTrangThaiTepYeuCau(item.id) ==
                    TrangThaiTepLam.REVIEW_DUNG
                  "
                  small
                  class="mr-1"
                  color="success"
                  >check_circle</v-icon
                >
                {{ item.tenTep }}
              </v-tab>
              <v-tabs-slider color="white"></v-tabs-slider>
            </v-tabs>
            <v-tabs-items v-model="tab">
              <v-tab-item
                v-for="(item, index) in baiTap.tepYeuCau"
                :key="index"
              >
                <v-row>
                  <v-col cols="12" md="6" class="py-0 pr-md-0">
                    <v-card-title class="px-4 pt-0 pb-1 tab__card--title"
                      >{{ language.baiLam }}</v-card-title
                    >
                    <v-divider class="grey lighten-2"></v-divider>
                    <editor
                      :read-only="baiLamHienTai.isActive"
                      v-model="baiLamHienTai.baiLam"
                      @init="editorInit"
                      :lang="item.ngonNgu"
                      :snippet="item.ngonNgu"
                      theme="chrome"
                      style="
                        width: 100%;
                        height: 390px;
                        font-size: 15px;
                        border-bottom: 1px solid #e0e0e0;
                        z-index: 0;
                      "
                    ></editor>
                  </v-col>
                  <v-col cols="12" md="6" class="py-0 pl-md-0">
                    <v-card-title class="px-4 pt-0 pb-1 tab__card--title"
                      >{{ language.baiGiaiMau }}</v-card-title
                    >
                    <v-divider class="grey lighten-2"></v-divider>
                    <editor
                      :read-only="baiLamHienTai.isActive"
                      v-model="item.baiGiaiMau"
                      @init="editorInit"
                      :lang="item.ngonNgu"
                      :snippet="item.ngonNgu"
                      theme="chrome"
                      style="
                        width: 100%;
                        height: 390px;
                        font-size: 15px;
                        border-bottom: 1px solid #e0e0e0;
                        z-index: 0;
                      "
                    ></editor>
                  </v-col>
                </v-row>
                <v-row class="pa-4 pb-md-2">
                  <v-col cols="12" md="6" class="py-0">
                    <v-row>
                      <v-col
                        cols="12"
                        class="pt-0"
                        v-if="listFile && listFile.length > 0"
                      >
                        <v-card-title
                          class="pa-0 tab--upload d-flex align-center"
                        >
                        {{ language.tepDinhKem }}
                        </v-card-title>
                        <v-fade-transition group>
                          <template v-if="!loading">
                            <perfect-scrollbar
                              class="files--scroll"
                              key="files--scroll"
                            >
                              <v-list
                                two-line
                                nav
                                color="transparent"
                                class="pa-0"
                              >
                                <v-list-item
                                  v-for="(file, index) in listFile"
                                  :key="index"
                                  class="mb-0"
                                >
                                  <v-list-item-avatar
                                    rounded="lg"
                                    class="my-3"
                                    size="48"
                                  >
                                    <v-img
                                      class="grey lighten-2"
                                      :src="`${apiUri}api/media/download/${file.id}/${file.name}`"
                                      v-if="
                                        !file.preview &&
                                        file.extension &&
                                        isImage(file.extension.toLowerCase())
                                      "
                                    >
                                    </v-img>
                                    <v-img
                                      :src="
                                        icons[file.extension] ||
                                        'static/img/Icons/file.png'
                                      "
                                      v-else
                                      style="background: transparent"
                                    >
                                    </v-img>
                                  </v-list-item-avatar>
                                  <v-list-item-content>
                                    <v-list-item-title
                                      style="color: #292929"
                                      class="text-truncate"
                                      :title="
                                        file.version > 1
                                          ? file.name + ` (${file.version})`
                                          : file.name
                                      "
                                      >{{
                                        file.version > 1
                                          ? file.name + ` (${file.version})`
                                          : file.name
                                      }}</v-list-item-title
                                    >
                                    <v-list-item-subtitle
                                      class="mt-1"
                                      style="color: #868686"
                                      >{{ formatBytes(file.size) }}
                                    </v-list-item-subtitle>
                                  </v-list-item-content>
                                  <v-list-item-action>
                                    <div class="d-flex">
                                      <v-btn
                                        v-if="
                                          isImage(file.extension.toLowerCase())
                                        "
                                        title="Xem"
                                        icon
                                        small
                                        @click="showSlide(file)"
                                      >
                                        <v-icon size="20" color="grey"
                                          >mdi-eye</v-icon
                                        >
                                      </v-btn>
                                      <v-btn
                                        v-if="file.id"
                                        :title="language.taiXuong"
                                        icon
                                        small
                                        :href="`${apiUri}api/media/download/${file.id}/${file.name}`"
                                        target="_blank"
                                      >
                                        <v-icon size="20" color="grey"
                                          >mdi-download</v-icon
                                        >
                                      </v-btn>
                                    </div>
                                  </v-list-item-action>
                                </v-list-item>
                              </v-list>
                            </perfect-scrollbar>
                          </template>
                          <template v-else>
                            <div
                              class="tab__skeleton--upload"
                              key="tab__skeleton--upload"
                            >
                              <v-skeleton-loader
                                v-for="(file, index) in listFile"
                                :key="index"
                                type="list-item-avatar-two-line"
                              ></v-skeleton-loader>
                            </div>
                          </template>
                        </v-fade-transition>
                      </v-col>
                      <v-col cols="12" class="d-flex align-center pt-1">
                        <v-menu
                          min-width="64"
                          offset-x
                          rounded="lg"
                          top
                          right
                          v-if="danhSachPhienBanBaiLam.length > 1"
                        >
                          <template v-slot:activator="{ on, attrs }">
                            <div
                              class="d-flex align-center"
                              style="color: #738f93; font-weight: 500"
                            >
                            {{ language.phienBan }}
                              <v-chip
                                class="bg-gradient--lightblue pl-3 pr-1 ml-2 mr-1 code__btn"
                                dark
                                label
                                v-bind="attrs"
                                v-on="on"
                              >
                                <b style="font-size: 14px">{{
                                  currentVersionSelected
                                }}</b>
                                <v-icon>mdi-menu-down</v-icon>
                              </v-chip>
                            </div>
                          </template>
                          <v-list nav>
                            <v-list-item
                              v-for="(baiLam, index) in danhSachPhienBanBaiLam"
                              :key="index"
                              @click="onPhienBanBaiLamChanged(index)"
                              class="mb-0"
                            >
                              <v-list-item-title class="text-center">{{
                                index + 1
                              }}</v-list-item-title>
                            </v-list-item>
                          </v-list>
                        </v-menu>
                        <v-tooltip top v-if="baiLamHienTai.trangThaiTepLamId">
                          <template v-slot:activator="{ on, attrs }">
                            <v-chip
                              label
                              v-bind="attrs"
                              v-on="on"
                              class="px-2 mx-1 code__btn"
                              :color="
                                getClassCssTrangThaiTepLam(
                                  baiLamHienTai.trangThaiTepLamId
                                )
                              "
                            >
                              <v-icon size="20">{{
                                getIconTrangThaiTepLam(
                                  baiLamHienTai.trangThaiTepLamId
                                )
                              }}</v-icon>
                            </v-chip>
                          </template>
                          <span>
                         {{ language.trangThai }}
                            {{
                              getTenTrangThaiTepLam(
                                baiLamHienTai.trangThaiTepLamId
                              )
                            }}</span
                          >
                        </v-tooltip>
                        <v-tooltip top v-if="baiLamHienTai.thoiGianCapNhat">
                          <template v-slot:activator="{ on, attrs }">
                            <v-chip
                              label
                              v-bind="attrs"
                              v-on="on"
                              class="px-2 mx-1 code__btn"
                            >
                              <v-icon size="20"
                                >mdi-account-clock-outline</v-icon
                              >
                            </v-chip>
                          </template>
                          <span>
                        {{ language.tgLamBai }}
                            {{
                              baiLamHienTai.thoiGianCapNhat
                                ? $moment(
                                    baiLamHienTai.thoiGianCapNhat
                                  ).fromNow()
                                : ""
                            }}</span
                          >
                        </v-tooltip>
                      </v-col>
                      <v-col
                        cols="12"
                        class="pt-2 pb-0"
                        v-if="baiLamHienTai.nhanXet"
                      >
                        <v-card-title class="pa-0 tab__card--title d-flex"
                          ><div
                            :style="`color: ${
                              getKetQuaBaiLam(baiLamHienTai.trangThaiTepLamId)
                                .color
                            }`"
                          >
                            {{
                              getKetQuaBaiLam(baiLamHienTai.trangThaiTepLamId)
                                .name
                            }}
                          </div>
                          <v-spacer></v-spacer>
                          <div
                            style="
                              font-size: 16px;
                              color: #868686;
                              font-weight: normal;
                            "
                          >
                            {{
                              baiLamHienTai.thoiGianNhanXet
                                ? $moment(
                                    baiLamHienTai.thoiGianNhanXet
                                  ).fromNow()
                                : ""
                            }}
                          </div></v-card-title
                        >
                        <v-card-text
                          class="px-0 pt-0 pb-3"
                          v-html="baiLamHienTai.nhanXet"
                          style="
                            word-break: break-word;
                            color: #738f93;
                            font-size: 16px;
                          "
                        >
                        </v-card-text>
                      </v-col>
                    </v-row>
                  </v-col>
                  <v-col cols="12" md="6" class="py-0">
                    <v-row>
                      <v-col cols="12" class="pb-0 pt-0">
                        <v-textarea
                          placeholder="Viết nhận xét"
                          v-model="review.nhanXet"
                          rows="3"
                          :error-messages="
                            errors.collect(language.nhanXet, 'frmAddEdit')
                          "
                          v-validate="'required'"
                          data-vv-scope="frmAddEdit"
                          :data-vv-name="language.nhanXet"
                          auto-grow
                          solo
                          flat
                        ></v-textarea>
                      </v-col>
                      <v-col cols="12" class="py-0 mt-n6 d-flex">
                        <v-radio-group
                          v-model="review.ketQua"
                          row
                          hide-details
                          :error-messages="
                            errors.collect(language.ketQua, 'frmAddEdit')
                          "
                          v-validate="'required'"
                          data-vv-scope="frmAddEdit"
                          :data-vv-name="language.ketQua"
                        >
                          <v-radio :label="language.dung" :value="true"></v-radio>
                          <v-radio :label="language.sai" :value="false"></v-radio>
                        </v-radio-group>
                        <v-spacer></v-spacer>
                        <v-btn
                          class="bg-gradient--lightblue mt-4"
                          :loading="loading"
                          dark
                          depressed
                          @click="submit"
                          :disabled="
                            !baiLamHienTai.isActive ||
                            baiLamHienTai.trangThaiTepLamId ===
                              TrangThaiTepLam.NHAP
                          "
                          >{{ language.luu }}</v-btn
                        >
                      </v-col>
                    </v-row>
                  </v-col>
                </v-row>
              </v-tab-item>
            </v-tabs-items>
          </v-card>
        </v-col>
      </v-row>
    </v-container>
    <modal-show-image ref="modalShowImage"></modal-show-image>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import LamBaiTapApi from "../../apiResources/LamBaiTapApi";
import { LamBaiTapDTO } from "../../models/LamBaiTapDTO";
import { HocVienLamBaiTapDTO } from "../../models/HocVienLamBaiTapDTO";
import { ChiTietTepLamDTO } from "../../models/ChiTietTepLamDTO";
import { TrangThaiTepLam } from "../../models/TrangThaiTepLam";
import { ReviewBaiLamDTO } from "../../models/ReviewBaiLamDTO";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import { MonHocDTO } from "../../models/MonHocDTO";
import MonHocApi from "../../apiResources/MonHocApi";
import KhoaHocApi from "../../apiResources/KhoaHocApi";
import { HocVienDTO } from "../../models/HocVienDTO";
import HocVienApi from "../../apiResources/HocVienApi";
import DanhGiaBaiTapApi from "../../apiResources/DanhGiaBaiTapApi";
import { DanhGiaBaiTapDTO } from "../../models/DanhGiaBaiTapDTO";
import Upload from "../Media/Upload.vue";
import MediaApi from "@/apiResources/Media/MediaApi";
import { formatBytes } from "../Media/util";
import ModalShowImage from "./ModalShowImage.vue";
import { MediaFileDTO } from "@/models/Media/MediaFileDTO";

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
    editor: require("vue2-ace-editor"),
    Upload,
    ModalShowImage,
  },
  props: {
    // file icons set
    icons: { type: Object, default: () => fileIcons },
  },
  data() {
    return {
      language: this.$store.state.language().component.reviewLamBaiTap,
      showGoiYLam: false,
      menu: [],
      baiTapId: undefined as any,
      dangKyHocId: undefined as any,
      monHocId: undefined as any,
      hocVienId: undefined as any,
      khoaHoc: {} as KhoaHocDTO,
      monHoc: {} as MonHocDTO,
      hocVien: {} as HocVienDTO,
      baiTap: {} as HocVienLamBaiTapDTO,
      baiLam: {} as LamBaiTapDTO,
      tab: undefined as any,
      danhSachBaiLam: [] as ChiTietTepLamDTO[],
      baiLamHienTai: {} as ChiTietTepLamDTO,
      danhSachPhienBanBaiLam: [] as ChiTietTepLamDTO[],
      TrangThaiTepLam: TrangThaiTepLam,
      loading: false,
      loadingGetBaiTap: false,
      review: {} as ReviewBaiLamDTO,
      HOST: process.env.VUE_APP_ROOT_API,
      dsDanhGiaBaiTap: [] as DanhGiaBaiTapDTO[],
      tab1: null as any,
      listFile: [] as any[],
      apiUri: process.env.VUE_APP_ROOT_API,
      currentVersionSelected: 1,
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
          text: this.monHoc ? this.monHoc.tenMon : "",
          disabled: false,
          href: `#/giamsat/hocvien/${this.hocVienId}/khoahoc/${this.dangKyHocId}/monhoc/${this.monHocId}`,
          exact: true,
        },
        {
          text: this.baiTap ? this.baiTap.kyHieuBaiTap : "",
          disabled: true,
          href: `#/giamsat/hocvien/${this.hocVienId}/khoahoc/${this.dangKyHocId}/monhoc/${this.monHocId}/baitap/${this.baiTapId}/lambaitap`,
          exact: true,
        },
      ];
    },
  },
  watch: {
    "baiLamHienTai.mediaFileBaiLams": function (newVal) {
      this.listFile = this.baiLamHienTai.mediaFileBaiLams
        ? this.baiLamHienTai.mediaFileBaiLams.map((x) => x.mediaFile)
        : [];
    },
  },
  mounted() {
    this.baiTapId = this.$route.params.baiTapId;
    this.dangKyHocId = this.$route.params.dangKyHocId;
    this.monHocId = this.$route.params.monHocId;
    this.hocVienId = this.$route.params.hocVienId;
    this.getChiTietBaiTap(this.hocVienId, this.dangKyHocId, this.baiTapId);
    this.getKhoaHoc(this.dangKyHocId);
    this.getMonHoc(this.monHocId);
    this.getHocVien(this.hocVienId);
    this.getDanhGiaBaiTap(this.baiTapId);
  },
  methods: {
    formatTime(date: Date) {
      return this.$moment(date).format(this.language.thangLuc);
    },
    editorInit() {
      require("brace/ext/language_tools"); //language extension prerequsite...
      //languages
      require("brace/mode/html");
      require("brace/mode/javascript");
      require("brace/mode/java");
      require("brace/mode/less");
      require("brace/mode/csharp");
      require("brace/mode/c_cpp");
      require("brace/mode/css");
      require("brace/mode/django");
      require("brace/mode/jsp");
      require("brace/mode/json");
      require("brace/mode/mysql");
      require("brace/mode/php");
      require("brace/mode/python");
      require("brace/mode/razor");
      require("brace/mode/sql");
      require("brace/mode/sqlserver");
      require("brace/mode/typescript");
      // snippets
      require("brace/snippets/html");
      require("brace/snippets/javascript");
      require("brace/snippets/java");
      require("brace/snippets/less");
      require("brace/snippets/csharp");
      require("brace/snippets/c_cpp");
      require("brace/snippets/css");
      require("brace/snippets/django");
      require("brace/snippets/jsp");
      require("brace/snippets/json");
      require("brace/snippets/mysql");
      require("brace/snippets/php");
      require("brace/snippets/python");
      require("brace/snippets/razor");
      require("brace/snippets/sql");
      require("brace/snippets/sqlserver");
      require("brace/snippets/typescript");
      // theme
      require("brace/theme/chrome");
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
    getDanhSachPhienBanBaiLam(tepYeuCauId: number) {
      let danhSachPhienBan = [] as ChiTietTepLamDTO[];
      this.danhSachBaiLam.forEach((x) => {
        if (x.tepYeuCauId === tepYeuCauId) {
          danhSachPhienBan.push(x);
          if (x.isActive) {
            this.baiLamHienTai = x;
            this.currentVersionSelected = danhSachPhienBan.length;
          }
        }
      });
      if (danhSachPhienBan.length === 0) {
        let baiLamMoi = {
          baiLam: "",
          tepYeuCauId: tepYeuCauId,
          isActive: true,
          trangThaiTepLamId: TrangThaiTepLam.NHAP,
          mediaFileBaiLams: [] as any,
        } as ChiTietTepLamDTO;
        this.baiLamHienTai = baiLamMoi;
        danhSachPhienBan.push(baiLamMoi);
      }
      return danhSachPhienBan;
    },
    getTrangThaiTepYeuCau(tepYeuCauId: number) {
      let res = this.danhSachBaiLam.find(
        (x) => x.tepYeuCauId === tepYeuCauId && x.isActive
      );
      if (res) return res.trangThaiTepLamId;
      return TrangThaiTepLam.NHAP;
    },
    getChiTietBaiTap(
      hocVienId: number,
      dangKyHocId: number,
      baiTapId: number,
      loading: boolean = true
    ) {
      this.loadingGetBaiTap = loading;
      LamBaiTapApi.getChiTietBaiTapHocVien(hocVienId, dangKyHocId, baiTapId)
        .then((res) => {
          this.baiTap = res;
          this.getChiTietBaiLam(
            this.hocVienId,
            this.dangKyHocId,
            this.baiTapId
          );
          this.loadingGetBaiTap = false;
        })
        .catch((res) => {
          this.loadingGetBaiTap = false;
          this.$snotify.error(this.language.thatBai4);
        });
    },
    getChiTietBaiLam(hocVienId: number, dangKyHocId: number, baiTapId: number) {
      this.loading = true;
      LamBaiTapApi.getChiTietBaiLamHocVien(hocVienId, dangKyHocId, baiTapId)
        .then((res) => {
          this.danhSachBaiLam = [];
          if (res && res !== null) {
            this.danhSachBaiLam.push(...res.chiTietTepLam);
          } else {
            if (this.baiTap.tepYeuCau) {
              this.baiTap.tepYeuCau.forEach((x, index) => {
                let baiLamMoi = {
                  baiLam: "",
                  tepYeuCauId: x.id,
                  isActive: true,
                  trangThaiTepLamId: TrangThaiTepLam.NHAP,
                  mediaFileBaiLams: [] as any,
                } as ChiTietTepLamDTO;
                if (index === 0) this.baiLamHienTai = baiLamMoi;
                this.danhSachBaiLam.push(baiLamMoi);
              });
            }
          }
          if (this.baiTap.tepYeuCau && this.baiTap.tepYeuCau.length > 0)
            this.onTepYeuCauChanged(this.baiTap.tepYeuCau[this.tab].id);
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai5);
        });
    },
    onTepYeuCauChanged(tepYeuCauId: number) {
      this.danhSachPhienBanBaiLam = this.getDanhSachPhienBanBaiLam(tepYeuCauId);
    },
    onPhienBanBaiLamChanged(index: number) {
      this.baiLamHienTai = this.danhSachPhienBanBaiLam[index];
      this.currentVersionSelected = index + 1;
    },
    submit() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          this.review.chiTietTepLamId = this.baiLamHienTai.id;
          LamBaiTapApi.reviewBaiLam(
            this.dangKyHocId,
            this.baiTapId,
            this.baiLamHienTai.tepYeuCauId,
            this.review
          )
            .then((res) => {
              this.baiLamHienTai.trangThaiTepLamId =
                this.review.ketQua === true
                  ? TrangThaiTepLam.REVIEW_DUNG
                  : TrangThaiTepLam.REVIEW_SAI;
              this.baiLamHienTai.nhanXet = this.review.nhanXet;
              this.baiLamHienTai.thoiGianCapNhat = this.$moment();
              this.$snotify.success(this.language.luuThanhCong);
              this.getChiTietBaiLam(
                this.hocVienId,
                this.dangKyHocId,
                this.baiTapId
              );
              this.review.nhanXet = "";
              this.review.ketQua = null as any;
            })
            .catch((res) => {
              this.$snotify.error(this.language.luuThatBai);
              this.loading = false;
            });
        }
      });
    },
    getKetQuaBaiLam(trangThai: TrangThaiTepLam) {
      if (trangThai === TrangThaiTepLam.REVIEW_SAI)
        return {
          name: this.language.sai,
          color: "#FF5252",
        };
      else if (trangThai === TrangThaiTepLam.REVIEW_DUNG)
        return {
          name: this.language.dung,
          color: "#5AB55E",
        };
      else
        return {
          name: this.language.nhanXet,
          color: "",
        };
    },
    getTenTrangThaiTepLam(trangThai: TrangThaiTepLam) {
      switch (trangThai) {
        case TrangThaiTepLam.NHAP:
          return this.language.nhap;
        case TrangThaiTepLam.DOI_REVIEW:
          return this.language.doiReview;
        case TrangThaiTepLam.REVIEW_SAI:
          return this.language.sai;
        case TrangThaiTepLam.REVIEW_DUNG:
          return this.language.dung;
      }
    },
    getClassCssTrangThaiTepLam(trangThai: TrangThaiTepLam) {
      switch (trangThai) {
        case TrangThaiTepLam.NHAP:
          return "error";
        case TrangThaiTepLam.DOI_REVIEW:
          return "warning";
        case TrangThaiTepLam.REVIEW_SAI:
          return "error";
        case TrangThaiTepLam.REVIEW_DUNG:
          return "success";
      }
    },
    getIconTrangThaiTepLam(trangThai: TrangThaiTepLam) {
      switch (trangThai) {
        case TrangThaiTepLam.NHAP:
          return "save";
        case TrangThaiTepLam.DOI_REVIEW:
          return "hourglass_empty";
        case TrangThaiTepLam.REVIEW_SAI:
          return "cancel";
        case TrangThaiTepLam.REVIEW_DUNG:
          return "check_circle";
      }
    },
    getDanhGiaBaiTap(baiTapId: number) {
      DanhGiaBaiTapApi.getDanhGiaBaiTap({
        baiTapId: baiTapId,
        itemsPerPage: -1,
      })
        .then((res) => {
          this.dsDanhGiaBaiTap = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai6);
        });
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
          return "color:green;";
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

    // Upload file
    formatBytes,
    isImage(extension: string) {
      return (
        extension === "png" ||
        extension === "jpg" ||
        extension === "jpeg" ||
        extension === "gif"
      );
    },
    showSlide(file: any) {
      let lstImage = this.listFile.filter((x: any) =>
        this.isImage(x.extension.toLowerCase())
      );
      let index = file.id
        ? lstImage.findIndex((x) => x.id && x.id === file.id)
        : lstImage.findIndex(
            (x) => x.name === file.name && x.size === file.size
          );
      (this.$refs.modalShowImage as any).show(lstImage, index);
    },
  },
});
</script>
