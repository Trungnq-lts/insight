<template>
  <div class="page-khao-sat-repo" style="background: none">
    <v-container class="pa-0 pa-sm-2 mt-sm-3">
      <template v-if="!landing">
        <div>
          <v-breadcrumbs class="px-3 py-0 item-bread" :items="breadcrumbs">
            <template v-slot:divider>
              <v-icon>mdi-chevron-right</v-icon>
            </template>
            <template v-slot:item="{ item }">
              <v-breadcrumbs-item :href="item.href" :disabled="item.disabled">{{
                item.text
              }}</v-breadcrumbs-item>
            </template>
          </v-breadcrumbs>
        </div>
        <v-row>
          <v-col cols="12" md="8" class="pt-0 pb-1 d-flex align-center">
            <span class="px-3 page-header__title">{{
              language.danhSachDeThi
            }}</span>
          </v-col>
          <v-col cols="12" md="4" class="py-0 mb-1 d-flex align-center">
            <v-text-field
              solo
              flat
              hide-details
              prepend-inner-icon="search"
              :placeholder="language.timKiem"
              v-model="searchParamsDeThi.keywords"
              @input="getAllDeThi(searchParamsDeThi)"
              clearable
              class="mt-0"
            ></v-text-field>
            <v-menu
              bottom
              left
              offset-y
              :close-on-content-click="false"
              transition="scale-transition"
              origin="top right"
            >
              <template v-slot:activator="{ on }">
                <v-btn
                  height="40"
                  tile
                  class="px-3"
                  color="blue lighten-1"
                  text
                  v-on="on"
                  :ripple="false"
                >
                  {{ language.linhVuc }}
                  <v-icon size="22" color="blue lighten-1"
                    >mdi-menu-down</v-icon
                  >
                </v-btn>
              </template>
              <v-list>
                <v-list-item
                  @click="
                    getAllDeThi({
                      linhVucThiId: null,
                      itemsPerPage: 6,
                      keywords: searchParamsDeThi.keywords,
                    })
                  "
                >
                  <v-list-item-title>Tất cả</v-list-item-title>
                </v-list-item>
                <v-list-item-group
                  color="blue lighten-1"
                  v-model="searchParamsDeThi.linhVucThiId"
                >
                  <v-list-item
                    v-for="linhVuc in dsLinhVucThi"
                    :key="linhVuc.id"
                    :value="linhVuc.id"
                    @click="getAllDeThi(searchParamsDeThi)"
                  >
                    <v-list-item-title>{{
                      linhVuc ? linhVuc.tenLinhVucThi : ""
                    }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
          </v-col>
        </v-row>
        <v-card
          class="q-card-shadow rounded-lg card-min-height my-3 pb-0 pt-2 px-4"
        >
          <v-row>
            <!-- <v-col cols="12" md="3" class="py-0 pl-md-0 mb-1">
            <span class="q-label mb-2">Lĩnh vực</span>
            <v-autocomplete
              solo
              flat
              hide-details
              :items="dsLinhVucThi"
              item-text="tenLinhVucThi"
              item-value="id"
              v-model="searchParamsDeThi.linhVucThiId"
              @input="getAllDeThi(searchParamsDeThi)"
              clearable
              class="mt-0"
            ></v-autocomplete>
            </v-col>-->
            <v-col cols="12" class="py-0">
              <v-data-iterator
                :loading="loading"
                :items="dsDeThi"
                @update:options="getAllDeThi"
                :options.sync="searchParamsDeThi"
                :server-items-length="totalItems"
                locale="vi-Vi"
              >
                <template v-slot:default="props">
                  <v-row class="px-1">
                    <template v-if="loading">
                      <v-col
                        v-for="(item, i) in 3"
                        :key="i"
                        cols="12"
                        md="4"
                        class="px-2"
                      >
                        <v-card flat outlined>
                          <v-skeleton-loader type="card"></v-skeleton-loader>
                        </v-card>
                      </v-col>
                    </template>
                    <template v-else>
                      <v-col
                        v-for="(item, index) in props.items"
                        :key="index"
                        cols="12"
                        md="4"
                        style="padding: 9px 8px"
                      >
                        <v-hover v-slot:default="{ hover }">
                          <v-card outlined :elevation="hover ? 12 : 0">
                            <v-card-title
                              style="background-color: #f0f2f5; font-size: 18px"
                              class="pt-2 pb-3"
                              >{{
                                item && item.linhVucThi
                                  ? item.linhVucThi.tenLinhVucThi
                                  : ""
                              }}</v-card-title
                            >
                            <v-card-text class="px-4 pt-3 pb-0 box-info-de-thi">
                              <div>
                                <span class="ten-de-thi">{{
                                  item ? item.tenDeThi : ""
                                }}</span>
                              </div>
                              <div class="inner-info mb-3">
                                {{
                                  item && item.moTa
                                    ? trimWords(item.moTa, 5, "...")
                                    : ""
                                }}
                              </div>
                              <div class="inner-info">
                                {{ language.thoiGian }}
                                {{ item ? item.thoiGianLamBai : "" }}
                                {{ language.phut }}
                              </div>
                              <div class="inner-info">
                                {{ language.ngayKetThuc }}
                                {{
                                  item && item.laVoHanHieuLuc
                                    ? language.voHan
                                    : formatDate(item.thoiGianHieuLuc)
                                }}
                              </div>
                            </v-card-text>
                            <v-card-actions class="pa-4 pt-3">
                              <v-spacer></v-spacer>
                              <v-btn
                                :to="getTrangThaiDeThi(item).link"
                                height="38"
                                :dark="
                                  item &&
                                  item.trangThaiDeThi !== null &&
                                  item.trangThaiDeThi !== 4
                                "
                                :disabled="item && item.trangThaiDeThi === 4"
                                :class="`elevation-0 px-3 ${
                                  getTrangThaiDeThi(item).color
                                }`"
                                >{{ getTrangThaiDeThi(item).name }}</v-btn
                              >
                            </v-card-actions>
                          </v-card>
                        </v-hover>
                      </v-col>
                    </template>
                  </v-row>
                </template>
              </v-data-iterator>
            </v-col>
          </v-row>
        </v-card>
      </template>
      <template v-else>
        <circle-loading></circle-loading>
      </template>
    </v-container>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import DeThiApi, { GetDSDeThiHocVienParams } from "@/apiResources/DeThiApi";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import LinhVucThiApi from "@/apiResources/LinhVucThiApi";
import { LinhVucThiDTO } from "../../models/TestOnline/LinhVucThiDTO";
import { TrangThaiDeThi } from "@/models/TestOnline/TrangThaiDeThi";
export default Vue.extend({
  data() {
    return {
      language: this.$store.state.language().component.danhSachDeThiCuaToi,
      dsDeThi: [] as DeThiDTO[],
      loading: false,
      landing: false,
      searchParamsDeThi: { itemsPerPage: 6 } as GetDSDeThiHocVienParams,
      totalItems: 0 as number | undefined,
      dsLinhVucThi: [] as LinhVucThiDTO[],
    };
  },
  created() {
    this.landing = true;
    this.getAllDeThi(this.searchParamsDeThi);
    this.getLinhVucThi();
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
  },
  methods: {
    formatDate(date: Date) {
      return this.$moment(date).format("D [thg] M, YYYY");
    },
    getTrangThaiDeThi(item: DeThiDTO) {
      switch (item.trangThaiDeThi) {
        case TrangThaiDeThi.CHUA_LAM:
          return {
            link: `/test-online/${item.id}`,
            color: "bg-gradient--start",
            name: this.language.batDauNgay,
          };
        case TrangThaiDeThi.DANG_LAM:
          return {
            link: `/test-online/${item.id}`,
            color: "bg-gradient--doing",
            name: this.language.dangLam,
          };
        case TrangThaiDeThi.LAM_XONG:
          return {
            link: `/test-online/${item.id}/ketqua`,
            color: "bg-gradient--done",
            name: this.language.xemKetQua,
          };
        case TrangThaiDeThi.CHUA_LAM_VA_DA_HET_HAN:
          return {
            link: "",
            color: "bg-gradient--end",
            name: this.language.daKetThuc,
          };
        case TrangThaiDeThi.DA_LAM_VA_DA_HET_HAN:
          return {
            link: `/test-online/${item.id}/details`,
            color: "bg-gradient--lightblue",
            name: this.language.xemLai,
          };
        default:
          return {
            link: "",
            color: "",
            name:this.language.khongXacDinh,
          };
      }
    },
    trimWords(str: string, numWords: number, more = "") {
      // Đếm số từ, nếu số từ trong câu lớn hơn số từ cần cắt mới phải cắt
      let countWords = str;
      countWords = countWords.replace(/(^\s*)|(\s*$)/gi, "");
      countWords = countWords.replace(/[ ]{2,}/gi, " ");
      countWords = countWords.replace(/\n /, "\n");
      if (countWords.split(" ").length > numWords) {
        str = str.split(" ").splice(0, numWords).join(" ");
        str += more;
      }

      return str;
    },
    getAllDeThi(searchParamsDeThi: GetDSDeThiHocVienParams): void {
      this.loading = true;
      if (searchParamsDeThi.linhVucThiId === null)
        this.searchParamsDeThi.linhVucThiId = null;
      DeThiApi.getDSDeThiHocVien(searchParamsDeThi)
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
          this.$snotify.error("Lấy danh sách lĩnh vực thi thất bại!");
        });
    },
  },
});
</script>
<style>
.page-khao-sat-repo {
  background-color: #fff;
}
.page-khao-sat-repo .v-text-field.v-text-field--solo .v-input__control {
  min-height: 40px;
}
.page-khao-sat-repo .v-card:not(.v-sheet--tile):not(.v-card--shaped) {
  border-radius: 8px;
}
.page-khao-sat-repo .box-info-de-thi .ten-de-thi {
  font-size: 18px;
  color: #292929;
}
.inner-info {
  font-size: 15px;
  color: #576871;
  line-height: 1.56;
}
.bg-gradient--start {
  background-image: linear-gradient(to right, #34b9e5, #199bec);
}
.bg-gradient--doing {
  background-image: linear-gradient(to right, #cc86ec, #c434dd);
}
.bg-gradient--end {
  background-image: linear-gradient(to right, #b8c8ca, #9fa8ad);
}
.bg-gradient--done {
  background-image: linear-gradient(to right, #37cc3e, #1ead42);
}
</style>
<style scoped>
.v-card {
  transition: all 0.5s ease-in-out;
}
</style>
