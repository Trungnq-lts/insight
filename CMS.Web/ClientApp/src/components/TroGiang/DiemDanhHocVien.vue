<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.diemDanhHocVien"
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
            <v-card-text class="px-5 pt-0 mt-n1 wrapper-filters">
              <v-row>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.tuNgay }}</span>
                  <v-datepicker
                    solo
                    flat
                    dense
                    class="datepicker-input"
                    hide-details
                    :disabled="loading"
                    v-model="filter.tuNgayDiemDanh"
                    :max="new Date()"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.denNgay }}</span>
                  <v-datepicker
                    solo
                    flat
                    dense
                    hide-details
                    :disabled="loading"
                    class="datepicker-input"
                    v-model="filter.denNgayDiemDanh"
                    :max="new Date()"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.trangThaiHoc }}</span>
                  <v-autocomplete
                    hide-details
                    v-model="filter.trangThaiId"
                    solo
                    flat
                    dense
                    class="mt-0"
                    item-text="tenTrangThai"
                    item-value="id"
                    :items="danhSachTrangThai"
                    :loading="loading"
                    :disabled="loading"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0">
                  <span class="q-input-label">{{
                    language.trangThaiDiemDanh
                  }}</span>
                  <v-autocomplete
                    hide-details
                    v-model="filter.trangThaiDiemDanh"
                    solo
                    flat
                    dense
                    class="mt-0"
                    item-text="ten"
                    item-value="id"
                    :loading="loading"
                    :items="dsTrangThaiDiemDanh"
                    clearable
                    :disabled="loading"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.lopHoc }}</span>
                  <v-autocomplete
                    hide-details
                    v-model="filter.lopHocId"
                    solo
                    flat
                    dense
                    class="mt-0"
                    item-text="tenLopHoc"
                    item-value="id"
                    :loading="loading"
                    :items="danhSachLopHoc"
                    clearable
                    :disabled="loading"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.hinhThucHoc }}</span>
                  <v-autocomplete
                    hide-details
                    v-model="filter.hinhThucHoc"
                    solo
                    flat
                    dense
                    class="mt-0"
                    item-text="name"
                    item-value="id"
                    :loading="loading"
                    :items="danhSachHinhThucHoc"
                    :disabled="loading"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.caHoc }}</span>
                  <v-autocomplete
                    hide-details
                    v-model="filter.caHoc"
                    solo
                    flat
                    dense
                    class="mt-0"
                    item-text="ca"
                    item-value="id"
                    :items="dsCaHoc"
                    :loading="loading"
                    @input="getDanhSachDiemDanh(filter)"
                    :disabled="loading"
                    clearable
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
                  v-model="filter.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getDanhSachDiemDanh(filter)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" style="width: 250px">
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
                    @keyup.enter="getDanhSachDiemDanh(filter)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{ language.nhanEnterDeTimKiem }}</span>
              </v-tooltip>
            </div>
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
                  @keyup.enter="getDanhSachDiemDanh(filter)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachHocVienDiemDanh"
              :headers="tableHeaders"
              :loading="loading"
              :options.sync="filter"
              @update:options="getDanhSachDiemDanh"
              :page.sync="filter.page"
              :server-items-length="totalItems"
              hide-default-footer
              @page-count="pageCount = $event"
              class="q-datatable"
            >
              <template v-slot:body="{}">
                <tbody>
                  <tr
                    v-for="(item, index) in danhSachHocVienDiemDanh"
                    :key="index"
                  >
                    <template v-for="(ngay, index2) in tableHeaders">
                      <td
                        :key="index2"
                        v-if="index2 === 0"
                        style="width: 220px"
                      >
                        <div class="box-info-hocvien my-2 d-flex align-center">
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
                              :to="`/giamsat/hocvien/${item.id}/khoahoc`"
                              class="mb-0 inner-box-info__name text-decoration--none"
                              >{{
                                item.hoTen ? item.hoTen : language.lts
                              }}</router-link
                            >
                            <p class="mb-0 inner-box-info__account">
                              {{ item.account ? item.account : "" }}
                            </p>
                          </div>
                        </div>
                        <!-- <router-link
                        :to="`/giamsat/hocvien/${item.id}/khoahoc`"
                        >{{ item.hoTen }}</router-link
                      > -->
                      </td>
                      <td
                        :key="index2"
                        v-else-if="index2 === 1"
                        style="width: 120px !important"
                      >
                        <div class="d-flex align-center">
                          <v-icon class="mt-n1" color="grey" left size="22"
                            >mdi-phone-classic</v-icon
                          >
                          {{ item.sdt }}
                        </div>
                      </td>
                      <td :key="index2" v-else class="text-center">
                        <label-trang-thai-diem-danh
                          v-if="item[ngay.value]"
                          :item="item[ngay.value]"
                          :hocVienId="item.id"
                          @itemClick="showModalDiemDanh"
                        ></label-trang-thai-diem-danh>
                      </td>
                    </template>
                  </tr>
                </tbody>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filter.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getDanhSachDiemDanh(filter)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>
      <v-dialog
        v-model="dialog"
        max-width="420"
        scrollable
        persistent
        :fullscreen="$vuetify.breakpoint.smAndDown"
      >
        <v-card>
          <q-card-title
            :title="language.diemDanh"
            @click="hideModalDiemDanhHocVien"
          ></q-card-title>
          <v-card-text class="pa-5">
            <v-row>
              <v-col cols="12" class="py-0">
                <span class="q-input-label">{{
                  language.trangThaiDiemDanh
                }}</span>
                <v-radio-group
                  v-model="diemDanhHocVienSelected.trangThaiDiemDanh"
                  row
                  class="mt-0"
                  :error-messages="
                    errors.collect(language.trangThaiDiemDanh, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.trangThaiDiemDanh"
                  color="#50b5ff"
                >
                  <v-radio
                    on-icon="$checkboxOn"
                    off-icon="$checkboxOff"
                    label="Đã đến"
                    :value="1"
                  ></v-radio>
                  <v-radio
                    on-icon="$checkboxOn"
                    off-icon="$checkboxOff"
                    label="Xin nghỉ"
                    :value="3"
                  ></v-radio>
                </v-radio-group>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1 wrapper-filters">
                <template
                  v-if="diemDanhHocVienSelected.trangThaiDiemDanh !== 3"
                >
                  <div class="mb-5">
                    <span class="q-input-label">{{
                      language.thoiGianDiemDanh
                    }}</span>
                    <v-datetimepicker
                      :error-messages="
                        errors.collect(language.thoiGianDiemDanh, 'frmAddEdit')
                      "
                      v-validate="'required'"
                      data-vv-scope="frmAddEdit"
                      :data-vv-name="language.thoiGianDiemDanh"
                      v-model="diemDanhHocVienSelected.thoiGianDiemDanh"
                      solo
                      flat
                      dense
                      class="datepicker-input"
                      hide-details
                    ></v-datetimepicker>
                  </div>
                  <div>
                    <span class="q-input-label">{{ language.ghiChu }}</span>
                    <v-textarea
                      v-model="diemDanhHocVienSelected.ghiChu"
                      rows="3"
                      auto-grow
                      class="custom-textarea mt-0"
                      solo
                      flat
                      dense
                      hide-details
                    ></v-textarea>
                  </div>
                  <div
                    v-if="diemDanhHocVienSelected.linkAnhChungNhan"
                    class="mt-4"
                  >
                    <span class="q-input-label">{{
                      language.anhChungNhan
                    }}</span>
                    <a
                      @click="
                        showModalShowImage(
                          diemDanhHocVienSelected.linkAnhChungNhan
                        )
                      "
                    >
                      <v-img
                        :src="
                          HOST +
                          '/api/fileupload/download/' +
                          diemDanhHocVienSelected.linkAnhChungNhan
                        "
                      ></v-img>
                    </a>
                  </div>
                </template>
                <template v-else>
                  <span class="q-input-label">{{ language.lyDoNghiHoc }}</span>
                  <v-textarea
                    v-model="diemDanhHocVienSelected.lyDoNghi"
                    rows="3"
                    :error-messages="
                      errors.collect(language.lyDoNghiHoc, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.lyDoNghiHoc"
                    auto-grow
                    class="custom-textarea mt-0"
                    solo
                    flat
                    dense
                    hide-details
                  ></v-textarea>
                </template>
                <div></div>
              </v-col>
            </v-row>
          </v-card-text>
          <v-card-actions class="pa-5 pt-0">
            <v-spacer></v-spacer>
            <v-btn
              class="bg-gradient--lightblue px-4"
              depressed
              dark
              @click="$refs.inpFileUpload.click()"
              :loading="loading"
              >Thêm ảnh</v-btn
            >
            <v-btn
              class="bg-gradient--lightblue"
              depressed
              dark
              @click.native="
                diemDanhHocVienSelected.trangThaiDiemDanh === 3
                  ? diemDanh()
                  : (dialogConfirmOnline = true)
              "
              :loading="loading"
              >Lưu</v-btn
            >
          </v-card-actions>
          <input
            type="file"
            accept="image/*"
            style="display: none"
            ref="inpFileUpload"
            id="inpFileUpload"
            @change="uploadAnhChungNhan"
          />
        </v-card>
      </v-dialog>
      <v-dialog v-model="dialogConfirmOnline" max-width="350">
        <v-card>
          <v-card-title class="px-5"
            >Xác nhận học viên đang online</v-card-title
          >
          <div class="px-5">
            {{
              hocVienSelectedIsOnline()
                ? language.hocVienDangOnline
                : language.hocVienOnline
            }}
          </div>
          <v-card-actions class="px-4 pb-3">
            <v-spacer></v-spacer>
            <v-btn @click.native="dialogConfirmOnline = false" text>{{
              language.huy
            }}</v-btn>
            <v-btn
              :loading="loading"
              color="red darken-1"
              text
              @click="
                diemDanh();
                dialogConfirmOnline = false;
              "
              >{{ language.xacNhan }}</v-btn
            >
          </v-card-actions>
        </v-card>
      </v-dialog>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <modal-show-image ref="modalShowImage"></modal-show-image>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import { HocVienDiemDanhDTO } from "../../models/HocVienDiemDanhDTO";
import HocVienApi, {
  GetDanhSachDiemDanhParams,
} from "../../apiResources/HocVienApi";
import { CaHoc } from "../../models/CaHoc";
import { TrangThaiDiemDanh } from "../../models/TrangThaiDiemDanh";
import LabelTrangThaiDiemDanh from "./LabelTrangThaiDiemDanh.vue";
import LopHocApi, { GetLopHocParams } from "../../apiResources/LopHocApi";
import { LopHocDTO } from "../../models/LopHocDTO";
import { TrangThaiDTO } from "@/models/TrangThaiDTO";
import TrangThaiApi from "@/apiResources/TrangThaiApi";
import FileUploadApi from "@/apiResources/FileUploadApi";
import ModalShowImage from "../Commons/Image/ModalShowImage.vue";
export default Vue.extend({
  components: { LabelTrangThaiDiemDanh, ModalShowImage },
  data() {
    return {
      language: this.$store.state.language().component.diemDanhHocVien,
      dialogConfirmOnline: false,
      keywords: null as any,
      loading: false,
      landing: false,
      showFilter: true,
      danhSachLopHoc: [] as LopHocDTO[],
      filter: {
        tuNgayDiemDanh: this.$moment().format(),
        denNgayDiemDanh: this.$moment().format(),
        itemsPerPage: 20,
        page: 1,
        hinhThucHoc: null as any,
        trangThaiId: 2,
      } as GetDanhSachDiemDanhParams,
      danhSachHocVienDiemDanh: [] as any[],
      dsCaHoc: [
        {
          ca: this.$store.state.language().component.diemDanhHocVien.tatCa,
          id: null as any,
        },
        {
          ca: this.$store.state.language().component.diemDanhHocVien.sang,
          id: 1,
        },
        {
          ca: this.$store.state.language().component.diemDanhHocVien.chieu,
          id: 2,
        },
        {
          ca: this.$store.state.language().component.diemDanhHocVien.toi,
          id: 3,
        },
      ],
      dsTrangThaiDiemDanh: [
        {
          ten: this.$store.state.language().component.diemDanhHocVien.chuaDen,
          id: 0,
        },
        {
          ten: this.$store.state.language().component.diemDanhHocVien.dungGio,
          id: 1,
        },
        {
          ten: this.$store.state.language().component.diemDanhHocVien.muon,
          id: 2,
        },
        {
          ten: this.$store.state.language().component.diemDanhHocVien.nghi,
          id: 3,
        },
      ],
      danhSachHinhThucHoc: [
        {
          id: null,
          name: this.$store.state.language().component.diemDanhHocVien.tatCa,
        },
        {
          id: 1,
          name: this.$store.state.language().component.diemDanhHocVien
            .chinhThuc,
        },
        {
          id: 2,
          name: this.$store.state.language().component.diemDanhHocVien.hocThu,
        },
      ],
      pageCount: 0 as number | any,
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
          name: this.$store.state.language().component.diemDanhHocVien.tatCa,
        },
      ],
      danhSachTrangThai: [] as TrangThaiDTO[],
      dialog: false,
      diemDanhHocVienSelected: {} as any,
      totalItems: 0 as number | undefined,
      HOST: process.env.VUE_APP_ROOT_API,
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
          text: this.language.diemDanh,
          disabled: true,
        },
      ];
    },
    tableHeaders(): any {
      let headers = [
        {
          text: this.language.tenHocVien,
          value: "hoTen",
          align: "center",
          sortable: false,
        },
        { text:this.language.dienThoai, value: "sdt", align: "center", sortable: false },
      ];
      let tuNgay = this.$moment(this.filter.tuNgayDiemDanh);
      let denNgay = this.$moment(this.filter.denNgayDiemDanh);
      do {
        let header = {
          text: this.$moment(tuNgay).format("ddd, DD/MM"),
          value: this.$moment(tuNgay).format("DDMMYYYY"),
          align: "center",
          class:
            this.$moment().format("DD/MM/YYYY") ===
            this.$moment(tuNgay).format("DD/MM/YYYY")
              ? "active"
              : "",
          sortable: false,
        };
        headers.push(header);
        tuNgay.add(1, "days");
      } while (tuNgay <= denNgay);
      return headers;
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
    getHourNow(): any {
      let h = this.$moment().get("hour");
      if (h >= 8 && h <= 12) return 1;
      else if (h > 12 && h < 18) return 2;
      else if (h >= 18 && h <= 22) return 3;
      else return null;
    },
    getPageText(): any {
      let start =
        this.filter.page && this.filter.itemsPerPage
          ? (this.filter.page - 1) * this.filter.itemsPerPage + 1
          : 1;
      let end = undefined as any;
      if (this.filter.itemsPerPage === -1) {
        end = this.totalItems;
      } else {
        end =
          this.filter.page && this.filter.itemsPerPage
            ? (this.filter.page - 1) * this.filter.itemsPerPage +
              this.danhSachHocVienDiemDanh.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
    changeFilters(): any {
      return `${this.filter.caHoc}
             |${this.filter.tuNgayDiemDanh}
             |${this.filter.lopHocId}
             |${this.filter.trangThaiId}
             |${this.filter.denNgayDiemDanh}
             |${this.filter.trangThaiDiemDanh}
             |${this.filter.hinhThucHoc}`;
    },
    getUserOnlines(): any[] {
      return this.$store.state.userOnlines;
    },
    myProfile(): any {
      return this.$store.state.user.Profile;
    },
  },
  watch: {
    "filter.itemsPerPage": function (newVal) {
      if (newVal === -1) this.filter.page = 1;
    },
    keywords: function (newVal) {
      this.filter.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getDanhSachDiemDanh(this.filter);
      }
    },
    changeFilters: function (newVal, oldVal) {
      this.filter.page = 1;
    },
  },
  created() {
    this.landing = true;
    this.filter.caHoc = this.getHourNow;
    this.getDanhSachLopHoc();
    this.getDanhSachTrangThai();
    this.getDanhSachDiemDanh(this.filter);
  },
  methods: {
    hocVienSelectedIsOnline() {
      return (
        this.getUserOnlines &&
        this.getUserOnlines.findIndex(
          (x) => x.id === this.diemDanhHocVienSelected.hocVienId
        ) !== -1
      );
    },
    getDanhSachLopHoc() {
      LopHocApi.getLopHoc({ itemsPerPage: -1 } as GetLopHocParams)
        .then((res) => {
          this.danhSachLopHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDanhSachTrangThai() {
      TrangThaiApi.getTrangThai({ itemsPerPage: -1 })
        .then((res) => {
          this.danhSachTrangThai = res.data;
          this.danhSachTrangThai.unshift({
            id: null as any,
            tenTrangThai: "Tất cả",
          } as TrangThaiDTO);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDanhSachDiemDanh(filter: GetDanhSachDiemDanhParams) {
      //if (this.loading) return;
      this.loading = true;
      filter.keywords = this.keywords;
      HocVienApi.getDanhSachDiemDanh(filter)
        .then((res) => {
          this.danhSachHocVienDiemDanh = res.data;
          this.totalItems = res.pagination.totalItems;
          for (let i = 0; i < this.danhSachHocVienDiemDanh.length; i++) {
            let tuNgay = this.$moment(filter.tuNgayDiemDanh);
            let denNgay = this.$moment(filter.denNgayDiemDanh);
            do {
              let key = tuNgay.format("DDMMYYYY");
              this.danhSachHocVienDiemDanh[i][key] = this.getTrangThaiDiemDanh(
                tuNgay,
                this.danhSachHocVienDiemDanh[i]
              );
              tuNgay.add(1, "days");
            } while (tuNgay <= denNgay);
          }
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
          this.loading = false;
          this.landing = false;
        });
    },
    getTrangThaiDiemDanh(ngay: any, hocVien: HocVienDiemDanhDTO) {
      let key = ngay.format("DDMMYYYY");
      let ngayHoc = {
        sang: {
          active: false,
          trangThaiDiemDanh: null as any,
          thoiGianDiemDanh: null as any,
          lyDoNghi: null as any,
          ghiChu: null as any,
          linkAnhChungNhan: null as any,
          ca: CaHoc.SANG,
          lichHocId: 0,
          ngayDiemDanh: ngay,
        },
        chieu: {
          active: false,
          trangThaiDiemDanh: null as any,
          thoiGianDiemDanh: null as any,
          lyDoNghi: null as any,
          ghiChu: null as any,
          linkAnhChungNhan: null as any,
          ca: CaHoc.CHIEU,
          lichHocId: 0,
          ngayDiemDanh: ngay,
        },
        toi: {
          active: false,
          trangThaiDiemDanh: null as any,
          thoiGianDiemDanh: null as any,
          lyDoNghi: null as any,
          ghiChu: null as any,
          linkAnhChungNhan: null as any,
          ca: CaHoc.TOI,
          lichHocId: 0,
          ngayDiemDanh: ngay,
        },
        soBaiTapLam: 0,
      };
      let lichHocSang = hocVien.lichHoc.find(
        (x) =>
          x != null &&
          this.$moment(x.thoiGianDangKy).format("DDMMYYYY") === key &&
          x.ca === CaHoc.SANG
      );
      if (lichHocSang) {
        let diemDanhHocVien =
          lichHocSang.diemDanhHocVien && lichHocSang.diemDanhHocVien.length > 0
            ? lichHocSang.diemDanhHocVien[0]
            : null;

        ngayHoc.sang.active = true;
        ngayHoc.sang.trangThaiDiemDanh = diemDanhHocVien
          ? diemDanhHocVien.trangThaiDiemDanh
          : null;
        ngayHoc.sang.thoiGianDiemDanh = diemDanhHocVien
          ? diemDanhHocVien.thoiGianDiemDanh
          : null;
        ngayHoc.sang.lyDoNghi = diemDanhHocVien
          ? diemDanhHocVien.lyDoNghi
          : null;
        ngayHoc.sang.ghiChu = diemDanhHocVien ? diemDanhHocVien.ghiChu : null;
        ngayHoc.sang.linkAnhChungNhan = diemDanhHocVien
          ? diemDanhHocVien.linkAnhChungNhan
          : null;
        ngayHoc.sang.lichHocId = lichHocSang.id;
      }

      let lichHocChieu = hocVien.lichHoc.find(
        (x) =>
          x != null &&
          this.$moment(x.thoiGianDangKy).format("DDMMYYYY") === key &&
          x.ca === CaHoc.CHIEU
      );
      if (lichHocChieu) {
        let diemDanhHocVien =
          lichHocChieu.diemDanhHocVien &&
          lichHocChieu.diemDanhHocVien.length > 0
            ? lichHocChieu.diemDanhHocVien[0]
            : null;

        ngayHoc.chieu.active = true;
        ngayHoc.chieu.trangThaiDiemDanh = diemDanhHocVien
          ? diemDanhHocVien.trangThaiDiemDanh
          : null;
        ngayHoc.chieu.thoiGianDiemDanh = diemDanhHocVien
          ? diemDanhHocVien.thoiGianDiemDanh
          : null;
        ngayHoc.chieu.lyDoNghi = diemDanhHocVien
          ? diemDanhHocVien.lyDoNghi
          : null;
        ngayHoc.chieu.ghiChu = diemDanhHocVien ? diemDanhHocVien.ghiChu : null;
        ngayHoc.chieu.linkAnhChungNhan = diemDanhHocVien
          ? diemDanhHocVien.linkAnhChungNhan
          : null;

        ngayHoc.chieu.lichHocId = lichHocChieu.id;
      }

      let lichHocToi = hocVien.lichHoc.find(
        (x) =>
          x != null &&
          this.$moment(x.thoiGianDangKy).format("DDMMYYYY") === key &&
          x.ca === CaHoc.TOI
      );
      if (lichHocToi) {
        let diemDanhHocVien =
          lichHocToi.diemDanhHocVien && lichHocToi.diemDanhHocVien.length > 0
            ? lichHocToi.diemDanhHocVien[0]
            : null;

        ngayHoc.toi.active = true;
        ngayHoc.toi.trangThaiDiemDanh = diemDanhHocVien
          ? diemDanhHocVien.trangThaiDiemDanh
          : null;
        ngayHoc.toi.thoiGianDiemDanh = diemDanhHocVien
          ? diemDanhHocVien.thoiGianDiemDanh
          : null;
        ngayHoc.toi.lyDoNghi = diemDanhHocVien
          ? diemDanhHocVien.lyDoNghi
          : null;
        ngayHoc.toi.ghiChu = diemDanhHocVien ? diemDanhHocVien.ghiChu : null;
        ngayHoc.toi.linkAnhChungNhan = diemDanhHocVien
          ? diemDanhHocVien.linkAnhChungNhan
          : null;
        ngayHoc.toi.lichHocId = lichHocToi.id;
      }

      let lamBaiTap = hocVien.lamBaiTap.find(
        (x) => this.$moment(x.ngayHoanThanh).format("DDMMYYYY") === key
      );
      if (lamBaiTap) {
        ngayHoc.soBaiTapLam = lamBaiTap.chiTietTepLam.length;
      }
      return ngayHoc;
    },
    showModalDiemDanh(item: any) {
      this.dialog = true;
      this.diemDanhHocVienSelected = Object.assign({}, item);
      if (!this.diemDanhHocVienSelected.trangThaiDiemDanh)
        this.diemDanhHocVienSelected.trangThaiDiemDanh =
          TrangThaiDiemDanh.DUNG_GIO;
      else if (
        this.diemDanhHocVienSelected.trangThaiDiemDanh ===
        TrangThaiDiemDanh.MUON
      )
        this.diemDanhHocVienSelected.trangThaiDiemDanh =
          TrangThaiDiemDanh.DUNG_GIO;
      if (!this.diemDanhHocVienSelected.thoiGianDiemDanh)
        this.diemDanhHocVienSelected.thoiGianDiemDanh = this.$moment().format();
    },
    showModalShowImage(linkAnh: string) {
      (this.$refs.modalShowImage as any).show(linkAnh);
    },
    hideModalDiemDanhHocVien() {
      this.dialog = false;
    },
    diemDanh() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.hocVienSelectedIsOnline()) {
            if (
              this.diemDanhHocVienSelected.hocVienId !== this.myProfile.UserId
            ) {
              this.$set(this.diemDanhHocVienSelected, "isOnline", true);
              HocVienApi.diemDanhHocVienAsync(this.diemDanhHocVienSelected)
                .then((res) => {
                  if (res) {
                    this.$snotify.success(this.language.thatBai4);
                    this.getDanhSachDiemDanh(this.filter);
                    this.hideModalDiemDanhHocVien();
                  } else
                    this.$snotify.error(this.language.thatBai5);
                })
                .catch((res) => {
                  this.$snotify.error(this.language.thatBai6);
                });
            } else {
              this.$snotify.error(this.language.thatBai7);
              this.hideModalDiemDanhHocVien();
            }
          } else {
            this.$snotify.error(this.language.thatBai8);
            this.hideModalDiemDanhHocVien();
          }
        } else {
          this.$snotify.error(this.language.thatBai9);
        }
      });
    },
    uploadAnhChungNhan(): void {
      var formData = new FormData();
      let image = (document.getElementById("inpFileUpload") as any).value;
      if (
        image
          .toLowerCase()
          .match(
            /(\.jpg|\.png|\.JPG|\.PNG|\.jpeg|\.JPEG|\.svg|\.SVG|\.gif|\.GIF)$/
          )
      ) {
        let inpFileUpload = document.querySelector("#inpFileUpload") as any;
        if (inpFileUpload.files[0].size > 1024 * 1024 * 20) {
          this.$snotify.error(this.language.thatBai10);
        } else {
          formData.append("img", inpFileUpload.files[0]);
          inpFileUpload.value = null;
          this.loading = true;
          FileUploadApi.upload(formData)
            .then((res) => {
              this.$set(
                this.diemDanhHocVienSelected,
                "linkAnhChungNhan",
                res.key
              );
              this.loading = false;
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(this.language.thatBai11);
            });
        }
      } else {
        this.$snotify.error(this.language.thatBai12);
      }
    },
  },
});
</script>
