<template>
  <v-container class="thongtincanhan-page px-1 px-md-2 py-1">
    <v-card class="mt-3">
      <v-card-text class="pb-0">
        <v-layout row wrap>
          <v-flex xs12 class="d-flex justify-center">
            <p
              class="mb-0 mb-md-9 mt-3"
              style="font-size: 22px; font-weight: bold; color: #050505"
            >
              {{ language.title }}
            </p>
          </v-flex>
          <v-layout row nowrap>
            <v-flex md3 xs12 class="text-center my-4 mt-md-3 pr-md-2">
              <v-tooltip bottom>
                <template v-slot:activator="{ on }">
                  <v-img
                    v-on="on"
                    class="grey lighten-2"
                    :src="
                      HOST + '/api/fileupload/download/' + hocVien.linkAnhCaNhan
                    "
                    @click="$refs.inpFile.click()"
                    aspect-ratio="0.75"
                    contain
                  ></v-img>
                </template>
                <span> {{ language.thayAnhDaiDien }}</span>
              </v-tooltip>
              <input
                type="file"
                accept="image/*"
                style="display: none"
                ref="inpFile"
                id="inpFile"
                @change="changePhoto"
              />
            </v-flex>
            <v-flex md9 xs12>
              <v-form v-model="valid" scope="frmAddEdit">
                <v-layout row wrap>
                  <v-flex xs12 md4>
                    <v-text-field
                      v-model="hocVien.hoTen"
                      :label="language.label"
                      :error-messages="
                        errors.collect(language.label2, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.label2"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md4>
                    <v-datepicker
                      v-model="hocVien.ngaySinh"
                      :error-messages="
                        errors.collect(language.ngaySinh, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.ngaySinh"
                      :label="language.ngaySinh2"
                    ></v-datepicker>
                  </v-flex>
                  <v-flex xs12 md4 class="mt-0">
                    <v-text-field
                      v-model="hocVien.sdt"
                      :label="language.sdt2"
                      :error-messages="
                        errors.collect(language.sdt, 'frmAddEdit')
                      "
                      v-validate="'required|min: 9'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.sdt"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md6>
                    <v-autocomplete
                      :label="language.dhcd"
                      v-model="hocVien.truongDaiHocId"
                      :search-input.sync="searchTruongDaiHoc"
                      :items="dsTruongDaiHoc"
                      item-text="tenTruongDaiHoc"
                      item-value="id"
                      :error-messages="
                        errors.collect(language.truongDaiHoc, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.truongDaiHoc"
                      clearable
                    ></v-autocomplete>
                  </v-flex>
                  <v-flex xs12 md4>
                    <v-text-field
                      v-model="hocVien.tenKhoa"
                      :label="language.tenKhoa"
                      clearable
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md2>
                    <v-autocomplete
                      v-model="hocVien.namThu"
                      :items="namDaiHoc"
                      item-text="name"
                      item-value="id"
                      :label="language.namThu"
                    ></v-autocomplete>
                  </v-flex>
                  <!-- <v-flex xs12 md4>
                    <v-text-field
                      v-model="hocVien.cmtnd"
                      label="Số CMTND/TCCCD (*)"
                      :error-messages="errors.collect('CMTND', 'frmAddEdit')"
                      v-validate="'required|min: 9'"
                      data-vv-scope="frmAddEdit"
                      data-vv-name="CMTND"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md4 class="text-center pb-5">
                    Tải ảnh mặt trước/sau
                    <br />
                    <v-icon v-if="hocVien.linkAnhMatTruoc" small color="success" class="mr-1">check</v-icon>
                    <v-icon v-else small color="error" class="mr-1">error</v-icon>
                    <v-menu open-on-hover :close-on-content-click="false" offset-y bottom>
                      <template v-slot:activator="{ on }">
                        <a v-on="on" @click="$refs.inpFile1.click()">mặt trước</a>
                      </template>
                      <img
                        style="max-width: 500px"
                        :src="HOST + '/api/fileupload/download/' + hocVien.linkAnhMatTruoc"
                      />
                    </v-menu>/
                    <input
                      type="file"
                      accept="image/*"
                      style="display:none;"
                      ref="inpFile1"
                      id="inpFile1"
                      @change="changePhoto1"
                    />

                    <v-icon v-if="hocVien.linkAnhMatSau" small color="success" class="mr-1">check</v-icon>
                    <v-icon v-else small color="error" class="mr-1">error</v-icon>
                    <v-menu open-on-hover :close-on-content-click="false" offset-y bottom>
                      <template v-slot:activator="{ on }">
                        <a v-on="on" @click="$refs.inpFile2.click()">mặt sau</a>
                      </template>
                      <img
                        style="max-width: 500px"
                        :src="HOST + '/api/fileupload/download/' + hocVien.linkAnhMatSau"
                      />
                    </v-menu>
                    <input
                      type="file"
                      accept="image/*"
                      style="display:none;"
                      ref="inpFile2"
                      id="inpFile2"
                      @change="changePhoto2"
                    />
                  </v-flex>-->
                  <v-flex xs12 md6>
                    <v-text-field
                      v-model="hocVien.email"
                      :error-messages="
                        errors.collect(language.email, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.email"
                      :label="language.diaChiEmail"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md6>
                    <v-text-field
                      v-model="hocVien.linkFaceBook"
                      :label="language.linkFB"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md6>
                    <v-text-field
                      v-model="hocVien.linkSkype"
                      label="Skype"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md6>
                    <v-text-field
                      v-model="hocVien.linkZalo"
                      label="Zalo"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 md3>
                    <v-autocomplete
                      :items="dsTinhThanh"
                      v-model="hocVien.tinhThanhId"
                      :label="language.tinhThanh"
                      item-text="tenTinhThanh"
                      item-value="id"
                      @input="changeTinhThanh(hocVien.tinhThanhId)"
                      clearable
                      :error-messages="
                        errors.collect(language.tinhThanh, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.tinhThanh"
                    ></v-autocomplete>
                  </v-flex>
                  <v-flex xs12 md3>
                    <v-autocomplete
                      :items="dsQuanHuyen"
                      v-model="hocVien.quanHuyenId"
                      :label="language.quanHuyen"
                      item-text="tenQuanHuyen"
                      item-value="id"
                      @input="changeQuanHuyen(hocVien.quanHuyenId)"
                      clearable
                      :error-messages="
                        errors.collect(language.quanHuyen, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.quanHuyen"
                    ></v-autocomplete>
                  </v-flex>
                  <v-flex xs12 md3>
                    <v-autocomplete
                      :items="dsXaPhuong"
                      v-model="hocVien.xaPhuongId"
                      :label="language.xa"
                      item-text="tenXaPhuong"
                      item-value="id"
                      clearable
                      :error-messages="
                        errors.collect(language.xa, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.xa"
                    ></v-autocomplete>
                  </v-flex>
                  <v-flex xs12 md3>
                    <v-text-field
                      v-model="hocVien.diaChi"
                      :label="language.soNha"
                    ></v-text-field>
                  </v-flex>
                  <v-flex xs12 class="py-0 pl-md-2">
                    <h4>{{ language.where }}</h4>
                  </v-flex>
                  <v-flex xs12 md2 class="pb-3">
                    <v-checkbox
                      class="mt-0"
                      label="FaceBook"
                      hide-details
                      v-model="hocVien.bietQuaFaceBook"
                    ></v-checkbox>
                  </v-flex>
                  <v-flex xs12 md2 class="pb-3">
                    <v-checkbox
                      class="mt-0"
                      label="Website"
                      hide-details
                      v-model="hocVien.bietQuaWeb"
                    ></v-checkbox>
                  </v-flex>
                  <v-flex xs12 md3 class="pb-3">
                    <v-checkbox
                      hide-details
                      class="mt-0"
                      v-model="hocVien.bietQuaGioiThieu"
                      :label="language.intro"
                    ></v-checkbox>
                  </v-flex>
                  <v-flex xs12 md5 class="pb-2">
                    <v-text-field
                      v-model="hocVien.tenNguoiGioiThieu"
                      v-if="hocVien.bietQuaGioiThieu"
                      :label="language.introer"
                      hide-details
                      class="mt-md-0"
                    ></v-text-field>
                  </v-flex>
                </v-layout>
              </v-form>
            </v-flex>
          </v-layout>
          <v-flex xs12>
            <p class="mt-3" style="font-size: 16px">
              <b>{{ language.thoiGianDiHoc }}</b>
              {{ language.damBao }}
            </p>
            <table style="empty-cells: hide" cellpadding="1">
              <tr>
                <th>{{ language.slot }}</th>
                <th
                  v-for="(item, index) in lichHocTrungTam"
                  :key="index"
                  style="text-align: center"
                >
                  {{ item.name }}
                </th>
              </tr>
              <tr>
                <td class="text-center">{{ language.sang }}</td>
                <td
                  v-for="(item, index) in lichHocTrungTam"
                  :key="index"
                  style="vertical-align: middle"
                  class="text-center"
                >
                  <v-checkbox
                    hide-details
                    class="mt-0 py-2 d-inline-block"
                    :value="getTrangThaiCaHoc(item.id, CA_SANG)"
                    @change="dangKyHocChanged($event, item.id, CA_SANG)"
                  ></v-checkbox>
                </td>
              </tr>
              <tr>
                <td class="text-center">{{ language.chieu }}</td>
                <td
                  v-for="(item, index) in lichHocTrungTam"
                  :key="index"
                  style="text-align: center; vertical-align: middle"
                >
                  <v-checkbox
                    hide-details
                    class="mt-0 py-2 d-inline-block"
                    :value="getTrangThaiCaHoc(item.id, CA_CHIEU)"
                    @change="dangKyHocChanged($event, item.id, CA_CHIEU)"
                  ></v-checkbox>
                </td>
              </tr>
              <tr>
                <td class="text-center">{{ language.toi }}</td>
                <td
                  v-for="(item, index) in lichHocTrungTam"
                  :key="index"
                  style="text-align: center; vertical-align: middle"
                >
                  <v-checkbox
                    hide-details
                    class="mt-0 py-2 d-inline-block"
                    :value="getTrangThaiCaHoc(item.id, CA_TOI)"
                    @change="dangKyHocChanged($event, item.id, CA_TOI)"
                  ></v-checkbox>
                </td>
              </tr>
            </table>
          </v-flex>
        </v-layout>
      </v-card-text>
      <v-card-actions class="pt-4 px-4 pb-3">
        <v-spacer></v-spacer>
        <v-btn color="primary" width="120" @click="save">{{
          language.update
        }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import { HTTP } from "@/HTTPServices";
import HocVienApi, { GetHocVienParams } from "@/apiResources/HocVienApi";
import FileUploadApi from "@/apiResources/FileUploadApi";
import LichHocApi, { GetLichHocParams } from "@/apiResources/LichHocApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import { TruongDaiHocDTO } from "@/models/TruongDaiHocDTO";
import { LichHocDTO } from "@/models/LichHocDTO";
import TinhThanhApi, { GetTinhThanhParams } from "@/apiResources/TinhThanhApi";
import QuanHuyenApi, { GetQuanHuyenParams } from "@/apiResources/QuanHuyenApi";
import XaPhuongApi, { GetXaPhuongParams } from "@/apiResources/XaPhuongApi";
import TruongDaiHocApi, {
  GetTruongDaiHocParams,
} from "@/apiResources/TruongDaiHocApi";
import { TinhThanhDTO } from "@/models/TinhThanhDTO";
import { QuanHuyenDTO } from "@/models/QuanHuyenDTO";
import { XaPhuongDTO } from "@/models/XaPhuongDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().layout.caNhan.thongTinCaNhan,
      valid: false,
      CA_SANG: 1,
      CA_CHIEU: 2,
      CA_TOI: 3,
      hocVien: { quanHuyenId: undefined } as HocVienDTO,
      paramsHocVien: {
        includeEntities: true,
        rowsPerPage: 0,
      } as GetHocVienParams,
      paramsLichHoc: {
        includeEntities: true,
        rowsPerPage: 0,
      } as GetLichHocParams,
      checkbox: false,
      enabled: false,
      radioGroup: 1,
      switch1: true,
      menu: false,
      id: 0 as number,
      lichHocCaNhan: [] as LichHocDTO[],
      dsTruongDaiHoc: [] as TruongDaiHocDTO[],
      dsTinhThanh: [] as TinhThanhDTO[],
      dsQuanHuyen: [] as QuanHuyenDTO[],
      dsXaPhuong: [] as XaPhuongDTO[],
      searchParamsTruongDaiHoc: { itemsPerPage: 0 } as GetTruongDaiHocParams,
      searchParamsTinhThanh: { itemsPerPage: 0 } as GetTinhThanhParams,
      searchParamsQuanHuyen: { itemsPerPage: 0 } as GetQuanHuyenParams,
      searchParamsXaPhuong: { itemsPerPage: 0 } as GetXaPhuongParams,
      searchTruongDaiHoc: "",
      HOST: process.env.VUE_APP_ROOT_API,
      lichHocTrungTam: [
        {
          id: 2,
          name: this.$store.state.language().layout.caNhan.thongTinCaNhan.slot2
            .hai,
        },
        {
          id: 3,
          name: this.$store.state.language().layout.caNhan.thongTinCaNhan.slot2
            .ba,
        },
        {
          id: 4,
          name: this.$store.state.language().layout.caNhan.thongTinCaNhan.slot2
            .tu,
        },
        {
          id: 5,
          name: this.$store.state.language().layout.caNhan.thongTinCaNhan.slot2
            .nam,
        },
        {
          id: 6,
          name: this.$store.state.language().layout.caNhan.thongTinCaNhan.slot2
            .sau,
        },
        {
          id: 7,
          name: this.$store.state.language().layout.caNhan.thongTinCaNhan.slot2
            .bay,
        },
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
  created() {
    this.getHocVien();
    this.getLichHocCaNhan();
    this.getDsTruongDaiHoc();
    this.getTinhThanh();
  },
  computed: {
    caHocSang(): any {
      let danhSachCaHocSang = [] as LichHocDTO[];
      for (let i = this.lichHocCaNhan.length; i++; ) {
        if (this.lichHocCaNhan[i].ca === 1) {
          danhSachCaHocSang.push(this.lichHocCaNhan[i]);
        }
      }
      return danhSachCaHocSang;
    },
  },
  methods: {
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
      console.log(checked, thu, ca);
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
    getHocVien() {
      HocVienApi.getThongTinHocVien()
        .then((res) => {
          this.hocVien = res;
          if (res.tinhThanhId != null && res.tinhThanhId != null)
            this.getQuanHuyen(res.tinhThanhId);
          if (res.quanHuyenId != null && res.quanHuyenId != null)
            this.getXaPhuong(res.quanHuyenId);
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai);
        });
    },
    getLichHocCaNhan() {
      LichHocApi.getLichHocCaNhan(this.paramsLichHoc)
        .then((res) => {
          this.lichHocCaNhan = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai2);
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
          this.$snotify.error(this.language.layThatBai3);
        });
    },
    getTinhThanh() {
      TinhThanhApi.getTinhThanh(this.searchParamsTinhThanh)
        .then((response) => {
          this.dsTinhThanh = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.layThatBai3);
        });
    },
    getQuanHuyen(id: number) {
      this.searchParamsQuanHuyen.tinhThanhId = id;
      QuanHuyenApi.getQuanHuyen(this.searchParamsQuanHuyen)
        .then((response) => {
          this.dsQuanHuyen = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.layThatBai3);
        });
    },
    getXaPhuong(id: number) {
      this.searchParamsXaPhuong.quanHuyenId = id;
      XaPhuongApi.getXaPhuong(this.searchParamsXaPhuong)
        .then((response) => {
          this.dsXaPhuong = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.layThatBai3);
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
            this.$snotify.error(this.language.layThatBai4);
          else {
            if (this.lichHocCaNhan.length >= 3) {
              this.hocVien.lichHoc = this.lichHocCaNhan;
              HocVienApi.updateThongTinCaNhanHocVien(
                this.hocVien.id,
                this.hocVien
              )
                .then((res) => {
                  this.$snotify.success(
                    this.language.layThatBai5
                  );
                })
                .catch((err) => {
                  this.$snotify.error(  this.language.layThatBai6);
                });
            } else this.$snotify.error(this.language.layThatBai7);
          }
        } else this.$snotify.error(this.language.layThatBai8);
      });
    },
    changePhoto(): void {
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          this.hocVien.linkAnhCaNhan = res.key;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai9);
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
          this.$snotify.success(this.language.layThatBai10);
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai9);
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
          this.$snotify.success(this.language.layThatBai10);
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThatBai9);
        });
    },
  },
});
</script>
<style>
/* table {
  font-family: arial, sans-serif;
  border-collapse: collapse;
  width: 100%;
}

td,
th {
  border: 1px solid #dddddd;
  text-align: center;
  padding: 1px;
}

.v-text-field {
  padding-top: 0px;
} */
</style>
