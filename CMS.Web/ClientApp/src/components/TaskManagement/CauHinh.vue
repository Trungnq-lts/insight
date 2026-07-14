<template>
  <v-container class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <div>
        <v-breadcrumbs class="px-3 py-0 item-bread" :items="breadcrumbs">
          <template v-slot:divider>
            <v-icon>mdi-chevron-right</v-icon>
          </template>
          <template v-slot:item="{ item }">
            <v-breadcrumbs-item :href="item.href" :disabled="item.disabled">
              {{ item.text }}
            </v-breadcrumbs-item>
          </template>
        </v-breadcrumbs>
      </div>
      <div class="mb-3">
        <span class="px-3 page-header__title">{{
          language.quanLyTrangThai
        }}</span>
      </div>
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
                    {{
                      filtersTrangThai.itemsPerPage === -1
                        ? "tất cả"
                        : filtersTrangThai.itemsPerPage
                    }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="filtersTrangThai.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLstTrangThai"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getDanhSachTrangThai(filtersTrangThai)"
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
                v-model="filtersTrangThai.keywords"
                @input="getDanhSachTrangThai(filtersTrangThai)"
              ></v-text-field>
            </div>
            <v-btn
              elevation="0"
              class="bg-gradient--lightblue"
              dark
              @click="showModalThemSuaTrangThai(false, {})"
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
              v-model="filtersTrangThai.keywords"
              @input="getDanhSachTrangThai(filtersTrangThai)"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachTrangThai"
              :headers="tableHeaderTrangThai"
              @update:options="getDanhSachTrangThai"
              :options.sync="filtersTrangThai"
              :page.sync="filtersTrangThai.page"
              :server-items-length="totalItemsTrangThai"
              hide-default-footer
              @page-count="pageCount = $event"
            >
              <template v-slot:item.thaotac="{ item }">
                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--lightblue mr-2"
                      @click="showModalThemSuaTrangThai(true, item)"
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
                      class="bg-gradient--cherry"
                    >
                      <v-icon size="15">mdi-trash-can-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.xoa }}</span>
                </v-tooltip>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filtersTrangThai.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    @input="getDanhSachTrangThai(filtersTrangThai)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>

      <div class="mb-3 pt-5">
        <span class="px-3 page-header__title">{{ language.quanLyVaiTro }}</span>
      </div>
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
                    {{
                      filtersQuyen.itemsPerPage === -1
                        ? language.tatCa
                        : filtersQuyen.itemsPerPage
                    }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="filtersQuyen.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLstQuyen"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getDanhSachQuyen(filtersQuyen)"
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
                v-model="filtersQuyen.keywords"
                @input="getDanhSachQuyen(filtersQuyen)"
              ></v-text-field>
            </div>
            <v-btn
              elevation="0"
              class="bg-gradient--lightblue"
              dark
              @click="showModalThemSuaQuyen(false, {})"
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
              v-model="filtersQuyen.keywords"
              @input="getDanhSachQuyen(filtersQuyen)"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachQuyen"
              :headers="tableHeaderQuyen"
              @update:options="getDanhSachQuyen"
              :options.sync="filtersQuyen"
              :page.sync="filtersQuyen.page"
              :server-items-length="totalItemsQuyen"
              hide-default-footer
              @page-count="pageCountQuyen = $event"
            >
              <template v-slot:item.thaoTac="{ item }">
                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      @click="showModalThemSuaQuyen(true, item)"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--lightblue mr-2"
                    >
                      <v-icon small>mdi-square-edit-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.sua }}</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      @click="confirmDeleteQuyen(item)"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--cherry"
                    >
                      <v-icon small>mdi-trash-can-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.xoa }}</span>
                </v-tooltip>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filtersQuyen.page"
                    class="my-3"
                    :length="pageCountQuyen"
                    circle
                    @input="getDanhSachQuyen(filtersQuyen)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>

      <div class="mb-3 pt-5">
        <span class="px-3 page-header__title">{{
          language.quanLyLoaiCongViec
        }}</span>
      </div>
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
                    {{
                      filtersLCV.itemsPerPage === -1
                        ? "tất cả"
                        : filtersLCV.itemsPerPage
                    }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="filtersLCV.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLstLCV"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getDanhSachLoaiCongViec(filtersLCV)"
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
                v-model="filtersLCV.keywords"
                @input="getDanhSachLoaiCongViec(filtersLCV)"
              ></v-text-field>
            </div>
            <v-btn
              elevation="0"
              class="bg-gradient--lightblue"
              dark
              @click="showModalThemSuaLoaiCongViec(false, {})"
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
              v-model="filtersLCV.keywords"
              @input="getDanhSachLoaiCongViec(filtersLCV)"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachLoaiCongViec"
              :headers="tableHeaderLCV"
              @update:options="getDanhSachLoaiCongViec"
              :options.sync="filtersLCV"
              :page.sync="filtersLCV.page"
              :server-items-length="totalItemsLCV"
              hide-default-footer
              @page-count="pageCountLCV = $event"
            >
              <template v-slot:item.thaoTac="{ item }">
                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      color="primary"
                      @click="showModalThemSuaLoaiCongViec(true, item)"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--lightblue"
                    >
                      <v-icon small>mdi-square-edit-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>mdi-square-edit-outline</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      @click="confirmDeleteLCV(item)"
                      fab
                      x-small
                      dark
                      depressed
                      class="bg-gradient--cherry"
                    >
                      <v-icon small>mdi-trash-can-outline</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.xoa }}</span>
                </v-tooltip>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filtersLCV.page"
                    class="my-3"
                    :length="pageCountLCV"
                    circle
                    @input="getDanhSachLoaiCongViec(filtersLCV)"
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
      ref="modalThemSuaTrangThai"
      @updated="getDanhSachTrangThai(filtersTrangThai)"
    ></modal-them-sua-trang-thai>
    <v-dialog v-model="dialogConfirmDeleteTrangThai" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.des }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteTrangThai = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loadingTrangThai="loadingTrangThai"
            color="red darken-1"
            text
            @click="deleteTrangThai"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>

    <modal-them-sua-quyen
      ref="modalThemSuaQuyen"
      @updated="getDanhSachQuyen(filtersQuyen)"
    ></modal-them-sua-quyen>
    <v-dialog v-model="dialogConfirmDeleteQuyen" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteQuyen = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loadingQuyen="loadingQuyen"
            color="red darken-1"
            text
            @click="deleteQuyen"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>

    <modal-them-sua-loai-cong-viec
      ref="modalThemSuaLoaiCongViec"
      @updated="getDanhSachLoaiCongViec(filtersLCV)"
    ></modal-them-sua-loai-cong-viec>
    <v-dialog v-model="dialogConfirmDeleteLCV" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteLCV = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loadingLCV="loadingLCV"
            color="red darken-1"
            text
            @click="deleteLoaiCongViec"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { TrangThaiDTO } from "@/models/TaskManagement/TrangThaiDTO";
