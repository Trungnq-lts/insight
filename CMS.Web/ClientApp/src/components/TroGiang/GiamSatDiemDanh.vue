<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.giamSatDiemDanh"
      ></page-header>
      <v-container class="pa-0" style="max-width: 1400px !important">
        <v-card class="q-card-shadow rounded-lg">
          <v-row class="fill-height px-5 pb-3">
            <v-col cols="12" class="d-flex align-center pt-5 pb-1">
              <v-btn fab text small color="grey darken-2" @click="prev">
                <v-icon color="#5e5873"> mdi-chevron-left </v-icon>
              </v-btn>
              <v-btn fab text small color="grey darken-2" @click="next">
                <v-icon color="#5e5873"> mdi-chevron-right </v-icon>
              </v-btn>
              <v-toolbar-title v-if="$refs.calendar" style="color: #5e5873">
                {{ $refs.calendar.title }}
              </v-toolbar-title>
              <v-spacer></v-spacer>
              <v-menu bottom right>
                <template v-slot:activator="{ on, attrs }">
                  <v-btn outlined color="#5e5873" v-bind="attrs" v-on="on">
                    <span>{{ typeToLabel[type] }}</span>
                    <v-icon right> mdi-menu-down </v-icon>
                  </v-btn>
                </template>
                <v-list>
                  <v-list-item @click="type = 'day'">
                    <v-list-item-title>Day</v-list-item-title>
                  </v-list-item>
                  <v-list-item @click="type = 'week'">
                    <v-list-item-title>Week</v-list-item-title>
                  </v-list-item>
                  <v-list-item @click="type = 'month'">
                    <v-list-item-title>Month</v-list-item-title>
                  </v-list-item>
                  <v-list-item @click="type = '4day'">
                    <v-list-item-title>4 days</v-list-item-title>
                  </v-list-item>
                </v-list>
              </v-menu>
              <v-btn outlined class="ml-3" color="#5e5873" @click="setToday">
                Hôm nay
              </v-btn>
            </v-col>
            <v-col>
              <v-sheet height="800" class="custom-calendar">
                <v-calendar
                  ref="calendar"
                  v-model="focus"
                  color="#50b5ff"
                  :events="events"
                  :weekdays="weekday"
                  :event-color="getEventColor"
                  :type="type"
                  @change="updateRange"
                  @click:date="viewDay"
                  @click:more="viewDay"
                >
                  <template #event="{ event }">
                    <v-tooltip top>
                      <template v-slot:activator="{ on, attrs }">
                        <div
                          class="v-event-draggable"
                          v-bind="attrs"
                          v-on="on"
                          style="font-size: 14px"
                          @click="showModalChiTiet(event.start, event.ca)"
                        >
                          {{ event.name }}
                        </div>
                      </template>
                      <span>{{ language.des }}</span>
                    </v-tooltip>
                  </template>
                </v-calendar>
              </v-sheet>
            </v-col>
          </v-row>
        </v-card>
      </v-container>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <modal-chi-tiet-diem-danh
      ref="modalChiTietDiemDanh"
    ></modal-chi-tiet-diem-danh>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import GiamSatDiemDanhApi, {
  GetGiamSatDiemDanhParams,
} from "../../apiResources/GiamSatDiemDanhApi";
import { GiamSatDiemDanhDTO } from "../../models/GiamSatDiemDanhDTO";
import ModalChiTietDiemDanh from "./ModalChiTietDiemDanh.vue";
export default Vue.extend({
  components: { ModalChiTietDiemDanh },
  data() {
    return {
      language: this.$store.state.language().component.giamSatDiemDanh,
      loading: false,
      landing: false,
      focus: "",
      type: "month",
      typeToLabel: {
        month: "Month",
        week: "Week",
        day: "Day",
        "4day": "4 Days",
      },
      weekday: [0, 1, 2, 3, 4, 5, 6],
      events: [] as any[],
      colors: ["success", "error"],
      danhSachCaHoc: [
        this.$store.state.language().component.giamSatDiemDanh.sang,
        this.$store.state.language().component.giamSatDiemDanh.chieu,
        this.$store.state.language().component.giamSatDiemDanh.toi,
      ],
      danhSachGiamSatDiemDanh: [] as GiamSatDiemDanhDTO[],
      filters: {
        itemsPerPage: -1,
      } as GetGiamSatDiemDanhParams,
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
          text: this.language.danhSach,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.smAndDown;
    },
  },
  watch: {},
  created() {},
  mounted() {
    this.landing = true;
    (this.$refs.calendar as any).checkChange();
  },
  methods: {
    viewDay({ date }: any) {
      this.focus = date;
      this.type = "day";
    },
    getEventColor(event: any) {
      return event.color;
    },
    setToday() {
      this.focus = "";
    },
    prev() {
      (this.$refs.calendar as any).prev();
    },
    next() {
      (this.$refs.calendar as any).next();
    },
    updateRange({ start, end }: any) {
      this.getGiamSatDiemDanhs(this.filters);
    },
    getGiamSatDiemDanhs(filters: GetGiamSatDiemDanhParams) {
      this.loading = true;
      this.events = [];
      GiamSatDiemDanhApi.getGiamSatDiemDanh(filters)
        .then((res) => {
          this.danhSachGiamSatDiemDanh = res.data;
          let events = [] as any[];
          res.data.forEach((x) => {
            let caSang = {
              ca: 1,
              name: `S: ${x.soLuongHocVienTroGiangCheckCaSang} / ${x.soLuongHocVienOnlineCaSang}`,
              start: new Date(x.ngayDiemDanh.toString()),
              end: new Date(x.ngayDiemDanh.toString()),
              color:
                x.soLuongHocVienTroGiangCheckCaSang ===
                x.soLuongHocVienOnlineCaSang
                  ? "success"
                  : "error",
              timed: false,
            };
            let caChieu = {
              ca: 2,
              name: `C: ${x.soLuongHocVienTroGiangCheckCaChieu} / ${x.soLuongHocVienOnlineCaChieu}`,
              start: new Date(x.ngayDiemDanh.toString()),
              end: new Date(x.ngayDiemDanh.toString()),
              color:
                x.soLuongHocVienTroGiangCheckCaChieu ===
                x.soLuongHocVienOnlineCaChieu
                  ? "success"
                  : "error",
              timed: false,
            };
            let caToi = {
              ca: 3,
              name: `T: ${x.soLuongHocVienTroGiangCheckCaToi} / ${x.soLuongHocVienOnlineCaToi}`,
              start: new Date(x.ngayDiemDanh.toString()),
              end: new Date(x.ngayDiemDanh.toString()),
              color:
                x.soLuongHocVienTroGiangCheckCaToi ===
                x.soLuongHocVienOnlineCaToi
                  ? "success"
                  : "error",
              timed: false,
            };
            events.push(...[caSang, caChieu, caToi]);
          });
          this.events = events;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    showModalChiTiet(ngayDiemDanh: any, caHoc: number) {
      (this.$refs.modalChiTietDiemDanh as any).show(ngayDiemDanh, caHoc);
    },
  },
});
</script>
<style>
.v-event-draggable {
  padding-left: 6px;
}
.custom-calendar .v-calendar-weekly__day-label {
  margin-bottom: 8px;
  margin-top: 8px;
}
.custom-calendar .v-calendar-weekly__day-label .v-btn {
  font-size: 14px;
}
.custom-calendar .v-present .v-btn {
  color: #fff;
}
.custom-calendar .v-calendar-weekly__head .v-calendar-weekly__head-weekday {
  font-size: 14px;
  padding: 4px;
}
.custom-calendar .v-event {
  margin-bottom: 2px !important;
  margin-right: auto;
  margin-left: auto;
}
</style>
