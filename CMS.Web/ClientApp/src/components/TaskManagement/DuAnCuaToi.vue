<template>
  <v-container class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.nhomViecCuaToi"
      ></page-header>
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
                    Hiển thị
                    {{
                      filters.itemsPerPage === -1
                        ? "tất cả"
                        : filters.itemsPerPage
                    }}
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
                    @click="getDanhSAchDuAn(filters)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" class="mr-3" style="width: 220px">
              <v-text-field
                class="mt-0"
                hide-details
                :placeholder="language.timKiem"
                solo
                flat
                dense
                append-icon="search"
                v-model="filters.keywords"
                @input="getDanhSAchDuAn(filters)"
              ></v-text-field>
            </div>
          </v-col>
          <v-col cols="12" v-if="isMobile" class="py-2">
            <v-text-field
              class="mt-0"
              hide-details
              :placeholder="language.timKiem"
              solo
              flat
              dense
              append-icon="search"
              v-model="filters.keywords"
              @input="getDanhSAchDuAn(filters)"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachDuAn"
              :headers="tableHeader"
              :options.sync="filters"
              :page.sync="filters.page"
              :server-items-length="totalItems"
              hide-default-footer
              @page-count="pageCount = $event"
            >
              <template v-slot:item.thaotac="{ item }">
                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      :to="item.linkQuanLiViec"
                      class="ma-0 mr-1"
                      icon
                      small
                      v-on="on"
                    >
                      <v-icon size="17" color="blue darken-2"
                        >mdi-calendar-check</v-icon
                      >
                    </v-btn>
                  </template>
                  <span>{{ language.quanLyViec }}</span>
                </v-tooltip>
              </template>
              <template v-slot:item.soLuongThanhVien="{ item }">
                <span class="mt-4">{{ item.soLuongThanhVien }}</span>
              </template>

              <template v-slot:item.tinhTrangViec="{ item }">
                <span v-if="item.trangThaiDuAn.length == 0">{{
                  language.chuaCo
                }}</span>
                <span
                  v-for="(item, indexTrangThai) in item.trangThaiDuAn"
                  :key="indexTrangThai"
                  class="pt-3 mr-3"
                >
                  {{ item.trangThai.tenTrangThai }}:{{ item.soLuongCongViec }}
                </span>
              </template>
              <template v-slot:item.thoigian="{ item }">
                <div>
                  {{
                    formatDate(item.thoiGianTao) == language.khongXacDinh &&
                    formatDate(item.thoiGianHetHan) == language.koCo
                      ? language.koCo
                      : formatDate(item.thoiGianTao) +
                        "-" +
                        formatDate(item.thoiGianHetHan)
                  }}
                </div>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                  ></v-pagination>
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
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemSuaNhanSu from "./ModalThemSuaNhanSu.vue";
import { DuAnDTO } from "../../models/TaskManagement/DuAnDTO";
import DuAnApi, {
  GetDuAnParams,
} from "../../apiResources/TaskManagement/DuAnApi";
import ModalThemSuaDuAn from "./ModalThemSuaDuAn.vue";
import ModalThemSuaTrangThai from "./ModalThemSuaTrangThaiDuAn.vue";
import ModalThemSuaQuyenDuAn from "./ModalThemSuaQuyenDuAn.vue";
import { HocVienDTO } from "../../models/HocVienDTO";
import AccountApi from "../../apiResources/TaskManagement/AccountApi";

export default Vue.extend({
  components: {
    ModalThemSuaNhanSu,
    ModalThemSuaDuAn,
    ModalThemSuaTrangThai,
    ModalThemSuaQuyenDuAn,
  },
  data() {
    return {
      language: this.$store.state.language().component.duAnCuaToi,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: "#",
          value: "soThuTu",
          fixed: true,
          width: "10px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.duAnCuaToi.tenNhomViec,
          value: "tenDuAn",
          fixed: true,
          width: "100px",
          sortable: false,
          align: "left",
        },
        {
          text: this.$store.state.language().component.duAnCuaToi.thoiGian,
          value: "thoigian",
          fixed: true,
          width: "100px",
          sortable: false,
          align: "left",
        },
        {
          text: this.$store.state.language().component.duAnCuaToi.soNs,
          value: "soLuongThanhVien",
          fixed: true,
          width: "20px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.duAnCuaToi.tinhTrangViec,
          value: "tinhTrangViec",
          fixed: true,
          width: "220px",
          sortable: false,
          align: "left",
        },
        {
          text: this.$store.state.language().component.duAnCuaToi.thaoTac,
          value: "thaotac",
          fixed: true,
          width: "20px",
          sortable: false,
          align: "center",
        },
      ],
      filters: {} as GetDuAnParams,
      totalItems: 0 as number | undefined,
      danhSachDuAn: [] as DuAnDTO[],
      loading: false,
      duAnSelected: {} as DuAnDTO,
      hocVien: {} as HocVienDTO,
      landing: false,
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
          name: this.$store.state.language().component.duAnCuaToi.tatCa,
        },
      ],
    };
  },
  created() {
    this.landing = true;
    this.getHocVienByUser();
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
          text:  this.$store.state.language().component.duAnCuaToi.congViec,
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  methods: {
    showModalThemSuaDuAn(isUpdate: boolean, item: any) {
      (this.$refs.ModalThemSuaDuAn as any).show(isUpdate, item);
    },
    showModalQuyenDuAn(duAnId: number) {
      (this.$refs.ModalThemSuaQuyenDuAn as any).show(duAnId);
    },

    getDanhSAchDuAn(filters: GetDuAnParams) {
      DuAnApi.getDuAn(filters)
        .then((res) => {
          this.danhSachDuAn = res.data;
          for (var i = 0; i < this.danhSachDuAn.length; i++) {
            this.danhSachDuAn[
              i
            ].linkQuanLiViec = `/congviec/quanlynhomviec/${this.danhSachDuAn[i].id}`;
          }
          this.totalItems = res.pagination.totalItems;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
          this.landing = false;
        });
    },
    formatDate(date: Date) {
      if (!date) {
        return this.language.thatBai2;
      } else return this.$moment(date).format("DD/MM/YY");
    },
    getHocVienByUser() {
      AccountApi.getHocVienByUser()
        .then((res) => {
          this.hocVien = res;
          this.filters.hocVienId = this.hocVien.id;
          this.getDanhSAchDuAn(this.filters);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
  },
});
</script>
