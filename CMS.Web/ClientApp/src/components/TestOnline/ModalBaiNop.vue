<template>
  <v-dialog
    v-model="dialog"
    fullscreen
    transition="dialog-bottom-transition"
    scrollable
  >
    <v-card>
      <q-card-title
        :title="language.danhSachNop"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-5 pt-3 pb-0">
        <div class="d-flex align-center mb-3">
          <v-menu offset-x max-width="80" rounded="lg">
            <template v-slot:activator="{ on, attrs }">
              <v-btn
                text
                outlined
                rounded
                color="#636363"
                class="pr-1 pl-3"
                large
                height="42"
                v-on="on"
                v-bind="attrs"
              >
                <span>
                  {{ language.hienThi }}
                  {{
                    searchBaiThiParams.itemsPerPage === -1
                      ? "tất cả"
                      : searchBaiThiParams.itemsPerPage
                  }}
                  <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                </span>
              </v-btn>
            </template>
            <v-list width="80">
              <v-list-item-group
                color="blue lighten-1"
                v-model="searchBaiThiParams.itemsPerPage"
              >
                <v-list-item
                  v-for="(item, index) in itemsPerPageTextLst"
                  :key="index"
                  :value="item.num"
                  class="text-center"
                  @click="getDanhSachBaiThi(searchBaiThiParams)"
                >
                  <v-list-item-title>{{ item.name }}</v-list-item-title>
                </v-list-item>
              </v-list-item-group>
            </v-list>
          </v-menu>
          <v-spacer></v-spacer>
          <div style="width: 250px">
            <v-text-field
              hide-details
              solo
              flat
              dense
              :placeholder="language.timKiem"
              prepend-inner-icon="search"
              v-model="searchBaiThiParams.keywords"
              @input="getDanhSachBaiThi(searchBaiThiParams)"
              clearable
              class="mt-0"
            ></v-text-field>
          </div>
        </div>
        <v-data-table
          :loading="loading"
          :items="dsBaiThi"
          :headers="tableHeader"
          @update:options="getDanhSachBaiThi"
          :options.sync="searchBaiThiParams"
          :page.sync="searchBaiThiParams.page"
          :server-items-length="totalItems"
          hide-default-footer
          @page-count="pageCount = $event"
          class="q-datatable"
        >
          <template v-slot:item.thuHang="{ item }">
            <div class="d-flex justify-center align-center">
              <template v-if="item.thuHang === 1">
                <v-icon color="#FFD700">mdi-trophy</v-icon>
              </template>
              <template v-else-if="item.thuHang === 2">
                <v-icon color="#C0C0C0">mdi-trophy</v-icon>
              </template>
              <template v-else-if="item.thuHang === 3">
                <v-icon color="#cd7f32">mdi-trophy</v-icon>
              </template>
              <template v-else>{{
                item && item.thuHang ? item.thuHang : ""
              }}</template>
            </div>
          </template>
          <template v-slot:item.hoTen="{ item }">
            <div
              class="box-info-hocvien my-2 d-flex justify-start align-center"
            >
              <div class="avatar-border">
                <v-avatar size="42">
                  <v-img
                    :src="
                      item.linkAnhCaNhan
                        ? HOST +
                          '/api/fileupload/download/' +
                          item.linkAnhCaNhan
                        : '/static/img/default-avatar.png'
                    "
                  ></v-img>
                </v-avatar>
              </div>
              <div class="inner-box-info ml-2">
                <a
                  class="mb-0 inner-box-info__name text-decoration--none"
                  @click="showModalHocVien(true, item.hocVienId)"
                  >{{ item.hoTen ? item.hoTen : language.lts }}</a
                >
                <p class="mb-0 inner-box-info__account">
                  {{ item.taiKhoan ? item.taiKhoan : "" }}
                </p>
              </div>
            </div>
          </template>
          <template v-slot:item.ngayLam="{ item }">{{
            item.thoiGianTao ? formatDate(item.thoiGianTao) : ""
          }}</template>
          <template v-slot:item.ngayCham="{ item }">{{
            item.ngayCham ? formatDate(item.ngayCham) : ""
          }}</template>
          <template v-slot:item.diem="{ item }">
            <template v-if="item.daChamDiem">
              <span>
                {{ item.tongDiemCham ? item.tongDiemCham : NaN }} /
                {{ item.tongDiemToiDa ? item.tongDiemToiDa : NaN }} ({{
                  Math.floor((item.tongDiemCham / item.tongDiemToiDa) * 100)
                }}%)
              </span>
            </template>
          </template>
          <template v-slot:item.thoiGianLam="{ item }">{{
            item.thoiGianHoanThanh
              ? calcThoiGianLamBai(item.thoiGianLamBai)
              : ""
          }}</template>
          <template v-slot:item.trangThai="{ item }">
            <v-chip dark :class="`${getTrangThai(item).color}`">
              <v-progress-circular
                v-if="getTrangThai(item).id === 4"
                indeterminate
                size="18"
                width="2"
                class="mr-2"
              ></v-progress-circular>
              {{ getTrangThai(item).status }}
            </v-chip>
          </template>
          <template v-slot:item.thaoTac="{ item }">
            <div class="d-flex justify-space-around">
              <v-chip
                v-if="getTrangThai(item).id !== 4"
                class="elevation-0 bg-gradient--lightblue"
                dark
                :to="`/test-online/${deThiId}/ketqua/${item.taiKhoan}`"
                >{{
                  getTrangThai(item).id === 1 || getTrangThai(item).id === 2
                    ? language.xemLai
                    : language.chamDiem
                }}</v-chip
              >
              <v-chip
                dark
                v-if="getTrangThai(item).id === 2"
                class="elevation-0 bg-gradient--lightblue"
                @click="baoDiem(item)"
                >{{ language.baoKetQua }}</v-chip
              >
              <v-chip
                dark
                v-if="getTrangThai(item).id !== 4"
                class="elevation-0 bg-gradient--cherry"
                @click="confirmDelete(item)"
                >{{ language.clear }}</v-chip
              >
            </div>
          </template>
          <template v-slot:footer>
            <div class="table__footer--pagination d-flex justify-center">
              <v-pagination
                v-model="searchBaiThiParams.page"
                class="my-3"
                :length="pageCount"
                circle
                @input="getDanhSachBaiThi(searchBaiThiParams)"
              ></v-pagination>
            </div>
          </template>
        </v-data-table>
      </v-card-text>
    </v-card>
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
            @click="deleteBaiThi"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-quan-ly-hoc-vien
      ref="modalQuanLyHocVien"
      @updated="getDanhSachBaiThi(searchBaiThiParams)"
    ></modal-quan-ly-hoc-vien>
  </v-dialog>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import { HocVienDTO } from "@/models/HocVienDTO";
