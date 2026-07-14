<template>
  <div ref="pdfContent">
    <template v-if="!landing">
      <v-row>
        <v-col cols="4">
          <v-card style="border-radius: 20px; padding: 20px; height: 400px">
            <VueApexCharts :options="chartOptions1" :series="seriesMain" />
          </v-card>
        </v-col>
        <v-col cols="4">
          <v-card style="border-radius: 20px; padding: 20px; height: 400px">
            <VueApexCharts
              :options="chartOptions2"
              :series="showDanhGiaQuaTrinhHoc"
            />
            <v-row>
              <v-col cols="2">
                <v-btn
                  @click="truocDanhGiaQuaTrinhHoc"
                  :disabled="indexDanhGiaQuaTrinhHoc <= 0"
                  ><v-icon>mdi-arrow-left</v-icon></v-btn
                ></v-col
              >
              <v-col
                style="
                  display: flex;
                  align-items: center;
                  justify-content: center;
                "
              >
                <span style="font-weight: 600">
                  {{
                    formatDateRange(
                      danhGiaQuaTrinhHoc.start,
                      danhGiaQuaTrinhHoc.end
                    )
                  }}</span
                ></v-col
              >
              <v-col cols="2">
                <v-btn
                  @click="nextDanhGiaQuaTrinhHoc"
                  :disabled="
                    indexDanhGiaQuaTrinhHoc >= resultDanhGiaHocVien.length - 1
                  "
                  ><v-icon>mdi-arrow-right</v-icon></v-btn
                ></v-col
              >
            </v-row>
          </v-card>
        </v-col>
        <v-col cols="4">
          <v-card
            style="
              border-radius: 20px;
              height: 400px;
              padding: 20px;
              overflow-y: scroll;
            "
          >
            <v-card-text style="padding: 5px">
              <strong>{{ language.diemTrungbinhTitle }}: </strong
              >{{ trungBinhDanhGia(danhGiaBaiTap) }}
            </v-card-text>
            <v-card-text
              style="padding: 5px"
              v-for="(item, i) in danhGiaLamBaiTapKhoaHoc"
              :key="i"
            >
              <strong>{{ item.khoaHoc.tenKhoa }}: </strong
              >{{ trungBinhDanhGia(item.tongHopDanhGiaLamBaiTap) }}
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>
      <div style="display: flex; justify-content: end">
        <v-switch
          style="font-weight: 700; display: inline-block"
          :label="language.anCacMonChuaHoc"
          v-model="hideMonChuaHoc"
          @change="hideShowMonChuaHoc"
        ></v-switch>
      </div>
      <v-row>
        <v-col
          cols="1"
          style="
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
          "
          ><v-icon style="margin-right: 10px">mdi-axis-y-arrow-lock</v-icon
          >{{ language.logic }}</v-col
        >
        <v-col
          cols="2"
          style="
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
          "
          ><v-icon style="margin-right: 10px">mdi-brain</v-icon
          >{{ language.algorithmicThinking }}</v-col
        >
        <v-col
          cols="2"
          style="
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
          "
          ><v-icon style="margin-right: 10px">mdi-gesture-tap</v-icon
          >{{ language.userInteraction }}</v-col
        >
        <v-col
          cols="3"
          style="
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
          "
          ><v-icon style="margin-right: 10px">mdi-account-alert</v-icon
          >{{ language.errorHandlingandExceptions }}</v-col
        >
        <v-col
          cols="2"
          style="
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
          "
          ><v-icon style="margin-right: 10px">mdi-poll</v-icon
          >{{ language.relativePerformance }}</v-col
        >
        <v-col
          cols="2"
          style="
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
          "
          ><v-icon style="margin-right: 10px">mdi-book-multiple</v-icon
          >{{ language.clarityandSimplicity }}</v-col
        >
      </v-row>
      <section class="timeline_area section_padding_130">
        <div class="container">
          <div class="row">
            <div class="col-12">
              <!-- Timeline Area-->
              <div
                class="apland-timeline-area"
                v-for="item in danhGiaLamBaiTapMonHocShow"
              >
                <!-- Single Timeline Content-->
                <div class="single-timeline-area">
                  <span
                    style="
                      padding: 10px 20px;
                      background-color: #aac6c5;
                      border-radius: 10px;
                    "
                  >
                    {{ item.trungBinhThanhTich }}%</span
                  >
                  <div
                    class="timeline-date wow fadeInLeft"
                    data-wow-delay="0.1s"
                    style="
                      visibility: visible;
                      animation-delay: 0.1s;
                      animation-name: fadeInLeft;
                    "
                  >
                    <p>{{ item.khoaHoc.tenKhoa }}</p>
                  </div>
                  <div class="row">
                    <div
                      class="col-12 col-md-6 col-lg-3"
                      v-for="subitem in item.danhGia"
                    >
                      <div
                        class="single-timeline-content d-flex wow fadeInLeft"
                        data-wow-delay="0.3s"
                        :style="`visibility: visible; animation-delay: 0.3s; padding: 20px; animation-name: fadeInLeft; background-color: ${
                          subitem.isHocXong ? '#E6F4F1' : '#AAC6C5'
                        };`"
                      >
                        <v-avatar size="40" class="timeline-icon">
                          <v-img
                            height="40px"
                            :src="
                              subitem.monHoc.linkIcon
                                ? HOST +
                                  '/api/fileupload/download/' +
                                  subitem.monHoc.linkIcon
                                : 'static/img/logo.png'
                            "
                          />
                        </v-avatar>
                        <div class="timeline-text" style="width: 100%">
                          <h4>
                            {{ subitem.monHoc.tenMon }} ({{
                              subitem.thanhTich
                            }}%)
                          </h4>
                          <div
                            style="
                              display: grid;
                              grid-template-columns: 1fr 1fr;
                              margin-top: 10px;
                              column-gap: 20px;
                            "
                          >
                            <div>
                              <h6
                                style="
                                  font-size: 15px;
                                  display: flex;
                                  align-items: center;
                                "
                              >
                                <v-icon style="margin-right: 10px"
                                  >mdi-axis-y-arrow-lock</v-icon
                                >: {{ subitem.tongHopDanhGiaLamBaiTap.logic }}
                              </h6>
                              <h6
                                style="
                                  font-size: 15px;
                                  display: flex;
                                  align-items: center;
                                "
                              >
                                <v-icon style="margin-right: 10px"
                                  >mdi-brain</v-icon
                                >:
                                {{ subitem.tongHopDanhGiaLamBaiTap.tuDuy }}
                              </h6>
                              <h6
                                style="
                                  font-size: 15px;
                                  display: flex;
                                  align-items: center;
                                "
                              >
                                <v-icon style="margin-right: 10px"
                                  >mdi-gesture-tap</v-icon
                                >:
                                {{
                                  subitem.tongHopDanhGiaLamBaiTap
                                    .tuongTacNguoiDung
                                }}
                              </h6>
                            </div>
                            <div>
                              <h6
                                style="
                                  font-size: 15px;
                                  display: flex;
                                  align-items: center;
                                "
                              >
                                <v-icon style="margin-right: 10px"
                                  >mdi-account-alert</v-icon
                                >:
                                {{ subitem.tongHopDanhGiaLamBaiTap.xuLyLoi }}
                              </h6>
                              <h6
                                style="
                                  font-size: 15px;
                                  display: flex;
                                  align-items: center;
                                "
                              >
                                <v-icon style="margin-right: 10px"
                                  >mdi-poll</v-icon
                                >:
                                {{ subitem.tongHopDanhGiaLamBaiTap.hieuSuat }}
                              </h6>
                              <h6
                                style="
                                  font-size: 15px;
                                  display: flex;
                                  align-items: center;
                                "
                              >
                                <v-icon style="margin-right: 10px"
                                  >mdi-book-multiple</v-icon
                                >:
                                {{ subitem.tongHopDanhGiaLamBaiTap.suRoRang }}
                              </h6>
                            </div>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </div>
</template>

<script lang="ts">
import Vue from "vue";
import VueApexCharts from "vue-apexcharts";
import DanhGiaHocVienAPI from "../../apiResources/DanhGiaHocVienAPI";
import { DanhGiaLamBaiTapDTO } from "../../models/DanhGiaLamBaiTapDTO";
import DanhGiaLamBaiTapApi from "@/apiResources/DanhGiaLamBaiTapApi";
import HocVienApi from "../../apiResources/HocVienApi";

export default Vue.extend({
  components: { VueApexCharts },
  data() {
    return {
      language: this.$store.state.language().layout.quanLy.danhGiaCuaToi,
      HOST: process.env.VUE_APP_ROOT_API,
      landing: false,
      danhGiaLamBaiTapMonHocShow: [] as any[],
      danhGiaQuaTrinhHoc: {} as any,
      danhGiaTieuChuan: {} as any,
      danhGiaBaiTap: {} as DanhGiaLamBaiTapDTO,
      danhGiaLamBaiTapKhoaHoc: [] as any[],
      seriesMain: [] as any[],
      indexDanhGiaQuaTrinhHoc: 0,
      resultDanhGiaHocVien: [] as any[],
      showDanhGiaQuaTrinhHoc: [] as any[],
      hideMonChuaHoc: true,
      tongHopDanhGiaLamBaiTapMonHoc: [] as any[],
    };
  },
  async created() {
    this.landing = true;
    var hocVien = await HocVienApi.getThongTinHocVien();
    var hocVienId = hocVien.id;
    if (typeof this.$route.params.hocVienId === "string") {
      hocVienId = Number.parseInt(this.$route.params.hocVienId);
    }
    this.resultDanhGiaHocVien =
      await DanhGiaHocVienAPI.getDanhGiaHocVienByHocVienIdForMonth(hocVienId);
    this.danhGiaQuaTrinhHoc =
      this.resultDanhGiaHocVien[this.resultDanhGiaHocVien.length - 1];
    this.danhGiaTieuChuan = await DanhGiaHocVienAPI.getDanhGiaTieuChuan();
    this.indexDanhGiaQuaTrinhHoc = this.resultDanhGiaHocVien.length - 1;
    this.formatDanhGiaQuaTrinhHoc();
    this.danhGiaBaiTap = await DanhGiaLamBaiTapApi.tongHopDanhGiaLamBaiTap(
      hocVienId
    );
    this.tongHopDanhGiaLamBaiTapMonHoc =
      await DanhGiaLamBaiTapApi.tongHopDanhGiaLamBaiTapMonHoc(hocVienId);
    this.hideShowMonChuaHoc();

    this.danhGiaLamBaiTapKhoaHoc =
      await DanhGiaLamBaiTapApi.tongHopDanhGiaLamBaiTapKhoaHoc(hocVienId);
    this.seriesMain.push(
      this.formatDanhGiaBaiTap(
        this.language.danhGiaTatCa,
        this.danhGiaBaiTap
      )[0]
    );
    this.danhGiaLamBaiTapKhoaHoc.forEach((element) => {
      this.seriesMain.push(
        this.formatDanhGiaBaiTap(
          element.khoaHoc.tenKhoa,
          element.tongHopDanhGiaLamBaiTap
        )[0]
      );
    });
    this.landing = false;
  },
  computed: {
    chartOptions1() {
      return {
        chart: {
          type: "radar",
        },
        xaxis: {
          categories: [
            // @ts-ignore
            this.language.logic,
            // @ts-ignore
            this.language.algorithmicThinking,
            // @ts-ignore
            this.language.userInteraction,
            // @ts-ignore
            this.language.errorHandlingandExceptions,
            // @ts-ignore
            this.language.relativePerformance,
            // @ts-ignore
            this.language.clarityandSimplicity,
          ],
          labels: {
            show: false,
          },
        },
        yaxis: {
          min: 0,
          max: 10,
        },
        legend: {
          position: "right",
          horizontalAlign: "center",
        },
      };
    },
    chartOptions2() {
      return {
        chart: {
          type: "area",
        },
        xaxis: {
          categories: [
            "Tập trung",
            "Chịu khó",
            "Đam mê",
            "Tự học",
            "Giờ giấc",
            "Tốc độ",
            "Mã nguồn",
            "Tư duy",
            "Hợp tác",
            "Tương tác",
            "Sư phạm",
          ],
        },
        yaxis: {
          min: 0,
          max: 10,
        },
        dataLabels: {
          enabled: false,
        },
      };
    },
  },
  methods: {
    async exportToPDF() {
      const content = this.$refs.pdfContent;

      console.log(content);
    },
    hideShowMonChuaHoc() {
      const lstKhoaHoc = [] as any[];
      this.tongHopDanhGiaLamBaiTapMonHoc.forEach((element: any) => {
        if (!lstKhoaHoc.includes(element.khoaHoc.id)) {
          lstKhoaHoc.push(element.khoaHoc.id);
        }
      });
      if (this.hideMonChuaHoc) {
        this.danhGiaLamBaiTapMonHocShow = lstKhoaHoc
          .map((c: any) => ({
            khoaHoc: this.tongHopDanhGiaLamBaiTapMonHoc.filter(
              (b: any) => b.khoaHoc.id === c
            )[0].khoaHoc,
            danhGia: this.tongHopDanhGiaLamBaiTapMonHoc
              .filter((b: any) => b.khoaHoc.id === c)
              .map((a: any) => ({
                monHoc: a.monHoc,
                tongHopDanhGiaLamBaiTap: a.tongHopDanhGiaLamBaiTap,
                isHocXong: a.isHocXong,
                thanhTich: a.thanhTich,
              }))
              .filter((a: any) => a.isHocXong),
          }))
          .map((item: any) => ({
            ...item,
            trungBinhThanhTich: this.calculateTrungBinhThanhTich(
              item.danhGia
            ).toFixed(2),
          }))
          .filter((c: any) => c.danhGia.length !== 0);
      } else {
        this.danhGiaLamBaiTapMonHocShow = lstKhoaHoc
          .map((c: any) => ({
            khoaHoc: this.tongHopDanhGiaLamBaiTapMonHoc.filter(
              (b: any) => b.khoaHoc.id === c
            )[0].khoaHoc,
            danhGia: this.tongHopDanhGiaLamBaiTapMonHoc
              .filter((b: any) => b.khoaHoc.id === c)
              .map((a: any) => ({
                monHoc: a.monHoc,
                tongHopDanhGiaLamBaiTap: a.tongHopDanhGiaLamBaiTap,
                isHocXong: a.isHocXong,
                thanhTich: a.thanhTich,
              })),
          }))
          .map((item: any) => ({
            ...item,
            trungBinhThanhTich: this.calculateTrungBinhThanhTich(
              item.danhGia
            ).toFixed(2),
          }))
          .filter((c: any) => c.danhGia.length !== 0);
      }
    },
    async formatDanhGiaQuaTrinhHoc() {
      const soDiemArray = Object.values(
        this.danhGiaQuaTrinhHoc.danhGiaHocVien
      ).map((item: any) => {
        if (typeof item === "object") {
          return item.soDiem;
        }
        return null;
      });

      const soDiemTieuChuanArray = Object.values(this.danhGiaTieuChuan);

      const result = soDiemArray.filter((item) => item !== null);

      this.showDanhGiaQuaTrinhHoc = [
        {
          name: "Tiêu chuẩn",
          data: soDiemTieuChuanArray.filter((item) => item !== null),
        },
        {
          name: "Đánh giá trình học",
          data: result.length == 0 ? [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0] : result,
        },
      ];
    },
    async nextDanhGiaQuaTrinhHoc() {
      this.indexDanhGiaQuaTrinhHoc++;
      this.danhGiaQuaTrinhHoc =
        this.resultDanhGiaHocVien[this.indexDanhGiaQuaTrinhHoc];
      await this.formatDanhGiaQuaTrinhHoc();
    },
    async truocDanhGiaQuaTrinhHoc() {
      this.indexDanhGiaQuaTrinhHoc--;
      this.danhGiaQuaTrinhHoc =
        this.resultDanhGiaHocVien[this.indexDanhGiaQuaTrinhHoc];
      await this.formatDanhGiaQuaTrinhHoc();
    },
    trungBinhDanhGia(danhGia: any) {
      const diemArray: number[] = Object.values(danhGia);
      const tongDiem: number = diemArray.reduce(
        (accumulator, currentValue) => accumulator + currentValue,
        0
      );
      const trungBinhDiem: number = tongDiem / diemArray.length;
      return trungBinhDiem.toFixed(2);
    },
    calculateTrungBinhThanhTich(danhGiaArray: any[]) {
      if (danhGiaArray.length === 0) {
        return 0;
      }

      const tongThanhTich = danhGiaArray.reduce(
        (accumulator: number, currentValue: any) =>
          accumulator + currentValue.thanhTich,
        0
      );
      const trungBinh = tongThanhTich / (danhGiaArray.length * 100);
      return trungBinh;
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    formatDateRange(startTime: Date, endTime: Date) {
      return `${this.$moment(startTime).format("DD/MM/YYYY")} - ${this.$moment(
        endTime
      ).format("DD/MM/YYYY")}`;
    },
    formatDanhGiaBaiTap(name: any, data: any) {
      const values = Object.values(data);

      const seriesData = [{ name: name, data: values }];

      return seriesData;
    },
  },
});
</script>
<style scoped>
.timeline_area {
  position: relative;
  z-index: 1;
}
.single-timeline-area {
  position: relative;
  z-index: 1;
  padding-left: 180px;
}
@media only screen and (max-width: 575px) {
  .single-timeline-area {
    padding-left: 100px;
  }
}
.single-timeline-area .timeline-date {
  position: absolute;
  width: 180px;
  height: 100%;
  top: 0;
  left: 0;
  z-index: 1;
  display: -webkit-box;
  display: -ms-flexbox;
  display: flex;
  -webkit-box-align: center;
  -ms-flex-align: center;
  -ms-grid-row-align: center;
  align-items: center;
  -webkit-box-pack: end;
  -ms-flex-pack: end;
  justify-content: flex-end;
  padding-right: 60px;
}
@media only screen and (max-width: 575px) {
  .single-timeline-area .timeline-date {
    width: 100px;
  }
}
.single-timeline-area .timeline-date::after {
  position: absolute;
  width: 3px;
  height: 100%;
  content: "";
  background-color: #aac6c5;
  top: 0;
  right: 30px;
  z-index: 1;
}
.single-timeline-area .timeline-date::before {
  position: absolute;
  width: 20px;
  height: 20px;
  border-radius: 50%;
  background-color: #aac6c5;
  content: "";
  top: 50%;
  right: 22px;
  z-index: 5;
  margin-top: -5.5px;
  border: 2px solid black;
}
.single-timeline-area .timeline-date p {
  margin-bottom: 0;
  color: #020710;
  font-size: 13px;
  text-transform: uppercase;
  font-weight: 600;
}
.single-timeline-area .single-timeline-content {
  position: relative;
  z-index: 1;
  padding: 30px 30px 25px;
  border-radius: 6px;
  margin-bottom: 15px;
  margin-top: 15px;
  -webkit-box-shadow: 0 0.25rem 1rem 0 rgba(47, 91, 234, 0.125);
  box-shadow: 0 0.25rem 1rem 0 rgba(47, 91, 234, 0.125);
  border: 1px solid #ebebeb;
}
@media only screen and (max-width: 575px) {
  .single-timeline-area .single-timeline-content {
    padding: 20px;
  }
}
.single-timeline-area .single-timeline-content .timeline-icon {
  -webkit-transition-duration: 500ms;
  transition-duration: 500ms;
  width: 30px;
  height: 30px;
  background-color: #f1c40f;
  -webkit-box-flex: 0;
  -ms-flex: 0 0 30px;
  flex: 0 0 30px;
  text-align: center;
  max-width: 30px;
  border-radius: 50%;
  margin-right: 15px;
}
.single-timeline-area .single-timeline-content .timeline-icon i {
  color: #ffffff;
  line-height: 30px;
}
.single-timeline-area .single-timeline-content .timeline-text h6 {
  -webkit-transition-duration: 500ms;
  transition-duration: 500ms;
}
.single-timeline-area .single-timeline-content .timeline-text p {
  font-size: 13px;
  margin-bottom: 0;
}
</style>
