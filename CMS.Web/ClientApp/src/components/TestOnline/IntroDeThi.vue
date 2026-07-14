<template>
  <v-container class="pa-0 mt-sm-3">
    <v-card
      class="q-card-shadow rounded-lg card-min-height mx-auto"
      width="850"
    >
      <v-container>
        <template v-if="loading">
          <v-card
            flat
            class="px-md-12 mx-auto my-md-8 card-loading"
            width="750"
          >
            <v-skeleton-loader type="article, actions"></v-skeleton-loader>
          </v-card>
        </template>
        <template v-else>
          <template v-if="deThi">
            <v-card
              v-if="isNotExist"
              flat
              class="px-md-12 mx-auto my-md-8"
              width="750"
            >
              <v-card-title class="mb-2" style="font-size: 48px; color: #292929"
                >OOPS!</v-card-title
              >
              <v-card-text class="de-thi--content" style="color: #292929">{{
                language.des
              }}</v-card-text>
              <v-card-actions class="px-4 pt-0">
                <v-btn
                  elevation="0"
                  dark
                  height="38"
                  class="px-4"
                  outlined
                  color="blue lighten-1"
                  to="/"
                  >HOME</v-btn
                >
              </v-card-actions>
            </v-card>
            <v-card
              v-else-if="isExpireDateAndChuaLam"
              flat
              class="px-md-12 mx-auto my-md-8"
              width="750"
            >
              <v-card-title class="mb-2" style="font-size: 48px; color: #292929"
                >OOPS!</v-card-title
              >
              <v-card-text class="de-thi--content" style="color: #292929">{{
                language.des2
              }}</v-card-text>
              <v-card-actions class="px-4 pt-0">
                <v-btn
                  elevation="0"
                  dark
                  height="38"
                  class="px-4"
                  outlined
                  color="blue lighten-1"
                  to="/"
                  >HOME</v-btn
                >
              </v-card-actions>
            </v-card>
            <v-card
              v-else-if="notAvailableRole"
              flat
              class="px-md-12 mx-auto my-md-8"
              width="750"
            >
              <v-card-title
                class="mb-2"
                style="font-size: 48px; color: #292929"
                >{{ language.thongBao }}</v-card-title
              >
              <v-card-text class="de-thi--content" style="color: #292929">{{
                language.des3
              }}</v-card-text>
              <v-card-actions class="px-4 pt-0">
                <v-btn
                  elevation="0"
                  dark
                  height="38"
                  class="px-4"
                  outlined
                  color="blue lighten-1"
                  to="/"
                  >HOME</v-btn
                >
              </v-card-actions>
            </v-card>
            <v-card v-else flat class="px-md-12 mx-auto my-md-8" width="750">
              <v-card-title class="de-thi--title pb-2">{{
                deThi.tenDeThi
              }}</v-card-title>
              <v-card-text>
                <p class="de-thi--content" style="padding-left: 1px">
                  {{ deThi.moTa }}
                </p>
                <p class="de-thi--content mb-1">
                  <v-icon left size="26" class="mb-1"
                    >mdi-help-circle-outline</v-icon
                  >
                  {{ language.soCau }}
                  {{ deThi.soCau ? deThi.soCau : language.koXacDinh }}
                </p>
                <p class="de-thi--content mb-0">
                  <v-icon left size="26" class="mb-1">mdi-clock-outline</v-icon>
                  {{ language.thoiGianLamBai }}
                  {{
                    deThi.thoiGianLamBai
                      ? deThi.thoiGianLamBai + language.phut
                      : language.koXacDinh
                  }}
                </p>
              </v-card-text>
              <v-card-actions class="pa-4 pt-0">
                <v-btn
                  v-if="getBtnLamBai"
                  elevation="0"
                  dark
                  height="40"
                  :class="`px-4 ${getColorBtn}`"
                  :to="`/test-online/${deThiId}/details`"
                  >{{ checkTrangThaiDeThi }}</v-btn
                >
                <!-- <v-btn
                  v-if="getBtnLamBai"
                  elevation="0"
                  dark
                  height="40"
                  class="px-4"
                  :color="getColorBtn"
                  @click="loading=true"
                >{{checkTrangThaiDeThi}}</v-btn>-->
                <v-btn
                  v-else
                  elevation="0"
                  dark
                  height="40"
                  class="px-4 bg-gradient--done"
                  :to="`/test-online/${deThiId}/ketqua`"
                  >{{ language.xemKetQua }}</v-btn
                >
              </v-card-actions>
            </v-card>
          </template>
        </template>
      </v-container>
    </v-card>
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import DeThiApi from "@/apiResources/DeThiApi";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { TrangThaiDeThi } from "@/models/TestOnline/TrangThaiDeThi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.inTroDeThi as any,
      loading: false,
      deThiId: undefined as any,
      deThi: {} as DeThiDTO,
      notFound: false,
    };
  },
  created() {
    this.deThiId = this.$route.params.deThiId;
    this.getGioiThieuDeThi(this.$route.params.deThiId);
  },
  computed: {
    checkTrangThaiDeThi() {
      switch (this.deThi.trangThaiDeThi) {
        case TrangThaiDeThi.CHUA_LAM:
          // @ts-ignore
          return this.language.batDau;
        case TrangThaiDeThi.DANG_LAM:
          // @ts-ignore
          return this.language.tiepTuc;
        default:
          // @ts-ignore
          return this.language.koXacDinh;
      }
    },
    getBtnLamBai() {
      if (
        this.deThi.trangThaiDeThi === TrangThaiDeThi.CHUA_LAM ||
        this.deThi.trangThaiDeThi === TrangThaiDeThi.DANG_LAM
      )
        return true;
      else if (this.deThi.trangThaiDeThi === TrangThaiDeThi.LAM_XONG)
        return false;
      else return undefined;
    },
    getColorBtn() {
      if (this.deThi.trangThaiDeThi === TrangThaiDeThi.DANG_LAM)
        return "bg-gradient--doing";
      else return "bg-gradient--start";
    },
    isNotExist() {
      // @ts-ignore
      return (
        // @ts-ignore
        this.notFound ||
        // @ts-ignore
        this.deThi.trangThaiDeThi === TrangThaiDeThi.KHONG_TON_TAI
      );
    },
    isExpireDateAndDaLam() {
      // @ts-ignore
      return this.deThi.trangThaiDeThi === TrangThaiDeThi.DA_LAM_VA_DA_HET_HAN;
    },
    isExpireDateAndChuaLam() {
      return (
        // @ts-ignore
        this.deThi.trangThaiDeThi === TrangThaiDeThi.CHUA_LAM_VA_DA_HET_HAN
      );
    },
    notAvailableRole() {
      // @ts-ignore
      return this.deThi.trangThaiDeThi === TrangThaiDeThi.KHONG_CO_QUYEN;
    },
  },
  methods: {
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    getGioiThieuDeThi(deThiId: any) {
      this.loading = true;
      DeThiApi.getGioiThieuDeThi(deThiId)
        .then((res) => {
          this.deThi = res;
          this.loading = false;
          this.notFound = false;
        })
        .catch((err) => {
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai1);
          }
          this.loading = false;
          this.notFound = true;
        });
    },
  },
});
</script>
<style>
.de-thi--title {
  color: #0e141e;
  font-size: 28px;
}
.de-thi--content {
  font-size: 17.2px;
  color: #576871;
}
.card-loading .v-skeleton-loader__actions {
  text-align: left !important;
}
</style>
