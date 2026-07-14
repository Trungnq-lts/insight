<template>
  <v-dialog
    v-model="dialog"
    class=""
    width="800"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <template v-if="!landing">
      <v-card class="rounded-lg">
        <q-card-title
          :title="
            this.getTenCaHoc(this.filters.caHoc) +
            ' • ' +
            this.formatDate(this.filters.ngayDiemDanh)
          "
          @click="dialog = false"
        ></q-card-title>
        <v-card-text class="pa-5">
          <v-data-table
            :loading="loading"
            :headers="tableHeader"
            :items="danhSachDiemDanh"
            :server-items-length="totalItems"
            group-by="nguoiTaoId"
            item-key="id"
            hide-default-footer
            show-group-by
            show-expand
            single-expand
            expand-icon="mdi-note-outline"
          >
            <template v-slot:header.caHoc="{ header }">
              <div>
                {{ header.text }}
              </div>
            </template>
            <template
              v-slot:group.header="{ group, groupBy, headers, toggle, isOpen }"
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
            <template v-slot:item.user="{ item }">
              <div
                class="box-info-hocvien my-2 d-flex justify-start align-center"
              >
                <div class="avatar-border border-avatar">
                  <v-badge
                    bordered
                    bottom
                    color="success"
                    dot
                    offset-x="10"
                    offset-y="10"
                    class="mt-0 avatar-badge"
                    v-if="checkOnline(item.hocVienId)"
                  >
                    <v-avatar size="36">
                      <v-img
                        :src="
                          item.linkAnhDaiDienHocVien
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.linkAnhDaiDienHocVien
                            : '/static/img/default-avatar.png'
                        "
                      ></v-img>
                    </v-avatar>
                  </v-badge>
                  <v-avatar size="36" v-else>
                    <v-img
                      :src="
                        item.linkAnhDaiDienHocVien
                          ? HOST +
                            '/api/fileupload/download/' +
                            item.linkAnhDaiDienHocVien
                          : '/static/img/default-avatar.png'
                      "
                    ></v-img>
                  </v-avatar>
                </div>
                <div class="inner-box-info ml-2">
                  <div class="mb-0 inner-box-info__name">
                    <a @click="showModalThemSua(true, item.hocVienId)"
                      >{{ item.tenHocVien ? item.tenHocVien : language.lts }}
                    </a>
                  </div>
                </div>
              </div>
            </template>
            <template v-slot:item.trangThai="{ item }">
              {{ getTenTrangThaiDiemDanh(item.trangThaiDiemDanh) }}
            </template>
            <template v-slot:item.linkAnhChungNhan="{ item }">
              <v-icon
                v-if="item.linkAnhChungNhan"
                @click="showModalShowImage(item.linkAnhChungNhan)"
                >image</v-icon
              >
            </template>
            <template v-slot:item.thoiGianDiemDanh="{ item }">
              {{ formatTime(item.thoiGianDiemDanh) }}
            </template>
            <template v-slot:expanded-item="{ headers, item }">
              <td :colspan="headers.length">
                <div class="py-2" v-if="item.ghiChu">
                  {{ language.ghiChu }} {{ item.ghiChu }}
                </div>
                <div class="py-2" v-if="item.lyDoNghi">
                  {{ language.lyDoNghi }} {{ item.lyDoNghi }}
                </div>
              </td>
            </template>
          </v-data-table>
        </v-card-text>
      </v-card>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <modal-quan-ly-hoc-vien
      ref="modalQuanLyHocVien"
      @updated="getDiemDanhHocViens(filters)"
    ></modal-quan-ly-hoc-vien>
    <modal-show-image ref="modalShowImage"></modal-show-image>
  </v-dialog>
