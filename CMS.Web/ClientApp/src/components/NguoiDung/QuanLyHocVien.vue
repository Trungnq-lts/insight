<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyHocVien"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg mb-4">
        <v-card-title class="px-5 py-3">
          <span class="q-card-title">{{ language.timKiemNangCao }}</span>
          <v-spacer></v-spacer>
          <v-btn icon @click="showFilter = !showFilter">
            <v-icon>{{
              showFilter ? "mdi-chevron-up" : "mdi-chevron-down"
            }}</v-icon>
          </v-btn>
        </v-card-title>
        <v-expand-transition>
          <div v-if="showFilter">
            <v-card-text class="px-5 pt-0 mt-n1">
              <v-row class="wrapper-filters">
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.trungTam }}</span>
                  <v-autocomplete
                    :items="danhSachTrungTam"
                    item-text="tenTrungTam"
                    item-value="id"
                    v-model="filters.trungTamId"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.dotTuyenSinh }}</span>
                  <v-autocomplete
                    :items="danhSachDotTuyenSinh"
                    item-text="tenDotTuyenSinh"
                    item-value="id"
                    v-model="filters.dotTuyenSinhId"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  >
                    <template v-slot:item="data">
                      <v-list-item-content>
                        <v-list-item-title class="mb-1">{{
                          data.item.tenDotTuyenSinh
                        }}</v-list-item-title>
                        <v-list-item-subtitle
                          >{{ language.tuNgay }}
                          {{ formatDate(data.item.tuNgay) }}
                          {{ language.denNgay }}
                          {{
                            formatDate(data.item.denNgay)
                          }}</v-list-item-subtitle
                        >
                      </v-list-item-content>
                    </template>
                  </v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.khoaHoc }}</span>
                  <v-autocomplete
                    :items="danhSachKhoaHoc"
                    item-text="tenKhoa"
                    item-value="id"
                    v-model="filters.khoaHocId"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0">
                  <span class="q-input-label">{{ language.lopHoc }}</span>
                  <v-autocomplete
                    :items="danhSachLopHoc"
                    item-text="tenLopHoc"
                    item-value="id"
                    v-model="filters.lopHocId"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.trangThai }}</span>
                  <v-autocomplete
                    :items="danhSachTrangThai"
                    item-text="tenTrangThai"
                    item-value="id"
                    label=""
                    v-model="filters.trangThaiId"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.goiHoc }}</span>
                  <v-autocomplete
                    :items="danhSachGoiHocChinhThuc"
                    item-text="text"
                    item-value="value"
                    v-model="filters.goiHocChinhThuc"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.hinhThucHoc }}</span>
                  <v-autocomplete
                    :items="danhSachHinhThucHoc"
                    item-text="text"
                    item-value="value"
                    v-model="filters.hinhThucHocOnline"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0">
                  <span class="q-input-label">{{
                    language.goiChuongTrinh
                  }}</span>
                  <v-autocomplete
                    :items="danhSachGoiHoc"
                    item-text="text"
                    item-value="value"
                    v-model="filters.goiHoc"
                    @input="getDanhSachHocVien(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
              </v-row>
            </v-card-text>
          </div>
        </v-expand-transition>
      </v-card>
      <v-card class="q-card-shadow rounded-lg">
        <v-row class="px-5">
          <v-col cols="12" class="d-flex align-center pt-5 pb-1">
            <v-menu offset-x max-width="80" rounded="lg">
              <template v-slot:activator="{ on, attrs }">
                <v-btn
                  text
                  outlined
                  rounded
                  color="#636363"
                  class="pr-3 pl-5"
                  large
                  v-on="on"
                  v-bind="attrs"
                >
                  <span>
                    {{ language.hienThi }}
                    {{ getPageText }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="filters.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getDanhSachHocVien(filters)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" class="mr-3" style="width: 220px">
              <v-tooltip top>
                <template v-slot:activator="{ on, attrs }">
                  <v-text-field
                    v-bind="attrs"
                    v-on="on"
                    hide-details
                    solo
                    flat
                    dense
                    :placeholder="language.timKiem"
                    prepend-inner-icon="search"
                    v-model="keywords"
                    @keyup.enter="getDanhSachHocVien(filters)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{ language.nhanEnterDeTimKiem }}</span>
              </v-tooltip>
            </div>
            <v-tooltip top>
              <template v-slot:activator="{ on, attrs }">
                <v-btn
                  fab
                  height="36"
                  width="36"
                  depressed
                  class="bg-gradient--lightblue"
                  dark
                  v-bind="attrs"
                  v-on="on"
                  @click="showModalThemSua(false, 0)"
                  ><v-icon>add</v-icon>
                </v-btn>
              </template>
              <span>{{ language.themMoi }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" v-if="isMobile" class="py-2">
            <v-tooltip top>
              <template v-slot:activator="{ on, attrs }">
                <v-text-field
                  v-bind="attrs"
                  v-on="on"
                  hide-details
                  solo
                  flat
                  dense
                  :placeholder="language.timKiem"
                  prepend-inner-icon="search"
                  v-model="keywords"
                  @keyup.enter="getDanhSachHocVien(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachHocVien"
              :headers="tableHeader"
              :loading="loading"
              loader-height="3"
              @update:options="getDanhSachHocVien"
              class="q-datatable"
              :options.sync="filters"
              :page.sync="filters.page"
              :server-items-length="totalItems"
              hide-default-footer
              @page-count="pageCount = $event"
            >
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getDanhSachHocVien(filters)"
                  ></v-pagination>
                </div>
              </template>
              <template v-slot:item.thaotac="{ item }">
                <v-menu offset-y rounded="lg" :close-on-content-click="false">
                  <template v-slot:activator="{ on: menu, attrs }">
                    <v-tooltip top>
                      <template v-slot:activator="{ on: tooltip }">
                        <v-btn
                          fab
                          x-small
                          dark
                          :class="`${
                            item.locked
                              ? 'bg-gradient--cherry'
                              : 'bg-gradient--lightblue'
                          }`"
                          depressed
                          v-on="{ ...menu, ...tooltip }"
                          v-bind="attrs"
                        >
                          <v-icon small>{{
                            item.locked ? "mdi-cog-off" : "mdi-cog"
                          }}</v-icon>
                        </v-btn>
                      </template>
                      <span>{{
                        item.locked ? language.daKhoaTaiKhoan : language.thaoTac
                      }}</span>
                    </v-tooltip>
                  </template>
                  <v-list nav>
                    <v-list-item
                      class="ma-0"
                      @click="showModalThemSua(true, item.id)"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-square-edit-outline</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.capNhat
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item class="ma-0" @click="confirmDelete(item)">
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--cherry"
                        >
                          <v-icon small>mdi-trash-can-outline</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.xoa
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      :to="`/giamsat/hocvien/${item.id}/khoahoc`"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-account-supervisor</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.giamSatHocTap
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      :to="`/hocvien/${item.id}/danhgiacuatoi`"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-account-supervisor</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.giamSatDanhGia
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      @click="showModalPhanCongTroGiang(item.id)"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-account-multiple-plus</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.phanCongTroGiang
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      v-if="!item.locked"
                      @click="confirmLock(item)"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--cherry"
                        >
                          <v-icon small>mdi-account-lock</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.khoaTaiKhoan
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      v-if="!item.locked"
                      @click="confirmCreateChatBotForHocVien(item)"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-forum-outline</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.taoChatBot
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      v-if="!item.locked"
                      @click="openDanhGiaHocVien(item)"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-alert-octagon</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.danhGiaHocVien
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item
                      class="ma-0"
                      v-if="!item.locked"
                      @click="confirmDanhGiaBaiTapForHocVien(item)"
                    >
                      <v-list-item-avatar class="mr-3">
                        <v-btn
                          fab
                          x-small
                          dark
                          depressed
                          class="bg-gradient--lightblue"
                        >
                          <v-icon small>mdi-alert-octagon</v-icon>
                        </v-btn>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.danhGiaBaiTap
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-menu offset-x>
                      <template v-slot:activator="{ on: menu }">
                        <v-list-item class="ma-0" v-on="{ ...menu }">
                          <v-list-item-avatar class="mr-3">
                            <v-tooltip top>
                              <template v-slot:activator="{ on: tooltip }">
                                <v-btn
                                  fab
                                  x-small
                                  dark
                                  depressed
                                  class="bg-gradient--lightblue"
                                  v-on="{ ...tooltip }"
                                  v-if="!item.daMarketing"
                                >
                                  <v-icon size="17">mdi-phone-in-talk</v-icon>
                                </v-btn>
                              </template>
                              <span>Marketing</span>
                            </v-tooltip>
                            <v-tooltip top>
                              <template v-slot:activator="{ on: tooltip }">
                                <v-btn
                                  fab
                                  x-small
                                  dark
                                  depressed
                                  class="bg-gradient--lightgreen"
                                  v-on="{ ...tooltip, ...menu }"
                                  v-if="item.daMarketing"
                                >
                                  <v-icon size="17">mdi-check-outline</v-icon>
                                </v-btn>
                              </template>
                              <span>{{ language.daMarketing }}</span>
                            </v-tooltip>
                          </v-list-item-avatar>
                          <v-list-item-content>
                            <v-list-item-title>Marketing</v-list-item-title>
                          </v-list-item-content>
                        </v-list-item>
                      </template>
                      <v-list nav>
                        <v-list-item v-if="danhSachDuAn.length == 0">
                          <v-list-item-title
                            >Chưa có nhóm việc</v-list-item-title
                          >
                        </v-list-item>
                        <template v-else>
                          <v-list-item
                            link
                            v-for="(duAn, indexDA) in danhSachDuAn"
                            :key="indexDA"
                          >
                            <v-list-item-title
                              v-if="duAn.trangThaiDuAn.length === 0"
                            >
                              {{ language.nhomViecChuaCoTrangThai }}
                            </v-list-item-title>
                            <v-list-item-title
                              v-else
                              @click="handleMarketing(duAn.id, item, indexDA)"
                              >{{ duAn.tenDuAn }}
                            </v-list-item-title>
                          </v-list-item></template
                        >
                      </v-list>
                    </v-menu>
                  </v-list>
                </v-menu>
              </template>
              <template v-slot:item.hoTen="{ item }">
                <div
                  class="box-info-hocvien my-2 d-flex justify-start align-center"
                >
                  <div class="avatar-border">
                    <v-avatar size="42">
                      <v-img
                        :src="
                          item.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                      ></v-img>
                    </v-avatar>
                  </div>
                  <div class="inner-box-info ml-2">
                    <router-link
                      :to="item ? `/profile/${item.account}` : '/'"
                      class="mb-0 inner-box-info__name text-decoration--none"
                      >{{
                        item.hoTen ? item.hoTen : language.hocVien
                      }}</router-link
                    >
                    <p class="mb-0 inner-box-info__account">
                      {{ item.account ? item.account : "" }}
                    </p>
                  </div>
                </div>
              </template>
              <template v-slot:item.trangThaiHocVien="{ item }">
                <v-chip
                  class="my-2 q-chip"
                  small
                  dark
                  v-if="item.trangThaiHocVien.length > 0"
                  >{{
                    item.trangThaiHocVien[item.trangThaiHocVien.length - 1]
                      .trangThai.tenTrangThai +
                    " " +
                    $moment(
                      item.trangThaiHocVien[item.trangThaiHocVien.length - 1]
                        .ngayTao
                    ).format("DD-MM-YYYY")
                  }}</v-chip
                >
              </template>
              <template v-slot:item.dangKyHoc="{ item }">
                <v-menu
                  v-for="(dangKyHoc, index) in item.dangKyHoc"
                  :key="index"
                  offset-y
                  bottom
                  left
                >
                  <template v-slot:activator="{ on }">
                    <v-chip
                      v-on="on"
                      :class="dangKyHoc.isActive ? 'my-2 q-chip' : 'my-2'"
                      small
                      :dark="dangKyHoc.isActive"
                      >{{ dangKyHoc.kyHieu }} - {{ dangKyHoc.tenLopHoc }} -
                      {{
                        dangKyHoc.giaGoiChuongTrinh
                          ? language.goi +
                            formatGiaGoi(dangKyHoc.giaGoiChuongTrinh)
                          : 0
                      }}</v-chip
                    >
                  </template>
                  <v-card>
                    <v-card-text>
                      <div class="mb-2" style="font-size: 18px; color: #050505">
                        {{ dangKyHoc.tenKhoa }}
                      </div>
                      <div class="inner-dangkyhoc">
                        {{ language.ngayDangKy }}
                        {{ formatDate(dangKyHoc.ngayDangKy) }}
                      </div>
                      <div class="inner-dangkyhoc">
                        {{ language.ngayDuKienHoanThanh }}
                        {{ formatDate(dangKyHoc.ngayDuKienHoanThanh) }}
                      </div>
                      <div class="inner-dangkyhoc">
                        {{ language.ngayHoanThanh }}
                        {{ formatDate(dangKyHoc.ngayHoanThanh) }}
                      </div>
                      <div class="inner-dangkyhoc">
                        <span v-if="dangKyHoc.dongHocPhi"
                          >{{ language.daDongHocPhi }}
                          {{ formatDate(dangKyHoc.ngayHoanThanhHocPhi) }}</span
                        >
                        <span v-else-if="dangKyHoc.ngayHenDong"
                          >{{ language.ngayHenDong }}
                          {{ formatDate(dangKyHoc.ngayHenDong) }}</span
                        >
                      </div>
                      <div
                        class="inner-dangkyhoc"
                        v-if="dangKyHoc.soTienDaDong"
                      >
                        {{ language.soTienDaDong }} {{ dangKyHoc.soTienDaDong }}
                      </div>
                      <div class="inner-dangkyhoc">
                        {{ language.hinhThucHoc }}
                        {{
                          dangKyHoc.laChinhThuc
                            ? language.hocChinhThuc
                            : language.hocThu
                        }}
                        - {{ dangKyHoc.laOnline ? "Online" : "Offline" }}
                      </div>
                      <div class="inner-dangkyhoc">
                        {{
                          dangKyHoc.giaGoiChuongTrinh
                            ? language.goiHocPhi +
                              formatGiaGoi(dangKyHoc.giaGoiChuongTrinh)
                            : 0
                        }}
                      </div>
                    </v-card-text>
                  </v-card>
                </v-menu>
              </template>
              <template v-slot:item.daHoc="{ item }">
                <div v-if="item.thongTinHocTap">
                  {{
                    item.thongTinHocTap.thoiGianDaHoc
                      ? Math.round(
                          item.thongTinHocTap.thoiGianDaHoc.totalDays / 7
                        )
                      : 0
                  }}T / {{ item.thongTinHocTap.soBuoiDaHoc }}B
                </div>
              </template>
              <template v-slot:item.tienDo="{ item }">
                <div v-if="item.thongTinHocTap">
                  {{ item.thongTinHocTap.tenMonHocHienTai }}
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <modal-quan-ly-hoc-vien
      ref="modalQuanLyHocVien"
      @updated="getDanhSachHocVien(filters)"
    ></modal-quan-ly-hoc-vien>
    <modal-phan-cong-tro-giang
      ref="modalPhanCongTroGiang"
      @updated="getDanhSachHocVien(filters)"
    ></modal-phan-cong-tro-giang>
    <v-dialog v-model="dialogConfirmDelete" max-width="390">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-0 pb-2" style="font-size: 16px; color: #292929"
          >{{ language.des }}
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteHocVien"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmLock" max-width="390">
      <v-card>
        <v-card-title class="headline">{{
          language.xacNhanKhoaTaiKhoan
        }}</v-card-title>
        <v-card-text class="pt-0 pb-2" style="font-size: 16px; color: #292929"
          >{{ language.banCoChacMuonKhoa }}
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmLock = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="lockAccount"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmCreateChatBotForHocVien" max-width="390">
      <v-card>
        <v-card-title class="headline">{{
          language.xacNhanTaoChatBot
        }}</v-card-title>
        <v-card-text class="pt-0 pb-2" style="font-size: 16px; color: #292929"
          >{{ language.taoChatBotXacNhan }}
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            @click.native="dialogConfirmCreateChatBotForHocVien = false"
            text
            >{{ language.huy }}</v-btn
          >
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="createChatBotForHocVien"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmDanhGiaBaiTapForHocVien" max-width="390">
      <v-card>
        <v-card-title class="headline">{{
          language.xacNhanDanhGiaBaiTap
        }}</v-card-title>
        <v-card-text class="pt-0 pb-2" style="font-size: 16px; color: #292929"
          >{{ language.xacNhan2 }}
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            @click.native="dialogConfirmDanhGiaBaiTapForHocVien = false"
            text
            >Hủy</v-btn
          >
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="danhGiaBaiTapForHocVien"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <DanhGiaHocVien ref="danhGiaHocVien"></DanhGiaHocVien>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalQuanLyHocVien from "./ModalQuanLyHocVien.vue";
import ModalPhanCongTroGiang from "@/components/TroGiang/ModalPhanCongTroGiang.vue";
import HocVienApi, { GetHocVienParams } from "../../apiResources/HocVienApi";
import { HocVienDTO } from "../../models/HocVienDTO";
import { TrungTamDTO } from "../../models/TrungTamDTO";
import TrungTamApi, { GetTrungTamParams } from "../../apiResources/TrungTamApi";
import { LopHocDTO } from "../../models/LopHocDTO";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import LopHocApi, { GetLopHocParams } from "../../apiResources/LopHocApi";
import KhoaHocApi from "../../apiResources/KhoaHocApi";
import ChatBotApi from "../../apiResources/ChatBotApi";
import { TrangThaiDTO } from "../../models/TrangThaiDTO";
import TrangThaiApi, {
  GetTrangThaiParams,
} from "../../apiResources/TrangThaiApi";
import DotTuyenSinhApi from "../../apiResources/DotTuyenSinhApi";
import { DotTuyenSinhDTO } from "../../models/DotTuyenSinhDTO";
import { DuAnDTO } from "../../models/TaskManagement/DuAnDTO";
import DuAnApi, {
  GetDuAnParams,
} from "../../apiResources/TaskManagement/DuAnApi";
import { CongViecDTO } from "@/models/TaskManagement/CongViecDTO";
import CongViecApi from "@/apiResources/TaskManagement/CongViecApi";
import UserApi from "@/apiResources/UserApi";
import DanhGiaHocVien from "../TroGiang/DanhGiaHocVien.vue";
import DanhGiaLamBaiTapApi from "@/apiResources/DanhGiaLamBaiTapApi";

export default Vue.extend({
  components: {
    ModalQuanLyHocVien,
    ModalPhanCongTroGiang,
    DanhGiaHocVien,
  },
  data() {
    return {
      language: this.$store.state.language().component.nguoiDungQuanLyHocVien,
      keywords: null as any,
      HOST: process.env.VUE_APP_ROOT_API,
      danhSachTrangThai: [] as TrangThaiDTO[],
      danhSachLopHoc: [] as LopHocDTO[],
      danhSachKhoaHoc: [] as KhoaHocDTO[],
      danhSachDotTuyenSinh: [] as DotTuyenSinhDTO[],
      dialogConfirmDelete: false,
      dialogConfirmLock: false,
      dialogConfirmCreateChatBotForHocVien: false,
      dialogConfirmDanhGiaBaiTapForHocVien: false,
      hocVienSelected: {} as HocVienDTO,
      tableHeader: [
        {
          text: "#",
          value: "thaotac",
          sortable: false,
          align: "center",
          width: 32,
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .hocVien2,
          value: "hoTen",
          width: "180px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .trangThaiHocTap,
          value: "trangThaiHocVien",
          width: "170px",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .sdt,
          value: "sdt",
          width: "120px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .cacKhoaHoc,
          value: "dangKyHoc",
          width: "180px",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .tgDaHoc,
          value: "daHoc",
          width: "100px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .tienDo,
          value: "tienDo",
          width: "100px",
          sortable: false,
          align: "center",
        },
      ],
      danhSachTrungTam: [] as TrungTamDTO[],
      danhSachHocVien: [] as HocVienDTO[],
      filters: { itemsPerPage: 20, page: 1 } as GetHocVienParams,
      totalItems: 0 as number | undefined,
      loading: false,
      danhSachDuAn: [] as DuAnDTO[],
      congViec: {} as CongViecDTO,
      hocVien: {} as HocVienDTO,
      danhSachGoiHoc: [
        {
          value: undefined,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .tatCa,
        },
        {
          value: 1,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .hocXong,
        },
        {
          value: 2,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .hocPhongVan,
        },
        {
          value: 3,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .hocDuAnThat,
        },
        {
          value: 4,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .hocDuAnThatPhongVan,
        },
      ],
      danhSachHinhThucHoc: [
        {
          value: undefined,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .tatCa,
        },
        { value: true, text: "Online" },
        { value: false, text: "Offline" },
      ],
      danhSachGoiHocChinhThuc: [
        {
          value: undefined,
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .tatCa,
        },
        { value: true, text: "Chính thức" },
        { value: false, text: "Học thử" },
      ],
      landing: false,
      showFilter: false,
      itemsPerPageTextLst: [
        {
          num: 10,
          name: "10",
        },
        {
          num: 15,
          name: "15",
        },
        {
          num: 20,
          name: "20",
        },
        {
          num: -1,
          name: this.$store.state.language().component.nguoiDungQuanLyHocVien
            .tatCa,
        },
      ],
      pageCount: 0 as number | any,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: "Home",
          disabled: false,
          href: "#/",
        },
        {
          text: this.$store.state.language().component.nguoiDungQuanLyHocVien.nguoiDung,
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
    getPageText(): any {
      let start =
        this.filters.page && this.filters.itemsPerPage
          ? (this.filters.page - 1) * this.filters.itemsPerPage + 1
          : 1;
      let end = undefined as any;
      if (this.filters.itemsPerPage === -1) {
        end = this.totalItems;
      } else {
        end =
          this.filters.page && this.filters.itemsPerPage
            ? (this.filters.page - 1) * this.filters.itemsPerPage +
              this.danhSachHocVien.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
    changeFilters(): any {
      return `${this.filters.trungTamId}
             |${this.filters.khoaHocId}
             |${this.filters.lopHocId}
             |${this.filters.trangThaiId}
             |${this.filters.goiHocChinhThuc}
             |${this.filters.hinhThucHocOnline}
             |${this.filters.goiHoc}
             |${this.filters.dotTuyenSinhId}`;
    },
  },
  watch: {
    "filters.itemsPerPage"(newVal) {
      if (newVal === -1) this.filters.page = 1;
    },
    changeFilters(newVal, oldVal) {
      this.filters.page = 1;
    },
    keywords(newVal) {
      this.filters.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getDanhSachHocVien(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getDanhSachHocVien(this.filters);
    this.getDanhSachTrungTam();
    this.getDanhSachKhoaHoc();
    this.getDanhSachLopHoc();
    this.getDanhSachTrangThai();
    this.getDotTuyenSinh();
    this.getDanhSachDuAn();
  },

  methods: {
    async openDanhGiaHocVien(item: HocVienDTO) {
      await (this.$refs.danhGiaHocVien as any).show(item.id, true);
    },
    confirmLock(hocVien: any): void {
      this.dialogConfirmLock = true;
      this.hocVienSelected = hocVien;
    },
    confirmCreateChatBotForHocVien(hocVien: any): void {
      this.dialogConfirmCreateChatBotForHocVien = true;
      this.hocVienSelected = hocVien;
    },
    confirmDanhGiaBaiTapForHocVien(hocVien: any): void {
      this.dialogConfirmDanhGiaBaiTapForHocVien = true;
      this.hocVienSelected = hocVien;
    },
    lockAccount() {
      this.loading = true;
      UserApi.lockAccount(this.hocVienSelected.account)
        .then((res) => {
          this.hocVienSelected = {} as HocVienDTO;
          this.dialogConfirmLock = false;
          this.getDanhSachHocVien(this.filters);
          this.loading = false;
          this.$snotify.success(this.language.thatBai1);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    createChatBotForHocVien() {
      this.loading = true;
      ChatBotApi.createChatBotForHocVien(this.hocVienSelected.id)
        .then((res) => {
          this.loading = false;
          this.dialogConfirmCreateChatBotForHocVien = false;
          this.$snotify.success(this.language.thatBai3);
        })
        .catch((res) => {
          this.loading = false;
          this.dialogConfirmCreateChatBotForHocVien = false;
          this.$snotify.error(this.language.thatBai4);
        });
    },
    danhGiaBaiTapForHocVien() {
      this.loading = true;
      DanhGiaLamBaiTapApi.danhGiaLamBaiTapForHocVien(this.hocVienSelected.id)
        .then((res) => {
          this.loading = false;
          this.dialogConfirmDanhGiaBaiTapForHocVien = false;
          this.$snotify.success(
            `${this.language.thatBai5} ${res.completeCount}${this.language.thatBai6} ${res.failedCount}`
          );
        })
        .catch((res) => {
          this.loading = false;
          this.dialogConfirmDanhGiaBaiTapForHocVien = false;
          this.$snotify.error(this.language.thatBai7);
        });
    },
    formatGiaGoi(gia: number) {
      let str = gia.toString();
      return str.slice(0, str.length - 6) + this.language.trieu;
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    getDotTuyenSinh() {
      DotTuyenSinhApi.getDotTuyenSinh({
        itemsPerPage: -1,
      } as GetTrangThaiParams)
        .then((res) => {
          this.danhSachDotTuyenSinh = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai8);
        });
    },
    getDanhSachTrangThai() {
      TrangThaiApi.getTrangThai({ itemsPerPage: -1 } as GetTrangThaiParams)
        .then((res) => {
          this.danhSachTrangThai = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai9);
        });
    },
    getDanhSachLopHoc() {
      LopHocApi.getLopHoc({ itemsPerPage: -1 } as GetLopHocParams)
        .then((res) => {
          this.danhSachLopHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai10);
        });
    },
    getDanhSachKhoaHoc() {
      KhoaHocApi.getKhoaHoc({ itemsPerPage: -1 }).then((res) => {
        this.danhSachKhoaHoc.push({
          tenKhoa: "Tất cả",
          id: null as any,
        } as KhoaHocDTO);
        this.danhSachKhoaHoc.push(...res.data);
      });
    },
    showModalThemSua(isUpdate: boolean, id: any) {
      (this.$refs.modalQuanLyHocVien as any).show(isUpdate, id);
    },
    showModalPhanCongTroGiang(hocVienId: number) {
      (this.$refs.modalPhanCongTroGiang as any).show(hocVienId);
    },
    getDanhSachHocVien(filters: GetHocVienParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      if (filters.goiHocChinhThuc === 0) filters.goiHocChinhThuc = undefined;
      if (filters.hinhThucHocOnline === 0)
        filters.hinhThucHocOnline = undefined;
      HocVienApi.getHocVien(filters)
        .then((res) => {
          this.danhSachHocVien = res.data;
          this.totalItems = res.pagination.totalItems;
          this.landing = false;
          this.loading = false;
        })
        .catch((res) => {
          this.landing = false;
          this.loading = false;
          this.$snotify.error(this.language.thatBai11);
        });
    },
    getDanhSachTrungTam() {
      TrungTamApi.getTrungTam({ itemsPerPage: -1 } as GetTrungTamParams)
        .then((res) => {
          this.danhSachTrungTam = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai12);
        });
    },
    confirmDelete(hocVien: any): void {
      this.dialogConfirmDelete = true;
      this.hocVienSelected = hocVien;
    },
    deleteHocVien(): void {
      this.loading = true;
      HocVienApi.deleteHocVien(this.hocVienSelected.id)
        .then((res) => {
          this.loading = false;
          this.dialogConfirmDelete = false;
          this.getDanhSachHocVien(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai13);
        });
    },
    getDanhSachDuAn() {
      DuAnApi.getDuAn({ itemsPerPage: -1 } as GetDuAnParams)
        .then((res) => {
          this.danhSachDuAn = res.data;
          for (var i = 0; i < this.danhSachDuAn.length; i++) {
            this.danhSachDuAn[
              i
            ].linkQuanLiViec = `#/congviec/quanlynhomviec/${this.danhSachDuAn[i].id}`;
          }
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai14);
        });
    },
    handleMarketing(duAnId: number, hocVien: HocVienDTO, indexDA: number) {
      this.loading = true;
      this.congViec.duAnId = duAnId;
      this.congViec.tenCongViec = hocVien.hoTen + " - Sdt: " + hocVien.sdt;

      CongViecApi.createMarketingHocVien(hocVien.id, this.congViec)
        .then((res) => {
          this.loading = false;
          Vue.set(this.hocVien, "daMarketing", true);
          this.$snotify.success(this.language.thatBai15);
          setTimeout(() => {
            window.location.href = this.danhSachDuAn[indexDA]
              .linkQuanLiViec as any;
          }, 3000);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai16);
        });
    },
  },
});
</script>
<style>
.q-header {
  color: #050505;
  font-size: 20px;
}

.inner-dangkyhoc {
  font-size: 15px;
  color: #050505;
  margin-bottom: 4px;
}

.q-chip {
  background-image: linear-gradient(to right, #37a9cf, #0089dc) !important;
}

.linkCongViec {
  color: #505050 !important;
  text-decoration: none;
}

.linkCongViec:hover {
  color: blue !important;
  text-decoration: underline;
}
</style>
<style scoped lang="scss">
.v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>