<template>
  <v-container class="pa-0 mt-sm-3 page-test-online">
    <template v-if="!landing">
      <v-card
        class="q-card-shadow rounded-lg card-min-height mx-auto"
        width="1100"
      >
        <v-card
          v-if="isNotExist"
          flat
          class="px-md-12 mx-auto py-md-8"
          width="750"
        >
          <v-card-title class="mb-2" style="font-size: 48px; color: #292929"
            >OOPS!</v-card-title
          >
          <v-card-text class="de-thi--content" style="color: #292929">{{
            language.koTonTai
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
          class="px-md-12 mx-auto py-md-8"
          width="750"
        >
          <v-card-title class="mb-2" style="font-size: 48px; color: #292929">{{
            language.thongBao
          }}</v-card-title>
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
        <template v-else>
          <v-row v-if="deThi && deThi.chiTietDeThi" class="px-3">
            <v-col cols="12" md="8">
              <v-stepper v-model="selectedIndex" class="box-shadow--none">
                <v-stepper-header class="d-none elevation-0">
                  <v-slide-group center-active mandatory show-arrows>
                    <v-slide-item
                      v-for="s in deThi.chiTietDeThi.length"
                      :key="s"
                      v-slot:default="{ toggle }"
                    >
                      <v-stepper-step
                        class="px-3 pl-md-6 pr-md-4 py-2"
                        color="blue lighten-1"
                        :key="s"
                        :step="s"
                        editable
                        edit-icon="mdi-checkbox-marked-circle-outline"
                        :complete="selectedIndex > s"
                        @click="toggle"
                      />
                    </v-slide-item>
                  </v-slide-group>
                  <!-- <template v-for="s in deThi.chiTietDeThi.length">
                <v-stepper-step
                  color="blue lighten-1"
                  :key="s"
                  :step="s"
                  :complete="selectedIndex > s"
                />
              </template>-->
                </v-stepper-header>
                <!-- <v-divider class="mx-md-6" style="background: #0e141e;"></v-divider> -->
                <v-stepper-items>
                  <v-stepper-content
                    class="py-0 px-0 px-md-3 pt-md-3"
                    v-for="(chiTietDeThi, index) in deThi.chiTietDeThi"
                    :key="index"
                    :step="index + 1"
                  >
                    <v-card flat>
                      <v-card-text class="pb-0">
                        <div v-if="chiTietDeThi.cauHoi.dangCauHoiId === 7">
                          <p class="title">
                            {{
                              deThi.hienThiSoThuTu
                                ? chiTietDeThi.thuTu + ". "
                                : ""
                            }}
                            <span v-html="chiTietDeThi.cauHoi.tenCauHoi"></span>
                          </p>
                        </div>
                        <div v-else-if="chiTietDeThi.cauHoi.dangCauHoiId === 8">
                          <p>
                            <i
                              >{{
                                deThi.hienThiSoThuTu
                                  ? chiTietDeThi.thuTu + ". "
                                  : ""
                              }}{{ chiTietDeThi.cauHoi.tenCauHoi }}</i
                            >
                          </p>
                        </div>
                        <template v-else>
                          <v-row class="px-md-3 mb-3">
                            <v-col cols="12" lg="2" class="pa-0 pr-md-0">
                              <div class="box-info">
                                <span class="cau-hoi--thutu">
                                  {{ language.cau }}
                                  {{
                                    deThi.hienThiSoThuTu
                                      ? chiTietDeThi.thuTu
                                      : ""
                                  }}{{
                                    chiTietDeThi.diemToiDa
                                      ? `(${chiTietDeThi.diemToiDa}đ)`
                                      : ""
                                  }}:
                                  <!-- <span
                                v-if="chiTietDeThi.batBuocTraLoi"
                                class="red--text"
                              >*</span>:-->
                                </span>
                              </div>
                            </v-col>
                            <v-col cols="12" lg="10" class="pa-0 pl-md-0">
                              <div class="pt-1 cau-hoi--ten">
                                <raw-extension
                                  :content="chiTietDeThi.cauHoi.tenCauHoi"
                                ></raw-extension>
                              </div>
                            </v-col>
                          </v-row>
                          <v-row class="px-md-3">
                            <v-col cols="12" lg="2" class="pa-0 pr-md-0">
                              <div class="box-info mb-2">
                                <span class="cau-hoi--thutu">{{
                                  language.dapAn
                                }}</span>
                              </div>
                            </v-col>
                            <v-col cols="12" lg="10" class="pa-0 pl-md-0">
                              <div>
                                <v-row
                                  v-if="chiTietDeThi.cauHoi.dangCauHoiId === 1"
                                >
                                  <v-col cols="12" class="py-0">
                                    <div class="box-noidung">
                                      <v-textarea
                                        single-line
                                        rows="1"
                                        auto-grow
                                        solo
                                        flat
                                        :placeholder="language.cauTraLoiCuaBan"
                                        class="mt-0 pt-0"
                                        :value="
                                          getCauTraLoi(chiTietDeThi.cauHoiId)
                                        "
                                        @change="
                                          cauTraLoiChanged(chiTietDeThi, $event)
                                        "
                                        :readonly="timeOver"
                                      ></v-textarea>
                                    </div>
                                  </v-col>
                                </v-row>
                                <v-row
                                  v-if="chiTietDeThi.cauHoi.dangCauHoiId === 2"
                                >
                                  <v-col class="pt-0 mb-2 pl-md-1">
                                    <v-checkbox
                                      class="mx-2 mt-0 mb-2"
                                      hide-details
                                      v-for="dapAn in chiTietDeThi.cauHoi
                                        .dapAnCauHoi"
                                      :key="dapAn.id"
                                      :input-value="
                                        getCauTraLoi(chiTietDeThi.cauHoiId)
                                      "
                                      :label="dapAn.tenDapAn"
                                      :value="dapAn.giaTri"
                                      multiple
                                      color="blue lighten-1"
                                      @change="
                                        cauTraLoiChanged(
                                          chiTietDeThi,
                                          dapAn.giaTri
                                        )
                                      "
                                      :readonly="timeOver"
                                    >
                                      <template v-slot:label>
                                        <span class="dap-an--ten">{{
                                          dapAn.tenDapAn
                                        }}</span>
                                      </template>
                                    </v-checkbox>
                                  </v-col>
                                </v-row>
                                <v-row
                                  v-if="chiTietDeThi.cauHoi.dangCauHoiId === 3"
                                >
                                  <v-col cols="12" class="pt-0">
                                    <v-select
                                      :items="chiTietDeThi.cauHoi.dapAnCauHoi"
                                      :value="
                                        getCauTraLoi(chiTietDeThi.cauHoiId)
                                      "
                                      item-text="tenDapAn"
                                      item-value="giaTri"
                                      single-line
                                      class="mt-0"
                                      solo
                                      flat
                                      @input="
                                        cauTraLoiChanged(chiTietDeThi, $event)
                                      "
                                      :readonly="timeOver"
                                    ></v-select>
                                  </v-col>
                                </v-row>
                                <v-row
                                  v-if="chiTietDeThi.cauHoi.dangCauHoiId === 4"
                                >
                                  <v-col cols="12" class="pt-0">
                                    <v-select
                                      :items="chiTietDeThi.cauHoi.dapAnCauHoi"
                                      :value="
                                        getCauTraLoi(chiTietDeThi.cauHoiId)
                                      "
                                      item-text="tenDapAn"
                                      item-value="giaTri"
                                      multiple
                                      solo
                                      flat
                                      @input="
                                        cauTraLoiChanged(chiTietDeThi, $event)
                                      "
                                      class="mt-0"
                                      :readonly="timeOver"
                                    ></v-select>
                                  </v-col>
                                </v-row>
                                <v-radio-group
                                  v-if="chiTietDeThi.cauHoi.dangCauHoiId === 5"
                                  :value="getCauTraLoi(chiTietDeThi.cauHoiId)"
                                  @change="
                                    cauTraLoiChanged(chiTietDeThi, $event)
                                  "
                                  :readonly="timeOver"
                                  :row="
                                    chiTietDeThi.cauHoi.dapAnCauHoi &&
                                    chiTietDeThi.cauHoi.dapAnCauHoi.length <= 3
                                  "
                                  style="margin-top: 0px !important"
                                  hide-details
                                  class="mb-3 px-2 px-md-0"
                                >
                                  <v-radio
                                    v-for="dapAn in chiTietDeThi.cauHoi
                                      .dapAnCauHoi"
                                    :key="dapAn.id"
                                    :value="dapAn.giaTri"
                                    class="mb-3"
                                  >
                                    <template v-slot:label>
                                      <span class="dap-an--ten">{{
                                        dapAn.tenDapAn
                                      }}</span>
                                    </template>
                                  </v-radio>
                                </v-radio-group>
                                <div
                                  v-if="
                                    chiTietDeThi.cauHoi.dangCauHoiId === 6 &&
                                    chiTietDeThi.cauHoi.dapAnCauHoi &&
                                    chiTietDeThi.cauHoi.dapAnCauHoi.length > 0
                                  "
                                >
                                  <v-row justify="space-between">
                                    <v-col class="text-left py-0">
                                      <span class="dap-an--ten">{{
                                        chiTietDeThi.cauHoi.dapAnCauHoi[0]
                                          .tenDapAn
                                      }}</span>
                                    </v-col>
                                    <v-col class="text-right py-0">
                                      <span class="dap-an--ten">{{
                                        chiTietDeThi.cauHoi.dapAnCauHoi[
                                          chiTietDeThi.cauHoi.dapAnCauHoi
                                            .length - 1
                                        ].tenDapAn
                                      }}</span>
                                    </v-col>
                                  </v-row>
                                  <v-row>
                                    <v-col class="pt-0 px-0">
                                      <v-slider
                                        class="mx-4"
                                        hide-details
                                        :value="
                                          getCauTraLoi(chiTietDeThi.cauHoiId)
                                        "
                                        @change="
                                          cauTraLoiChanged(chiTietDeThi, $event)
                                        "
                                        track-color="grey"
                                        always-dirty
                                        :thumb-size="20"
                                        thumb-label="always"
                                        ticks="always"
                                        tick-size="8"
                                        :min="
                                          chiTietDeThi.cauHoi.dapAnCauHoi[0]
                                            .giaTri
                                        "
                                        :max="
                                          chiTietDeThi.cauHoi.dapAnCauHoi[
                                            chiTietDeThi.cauHoi.dapAnCauHoi
                                              .length - 1
                                          ].giaTri
                                        "
                                        :readonly="timeOver"
                                      ></v-slider>
                                    </v-col>
                                  </v-row>
                                </div>
                              </div>
                            </v-col>
                          </v-row>
                        </template>
                      </v-card-text>
                      <v-card-actions v-if="!timeOver" class="pa-md-5 pt-md-2">
                        <v-btn
                          class="px-4 bg-gradient--lightblue"
                          height="40"
                          elevation="0"
                          dark
                          :loading="loading"
                          v-if="selectedIndex > 1"
                          @click="submitCauTraLoi(1, -1)"
                          >{{ language.truoc }}</v-btn
                        >
                        <v-btn
                          class="px-4 bg-gradient--lightblue"
                          height="40"
                          elevation="0"
                          dark
                          :loading="loading"
                          v-if="selectedIndex < deThi.chiTietDeThi.length"
                          @click="submitCauTraLoi(2, -1)"
                          >{{ language.tiepTheo }}</v-btn
                        >
                        <v-btn
                          class="px-4 bg-gradient--lightblue"
                          height="40"
                          elevation="0"
                          dark
                          :loading="loading"
                          v-if="selectedIndex === deThi.chiTietDeThi.length"
                          @click="showModalConfirm"
                          >{{ language.nopBai }}</v-btn
                        >
                      </v-card-actions>
                      <v-card-actions v-else class="pa-md-5 pt-md-2">
                        <v-btn
                          class="px-4 bg-gradient--lightblue"
                          height="40"
                          elevation="0"
                          dark
                          v-if="selectedIndex > 1"
                          @click="selectedIndex--"
                          >{{ language.truoc }}</v-btn
                        >
                        <v-btn
                          class="px-4 bg-gradient--lightblue"
                          height="40"
                          elevation="0"
                          dark
                          :loading="loading"
                          v-if="selectedIndex < deThi.chiTietDeThi.length"
                          @click="selectedIndex++"
                          >{{ language.tiepTheo }}</v-btn
                        >
                      </v-card-actions>
                    </v-card>
                  </v-stepper-content>
                </v-stepper-items>
              </v-stepper>
            </v-col>
            <v-col cols="12" md="3" class="pl-md-0">
              <div class="box-content-right">
                <div class="mt-md-8 mx-1">
                  <div class="inner-box-content-right">
                    {{ language.thoiGianConLai }}
                  </div>
                  <div
                    class="box-count-down d-flex justify-center justify-md-start"
                  >
                    <v-progress-circular
                      class="my-3"
                      size="85"
                      :color="getColorTime"
                      width="10"
                      :rotate="-90"
                      :value="percentTime"
                    >
                      <span
                        :class="getAnimation"
                        style="color: #0e141e !important"
                        >{{ minutes }} : {{ seconds }}</span
                      >
                    </v-progress-circular>
                  </div>
                </div>

                <div class="box-list-cau-hoi">
                  <p class="inner-box-content-right ma-1">
                    {{ language.cauDaLam }}
                  </p>
                  <template v-if="!timeOver">
                    <v-btn
                      :class="`ma-1 pa-0 ${
                        !checkCauTraLoi(ans.cauTraLoi)
                          ? 'bg-gradient--blue'
                          : 'blue lighten-3'
                      }`"
                      v-for="(ans, idx) in cauTraLoi"
                      :key="idx"
                      height="38"
                      elevation="0"
                      dark
                      @click="submitCauTraLoi(3, idx + 1)"
                    >
                      <b>{{ idx + 1 }}</b>
                    </v-btn>
                  </template>
                  <template v-else>
                    <v-btn
                      :class="`ma-1 pa-0 ${
                        !checkCauTraLoi(ans.cauTraLoi)
                          ? 'bg-gradient--blue'
                          : 'blue lighten-3'
                      }`"
                      v-for="(ans, idx) in cauTraLoi"
                      :key="idx"
                      height="38"
                      elevation="0"
                      dark
                      @click="selectedIndex = idx + 1"
                    >
                      <b>{{ idx + 1 }}</b>
                    </v-btn>
                  </template>
                </div>
              </div>
            </v-col>
            <v-dialog
              v-model="dialogConfirmNopBai"
              :fullscreen="$vuetify.breakpoint.xsOnly"
              max-width="390"
            >
              <v-card flat>
                <v-card-title
                  class="pb-1 pt-5"
                  style="font-size: 22px; word-break: break-word"
                  >{{ language.banCoChac }}</v-card-title
                >
                <v-card-text
                  class="py-0"
                  style="font-size: 17px; color: #576871"
                >
                  {{ language.des2 }}
                  <br />{{ language.des3 }}
                </v-card-text>
                <v-card-actions class="px-6 pt-4 pb-5">
                  <v-spacer></v-spacer>
                  <v-btn
                    color="blue lighten-2"
                    outlined
                    dark
                    :loading="loading"
                    class="px-3"
                    elevation="0"
                    @click="dialogConfirmNopBai = false"
                    >{{ language.xemLai }}</v-btn
                  >
                  <v-btn
                    dark
                    :loading="loading"
                    class="px-3 bg-gradient--lightblue"
                    elevation="0"
                    @click="nopBai"
                    >{{ language.dongY }}</v-btn
                  >
                </v-card-actions>
              </v-card>
            </v-dialog>
            <v-dialog
              v-model="dialogThongBaoChoDiem"
              :fullscreen="$vuetify.breakpoint.xsOnly"
              max-width="390"
              persistent
            >
              <v-card flat>
                <v-card-title
                  class="pb-1 pt-5"
                  style="font-size: 22px; word-break: break-word"
                  >{{ language.chucMung }}</v-card-title
                >
                <v-card-text style="font-size: 17px; color: #576871">
                  {{ language.chucMung2 }}
                  <br />{{ language.chucMung3 }}
                  <router-link to="/">{{ language.day }}</router-link>
                </v-card-text>
                <!-- <v-card-actions class="px-6 pt-4 pb-5">
              <v-spacer></v-spacer>
              <v-btn
                color="blue lighten-2"
                dark
                :loading="loading"
                class="px-3"
                elevation="0"
                to="/"
              >Đồng ý</v-btn>
            </v-card-actions>-->
              </v-card>
            </v-dialog>
          </v-row></template
        >
      </v-card>
    </template>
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
import { ChiTietBaiThiDTO } from "@/models/TestOnline/ChiTietBaiThiDTO";
import { DapAnCauHoiDTO } from "@/models/TestOnline/DapAnCauHoiDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.deThi,
      scrollSettings: {
        maxScrollbarLength: 160,
      },
      landing: false,
      dialogConfirmNopBai: false,
      dialogThongBaoChoDiem: false,
      timer: null as any,
      totalTime: null as any,
      timeLeft: null as any,
      selectedIndex: null as any,
      loading: false,
      deThiId: undefined as any,
      deThi: {} as DeThiDTO,
      cauTraLoi: [] as any[],
      notFound: false,
    };
  },
  created() {
    this.deThiId = this.$route.params.deThiId;
    this.getDeThi(this.deThiId);
  },
  computed: {
    timeOver(): any {
      return (
        this.deThi.trangThaiDeThi === TrangThaiDeThi.LAM_XONG ||
        this.timeLeft === null ||
        this.timeLeft === 0
      );
    },
    minutes(): any {
      return this.padTime(Math.floor(this.timeLeft / 60));
    },
    seconds(): any {
      return this.padTime(this.timeLeft - this.minutes * 60);
    },
    percentTime(): any {
      return Math.floor((this.timeLeft / this.totalTime) * 100);
    },
    getColorTime(): any {
      if (this.percentTime < 5) return "red lighten-1";
      else if (this.percentTime < 15) return "yellow accent-4";
      else return "teal accent-3";
    },
    getAnimation(): any {
      if (this.percentTime > 0 && this.percentTime <= 5)
        return "animation-flicker";
      else return "";
    },
    notAvailableRole(): any {
      return this.deThi.trangThaiDeThi === TrangThaiDeThi.KHONG_CO_QUYEN;
    },
    isNotExist(): any {
      return (
        this.notFound ||
        this.deThi.trangThaiDeThi === TrangThaiDeThi.KHONG_TON_TAI
      );
    },
    isExpireDateAndDaLam(): any {
      return this.deThi.trangThaiDeThi === TrangThaiDeThi.DA_LAM_VA_DA_HET_HAN;
    },
    isExpireDateAndChuaLam(): any {
      return (
        this.deThi.trangThaiDeThi === TrangThaiDeThi.CHUA_LAM_VA_DA_HET_HAN
      );
    },
  },
  watch: {
    timeLeft(newVal) {
      if (this.timeLeft <= 0) {
        this.stopTimer();
        if (this.deThi.trangThaiDeThi === TrangThaiDeThi.DANG_LAM)
          this.nopBai();
      }
    },
  },
  methods: {
    startTimer() {
      this.timer = setInterval(() => this.timeLeft--, 1000);
    },
    stopTimer() {
      clearInterval(this.timer);
      this.timer = null;
    },
    countDown() {
      this.timeLeft--;
    },
    padTime(time: any) {
      return (time < 10 ? "0" : "") + time;
    },
    getDeThi(deThiId: number) {
      this.landing = true;
      DeThiApi.getDeThiById(deThiId)
        .then((res) => {
          for (let i = 0; i < res.chiTietDeThi.length; i++) {
            if (
              res.chiTietDeThi[i].cauHoi.dangCauHoiId == 2 ||
              res.chiTietDeThi[i].cauHoi.dangCauHoiId == 4
            ) {
              this.cauTraLoi.push({
                cauHoiId: res.chiTietDeThi[i].cauHoiId,
                cauTraLoi: [] as any[],
              });
            } else {
              this.cauTraLoi.push({
                cauHoiId: res.chiTietDeThi[i].cauHoiId,
                cauTraLoi: null,
              });
            }
          }
          this.deThi = res;
          this.selectedIndex = 1;
          this.notFound = false;
          if (!this.notAvailableRole && !this.isNotExist) {
            this.totalTime = res.thoiGianLamBai * 60;
            if (this.deThi.trangThaiDeThi !== TrangThaiDeThi.LAM_XONG) {
              this.getThoiGianConLai(res.id);
            }
            this.getKetQuaDeThi(deThiId);
          } else this.landing = false;
        })
        .catch((err) => {
          this.landing = false;
          this.notFound = true;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getKetQuaDeThi(deThiId: number) {
      DeThiApi.getKetQuaDeThi(deThiId)
        .then((res) => {
          if (res) {
            for (let i = 0; i < res.chiTietBaiThi.length; i++) {
              for (let j = 0; j < this.cauTraLoi.length; j++) {
                if (
                  this.cauTraLoi[j].cauHoiId === res.chiTietBaiThi[i].cauHoiId
                ) {
                  //console.log(res.chiTietBaiThi[i].cauTraLoi);
                  let val = "";
                  try {
                    val = JSON.parse(res.chiTietBaiThi[i].cauTraLoi);
                  } catch (e) {
                    val = res.chiTietBaiThi[i].cauTraLoi;
                  }

                  if (Array.isArray(val)) {
                    this.cauTraLoi[j].cauTraLoi = val;
                  } else {
                    this.cauTraLoi[j].cauTraLoi =
                      res.chiTietBaiThi[i].cauTraLoi;
                  }
                  break;
                }
              }
            }
          }
          this.landing = false;
        })
        .catch((err) => {
          this.landing = false;
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai2);
          }
        });
    },
    cauTraLoiChanged(chiTietDeThi: any, val: any) {
      for (let i = 0; i < this.cauTraLoi.length; i++) {
        // debugger;
        if (this.cauTraLoi[i].cauHoiId === chiTietDeThi.cauHoiId) {
          if (chiTietDeThi.cauHoi.dangCauHoiId === 2) {
            if (
              this.cauTraLoi[i].cauTraLoi &&
              this.cauTraLoi[i].cauTraLoi.indexOf(val) !== -1
            ) {
              let idx = this.cauTraLoi[i].cauTraLoi.indexOf(val);
              this.cauTraLoi[i].cauTraLoi.splice(idx, 1);
            } else if (
              this.cauTraLoi[i].cauTraLoi &&
              this.cauTraLoi[i].cauTraLoi.indexOf(val) === -1
            ) {
              if (this.cauTraLoi[i].cauTraLoi.length === 0) {
                this.cauTraLoi[i].cauTraLoi.push(val);
              } else {
                let currSelectedDapAn = chiTietDeThi.cauHoi.dapAnCauHoi.find(
                  (x: any) => x.giaTri === val
                ) as DapAnCauHoiDTO;
                for (let j = 0; j < this.cauTraLoi[i].cauTraLoi.length; j++) {
                  // debugger;
                  let item = chiTietDeThi.cauHoi.dapAnCauHoi.find(
                    (x: any) => x.giaTri === this.cauTraLoi[i].cauTraLoi[j]
                  ) as DapAnCauHoiDTO;
                  if (currSelectedDapAn.thuTu >= item.thuTu) {
                    this.cauTraLoi[i].cauTraLoi.splice(j + 1, 0, val);
                    break;
                  } else {
                    this.cauTraLoi[i].cauTraLoi.unshift(val);
                    break;
                  }
                }
              }
            } else {
              this.cauTraLoi[i].cauTraLoi = [val];
            }
          } else if (chiTietDeThi.cauHoi.dangCauHoiId === 4) {
            // debugger;
            let lstTmp = [];
            for (let j = 0; j < val.length; j++) {
              let item = chiTietDeThi.cauHoi.dapAnCauHoi.find(
                (x: any) => x.giaTri === val[j]
              ) as DapAnCauHoiDTO;
              lstTmp.push({
                dapAn: val[j],
                thuTu: item.thuTu,
              });
            }
            lstTmp = lstTmp
              .sort((a, b) => a.thuTu - b.thuTu)
              .map((x) => x.dapAn);
            this.cauTraLoi[i].cauTraLoi = [];
            this.cauTraLoi[i].cauTraLoi.push(...lstTmp);
          } else {
            this.cauTraLoi[i].cauTraLoi = val.toString();
          }
          return;
        }
      }
      this.cauTraLoi.push({
        cauHoiId: chiTietDeThi.cauHoiId,
        cauTraLoi: val,
      });
    },
    getCauTraLoi(cauHoiId: number) {
      for (let i = 0; i < this.cauTraLoi.length; i++) {
        if (this.cauTraLoi[i].cauHoiId === cauHoiId) {
          // console.log(this.cauTraLoi[i].cauHoiId + ' '+this.cauTraLoi[i].cauTraLoi);
          return this.cauTraLoi[i].cauTraLoi;
        }
      }
    },
    submitCauTraLoi(typeSubmit: number, targetIndex: number) {
      this.loading = true;
      // debugger;
      let currCauTraLoiSubmit = {} as ChiTietBaiThiDTO;
      let selectedCauHoi = this.cauTraLoi[this.selectedIndex - 1] as any;
      if (Array.isArray(selectedCauHoi.cauTraLoi)) {
        this.$set(currCauTraLoiSubmit, "cauHoiId", selectedCauHoi.cauHoiId);
        this.$set(
          currCauTraLoiSubmit,
          "cauTraLoi",
          JSON.stringify(selectedCauHoi.cauTraLoi)
        );
      } else currCauTraLoiSubmit = selectedCauHoi as ChiTietBaiThiDTO;
      DeThiApi.submitCauTraLoi(this.deThiId, currCauTraLoiSubmit)
        .then((res) => {
          //1 - prev
          if (typeSubmit === 1 && this.selectedIndex > 1) {
            this.selectedIndex--;
          }
          //2 - next
          else if (
            typeSubmit === 2 &&
            this.selectedIndex < this.deThi.chiTietDeThi.length
          ) {
            this.selectedIndex++;
          }
          //3 - btn in list right
          else if (typeSubmit === 3) {
            this.selectedIndex = targetIndex;
          }

          // this.$snotify.success("Gửi thành công!");
          this.loading = false;
        })
        .catch((err) => {
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai2);
          }
          this.loading = false;
        });
    },
    nopBai() {
      this.loading = true;
      // debugger;
      let currCauTraLoiSubmit = {} as ChiTietBaiThiDTO;
      let selectedCauHoi = this.cauTraLoi[this.selectedIndex - 1] as any;
      if (Array.isArray(selectedCauHoi.cauTraLoi)) {
        this.$set(currCauTraLoiSubmit, "cauHoiId", selectedCauHoi.cauHoiId);
        this.$set(
          currCauTraLoiSubmit,
          "cauTraLoi",
          JSON.stringify(selectedCauHoi.cauTraLoi)
        );
      } else currCauTraLoiSubmit = selectedCauHoi as ChiTietBaiThiDTO;
      DeThiApi.nopBaiThi(this.deThiId, currCauTraLoiSubmit)
        .then((res) => {
          // this.$snotify.success("Nộp bài thành công!");
          this.loading = false;
          this.dialogConfirmNopBai = false;
          if (this.deThi.baoNgayKetQua) {
            this.$snotify.success(this.language.thatBai3);
            setTimeout(() => {
              window.location.href = `#/test-online/${this.deThiId}/ketqua`;
            }, 2000);
          } else {
            this.stopTimer();
            this.dialogThongBaoChoDiem = true;
          }
        })
        .catch((err) => {
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai2);
          }
          this.loading = false;
          this.dialogConfirmNopBai = false;
        });
    },
    getThoiGianConLai(deThiId: any) {
      DeThiApi.getThoiGianConLai(deThiId)
        .then((res) => {
          this.timeLeft = res;
          this.startTimer();
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    checkCauTraLoi(cauTraLoi: any): any {
      if (!cauTraLoi) return true;
      else if (Array.isArray(cauTraLoi) && cauTraLoi.length === 0) return true;
      return false;
    },
    showModalConfirm() {
      this.dialogConfirmNopBai = true;
    },
  },
});
</script>
<style>
.page-test-online {
}
.cau-hoi--ten {
  color: #292929 !important;
  font-size: 17.4px !important;
  margin-bottom: 10px;
}
.cau-hoi--ten p {
  color: #292929 !important;
  font-size: 17.4px !important;
  margin-bottom: 10px;
}
.cau-hoi--thutu {
  color: #292929;
  font-size: 17.4px;
}
.box-info {
  padding-left: 8px;
  padding-top: 4px;
  border-left: 6px solid #42a5f5;
}
.dap-an--ten {
  font-size: 17.4px;
  color: #576871;
}
.box-content-right {
  position: sticky;
  top: 100px;
}
.box-list-cau-hoi .v-btn:not(.v-btn--round).v-size--default {
  min-width: 38px;
}
.inner-box-content-right {
  font-size: 17.4px;
  color: #292929;
}
.box-count-down .v-progress-circular__overlay {
  transition: all 1s linear;
}
.animation-flicker {
  animation: flicker 1.2s infinite linear;
}
@keyframes flicker {
  0% {
    opacity: 1;
  }
  50% {
    opacity: 0.2;
  }
  100% {
    opacity: 1;
  }
}
</style>
