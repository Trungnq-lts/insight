<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.lichSuTruyCap"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg">
        <v-row class="px-5">
          <v-col cols="12" class="d-flex align-center pt-5 pb-1">
            <v-btn text outlined rounded color="#636363" class="px-5" large>
              <span>{{ language.hienThiTatCa }}</span>
            </v-btn>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" class="d-flex" style="width: 550px">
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
                    @keyup.enter="getLichSuTruyCaps(filters)"
                    clearable
                    class="mt-0 mr-3"
                  ></v-text-field>
                </template>
                <span>{{ language.nhanEnterDeTimKiem }}</span>
              </v-tooltip>
              <v-datepicker
                solo
                flat
                dense
                class="datepicker-input wrapper-filters"
                v-model="filters.ngay"
                style="width: 260px"
                hide-details
                @input="getLichSuTruyCaps(filters)"
              ></v-datepicker>
            </div>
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
                  @keyup.enter="getLichSuTruyCaps(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
            <v-datepicker
              solo
              flat
              dense
              class="wrapper-filters"
              v-model="filters.ngay"
              hide-details
              @input="getLichSuTruyCaps(filters)"
            ></v-datepicker>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachLichSu"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getLichSuTruyCaps"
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
                  @click="showModalThemSua(true, item.hocVienId)"
                >
                  <v-icon>mdi-account-edit</v-icon>
                </v-btn>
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
                      <v-avatar size="42">
                        <v-img
                          :src="
                            item.hocVien.linkAnhCaNhan
                              ? HOST +
                                '/api/fileupload/download/' +
                                item.hocVien.linkAnhCaNhan
                              : '/static/img/default-avatar.png'
                          "
                        ></v-img>
                      </v-avatar>
                    </v-badge>
                    <v-avatar size="42" v-else>
                      <v-img
                        :src="
                          item.hocVien.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.hocVien.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                      ></v-img>
                    </v-avatar>
                  </div>
                  <div class="inner-box-info ml-2">
                    <div class="mb-0 inner-box-info__name">
                      {{ item.hocVien ? item.hocVien.hoTen : "Lotusian" }}
                    </div>
                    <p class="mb-0 inner-box-info__account">
                      {{ item.hocVien ? item.hocVien.account : "" }}
                    </p>
                  </div>
                </div></template
              >
              <template v-slot:item.totalTimeOnline="{ item }">
                {{ formatTime(item.totalTimeOnline) }}
                <router-link
                  class="text-decoration--none"
                  style="color: #50b5ff"
                  :to="`lich-su-truy-cap/${item.hocVienId}`"
                  >{{ language.xemChiTiet }}</router-link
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
                    @input="getLichSuTruyCaps(filters)"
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
    <modal-quan-ly-hoc-vien
      ref="modalQuanLyHocVien"
      @updated="getLichSuTruyCaps(filters)"
    ></modal-quan-ly-hoc-vien>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import LichSuTruyCapApi, {
  GetLichSuTruyCapParams,
} from "../../apiResources/LichSuTruyCapApi";
import { LichSuTruyCapDTO } from "../../models/LichSuTruyCapDTO";
import ModalQuanLyHocVien from "./ModalQuanLyHocVien.vue";

export default Vue.extend({
  components: { ModalQuanLyHocVien },
  data() {
    return {
      language: this.$store.state.language().component.lichSuTruyCap,
      pageCount: 0 as number | any,
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: -1,
        ngay: this.$moment().format(),
      } as GetLichSuTruyCapParams,
      totalItems: 0 as number | undefined,
      tableHeader: [
        {
          text: "#",
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 50,
        },
        {
          text: this.$store.state.language().component.lichSuTruyCap.nguoiDung,
          value: "user",
          align: "center",
          sortable: false,
        },
        {
          text: "Client Ip",
          value: "clientIpAddress",
          align: "center",
          sortable: false,
        },
        {
          text: "Browser",
          value: "browser",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.lichSuTruyCap
            .thoiGianOnline,
          value: "totalTimeOnline",
          align: "center",
          sortable: false,
        },
      ],
      dsLSTC: [] as LichSuTruyCapDTO[],
      danhSachLichSu: [] as any[],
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
          text: this.$store.state.language().component.lichSuTruyCap.lichSuTruyCap,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.smAndDown;
    },
    getUserOnlines(): any[] {
      return this.$store.state.userOnlines;
    },
  },
  watch: {
    keywords: function (newVal) {
      this.filters.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getLichSuTruyCaps(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getLichSuTruyCaps(this.filters);
  },
  methods: {
    showModalThemSua(isUpdate: boolean, id: any) {
      (this.$refs.modalQuanLyHocVien as any).show(isUpdate, id);
    },
    getLichSuTruyCaps(filters: GetLichSuTruyCapParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      LichSuTruyCapApi.getLichSuTruyCap(filters)
        .then((res) => {
          this.dsLSTC = res.data;
          this.totalItems = res.pagination.totalItems;
          this.handle();
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    handle() {
      this.danhSachLichSu = [];
      if (this.dsLSTC.length > 0) {
        let currLichSuSelected = {
          hocVienId: this.dsLSTC[0].hocVienId,
          hocVien: this.dsLSTC[0].hocVien,
          clientIpAddress: this.dsLSTC[0].clientIpAddress,
          browser: this.dsLSTC[0].browser,
          totalTimeOnline: this.$moment(this.dsLSTC[0].thoiGianKetThuc).diff(
            this.$moment(this.dsLSTC[0].thoiGianBatDau),
            "seconds"
          ),
        };
        this.danhSachLichSu.push(currLichSuSelected);
        let indexSelected = 0;
        if (this.dsLSTC.length > 1) {
          for (let i = 1; i < this.dsLSTC.length; i++) {
            if (
              this.dsLSTC[i].hocVienId === currLichSuSelected.hocVienId &&
              this.dsLSTC[i].clientIpAddress ===
                currLichSuSelected.clientIpAddress &&
              this.dsLSTC[i].browser === currLichSuSelected.browser
            ) {
              this.danhSachLichSu[indexSelected].totalTimeOnline +=
                this.$moment(this.dsLSTC[i].thoiGianKetThuc).diff(
                  this.$moment(this.dsLSTC[i].thoiGianBatDau),
                  "seconds"
                );
            } else {
              currLichSuSelected = {
                hocVienId: this.dsLSTC[i].hocVienId,
                hocVien: this.dsLSTC[i].hocVien,
                clientIpAddress: this.dsLSTC[i].clientIpAddress,
                browser: this.dsLSTC[i].browser,
                totalTimeOnline: this.$moment(
                  this.dsLSTC[i].thoiGianKetThuc
                ).diff(this.$moment(this.dsLSTC[i].thoiGianBatDau), "seconds"),
              };
              this.danhSachLichSu.push(currLichSuSelected);
              indexSelected++;
            }
          }
        }
      }
    },
    formatTime(totalTimeOnline: any) {
      const minutes = Math.floor(totalTimeOnline / 60);
      const hours = minutes > 60 ? Math.floor(minutes / 60) : 0;
      return hours > 0
        ? `${hours} h ${minutes - hours * 60} m`
        : `${minutes} m`;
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
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>
