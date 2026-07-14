<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.thuVienCauHoi"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg mb-4">
        <v-card-title class="px-5 py-3">
          <span class="q-card-title">{{language.timKiemNangCao}}</span>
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
                <v-col cols="12" md="4" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.dangCauHoi}}</span>
                  <v-autocomplete
                    v-model="searchParamsCauHoi.dangCauHoiId"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                    :items="dsDangCauHoi"
                    item-value="id"
                    item-text="tenDangCauHoi"
                    @input="getAllCauHoi(searchParamsCauHoi)"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="4" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.khoCauHoi}}</span>
                  <v-autocomplete
                    v-model="searchParamsCauHoi.khoCauHoiId"
                    :items="dsKhoCauHoi"
                    item-value="id"
                    item-text="tenKhoCauHoi"
                    @input="getAllCauHoi(searchParamsCauHoi)"
                    hide-details
                    solo
                    flat
                    dense
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="4" class="mb-2 py-0">
                  <span class="q-input-label">{{language.mucDoCauHoi}}</span>
                  <v-autocomplete
                    v-model="searchParamsCauHoi.mucDoId"
                    :items="dsMucDo"
                    item-value="id"
                    item-text="tenMucDo"
                    @input="getAllCauHoi(searchParamsCauHoi)"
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
                    {{language.hienThi}}
                    {{ getPageText }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="searchParamsCauHoi.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getAllCauHoi(searchParamsCauHoi)"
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
                    @keyup.enter="getAllCauHoi(searchParamsCauHoi)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{language.nhanEnterDeTimKiem}}</span>
              </v-tooltip>
            </div>
            <v-btn
              v-if="isMobile"
              fab
              height="40"
              width="40"
              depressed
              class="bg-gradient--lightblue"
              dark
              @click="showModalThemSua(false, 0)"
              ><v-icon>add</v-icon>
            </v-btn>
            <v-btn
              v-else
              class="elevation-0 bg-gradient--lightblue"
              dark
              @click="showModalThemSua(false, 0)"
              >{{language.themMoi}}</v-btn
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
                  @keyup.enter="getAllCauHoi(searchParamsCauHoi)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{language.des}}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="dsCauHoi"
              :headers="tableHeader"
              @update:options="getAllCauHoi"
              :options.sync="searchParamsCauHoi"
              :page.sync="searchParamsCauHoi.page"
              :server-items-length="totalItems"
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
                  :loading="loading"
                  @click="showModalThemSua(true, item.id)"
                  icon="mdi-square-edit-outline"
                  class="bg-gradient--lightblue ma-1"
                >
                  <v-icon small>mdi-square-edit-outline</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--cherry ma-1"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.tenCauHoi="{ item }">
                <v-menu
                  v-model="item.showTenCauHoi"
                  rounded="lg"
                  bottom
                  right
                  offset-y
                  :close-on-content-click="false"
                >
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      depressed
                      color="#e4e6eb"
                      style="color: #1876f2"
                    >
                      {{language.hienThi}}
                    </v-btn>
                  </template>

                  <v-card max-width="500">
                    <q-card-title
                      :title="item.kyHieu"
                      @click="item.showTenCauHoi = false"
                    ></q-card-title>
                    <perfect-scrollbar class="pa-4" style="max-height: 250px">
                      <raw-extension :content="item.tenCauHoi"></raw-extension>
                    </perfect-scrollbar>
                  </v-card>
                </v-menu>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="searchParamsCauHoi.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getAllCauHoi(searchParamsCauHoi)"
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
    <modal-add-edit-cau-hoi
      ref="modalAddEditCauHoi"
      @updated="getAllCauHoi(searchParamsCauHoi)"
    ></modal-add-edit-cau-hoi>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{language.xacNhanXoa}}</v-card-title>
        <v-card-text class="pt-3">{{language.banCoChac}}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            :disabled="deleting"
            @click.native="dialogConfirmDelete = false"
            text
            >{{language.huy}}</v-btn
          >
          <v-btn
            :disabled="deleting"
            :loading="deleting"
            color="red darken-1"
            @click="deleteItem"
            text
            >{{language.xacNhan}}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalAddEditCauHoi from "./ModalAddEditCauHoi.vue";