import { BaiThiDTO } from "@/models/TestOnline/BaiThiDTO";
import BaiThiApi, { GetBaiThiParams } from "@/apiResources/BaiThiApi";
import DeThiApi from "@/apiResources/DeThiApi";
import ModalQuanLyHocVien from "../NguoiDung/ModalQuanLyHocVien.vue";
export default Vue.extend({
  components: {
    ModalQuanLyHocVien,
  },
  data() {
    return {
      language: this.$store.state.language().component.modalBaiNop,
      dialogConfirmDelete: false,
      isUpdate: false,
      dialog: false,
      loading: false,
      searchBaiThiParams: { itemsPerPage: -1 } as GetBaiThiParams,
      tableHeader: [
        {
          text: this.$store.state.language().component.modalBaiNop.hang,
          value: "thuHang",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.hocVien,
          value: "hoTen",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.ngayLam,
          value: "ngayLam",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.diem,
          value: "diem",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.thoiGianLam,
          value: "thoiGianLam",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.ngayCham,
          value: "ngayCham",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.trangThai,
          value: "trangThai",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalBaiNop.thaoTac,
          value: "thaoTac",
          align: "center",
          sortable: false,
        },
      ],
      dsHocVien: [] as HocVienDTO[],
      dsBaiThi: [] as BaiThiDTO[],
      deThiId: 0 as number,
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
          name: this.$store.state.language().component.modalBaiNop.tatCa,
        },
      ],
      baiThiSelected: {} as BaiThiDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  computed: {
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  methods: {
    show(deThiId: number): void {
      this.dialog = true;
      this.deThiId = deThiId;
      this.getDanhSachBaiThi(this.searchBaiThiParams);
    },
    calcThoiGianLamBai(totalSeconds: number): any {
      const minutes = Math.floor(totalSeconds / 60);
      const seconds = totalSeconds - minutes * 60;
      if (totalSeconds <= 60) return seconds + this.language.giay;
      else if (totalSeconds % 60 === 0) return minutes + this.language.phut;
      else return minutes + this.language.phut + seconds + this.language.giay;
    },
    getTrangThai(item: any): any {
      if (!item.daNopBai)
        return {
          id: 4,
          status: this.language.dangLam,
          color: "bg-gradient--grey",
        };
      else {
        if (item.daChamDiem) {
          if (item.daBaoKetQua)
            return {
              id: 1,
              status: this.language.daBaoKetQua,
              color: "bg-gradient--lightblue",
            };
          else
            return {
              id: 2,
              status: this.language.chuaBaoKetQua,
              color: "bg-gradient--lightpupple",
            };
        } else
          return {
            id: 3,
            status: this.language.chuaCham,
            color: "bg-gradient--palewood",
          };
      }
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD [thg] MM, YYYY");
    },
    getDanhSachBaiThi(searchBaiThiParams: GetBaiThiParams) {
      this.loading = true;
      BaiThiApi.getBaiThi(this.deThiId, this.searchBaiThiParams)
        .then((res) => {
          this.dsBaiThi = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    baoDiem(baiThi: BaiThiDTO) {
      this.loading = true;
      DeThiApi.baoDiemManual(baiThi)
        .then((res) => {
          this.loading = false;
          this.getDanhSachBaiThi(this.searchBaiThiParams);
          this.$snotify.success(this.language.thatBai2);
        })
        .catch((err) => {
          this.loading = false;
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai3);
          }
        });
    },
    confirmDelete(baiThi: any): void {
      this.dialogConfirmDelete = true;
      this.baiThiSelected = baiThi;
    },
    deleteBaiThi() {
      this.loading = true;
      BaiThiApi.deleteBaiThi(this.baiThiSelected.id)
        .then((res) => {
          this.loading = false;
          this.dialogConfirmDelete = false;
          this.baiThiSelected = {} as BaiThiDTO;
          this.getDanhSachBaiThi(this.searchBaiThiParams);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai4);
        });
    },
    hide() {
      this.dialog = false;
    },
    showModalHocVien(isUpdate: boolean, id: any) {
      (this.$refs.modalQuanLyHocVien as any).show(isUpdate, id);
    },
  },
});
</script>
