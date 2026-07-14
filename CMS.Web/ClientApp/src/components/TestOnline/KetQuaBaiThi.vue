<template>
  <v-container class="pa-0 mt-sm-3">
    <template v-if="!loading">
      <v-card
        class="q-card-shadow rounded-lg card-min-height mx-auto"
        width="1100"
      >
        <v-container>
          <v-card
            v-if="trangThaiKetQua === 1"
            flat
            class="px-md-12 mx-auto my-md-8"
            width="750"
          >
            <div>
              <v-img
                class="mx-auto"
                width="450"
                src="static/img/trophy.png"
              ></v-img>
            </div>
            <div class="text-center">
              <p class="ket-qua--title mb-2">
                {{ language.des1 }}
              </p>
              <p class="ket-qua--content mb-2">
                {{ language.des2 }}
                {{
                  checkNULLorUndefined(baiThi.tongDiemCham)
                    ? baiThi.tongDiemCham
                    : NaN
                }}
                /
                {{
                  checkNULLorUndefined(baiThi.tongDiemToiDa)
                    ? baiThi.tongDiemToiDa
                    : NaN
                }}
                ({{ percentKQ }}%)
              </p>
              <p class="ket-qua--content mb-2">
                {{ language.des3 }} {{ thoiGianLamBai }}
              </p>
            </div>

            <v-card-actions class="pa-4 d-flex justify-center">
              <v-btn
                elevation="0"
                dark
                height="40"
                class="px-3 bg-gradient--lightblue"
                :loading="loading"
                :to="`/test-online/${deThiId}/details`"
                >{{ language.xemLaiKetQua }}</v-btn
              >
            </v-card-actions>
          </v-card>
          <v-card
            v-else-if="trangThaiKetQua === 2 || trangThaiKetQua === 3"
            flat
            class="px-md-12 mx-auto mt-md-10"
            width="750"
          >
            <v-card-title style="font-size: 40px; color: #292929">{{
              language.thongBao
            }}</v-card-title>
            <v-card-text class="ket-qua--content" style="color: #292929">{{
              language.des4
            }}</v-card-text>
            <v-card-actions class="px-4 pt-0">
              <v-btn
                elevation="0"
                dark
                height="38"
                class="px-4"
                outlined
                color="blue lighten-1"
                :to="`/`"
                >HOME</v-btn
              >
            </v-card-actions>
          </v-card>
          <v-card
            v-else-if="trangThaiKetQua === 4"
            flat
            class="px-md-12 mx-auto mt-md-10"
            width="750"
          >
            <v-card-title class="mb-2" style="font-size: 48px; color: #292929"
              >OOPS!</v-card-title
            >
            <v-card-text class="ket-qua--content" style="color: #292929">{{
              language.des5
            }}</v-card-text>
            <v-card-actions class="px-4 pt-0">
              <v-btn
                elevation="0"
                dark
                height="38"
                class="px-4"
                outlined
                color="blue lighten-1"
                :to="`/`"
                >HOME</v-btn
              >
            </v-card-actions>
          </v-card>
          <v-card v-else flat class="px-md-12 mx-auto mt-md-10" width="750">
            <v-card-title class="mb-2" style="font-size: 48px; color: #292929"
              >OOPS!</v-card-title
            >
            <v-card-text class="ket-qua--content" style="color: #292929">{{
              language.des6
            }}</v-card-text>
            <v-card-actions class="px-4 pt-0">
              <v-btn
                elevation="0"
                dark
                height="38"
                class="px-4"
                outlined
                color="blue lighten-1"
                :to="`/`"
                >HOME</v-btn
              >
            </v-card-actions>
          </v-card>
        </v-container>
        <!-- Vector Designed By Windy from   <a href="https://pikbest.com/png-images/flat-wind-champions-cup_2215493.html"/>Pikbest</a> -->
      </v-card></template
    >
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import DeThiApi from "@/apiResources/DeThiApi";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { TrangThaiDeThi } from "@/models/TestOnline/TrangThaiDeThi";
import { BaiThiDTO } from "@/models/TestOnline/BaiThiDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.ketQuaBaiThi,
      loading: false,
      deThiId: undefined as any,
      baiThi: {} as BaiThiDTO,
    };
  },
  created() {
    this.deThiId = this.$route.params.deThiId;
    this.checkKetQua(this.$route.params.deThiId);
  },
  computed: {
    calcThoiGianLamBai(): any {
      let timeBatDau = this.$moment(this.baiThi.thoiGianTao);
      let timeHoanThanh = this.$moment(this.baiThi.thoiGianHoanThanh);
      return timeHoanThanh.diff(timeBatDau, "seconds");
    },
    minutes(): any {
      return Math.floor(this.calcThoiGianLamBai / 60);
    },
    seconds(): any {
      return this.calcThoiGianLamBai - this.minutes * 60;
    },
    thoiGianLamBai(): any {
      if (this.calcThoiGianLamBai <= 60)
        return this.seconds + this.language.giay;
      else if (this.calcThoiGianLamBai % 60 === 0)
        return this.minutes + this.language.phut;
      else
        return (
          this.minutes + this.language.phut + this.seconds + this.language.giay
        );
    },
    percentKQ(): any {
      if (this.baiThi.tongDiemCham === 0) return 0;
      else if (
        this.baiThi.tongDiemCham &&
        this.baiThi.tongDiemToiDa &&
        this.baiThi.tongDiemToiDa !== 0
      )
        return Math.floor(
          (this.baiThi.tongDiemCham / this.baiThi.tongDiemToiDa) * 100
        );
      else return NaN;
    },
    trangThaiKetQua(): any {
      //1 - Đã hoàn thành, đã có điểm và đã được báo kết quả(auto or manual)
      //2 - Đã hoàn thành, đã có điểm và chưa được báo kết quả(manual)
      //3 - Đã hoàn thành, chưa có điểm(manual)
      //4 - Chưa hoàn thành
      if (this.baiThi) {
        if (!this.baiThi.daNopBai) return 4;
        else {
          if (this.baiThi.daChamDiem) {
            if (this.baiThi.daBaoKetQua) return 1;
            else return 2;
          } else return 3;
        }
      }
      return -1;
    },
  },
  methods: {
    checkNULLorUndefined(item: any) {
      if (item !== null || item !== undefined) return true;
      else return false;
    },
    checkKetQua(deThiId: any) {
      this.loading = true;
      DeThiApi.checkKetQua(deThiId)
        .then((res) => {
          this.baiThi = res;
          if (this.trangThaiKetQua === 1) {
            this.getKetQuaBaiThi(deThiId);
          }
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getKetQuaBaiThi(deThiId: any) {
      this.loading = true;
      DeThiApi.getKetQuaDeThi(deThiId)
        .then((res) => {
          this.baiThi = res;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
  },
});
</script>
<style>
.ket-qua--title {
  color: #292929;
  font-size: 25px;
}
.ket-qua--content {
  font-size: 20px;
  color: #576871;
}
</style>
