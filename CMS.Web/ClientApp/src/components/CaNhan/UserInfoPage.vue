<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header :breadcrumbs="breadcrumbs" :title="`${language.thongTinCaNhan.title}`"></page-header>
      <v-form v-model="valid" scope="frmAddEdit">
        <v-card class="q-card-shadow rounded-lg mb-5">
          <v-card-title class="px-5 pt-4 pb-0">
            <div class="d-flex align-center title-wrap">
              <v-icon size="22" left>mdi-account-cog</v-icon> {{ language.thongTinCaNhan.subTitle1 }}
            </div>
          </v-card-title>
          <v-card-text class="px-5">
            <v-row class="wrapper-filters">
              <v-col cols="12" class="d-flex align-end mb-3 pt-2">
                <v-avatar rounded="lg" size="112" class="avatar-border mr-5">
                  <v-img class="grey lighten-2" :src="hocVien.linkAnhCaNhan
                    ? HOST +
                    '/api/fileupload/download/' +
                    hocVien.linkAnhCaNhan
                    : '/static/img/default-avatar.png'
                    "></v-img>
                </v-avatar>
                <input type="file" accept="image/*" style="display: none" ref="inpFile" id="inpFile"
                  @change="changePhoto" />
                <v-btn height="39" depressed dark :loading="loading" class="bg-gradient--lightblue rounded-lg mb-1"
                  @click="$refs.inpFile.click()">
                  {{ hocVien.linkAnhCaNhan ? language.thongTinCaNhan.updateAvatarBtn :
                    language.thongTinCaNhan.addAvatarBtn }}
                </v-btn>
              </v-col>
              <v-col cols="12" md="6" class="mt-n2 py-0">
                <span class="q-input-label">{{ language.thongTinCaNhan.userName }}</span>
                <v-text-field solo flat dense class="mt-0" readonly disabled v-model="account"></v-text-field>
              </v-col>
              <v-col cols="12" md="6" class="mt-n2 py-0">
                <span class="q-input-label">{{ language.thongTinCaNhan.fullName }}</span>
                <v-text-field solo flat dense class="mt-0" v-model="hocVien.hoTen"
                  :error-messages="errors.collect(language.thongTinCaNhan.fullName, 'frmAddEdit')" v-validate="'required'"
                  data-vv-scope="frmAddEdit" :data-vv-name="language.thongTinCaNhan.fullName"></v-text-field>
              </v-col>
              <v-col cols="12" md="6" class="mt-n2 py-0">
                <span class="q-input-label">{{ language.thongTinCaNhan.email }}</span>
                <v-text-field solo flat dense class="mt-0" v-model="hocVien.email"
                  :error-messages="errors.collect(language.thongTinCaNhan.email, 'frmAddEdit')" v-validate="'required'"
                  data-vv-scope="frmAddEdit" :data-vv-name="language.thongTinCaNhan.email"></v-text-field>
              </v-col>
              <v-col cols="12" md="6" class="mt-n2 py-0">
                <span class="q-input-label">{{ language.thongTinCaNhan.phoneNumber }}</span>
                <v-text-field solo flat dense class="mt-0" v-model="hocVien.sdt" :error-messages="errors.collect(language.thongTinCaNhan.phoneNumber, 'frmAddEdit')
                  " v-validate="'required'" data-vv-scope="frmAddEdit"
                  :data-vv-name="language.thongTinCaNhan.phoneNumber"></v-text-field>
              </v-col>
              <v-col cols="12" md="6" class="py-0">
                <div class="mb-4 d-flex align-end title-wrap">
                  <v-icon size="22" left>mdi-account-circle</v-icon> {{ language.thongTinCaNhan.subTitle2 }}
                </div>
                <v-row>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.dateOfBirth }}</span>
                    <v-datepicker solo flat dense class="datepicker-input" v-model="hocVien.ngaySinh"></v-datepicker>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.school }}</span>
                    <v-autocomplete solo flat dense class="mt-0" v-model="hocVien.truongDaiHocId"
                      :search-input.sync="searchTruongDaiHoc" :items="dsTruongDaiHoc" item-text="tenTruongDaiHoc"
                      item-value="id"></v-autocomplete>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.specialized }}</span>
                    <v-text-field solo flat dense class="mt-0" v-model="hocVien.tenKhoa"></v-text-field>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.dateOfBirth }}</span>
                    <v-autocomplete solo flat dense class="mt-0" v-model="hocVien.namThu" :items="namDaiHoc"
                      item-text="name" item-value="id"></v-autocomplete>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0 mb-4 mb-md-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.knowAboutLotusThrough }}</span>
                    <div class="d-flex">
                      <v-checkbox color="blue" label="Facebook" class="mt-1 mr-2" v-model="hocVien.bietQuaFaceBook"
                        hide-details></v-checkbox>
                      <v-checkbox color="blue" label="Website" class="mt-1 mr-2" v-model="hocVien.bietQuaWeb"
                        hide-details></v-checkbox>
                      <v-checkbox color="blue" v-model="hocVien.bietQuaGioiThieu" class="mt-1 mr-2"
                        :label="language.thongTinCaNhan.referencePerson" hide-details></v-checkbox>
                    </div>
                    <template v-if="hocVien.bietQuaGioiThieu">
                      <v-text-field solo flat dense hide-details :disabled="!hocVien.bietQuaGioiThieu"
                        v-model="hocVien.tenNguoiGioiThieu"
                        :placeholder="language.thongTinCaNhan.referencePersonName"></v-text-field>
                    </template>
                  </v-col>
                </v-row>
              </v-col>
              <v-col cols="12" md="6" class="py-0">
                <div class="mb-4 d-flex align-end title-wrap">
                  <v-icon size="22" left>mdi-map-marker-multiple</v-icon> {{ language.thongTinCaNhan.subTitle3 }}
                </div>
                <v-row>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.city }}</span>
                    <v-autocomplete solo flat dense class="mt-0" :items="dsTinhThanh" v-model="hocVien.tinhThanhId"
                      item-text="tenTinhThanh" item-value="id"
                      @input="changeTinhThanh(hocVien.tinhThanhId)"></v-autocomplete>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.district }}</span>
                    <v-autocomplete solo flat dense class="mt-0" :items="dsQuanHuyen" v-model="hocVien.quanHuyenId"
                      item-text="tenQuanHuyen" item-value="id"
                      @input="changeQuanHuyen(hocVien.quanHuyenId)"></v-autocomplete>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.commune }}</span>
                    <v-autocomplete solo flat dense class="mt-0" :items="dsXaPhuong" v-model="hocVien.xaPhuongId"
                      item-text="tenXaPhuong" item-value="id"></v-autocomplete>
                  </v-col>
                  <v-col cols="12" class="mt-n2 py-0">
                    <span class="q-input-label">{{ language.thongTinCaNhan.apartmentNumber }}</span>
                    <v-text-field solo flat dense class="mt-0" v-model="hocVien.diaChi" clearable
                      hide-details></v-text-field>
                  </v-col>
                </v-row>
              </v-col>
              <v-col cols="12" class="mt-2">
                <div class="d-flex align-end title-wrap">
                  <v-icon size="22" left>mdi-share-variant</v-icon> {{ language.thongTinCaNhan.subTitle4 }}
                </div>
                <v-row>
                  <v-col cols="12" md="4" class="pb-0 pr-md-1">
                    <span class="q-input-label">Facebook</span>
                    <v-text-field prepend-inner-icon="mdi-facebook" solo flat dense class="mt-0"
                      v-model="hocVien.linkFaceBook" hide-details></v-text-field>
                  </v-col>
                  <v-col cols="12" md="4" class="pb-0 pr-md-1">
                    <span class="q-input-label">Skype</span>
                    <v-text-field prepend-inner-icon="mdi-skype" solo flat dense class="mt-0" v-model="hocVien.linkSkype"
                      hide-details></v-text-field>
                  </v-col>
                  <v-col cols="12" md="4" class="pb-0">
                    <span class="q-input-label">Zalo</span>
                    <v-text-field prepend-inner-icon="mdi-share-variant" solo flat dense class="mt-0"
                      v-model="hocVien.linkZalo" hide-details></v-text-field>
                  </v-col>
                </v-row>
              </v-col>
            </v-row>
          </v-card-text>
        </v-card>
        <v-card class="q-card-shadow rounded-lg">
          <v-card-title class="px-5 pt-4 pb-2">
            <span class="title-wrap">{{ language.thongTinCaNhan.studyTime }}</span>
          </v-card-title>
          <v-divider class="mx-5 grey lighten-2"></v-divider>
          <v-card-text class="pa-4 pt-5">
            <table style="empty-cells: hide; color: #626262" cellpadding="1">
              <tr>
                <th class="title-wrap pb-2" style="font-size: 15px">{{ language.thongTinCaNhan.session }}</th>
                <th v-for="( item, index ) in  lichHocTrungTam " :key="index"
                  style="text-align: center; font-size: 15px; font-weight: 600" class="pb-2">
                  {{ item.name }}
                </th>
              </tr>
              <tr>
                <td class="text-center pb-2" style="width: 14vw">{{ language.thongTinCaNhan.morning }}</td>
                <td v-for="( item, index ) in  lichHocTrungTam " :key="index" style="vertical-align: middle; width: 14vw"
                  class="text-center pb-2">
                  <v-simple-checkbox color="blue" class="py-2 d-inline-block" :value="getTrangThaiCaHoc(item.id, CA_SANG)"
                    @input="dangKyHocChanged($event, item.id, CA_SANG)"></v-simple-checkbox>
                </td>
              </tr>
              <tr>
                <td class="text-center pb-2" style="width: 14vw">{{ language.thongTinCaNhan.afternoon }}</td>
                <td v-for="( item, index ) in  lichHocTrungTam " :key="index" style="
                    text-align: center;
                    vertical-align: middle;
                    width: 14vw;
                  " class="pb-2">
                  <v-simple-checkbox color="blue" class="py-2 d-inline-block"
                    :value="getTrangThaiCaHoc(item.id, CA_CHIEU)"
                    @input="dangKyHocChanged($event, item.id, CA_CHIEU)"></v-simple-checkbox>
                </td>
              </tr>
              <tr>
                <td class="text-center pb-2" style="width: 14vw">{{ language.thongTinCaNhan.evening }}</td>
                <td v-for="( item, index ) in  lichHocTrungTam " :key="index" style="
                    text-align: center;
                    vertical-align: middle;
                    width: 14vw;
                  " class="pb-2">
                  <v-simple-checkbox color="blue" class="py-2 d-inline-block" :value="getTrangThaiCaHoc(item.id, CA_TOI)"
                    @input="dangKyHocChanged($event, item.id, CA_TOI)"></v-simple-checkbox>
                </td>
              </tr>
            </table>
          </v-card-text>
        </v-card>
      </v-form>
      <v-card-actions class="d-flex justify-center py-0 mt-5 mb-4 mb-sm-0">
        <v-btn width="150" depressed dark height="39" :loading="loading" class="bg-gradient--lightblue rounded-lg"
          @click="save">{{ language.thongTinCaNhan.save }}</v-btn>
      </v-card-actions>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </div>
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

      language: this.$store.state.language().layout.newsFeed,
      account: "",
      landing: false,
      loading: false,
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
      searchParamsTruongDaiHoc: { itemsPerPage: -1 } as GetTruongDaiHocParams,
      searchParamsTinhThanh: { itemsPerPage: -1 } as GetTinhThanhParams,
      searchParamsQuanHuyen: { itemsPerPage: -1 } as GetQuanHuyenParams,
      searchParamsXaPhuong: { itemsPerPage: -1 } as GetXaPhuongParams,
      searchTruongDaiHoc: "",
      HOST: process.env.VUE_APP_ROOT_API,
      lichHocTrungTam: [
        {
          id: 2,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .monday,
        },
        {
          id: 3,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .tuesday,
        },
        {
          id: 4,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .wednesday,
        },
        {
          id: 5,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .thursday,
        },
        {
          id: 6,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .friday,
        },
        {
          id: 7,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .saturday,
        },
        {
          id: 1,
          name: this.$store.state.language().layout.newsFeed.thongTinCaNhan
            .sunday,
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
    this.landing = true;
    this.getHocVien();
    this.getLichHocCaNhan();
    this.getDsTruongDaiHoc();
    this.getTinhThanh();
  },
  computed: {
    // caHocSang(): any {
    //   let danhSachCaHocSang = [] as LichHocDTO[];
    //   for (let i = this.lichHocCaNhan.length; i++; ) {
    //     if (this.lichHocCaNhan[i].ca === 1) {
    //       danhSachCaHocSang.push(this.lichHocCaNhan[i]);
    //     }
    //   }
    //   return danhSachCaHocSang;
    // },
    breadcrumbs(): any {
      return [
        {
          text: this.language.thongTinCaNhan.breadcrumbsTextHome,
          disabled: false,
          href: "#/",
          exact: true,
        },
        {
          text: this.language.thongTinCaNhan.breadcrumbsTextInformation,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  methods: {
    getTrangThaiCaHoc(thu: number, ca: number) {
      return (
        this.lichHocCaNhan.findIndex((x) => x.thu === thu && x.ca === ca) !== -1
      );
    },
    dangKyHocChanged(checked: any, thu: number, ca: number) {
      // console.log(checked, thu, ca);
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
      this.loading = true;
      HocVienApi.getThongTinHocVien()
        .then((res) => {
          this.hocVien = res;
          if (res.tinhThanhId != null && res.tinhThanhId != null)
            this.getQuanHuyen(res.tinhThanhId);
          if (res.quanHuyenId != null && res.quanHuyenId != null)
            this.getXaPhuong(res.quanHuyenId);
          this.account = res.account;
          this.landing = false;
          this.loading = false;
        })
        .catch((res) => {
          this.landing = false;
          this.loading = false;
          this.$snotify.error(this.language.thongTinCaNhan.retrievingStudentInformationFailed);
        });
    },
    getLichHocCaNhan() {
      LichHocApi.getLichHocCaNhan(this.paramsLichHoc)
        .then((res) => {
          this.lichHocCaNhan = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thongTinCaNhan.retrievingClassScheduleInformationFailed);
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
          this.$snotify.error(this.language.thongTinCaNhan.retrieveDataFailed);
        });
    },
    getTinhThanh() {
      TinhThanhApi.getTinhThanh(this.searchParamsTinhThanh)
        .then((response) => {
          this.dsTinhThanh = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thongTinCaNhan.retrieveDataFailed);
        });
    },
    getQuanHuyen(id: number) {
      this.searchParamsQuanHuyen.tinhThanhId = id;
      QuanHuyenApi.getQuanHuyen(this.searchParamsQuanHuyen)
        .then((response) => {
          this.dsQuanHuyen = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thongTinCaNhan.retrieveDataFailed);
        });
    },
    getXaPhuong(id: number) {
      this.searchParamsXaPhuong.quanHuyenId = id;
      XaPhuongApi.getXaPhuong(this.searchParamsXaPhuong)
        .then((response) => {
          this.dsXaPhuong = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thongTinCaNhan.retrieveDataFailed);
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
            this.$snotify.error(this.language.thongTinCaNhan.pleaseFillInTheReferrerIsName);
          else {
            if (this.lichHocCaNhan.length >= 3) {
              this.loading = true;
              this.hocVien.lichHoc = this.lichHocCaNhan;
              HocVienApi.updateThongTinCaNhanHocVien(
                this.hocVien.id,
                this.hocVien
              )
                .then((res) => {
                  this.loading = false;
                  this.$snotify.success(
                    this.language.thongTinCaNhan.updatedPersonalInformationSuccessfully
                  );
                })
                .catch((err) => {
                  this.loading = false;
                  this.$snotify.error(this.language.thongTinCaNhan.updatingPersonalInformationFailed);
                });
            } else this.$snotify.error(this.language.thongTinCaNhan.needToChooseAtLeastThreeClassesPerWeek);
          }
        } else this.$snotify.error(this.language.thongTinCaNhan.pleaseFillInAllInformation);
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
          this.$snotify.error(this.language.thongTinCaNhan.pleaseChooseAFileSmallerThanOneMB);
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
              this.$snotify.error(this.language.thongTinCaNhan.imageUploadFailed);
            });
        }
      } else {
        this.$snotify.error(this.language.thongTinCaNhan.theUploadedFileIsInvalid);
      }
    },
  },
});
</script>
<style></style>