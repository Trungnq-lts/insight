<template>
  <div class="my-1">
    <v-menu
      v-if="item.sang.active"
      open-on-hover
      offset-y
      rounded="lg"
      max-width="300"
    >
      <template v-slot:activator="{ on }">
        <v-chip
          v-on="on"
          small
          class="mr-1"
          v-if="item.sang.active"
          :color="getMauTrangThaiDiemDanh(item.sang.trangThaiDiemDanh)"
          @click="onItemClick(item.sang)"
          >S</v-chip
        >
      </template>
      <v-card>
        <v-card-text class="label-diem-danh__note">
          <div>
            <b>
              <v-chip
                small
                class="mb-2"
                :color="getMauTrangThaiDiemDanh(item.sang.trangThaiDiemDanh)"
                >{{
                  getTenTrangThaiDiemDanh(item.sang.trangThaiDiemDanh)
                }}</v-chip
              >
            </b>
          </div>
          <div v-if="item.sang.thoiGianDiemDanh">
            {{ item.sang.thoiGianDiemDanh | moment("HH:mm, DD/MM/YYYY") }} -
            {{
              tinhThoiGianDiMuon(
                item.sang.thoiGianDiemDanh,
                1
              ).asMilliseconds() >= 0
                ? language.som +
                  tinhThoiGianDiMuon(item.sang.thoiGianDiemDanh, 1).humanize()
                : language.muon +
                  tinhThoiGianDiMuon(item.sang.thoiGianDiemDanh, 1).humanize()
            }}
          </div>
          <div>
            <div v-if="item.sang.lyDoNghi">{{ item.sang.lyDoNghi }}</div>
            <div v-if="item.sang.ghiChu">{{ item.sang.ghiChu }}</div>
          </div>
        </v-card-text>
      </v-card>
    </v-menu>
    <v-menu
      v-if="item.chieu.active"
      open-on-hover
      offset-y
      rounded="lg"
      max-width="300"
    >
      <template v-slot:activator="{ on }">
        <v-chip
          v-on="on"
          small
          class="mr-1"
          v-if="item.chieu.active"
          :color="getMauTrangThaiDiemDanh(item.chieu.trangThaiDiemDanh)"
          @click="onItemClick(item.chieu)"
          >C</v-chip
        >
      </template>
      <v-card>
        <v-card-text class="label-diem-danh__note">
          <div>
            <b>
              <v-chip
                small
                class="mb-2"
                :color="getMauTrangThaiDiemDanh(item.chieu.trangThaiDiemDanh)"
                >{{
                  getTenTrangThaiDiemDanh(item.chieu.trangThaiDiemDanh)
                }}</v-chip
              >
            </b>
          </div>
          <div v-if="item.chieu.thoiGianDiemDanh">
            {{ item.chieu.thoiGianDiemDanh | moment("HH:mm, DD/MM/YYYY") }} -
            {{
              tinhThoiGianDiMuon(
                item.chieu.thoiGianDiemDanh,
                2
              ).asMilliseconds() >= 0
                ? language.som +
                  tinhThoiGianDiMuon(item.chieu.thoiGianDiemDanh, 2).humanize()
                : language.muon +
                  tinhThoiGianDiMuon(item.chieu.thoiGianDiemDanh, 2).humanize()
            }}
          </div>
          <div>
            <div v-if="item.chieu.lyDoNghi">{{ item.chieu.lyDoNghi }}</div>
            <div v-if="item.chieu.ghiChu">{{ item.chieu.ghiChu }}</div>
          </div>
        </v-card-text>
      </v-card>
    </v-menu>
    <v-menu
      v-if="item.toi.active"
      open-on-hover
      offset-y
      rounded="lg"
      max-width="300"
    >
      <template v-slot:activator="{ on }">
        <v-chip
          v-on="on"
          small
          class="mr-1"
          v-if="item.toi.active"
          :color="getMauTrangThaiDiemDanh(item.toi.trangThaiDiemDanh)"
          @click="onItemClick(item.toi)"
          >T</v-chip
        >
      </template>
      <v-card>
        <v-card-text class="label-diem-danh__note">
          <div>
            <b>
              <v-chip
                small
                class="mb-2"
                :color="getMauTrangThaiDiemDanh(item.toi.trangThaiDiemDanh)"
                >{{
                  getTenTrangThaiDiemDanh(item.toi.trangThaiDiemDanh)
                }}</v-chip
              >
            </b>
          </div>
          <div v-if="item.toi.thoiGianDiemDanh">
            {{ item.toi.thoiGianDiemDanh | moment("HH:mm, DD/MM/YYYY") }} -
            {{
              tinhThoiGianDiMuon(
                item.toi.thoiGianDiemDanh,
                3
              ).asMilliseconds() >= 0
                ? language.som +
                  tinhThoiGianDiMuon(item.toi.thoiGianDiemDanh, 3).humanize()
                : language.muon +
                  tinhThoiGianDiMuon(item.toi.thoiGianDiemDanh, 3).humanize()
            }}
          </div>
          <div>
            <div v-if="item.toi.lyDoNghi">{{ item.toi.lyDoNghi }}</div>
            <div v-if="item.toi.ghiChu">{{ item.toi.ghiChu }}</div>
          </div>
        </v-card-text>
      </v-card>
    </v-menu>
    <span class="mr-1 primary--text" v-if="item.soBaiTapLam > 0">{{
      item.soBaiTapLam
    }}</span>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import { TrangThaiDiemDanh } from "../../models/TrangThaiDiemDanh";
