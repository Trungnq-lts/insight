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
                        ? language.tatCa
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
                      icon
                      small
                      @click="showModalThemSuaLoaiCongViec(true, item)"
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
                      @click="confirmDeleteLCV(item)"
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
                    v-model="filtersLCV.page"
                    class="my-3"
                    :length="pageCountLCV"
                    circle
                  ></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>
      <modal-them-sua-loai-cong-viec
        ref="modalThemSuaLoaiCongViec"
        @updated="getDanhSachLoaiCongViec(filtersLCV)"
      ></modal-them-sua-loai-cong-viec>
      <v-dialog v-model="dialogConfirmDeleteLCV" max-width="290">
        <v-card>
          <v-card-title class="headline">{{
            language.xacNhanXoa
          }}</v-card-title>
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
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </v-container>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemSuaLoaiCongViec from "./ModalThemSuaLoaiCongViec.vue";
import LoaiCongViecApi, {
  GetLoaiCongViecParams,
} from "@/apiResources/TaskManagement/LoaiCongViecApi";
import { LoaiCongViecDTO } from "@/models/TaskManagement/LoaiCongViecDTO";
export default Vue.extend({
  components: {
    ModalThemSuaLoaiCongViec,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyLoaiCongViec,
      dialogConfirmDeleteLCV: false,
      loaiCongViecSelected: {} as LoaiCongViecDTO,
      tableHeaderLCV: [
        {
          text: this.$store.state.language().component.quanLyLoaiCongViec
            .tenLoaiCongViec,
          value: "tenLoaiCongViec",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.quanLyLoaiCongViec
            .thaoTac,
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
      landing: false,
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
          name: this.$store.state.language().component.quanLyLoaiCongViec.tatCa,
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
    this.getDanhSachLoaiCongViec(this.filtersLCV);
    this.landing = true;
  },
  methods: {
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
          this.$snotify.error(this.language.thatBai1);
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
          this.$snotify.success(this.language.thatBai2);
        })
        .catch((res) => {
          this.loadingLCV = false;
          this.$snotify.error(this.language.thatBai3);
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
