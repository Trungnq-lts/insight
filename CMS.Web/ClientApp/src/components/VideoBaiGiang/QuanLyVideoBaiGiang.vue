<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyVideoBaiGiang"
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
                    @click="getDanhSachVideoBaiGiang(filters)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" class="d-flex" style="width: 550px">
              <v-text-field
                hide-details
                solo
                flat
                dense
                :placeholder="language.timKiem"
                prepend-inner-icon="search"
                v-model="filters.keywords"
                @input="getDanhSachVideoBaiGiang(filters)"
                clearable
                class="mt-0"
              ></v-text-field>
              <v-autocomplete
                :items="hosts"
                item-text="name"
                item-value="id"
                :placeholder="language.noiLuuTru"
                v-model="filters.defaultHostId"
                @input="getDanhSachVideoBaiGiang(filters)"
                clearable
                hide-details
                multiple
                solo
                flat
                dense
                class="mx-3 mt-0 wrapper-filters"
              >
              </v-autocomplete>
            </div>
            <v-btn
              class="elevation-0 bg-gradient--lightblue"
              dark
              @click="showModalThemSua(false, {})"
              >{{ language.themMoi }}</v-btn
            >
          </v-col>
          <v-col cols="12" v-if="isMobile" class="py-2">
            <v-text-field
              hide-details
              solo
              flat
              dense
              :placeholder="language.timKiem"
              prepend-inner-icon="search"
              v-model="filters.keywords"
              @input="getDanhSachVideoBaiGiang(filters)"
              clearable
              class="mt-0"
            ></v-text-field>
            <v-autocomplete
              :items="hosts"
              item-text="name"
              item-value="id"
              :placeholder="language.noiLuuTru"
              v-model="filters.defaultHostId"
              @input="getDanhSachVideoBaiGiang(filters)"
              clearable
              hide-details
              multiple
              solo
              flat
              dense
              class="mx-3 mt-0 wrapper-filters"
            >
            </v-autocomplete>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachVideoBaiGiang"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getDanhSachVideoBaiGiang"
              :options.sync="filters"
              :server-items-length="totalItems"
              :page.sync="filters.page"
              hide-default-footer
              @page-count="pageCount = $event"
              class="q-datatable"
            >
              <template v-slot:item.thaoTac="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  class="bg-gradient--lightblue ma-1"
                  @click="showModalThemSua(true, item)"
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
              <template v-slot:item.defaultHostId="{ item }">
                <span v-if="item.defaultHostId === 1">Plex</span>
                <span v-else-if="item.defaultHostId === 2">Google Drive</span>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <div></div>
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getDanhSachVideoBaiGiang(filters)"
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
    <modal-them-sua-video-bai-giang
      ref="modalThemSuaVideoBaiGiang"
      @updated="getDanhSachVideoBaiGiang(filters)"
    ></modal-them-sua-video-bai-giang>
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
            @click="deleteVideo"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemSuaVideoBaiGiang from "./ModalThemSuaVideoBaiGiang.vue";
import VideoBaiGiangApi, {
  GetVideoBaiGiangParams,
} from "../../apiResources/VideoBaiGiangApi";
import { VideoBaiGiangDTO } from "../../models/VideoBaiGiangDTO";

export default Vue.extend({
  components: {
    ModalThemSuaVideoBaiGiang,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyVideoBaiGiang,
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
          name: this.$store.state.language().component.quanLyVideoBaiGiang.tatCa,
        },
      ],
      loading: false,
      landing: false,
      filters: { itemsPerPage: 20 } as GetVideoBaiGiangParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyVideoBaiGiang.thaoTac,
          value: "thaoTac",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyVideoBaiGiang.tenVideo,
          value: "tenVideo",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyVideoBaiGiang.thoiLuong,
          value: "thoiLuong",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyVideoBaiGiang.noiLuuTruMacDinh,
          value: "defaultHostId",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyVideoBaiGiang.linkVideo,
          value: "linkVideo",
          align: "center",
          sortable: false,
        },
      ],
      danhSachVideoBaiGiang: [] as VideoBaiGiangDTO[],
      videoBaiGiangSelected: undefined as VideoBaiGiangDTO | undefined,
      hosts: [
        {
          id: 1,
          name: "Plex",
        },
        {
          id: 2,
          name: "Google Drive",
        },
      ],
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
          text: this.language.danhSachVideoBaiGiang,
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
              this.danhSachVideoBaiGiang.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  watch: {
    "filters.itemsPerPage": function (newVal) {
      if (newVal === -1) this.filters.page = 1;
    },
  },
  created() {
    this.landing = true;
    this.getDanhSachVideoBaiGiang(this.filters);
  },
  methods: {
    showModalThemSua(isUpdate: boolean, item: any) {
      (this.$refs.modalThemSuaVideoBaiGiang as any).show(isUpdate, item);
    },
    getDanhSachVideoBaiGiang(filters: GetVideoBaiGiangParams) {
      this.loading = true;
      VideoBaiGiangApi.getVideoBaiGiang(filters)
        .then((res) => {
          this.danhSachVideoBaiGiang = res.data;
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
    confirmDelete(user: any): void {
      this.dialogConfirmDelete = true;
      this.videoBaiGiangSelected = user;
    },
    deleteVideo(): void {
      this.loading = true;
      VideoBaiGiangApi.deleteVideoBaiGiang(
        (this.videoBaiGiangSelected as VideoBaiGiangDTO).id
      )
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.videoBaiGiangSelected = undefined;
          this.getDanhSachVideoBaiGiang(this.filters);
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
});
</script>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>
