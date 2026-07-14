<template>
  <div>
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
                <span class="tab__title">{{ language.deBai }}</span>
              </v-tab>
              <v-divider class="mx-2 grey lighten-1" inset vertical></v-divider>
              <v-tabs-slider color="white"></v-tabs-slider>
              <v-tab-item style="background: none" value="tab-debai">
                <v-card tile class="mb-6 tab__card">
                  <v-card-text class="px-6 pt-5 pb-0 box-debai">
                    <div class="header-debai mt-1">{{ language.deBai }}</div>
                    <div class="noidung-debai" v-html="baiTap.deBai"></div>
                  </v-card-text>
                  <v-card-text
                    class="px-6 pt-0 pb-5 mt-n1"
                    v-if="baiTap.deThiId"
                  >
                    <router-link
                      :to="`/test-online/${baiTap.deThiId}`"
                      style="text-decoration: none"
                    >
                      <span style="font-size: 16px">{{
                        language.clickDeChuyenBai
                      }}</span>
                    </router-link>
                  </v-card-text>
                  <v-card-text class="px-6 pt-0 box-debai" v-else>
                    <div class="d-flex">
                      <div class="header-debai mt-1">{{ language.goiY }}</div>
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
                          Gợi ý cho file {{ goiY.tenTep ? goiY.tenTep : "" }}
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
                <v-card tile class="tab__card">
                  <v-card-title class="px-6 pb-0 tab__card--title">{{
                    language.baiLam
                  }}</v-card-title>
                  <v-tabs v-model="tab">
                    <v-tab
                      v-for="item in baiTap.tepYeuCau"
                      @click="onTepYeuCauChanged(item.id)"
                      :key="item.id"
                    >
                      <v-icon
                        v-if="
                          getTrangThaiTepYeuCau(item.id) == TrangThaiTepLam.NHAP
                        "
                        small
                        class="mr-1"
                        color="red"
                        >save</v-icon
                      >
                      <v-icon
                        v-if="
                          getTrangThaiTepYeuCau(item.id) ==
                          TrangThaiTepLam.DOI_REVIEW
                        "
                        small
                        class="mr-1"
                        color="warning"
                        >hourglass_empty</v-icon
                      >
                      <v-icon
                        v-if="
                          getTrangThaiTepYeuCau(item.id) ==
                          TrangThaiTepLam.REVIEW_SAI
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
                      :value="index"
                    >
                      <editor
                        :readOnly="baiLamHienTai.isActive"
                        v-model="baiLamHienTai.baiLam"
                        @init="editorInit"
                        :lang="item.ngonNgu"
                        :snippet="item.ngonNgu"
                        ref="myEditor"
                        theme="chrome"
                        style="width: 100%; min-height: 390px; z-index: 0"
                      ></editor>
                      <v-row class="pa-4 pt-3">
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
                                        v-if="file.preview"
                                        class="grey lighten-2"
                                        :src="file.preview"
                                      ></v-img>
                                      <v-img
                                        class="grey lighten-2"
                                        :src="`${apiUri}api/media/download/${file.id}/${file.name}`"
                                        v-else-if="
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
                                            isImage(
                                              file.extension.toLowerCase()
                                            )
                                          "
                                          :title="language.xem"
                                          icon
                                          small
                                          @click="showSlide(file)"
                                        >
                                          <v-icon size="20" color="grey"
                                            >mdi-eye</v-icon
                                          >
                                        </v-btn>
                                        <v-btn
                                          v-if="!disabledSubmit"
                                          :title="language.xoa"
                                          icon
                                          small
                                          @click="removeFile(index)"
                                        >
                                          <v-icon size="20" color="grey"
                                            >delete</v-icon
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
                        <v-col cols="12" class="d-flex align-center py-1">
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
                                v-for="(
                                  baiLam, index
                                ) in danhSachPhienBanBaiLam"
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
                                color="white"
                              >
                                <v-icon size="20"
                                  >mdi-account-clock-outline</v-icon
                                >
                              </v-chip>
                            </template>
                            <span>
                              {{ language.thoiGianLamBai }}
                              {{
                                baiLamHienTai.thoiGianCapNhat
                                  ? $moment(
                                      baiLamHienTai.thoiGianCapNhat
                                    ).fromNow()
                                  : ""
                              }}</span
                            >
                          </v-tooltip>
                          <v-spacer></v-spacer>
                          <template v-if="!disabledSubmit">
                            <div class="tab--upload d-flex align-center mr-3">
                              <v-icon color="#8a93ab" size="20" class="mr-1"
                                >mdi-upload-multiple</v-icon
                              >
                              <a @click="$refs.inputUpload.click()">
                                {{ language.taiTepLen }}
                              </a>
                            </div>
                          </template>
                          <v-btn
                            :loading="loading"
                            tile
                            class="mr-3 px-5 white code__btn"
                            height="40"
                            @click="luuNhap"
                            :disabled="disabledSubmit"
                            >{{ language.luuNhap }}</v-btn
                          >
                          <v-btn
                            color="success"
                            :loading="loading"
                            tile
                            class="code__btn px-5"
                            height="40"
                            @click="submit"
                            :disabled="disabledSubmit"
                            >{{ language.nopBai }}</v-btn
                          >
                        </v-col>
                      </v-row>
                    </v-tab-item>
                    <input
                      v-show="false"
                      ref="inputUpload"
                      type="file"
                      multiple
                      @change="addFiles"
                    />
                  </v-tabs-items>
                </v-card>
                <v-card tile flat class="mt-6" v-if="baiLamHienTai.nhanXet">
                  <v-card-title class="px-6 pb-0 tab__card--title d-flex"
                    ><div
                      :style="`color: ${
                        getKetQuaBaiLam(baiLamHienTai.trangThaiTepLamId).color
                      }`"
                    >
                      {{
                        getKetQuaBaiLam(baiLamHienTai.trangThaiTepLamId).name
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
                          ? $moment(baiLamHienTai.thoiGianNhanXet).fromNow()
                          : ""
                      }}
                    </div></v-card-title
                  >
                  <v-card-text
                    class="px-6 pt-3"
                    v-html="baiLamHienTai.nhanXet"
                    style="
                      word-break: break-word;
                      color: #738f93;
                      font-size: 16px;
                    "
                  >
                  </v-card-text>
                </v-card>
              </v-tab-item>
              <v-tab style="width: 140px" href="#tab-rating">
                <span class="tab__title">{{ language.danhGia }}</span>
              </v-tab>
              <v-divider class="mx-2 grey lighten-1" inset vertical></v-divider>
              <v-tabs-slider color="white"></v-tabs-slider>
              <v-tab-item style="background: none" value="tab-rating">
                <v-card tile class="tab__card">
                  <v-card-text class="px-5 pb-0 box-debai">
                    <div class="header-debai mt-1">
                      {{ language.danhGiaCuaHocVien }}
                    </div>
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
                          {{ language.nhanXet }})</span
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
                                :value="
                                  rate && rate.diemDanhGia
                                    ? rate.diemDanhGia
                                    : 0
                                "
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
                    <div class="mt-3">
                      <v-icon size="22" color="#097BBF" left
                        >mdi-square-edit-outline</v-icon
                      >
                      <a
                        style="font-size: 16px; color: #097bbf"
                        @click="showModalRatingBaiTap(baiTapId)"
                        >{{ language.vietNhanXetCuaBan }}</a
                      >
                    </div>
                  </v-card-text>
                </v-card>
              </v-tab-item>
              <v-tab style="width: 150px" href="#tab-guide">
                <span class="tab__title">{{ language.huongDan }}</span>
              </v-tab>
              <v-divider class="mx-2 grey lighten-1" inset vertical></v-divider>
              <v-tabs-slider color="white"></v-tabs-slider>
              <v-tab-item style="background: none" value="tab-guide">
                <v-card tile class="tab__card">
                  <v-card-text class="px-5 pb-0 box-debai">
                    <div class="header-debai mt-1">
                      {{ language.huongDanLam }}
                    </div>
                  </v-card-text>
                  <v-card-text class="pa-0" v-if="baiTap.linkVideoHuongDanLam">
                    <div>
                      <iframe
                        allowfullscreen
                        :src="baiTap.linkVideoHuongDanLam"
                        style="width: 100%; height: 700px; border: none"
                      ></iframe>
                    </div>
                  </v-card-text>
                  <v-card-text v-else class="px-5 pt-0 pb-4">
                    <div style="font-size: 16px; color: #030303">
                      {{ language.chuaCoVideoHuongChoBaiNay }}
                    </div>
                  </v-card-text>
                </v-card>
              </v-tab-item>
              <template v-if="showBaiGiaiMau">
                <v-tab style="width: 150px" href="#tab-ans">
                  <span class="tab__title">{{ language.baiGiaiMau }}</span>
                </v-tab>
                <v-tabs-slider color="white"></v-tabs-slider>
                <v-tab-item style="background: none" value="tab-ans">
                  <v-card tile class="tab__card">
                    <v-card-text class="px-5 box-debai" v-if="true">
                      <div class="d-flex">
                        <v-spacer></v-spacer>
                        <v-btn
                          class="mr-2"
                          fab
                          small
                          icon
                          @click="darkMode = !darkMode"
                          ><v-icon>{{
                            darkMode
                              ? "mdi-white-balance-sunny"
                              : "mdi-weather-night"
                          }}</v-icon></v-btn
                        >
                        <div class="wrapper-filters mb-3">
                          <v-autocomplete
                            hide-details
                            v-model="tepYeuCauIdSelected"
                            solo
                            flat
                            dense
                            class="mt-0"
                            :placeholder="language.chonTep"
                            item-text="tenTep"
                            item-value="id"
                            :items="baiTap.tepYeuCau"
                            :loading="loading"
                            @input="getBaiGiaiMau(tepYeuCauIdSelected)"
                            :disabled="loading"
                          ></v-autocomplete>
                        </div>
                      </div>
                      <editor
                        v-model="baiGiaiMau"
                        @init="editorInit"
                        :theme="darkMode ? 'dracula' : 'chrome'"
                        :lang="tepYeuCauSelected.ngonNgu"
                        :snippet="tepYeuCauSelected.ngonNgu"
                        style="
                          width: 100%;
                          height: calc(100vh - 340px);
                          font-size: 16px;
                          z-index: 0;
                          border: 1px solid #cccccc;
                        "
                      ></editor>
                    </v-card-text>
                    <v-card-text v-else class="pa-5 pb-4">
                      <div style="font-size: 16px; color: #030303">
                        {{ language.chuaCoLoiGianChoBai }}
                      </div>
                    </v-card-text>
                  </v-card>
                </v-tab-item>
              </template>
            </v-tabs>
          </v-col>
          <v-col cols="12" md="4" class="px-0 px-md-3 py-1 pl-md-0">
            <v-card
              flat
              :max-width="$vuetify.breakpoint.smAndDown ? '100%' : 330"
              style="background: none"
              class="mt-md-8 mt-3 boxContentRight"
            >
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
                <div class="mb-4">
                  <div class="title-contentRight mb-3">
                    {{ language.banCanGiupDo }}
                  </div>
                  <div class="mb-1">
                    <v-icon left size="28" color="grey">mdi-youtube</v-icon>
                    <a
                      @click="tab1 = 'tab-guide'"
                      style="
                        color: #097bbf;
                        text-decoration: none;
                        font-size: 16px;
                      "
                      >{{ language.xemVideoHuongDan }}</a
                    >
                  </div>
                  <div>
                    <v-icon left size="28" color="grey">mdi-chat</v-icon>
                    <a
                      @click="onChatTroGiangClicked"
                      style="
                        color: #097bbf;
                        text-decoration: none;
                        font-size: 16px;
                      "
                      >{{ language.chatVoiTroGiang }}</a
                    >
                  </div>
                </div>
                <div class="mb-6">
                  <div class="title-contentRight mb-2">
                    {{ language.danhGiaCuaBan }}
                  </div>
                  <div class="mb-1">
                    <v-rating
                      readonly
                      :value="
                        myRating && myRating.diemDanhGia
                          ? myRating.diemDanhGia
                          : 0
                      "
                      half-increments
                      background-color="#FC8712"
                      color="#FC8712"
                      dense
                      size="28"
                      class="mb-3"
                    ></v-rating>
                  </div>
                  <div>
                    <v-icon size="22" color="#097BBF" left
                      >mdi-square-edit-outline</v-icon
                    >
                    <a
                      style="font-size: 16px; color: #097bbf"
                      @click="showModalRatingBaiTap(baiTapId)"
                      >{{ language.vietNhanXet }}</a
                    >
                  </div>
                  <div></div>
                </div>
                <div>
                  <v-btn
                    depressed
                    class="bg-gradient--lightblue mr-3 pl-2"
                    dark
                    v-if="baiTap.baiTapIdPrev"
                    :to="`/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/${baiTap.baiTapIdPrev}/lambaitap`"
                  >
                    <v-icon>mdi-chevron-left</v-icon
                    >{{ language.baiTruoc }}</v-btn
                  >
                  <v-btn
                    depressed
                    class="bg-gradient--lightblue pr-2"
                    dark
                    v-if="baiTap.baiTapIdNext"
                    :to="`/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}/baitap/${baiTap.baiTapIdNext}/lambaitap`"
                    >{{ language.baiTiepTheo
                    }}<v-icon>mdi-chevron-right</v-icon></v-btn
                  >
                </div>
                <v-btn
                  depressed
                  class="bg-gradient--lightblue mt-2"
                  dark
                  :to="`/hocvien/chatbot/${baiTapId}`"
                  >AI Assistant</v-btn
                >
              </v-card-text>
            </v-card>
          </v-col>
        </v-row>
      </v-container>
      <v-dialog
        v-model="uploading"
        persistent
        :fullscreen="$vuetify.breakpoint.smAndDown"
        class="rounded-lg"
        transition="dialog-bottom-transition"
        overlay-color="rgba(231,238,239,.9)"
        overlay-opacity="0.8"
        max-width="500"
      >
        <v-progress-linear
          v-model="progress"
          height="25"
          striped
          rounded
          reactive
          dark
        >
          <strong>{{ Math.ceil(progress) }}%</strong>
        </v-progress-linear></v-dialog
      >
      <upload
        v-if="uploadingFiles !== false"
        :path="path"
        :storage="activeStorage"
        :files="uploadingFiles"
        :icons="icons"
        :axios="axiosInstance"
        :endpoint="endpoints.upload"
        :maxUploadFilesCount="maxUploadFilesCount"
        :maxUploadFileSize="maxUploadFileSize"
        @add-files="addUploadingFiles"
        @remove-file="removeUploadingFile"
        @clear-files="uploadingFiles = []"
        @cancel="uploadingFiles = false"
        @uploaded="uploaded"
      ></upload>
      <modal-rating-bai-tap
        ref="modalRatingBaiTap"
        @created="getDanhGiaBaiTap"
        @getLaiBT="getChiTietBaiTap(dangKyHocId, baiTapId)"
      ></modal-rating-bai-tap>
      <modal-show-image ref="modalShowImage"></modal-show-image>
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
import LamBaiTapApi from "../../apiResources/LamBaiTapApi";
import { LamBaiTapDTO } from "../../models/LamBaiTapDTO";
import { HocVienLamBaiTapDTO } from "../../models/HocVienLamBaiTapDTO";
import { ChiTietTepLamDTO } from "../../models/ChiTietTepLamDTO";
import { TrangThaiTepLam } from "../../models/TrangThaiTepLam";
import KhoaHocApi from "../../apiResources/KhoaHocApi";
import DanhGiaBaiTapApi from "../../apiResources/DanhGiaBaiTapApi";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import { MonHocDTO } from "../../models/MonHocDTO";
import { DanhGiaBaiTapDTO } from "../../models/DanhGiaBaiTapDTO";
import MonHocApi from "../../apiResources/MonHocApi";
import ModalRatingBaiTap from "./ModalRatingBaiTap.vue";
import DeThiApi from "@/apiResources/DeThiApi";
import Upload from "../Media/Upload.vue";
import MediaApi from "@/apiResources/Media/MediaApi";
import { formatBytes } from "../Media/util";
import ModalShowImage from "./ModalShowImage.vue";
import { MediaFileDTO } from "@/models/Media/MediaFileDTO";
import CircleLoading from "../Commons/LoadingTemplate/CircleLoading.vue";
import { TepYeuCauDTO } from "@/models/TepYeuCauDTO";

const availableStorages = [
  {
    name: "Local",
    code: "local",
    icon: "mdi-folder-multiple-outline",
  },
  {
    name: "Amazon S3",
    code: "s3",
    icon: "mdi-amazon-drive",
  },
  /*{
            name: "Dropbox",
            code: "dropbox",
            icon: "mdi-dropbox"
        }*/
];
const endpoints = {
  list: { url: "/storage/{storage}/list?path={path}", method: "get" },
  upload: { url: "/storage/{storage}/upload?path={path}", method: "post" },
  mkdir: { url: "/storage/{storage}/mkdir?path={path}", method: "post" },
  delete: { url: "/storage/{storage}/delete?path={path}", method: "post" },
};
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
    ModalRatingBaiTap,
    Upload,
    ModalShowImage,
    CircleLoading,
  },
  props: {
    // comma-separated list of active storage codes
    storages: {
      type: String,
      default: () => availableStorages.map((item) => item.code).join(","),
    },
    // code of default storage
    storage: { type: String, default: "local" },
    // show tree view
    tree: { type: Boolean, default: true },
    // file icons set
    icons: { type: Object, default: () => fileIcons },
    // custom backend endpoints
    endpoints: { type: Object, default: () => endpoints },
    // custom axios instance
    axios: { type: Function },
    // custom configuration for internal axios instance
    axiosConfig: { type: Object, default: () => {} },
    // max files count to upload at once. Unlimited by default
    maxUploadFilesCount: { type: Number, default: 50 },
    // max file size to upload. Unlimited by default
    maxUploadFileSize: { type: Number, default: 104857600 },
  },
  data() {
    return {
      language: this.$store.state.language().component.lamBaiTap,
      darkMode: false,
      landing: false,
      currentVersionSelected: 1,
      apiUri: process.env.VUE_APP_ROOT_API,
      path: 20 as any,
      activeStorage: null as any,
      uploadingFiles: false as any, // or an Array of files
      axiosInstance: null,
      laBaiTapDeThi: false,
      showGoiYLam: false,
      baiTapId: undefined as any,
      dangKyHocId: undefined as any,
      monHocId: undefined as any,
      khoaHoc: {} as KhoaHocDTO,
      monHoc: {} as MonHocDTO,
      baiTap: {} as HocVienLamBaiTapDTO,
      baiLam: {} as LamBaiTapDTO,
      dsDanhGiaBaiTap: [] as DanhGiaBaiTapDTO[],
      myRating: {} as DanhGiaBaiTapDTO,
      tab: 0 as any,
      tab1: null as any,
      danhSachBaiLam: [] as ChiTietTepLamDTO[],
      baiLamHienTai: {} as ChiTietTepLamDTO,
      danhSachPhienBanBaiLam: [] as ChiTietTepLamDTO[],
      TrangThaiTepLam: TrangThaiTepLam,
      loading: false,
      loadingGetBaiTap: false,
      baiGiaiMau: "",
      modalBaiGiaiMau: false,
      dsCauTraLoi: [] as any[],
      HOST: process.env.VUE_APP_ROOT_API,
      listFile: [] as any[],
      listFileToUpload: [] as any[],
      uploading: false,
      progress: 0,
      tepYeuCauIdSelected: 0 as number,
      tepYeuCauSelected: {} as TepYeuCauDTO,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: this.language.khoaHoc,
          disabled: false,
          href: "#/hocvien/khoahoc",
        },
        {
          text: this.khoaHoc.kyHieu,
          disabled: false,
          href: `#/hocvien/khoahoc/${this.dangKyHocId}`,
          exact: true,
        },
        {
          text: this.monHoc ? this.monHoc.tenMon : "",
          disabled: false,
          href: `#/hocvien/khoahoc/${this.dangKyHocId}/monhoc/${this.monHocId}`,
          exact: true,
        },
        {
          text: this.baiTap.kyHieuBaiTap,
          disabled: true,
          href: `#/hocvien/khoahoc/${this.dangKyHocId}/monhoc/${this.monHocId}`,
          exact: true,
        },
      ];
    },
    disabledSubmit(): any {
      return (
        !this.baiLamHienTai.isActive ||
        (this.baiLamHienTai.trangThaiTepLamId != TrangThaiTepLam.NHAP &&
          this.baiLamHienTai.trangThaiTepLamId != TrangThaiTepLam.REVIEW_SAI)
      );
    },
    showBaiGiaiMau(): any {
      return (
        this.baiTap.showBaiGiaiMau &&
        this.baiTap.tepYeuCau &&
        this.danhSachBaiLam.length === this.baiTap.tepYeuCau.length &&
        this.danhSachBaiLam.every((x) => x.trangThaiTepLamId !== 1)
      );
    },
  },
  watch: {
    "baiLamHienTai.mediaFileBaiLams": function (newVal) {
      this.listFile = this.baiLamHienTai.mediaFileBaiLams
        ? this.baiLamHienTai.mediaFileBaiLams.map((x) => x.mediaFile)
        : [];
      this.listFileToUpload = [];
    },
    "$route.params.baiTapId": function (newVal) {
      this.landing = true;
      this.baiTapId = newVal;
      this.getChiTietBaiTap(this.dangKyHocId, this.baiTapId);
      this.getDanhGiaBaiTap(this.baiTapId);
    },
  },
  created() {
    this.landing = true;
    this.activeStorage = this.storage;
    this.baiTapId = this.$route.params.baiTapId;
    this.dangKyHocId = this.$route.params.dangKyHocId;
    this.monHocId = this.$route.params.monHocId;
    this.getChiTietBaiTap(this.dangKyHocId, this.baiTapId);
    this.getKhoaHoc(this.dangKyHocId);
    this.getMonHoc(this.monHocId);
    this.getDanhGiaBaiTap(this.baiTapId);
  },
  methods: {
    formatTime(date: Date) {
      return this.$moment(date).format(this.language.thangLuc);
    },
    showModalRatingBaiTap(baiTapId: any) {
      (this.$refs.modalRatingBaiTap as any).show(baiTapId);
    },
    editorInit(editor: any) {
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
      require("brace/theme/dracula");
      editor.setOptions({
        fontSize: "16px",
      });
    },
    getKhoaHoc(id: number) {
      KhoaHocApi.getKhoaHocHocVien(this.dangKyHocId)
        .then((res) => {
          this.khoaHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThongTinKhoaHocThatBai);
        });
    },
    getMonHoc(id: number) {
      MonHocApi.getChiTietMonHocHocVien(this.dangKyHocId, id)
        .then((res) => {
          this.monHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layTinMonHocThatBai);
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
      dangKyHocId: number,
      baiTapId: number,
      loading: boolean = true
    ) {
      this.loadingGetBaiTap = loading;
      LamBaiTapApi.getChiTietBaiTap(dangKyHocId, baiTapId)
        .then((res) => {
          this.baiTap = res;
          this.getChiTietBaiLam(this.dangKyHocId, this.baiTapId);
          if (this.baiTap.deThiId) {
            this.laBaiTapDeThi = true;
            this.getDeThi(this.baiTap.deThiId);
          }
          this.loadingGetBaiTap = false;
        })
        .catch((res) => {
          this.loadingGetBaiTap = false;
          this.landing = false;
          this.$snotify.error(this.language.layThongTinBaiTapThatBai);
        });
    },
    getChiTietBaiLam(dangKyHocId: number, baiTapId: number) {
      this.loading = true;
      LamBaiTapApi.getChiTietBaiLam(dangKyHocId, baiTapId)
        .then((res) => {
          this.danhSachBaiLam = [];
          if (res && res.chiTietTepLam) {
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
          if (
            this.baiTap.tepYeuCau &&
            this.baiTap.tepYeuCau.length > 0 &&
            this.baiTap.tepYeuCau[this.tab]
          ) {
            this.onTepYeuCauChanged(this.baiTap.tepYeuCau[this.tab].id);
          }
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.layLamBaiThatBai);
        });
    },
    onTepYeuCauChanged(tepYeuCauId: number) {
      if (
        this.baiLamHienTai.tepYeuCauId &&
        this.baiLamHienTai.tepYeuCauId !== tepYeuCauId
      )
        this.luuNhap(false);
      this.danhSachPhienBanBaiLam = this.getDanhSachPhienBanBaiLam(tepYeuCauId);
    },
    onPhienBanBaiLamChanged(index: number) {
      this.baiLamHienTai = this.danhSachPhienBanBaiLam[index];
      this.currentVersionSelected = index + 1;
    },
    luuNhap(onBtnSavedClick: boolean = true) {
      if (this.listFile.length <= this.maxUploadFilesCount) {
        this.loading = true;
        LamBaiTapApi.luuNhapBaiLam(
          this.dangKyHocId,
          this.baiTapId,
          this.baiLamHienTai.tepYeuCauId,
          {
            noiDungLam: this.baiLamHienTai.baiLam,
            mediaFiles: this.listFile,
          }
        )
          .then((res) => {
            if (onBtnSavedClick) {
              if (this.listFileToUpload.length > 0) {
                if (res) this.uploadFileBaiTap(res.id, true);
                this.$snotify.success(this.language.luuThanhCong);
              }
            }
            this.baiLamHienTai.thoiGianCapNhat = this.$moment();
            if (!this.laBaiTapDeThi) {
              this.getChiTietBaiTap(this.dangKyHocId, this.baiTapId, false);
            } else {
              if (this.listFileToUpload.length <= 0)
                this.getChiTietBaiLam(this.dangKyHocId, this.baiTapId);
            }
          })
          .catch((res) => {
            if (onBtnSavedClick) this.$snotify.error(this.language.luuThatBai);
            this.loading = false;
          });
      } else {
        this.$snotify.error(this.language.soLuongQua);
      }
    },
    submit() {
      if (this.listFile.length <= this.maxUploadFilesCount) {
        this.loading = true;
        LamBaiTapApi.submitBaiLam(
          this.dangKyHocId,
          this.baiTapId,
          this.baiLamHienTai.tepYeuCauId,
          {
            noiDungLam: this.baiLamHienTai.baiLam,
            mediaFiles: this.listFile,
          }
        )
          .then((res) => {
            if (this.listFileToUpload.length > 0) {
              if (res) this.uploadFileBaiTap(res.id, false);
              else this.$snotify.error(this.language.taiThatBai);
            }

            this.baiLamHienTai.trangThaiTepLamId = TrangThaiTepLam.DOI_REVIEW;
            this.baiLamHienTai.thoiGianCapNhat = this.$moment();
            this.$snotify.success(this.language.luuThanhCong);
            if (!this.laBaiTapDeThi) {
              this.getChiTietBaiTap(this.dangKyHocId, this.baiTapId, false);
            } else {
              if (this.listFileToUpload.length <= 0)
                this.getChiTietBaiLam(this.dangKyHocId, this.baiTapId);
            }
            // if (this.baiTap.showBaiGiaiMau) {
            //   this.getBaiGiaiMau(this.baiLamHienTai);
            // }
          })
          .catch((res) => {
            this.$snotify.error(this.language.luuThatBai);
            this.loading = false;
          });
      } else {
        this.$snotify.error(this.language.soLuongQua);
      }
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
          return "white";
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
    getBaiGiaiMau(tepYeuCauId: number) {
      this.loading = true;
      this.tepYeuCauSelected = this.baiTap.tepYeuCau.find(
        (x) => x.id === tepYeuCauId
      ) as TepYeuCauDTO;
      LamBaiTapApi.getBaiGiaiMau(this.dangKyHocId, this.baiTapId, tepYeuCauId)
        .then((res) => {
          this.baiGiaiMau = res.baiGiaiMau;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.xemBaiGiaiMauThatBai);
        });
    },
    getDanhGiaBaiTap(baiTapId: number) {
      DanhGiaBaiTapApi.getDanhGiaBaiTap({
        baiTapId: baiTapId,
        itemsPerPage: -1,
      })
        .then((res) => {
          this.dsDanhGiaBaiTap = res.data;
          this.getDanhGiaBaiTapCuaToi(this.baiTapId);
        })
        .catch((res) => {
          this.$snotify.error(this.language.layDanhGiaThatBai);
        });
    },
    getDanhGiaBaiTapCuaToi(baiTapId: number) {
      DanhGiaBaiTapApi.getDanhGiaBaiTapCuaToi(baiTapId)
        .then((res) => {
          this.myRating = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layDanhGiaBaiThatBai);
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
          return this.language.khongXacDinh;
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
    onChatTroGiangClicked() {
      this.$eventBus.$emit("chatTroGiangClicked", this.baiTap);
    },
    getDeThi(deThiId: number) {
      this.loading = true;
      DeThiApi.getDeThiById(deThiId).then((res) => {
        for (let i = 0; i < res.chiTietDeThi.length; i++) {
          if (
            res.chiTietDeThi[i].cauHoi.dangCauHoiId !== 1 &&
            res.chiTietDeThi[i].cauHoi.dangCauHoiId !== 7 &&
            res.chiTietDeThi[i].cauHoi.dangCauHoiId !== 8
          ) {
            this.dsCauTraLoi.push({
              cauHoiId: res.chiTietDeThi[i].cauHoiId,
              thuTu: res.chiTietDeThi[i].thuTu,
              danhSachDapAn: res.chiTietDeThi[i].cauHoi.dapAnCauHoi as any[],
              cauTraLoi: [] as any[],
            });
          } else {
            this.dsCauTraLoi.push({
              cauHoiId: res.chiTietDeThi[i].cauHoiId,
              thuTu: res.chiTietDeThi[i].thuTu,
              danhSachDapAn: null,
              cauTraLoi: null,
            });
          }
        }
        this.getKetQuaDeThi(deThiId);
      });
    },
    getKetQuaDeThi(deThiId: number) {
      DeThiApi.getKetQuaDeThi(deThiId).then((res) => {
        if (res) {
          for (let i = 0; i < res.chiTietBaiThi.length; i++) {
            for (let j = 0; j < this.dsCauTraLoi.length; j++) {
              if (
                this.dsCauTraLoi[j].cauHoiId === res.chiTietBaiThi[i].cauHoiId
              ) {
                // debugger;
                let val = "";
                try {
                  val = JSON.parse(res.chiTietBaiThi[i].cauTraLoi);
                } catch (e) {
                  val = res.chiTietBaiThi[i].cauTraLoi;
                }

                if (Array.isArray(val)) {
                  for (let a = 0; a < val.length; a++) {
                    for (
                      let b = 0;
                      b < this.dsCauTraLoi[j].danhSachDapAn.length;
                      b++
                    ) {
                      if (
                        val[a].toString() ===
                        this.dsCauTraLoi[j].danhSachDapAn[b].giaTri
                      ) {
                        this.dsCauTraLoi[j].cauTraLoi.push({
                          thuTuDapAn:
                            this.dsCauTraLoi[j].danhSachDapAn[b].thuTu,
                          tenDapAn:
                            this.dsCauTraLoi[j].danhSachDapAn[b].tenDapAn,
                        });
                      }
                    }
                  }
                } else if (
                  !Array.isArray(val) &&
                  Array.isArray(this.dsCauTraLoi[j].danhSachDapAn)
                ) {
                  for (
                    let c = 0;
                    c < this.dsCauTraLoi[j].danhSachDapAn.length;
                    c++
                  ) {
                    if (
                      val.toString() ===
                      this.dsCauTraLoi[j].danhSachDapAn[c].giaTri
                    ) {
                      this.dsCauTraLoi[j].cauTraLoi.push({
                        thuTuDapAn: this.dsCauTraLoi[j].danhSachDapAn[c].thuTu,
                        tenDapAn: this.dsCauTraLoi[j].danhSachDapAn[c].tenDapAn,
                      });
                      break;
                    }
                  }
                } else {
                  this.dsCauTraLoi[j].cauTraLoi =
                    res.chiTietBaiThi[i].cauTraLoi;
                }
                break;
              }
            }
          }
        }
        this.fillKetQuaDeThi();
        this.loading = false;
      });
    },
    fillKetQuaDeThi() {
      let dapAn = "";
      for (let i = 0; i < this.dsCauTraLoi.length; i++) {
        // debugger;
        // if (Array.isArray(this.dsCauTraLoi[i].danhSachDapAn))

        if (Array.isArray(this.dsCauTraLoi[i].cauTraLoi)) {
          let ans = this.dsCauTraLoi[i].cauTraLoi;
          for (let j = 0; j < ans.length; j++) {
            dapAn +=
              this.dsCauTraLoi[i].thuTu.toString() +
              ". " +
              ans[j].tenDapAn +
              "\n";
          }
        } else {
          if (this.dsCauTraLoi[i].cauTraLoi) {
            dapAn +=
              this.dsCauTraLoi[i].thuTu.toString() +
              ". " +
              this.dsCauTraLoi[i].cauTraLoi +
              "\n";
          } else {
            dapAn +=
              this.dsCauTraLoi[i].thuTu.toString() +
              ". " +
              this.language.khongCoDapAn +
              "\n";
          }
        }
      }
      Vue.set(this.baiLamHienTai, "baiLam", dapAn);
    },

    // Upload file
    formatBytes,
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
    addUploadingFiles(files: any) {
      files = Array.from(files);
      if (this.maxUploadFileSize) {
        files = files.filter(
          (file: any) => file.size <= this.maxUploadFileSize
        );
      }
      if (this.uploadingFiles === false) {
        this.uploadingFiles = [];
      }

      if (
        this.maxUploadFilesCount &&
        this.uploadingFiles.length + files.length > this.maxUploadFilesCount
      ) {
        files = files.slice(
          0,
          this.maxUploadFilesCount - this.uploadingFiles.length
        );
      }
      this.uploadingFiles.push(...files);
    },
    removeUploadingFile(index: any) {
      this.uploadingFiles.splice(index, 1);
    },
    removeFile(index: number) {
      if (this.listFile[index] && this.listFile[index].id === undefined) {
        let idxFileUpload =
          index < this.listFileToUpload.length
            ? index
            : index + this.listFileToUpload.length - this.listFile.length;
        this.listFileToUpload.splice(idxFileUpload, 1);
      }
      this.listFile.splice(index, 1);
    },
    uploaded(listItems: any[], files: any[]) {
      this.listFile.push(...listItems);
      this.listFileToUpload.push(...files);
      this.uploadingFiles = false;
    },
    async addFiles(event: any) {
      this.addUploadingFiles(event.target.files);
      (this.$refs.inputUpload as any).value = "";
    },
    uploadFileBaiTap(chiTietTepLamId: number, isTransient: boolean) {
      this.uploading = true;
      // debugger;
      let formData = new FormData();

      for (let file of this.listFileToUpload) {
        formData.append("files", file as any, (file as any).name);
      }

      MediaApi.uploadFileBaiTap(
        chiTietTepLamId,
        isTransient,
        formData,
        (progressEvent: any) => {
          this.progress = (progressEvent.loaded / progressEvent.total) * 100;
        }
      )
        .then((res) => {
          this.getChiTietBaiLam(this.dangKyHocId, this.baiTapId);
          this.uploading = false;
        })
        .catch((res) => {
          this.uploading = false;
        });
    },
    isImage(extension: string) {
      return (
        extension === "png" ||
        extension === "jpg" ||
        extension === "jpeg" ||
        extension === "gif"
      );
    },
    //End Upload file
  },
});
</script>
<style>
.toolbar-tenbaitap {
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.2) !important;
}
.toolbar-tenbaitap .v-toolbar__content {
  padding-left: 12px;
  padding-right: 12px;
}
.box-tab .v-tab--active {
  background-color: white;
  color: #0e141e;
}
.box-tab .theme--light.v-tabs-items {
  background-color: #f0f2f5;
}
.tab__card {
  /* box-shadow: 0 6px 16px 0 rgba(0, 0, 0, 0.2) !important; */
  box-shadow: rgba(0, 0, 0, 0.25) 0px 25px 50px -12px !important;
}