import { CaHoc } from "../../models/CaHoc";
export default Vue.extend({
  components: {},
  props: {
    item: { default: null, required: true },
    hocVienId: {
      type: Number,
      required: true,
    },
  },
  data() {
    return {
      language: this.$store.state.language().component.trangThaiDiemDanh,
    };
  },
  computed: {},
  mounted() {},
  methods: {
    getMauTrangThaiDiemDanh(trangThaiDiemDanh: number) {
      switch (trangThaiDiemDanh) {
        case TrangThaiDiemDanh.DUNG_GIO:
          return "#1ee58e";
        case TrangThaiDiemDanh.MUON:
          return "#FFBA68";
        case TrangThaiDiemDanh.XIN_NGHI:
          return "#FF9B8A";
        default:
          return "";
      }
    },
    getTenTrangThaiDiemDanh(trangThaiDiemDanh: number) {
      switch (trangThaiDiemDanh) {
        case TrangThaiDiemDanh.DUNG_GIO:
          return this.language.dungGio;
        case TrangThaiDiemDanh.MUON:
          return this.language.muon2;
        case TrangThaiDiemDanh.XIN_NGHI:
          return this.language.xinNghi;
        default:
          return this.language.koDen;
      }
    },
    tinhThoiGianDiMuon(thoiGianDiemDanh: any, caHoc: number) {
      let thoiGianDiMuon = this.$moment.duration();
      let gioCaHoc = this.$moment();
      let gioDiemDanh = this.$moment.duration(
        this.$moment(thoiGianDiemDanh).format("HH:mm")
      );
      if (caHoc === CaHoc.SANG) {
        gioCaHoc = this.$moment.duration("9:00");
      } else if (caHoc === CaHoc.CHIEU) {
        gioCaHoc = this.$moment.duration("14:00");
      } else if (caHoc === CaHoc.TOI) {
        gioCaHoc = this.$moment.duration("18:00");
      }
      thoiGianDiMuon = this.$moment.duration(gioCaHoc.subtract(gioDiemDanh));
      return thoiGianDiMuon;
    },
    onItemClick(item: any) {
      this.$set(item, "hocVienId", this.hocVienId);
      this.$emit("itemClick", item);
    },
  },
});
</script>
<style>
.label-diem-danh__note {
  color: #292929 !important;
  font-size: 16px;
}
</style>
