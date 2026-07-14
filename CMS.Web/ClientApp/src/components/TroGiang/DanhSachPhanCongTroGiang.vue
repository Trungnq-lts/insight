<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyPhanCongTroGiang"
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
                    @click="getPhanCongTroGiangs(filters)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" style="width: 220px">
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
                    @keyup.enter="getPhanCongTroGiangs(filters)"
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
                  @keyup.enter="getPhanCongTroGiangs(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachPhanCongTroGiang"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getPhanCongTroGiangs"
              :options.sync="filters"
              :server-items-length="totalItems"
              :page.sync="filters.page"
              hide-default-footer
              @page-count="pageCount = $event"
              group-by="troGiangId"
            >
              <template
                v-slot:group.header="{ group, headers, toggle, isOpen }"
              >
                <td :colspan="headers.length">
                  <div class="py-2">
                    <v-icon @click="toggle">{{
                      isOpen ? "mdi-chevron-up" : "mdi-chevron-down"
                    }}</v-icon>
                    {{ language.troGiang }}
                    <span class="font-weight-bold">{{
                      `${getThongTinTroGiang(group).hoTen}
                  ( ${getThongTinTroGiang(group).soHocVien} ${language.hocVien}`
                    }}</span>
                  </div>
                </td>
              </template>
              <template v-slot:item.thaotac="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--lightblue ma-1"
                  @click="showModalThemSua(true, item.hocVienId)"
                >
                  <v-icon>mdi-account-edit</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--lightblue ma-1"
                  @click="showModalPhanCongTroGiang(item.hocVienId)"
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
              <template v-slot:item.thongTinHocVien="{ item }">
                <div
                  class="box-info-hocvien my-2 d-flex justify-start align-center"
                >
                  <div v-if="$vuetify.breakpoint.mdAndUp" class="avatar-border">
                    <v-avatar size="40">
                      <v-img
                        :src="
                          item.hocVien && item.hocVien.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.hocVien.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                      ></v-img>
                    </v-avatar>
                  </div>
                  <div class="inner-box-info ml-2">
                    <router-link
                      :to="
                        item.hocVien ? `/profile/${item.hocVien.account}` : '/'
                      "
                      class="mb-0 inner-box-info__name text-decoration--none"
                    >
                      {{ item.hocVien ? item.hocVien.hoTen : language.lts }}
                    </router-link>
                    <p class="mb-0 inner-box-info__account">
                      {{ item.hocVien ? item.hocVien.account : "" }}
                    </p>
                  </div>
                </div>
              </template>
              <template v-slot:item.daHoc="{ item }">
                <div v-if="item.hocVien && item.hocVien.thongTinHocTap">
                  {{
                    item.hocVien.thongTinHocTap.thoiGianDaHoc
                      ? Math.round(
                          item.hocVien.thongTinHocTap.thoiGianDaHoc.totalDays /
                            7
                        )
                      : 0
                  }}T / {{ item.hocVien.thongTinHocTap.soBuoiDaHoc }}B
                </div>
              </template>
              <template v-slot:item.tienDo="{ item }">
                <div v-if="item.hocVien && item.hocVien.thongTinHocTap">
                  {{ item.hocVien.thongTinHocTap.tenMonHocHienTai }}
                </div>
              </template>
              <template v-slot:item.soBaiLamHomNay="{ item }">
                <div v-if="item.hocVien && item.hocVien.thongTinHocTap">
                  {{ item.hocVien.thongTinHocTap.soBaiTapDaLamHomNay }}
                </div>
              </template>
              <template v-slot:item.tongSoBaiLam="{ item }">
                <div v-if="item.hocVien && item.hocVien.thongTinHocTap">
                  {{ item.hocVien.thongTinHocTap.soBaiTapDaLam }}
                </div>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getPhanCongTroGiangs(filters)"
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
            @click="deletePhanCongTroGiang"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-phan-cong-tro-giang
      ref="modalPhanCongTroGiang"
      @updated="getPhanCongTroGiangs(filters)"
    ></modal-phan-cong-tro-giang>
    <modal-quan-ly-hoc-vien
      ref="modalQuanLyHocVien"
      @updated="getPhanCongTroGiangs(filters)"
    >
    </modal-quan-ly-hoc-vien>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import PhanCongTroGiangApi, {
  GetPhanCongTroGiangParams,
} from "../../apiResources/PhanCongTroGiangApi";
import { PhanCongTroGiangDTO } from "../../models/PhanCongTroGiangDTO";
import ModalPhanCongTroGiang from "./ModalPhanCongTroGiang.vue";
import ModalQuanLyHocVien from "@/components/NguoiDung/ModalQuanLyHocVien.vue";
export default Vue.extend({
  components: { ModalPhanCongTroGiang, ModalQuanLyHocVien },
  data() {
    return {
      language: this.$store.state.language().component.danhSachPhanCong,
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
          name: this.$store.state.language().component.danhSachPhanCong.tatCa,
        },
      ],
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: -1,
      } as GetPhanCongTroGiangParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.danhSachPhanCong.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 150,
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong
            .hocVien2,
          value: "thongTinHocVien",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong.sdt,
          value: "hocVien.sdt",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong.tgDaHoc,
          value: "daHoc",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong.tienDo,
          value: "tienDo",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong
            .daLamHomNay,
          value: "soBaiLamHomNay",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong.daLam,
          value: "tongSoBaiLam",
          sortable: false,
          align: "center",
        },
      ],
      danhSachPhanCongTroGiang: [] as PhanCongTroGiangDTO[],
      phanCongSelected: {} as PhanCongTroGiangDTO,
      keywords: null as any,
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
          exact: true,
        },
        {
          text: this.$store.state.language().component.danhSachPhanCong
            .trungTam,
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
              this.danhSachPhanCongTroGiang.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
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
        this.getPhanCongTroGiangs(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getPhanCongTroGiangs(this.filters);
  },
  methods: {
    getThongTinTroGiang(troGiangId: number) {
      let phanCongByTroGiang = this.danhSachPhanCongTroGiang.find(
        (x) => x.troGiangId === troGiangId
      );
      let res = {
        hoTen: phanCongByTroGiang ? phanCongByTroGiang.troGiang.hoTen : "",
        soHocVien: this.danhSachPhanCongTroGiang.filter(
          (x) => x.troGiangId === troGiangId
        ).length,
      };
      return res;
    },
    getPhanCongTroGiangs(filters: GetPhanCongTroGiangParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      PhanCongTroGiangApi.getPhanCongTroGiang(filters)
        .then((res) => {
          this.danhSachPhanCongTroGiang = res.data;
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
    confirmDelete(phanCong: any): void {
      this.dialogConfirmDelete = true;
      this.phanCongSelected = phanCong;
    },
    deletePhanCongTroGiang(): void {
      PhanCongTroGiangApi.deletePhanCongTroGiang(this.phanCongSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getPhanCongTroGiangs(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    showModalPhanCongTroGiang(hocVienId: number) {
      (this.$refs.modalPhanCongTroGiang as any).show(hocVienId);
    },
    showModalThemSua(isUpdate: boolean, id: any) {
      (this.$refs.modalQuanLyHocVien as any).show(isUpdate, id);
    },
  },
});
</script>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>