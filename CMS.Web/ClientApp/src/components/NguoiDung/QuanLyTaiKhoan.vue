<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyTaiKhoan"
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
                  v-model="filters.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getUsers(filters)"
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
                v-model="keywords"
                @keyup.enter="getUsers(filters)"
                clearable
                class="mt-0"
              ></v-text-field>
              <v-autocomplete
                :items="roles"
                item-text="name"
                item-value="id"
                :placeholder="language.chonQuyen"
                v-model="filters.roles"
                @input="getUsers(filters)"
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
              :placeholder="language.tiemKiem"
              prepend-inner-icon="search"
              v-model="keywords"
              @keyup.enter="getUsers(filters)"
              clearable
              class="mt-0"
            ></v-text-field>
            <v-autocomplete
              :items="roles"
              item-text="name"
              item-value="id"
              :placeholder="language.chonQuyen"
              v-model="filters.roles"
              @input="getUsers(filters)"
              clearable
              hide-details
              multiple
              solo
              flat
              dense
              class="wrapper-filters"
            >
            </v-autocomplete>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachTaiKhoan"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getUsers"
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
                  class="bg-gradient--lightblue"
                  @click="showModalThemSua(true, item)"
                >
                  <v-icon small>mdi-square-edit-outline</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  class="bg-gradient--cherry ml-2"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.lockoutEnd="{ item }">
                {{ item.lockoutEnd ? formatDate(item.lockoutEnd) : "" }}
              </template>
              <template v-slot:item.roles="{ item }">
                <div class="d-flex flex-column">
                  <v-chip
                    class="ma-1"
                    v-for="(role, idx) in item.roles"
                    :key="idx"
                  >
                    <v-icon left size="22" color="gray">{{
                      getIcon(role)
                    }}</v-icon
                    >{{ role }}
                  </v-chip>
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
                    @input="getUsers(filters)"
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
            @click="deleteUser"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-them-tai-khoan
      ref="modalThemTaiKhoan"
      @updated="getUsers(filters)"
    ></modal-them-tai-khoan>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemTaiKhoan from "./ModalThemTaiKhoan.vue";
import UserApi, { GetUsersParams } from "../../apiResources/UserApi";
import { UserDTO } from "../../models/UserDTO";

export default Vue.extend({
  components: {
    ModalThemTaiKhoan,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyTaiKhoan,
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
          name: this.$store.state.language().component.quanLyTaiKhoan.tatCa,
        },
      ],
      loading: false,
      landing: false,
      roles: [
        {
          id: "Admin",
          name: "Admin",
        },
        {
          id: "TroGiang",
          name: this.$store.state.language().component.quanLyTaiKhoan.troGiang,
        },
        {
          id: "HocVien",
          name: this.$store.state.language().component.quanLyTaiKhoan.hocVien,
        },
        {
          id: "Marketing",
          name: "Marketing",
        },
      ],
      filters: { itemsPerPage: 25 } as GetUsersParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyTaiKhoan.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyTaiKhoan.taiKhoan,
          value: "userName",
          align: "start",
          sortable: false,
        },
        { text: "Email", value: "email", align: "start", sortable: false },
        {
          text: this.$store.state.language().component.quanLyTaiKhoan.sdt,
          value: "phoneNumber",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyTaiKhoan.quyen,
          value: "roles",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyTaiKhoan.tgHocDen,
          value: "lockoutEnd",
          align: "center",
          sortable: false,
        },
      ],
      danhSachTaiKhoan: [] as UserDTO[],
      userSelected: undefined as UserDTO | undefined,
      keywords: null as any,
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
          text: this.language.danhSachTaiKhoan,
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
              this.danhSachTaiKhoan.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  watch: {
    "filters.itemsPerPage": function (newVal) {
      if (newVal === -1) this.filters.page = 1;
    },
    "filters.roles": function (newVal) {
      this.filters.page = 1;
    },
    keywords: function (newVal) {
      this.filters.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getUsers(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getUsers(this.filters);
  },
  methods: {
    getIcon(role: any) {
      if (role === "HocVien") return "mdi-account";
      else if (role === "TroGiang") return "mdi-teach";
      else if (role === "Admin") return "mdi-account-cog";
      else return "mdi-information-outline";
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    showModalThemSua(isUpdate: boolean, item: any) {
      (this.$refs.modalThemTaiKhoan as any).show(isUpdate, item);
    },
    getUsers(filters: GetUsersParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      UserApi.getUsers(filters)
        .then((res) => {
          this.danhSachTaiKhoan = res.data;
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
      this.userSelected = user;
    },
    deleteUser(): void {
      UserApi.deleteUser(this.userSelected as UserDTO)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.userSelected = undefined;
          this.getUsers(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
});
</script>
<style scoped lang="scss">
.v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>
