<template>
  <v-dialog
    v-model="dialog"
    max-width="1000"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhatHocVien : language.themMoiHocVien"
        :divider="false"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-4 px-md-6 py-4" style="background-color: #f8f8f8">
        <v-form v-model="valid" scope="frmAddEdit">
          <v-card class="q-card-shadow rounded-lg mb-5">
            <v-card-title class="px-5 pt-4 pb-0">
              <div class="d-flex align-center title-wrap">
                <v-icon size="22" left>mdi-account-cog</v-icon>
                {{ language.thongTinTaiKhoan }}
              </div>
            </v-card-title>
            <v-card-text class="px-5">
              <v-row class="wrapper-filters">
                <v-col cols="12" class="d-flex align-end mb-3 pt-2">
                  <v-avatar rounded="lg" size="112" class="avatar-border mr-5">
                    <v-img
                      class="grey lighten-2"
                      :src="
                        hocVien.linkAnhCaNhan
                          ? HOST +
                            '/api/fileupload/download/' +
                            hocVien.linkAnhCaNhan
                          : '/static/img/default-avatar.png'
                      "
                    ></v-img>
                  </v-avatar>
                  <input
                    type="file"
                    accept="image/*"
                    style="display: none"
                    ref="inpFile"
                    id="inpFile"
                    @change="changePhoto"
                  />
                  <v-btn
                    height="39"
                    depressed
                    dark
                    :loading="loading"
                    class="bg-gradient--lightblue rounded-lg mb-1"
                    @click="$refs.inpFile.click()"
                  >
                    {{
                      hocVien.linkAnhCaNhan
                        ? language.thayDoiAnh
                        : language.themAnh
                    }}
                  </v-btn>
                </v-col>
                <v-col cols="12" md="6" class="mt-n2 py-0">
                  <span class="q-input-label">{{ language.tenDangNhap }}</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="hocVien.account"
                    :error-messages="
                      errors.collect(language.tenDangNhap, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.tenDangNhap"
                    :disabled="isUpdate"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" md="6" class="mt-n2 py-0">
                  <span class="q-input-label">{{ language.hoTen }}</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="hocVien.hoTen"
                    :error-messages="
                      errors.collect(language.hoTen, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.hoTen"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" md="6" class="mt-n2 py-0">
                  <span class="q-input-label">Email</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="hocVien.email"
                    :error-messages="errors.collect('Email', 'frmAddEdit')"
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    data-vv-name="Email"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" md="6" class="mt-n2 py-0">
                  <span class="q-input-label">{{ language.sdt }}</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="hocVien.sdt"
                    :error-messages="errors.collect(language.sdt, 'frmAddEdit')"
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.sdt"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" class="mt-n2 py-0">
                  <v-checkbox
                    v-model="hocVien.locked"
                    color="blue"
                    class="mt-0"
                    :label="language.khoaTaiKhoan"
                  >
                  </v-checkbox>
                </v-col>
                <v-col cols="12" md="6" class="py-0">
                  <div class="mb-4 d-flex align-end title-wrap">
                    <v-icon size="22" left>mdi-account-circle</v-icon>
                    {{ language.thongTinCaNhan }}
                  </div>
                  <v-row>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{ language.ngaySinh }}</span>
                      <v-datepicker
                        solo
                        flat
                        dense
                        class="datepicker-input"
                        v-model="hocVien.ngaySinh"
                        :error-messages="
                          errors.collect(language.ngaySinh, 'frmAddEdit')
                        "
                        v-validate="''"
                        data-vv-scope="frmAddEdit"
                        :data-vv-name="language.ngaySinh"
                      ></v-datepicker>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{ language.dhcd }}</span>
                      <v-autocomplete
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.truongDaiHocId"
                        :search-input.sync="searchTruongDaiHoc"
                        :items="dsTruongDaiHoc"
                        item-text="tenTruongDaiHoc"
                        item-value="id"
                      ></v-autocomplete>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{
                        language.khoaNghanh
                      }}</span>
                      <v-text-field
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.tenKhoa"
                      ></v-text-field>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{ language.namThu }}</span>
                      <v-autocomplete
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.namThu"
                        :items="namDaiHoc"
                        item-text="name"
                        item-value="id"
                      ></v-autocomplete>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0 mb-4 mb-md-0">
                      <span class="q-input-label">{{ language.chiTiet }}</span>
                      <div class="d-flex">
                        <v-checkbox
                          label="Facebook"
                          class="mt-1 mr-2"
                          v-model="hocVien.bietQuaFaceBook"
                          hide-details
                        ></v-checkbox>
                        <v-checkbox
                          label="Website"
                          class="mt-1 mr-2"
                          v-model="hocVien.bietQuaWeb"
                          hide-details
                        ></v-checkbox>
                        <v-checkbox
                          v-model="hocVien.bietQuaGioiThieu"
                          class="mt-1 mr-2"
                          :label="language.nguoiGioiThieu"
                          hide-details
                        ></v-checkbox>
                      </div>
                      <template v-if="hocVien.bietQuaGioiThieu">
                        <v-text-field
                          solo
                          flat
                          dense
                          hide-details
                          :disabled="!hocVien.bietQuaGioiThieu"
                          v-model="hocVien.tenNguoiGioiThieu"
                          :placeholder="language.tenNguoiGioiThieu"
                        ></v-text-field>
                      </template>
                    </v-col>
                  </v-row>
                </v-col>
                <v-col cols="12" md="6" class="py-0">
                  <div class="mb-4 d-flex align-end title-wrap">
                    <v-icon size="22" left>mdi-map-marker-multiple</v-icon>
                    {{ language.diaChi }}
                  </div>
                  <v-row>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{
                        language.tinhThanh
                      }}</span>
                      <v-autocomplete
                        solo
                        flat
                        dense
                        class="mt-0"
                        :items="dsTinhThanh"
                        v-model="hocVien.tinhThanhId"
                        item-text="tenTinhThanh"
                        item-value="id"
                        @input="changeTinhThanh(hocVien.tinhThanhId)"
                      ></v-autocomplete>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{
                        language.quanHuyen
                      }}</span>
                      <v-autocomplete
                        solo
                        flat
                        dense
                        class="mt-0"
                        :items="dsQuanHuyen"
                        v-model="hocVien.quanHuyenId"
                        item-text="tenQuanHuyen"
                        item-value="id"
                        @input="changeQuanHuyen(hocVien.quanHuyenId)"
                      ></v-autocomplete>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{ language.xaPhuong }}</span>
                      <v-autocomplete
                        solo
                        flat
                        dense
                        class="mt-0"
                        :items="dsXaPhuong"
                        v-model="hocVien.xaPhuongId"
                        item-text="tenXaPhuong"
                        item-value="id"
                      ></v-autocomplete>
                    </v-col>
                    <v-col cols="12" class="mt-n2 py-0">
                      <span class="q-input-label">{{ language.soNha }}</span>
                      <v-text-field
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.diaChi"
                        clearable
                      ></v-text-field>
                    </v-col>
                  </v-row>
                </v-col>
                <v-col cols="12" class="mt-md-2">
                  <div class="d-flex align-end title-wrap">
                    <v-icon size="22" left>mdi-share-variant</v-icon>
                    {{ language.mangXaHoi }}
                  </div>
                  <v-row>
                    <v-col cols="12" md="4" class="pb-0 pr-md-1">
                      <span class="q-input-label">Facebook</span>
                      <v-text-field
                        prepend-inner-icon="mdi-facebook"
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.linkFaceBook"
                        hide-details
                      ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4" class="pb-0 pr-md-1">
                      <span class="q-input-label">Skype</span>
                      <v-text-field
                        prepend-inner-icon="mdi-skype"
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.linkSkype"
                        hide-details
                      ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4" class="pb-0">
                      <span class="q-input-label">Zalo</span>
                      <v-text-field
                        prepend-inner-icon="mdi-share-variant"
                        solo
                        flat
                        dense
                        class="mt-0"
                        v-model="hocVien.linkZalo"
                        hide-details
                      ></v-text-field>
                    </v-col>
                  </v-row>
                </v-col>
              </v-row>
            </v-card-text>
          </v-card>
          <v-card class="q-card-shadow rounded-lg mb-5">
            <v-card-title class="px-5 pt-4 pb-2">
              <span class="title-wrap">{{ language.thoiGianDiHoc }}</span>
            </v-card-title>
            <v-divider class="mx-5 grey lighten-2"></v-divider>
            <v-card-text class="px-4 pb-4">
              <table style="empty-cells: hide; color: #626262" cellpadding="1">
                <tr>
                  <th class="title-wrap pb-2" style="font-size: 15px">
                    {{ language.slot }}
                  </th>
                  <th
                    v-for="(item, index) in lichHocTrungTam"
                    :key="index"
                    style="
                      text-align: center;
                      font-size: 15px;
                      font-weight: 600;
                    "
                    class="pb-2"
                  >
                    {{ item.name }}
                  </th>
                </tr>
                <tr>
                  <td class="text-center pb-2" style="width: 130px">
                    {{ language.sang }}
                  </td>
                  <td
                    v-for="(item, index) in lichHocTrungTam"
                    :key="index"
                    style="vertical-align: middle; width: 130px"
                    class="text-center pb-2"
                  >
                    <v-checkbox
                      hide-details
                      color="blue"
                      class="mt-0 py-2 d-inline-block"
                      :value="getTrangThaiCaHoc(item.id, CA_SANG)"
                      @change="dangKyHocChanged($event, item.id, CA_SANG)"
                    ></v-checkbox>
                  </td>
                </tr>
                <tr>
                  <td class="text-center pb-2" style="width: 130px">Chiều</td>
                  <td
                    v-for="(item, index) in lichHocTrungTam"
                    :key="index"
                    style="
                      text-align: center;
                      vertical-align: middle;
                      width: 130px;
                    "
                    class="pb-2"
                  >
                    <v-checkbox
                      hide-details
                      color="blue"
                      class="mt-0 py-2 d-inline-block"
                      :value="getTrangThaiCaHoc(item.id, CA_CHIEU)"
                      @change="dangKyHocChanged($event, item.id, CA_CHIEU)"
                    ></v-checkbox>
                  </td>
                </tr>
                <tr>
                  <td class="text-center pb-2" style="width: 130px">Tối</td>
                  <td
                    v-for="(item, index) in lichHocTrungTam"
                    :key="index"
                    style="
                      text-align: center;
                      vertical-align: middle;
                      width: 130px;
                    "
                    class="pb-2"
                  >
                    <v-checkbox
                      hide-details
                      color="blue"
                      class="mt-0 py-2 d-inline-block"
                      :value="getTrangThaiCaHoc(item.id, CA_TOI)"
                      @change="dangKyHocChanged($event, item.id, CA_TOI)"
                    ></v-checkbox>
                  </td>
                </tr>
              </table>
            </v-card-text>
          </v-card>
          <v-row>
            <v-col cols="12" md="6" class="py-0">
              <v-card class="q-card-shadow rounded-lg">
                <v-card-title class="px-5 pt-5 pb-3">
                  <span class="title-wrap">{{ language.danhSachKhoaHoc }}</span>
                  <v-spacer></v-spacer>
                  <v-btn
                    class="bg-gradient--lightblue"
                    dark
                    depressed
                    @click="showModalThemSuaDangKyHoc(false, {})"
                  >
                    {{ language.themMoi }}
                  </v-btn>
                </v-card-title>
                <v-card-text class="px-5 pb-5">
                  <v-timeline dense class="timeline-trang-thai py-0">
                    <perfect-scrollbar class="courses--scroll">
                      <v-slide-x-transition group>
                        <v-timeline-item
                          v-for="(dangKyHoc, indexDKH) in danhSachDangKyHoc"
                          :key="indexDKH"
                          class="mb-3 mr-1 py-0"
                          small
                          fill-dot
                        >
                          <v-card class="rounded-lg" elevation="3">
                            <v-card-title class="pb-2 d-flex flex-nowrap">
                              {{
                                dangKyHoc.tenKhoaHoc ? dangKyHoc.tenKhoaHoc : ""
                              }}
                              <v-spacer></v-spacer>
                              <v-menu
                                bottom
                                left
                                transition="slide-y-transition"
                              >
                                <template v-slot:activator="{ on }">
                                  <v-btn
                                    color="white"
                                    light
                                    fab
                                    x-small
                                    depressed
                                    v-on="on"
                                  >
                                    <v-icon size="26"
                                      >mdi-dots-horizontal</v-icon
                                    >
                                  </v-btn>
                                </template>

                                <v-list nav width="120">
                                  <v-list-item
                                    @click="
                                      showModalThemSuaDangKyHoc(true, dangKyHoc)
                                    "
                                  >
                                    <v-list-item-title>{{
                                      language.chinhSua
                                    }}</v-list-item-title>
                                  </v-list-item>
                                  <v-list-item
                                    @click="confirmDelete(dangKyHoc)"
                                  >
                                    <v-list-item-title>{{
                                      language.xoa
                                    }}</v-list-item-title>
                                  </v-list-item>
                                </v-list>
                              </v-menu>
                            </v-card-title>
                            <v-card-text class="info-khoa-hoc">
                              <div>
                                {{ language.ngayDangKy }}
                                {{
                                  dangKyHoc.ngayDangKy
                                    ? formatDate(dangKyHoc.ngayDangKy)
                                    : "KXĐ"
                                }}
                              </div>
                              <div>
                                {{ language.goiHocPhi }}
                                {{
                                  dangKyHoc.giaGoiChuongTrinh
                                    ? dangKyHoc.giaGoiChuongTrinh
                                    : "KXĐ"
                                }}
                              </div>
                              <div>
                                {{ getTinhTrang(dangKyHoc) }}
                              </div>
                              <div>
                                <v-icon
                                  :color="
                                    dangKyHoc.isActive
                                      ? 'blue lighten-1'
                                      : 'grey'
                                  "
                                  >mdi-circle-medium</v-icon
                                >
                                <span
                                  :style="`color: ${
                                    dangKyHoc.isActive ? '#42A5F5;' : 'grey'
                                  }`"
                                >
                                  {{
                                    dangKyHoc.isActive
                                      ? language.daActive
                                      : language.chuaActive
                                  }}</span
                                >
                              </div>
                            </v-card-text>
                          </v-card>
                        </v-timeline-item>
                      </v-slide-x-transition>
                    </perfect-scrollbar>
                  </v-timeline>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" md="6" class="py-0">
              <v-card class="q-card-shadow rounded-lg">
                <v-card-title class="px-5 pt-5 pb-3">
                  <span class="title-wrap">
                    {{ language.danhSachTrangThai }}</span
                  >
                  <v-spacer></v-spacer>
                  <v-btn
                    class="bg-gradient--lightblue"
                    dark
                    depressed
                    @click="showModalThemSuaTrangThaiHocVien(false, {})"
                  >
                    {{ language.themMoi }}
                  </v-btn>
                </v-card-title>
                <v-card-text class="px-5">
                  <v-timeline dense class="timeline-trang-thai py-0">
                    <v-slide-x-transition group>
                      <v-timeline-item
                        v-for="(event, indexTT) in danhSachTrangThaiHocVien"
                        :key="indexTT"
                        class="mb-2 py-0"
                        small
                        fill-dot
                      >
                        <v-row justify="space-between">
                          <v-col cols="5" class="d-flex align-center"
                            ><div class="info-trang-thai">
                              {{
                                event.trangThai
                                  ? event.trangThai.tenTrangThai
                                  : language.koXacDinh
                              }}
                            </div></v-col
                          >
                          <v-col
                            class="d-flex align-center justify-end"
                            cols="4"
                            ><v-chip
                              label
                              dark
                              class="info-trang-thai bg-gradient--lightblue"
                            >
                              {{
                                event.ngayTao
                                  ? formatDate(event.ngayTao)
                                  : language.koXacDinh
                              }}
                            </v-chip></v-col
                          >
                          <v-col
                            class="d-flex align-center justify-end"
                            cols="3"
                          >
                            <v-btn
                              fab
                              x-small
                              dark
                              depressed
                              @click="
                                showModalThemSuaTrangThaiHocVien(true, event)
                              "
                              class="bg-gradient--lightblue"
                            >
                              <v-icon small>edit</v-icon>
                            </v-btn>
                            <v-btn
                              fab
                              x-small
                              dark
                              depressed
                              class="bg-gradient--cherry ml-2"
                              @click="confirmDeleteTrangThaiHocVien(event)"
                            >
                              <v-icon small>delete</v-icon>
                            </v-btn>
                          </v-col>
                        </v-row>
                      </v-timeline-item>
                    </v-slide-x-transition>
                  </v-timeline>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="px-4 pb-4">
        <v-spacer></v-spacer>
        <v-btn
          class="bg-gradient--lightblue px-4"
          dark
          depressed
          @click.native="save"
          :loading="loading"
          >{{ isUpdate ? language.capNhat : language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
    <modal-them-sua-dang-ky-hoc
      ref="modalThemSuaDangKyHoc"
      @added="onDangKyHocAdded"
      @updated="onDangKyHocUpdated"
    ></modal-them-sua-dang-ky-hoc>
    <modal-them-sua-trang-thai-hoc-vien
      ref="modalThemSuaTrangThaiHocVien"
      @added="onTrangThaiHocVienAdded"
      @updated="onTrangThaiHocVienUpdated"
    ></modal-them-sua-trang-thai-hoc-vien>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteDangKyHoc"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmDeleteTrangThaiHocVien" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            @click.native="dialogConfirmDeleteTrangThaiHocVien = false"
            text
            >Hủy</v-btn
          >
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteTrangThaiHocVien"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { HocVienDTO } from "../../models/HocVienDTO";
import { DangKyHocDTO } from "../../models/DangKyHocDTO";
import ModalThemSuaDangKyHoc from "./ModalThemSuaDangKyHoc.vue";
import ModalThemSuaTrangThaiHocVien from "./ModalThemSuaTrangThaiHocVien.vue";
import HocVienApi from "../../apiResources/HocVienApi";
import { LichHocDTO } from "../../models/LichHocDTO";
import { TruongDaiHocDTO } from "../../models/TruongDaiHocDTO";
import { TinhThanhDTO } from "../../models/TinhThanhDTO";
import { QuanHuyenDTO } from "../../models/QuanHuyenDTO";
import { XaPhuongDTO } from "../../models/XaPhuongDTO";
import { LyDoHocVienThamGiaDTO } from "../../models/LyDoHocVienThamGiaDTO";
import TruongDaiHocApi, {
  GetTruongDaiHocParams,
} from "../../apiResources/TruongDaiHocApi";
import TinhThanhApi, {
  GetTinhThanhParams,
} from "../../apiResources/TinhThanhApi";
import QuanHuyenApi, {
  GetQuanHuyenParams,
} from "../../apiResources/QuanHuyenApi";
import XaPhuongApi, { GetXaPhuongParams } from "../../apiResources/XaPhuongApi";
import FileUploadApi from "../../apiResources/FileUploadApi";
import LichHocApi from "../../apiResources/LichHocApi";
import { TrangThaiHocVienDTO } from "../../models/TrangThaiHocVienDTO";

export default Vue.extend({
  components: {
    ModalThemSuaDangKyHoc,
    ModalThemSuaTrangThaiHocVien,
  },
  data() {
    return {
      language: this.$store.state.language().component.modalQuanLyHocVien,
      valid: false,
      CA_SANG: 1,
      CA_CHIEU: 2,
      CA_TOI: 3,
      dialog: false,
      loading: false,
      isUpdate: false,
      hocVien: {} as HocVienDTO,
      lichHocCaNhan: [] as LichHocDTO[],
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.modalQuanLyHocVien
            .thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien
            .trungTam,
          value: "trungTam.tenTrungTam",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien
            .tenKhoa,
          value: "tenKhoa",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien
            .ngayDangKy,
          value: "ngayDangKy",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien
            .goiChuongTrinh,
          value: "giaGoiChuongTrinh",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien
            .chinhThuc,
          value: "laChinhThuc",
          align: "center",
          sortable: false,
        },
        {
          text: "Online",
          value: "laOnline",
          align: "center",
          sortable: false,
        },
        { text: "Active", value: "isActive", align: "center", sortable: false },
      ],
      danhSachDangKyHoc: [] as DangKyHocDTO[],
      dangKyHocSelected: {} as DangKyHocDTO,
      tableHeaderTrangThaiHocVien: [
        {
          text: this.$store.state.language().component.modalQuanLyHocVien.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien.trangThai,
          value: "trangThai.tenTrangThai",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien.ngayTao,
          value: "ngayTao",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalQuanLyHocVien.ghiChu,
          value: "ghiChu",
          align: "center",
          sortable: false,
        },
      ],
      danhSachTrangThaiHocVien: [] as TrangThaiHocVienDTO[],
      trangThaiHocVienSelected: {} as TrangThaiHocVienDTO,
      dialogConfirmDeleteTrangThaiHocVien: false,
      dsTruongDaiHoc: [] as TruongDaiHocDTO[],
      dsTinhThanh: [] as TinhThanhDTO[],
      dsQuanHuyen: [] as QuanHuyenDTO[],
      dsXaPhuong: [] as XaPhuongDTO[],
      dsLyDoHVThamGia: [] as LyDoHocVienThamGiaDTO[],
      searchParamsTruongDaiHoc: { itemsPerPage: 0 } as GetTruongDaiHocParams,
      searchParamsTinhThanh: { itemsPerPage: 0 } as GetTinhThanhParams,
      searchParamsQuanHuyen: { itemsPerPage: 0 } as GetQuanHuyenParams,
      searchParamsXaPhuong: { itemsPerPage: 0 } as GetXaPhuongParams,
      searchTruongDaiHoc: "",
      HOST: process.env.VUE_APP_ROOT_API,
      lichHocTrungTam: [
        { id: 2, name: this.$store.state.language().component.modalQuanLyHocVien.thu2 },
        { id: 3, name: this.$store.state.language().component.modalQuanLyHocVien.thu3 },
        { id: 4, name: this.$store.state.language().component.modalQuanLyHocVien.thu4 },
        { id: 5, name: this.$store.state.language().component.modalQuanLyHocVien.thu5 },
        { id: 6, name: this.$store.state.language().component.modalQuanLyHocVien.thu6 },
        { id: 7, name: this.$store.state.language().component.modalQuanLyHocVien.thu7 },
      ] as any[],
      namDaiHoc: [
        { id: 1, name: 1 },
        { id: 2, name: 2 },
        { id: 3, name: 3 },
        { id: 4, name: 4 },
        { id: 5, name: 5 },
      ] as any[],
    };
  },
  methods: {
    show(isUpdate: boolean, id: any) {
      this.$validator.errors.clear();
      this.isUpdate = isUpdate;
      this.dialog = true;
      this.getDsTruongDaiHoc();
      this.getTinhThanh();
      if (isUpdate) {
        this.getHocVien(id);
        this.getLichHocCaNhan(id);
        this.getDanhSachDangKyHoc(id);
        this.getDanhSachTrangThaiHocVien(id);
      } else {
        this.hocVien = {} as HocVienDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getTinhTrang(item: DangKyHocDTO) {
      if (item) {
        let res = "";
        if (item.laChinhThuc) res = res + this.language.chinhThuc;
        else res = res + this.language.chuaChinhThuc;
        if (item.laOnline) res = res + " - Online";
        else res = res + " - Offline";
        return res;
      } else return "";
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    showModalThemSuaDangKyHoc(isUpdate: boolean, item: any) {
      let index = this.danhSachDangKyHoc.indexOf(item);
      (this.$refs.modalThemSuaDangKyHoc as any).show(isUpdate, item, index);
    },
    onDangKyHocAdded(dangKyHoc: any) {
      this.danhSachDangKyHoc.push(dangKyHoc);
    },
    onDangKyHocUpdated(dangKyHoc: any, index: number) {
      Vue.set(this.danhSachDangKyHoc, index, dangKyHoc);
    },
    showModalThemSuaTrangThaiHocVien(isUpdate: boolean, item: any) {
      let index = this.danhSachTrangThaiHocVien.indexOf(item);
      (this.$refs.modalThemSuaTrangThaiHocVien as any).show(
        isUpdate,
        item,
        index
      );
    },
    onTrangThaiHocVienAdded(trangThaiHocVien: any) {
      this.danhSachTrangThaiHocVien.push(trangThaiHocVien);
    },
    onTrangThaiHocVienUpdated(trangThaiHocVien: any, index: number) {
      Vue.set(this.danhSachTrangThaiHocVien, index, trangThaiHocVien);
    },
    getHocVien(hocVienId: number) {
      this.loading = true;
      HocVienApi.getHocVienById(hocVienId)
        .then((res) => {
          this.hocVien = res;
          this.dsLyDoHVThamGia = this.hocVien.lyDoHocVienThamGia;
          if (res.tinhThanhId) this.getQuanHuyen(res.tinhThanhId);
          if (res.quanHuyenId) this.getXaPhuong(res.quanHuyenId);
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDanhSachDangKyHoc(hocVienId: number) {
      HocVienApi.getDanhSachKhoaHocHocVien(hocVienId, { itemsPerPage: -1 })
        .then((res) => {
          this.danhSachDangKyHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDanhSachTrangThaiHocVien(hocVienId: number) {
      HocVienApi.getDanhSachTrangThaiHocVien(hocVienId, { itemsPerPage: -1 })
        .then((res) => {
          this.danhSachTrangThaiHocVien = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.hocVien.dangKyHoc = this.danhSachDangKyHoc;
          this.hocVien.lichHoc = this.lichHocCaNhan;
          this.hocVien.trangThaiHocVien = this.danhSachTrangThaiHocVien;
          if (this.isUpdate) {
            this.loading = true;
            HocVienApi.updateHocVien(this.hocVien.id, this.hocVien)
              .then((res) => {
                this.$emit("updated");
                this.$snotify.success(this.language.thatBai4);
                this.loading = false;
                this.hide();
              })
              .catch((res) => {
                this.$snotify.error(this.language.thatBai5);
                this.loading = false;
              });
          } else {
            this.loading = true;
            HocVienApi.createHocVien(this.hocVien)
              .then((res) => {
                this.$emit("updated");
                this.$snotify.success(this.language.thatBai6);
                this.loading = false;
                this.hide();
              })
              .catch((res) => {
                this.$snotify.error(this.language.thatBai7);
                this.loading = false;
              });
          }
        }
      });
    },
    confirmDelete(dangKyHoc: any): void {
      this.dialogConfirmDelete = true;
      this.dangKyHocSelected = dangKyHoc;
    },
    deleteDangKyHoc(): void {
      Vue.set(this.dangKyHocSelected, "isActive", false);
      this.dialogConfirmDelete = false;
    },
    confirmDeleteTrangThaiHocVien(trangThaiHocVien: any): void {
      this.dialogConfirmDeleteTrangThaiHocVien = true;
      this.trangThaiHocVienSelected = trangThaiHocVien;
    },
    deleteTrangThaiHocVien(): void {
      let index = this.danhSachTrangThaiHocVien.indexOf(
        this.trangThaiHocVienSelected
      );
      this.danhSachTrangThaiHocVien.splice(index, 1);
      this.dialogConfirmDeleteTrangThaiHocVien = false;
    },
    changePhoto(): void {
      this.loading = true;
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          this.hocVien.linkAnhCaNhan = res.key;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai8);
        });
    },
    changePhoto1(): void {
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile1") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          this.hocVien.linkAnhMatTruoc = res.key;
          this.$snotify.success(this.language.thatBai9);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai10);
        });
    },
    changePhoto2(): void {
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile2") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          this.hocVien.linkAnhMatSau = res.key;
          this.$snotify.success(this.language.thatBai11);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai12);
        });
    },
    getLichHocCaNhan(id: number) {
      LichHocApi.getLichHoc({ itemsPerPage: -1, hocVienId: id })
        .then((res) => {
          this.lichHocCaNhan = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai13);
        });
    },
    changeTinhThanh(id: number) {
      if (id !== undefined) {
        this.hocVien.quanHuyenId = undefined;
        this.hocVien.xaPhuongId = undefined;
        this.hocVien.tinhThanhId = id;
        this.getQuanHuyen(id);
      }
    },
    changeQuanHuyen(id: number) {
      if (id !== undefined) {
        this.hocVien.quanHuyenId = id;
        this.hocVien.xaPhuongId = null as any;
        this.getXaPhuong(id);
      }
    },
    getDsTruongDaiHoc() {
      TruongDaiHocApi.getTruongDaiHoc(this.searchParamsTruongDaiHoc)
        .then((res) => {
          this.dsTruongDaiHoc = res.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai14);
        });
    },
    getTinhThanh() {
      TinhThanhApi.getTinhThanh(this.searchParamsTinhThanh)
        .then((response) => {
          this.dsTinhThanh = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai15);
        });
    },
    getQuanHuyen(id: number) {
      this.searchParamsQuanHuyen.tinhThanhId = id;
      QuanHuyenApi.getQuanHuyen(this.searchParamsQuanHuyen)
        .then((response) => {
          this.dsQuanHuyen = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai16);
        });
    },
    getXaPhuong(id: number) {
      this.searchParamsXaPhuong.quanHuyenId = id;
      XaPhuongApi.getXaPhuong(this.searchParamsXaPhuong)
        .then((response) => {
          this.dsXaPhuong = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai16);
        });
    },
    getTrangThaiCaHoc(thu: number, ca: number) {
      for (let i = 0; i < this.lichHocCaNhan.length; i++) {
        if (
          this.lichHocCaNhan[i].thu === thu &&
          this.lichHocCaNhan[i].ca === ca
        ) {
          return true;
        }
      }
      return false;
    },
    dangKyHocChanged(checked: any, thu: number, ca: number) {
      //console.log(checked, thu, ca);
      let daDangKyRoi = false;
      let index = -1;
      for (let i = 0; i < this.lichHocCaNhan.length; i++) {
        if (
          this.lichHocCaNhan[i].thu === thu &&
          this.lichHocCaNhan[i].ca === ca
        ) {
          daDangKyRoi = true;
          index = i;
          break;
        }
      }
      if (!daDangKyRoi) {
        this.lichHocCaNhan.push({
          thu: thu,
          ca: ca,
        } as LichHocDTO);
      } else {
        this.lichHocCaNhan.splice(index, 1);
      }
    },
    onTaiKhoanChanged(account: any) {
      if (!this.isUpdate) {
        this.hocVien.email = account;
      }
    },
  },
});
</script>
<style>
.q-btn {
  box-shadow: none !important;
  background: linear-gradient(#34b9e5, #0089dc);
}
.title-wrap {
  font-size: 16px;
  color: #626262;
  font-weight: 600;
}
.info-trang-thai {
  font-size: 16px;
  color: #292929;
}
.info-khoa-hoc {
  font-size: 16px;
  line-height: 24px;
}
.info-khoa-hoc div {
  color: #292929;
}
.timeline-trang-thai:not(.v-timeline--reverse):before {
  left: 15px !important;
  background-color: skyblue;
}
.timeline-trang-thai .v-timeline-item__body {
  max-width: calc(100% - 30px);
}
.timeline-trang-thai .v-timeline-item__divider {
  min-width: 32px;
  margin-right: 12px;
}
.timeline-trang-thai .v-timeline-item__dot--small {
  height: 20px;
  width: 20px;
}
.timeline-trang-thai .v-timeline-item--fill-dot .v-timeline-item__inner-dot {
  background: linear-gradient(#34b9e5, #0089dc);
}
.courses--scroll {
  max-height: 360px;
  overflow: auto;
}
</style>
