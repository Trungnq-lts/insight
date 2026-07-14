<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyTrungTam"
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
                    @click="getTrungTams(filters)"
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
                    @keyup.enter="getTrungTams(filters)"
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
                  :placeholder="language.timKiem"
                  prepend-inner-icon="search"
                  v-model="keywords"
                  @keyup.enter="getTrungTams(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachTrungTam"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getTrungTams"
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
                  class="bg-gradient--cherry ma-1"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.linkFaceBook="{ item }">
                <a
                  v-if="item.linkFaceBook"
                  class="social-link"
                  :href="item.linkFaceBook"
                  target="_blank"
                  >{{
                    item.linkFaceBook.length > 30
                      ? item.linkFaceBook.slice(8, 30) + "..."
                      : item.linkFaceBook.slice(8)
                  }}</a
                >
              </template>
              <template v-slot:item.linkSkype="{ item }">
                <a
                  v-if="item.linkSkype"
                  class="social-link"
                  :href="item.linkSkype"
                  target="_blank"
                  >{{
                    item.linkSkype.length > 30
                      ? item.linkSkype.slice(8, 30) + "..."
                      : item.linkSkype.slice(8)
                  }}</a
                >
              </template>
              <template v-slot:item.linkYoutube="{ item }">
                <a
                  v-if="item.linkYoutube"
                  class="social-link"
                  :href="item.linkYoutube"
                  target="_blank"
                  >{{
                    item.linkYoutube.length > 30
                      ? item.linkYoutube.slice(8, 30) + "..."
                      : item.linkYoutube.slice(8)
                  }}</a
                >
              </template>
              <template v-slot:item.linkWebsite="{ item }">
                <a
                  v-if="item.linkWebsite"
                  class="social-link"
                  :href="item.linkWebsite"
                  target="_blank"
                  >{{
                    item.linkWebsite.length > 30
                      ? item.linkWebsite.slice(8, 30) + "..."
                      : item.linkWebsite.slice(8)
                  }}</a
                >
              </template>
              <template v-slot:item.linkKhac="{ item }">
                <a
                  v-if="item.linkKhac"
                  class="social-link"
                  :href="item.linkKhac"
                  target="_blank"
                  >{{
                    item.linkKhac.length > 30
                      ? item.linkKhac.slice(8, 30) + "..."
                      : item.linkKhac.slice(8)
                  }}</a
                >
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getTrungTams(filters)"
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
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteTrungTam"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-add-edit-trung-tam
      ref="modalAddEditTrungTam"
      @updated="getTrungTams(filters)"
    ></modal-add-edit-trung-tam>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import TrungTamApi, { GetTrungTamParams } from "../../apiResources/TrungTamApi";
import { TrungTamDTO } from "../../models/TrungTamDTO";
import ModalAddEditTrungTam from "./ModalAddEditTrungTam.vue";
export default Vue.extend({
  components: { ModalAddEditTrungTam },
  data() {
    return {
      language: this.$store.state.language().component.trungTam2,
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
          name: this.$store.state.language().component.trungTam2.tatCa,
        },
      ],
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: 15,
      } as GetTrungTamParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.trungTam2.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 110,
        },
        {
          text: this.$store.state.language().component.trungTam2.tenTrungTam,
          value: "tenTrungTam",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.trungTam2.sdt,
          value: "soDienThoai",
          align: "center",
          sortable: false,
        },
        {
          text: "Link Facebook",
          value: "linkFaceBook",
          align: "start",
          sortable: false,
        },
        {
          text: "Link Skype",
          value: "linkSkype",
          align: "start",
          sortable: false,
        },
        {
          text: "Link Youtube",
          value: "linkYoutube",
          align: "start",
          sortable: false,
        },
        {
          text: "Link Website",
          value: "linkWebsite",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.trungTam2.linkKhac,
          value: "linkKhac",
          align: "start",
          sortable: false,
        },
      ],
      danhSachTrungTam: [] as TrungTamDTO[],
      trungTamSelected: {} as TrungTamDTO,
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
          text: this.language.trungTam,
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
              this.danhSachTrungTam.length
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
        this.getTrungTams(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getTrungTams(this.filters);
  },
  methods: {
    showModalThemSua(isUpdate: boolean, trungTamId: any) {
      (this.$refs.modalAddEditTrungTam as any).show(isUpdate, trungTamId);
    },
    getTrungTams(filters: GetTrungTamParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      TrungTamApi.getTrungTam(filters)
        .then((res) => {
          this.danhSachTrungTam = res.data;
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
    confirmDelete(trungTam: any): void {
      this.dialogConfirmDelete = true;
      this.trungTamSelected = trungTam;
    },
    deleteTrungTam(): void {
      TrungTamApi.deleteTrungTam(this.trungTamSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getTrungTams(this.filters);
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
