<template>
  <v-container class="pa-0 mt-sm-3 page-test-online">
    <v-card
      v-if="!landing"
      class="q-card-shadow rounded-lg card-min-height mx-auto"
      width="1100"
    >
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
            </v-stepper-header>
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
                          deThi.hienThiSoThuTu && chiTietDeThi.hienThiSoThuTu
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
                            deThi.hienThiSoThuTu && chiTietDeThi.hienThiSoThuTu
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
                            <span class="cau-hoi--thutu"
                              >{{ language.cau }}
                              {{ deThi.hienThiSoThuTu ? chiTietDeThi.thuTu : ""
                              }}{{
                                chiTietDeThi.diemToiDa
                                  ? `(${chiTietDeThi.diemToiDa}đ)`
                                  : ""
                              }}:</span
                            >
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
                      <v-row class="px-md-3 mb-3">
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
                                    hide-details
                                    :placeholder="language.cau1"
                                    class="mt-0 pt-0"
                                    :value="getCauTraLoi(chiTietDeThi.cauHoiId)"
                                    readonly
                                  ></v-textarea>
                                </div>
                              </v-col>
                            </v-row>
                            <v-row
                              v-if="chiTietDeThi.cauHoi.dangCauHoiId === 2"
                            >
                              <v-col class="pt-0 pl-md-1">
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
                                  readonly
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
                                  :value="getCauTraLoi(chiTietDeThi.cauHoiId)"
                                  item-text="tenDapAn"
                                  item-value="giaTri"
                                  single-line
                                  class="mt-0"
                                  solo
                                  flat
                                  readonly
                                  hide-details
                                ></v-select>
                              </v-col>
                            </v-row>
                            <v-row
                              v-if="chiTietDeThi.cauHoi.dangCauHoiId === 4"
                            >
                              <v-col cols="12" class="pt-0">
                                <v-select
                                  :items="chiTietDeThi.cauHoi.dapAnCauHoi"
                                  :value="getCauTraLoi(chiTietDeThi.cauHoiId)"
                                  item-text="tenDapAn"
                                  item-value="giaTri"
                                  multiple
                                  solo
                                  flat
                                  class="mt-0"
                                  readonly
                                  hide-details
                                ></v-select>
                              </v-col>
                            </v-row>
                            <v-radio-group
                              v-if="chiTietDeThi.cauHoi.dangCauHoiId === 5"
                              :value="getCauTraLoi(chiTietDeThi.cauHoiId)"
                              readonly
                              :row="
                                chiTietDeThi.cauHoi.dapAnCauHoi &&
                                chiTietDeThi.cauHoi.dapAnCauHoi.length <= 3
                              "
                              style="margin-top: 0px !important"
                              hide-details
                              class="mb-3 px-2 px-md-0"
                            >
                              <v-radio
                                v-for="dapAn in chiTietDeThi.cauHoi.dapAnCauHoi"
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
                                    chiTietDeThi.cauHoi.dapAnCauHoi[0].tenDapAn
                                  }}</span>
                                </v-col>
                                <v-col class="text-right py-0">
                                  <span class="dap-an--ten">{{
                                    chiTietDeThi.cauHoi.dapAnCauHoi[
                                      chiTietDeThi.cauHoi.dapAnCauHoi.length - 1
                                    ].tenDapAn
                                  }}</span>
                                </v-col>
                              </v-row>
                              <v-row>
                                <v-col class="pt-0 px-0">
                                  <v-slider
                                    class="mx-4"
                                    hide-details
                                    :value="getCauTraLoi(chiTietDeThi.cauHoiId)"
                                    track-color="grey"
                                    always-dirty
                                    :thumb-size="20"
                                    thumb-label="always"
                                    ticks="always"
                                    tick-size="8"
                                    :min="
                                      chiTietDeThi.cauHoi.dapAnCauHoi[0].giaTri
                                    "
                                    :max="
                                      chiTietDeThi.cauHoi.dapAnCauHoi[
                                        chiTietDeThi.cauHoi.dapAnCauHoi.length -
                                          1
                                      ].giaTri
                                    "
                                    readonly
                                  ></v-slider>
                                </v-col>
                              </v-row>
                            </div>
                          </div>
                        </v-col>
                      </v-row>
                      <v-row class="px-md-3 mb-3">
                        <v-col cols="12" lg="2" class="pa-0 pr-md-0">
                          <div class="box-info mb-2">
                            <span class="cau-hoi--thutu">{{
                              language.dapAn1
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
                                    hide-details
                                    :placeholder="language.cau1"
                                    class="mt-0 pt-0"
                                    :value="
                                      getCauTraLoiDung(chiTietDeThi.cauHoiId)
                                    "
                                    readonly
                                  ></v-textarea>
                                </div>
                              </v-col>
                            </v-row>
                            <v-row
                              v-if="chiTietDeThi.cauHoi.dangCauHoiId === 2"
                            >
                              <v-col class="pt-0 pl-md-1">
                                <v-checkbox
                                  class="mx-2 mt-0 mb-2"
                                  hide-details
                                  v-for="dapAn in chiTietDeThi.cauHoi
                                    .dapAnCauHoi"
                                  :key="dapAn.id"
                                  :input-value="
                                    getCauTraLoiDung(chiTietDeThi.cauHoiId)
                                  "
                                  :label="dapAn.tenDapAn"
                                  :value="dapAn.giaTri"
                                  multiple
                                  color="blue lighten-1"
                                  readonly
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
                                    getCauTraLoiDung(chiTietDeThi.cauHoiId)
                                  "
                                  item-text="tenDapAn"
                                  item-value="giaTri"
                                  single-line
                                  class="mt-0"
                                  solo
                                  flat
                                  readonly
                                  hide-details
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
                                    getCauTraLoiDung(chiTietDeThi.cauHoiId)
                                  "
                                  item-text="tenDapAn"
                                  item-value="giaTri"
                                  multiple
                                  solo
                                  flat
                                  class="mt-0"
                                  readonly
                                  hide-details
                                ></v-select>
                              </v-col>
                            </v-row>
                            <v-radio-group
                              v-if="chiTietDeThi.cauHoi.dangCauHoiId === 5"
                              :value="getCauTraLoiDung(chiTietDeThi.cauHoiId)"
                              readonly
                              :row="
                                chiTietDeThi.cauHoi.dapAnCauHoi &&
                                chiTietDeThi.cauHoi.dapAnCauHoi.length <= 3
                              "
                              style="margin-top: 0px !important"
                              hide-details
                              class="mb-3 px-2 px-md-0"
                            >
                              <v-radio
                                v-for="dapAn in chiTietDeThi.cauHoi.dapAnCauHoi"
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
                                    chiTietDeThi.cauHoi.dapAnCauHoi[0].tenDapAn
                                  }}</span>
                                </v-col>
                                <v-col class="text-right py-0">
                                  <span class="dap-an--ten">{{
                                    chiTietDeThi.cauHoi.dapAnCauHoi[
                                      chiTietDeThi.cauHoi.dapAnCauHoi.length - 1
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
                                      getCauTraLoiDung(chiTietDeThi.cauHoiId)
                                    "
                                    track-color="grey"
                                    always-dirty
                                    :thumb-size="20"
                                    thumb-label="always"
                                    ticks="always"
                                    tick-size="8"
                                    :min="
                                      chiTietDeThi.cauHoi.dapAnCauHoi[0].giaTri
                                    "
                                    :max="
                                      chiTietDeThi.cauHoi.dapAnCauHoi[
                                        chiTietDeThi.cauHoi.dapAnCauHoi.length -
                                          1
                                      ].giaTri
                                    "
                                    readonly
                                  ></v-slider>
                                </v-col>
                              </v-row>
                            </div>
                          </div>
                        </v-col>
                      </v-row>
                      <v-row class="px-md-3 mb-3">
                        <v-col cols="12" lg="2" class="pa-0 pr-md-0">
                          <div class="box-info mb-2">
                            <span class="cau-hoi--thutu">{{
                              language.diem
                            }}</span>
                          </div>
                        </v-col>
                        <v-col cols="12" lg="10" class="pa-0 pl-md-0">
                          <template
                            v-if="
                              baiThi &&
                              baiThi.chiTietBaiThi &&
                              baiThi.chiTietBaiThi.length !== 0
                            "
                          >
                            <template
                              v-for="(
                                chiTietBaiThi, iCTBT
                              ) in baiThi.chiTietBaiThi"
                            >
                              <div
                                class="d-flex align-center mb-1"
                                :key="iCTBT"
                                v-if="
                                  chiTietBaiThi.cauHoiId ===
                                  chiTietDeThi.cauHoiId
                                "
                              >
                                <v-text-field
                                  v-if="onClickChangeScore"
                                  solo
                                  flat
                                  v-model.number="chiTietBaiThi.diemCham"
                                  hide-details
                                  autofocus
                                  class="ma-0"
                                  :style="`max-width: ${
                                    $vuetify.breakpoint.xsOnly ? '20' : '12'
                                  }%`"
                                ></v-text-field>
                                <span
                                  v-else
                                  class="ml-2"
                                  style="font-size: 17.2px; color: #0e141e"
                                  >{{ chiTietBaiThi.diemCham }}</span
                                >
                                <span
                                  class="ml-2"
                                  style="font-size: 17.2px; color: #0e141e"
                                  >/ {{ chiTietDeThi.diemToiDa }}</span
                                >
                                <v-btn
                                  v-if="!onClickChangeScore"
                                  small
                                  icon
                                  @click="onClickChangeScore = true"
                                  color="blue lighten-2"
                                >
                                  <v-icon small>edit</v-icon>
                                </v-btn>
                                <v-btn
                                  v-else
                                  :loading="loading"
                                  small
                                  color="blue lighten-2"
                                  dark
                                  class="elevation-0 ml-2"
                                  @click="updateDiemCham(chiTietBaiThi)"
                                  >{{ language.luu }}</v-btn
                                >
                              </div>
                            </template>
                          </template>
                        </v-col>
                      </v-row>
                    </template>
                  </v-card-text>
                  <v-card-actions class="pa-md-5 pt-md-2">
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
          <div
            class="box-content-right mx-auto mx-md-0"
            :style="`display: grid;place-items: center;width: ${
              $vuetify.breakpoint.smAndDown ? '95%' : '240px'
            };`"
          >
            <div class="mt-md-9 mx-1 text-center">
              <v-avatar class="avaBinhLuan mb-3" size="120">
                <v-img
                  :src="
                    baiThi && baiThi.linkAnhCaNhan
                      ? HOST +
                        '/api/fileupload/download/' +
                        baiThi.linkAnhCaNhan
                      : '/static/img/default-avatar.png'
                  "
                />
              </v-avatar>
              <p class="box-info-hocvien__ten mb-4">
                {{ baiThi ? baiThi.hoTen : "Lotusian" }}
              </p>
            </div>
            <div class="black--text" style="width: 100%">
              <p class="d-flex mb-2">
                {{ language.diem }}
                <v-spacer></v-spacer>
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
              <p class="d-flex mb-2">
                {{ language.thoiGianLamBai }}
                <v-spacer></v-spacer>
                {{ thoiGianLamBai }}
              </p>
              <p class="d-flex mb-2" v-if="baiThi && baiThi.ngayCham">
                {{ language.ngayCham }}
                <v-spacer></v-spacer>
                {{ formatDate }}
              </p>
              <p class="d-flex mb-2">
                {{ language.trangThai }}
                <v-spacer></v-spacer>
                {{ getTrangThaiKetQua }}
                <v-tooltip top v-if="trangThaiKetQua === 2">
                  <template v-slot:activator="{ on, attrs }">
                    <v-btn
                      icon
                      small
                      color="blue lighten-1"
                      class="ml-1 mt-n1"
                      v-bind="attrs"
                      v-on="on"
                      @click="baoDiem"
                      :loading="loading"
                    >
                      <v-icon size="24">mdi-account-arrow-right</v-icon>
                    </v-btn>
                  </template>
                  <span>{{ language.baoNgay }}</span>
                </v-tooltip>
              </p>
            </div>
            <div class="box-list-cau-hoi text-center">
              <p class="inner-box-content-right ma-1">
                {{ language.danhSachCauHoi }}
              </p>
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
              <!-- <v-btn
                class="ma-1 pa-0"
                v-for="(ans,idx) in 30"
                :key="idx"
                height="38"
                elevation="0"
                color="blue lighten-5"
                @click="selectedIndex=idx+1"
              >{{idx+1}}</v-btn>-->
            </div>
          </div>
        </v-col>
      </v-row>
    </v-card>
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
import { BaiThiDTO } from "@/models/TestOnline/BaiThiDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.chamDiemManual,
      selectedIndex: null as any,
      loading: false,
      landing: false,
      deThiId: undefined as any,
      deThi: {} as DeThiDTO,
      baiThi: {} as BaiThiDTO,
      cauTraLoi: [] as any[],
      diemCham: undefined as any,
      HOST: process.env.VUE_APP_ROOT_API,
      onClickChangeScore: false,
    };
  },
  created() {
    this.deThiId = this.$route.params.deThiId;
    this.getDeThi(this.deThiId, this.$route.params.account);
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
    getTrangThaiKetQua(): any {
      switch (this.trangThaiKetQua) {
        case 1:
          return this.language.daBaoDiem;
        case 2:
          return this.language.chuaBaoDiem;
        case 3:
          return this.language.chuaChamDiem;
        case 4:
          return this.language.chuaHoanThanh;
        default:
          return this.language.khongXacDinh;
      }
    },
    timeOver(): any {
      return this.deThi.trangThaiDeThi === TrangThaiDeThi.LAM_XONG;
    },
    formatDate(): any {
      if (this.baiThi.ngayCham)
        return this.$moment(this.baiThi.ngayCham).format("DD [thg] MM, YYYY");
      else return this.language.khongXacDinh;
    },
  },
  watch: {
    "$route.params.account": function (newVal) {
      this.cauTraLoi = [] as any[];
      this.getDeThi(this.deThiId, newVal);
    },
  },
  methods: {
    checkNULLorUndefined(item: any) {
      if (item !== null || item !== undefined) return true;
      else return false;
    },
    getDeThi(deThiId: number, account: string) {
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
                dapAnDung: JSON.parse(res.chiTietDeThi[i].cauHoi.giaTriDapAn),
              });
            } else {
              this.cauTraLoi.push({
                cauHoiId: res.chiTietDeThi[i].cauHoiId,
                cauTraLoi: null,
                dapAnDung: res.chiTietDeThi[i].cauHoi.giaTriDapAn,
              });
            }
          }
          this.deThi = res;
          this.selectedIndex = 1;
          this.getKetQuaDeThiHocVien(deThiId, account);
        })
        .catch((err) => {
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getKetQuaDeThiHocVien(deThiId: number, account: string) {
      DeThiApi.getKetQuaDeThiHocVien(deThiId, account)
        .then((res) => {
          if (res) {
            this.baiThi = res;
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
    getCauTraLoi(cauHoiId: number) {
      for (let i = 0; i < this.cauTraLoi.length; i++) {
        if (this.cauTraLoi[i].cauHoiId === cauHoiId) {
          // console.log(this.cauTraLoi[i].cauHoiId + ' '+this.cauTraLoi[i].cauTraLoi);
          return this.cauTraLoi[i].cauTraLoi;
        }
      }
    },
    getCauTraLoiDung(cauHoiId: number) {
      for (let i = 0; i < this.cauTraLoi.length; i++) {
        if (this.cauTraLoi[i].cauHoiId === cauHoiId) {
          return this.cauTraLoi[i].dapAnDung;
        }
      }
    },
    checkCauTraLoi(cauTraLoi: any): any {
      if (!cauTraLoi) return true;
      else if (Array.isArray(cauTraLoi) && cauTraLoi.length === 0) return true;
      return false;
    },
    updateDiemCham(chiTietBaiThi: ChiTietBaiThiDTO) {
      this.loading = true;
      DeThiApi.updateDiemCham(chiTietBaiThi.id, chiTietBaiThi)
        .then((res) => {
          this.loading = false;
          this.onClickChangeScore = false;
          this.getKetQuaDeThiHocVien(this.deThiId, this.$route.params.account);
          this.$snotify.success(this.language.thatBai3);
        })
        .catch((err) => {
          this.loading = false;
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai4);
          }
        });
    },
    baoDiem() {
      this.loading = true;
      DeThiApi.baoDiemManual(this.baiThi)
        .then((res) => {
          this.loading = false;
          this.getKetQuaDeThiHocVien(this.deThiId, this.$route.params.account);
          this.$snotify.success(this.language.thatBai5);
        })
        .catch((err) => {
          this.loading = false;
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai6);
          }
        });
    },
  },
});
</script>
