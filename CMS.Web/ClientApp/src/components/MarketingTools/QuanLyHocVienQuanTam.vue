<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyHocVienQuanTam"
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
                  <span class="q-input-label">{{ language.trangThai }}</span>
                  <v-autocomplete
                    :items="danhSachTrangThai"
                    item-text="name"
                    item-value="id"
                    :placeholder="language.chonTrangThai"
                    v-model="filters.trangThaiHienTai"
                    @input="getNguoiDungQuanTams(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    :loading="loading"
                    :disabled="loading"
                    class="mt-0"
                  >
                  </v-autocomplete>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.ngayCapNhat }}</span>
                  <v-datepicker
                    solo
                    flat
                    dense
                    class="datepicker-input"
                    hide-details
                    :loading="loading"
                    :disabled="loading"
                    v-model="filters.ngayCapNhatTrangThai"
                    @input="getNguoiDungQuanTams(filters)"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{ language.ngayTao }}</span>
                  <v-autocomplete
                    :items="danhSachNguoiTao"
                    item-text="hoTen"
                    item-value="id"
                    v-model="filters.creatorId"
                    @input="getNguoiDungQuanTams(filters)"
                    hide-details
                    solo
                    flat
                    dense
                    :loading="loading"
                    :disabled="loading"
                    class="mt-0"
                  >
                  </v-autocomplete>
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
                  v-model="filters.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getNguoiDungQuanTams(filters)"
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
                    @keyup.enter="getNguoiDungQuanTams(filters)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{ language.nhanEnterDeTimKiem }}</span>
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
                  :placeholder="language.themMoi"
                  prepend-inner-icon="search"
                  v-model="keywords"
                  @keyup.enter="getNguoiDungQuanTams(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachNguoiDungQuanTam"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getNguoiDungQuanTams"
              :options.sync="filters"
              :server-items-length="totalItems"
              :page.sync="filters.page"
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
                  :disabled="!isMyData(item.creatorId)"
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
                  :loading="loading"
                  :disabled="!isMyData(item.creatorId)"
                  class="bg-gradient--cherry ma-1"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
                <template
                  v-if="
                    item.trangThaiHienTai === 3 || item.trangThaiHienTai === 4
                  "
                >
                  <v-menu offset-y>
                    <template v-slot:activator="{ on: menu }">
                      <v-tooltip top>
                        <template v-slot:activator="{ on: tooltip }">
                          <v-btn
                            fab
                            x-small
                            dark
                            depressed
                            :loading="loading"
                            :disabled="!isMyData(item.creatorId)"
                            :class="
                              item.trangThaiHienTai === 4
                                ? 'bg-gradient--lightgreen ma-1'
                                : 'bg-gradient--lightblue ma-1'
                            "
                            v-on="{ ...tooltip, ...menu }"
                          >
                            <v-icon size="17">{{
                              item.trangThaiHienTai === 4
                                ? "mdi-check-outline"
                                : "mdi-phone-in-talk"
                            }}</v-icon>
                          </v-btn>
                        </template>
                        <span>{{
                          item.trangThaiHienTai === 4
                            ? language.daThemCongViec
                            : language.themCongViec
                        }}</span>
                      </v-tooltip>
                    </template>
                    <v-list nav>
                      <v-list-item v-if="danhSachDuAn.length === 0">
                        <v-list-item-title>Chưa có nhóm việc</v-list-item-title>
                      </v-list-item>
                      <v-list-item v-else-if="item.trangThaiHienTai === 4">
                        <v-list-item-title
                          >{{ language.daThemVaoCongViec }}</v-list-item-title
                        >
                      </v-list-item>
                      <template v-else>
                        <v-list-item
                          link
                          v-for="(duAn, indexDA) in danhSachDuAn"
                          :key="indexDA"
                        >
                          <v-list-item-title
                            v-if="duAn.trangThaiDuAn.length === 0"
                          >
                          {{ language.nhomViecChuaCoTrangThai }}
                          </v-list-item-title>
                          <v-list-item-title
                            v-else
                            @click="moveToCongViec(item.id, duAn.id)"
                            >{{ duAn.tenDuAn }}
                          </v-list-item-title>
                        </v-list-item></template
                      >
                    </v-list>
                  </v-menu>
                </template>
              </template>
              <template v-slot:item.linkFacebook="{ item }">
                <a
                  class="link-facebook text-decoration--none"
                  :href="item.linkFacebook"
                  target="_blank"
                  >{{
                    item.linkFacebook.length > 35
                      ? item.linkFacebook.slice(8, 35) + "..."
                      : item.linkFacebook.slice(8)
                  }}</a
                >
              </template>
              <template v-slot:item.trangThaiHienTai="{ item }">
                {{ getNameTrangThai(item.trangThaiHienTai) }}
              </template>
              <template v-slot:item.trangThaiSetTime="{ item }">
                {{ formatDate(item.trangThaiSetTime) }}
              </template>
              <template v-slot:item.nguoiTao="{ item }">
                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-avatar size="30" v-on="on" class="avatar-border">
                      <v-img
                        :src="
                          item.creator && item.creator.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.creator.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                        class="grey lighten-2"
                      ></v-img>
                    </v-avatar>
                  </template>
                  <span>
                    {{ formatDateTime(item.createdTime) }}
                  </span>
                  Bởi
                  <span>{{
                    item.creator ? item.creator.hoTen : "Lotusian"
                  }}</span>
                </v-tooltip>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getNguoiDungQuanTams(filters)"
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
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{ language.huy }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteNguoiDungQuanTam"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-add-edit-nguoi-dung-quan-tam
      ref="modalAddEditNguoiDungQuanTam"
      @updated="getNguoiDungQuanTams(filters)"
    ></modal-add-edit-nguoi-dung-quan-tam>
  </div>
