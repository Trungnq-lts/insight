<template>
  <v-container style="max-width: 1200px" class="pa-0">
    <h2 class="text-center mt-5">Đăng ký tuyển sinh</h2>
    <v-form v-model="valid" scope="frmAddEdit">
      <v-card flat>
        <v-card-title class="px-5 pt-4 pb-2">
          <span class="title-wrap"> Thông tin cá nhân </span>
        </v-card-title>
        <v-divider class="mx-5 grey lighten-2"></v-divider>
        <v-card-text class="px-5">
          <v-row class="wrapper-filters">
            <v-col cols="12" class="d-flex align-end mb-3 pt-2">
              <v-avatar rounded="lg" size="112" class="avatar-border mr-5">
                <v-img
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
                {{ hocVien.linkAnhCaNhan ? "Thay đổi ảnh" : "Thêm ảnh" }}
              </v-btn>
            </v-col>
            <v-col cols="12" md="6" class="mt-n2 py-0">
              <span class="q-input-label">Họ tên</span>
              <v-text-field
                solo
                flat
                dense
                class="mt-0"
                v-model="hocVien.hoTen"
                :error-messages="errors.collect('Họ tên', 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                data-vv-name="Họ tên"
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="6" class="mt-n2 py-0">
              <span class="q-input-label">Ngày sinh</span>
              <v-datepicker
                solo
                flat
                dense
                class="datepicker-input"
                v-model="hocVien.ngaySinh"
              ></v-datepicker>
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
              <span class="q-input-label">Số điện thoại</span>
              <v-text-field
                solo
                flat
                dense
                class="mt-0"
                v-model="hocVien.sdt"
                :error-messages="errors.collect('Số điện thoại', 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                data-vv-name="Số điện thoại"
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="6" class="py-0">
              <div class="mb-4 d-flex align-center title-wrap">
                <v-icon size="22" left>mdi-map-marker</v-icon> Địa chỉ
              </div>
              <v-row>
                <v-col cols="12" class="mt-n2 py-0">
                  <span class="q-input-label">Tỉnh thành</span>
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
                  <span class="q-input-label">Quận huyện</span>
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
                  <span class="q-input-label">Xã phường</span>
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
                  <span class="q-input-label">Số nhà</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="hocVien.diaChi"
                    clearable
                    hide-details
                  ></v-text-field>
                </v-col>
              </v-row>
            </v-col>
            <v-col cols="12" md="6" class="py-0">
              <div class="mb-4 d-flex align-end title-wrap">
                <v-icon size="22" left>mdi-school</v-icon> Học vấn
              </div>
              <v-row>
                <v-col cols="12" class="mt-n2 py-0"> </v-col>
                <v-col cols="12" class="mt-n2 py-0">
                  <span class="q-input-label">Trường CĐ / ĐH</span>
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
                  <span class="q-input-label">Khoa (Ngành)</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="hocVien.tenKhoa"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" class="mt-n2 py-0">
                  <span class="q-input-label">Năm thứ</span>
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
                  <span class="q-input-label">Biết đến Lotus Academy qua</span>
                  <div class="d-block d-md-flex">
                    <v-checkbox
                      color="blue"
                      label="Facebook"
                      class="mt-1 mr-2"
                      v-model="hocVien.bietQuaFaceBook"
                      hide-details
                    ></v-checkbox>
                    <v-checkbox
                      color="blue"
                      label="Website"
                      class="mt-1 mr-2"
                      v-model="hocVien.bietQuaWeb"
                      hide-details
                    ></v-checkbox>
                    <v-checkbox
                      color="blue"
                      v-model="hocVien.bietQuaGioiThieu"
                      class="mt-1 mr-2"
                      label="Người giới thiệu"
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
                      placeholder="Tên người giới thiệu"
                    ></v-text-field>
                  </template>
                </v-col>
              </v-row>
            </v-col>
            <v-col cols="12" class="mt-2">
              <div class="d-flex align-end title-wrap">
                <v-icon size="22" left>mdi-share-variant</v-icon> Mạng xã hội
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
      <v-card flat>
        <v-card-title class="px-5 pt-4 pb-2">
          <span class="title-wrap"> Khóa học </span>
        </v-card-title>
        <v-divider class="mx-5 grey lighten-2"></v-divider>
        <v-card-text class="pa-5 pb-0">
          <v-row class="wrapper-filters">
            <v-col cols="12" class="mt-n2 py-0">
              <span class="q-input-label">Chọn khóa học</span>
              <v-autocomplete
                solo
                flat
                dense
                class="mt-0"
                :items="danhSachKhoaHoc"
                item-text="tenKhoa"
                item-value="id"
                v-model="dangKyHoc.khoaHocId"
                clearable
                :error-messages="errors.collect('Khóa học', 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                data-vv-name="Khóa học"
              ></v-autocomplete>
            </v-col>
            <!-- <template v-if="dsGoiKhoaHoc && dsGoiKhoaHoc.length !== 0">
              <v-col cols="12" md="6" class="py-0">
                <v-radio-group
                  class="mt-0"
                  v-model="dangKyHoc.giaGoiChuongTrinh"
                  :error-messages="errors.collect('Gói học phí', 'frmAddEdit')"
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  data-vv-name="Gói học phí"
                  hide-details
                >
                  <template v-slot:label>
                    <span class="title-wrap"> Gói học phí </span>
                  </template>
                  <div v-for="(goi, iGoi) in dsGoiKhoaHoc" :key="iGoi">
                    <v-radio class="mt-2 mb-0" :value="goi.giaThanh">
                      <template v-slot:label>
                        <span class="ten-khoa-hoc">{{
                          goi.goiChuongTrinh ? formatTenGoi(goi) : ""
                        }}</span>
                      </template>
                    </v-radio>
                    <template v-if="goi.moTa">
                      <template v-if="!goi.showMoTa">
                        <a
                          class="ml-8"
                          style="font-size: 15px"
                          @click="showMoTaGoiHoc(goi)"
                        >
                          Xem mô tả
                        </a>
                      </template>
                      <template v-else>
                        <span class="ml-8 motakhoahoc" v-html="goi.moTa"></span>
                      </template>
                    </template>
                  </div>
                </v-radio-group>
              </v-col>
              <v-col cols="12" md="6" class="pt-md-0 pb-0">
                <v-radio-group
                  class="ma-0 pa-0"
                  hide-detailss
                  v-model="dangKyHoc.laOnline"
                  :error-messages="
                    errors.collect('Hình thức học', 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  data-vv-name="Hình thức học"
                  @change="deleteLichHoc"
                >
                  <template v-slot:label>
                    <span class="title-wrap"> Hình thức </span>
                  </template>
                  <v-radio
                    v-if="dangKyHoc.khoaHocId !== 12"
                    label="Online"
                    :value="true"
                  ></v-radio>
                  <v-radio label="Tại trung tâm" :value="false"></v-radio>
                </v-radio-group>
              </v-col>
            </template> -->
          </v-row>
        </v-card-text>
      </v-card>
      <!-- <v-card flat>
        <v-card-title class="px-5 pt-4 pb-2">
          <span class="title-wrap">
            Thời gian đi học (Tối thiểu 4 ca/tuần):
          </span>
        </v-card-title>
        <v-divider class="mx-5 grey lighten-2"></v-divider>
        <v-card-text class="pa-4 pt-5">
          <table style="empty-cells: hide; color: #626262" cellpadding="1">
            <tr>
              <th class="title-wrap pb-2" style="font-size: 15px">Buổi</th>
              <th
                v-for="(item, index) in lichHocTrungTam"
                :key="index"
                style="text-align: center; font-size: 15px; font-weight: 600"
                class="pb-2"
              >
                {{ item.name }}
              </th>
            </tr>
            <tr>
              <td class="text-center pb-2" style="width: 14vw">Sáng</td>
              <td
                v-for="(item, index) in lichHocTrungTam"
                :key="index"
                style="vertical-align: middle; width: 14vw"
                class="text-center pb-2"
              >
                <v-simple-checkbox
                  color="blue"
                  class="py-2 d-inline-block"
                  :value="getTrangThaiCaHoc(item.id, CA_SANG)"
                  @input="dangKyHocChanged($event, item.id, CA_SANG)"
                ></v-simple-checkbox>
              </td>
            </tr>
            <tr>
              <td class="text-center pb-2" style="width: 14vw">Chiều</td>
              <td
                v-for="(item, index) in lichHocTrungTam"
                :key="index"
                style="text-align: center; vertical-align: middle; width: 14vw"
                class="pb-2"
              >
                <v-simple-checkbox
                  color="blue"
                  class="py-2 d-inline-block"
                  :value="getTrangThaiCaHoc(item.id, CA_CHIEU)"
                  @input="dangKyHocChanged($event, item.id, CA_CHIEU)"
                ></v-simple-checkbox>
              </td>
            </tr>
            <tr>
              <td class="text-center pb-2" style="width: 14vw">Tối</td>
              <td
                v-for="(item, index) in lichHocTrungTam"
                :key="index"
                style="text-align: center; vertical-align: middle; width: 14vw"
                class="pb-2"
              >
                <v-simple-checkbox
                  color="blue"
                  class="py-2 d-inline-block"
                  :value="getTrangThaiCaHoc(item.id, CA_TOI)"
                  @input="dangKyHocChanged($event, item.id, CA_TOI)"
                ></v-simple-checkbox>
              </td>
            </tr>
          </table>
        </v-card-text>
      </v-card> -->
    </v-form>
    <v-card-actions class="d-flex justify-center py-0 my-5">
      <v-btn
        width="150"
        depressed
        dark
        height="39"
        :loading="loading"
        class="bg-gradient--lightblue rounded-lg"
        @click="save"
      >
        Gửi thông tin
      </v-btn>
    </v-card-actions>
    <v-dialog v-model="dialogThanhCong" max-width="390" persistent>
      <v-card>
        <v-card-title> Bạn đã đăng ký thành công </v-card-title>
        <v-card-text>
          Chúng tôi sẽ liên lạc lại với bạn trong vòng 03 ngày để bạn có thể bắt
          đầu chương trình học của mình!
        </v-card-text>
        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn
            color="primary"
            depressed
            outlined
            class="px-4"
            href="http://lotusacademy.edu.vn/"
          >
            Quay về trang chủ
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import HocVienApi from "@/apiResources/HocVienApi";
import FileUploadApi from "@/apiResources/FileUploadApi";
import TinhThanhApi, { GetTinhThanhParams } from "@/apiResources/TinhThanhApi";
import QuanHuyenApi, { GetQuanHuyenParams } from "@/apiResources/QuanHuyenApi";
import XaPhuongApi, { GetXaPhuongParams } from "@/apiResources/XaPhuongApi";
import KhoaHocApi, { GetKhoaHocParams } from "../../apiResources/KhoaHocApi";
import GoiKhoaHocApi from "../../apiResources/GoiKhoaHocApi";
import LyDoThamGiaApi from "../../apiResources/LyDoThamGiaApi";
import TruongDaiHocApi, {
  GetTruongDaiHocParams,
} from "@/apiResources/TruongDaiHocApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import { TruongDaiHocDTO } from "@/models/TruongDaiHocDTO";
import { LichHocDTO } from "@/models/LichHocDTO";
import { TinhThanhDTO } from "@/models/TinhThanhDTO";
import { QuanHuyenDTO } from "@/models/QuanHuyenDTO";
import { XaPhuongDTO } from "@/models/XaPhuongDTO";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import { DangKyHocDTO } from "../../models/DangKyHocDTO";
import { DangHocDTO } from "../../models/DangHocDTO";
import { LyDoThamGiaDTO } from "../../models/LyDoThamGiaDTO";
import { LyDoHocVienThamGiaDTO } from "../../models/LyDoHocVienThamGiaDTO";
import { GoiKhoaHocDTO } from "../../models/GoiKhoaHocDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      valid: false,
      CA_SANG: 1,
      CA_CHIEU: 2,
      CA_TOI: 3,
      hocVien: { quanHuyenId: undefined, linkAnhCaNhan: "" } as HocVienDTO,
      dangKyHoc: {} as DangKyHocDTO,
      dsDangKyHoc: [] as DangKyHocDTO[],
      checkbox: false,
      id: 0 as number,
      dialogThanhCong: false,
      lichHocCaNhan: [] as LichHocDTO[],
      dsTruongDaiHoc: [] as TruongDaiHocDTO[],
      dsTinhThanh: [] as TinhThanhDTO[],
      dsQuanHuyen: [] as QuanHuyenDTO[],
      dsXaPhuong: [] as XaPhuongDTO[],
      danhSachKhoaHoc: [] as KhoaHocDTO[],
      danhSachDangHoc: [] as DangHocDTO[],
      dsLyDo: [] as LyDoThamGiaDTO[],
      lyDoHocVienThamGia: {} as LyDoHocVienThamGiaDTO,
      dsLyDoHocVienThamGia: [] as LyDoHocVienThamGiaDTO[],
      searchParamsTruongDaiHoc: { itemsPerPage: 0 } as GetTruongDaiHocParams,
      searchParamsTinhThanh: { itemsPerPage: 0 } as GetTinhThanhParams,
      searchParamsQuanHuyen: { itemsPerPage: 0 } as GetQuanHuyenParams,
      searchParamsXaPhuong: { itemsPerPage: 0 } as GetXaPhuongParams,
      searchTruongDaiHoc: "",
      HOST: process.env.VUE_APP_ROOT_API,
      lichHocTrungTam: [
        { id: 2, name: "Thứ 2" },
        { id: 3, name: "Thứ 3" },
        { id: 4, name: "Thứ 4" },
        { id: 5, name: "Thứ 5" },
        { id: 6, name: "Thứ 6" },
        { id: 7, name: "Thứ 7" },
        { id: 8, name: "CN" },
      ] as any[],
      namDaiHoc: [
        { id: 1, name: 1 },
        { id: 2, name: 2 },
        { id: 3, name: 3 },
        { id: 4, name: 4 },
        { id: 5, name: 5 },
      ] as any[],
      loading: false,
      loadingImage: false,
      dsGoiKhoaHoc: [] as GoiKhoaHocDTO[],
    };
  },
  created() {
    this.getDsTruongDaiHoc();
    this.getTinhThanh();
    this.getDanhSachKhoaHoc();
    // this.getDanhSachLyDoThamGia();
  },
  methods: {
    // showMoTaGoiHoc(goi: GoiKhoaHocDTO) {
    //   Vue.set(goi, "showMoTa", true);
    // },
    // onChangedKhoaHoc() {
    //   if (this.dsGoiKhoaHoc.length !== 0) {
    //     this.dangKyHoc.giaGoiChuongTrinh = this.dsGoiKhoaHoc[0].giaThanh;
    //   }
    //   this.lichHocCaNhan = [];
    // },
    // formatCurrency(amount: number) {
    //   let ans = new Intl.NumberFormat("vi-VI", {
    //     style: "currency",
    //     currency: "VND",
    //   });
    //   return ans.format(amount);
    // },
    // formatTenGoi(goi: GoiKhoaHocDTO) {
    //   return goi.goiChuongTrinh
    //     ? goi.goiChuongTrinh.tenGoiChuongTrinh +
    //         " · Giá: " +
    //         this.formatCurrency(goi.giaThanh)
    //     : "";
    // },
    // showThu7(item: any) {
    //   if (this.dangKyHoc.khoaHocId !== 12 && item.id === 8) {
    //     return false;
    //   } else if (this.dangKyHoc.khoaHocId == 12) {
    //     if (item.id === 7) return true;
    //   } else if (this.dangKyHoc.laChinhThuc && this.dangKyHoc.laOnline) {
    //     if (item.id === 7) return true;
    //   } else if (this.dangKyHoc.laChinhThuc && !this.dangKyHoc.laOnline) {
    //     if (item.id === 7) return false;
    //   } else if (!this.dangKyHoc.laChinhThuc && this.dangKyHoc.laOnline) {
    //     if (item.id === 7) return false;
    //   } else if (!this.dangKyHoc.laChinhThuc && !this.dangKyHoc.laOnline) {
    //     if (item.id === 7) return false;
    //   }
    //   return true;
    // },
    // disableCheckbox(item: any) {
    //   if (this.dangKyHoc.laChinhThuc && this.dangKyHoc.laOnline) {
    //     if (this.dangKyHoc.khoaHocId !== 12 && item.id === 7) return false;
    //     else return true;
    //   } else if (this.dangKyHoc.laChinhThuc && !this.dangKyHoc.laOnline) {
    //     if (this.dangKyHoc.khoaHocId !== 12 && item.id === 7) return true;
    //     else return false;
    //   } else if (
    //     this.dangKyHoc.khoaHocId !== 12 &&
    //     !this.dangKyHoc.laChinhThuc &&
    //     this.dangKyHoc.laOnline
    //   ) {
    //     return true;
    //   } else if (!this.dangKyHoc.laChinhThuc && !this.dangKyHoc.laOnline) {
    //     if (this.dangKyHoc.khoaHocId !== 12 && item.id === 7) return true;
    //     else return false;
    //   }
    //   return false;
    // },
    // deleteLichHoc() {
    //   this.lichHocCaNhan = [];
    // },
    // getTrangThaiCaHoc(thu: number, ca: number) {
    //   for (let i = 0; i < this.lichHocCaNhan.length; i++) {
    //     if (
    //       this.lichHocCaNhan[i].thu === thu &&
    //       this.lichHocCaNhan[i].ca === ca
    //     ) {
    //       return true;
    //     }
    //   }
    //   return false;
    // },
    // dangKyHocChanged(checked: any, thu: number, ca: number) {
    //   let daDangKyRoi = false;
    //   let index = -1;
    //   for (let i = 0; i < this.lichHocCaNhan.length; i++) {
    //     if (
    //       this.lichHocCaNhan[i].thu === thu &&
    //       this.lichHocCaNhan[i].ca === ca
    //     ) {
    //       daDangKyRoi = true;
    //       index = i;
    //       break;
    //     }
    //   }
    //   if (!daDangKyRoi) {
    //     this.lichHocCaNhan.push({
    //       thu: thu,
    //       ca: ca,
    //     } as LichHocDTO);
    //   } else {
    //     this.lichHocCaNhan.splice(index, 1);
    //   }
    // },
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
          this.$snotify.error("Lấy dữ liệu trường học thất bại!");
        });
    },
    getTinhThanh() {
      TinhThanhApi.getTinhThanh(this.searchParamsTinhThanh)
        .then((response) => {
          this.dsTinhThanh = response.data;
        })
        .catch((err) => {
          this.$snotify.error("Lấy dữ liệu tỉnh thành thất bại!");
        });
    },
    getQuanHuyen(id: number) {
      this.searchParamsQuanHuyen.tinhThanhId = id;
      QuanHuyenApi.getQuanHuyen(this.searchParamsQuanHuyen)
        .then((response) => {
          this.dsQuanHuyen = response.data;
        })
        .catch((err) => {
          this.$snotify.error("Lấy dữ liệu quận huyện thất bại!");
        });
    },
    getXaPhuong(id: number) {
      this.searchParamsXaPhuong.quanHuyenId = id;
      XaPhuongApi.getXaPhuong(this.searchParamsXaPhuong)
        .then((response) => {
          this.dsXaPhuong = response.data;
        })
        .catch((err) => {
          this.$snotify.error("Lấy dữ liệu xã phường thất bại!");
        });
    },
    getDanhSachKhoaHoc() {
      KhoaHocApi.getKhoaHoc({
        itemsPerPage: -1,
        hienThiTrongDangKy: true,
      } as GetKhoaHocParams)
        .then((res) => {
          this.danhSachKhoaHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error("Lấy danh sách khóa học thất bại!");
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (
            this.hocVien.bietQuaGioiThieu == true &&
            (this.hocVien.tenNguoiGioiThieu == null ||
              this.hocVien.tenNguoiGioiThieu.trim() == "")
          )
            this.$snotify.error("Vui lòng điền tên người giới thiệu!");
          else {
            this.dsDangKyHoc.push(this.dangKyHoc);
            this.hocVien.dangKyHoc = this.dsDangKyHoc;
            this.loading = true;
            HocVienApi.tuyenSinhHocVien(this.hocVien)
              .then((res) => {
                this.dialogThanhCong = true;
                this.loading = false;
              })
              .catch((err) => {
                this.loading = false;
                if (err.response && err.response.data) {
                  this.$snotify.error(err.response.data.join(";"));
                } else {
                  this.$snotify.error("Đăng ký thất bại!");
                }
              });
          }
        } else this.$snotify.error("Vui lòng điền đủ thông tin!");
      });
    },
    changePhoto(): void {
      var formData = new FormData();
      let image = (document.getElementById("inpFile") as any).value;
      if (
        image
          .toLowerCase()
          .match(
            /(\.jpg|\.png|\.JPG|\.PNG|\.jpeg|\.JPEG|\.svg|\.SVG|\.gif|\.GIF)$/
          )
      ) {
        let inpFile = document.querySelector("#inpFile") as any;
        if (inpFile.files[0].size > 1024 * 1024) {
          this.$snotify.error("File upload lớn hơn 1 MB!");
        } else {
          formData.append("img", inpFile.files[0]);
          inpFile.value = null;
          this.loading = true;
          FileUploadApi.upload(formData)
            .then((res) => {
              this.hocVien.linkAnhCaNhan = res.key;
              this.loading = false;
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error("Upload ảnh thất bại!");
            });
        }
      } else {
        this.$snotify.error("File upload không hợp lệ!");
      }
    },
  },
});
</script>
<style>
.batBuoc {
  color: red;
}
.motakhoahoc {
  font-size: 15px;
  color: #576871;
}
.ten-khoa-hoc {
  font-size: 16px;
  color: #0e141e;
}
.title-wrap {
  font-size: 16px;
  color: #626262;
  font-weight: 600;
}
</style>