</template>
<script lang="ts">
import { TrangThaiDiemDanh } from "@/models/TrangThaiDiemDanh";
import { Vue } from "vue-property-decorator";
import DiemDanhHocVienApi, {
  GetTongHopDiemDanhHocVienParams,
} from "../../apiResources/DiemDanhHocVienApi";
import { DiemDanhHocVienDTO } from "../../models/DiemDanhHocVienDTO";
import ModalQuanLyHocVien from "../NguoiDung/ModalQuanLyHocVien.vue";
import ModalShowImage from "../Commons/Image/ModalShowImage.vue";
export default Vue.extend({
  components: { ModalQuanLyHocVien, ModalShowImage },
  data() {
    return {
      language: this.$store.state.language().component.chiTietDiemDanh,
      dialog: false,
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: -1,
      } as GetTongHopDiemDanhHocVienParams,
      totalItems: 0 as number | undefined,
      tableHeader: [
        {
          text: this.$store.state.language().component.chiTietDiemDanh.troGiang,
          value: "nguoiTaoId",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.chiTietDiemDanh.hocVien2,
          value: "user",
          align: "center",
          sortable: false,
          groupable: false,
        },
        {
          text: this.$store.state.language().component.chiTietDiemDanh
            .trangThai,
          value: "trangThai",
          align: "center",
          sortable: false,
          groupable: false,
        },
        {
          text: this.$store.state.language().component.chiTietDiemDanh
            .tgDiemDanh,
          value: "thoiGianDiemDanh",
          align: "center",
          sortable: false,
          groupable: false,
        },
        {
          text: this.$store.state.language().component.chiTietDiemDanh.anh,
          value: "linkAnhChungNhan",
          align: "center",
          sortable: false,
          groupable: false,
        },
        {
          text: "",
          value: "data-table-expand",
          align: "center",
          sortable: false,
          groupable: false,
        },
      ],
      danhSachDiemDanh: [] as DiemDanhHocVienDTO[],
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  computed: {
    getUserOnlines(): any[] {
      return this.$store.state.userOnlines;
    },
  },
  methods: {
    show(ngayDiemDanh: Date, caHoc: number) {
      this.landing = true;
      this.filters.ngayDiemDanh = ngayDiemDanh;
      this.filters.caHoc = caHoc;
      this.getDiemDanhHocViens(this.filters);
      this.dialog = true;
    },
    showModalShowImage(linkAnh: string) {
      (this.$refs.modalShowImage as any).show(linkAnh);
    },
    getThongTinTroGiang(troGiangId: number) {
      let troGiang = this.danhSachDiemDanh.find(
        (x) => x.nguoiTaoId === troGiangId
      );
      let res = {
        hoTen: troGiang ? troGiang.nguoiTao.hoTen : "",
        soHocVien: this.danhSachDiemDanh.filter(
          (x) =>
            x.nguoiTaoId === troGiangId &&
            x.trangThaiDiemDanh !== TrangThaiDiemDanh.XIN_NGHI
        ).length,
      };
      return res;
    },
    getTenCaHoc(caHoc: any) {
      switch (caHoc) {
        case 1:
          return this.language.sang;
        case 2:
          return this.language.chieu;
        case 3:
          return this.language.toi;
        default:
          return this.language.koBiet;
      }
    },
    getTenTrangThaiDiemDanh(trangThaiDiemDanh: number) {
      switch (trangThaiDiemDanh) {
        case TrangThaiDiemDanh.DUNG_GIO:
          return this.language.dungGio;
        case TrangThaiDiemDanh.MUON:
          return this.language.muon;
        case TrangThaiDiemDanh.XIN_NGHI:
          return this.language.xinNghi;
        default:
          return this.language.koDen;
      }
    },
    showModalThemSua(isUpdate: boolean, id: any) {
      (this.$refs.modalQuanLyHocVien as any).show(isUpdate, id);
    },
    getDiemDanhHocViens(filters: GetTongHopDiemDanhHocVienParams) {
      this.loading = true;
      DiemDanhHocVienApi.getDiemDanhHocVien(filters)
        .then((res) => {
          this.danhSachDiemDanh = res.data;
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
    formatTime(date: Date) {
      return this.$moment(date).format("H:mm");
    },
    formatDate(date: any) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    checkOnline(hocVienId: number) {
      return (
        this.getUserOnlines &&
        this.getUserOnlines.findIndex((x) => x.id === hocVienId) !== -1
      );
    },
  },
});
</script>
<style>
.box-total {
  font-size: 20px;
}
</style>