.toolbar__title--tenbaitap {
  color: #0e141e;
  font: 500 25px OpenSans, Arial, Helvetica, sans-serif;
  letter-spacing: 0;
}
.box-debai .noidung-debai {
  color: #576871 !important;
  line-height: 1.71 !important;
  font-size: 16px;
  letter-spacing: 0.1px;
}
.box-debai .header-debai {
  color: #0e141e !important;
  font-size: 18px;
  font-weight: 500;
  margin-bottom: 10px;
}
.box-debai .subheader-debai {
  color: #0e141e !important;
  font-size: 16px;
  font-weight: normal;
  margin-bottom: 2px;
}
.box-debai .noidung-debai strong {
  font-weight: normal;
}
.box-debai .noidung-debai p {
  margin-bottom: 12px;
}
.box-debai .noidung-debai span {
  color: #576871 !important;
  line-height: 1.71 !important;
  font-size: 16px;
  letter-spacing: 0.1px;
}
.box-debai .noidung-debai table {
  border-collapse: collapse;
  width: 100%;
  margin-bottom: 12px;
}
.box-debai .noidung-debai tr {
  border-bottom: 1px solid #e2e2e2 !important;
}
.box-debai .noidung-debai tr td {
  padding: 8px 10px;
}
.box-debai .noidung-debai td p {
  margin-bottom: 0;
}
.box-debai .noidung-debai img {
  width: 100% !important;
  height: auto !important;
  object-fit: cover;
}
.box-rating {
  /* background-color: #f3f2fa; */
  border-radius: 10px;
}
.ten-rating {
  color: #0e141e !important;
  font: 500 18px Helvetica, Arial, sans-serif;
  margin-bottom: 4px;
}
.title-rating {
  color: #576871;
  font-size: 16px;
  font-weight: 500;
}
.time-rating {
  color: #616770;
  font-weight: normal;
  font-size: 14px;
}
.content-rating {
  font: 500 14px Helvetica, Arial, sans-serif;
  line-height: 1.38;
  white-space: pre-wrap;
  white-space: -moz-pre-wrap !important;
}
.box-content {
  box-sizing: border-box;
  display: inline-block;
  line-height: 16px;
  /* max-width: 100%; */
  width: 100%;
  color: #1c1e21;
  word-wrap: break-word;
  position: relative;
  white-space: normal;
  word-break: break-word;
  padding: 4px 10px;
}
.ten-videobaitap {
  color: #030303 !important;
  font-size: 20px;
  font-weight: 400;
}
.content-right {
  font-size: 16px;
  color: #738f93;
}
.title-contentRight {
  font-size: 17px;
  color: #738f93;
}
.boxContentRight {
  position: -webkit-sticky;
  position: sticky;
  top: 55px;
}
.box-diemTrungBinh {
  color: #fc8712;
}
.diemTrungBinh {
  font-size: 32px;
}
.code__btn {
  box-shadow: 0 3px 10px 0 rgba(0, 0, 0, 0.1) !important;
}
.tab__title {
  font-size: 16px;
  color: #738f93;
  text-transform: capitalize !important;
}
.tab__title:hover {
  color: #0e141e;
}
.tab--chi-tiet-tep-lam {
  color: #0e141e;
}
.tab__card--title {
  color: #0e141e;
  font-size: 18px;
  font-weight: 500;
}
.files--scroll {
  max-height: 250px;
}
.tab__skeleton--upload .v-skeleton-loader__list-item-avatar-two-line {
  background: transparent !important;
  padding-left: 8px;
  padding-right: 8px;
}
.tab__skeleton--upload .v-skeleton-loader__avatar {
  border-radius: 8px !important;
}
.tab--upload,
.tab--upload a {
  color: #738f93 !important;
  letter-spacing: 0.1px;
  font-size: 16px;
  font-weight: 500;
}
.tab--upload a:hover {
  text-decoration: underline;
}
.box-tab .v-slide-group__prev {
  flex: 0 1 !important;
  min-width: 0px !important;
}
</style>
