<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="`${language.lichSuTruyCap} ${hocVien.hoTen}`"
      ></page-header>
      <v-container class="pa-0" style="max-width: 1100px !important">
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
                  @click:more="viewDay"
                  @click:date="viewDay"
                  @click:event="showEvent"
                  @change="updateRange"
                >
                </v-calendar>
                <v-menu
                  v-model="selectedOpen"
                  :close-on-content-click="false"
                  :activator="selectedElement"
                  offset-y
                  max-width="350"
                  rounded="lg"
                >
                  <v-card flat width="350">
                    <q-card-title
                      :title="selectedEvent.name"
                      @click="selectedOpen = false"
                    ></q-card-title>
                    <v-card-text style="font-size: 16px; color: #292929">
                      <div>Client IP: {{ selectedEvent.name }}</div>
                      <div>Trình duyệt: {{ selectedEvent.subname }}</div>
                      <div>
                        Bắt đầu:
                        {{ formatTime(selectedEvent.start) }}
                      </div>
                      <div>
                        Kết thúc:
                        {{ formatTime(selectedEvent.end) }}
                      </div>
                    </v-card-text>
                  </v-card>
                </v-menu>
              </v-sheet>
            </v-col>
          </v-row>
        </v-card>
      </v-container>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </div>
</template>
<script lang="ts">
import HocVienApi from "@/apiResources/HocVienApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import { Vue } from "vue-property-decorator";
import LichSuTruyCapApi, {
  GetLichSuTruyCapParams,
} from "../../apiResources/LichSuTruyCapApi";
import { LichSuTruyCapDTO } from "../../models/LichSuTruyCapDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.chiTietLichSuTruyCap,
      loading: false,
      landing: false,
      focus: "",
      type: "day",
      typeToLabel: {
        month: "Month",
        week: "Week",
        day: "Day",
        "4day": "4 Days",
      },
      weekday: [0, 1, 2, 3, 4, 5, 6],
      events: [] as any[],
      colors: ["success", "error"],
      danhSachLichSuTruyCap: [] as LichSuTruyCapDTO[],
      filters: {
        itemsPerPage: -1,
      } as GetLichSuTruyCapParams,
      hocVien: {} as HocVienDTO,
      hocVienId: 0 as any,
      selectedEvent: {},
      selectedElement: null,
      selectedOpen: false,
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
          text: this.$store.state.language().component.chiTietLichSuTruyCap
            .lichSuTruyCap,
          disabled: false,
          href: "#/lich-su-truy-cap",
          exact: true,
        },
        {
          text: this.hocVien.hoTen,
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
    this.hocVienId = parseInt(this.$route.params.hocVienId);
    (this.$refs.calendar as any).checkChange();
    this.filters.hocVienId = this.hocVienId;
    this.getHocVienById(this.hocVienId);
    // this.getLichSuTruyCaps(this.filters);
  },
  methods: {
    viewDay({ date }: any) {
      this.focus = date;
      this.type = "day";
    },
    getHocVienById(hocVienId: number) {
      HocVienApi.getHocVienById(hocVienId)
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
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
      this.getLichSuTruyCaps(this.filters);
    },
    getLichSuTruyCaps(filters: GetLichSuTruyCapParams) {
      this.loading = true;
      this.events = [];
      LichSuTruyCapApi.getLichSuTruyCap(filters)
        .then((res) => {
          this.danhSachLichSuTruyCap = res.data;
          let events = [] as any[];
          res.data.forEach((x) => {
            let event = {
              name: `${x.clientIpAddress}`,
              subname: `${x.browser}`,
              start: this.$moment(x.thoiGianBatDau).format("YYYY-MM-DD H:mm"),
              end: this.$moment(x.thoiGianKetThuc).format("YYYY-MM-DD H:mm"),
              color: "success",
              timed: true,
            };
            events.push(event);
          });
          this.events = events;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    showEvent({ nativeEvent, event }: any) {
      const open = () => {
        this.selectedEvent = event;
        this.selectedElement = nativeEvent.target;
        setTimeout(() => {
          this.selectedOpen = true;
        }, 10);
      };

      if (this.selectedOpen) {
        this.selectedOpen = false;
        setTimeout(open, 10);
      } else {
        open();
      }

      nativeEvent.stopPropagation();
    },
    formatTime(date: any) {
      if (date) return date.split(" ")[1];
    },
  },
});
</script>
