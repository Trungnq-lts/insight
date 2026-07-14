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
        <span class="px-3 page-header__title">{{ language.quanLyQuyen }}</span>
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
                      color="primary"
                      icon
                      small
                      @click="showModalThemSuaQuyen(true, item)"
                      class="ma-0"
                    >
                      <v-icon size="15">edit</v-icon>
                    </v-btn>
                  </template>
                  <span>Sửa</span>
                </v-tooltip>

                <v-tooltip top>
                  <template v-slot:activator="{ on }">
                    <v-btn
                      v-on="on"
                      @click="confirmDeleteQuyen(item)"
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
                    v-model="filtersQuyen.page"
                    class="my-3"
                    :length="pageCountQuyen"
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
  </v-container>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemSuaQuyen from "./ModalThemSuaQuyen.vue";
import QuyenApi, {
  GetQuyenParams,
} from "../../apiResources/TaskManagement/QuyenApi";
import { QuyenDTO } from "../../models/TaskManagement/QuyenDTO";
export default Vue.extend({
  components: {
    ModalThemSuaQuyen,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyQuyen,
      dialogConfirmDeleteQuyen: false,
      quyenSelected: {} as QuyenDTO,
      tableHeaderQuyen: [
        {
          text: this.$store.state.language().component.quanLyQuyen.tenVaiTro,
          value: "tenQuyen",
          fixed: true,
          width: "10px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.quanLyQuyen.thaoTac,
          value: "thaoTac",
          fixed: true,
          width: "10px",
          sortable: false,
          align: "center",
        },
      ],
      danhSachQuyen: [] as QuyenDTO[],
      quyen: {} as QuyenDTO,
      filtersQuyen: { itemsPerPage: 25 } as GetQuyenParams,
      totalItemsQuyen: 0 as number | undefined,
      loadingQuyen: false,
      landing: false,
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
          name: this.$store.state.language().component.quanLyQuyen.tatCa,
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
        },
        {
          text: this.language.trangThai,
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  created() {
    this.getDanhSachQuyen(this.filtersQuyen);
    this.landing = true;
  },
  methods: {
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
          this.$snotify.error(this.language.thatBai1);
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
          this.$snotify.error(this.language.thatBai2);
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
