<template>
  <v-container class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.thuVienDeThi"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg mb-4">
        <v-card-title class="px-5 py-3">
          <span class="q-card-title">{{language.timKiemNangCao}}</span>
          <v-spacer></v-spacer>
          <v-btn icon @click="showFilter = !showFilter">
            <v-icon>{{
              showFilter ? "mdi-chevron-up" : "mdi-chevron-down"
            }}</v-icon>
          </v-btn>
        </v-card-title>
        <v-expand-transition>
          <div v-if="showFilter">
            <v-card-text class="px-5 pt-0 mt-n1">
              <v-row>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.ngayTaoTu}}</span>
                  <v-datepicker
                    hide-details
                    solo
                    flat
                    dense
                    v-model="searchParamsDeThi.tuNgayTao"
                    @input="getAllDeThi(searchParamsDeThi)"
                    clearable
                    class="datepicker-input"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.denNgay}}</span>
                  <v-datepicker
                    hide-details
                    solo
                    flat
                    dense
                    v-model="searchParamsDeThi.denNgayTao"
                    :max="new Date()"
                    @input="getAllDeThi(searchParamsDeThi)"
                    clearable
                    class="datepicker-input"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.linhVuc}}</span>
                  <v-autocomplete
                    v-model="searchParamsDeThi.linhVucThiId"
                    hide-details
                    solo
                    flat
                    dense
                    :items="dsLinhVucThi"
                    item-value="id"
                    item-text="tenLinhVucThi"
                    @input="getAllDeThi(searchParamsDeThi)"
                    persistent-hint
                    clearable
                    class="mt-0"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" md="1" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.soBai}}</span>
                  <v-text-field
                    hide-details
                    solo
                    flat
                    dense
                    v-model.number="searchParamsDeThi.tuSoBaiNop"
                    @input="getAllDeThi(searchParamsDeThi)"
                    class="mt-0"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" md="1" class="mb-2 py-0 pr-md-1">
                  <span class="q-input-label">{{language.den}}</span>
                  <v-text-field
                    hide-details
                    solo
                    flat
                    dense
                    v-model.number="searchParamsDeThi.denSoBaiNop"
                    @input="getAllDeThi(searchParamsDeThi)"
                    class="mt-0"
                  ></v-text-field>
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
                    {{language.hienThi}}
                    {{
                      searchParamsDeThi.itemsPerPage === -1
                        ?language.tatCa
                        : searchParamsDeThi.itemsPerPage
                    }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="searchParamsDeThi.itemsPerPage"
                >
                  <v-list-item
                    v-for="(item, index) in itemsPerPageTextLst"
                    :key="index"
                    :value="item.num"
                    class="text-center"
                    @click="getAllDeThi(searchParamsDeThi)"
                  >
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" class="mr-3" style="width: 220px">
              <v-text-field
                hide-details
                solo
                flat
                dense
                :placeholder="language.timKiem"
                prepend-inner-icon="search"
                v-model="searchParamsDeThi.keywords"
                @input="getAllDeThi(searchParamsDeThi)"
                clearable
                class="mt-0"
              ></v-text-field>
            </div>
            <v-btn
              class="elevation-0 bg-gradient--lightblue"
              dark
              @click="showModalThemSua(false, 0)"
              >{{language.themMoi}}</v-btn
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
              v-model="searchParamsDeThi.keywords"
              @input="getAllDeThi(searchParamsDeThi)"
              clearable
              class="mt-0"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="dsDeThi"
              :headers="tableHeader"
              @update:options="getAllDeThi"
              :options.sync="searchParamsDeThi"
              :page.sync="searchParamsDeThi.page"
              :server-items-length="totalItems"
              hide-default-footer
              @page-count="pageCount = $event"
              class="q-datatable"
            >
              <template v-slot:item.tenDeThi="{ item }">
                <div class="my-2">
                  <router-link
                    :to="`/test-online/${item.id}`"
                    class="text-decoration--none"
                    style="color: #292929; font-size: 14px"
                    >{{ item ? item.tenDeThi : "" }}</router-link
                  >
                </div>
              </template>
              <template v-slot:item.ngayTao="{ item }">
                <div class="my-2">
                  <v-icon size="20" color="blue">mdi-calendar</v-icon>
                  {{ formatDate(item.ngayTao) }}
                  <v-icon size="20" color="blue">mdi-arrow-right</v-icon>
                  {{
                    item && item.laVoHanHieuLuc
                      ? language.voHan
                      : formatDate(item.thoiGianHieuLuc)
                  }}
                </div>
              </template>
              <template v-slot:item.trangThaiXB="{ item }">
                <div class="d-flex justify-center">
                  <v-icon
                    :color="
                      item.trangThaiXuatBan === 7
                        ? 'blue lighten-1'
                        : 'grey lighten-1'
                    "
                    >mdi-circle-medium</v-icon
                  >
                  <span
                    :style="`color: ${
                      item.trangThaiXuatBan === 7 ? '#42A5F5;' : 'grey'
                    }`"
                  >
                    <template v-if="item.trangThaiXuatBan === 5"
                      >{{language.luuNhap}}</template
                    >
                    <template v-else-if="item.trangThaiXuatBan === 6"
                      >{{language.dangGo}}</template
                    >
                    <template v-else-if="item.trangThaiXuatBan === 7"
                      >{{language.xuatBan}}</template
                    >
                    <template v-else>{{language.koXD}}</template>
                  </span>
                </div>
              </template>
              <template v-slot:item.linhVucThiId="{ item }">{{
                item && item.linhVucThi ? item.linhVucThi.tenLinhVucThi : ""
              }}</template>
              <template v-slot:item.thoiGianLamBai="{ item }">
                <v-icon size="20" class="my-2" color="blue">mdi-timer</v-icon>
                {{ item ? item.thoiGianLamBai : "" }}{{language.phut}}
              </template>
              <template v-slot:item.soCau="{ item }"
                >{{ item ? item.soCau : "" }} {{language.cau}}</template
              >
              <template v-slot:item.nguoiLam="{ item }">
                <div class="wrapper-avatar-group">
                  <template v-if="item.baiThi && item.baiThi.length !== 0">
                    <div class="box-avatar-group my-2 mr-md-n3">
                      <template v-if="item.baiThi.length > 5">
                        <div
                          v-for="baiThi in item.baiThi.slice(0, 5)"
                          :key="baiThi.id"
                          class="avatar-group--item"
                        >
                          <v-tooltip top>
                            <template v-slot:activator="{ on }">
                              <router-link :to="`/profile/${baiThi.taiKhoan}`">
                                <v-avatar size="39" v-on="on">
                                  <v-img
                                    :src="
                                      baiThi.linkAnhCaNhan
                                        ? HOST +
                                          '/api/fileupload/download/' +
                                          baiThi.linkAnhCaNhan
                                        : '/static/img/default-avatar.png'
                                    "
                                  ></v-img>
                                </v-avatar>
                              </router-link>
                            </template>
                            <span>{{
                              baiThi.hoTen ? baiThi.hoTen :language.lts
                            }}</span>
                          </v-tooltip>
                        </div>
                        <v-btn
                          class="elevation-0 ml-n4 btn-show-more"
                          fab
                          x-small
                          dark
                          @click="showModalBaiNop(item.id)"
                        >
                          <b style="font-size: 13px"
                            >+{{ item.baiThi.length - 5 }}</b
                          >
                        </v-btn>
                      </template>
                      <template v-else>
                        <div
                          v-for="baiThi in item.baiThi"
                          :key="baiThi.id"
                          class="avatar-group--item"
                        >
                          <v-tooltip top>
                            <template v-slot:activator="{ on }">
                              <router-link :to="`/profile/${baiThi.taiKhoan}`">
                                <v-avatar size="39" v-on="on">
                                  <v-img
                                    :src="
                                      baiThi.linkAnhCaNhan
                                        ? HOST +
                                          '/api/fileupload/download/' +
                                          baiThi.linkAnhCaNhan
                                        : '/static/img/default-avatar.png'
                                    "
                                  ></v-img>
                                </v-avatar>
                              </router-link>
                            </template>
                            <span>{{
                              baiThi.hoTen ? baiThi.hoTen : language.lts
                            }}</span>
                          </v-tooltip>
                        </div>
                        <v-btn
                          class="elevation-0 ml-n4 btn-show-more"
                          @click="showModalBaiNop(item.id)"
                          fab
                          x-small
                        >
                          <v-icon size="24" color="#fff"
                            >mdi-dots-horizontal</v-icon
                          >
                        </v-btn>
                      </template>
                    </div>
                  </template>
                  <template v-else>
                    <span>{{language.chuaCo}}</span>
                    <!-- <div class="box-avatar-group my-2 mr-md-n3">
                      <div v-for="n in 5" :key="n" class="avatar-group--item">
                        <v-avatar size="39">
                          <v-img :src="`https://randomuser.me/api/portraits/women/${n+5}.jpg`"></v-img>
                        </v-avatar>
                      </div>
                      <v-btn class="elevation-0 ml-n4 btn-show-more" fab x-small>
                        <v-icon size="24" color="#fff">mdi-dots-horizontal</v-icon>
                      </v-btn>
                    </div>-->
                  </template>
                </div>
              </template>
              <template v-slot:item.thaotac="{ item }">
                <!-- <a
                v-if="item.isActive && !item.baoNgayKetQua && item.daChamXong"
                class="mx-2"
                @click="baoKetQua()"
                  >Báo kết quả</a>
                  <a
                v-else-if="item.isActive && !item.baoNgayKetQua && !item.daChamXong"
                style="pointer-events: none; color: grey;"
                >Báo kết quả</a>-->
                <div class="d-flex justify-center">
                  <v-btn
                    fab
                    class="elevation-0 bg-gradient--lightblue mx-1"
                    x-small
                    dark
                    @click="showModalThemSua(true, item.id)"
                  >
                    <v-icon>mdi-square-edit-outline</v-icon>
                  </v-btn>
                  <v-btn
                    fab
                    class="elevation-0 mx-1 bg-gradient--cherry"
                    x-small
                    dark
                    @click="confirmDelete(item)"
                  >
                    <v-icon>mdi-trash-can-outline</v-icon>
                  </v-btn>
                  <v-menu offset-y rounded="lg">
                    <template v-slot:activator="{ on, attrs }">
                      <v-btn
                        fab
                        class="elevation-0 mx-1 bg-gradient--palewood"
                        x-small
                        dark
                        v-on="on"
                        v-bind="attrs"
                      >
                        <v-icon>mdi-content-copy</v-icon>
                      </v-btn>
                    </template>
                    <v-card>
                      <v-card-text class="pt-2 pr-md-0">
                        <v-row>
                          <v-col cols="12" md="10" class="py-0 mt-2 pr-md-0">
                            <span class="q-input-label">System link</span>
                            <v-text-field
                              :id="`myInput${item.id}`"
                              solo
                              flat
                              dense
                              :value="HOST_NAME + `/#/test-online/${item.id}`"
                              readonly
                              class="mt-0"
                              hide-details
                              @click="copyLink(item.id)"
                            ></v-text-field>
                          </v-col>
                          <v-col
                            cols="12"
                            md="2"
                            class="py-0 mt-2 d-flex align-end"
                            ><v-btn
                              @click="copyLink(item.id)"
                              dark
                              class="elevation-0 bg-gradient--lightblue"
                              >Copy</v-btn
                            ></v-col
                          >
                          <v-col cols="12" md="10" class="py-0 mt-2 pr-md-0">
                            <span class="q-input-label">Public link</span>
                            <v-text-field
                              :id="`myInput${item.id}Public`"
                              solo
                              flat
                              dense
                              :value="item.metaUrl"
                              readonly
                              class="mt-0"
                              hide-details
                              @click="copyLinkPublic(item.id)"
                            ></v-text-field>
                          </v-col>
                          <v-col
                            cols="12"
                            md="2"
                            class="py-0 mt-2 d-flex align-end"
                            ><v-btn
                              @click="copyLinkPublic(item.id)"
                              dark
                              class="elevation-0 bg-gradient--lightblue"
                              >Copy</v-btn
                            ></v-col
                          ></v-row
                        >
                      </v-card-text>
                    </v-card>
                  </v-menu>
                  <v-snackbar
                    v-model="copied"
                    color="#DFF0D8"
                    top
                    :timeout="1500"
                    class="q-snackbar"
                  >
                    <div
                      class="text-center green--text"
                      style="font-size: 16px"
                    >
                      Copied to Clipboard
                    </div>
                  </v-snackbar>
                </div>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="searchParamsDeThi.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    @input="getAllDeThi(searchParamsDeThi)"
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
        <v-card-title class="headline">{{language.xacNhanXoa}}</v-card-title>
        <v-card-text class="pt-3">{{language.banCoChac}}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            :disabled="deleting"
            @click.native="dialogConfirmDelete = false"
            text
            >{{language.huy}}</v-btn
          >
          <v-btn
            :disabled="deleting"
            :loading="deleting"
            color="red darken-1"
            @click="deleteItem"
            text
            >{{language.xacNhan}}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-bai-nop ref="modalBaiNop"></modal-bai-nop>
    <modal-add-edit-de-thi
      ref="modalAddEditDeThi"
      @updated="getAllDeThi(searchParamsDeThi)"
    ></modal-add-edit-de-thi>
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalBaiNop from "./ModalBaiNop.vue";
import ModalAddEditDeThi from "./ModalAddEditDeThi.vue";
import DeThiApi, { GetDeThiParams } from "@/apiResources/DeThiApi";
import LinhVucThiApi from "@/apiResources/LinhVucThiApi";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { LinhVucThiDTO } from "@/models/TestOnline/LinhVucThiDTO";
import { TrangThaiDeThi } from "@/models/TestOnline/TrangThaiDeThi";
export default Vue.extend({
  components: {
    ModalBaiNop,
    ModalAddEditDeThi,
  },
  data() {
    return {
       language: this.$store.state.language().component.quanLyDeThi,
      landing: false,
      showFilter: true,
      searchParamsDeThi: { itemsPerPage: 10 } as GetDeThiParams,
      dialogConfirmDelete: false,
      loading: false,
      deleting: false,
      selected: {} as any,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyDeThi.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 110,
        },
        {
          text: this.$store.state.language().component.quanLyDeThi.tieuDe,
          value: "tenDeThi",
          align: "start",
          sortable: false,
          width: 200,
        },
        {
          text: this.$store.state.language().component.quanLyDeThi.linhVucThi,
          value: "linhVucThiId",
          align: "center",
          sortable: false,
          width: 100,
        },
        {
          text: this.$store.state.language().component.quanLyDeThi.ngayTao,
          value: "ngayTao",
          align: "center",
          sortable: false,
          width: 150,
        },
        {
          text: this.$store.state.language().component.quanLyDeThi.soCau,
          value: "soCau",
          align: "center",
          sortable: false,
          width: 80,
        },
        {
          text: this.$store.state.language().component.quanLyDeThi.thoiGianLamBai,
          value: "thoiGianLamBai",
          align: "center",
          sortable: false,
          width: 100,
        },
        {
          text:  this.$store.state.language().component.quanLyDeThi.baiNop,
          value: "nguoiLam",
          align: "center",
          sortable: false,
        },
        {
          text:  this.$store.state.language().component.quanLyDeThi.trangThai,
          value: "trangThaiXB",
          align: "center",
          sortable: false,
          width: 110,
        },
      ],
      dsDeThi: [] as DeThiDTO[],
      dsLinhVucThi: [] as LinhVucThiDTO[],
      totalItems: 0 as number | undefined,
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
          name: this.$store.state.language().component.quanLyDeThi.tatCa,
        },
      ],
      HOST: process.env.VUE_APP_ROOT_API,
      copied: false,
      HOST_NAME: "https://insight.lotusacademy.edu.vn",
    };
  },
  created() {
    this.landing = true;
    this.getLinhVucThi();
    this.getAllDeThi(this.searchParamsDeThi);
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
          text: "Test Online",
          disabled: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  methods: {
    formatDate(date: Date) {
      return this.$moment(date).format("DD [thg] MM, YYYY");
    },
    showModalThemSua(isUpdate: boolean, id: number) {
      (this.$refs.modalAddEditDeThi as any).show(isUpdate, id);
    },
    getAllDeThi(searchParamsDeThi: GetDeThiParams): void {
      this.loading = true;
      DeThiApi.getDeThi(searchParamsDeThi)
        .then((res) => {
          this.dsDeThi = res.data;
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
    getLinhVucThi(): void {
      LinhVucThiApi.getLinhVucThi({ itemsPerPage: -1 })
        .then((res) => {
          this.dsLinhVucThi = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    deleteItem(): void {
      this.deleting = true;
      // call api delete
      DeThiApi.deleteDeThi(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai3);
          this.getAllDeThi(this.searchParamsDeThi);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai4);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    confirmDelete(item: any): void {
      this.selected = item;
      if (
        item.isActive ||
        item.trangThaiXuatBan === TrangThaiDeThi.DA_XUAT_BAN
      ) {
        this.$snotify.error(
          this.language.thatBai5
        );
      } else this.dialogConfirmDelete = true;
    },
    showModalBaiNop(deThiId: number): void {
      (this.$refs.modalBaiNop as any).show(deThiId);
    },
    copyLink(id: number) {
      let copyText = document.getElementById(`myInput${id}`) as any;
      copyText.select();
      copyText.setSelectionRange(0, 99999); /*For mobile devices*/
      document.execCommand("copy");
      this.copied = true;
    },
    copyLinkPublic(id: number) {
      let copyText = document.getElementById(`myInput${id}Public`) as any;
      copyText.select();
      copyText.setSelectionRange(0, 99999); /*For mobile devices*/
      document.execCommand("copy");
      this.copied = true;
    },
  },
});
</script>
<style>
.box-avatar-group {
  display: flex;
  align-items: center;
  justify-content: center;
}
.avatar-group--item {
  background-color: #ffffff;
  margin-left: -16px;
  border: 3px solid #ffffff;
  border-radius: 50%;
  z-index: 2;
  transition: all 0.2s ease-in-out;
}
.avatar-group--item .v-image {
  border: 1px solid rgba(0, 0, 0, 0.1) !important;
}
.avatar-group--item:hover {
  transform: translateX(-12px);
}
.btn-show-more {
  z-index: 3;
  background-color: rgb(0, 0, 0, 0.4) !important;
}
.wrapper-avatar-group {
  display: flex;
  justify-content: center;
  max-width: 200px !important;
  width: 180px;
  min-width: 50px;
}
.q-snackbar .v-sheet.v-snack__wrapper:not(.v-sheet--outlined) {
  -webkit-box-shadow: 0px 0px 20px 0px rgba(44, 101, 144, 0.1) !important;
  box-shadow: 0px 0px 20px 0px rgba(44, 101, 144, 0.1) !important;
}
.q-snackbar .v-snack__wrapper {
  min-width: 240px;
  min-height: 40px;
}
</style>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>