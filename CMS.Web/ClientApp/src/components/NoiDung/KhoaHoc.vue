<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyKhoaHoc"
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
                    {{ getPageText }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="searchParamsKhoaHoc.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getKhoaHoc(searchParamsKhoaHoc)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" style="width: 250px">
              <v-text-field
                hide-details
                solo
                flat
                dense
                :placeholder="language.timKiem"
                prepend-inner-icon="search"
                v-model="searchParamsKhoaHoc.keywords"
                @input="getKhoaHoc(searchParamsKhoaHoc)"
                clearable
                class="mt-0"
              ></v-text-field>
            </div>
            <v-btn
              class="elevation-0 bg-gradient--lightblue ml-3"
              dark
              @click="showModalThemSua(false, 0)"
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
              v-model="searchParamsKhoaHoc.keywords"
              @input="getKhoaHoc(searchParamsKhoaHoc)"
              clearable
              class="mt-0"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="khoaHoc"
              :headers="tableHeader"
              @update:options="getKhoaHoc"
              :options.sync="searchParamsKhoaHoc"
              :loading="loading"
              :server-items-length="totalItems"
              :page.sync="searchParamsKhoaHoc.page"
              hide-default-footer
              @page-count="pageCount = $event"
              class="q-datatable"
            >
              <template v-slot:item.thaotac="{ item }">
                <div style="min-width: 100px">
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
                </div>
              </template>
              <template v-slot:item.loTrinh="{ item }">
                <template v-if="item.tenMonHoc && item.tenMonHoc.length > 0">
                  <div
                    class="my-2 d-flex justify-center"
                    style="max-width: 750px !important"
                  >
                    <v-slide-group center-active class="d-flex align-center">
                      <template v-slot:prev>
                        <v-btn
                          class="btn-control-prev"
                          fab
                          small
                          depressed
                          color="#f0f2f5"
                          ><v-icon>mdi-chevron-left</v-icon></v-btn
                        >
                      </template>
                      <template v-slot:next>
                        <v-btn
                          class="btn-control-next"
                          fab
                          small
                          depressed
                          color="#f0f2f5"
                          ><v-icon>mdi-chevron-right</v-icon></v-btn
                        >
                      </template>
                      <v-slide-item
                        v-for="(lt, i) in item.tenMonHoc"
                        :key="i"
                        v-slot="{ active, toggle }"
                      >
                        <v-btn
                          :class="`mx-1 ${
                            i !== item.tenMonHoc.length - 1 ? 'pr-2' : ''
                          } bg-gradient--lightblue`"
                          dark
                          :input-value="active"
                          active-class="purple white--text"
                          depressed
                          rounded
                          @click="toggle"
                        >
                          {{ lt
                          }}<v-icon v-if="i !== item.tenMonHoc.length - 1"
                            >mdi-chevron-right</v-icon
                          >
                        </v-btn>
                      </v-slide-item>
                    </v-slide-group>
                  </div>
                </template>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <div></div>
                  <v-pagination
                    v-model="searchParamsKhoaHoc.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getKhoaHoc(searchParamsKhoaHoc)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>
      <modal-quan-ly-khoa-hoc
        ref="modalQuanLyKhoaHoc"
        @getLaiDs="getKhoaHoc(searchParamsKhoaHoc)"
      ></modal-quan-ly-khoa-hoc>
      <v-dialog v-model="dialogConfirmDelete" max-width="290">
        <v-card>
          <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
          <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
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
import ModalQuanLyKhoaHoc from "./ModalQuanLyKhoaHoc.vue";
import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
export default Vue.extend({
  components: {
    ModalQuanLyKhoaHoc,
  },
  data() {
    return {
      language: this.$store.state.language().component.khoaHoc,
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
          name: this.$store.state.language().component.khoaHoc.tatCa,
        },
      ],
      loading: false,
      landing: false,
      showFilter: true,
      dialogConfirmDelete: false,
      khoaHoc: [] as KhoaHocDTO[],
      deleting: false,
      selected: {} as any,
      isUpdate: false,
      searchParamsKhoaHoc: { itemsPerPage: 5, page: 1 } as GetKhoaHocParams,
      tableHeader: [
        {
          text: "KH",
          value: "kyHieu",
          align: "center",
          sortable: false,
          width: 50,
        },
        {
          text: this.$store.state.language().component.khoaHoc.tenKhoa,
          value: "tenKhoa",
          align: "center",
          sortable: false,
          width: 150,
        },
        {
          text: this.$store.state.language().component.khoaHoc.loTrinh,
          value: "loTrinh",
          align: "center",
          sortable: false,
          width: 600,
        },
        {
          text: this.$store.state.language().component.khoaHoc.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 90,
        },
      ],
      totalItems: 0 as number | undefined,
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
          text: this.$store.state.language().component.khoaHoc.khoaHoc,
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
    getPageText(): any {
      let start =
        this.searchParamsKhoaHoc.page && this.searchParamsKhoaHoc.itemsPerPage
          ? (this.searchParamsKhoaHoc.page - 1) *
              this.searchParamsKhoaHoc.itemsPerPage +
            1
          : 1;
      let end = undefined as any;
      if (this.searchParamsKhoaHoc.itemsPerPage === -1) {
        end = this.totalItems;
      } else {
        end =
          this.searchParamsKhoaHoc.page && this.searchParamsKhoaHoc.itemsPerPage
            ? (this.searchParamsKhoaHoc.page - 1) *
                this.searchParamsKhoaHoc.itemsPerPage +
              this.khoaHoc.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  created() {
    this.landing = true;
    this.getKhoaHoc(this.searchParamsKhoaHoc);
  },
  watch: {
    "searchParamsKhoaHoc.itemsPerPage": function (newVal) {
      if (newVal === -1) this.searchParamsKhoaHoc.page = 1;
    },
  },
  methods: {
    showModalThemSua(isUpdate: boolean, id: number) {
      (this.$refs.modalQuanLyKhoaHoc as any).show(isUpdate, id);
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },

    getKhoaHoc(searchParamsKhoaHoc: GetKhoaHocParams): void {
      this.loading = true;
      KhoaHocApi.getKhoaHoc(searchParamsKhoaHoc)
        .then((res) => {
          this.khoaHoc = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error("Get data failed!");
        });
    },

    deleteItem(): void {
      this.deleting = true;
      // call api delete
      KhoaHocApi.deleteKhoaHoc(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai1);
          this.getKhoaHoc(this.searchParamsKhoaHoc);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
  },
});
</script>
<style scoped lang="scss">
.v-icon {
  color: white !important;
}

.v-slide-group__prev .v-icon,
.v-slide-group__next .v-icon {
  color: #0866ff !important;
}
</style>
