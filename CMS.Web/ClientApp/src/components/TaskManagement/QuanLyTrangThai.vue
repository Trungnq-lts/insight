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
                @input="getDanhSachTrangThai(filters)"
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
              v-model="filters.keywords"
              @input="getDanhSachTrangThai(filters)"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachTrangThai"
              :headers="tableHeader"
              @update:options="getDanhSachTrangThai"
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
                      v-on="on"
                      color="primary"
                      icon
                      small
                      @click="showModalThemSuaTrangThai(true, item)"
                      class="ma-0"
                    >
                      <v-icon size="15">edit</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.sua }}</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      @click="confirmDelete(item)"
                      color="red"
                      icon
                      small
                      class="mx-1 ma-0"
                    >
                      <v-icon size="15">delete</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.xoa }}</span>
                </v-tooltip>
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
    <modal-them-sua-trang-thai
      ref="modalThemSuaTrangThai"
      @updated="getDanhSachTrangThai(filters)"
    ></modal-them-sua-trang-thai>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.des }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>Hủy</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteTrangThai"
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
export default Vue.extend({
  components: {
    ModalThemSuaTrangThai,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyTrangThai,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyTrangThai
            .tenTrangThai,
          value: "tenTrangThai",
          fixed: true,
          width: "150px",
          sortable: false,
          align: "center",
        },

        {
          text: this.$store.state.language().component.quanLyTrangThai.thaoTac,
          value: "thaotac",
          fixed: true,
          width: "120px",
          sortable: false,
          align: "center",
        },
      ],
      filters: {} as GetTrangThaiParams,
      totalItems: 0 as number | undefined,
      danhSachTrangThai: [] as TrangThaiDTO[],
      loading: false,
      trangThai: {} as TrangThaiDTO,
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
          name: this.$store.state.language().component.quanLyTrangThai.tatCa,
        },
      ],
    };
  },
  created() {
    this.getDanhSachTrangThai(this.filters);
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
          text: this.$store.state.language().component.quanLyTrangThai
            .trangThai,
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

    getDanhSachTrangThai(filters: GetTrangThaiParams) {
      TrangThaiApi.getTrangThai(filters)
        .then((res) => {
          this.danhSachTrangThai = res.data;
          this.totalItems = res.pagination.totalItems;
          this.landing = false;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
          this.landing = false;
        });
    },

    confirmDelete(trangThai: any): void {
      this.dialogConfirmDelete = true;
      this.trangThai = trangThai;
    },
    deleteTrangThai(): void {
      TrangThaiApi.deleteTrangThai(this.trangThai.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getDanhSachTrangThai(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
});
</script>
