<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyMonHoc"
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
                  v-model="searchParamsMonHoc.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getMonHoc(searchParamsMonHoc)"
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
                    @keyup.enter="getMonHoc(searchParamsMonHoc)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{ language.nhanEnterDeTimKiem }}</span>
              </v-tooltip>
            </div>
            <div style="width: 250px">
              <v-autocomplete
                :loading="loading"
                v-model="searchParamsMonHoc.khoaHocId"
                :items="dskhoaHoc"
                item-value="id"
                item-text="tenKhoa"
                :placeholder="language.chonKhoaHoc"
                @input="getMonHoc(searchParamsMonHoc)"
                clearable
                solo
                flat
                dense
                hide-details
                class="mt-0 ml-3 wrapper-filters"
              ></v-autocomplete>
            </div>
            <v-btn
              class="elevation-0 bg-gradient--lightblue ml-3"
              dark
              @click="showModalThemSua(false, 0)"
              >{{ language.themMoi }}</v-btn
            >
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
                  @keyup.enter="getMonHoc(searchParamsMonHoc)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="monHoc"
              :headers="tableHeader"
              @update:options="getMonHoc"
              :options.sync="searchParamsMonHoc"
              :loading="loading"
              :server-items-length="totalItems"
              :page.sync="searchParamsMonHoc.page"
              hide-default-footer
              @page-count="pageCount = $event"
              class="q-datatable"
            >
              <template v-slot:item.thaotac="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  class="bg-gradient--lightblue ma-1"
                  @click="showModalThemSua(true, item.id)"
                >
                  <v-icon small>mdi-square-edit-outline</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  class="bg-gradient--cherry ma-1"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.tenKhoaHoc="{ item }">
                {{
                  item.tenKhoaHoc && item.tenKhoaHoc.length !== 0
                    ? item.tenKhoaHoc.join(", ")
                    : ""
                }}
              </template>
              <template v-slot:item.soNgayHoanThanh="{ item }">
                {{
                  item.soNgayHoanThanh
                    ? item.soNgayHoanThanh + language.ngay
                    : language.khongGioiHan
                }}
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <div></div>
                  <v-pagination
                    v-model="searchParamsMonHoc.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getMonHoc(searchParamsMonHoc)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>
      <modal-mon-hoc
        ref="modalMonHoc"
        @getLaiDs="getMonHoc(searchParamsMonHoc)"
      ></modal-mon-hoc>
      <v-dialog v-model="dialogConfirmDelete" max-width="290">
        <v-card>
          <v-card-title class="headline">{{
            language.xacNhanXoa
          }}</v-card-title>
          <v-card-text class="pt-3">{{
            language.banCoChacMuonXoa
          }}</v-card-text>
          <v-card-actions>
            <v-spacer></v-spacer>
            <v-btn
              :disabled="deleting"
              @click.native="dialogConfirmDelete = false"
              text
              >{{ language.huy }}</v-btn
            >
            <v-btn
              :disabled="deleting"
              :loading="deleting"
              color="red darken-1"
              @click="deleteItem"
              text
              >{{ language.xacNhan }}</v-btn
            >
          </v-card-actions>
        </v-card>
      </v-dialog>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalMonHoc from "./ModalMonHoc.vue";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import { MonHocDTO } from "@/models/MonHocDTO";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
export default Vue.extend({
  components: {
    ModalMonHoc,
  },
  data() {
    return {
      language: this.$store.state.language().component.monHoc2,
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
          name: this.$store.state.language().component.monHoc2.tatCa,
        },
      ],
      loading: false,
      landing: false,
      showFilter: true,
      searchParamsMonHoc: { itemsPerPage: 10, page: 1 } as GetMonHocParams,
      dialogConfirmDelete: false,
      dskhoaHoc: [] as KhoaHocDTO[],
      monHoc: [] as MonHocDTO[],
      deleting: false,
      selected: {} as any,
      tableHeader: [
        { text: this.$store.state.language().component.monHoc2.khoa, value: "tenKhoaHoc", sortable: false, align: "center" },
        { text: this.$store.state.language().component.monHoc2.monHoc, value: "tenMon", sortable: false, align: "center" },
        { text:  this.$store.state.language().component.monHoc2.kh, value: "kyHieu", sortable: false, align: "center" },
        {
          text:  this.$store.state.language().component.monHoc2.soBaiTap,
          value: "tongSoBaiTap",
          sortable: false,
          align: "center",
        },
        {
          text:  this.$store.state.language().component.monHoc2.gioiHan,
          value: "soNgayHoanThanh",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.monHoc2.tiLeCanDat,
          value: "tiLeCanDat",
          sortable: false,
          align: "center",
        },
        {
          text:this.$store.state.language().component.monHoc2.thaoTac,
          value: "thaotac",
          sortable: false,
          align: "center",
        },
      ],
      totalItems: 0 as number | undefined,
      keywords: null as any,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: "Home",
          disabled: false,
          href: "#/",
          exact: true,
        },
        {
          text: this.language.danhSachMonHoc,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
    getPageText(): any {
      let start =
        this.searchParamsMonHoc.page && this.searchParamsMonHoc.itemsPerPage
          ? (this.searchParamsMonHoc.page - 1) *
              this.searchParamsMonHoc.itemsPerPage +
            1
          : 1;
      let end = undefined as any;
      if (this.searchParamsMonHoc.itemsPerPage === -1) {
        end = this.totalItems;
      } else {
        end =
          this.searchParamsMonHoc.page && this.searchParamsMonHoc.itemsPerPage
            ? (this.searchParamsMonHoc.page - 1) *
                this.searchParamsMonHoc.itemsPerPage +
              this.monHoc.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  watch: {
    "searchParamsMonHoc.itemsPerPage": function (newVal) {
      if (newVal === -1) this.searchParamsMonHoc.page = 1;
    },
    "searchParamsMonHoc.khoaHocId": function (newVal) {
      this.searchParamsMonHoc.page = 1;
    },
    keywords: function (newVal) {
      this.searchParamsMonHoc.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getMonHoc(this.searchParamsMonHoc);
      }
    },
  },
  created() {
    this.landing = true;
    this.getMonHoc(this.searchParamsMonHoc);
    this.getKhoaHocs();
  },
  methods: {
    showModalThemSua(isUpdate: boolean, id: number) {
      (this.$refs.modalMonHoc as any).show(isUpdate, id);
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
    getMonHoc(searchParamsMonHoc: GetMonHocParams): void {
      this.loading = true;
      searchParamsMonHoc.keywords = this.keywords;
      MonHocApi.getMonHoc(searchParamsMonHoc)
        .then((res) => {
          this.monHoc = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    deleteItem(): void {
      this.deleting = true;
      // call api delete
      MonHocApi.deleteMonHoc(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai2);
          this.getMonHoc(this.searchParamsMonHoc);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    getKhoaHocs() {
      KhoaHocApi.getKhoaHoc({ itemsPerPage: -1 } as GetKhoaHocParams)
        .then((res) => {
          this.dskhoaHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai4);
        });
    },
  },
});
</script>
<style scoped lang="scss">
.v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>