</template>
<script lang="ts">
import DuAnApi, { GetDuAnParams } from "@/apiResources/TaskManagement/DuAnApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import { CongViecDTO } from "@/models/TaskManagement/CongViecDTO";
import { DuAnDTO } from "@/models/TaskManagement/DuAnDTO";
import { Vue } from "vue-property-decorator";
import NguoiDungQuanTamApi, {
  GetNguoiDungQuanTamParams,
} from "../../apiResources/MarketingTools/NguoiDungQuanTamApi";
import { NguoiDungQuanTamDTO } from "../../models/MarketingTools/NguoiDungQuanTamDTO";
import ModalAddEditNguoiDungQuanTam from "./ModalAddEditNguoiDungQuanTam.vue";
export default Vue.extend({
  components: { ModalAddEditNguoiDungQuanTam },
  data() {
    return {
      language: this.$store.state.language().component.quanLyHocVien,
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
          name: this.$store.state.language().component.quanLyHocVien.tatCa,
        },
      ],
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: 15,
        trangThaiHienTai: null as any,
        creatorId: null as any,
      } as GetNguoiDungQuanTamParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyHocVien.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 145,
        },
        {
          text: "Link Facebook",
          value: "linkFacebook",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyHocVien.tenHocVien,
          value: "hoTen",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyHocVien.soDienThoai,
          value: "sdt",
          align: "center",
          sortable: false,
          width: 110,
        },
        {
          text: this.$store.state.language().component.quanLyHocVien.trangThai,
          value: "trangThaiHienTai",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyHocVien.ngayCapNhatTT,
          value: "trangThaiSetTime",
          align: "center",
          sortable: false,
        },
        {
          text:this.$store.state.language().component.quanLyHocVien.nguoiTao,
          value: "nguoiTao",
          align: "center",
          sortable: false,
        },
      ],
      danhSachNguoiDungQuanTam: [] as NguoiDungQuanTamDTO[],
      nguoiDungQuanTamSelected: {} as NguoiDungQuanTamDTO,
      keywords: null as any,
      HOST: process.env.VUE_APP_ROOT_API,
      congViec: {} as CongViecDTO,
      danhSachDuAn: [] as DuAnDTO[],
      danhSachTrangThai: [
        {
          id: null,
          name: this.$store.state.language().component.quanLyHocVien.tatCa,
        },
        {
          id: 1,
          name: this.$store.state.language().component.quanLyHocVien.moiThem,
        },
        {
          id: 2,
          name: this.$store.state.language().component.quanLyHocVien.daGuiTinNhan,
        },
        {
          id: 5,
          name: this.$store.state.language().component.quanLyHocVien.daGuiTinThemBan,
        },
        {
          id: 3,
          name: this.$store.state.language().component.quanLyHocVien.daTraLoi,
        },
        {
          id: 4,
          name: this.$store.state.language().component.quanLyHocVien.daThemVaoCongViecM,
        },
        {
          id: 6,
          name:  this.$store.state.language().component.quanLyHocVien.loiGui,
        },
      ],
      showFilter: false,
      danhSachNguoiTao: [] as any[],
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
          text: this.language.danhSachHocVienQuanTam,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.smAndDown;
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
              this.danhSachNguoiDungQuanTam.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
    myProfile(): any {
      return this.$store.state.user.Profile;
    },
  },
  watch: {
    "filters.itemsPerPage": function (newVal) {
      if (newVal === -1) this.filters.page = 1;
    },
    keywords: function (newVal) {
      this.filters.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getNguoiDungQuanTams(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getNguoiDungQuanTams(this.filters);
    this.getDanhSachDuAn({
      keywords: "Marketing",
      thoiGianHoatDong: this.$moment().format(),
    } as GetDuAnParams);
  },
  methods: {
    isMyData(creatorId: number) {
      return creatorId === this.myProfile.UserId;
    },
    getNameTrangThai(trangThaiHienTai: number) {
      switch (trangThaiHienTai) {
        case 1:
          return this.language.moiThem;
        case 2:
          return this.language.daGuiTinNhan;
        case 3:
          return this.language.daTraLoi;
        case 4:
          return this.language.daThemVaoCongViecM;
        case 5:
          return this.language.daGuiTinNhanThemBan;
        case 6:
          return this.language.loiGui;
        default:
          return this.language.kxd;
      }
    },
    formatDateTime(date: Date) {
      return this.$moment(date).format("H:mm DD [thg] MM, YYYY");
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    showModalThemSua(isUpdate: boolean, nguoiDungQuanTamId: any) {
      (this.$refs.modalAddEditNguoiDungQuanTam as any).show(
        isUpdate,
        nguoiDungQuanTamId
      );
    },
    getNguoiDungQuanTams(filters: GetNguoiDungQuanTamParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      NguoiDungQuanTamApi.getNguoiDungQuanTam(filters)
        .then((res) => {
          this.danhSachNguoiDungQuanTam = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
          if (this.danhSachNguoiTao.length === 0) {
            this.danhSachNguoiTao = res.data
              .map((x) => x.creator)
              .reduce((a, b) => {
                if (a.findIndex((x) => x.id === b.id) === -1) a.push(b);
                return a;
              }, [] as HocVienDTO[]);
            this.danhSachNguoiTao.unshift({
              id: null as any,
              hoTen: this.language.tatCa,
            });
          }
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    confirmDelete(nguoiDungQuanTam: any): void {
      this.dialogConfirmDelete = true;
      this.nguoiDungQuanTamSelected = nguoiDungQuanTam;
    },
    deleteNguoiDungQuanTam(): void {
      NguoiDungQuanTamApi.deleteNguoiDungQuanTam(
        this.nguoiDungQuanTamSelected.id
      )
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getNguoiDungQuanTams(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDanhSachDuAn(filters: GetDuAnParams) {
      DuAnApi.getDuAn(filters)
        .then((res) => {
          this.danhSachDuAn = res.data;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai3);
        });
    },
    moveToCongViec(nguoiDungQuanTamId: number, duAnId: number) {
      this.loading = true;
      this.congViec.duAnId = duAnId;
      NguoiDungQuanTamApi.createCongViecMarketing(
        nguoiDungQuanTamId,
        this.congViec
      )
        .then((res) => {
          this.$snotify.success(this.language.thatBai4);
          this.loading = false;
        })
        .catch((err) => {
          this.loading = false;
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai5);
          }
        });
    },
  },
});
</script>
<style scoped>
.link-facebook {
  color: #1876f2;
  /* font-size: 16px; */
}
</style>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>