import CauHoiApi, { GetCauHoiParams } from "@/apiResources/CauHoiApi";
import DangCauHoiApi from "@/apiResources/DangCauHoiApi";
import { CauHoiDTO } from "@/models/TestOnline/CauHoiDTO";
import { DangCauHoiDTO } from "@/models/TestOnline/DangCauHoiDTO";
import { KhoCauHoiDTO } from "../../models/TestOnline/KhoCauHoiDTO";
import KhoCauHoiApi from "@/apiResources/KhoCauHoiApi";
import MucDoApi, { GetMucDoParams } from "@/apiResources/MucDoApi";
import { MucDoDTO } from "@/models/TestOnline/MucDoDTO";
export default Vue.extend({
  components: { ModalAddEditCauHoi },
  data() {
    return {
      language: this.$store.state.language().component.quanLyCauHoi,
      dialogConfirmDelete: false,
      dsCauHoi: [] as CauHoiDTO[],
      dsDangCauHoi: [] as DangCauHoiDTO[],
      dsKhoCauHoi: [] as KhoCauHoiDTO[],
      dsMucDo: [] as MucDoDTO[],
      loading: false,
      deleting: false,
      selected: {} as any,
      isUpdate: false,
      searchParamsCauHoi: { itemsPerPage: 10 } as GetCauHoiParams,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyCauHoi.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 110,
        },
        {
          text: this.$store.state.language().component.quanLyCauHoi.tenCauHoi,
          value: "tenCauHoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyCauHoi.kyHieu,
          value: "kyHieu",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyCauHoi.dang,
          value: "dangCauHoi.tenDangCauHoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyCauHoi.thuocKho,
          value: "khoCauHoi.tenKhoCauHoi",
          align: "center",
          sortable: false,
          width: 100,
        },
        {
          text: this.$store.state.language().component.quanLyCauHoi.doKho,
          value: "mucDo.tenMucDo",
          align: "center",
          sortable: false,
          width: 100,
        },
      ],
      totalItems: 0 as number | undefined,
      landing: false,
      showFilter: true,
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
          name:this.$store.state.language().component.quanLyCauHoi.tatCa,
        },
      ],
      keywords: null as any,
      cardTenCauHoi: null as any,
    };
  },
  created() {
    this.getAllCauHoi(this.searchParamsCauHoi);
    this.getDSDangCauHoi();
    this.getDSKhoCauHoi();
    this.getDSMucDo();
    this.landing = true;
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
          text: "Test Online",
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
    getPageText(): any {
      let start =
        this.searchParamsCauHoi.page && this.searchParamsCauHoi.itemsPerPage
          ? (this.searchParamsCauHoi.page - 1) *
              this.searchParamsCauHoi.itemsPerPage +
            1
          : 1;
      let end = undefined as any;
      if (this.searchParamsCauHoi.itemsPerPage === -1) {
        end = this.totalItems;
      } else {
        end =
          this.searchParamsCauHoi.page && this.searchParamsCauHoi.itemsPerPage
            ? (this.searchParamsCauHoi.page - 1) *
                this.searchParamsCauHoi.itemsPerPage +
              this.dsCauHoi.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  watch: {
    "searchParamsCauHoi.itemsPerPage": function (newVal) {
      if (newVal === -1) this.searchParamsCauHoi.page = 1;
    },
    keywords: function (newVal) {
      this.searchParamsCauHoi.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getAllCauHoi(this.searchParamsCauHoi);
      }
    },
  },
  methods: {
    showModalThemSua(isUpdate: boolean, id: number) {
      (this.$refs.modalAddEditCauHoi as any).show(isUpdate, id);
    },
    getDSDangCauHoi() {
      DangCauHoiApi.getDangCauHoi({ itemsPerPage: -1 }).then((res) => {
        this.dsDangCauHoi = res.data;
      });
    },
    getDSMucDo() {
      MucDoApi.getMucDo({ itemsPerPage: -1 }).then((res) => {
        this.dsMucDo = res.data;
      });
    },
    getDSKhoCauHoi() {
      KhoCauHoiApi.getKhoCauHoi({ itemsPerPage: -1 }).then((res) => {
        this.dsKhoCauHoi = res.data;
      });
    },
    getAllCauHoi(searchParamsCauHoi: GetCauHoiParams): void {
      this.loading = true;
      searchParamsCauHoi.keywords = this.keywords;
      CauHoiApi.getCauHoi(searchParamsCauHoi)
        .then((res) => {
          this.dsCauHoi = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
          this.landing = false;
        });
    },

    deleteItem(): void {
      this.deleting = true;
      // call api delete
      CauHoiApi.deleteCauHoi(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai2);
          this.getAllCauHoi(this.searchParamsCauHoi);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
  },
});
</script>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>