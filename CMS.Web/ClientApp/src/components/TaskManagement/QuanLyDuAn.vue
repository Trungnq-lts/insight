<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyNhomViec"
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
            <v-btn
              elevation="0"
              class="bg-gradient--lightblue"
              dark
              @click="showModalThemSuaDuAn(false, {})"
              >{{ language.themMoi }}</v-btn
            >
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
              @update:options="getDanhSAchDuAn"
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
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--lightblue mr-1"
                      @click="showModalThemSuaDuAn(true, item)"
                    >
                      <v-icon size="15">mdi-square-edit-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.sua }}</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      @click="confirmDelete(item)"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--cherry mr-1"
                    >
                      <v-icon small>mdi-trash-can-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.xoa }}</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      :to="item.linkQuanLiViec"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--lightblue mr-1"
                      v-on="on"
                    >
                      <v-icon>mdi-calendar-check</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.quanLyViec }}</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      :disabled="isOverdue(item.thoiGianHetHan)"
                      @click="showModalQuyenDuAn(item.id)"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--lightblue"
                      v-on="on"
                    >
                      <v-icon small>mdi-account</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.des }}</span>
                </v-tooltip>
              </template>

              <template v-slot:item.soLuongThanhVien="{ item }">
                <span class="mt-4">{{ item.soLuongThanhVien }}</span>
                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      @click="showModalThemNhanSu(item)"
                      v-on="on"
                      color="blue"
                      icon
                      class="mt-0"
                    >
                      <v-icon>mdi-eye-settings</v-icon>
                    </v-btn>
                  </template>
                  <span>
                    {{
                      isOverdue(item.thoiGianHetHan)
                        ? language.xemNhanSu
                        : language.capNhatNhanSu
                    }}
                  </span>
                </v-tooltip>
              </template>

              <template v-slot:item.tinhTrangViec="{ item }">
                <span v-if="item.trangThaiDuAn.length == 0">{{
                  language.chuaCoTrangThaiViec
                }}</span>
                <span
                  v-for="(item, indexTrangThai) in item.trangThaiDuAn"
                  :key="indexTrangThai"
                  class="pt-3 mr-3"
                  >{{ item.trangThai.tenTrangThai }}:{{
                    item.soLuongCongViec
                  }}</span
                >

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      :disabled="isOverdue(item.thoiGianHetHan)"
                      @click="showModalThemSuaTrangThai(item)"
                      v-on="on"
                      color="blue"
                      icon
                      class="mb-1"
                    >
                      <v-icon>mdi-eye-settings</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.themTrangThai }}</span>
                </v-tooltip>
              </template>

              <template v-slot:item.thoigian="{ item }">
                <div>
                  {{
                    formatDate(item.thoiGianTao) == language.khongXacDinh &&
                    formatDate(item.thoiGianHetHan) == language.khongXacDinh
                      ? language.khongXacDinh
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
                    @input="getDanhSAchDuAn(filters)"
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
    <modal-them-sua-trang-thai
      ref="ModalThemSuaTrangThai"
      @updated="getDanhSAchDuAn(filters)"
    ></modal-them-sua-trang-thai>
    <modal-them-sua-du-an
      ref="ModalThemSuaDuAn"
      @updated="getDanhSAchDuAn(filters)"
    ></modal-them-sua-du-an>
    <modal-them-sua-nhan-su
      ref="modalThemSuaNhanSu"
      @updated="getDanhSAchDuAn(filters)"
    ></modal-them-sua-nhan-su>
    <modal-them-sua-quyen-du-an
      ref="ModalThemSuaQuyenDuAn"
      @updated="getDanhSAchDuAn(filters)"
    ></modal-them-sua-quyen-du-an>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteDuAn"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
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

export default Vue.extend({
  components: {
    ModalThemSuaNhanSu,
    ModalThemSuaDuAn,
    ModalThemSuaTrangThai,
    ModalThemSuaQuyenDuAn,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyDuAn,
      landing: false,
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
          text: this.$store.state.language().component.quanLyDuAn.themNhomViec,
          value: "tenDuAn",
          fixed: true,
          width: "150px",
          sortable: false,
          align: "left",
        },
        {
          text: this.$store.state.language().component.quanLyDuAn.thoiGian,
          value: "thoigian",
          fixed: true,
          width: "120px",
          sortable: false,
          align: "left",
        },
        {
          text: this.$store.state.language().component.quanLyDuAn.soNS,
          value: "soLuongThanhVien",
          fixed: true,
          width: "20px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.quanLyDuAn.tinhTrangViec,
          value: "tinhTrangViec",
          fixed: true,
          width: "350px",
          sortable: false,
          align: "left",
        },
        {
          text: this.$store.state.language().component.quanLyDuAn.thaoTac,
          value: "thaotac",
          fixed: true,
          width: "140px",
          sortable: false,
          align: "center",
        },
      ],
      filters: { itemsPerPage: 10 } as GetDuAnParams,
      totalItems: 0 as number | undefined,
      danhSachDuAn: [] as DuAnDTO[],
      loading: false,
      duAnSelected: {} as DuAnDTO,
      today: new Date(),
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
          name: this.$store.state.language().component.quanLyDuAn.tatCa,
        },
      ],
    };
  },
  created() {
    this.landing = true;
    this.getDanhSAchDuAn(this.filters);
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
          text: this.language.congViec,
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
              this.danhSachDuAn.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  watch: {
    "filter.itemsPerPage": function (newVal) {
      if (newVal === -1) this.filters.page = 1;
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
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    formatDate(date: Date) {
      if (!date) {
        return this.language.thatBai2;
      } else return this.$moment(date).format("DD/MM/YY");
    },
    deleteDuAn(): void {
      DuAnApi.deleteDuAn(this.duAnSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getDanhSAchDuAn(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai3);
        });
    },
    confirmDelete(duAn: any): void {
      this.dialogConfirmDelete = true;
      this.duAnSelected = duAn;
    },
    //modal them trang thai
    showModalThemSuaTrangThai(item: any) {
      (this.$refs.ModalThemSuaTrangThai as any).show(item);
    },
    //modal them nhan su
    showModalThemNhanSu(item: any) {
      (this.$refs.modalThemSuaNhanSu as any).show(item);
    },
    isOverdue(date: Date) {
      return this.$moment(this.today).isAfter(date, "day");
    },
  },
});
</script>