import TrangThaiApi, {
  GetTrangThaiParams,
} from "../../apiResources/TaskManagement/TrangThaiApi";
import ModalThemSuaTrangThai from "./ModalThemSuaTrangThai.vue";
import ModalThemSuaQuyen from "./ModalThemSuaQuyen.vue";
import QuyenApi, {
  GetQuyenParams,
} from "../../apiResources/TaskManagement/QuyenApi";
import { QuyenDTO } from "../../models/TaskManagement/QuyenDTO";
import ModalThemSuaLoaiCongViec from "./ModalThemSuaLoaiCongViec.vue";
import LoaiCongViecApi, {
  GetLoaiCongViecParams,
} from "@/apiResources/TaskManagement/LoaiCongViecApi";
import { LoaiCongViecDTO } from "@/models/TaskManagement/LoaiCongViecDTO";
export default Vue.extend({
  components: {
    ModalThemSuaTrangThai,
    ModalThemSuaQuyen,
    ModalThemSuaLoaiCongViec,
  },
  data() {
    return {
      language: this.$store.state.language().component.cauHinh,
      dialogConfirmDeleteTrangThai: false,
      tableHeaderTrangThai: [
        {
          text: this.$store.state.language().component.cauHinh.tenTrangThai,
          value: "tenTrangThai",
          fixed: true,
          width: "150px",
          sortable: false,
          align: "center",
        },

        {
          text: this.$store.state.language().component.cauHinh.thaoTac,
          value: "thaotac",
          fixed: true,
          width: "120px",
          sortable: false,
          align: "center",
        },
      ],
      filtersTrangThai: { itemsPerPage: -1 } as GetTrangThaiParams,
      totalItemsTrangThai: 0 as number | undefined,
      danhSachTrangThai: [] as TrangThaiDTO[],
      loadingTrangThai: false,
      trangThai: {} as TrangThaiDTO,
      landing: false,
      itemsPerPageTextLstTrangThai: [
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
          name: this.$store.state.language().component.cauHinh.tatCa,
        },
      ],
      dialogConfirmDeleteQuyen: false,
      quyenSelected: {} as QuyenDTO,
      tableHeaderQuyen: [
        {
          text: this.$store.state.language().component.cauHinh.tenVaiTro,
          value: "tenQuyen",
          fixed: true,
          width: "10px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.cauHinh.thaoTac,
          value: "thaoTac",
          fixed: true,
          width: "10px",
          sortable: false,
          align: "center",
        },
      ],
      danhSachQuyen: [] as QuyenDTO[],
      quyen: {} as QuyenDTO,
      filtersQuyen: { itemsPerPage: -1 } as GetQuyenParams,
      totalItemsQuyen: 0 as number | undefined,
      loadingQuyen: false,
      itemsPerPageTextLstQuyen: [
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
          name: this.$store.state.language().component.cauHinh.tatCa,
        },
      ],
      dialogConfirmDeleteLCV: false,
      loaiCongViecSelected: {} as LoaiCongViecDTO,
      tableHeaderLCV: [
        {
          text: this.$store.state.language().component.cauHinh.tenLoaiCongViec,
          value: "tenLoaiCongViec",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.cauHinh.thaoTac,
          value: "thaoTac",
          fixed: true,
          sortable: false,
          align: "center",
        },
      ],
      danhSachLoaiCongViec: [] as LoaiCongViecDTO[],
      loaiCongViec: {} as LoaiCongViecDTO,
      filtersLCV: { itemsPerPage: -1 } as GetLoaiCongViecParams,
      totalItemsLCV: 0 as number | undefined,
      loadingLCV: false,
      itemsPerPageTextLstLCV: [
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
          name: this.$store.state.language().component.cauHinh.tatCa,
        },
      ],
    };
  },
  created() {
    this.getDanhSachTrangThai(this.filtersTrangThai);
    this.getDanhSachQuyen(this.filtersQuyen);
    this.getDanhSachLoaiCongViec(this.filtersLCV);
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
          text: this.language.cauHinh,
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  methods: {
    showModalThemSuaTrangThai(isUpdate: boolean, item: any) {
      (this.$refs.modalThemSuaTrangThai as any).show(isUpdate, item);
    },
    showModalThemSuaLSCTCongViec(isUpdate: boolean, item: any) {
      (this.$refs.modalThemSuaLichSuChiTietCongViec as any).show(
        isUpdate,
        item
      );
    },

    getDanhSachTrangThai(filtersTrangThai: GetTrangThaiParams) {
      TrangThaiApi.getTrangThai(filtersTrangThai)
        .then((res) => {
          this.danhSachTrangThai = res.data;
          this.totalItemsTrangThai = res.pagination.totalItems;
          this.landing = false;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
          this.landing = false;
        });
    },

    confirmDelete(trangThai: any): void {
      this.dialogConfirmDeleteTrangThai = true;
      this.trangThai = trangThai;
    },
    deleteTrangThai(): void {
      TrangThaiApi.deleteTrangThai(this.trangThai.id)
        .then((res) => {
          this.dialogConfirmDeleteTrangThai = false;
          this.getDanhSachTrangThai(this.filtersTrangThai);
        })
        .catch((res) => {
          this.loadingTrangThai = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    showModalThemSuaQuyen(isUpdate: boolean, item: any) {
      (this.$refs.modalThemSuaQuyen as any).show(isUpdate, item);
    },
    getDanhSachQuyen(filtersQuyen: GetQuyenParams) {
      QuyenApi.getQuyen(filtersQuyen)
        .then((res) => {
          this.danhSachQuyen = res.data;
          this.totalItemsQuyen = res.pagination.totalItems;
          this.landing = false;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
          this.landing = false;
        });
    },
    confirmDeleteQuyen(quyen: any): void {
      this.dialogConfirmDeleteQuyen = true;
      this.quyenSelected = quyen;
    },
    deleteQuyen(): void {
      QuyenApi.deleteQuyen(this.quyenSelected.id)
        .then((res) => {
          this.dialogConfirmDeleteQuyen = false;
          this.getDanhSachQuyen(this.filtersQuyen);
        })
        .catch((res) => {
          this.loadingQuyen = false;
          this.$snotify.error(this.language.thatBai4);
        });
    },
    showModalThemSuaLoaiCongViec(isUpdate: boolean, item: any) {
      (this.$refs.modalThemSuaLoaiCongViec as any).show(isUpdate, item);
    },
    getDanhSachLoaiCongViec(filtersLCV: GetLoaiCongViecParams) {
      LoaiCongViecApi.getLoaiCongViec(filtersLCV)
        .then((res) => {
          this.danhSachLoaiCongViec = res.data;
          this.totalItemsLCV = res.pagination.totalItems;
          this.landing = false;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai5);
          this.landing = false;
        });
    },
    confirmDeleteLCV(loaiCongViec: any): void {
      this.dialogConfirmDeleteLCV = true;
      this.loaiCongViecSelected = loaiCongViec;
    },
    deleteLoaiCongViec(): void {
      LoaiCongViecApi.deleteLoaiCongViec(this.loaiCongViecSelected.id)
        .then((res) => {
          this.dialogConfirmDeleteLCV = false;
          this.getDanhSachLoaiCongViec(this.filtersLCV);
        })
        .catch((res) => {
          this.loadingLCV = false;
          this.$snotify.error(this.language.thatBai6);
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
</style>
