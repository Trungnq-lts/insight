<template>
  <v-card class="mt-3">
    <v-card-text>
      <v-layout row wrap>
        <v-flex xs12>
          <h3>{{ language.attendanceHistory }}</h3>
        </v-flex>
        <v-flex xs12 md3 class="mt-1">
          <v-autocomplete
            hide-details
            v-model="searchParamsDiemDanh.trangThaiDiemDanh"
            label="Trạng thái"
            item-text="ten"
            item-value="id"
            :items="[
              { ten: language.type[0], id: 1 },
              { ten: language.type[1], id: 2 },
              { ten: language.type[2], id: 3 },
            ]"
            clearable
            @input="getDiemDanhHocVien(searchParamsDiemDanh)"
          >
          </v-autocomplete>
        </v-flex>
        <v-flex xs6 md3 class="mt-1">
          <v-datepicker
            v-model="searchParamsDiemDanh.tuNgay"
            @input="getDiemDanhHocVien(searchParamsDiemDanh)"
            :label="language.from"
            :min="
              searchParamsDiemDanh.tuNgay
                ? $moment(searchParamsDiemDanh.tuNgay).format()
                : undefined
            "
          ></v-datepicker>
        </v-flex>
        <v-flex xs6 md3 class="mt-1">
          <v-datepicker
            hide-details
            v-model="searchParamsDiemDanh.denNgay"
            :label="language.to"
            @input="getDiemDanhHocVien(searchParamsDiemDanh)"
            :max="
              searchParamsDiemDanh.denNgay
                ? $moment(searchParamsDiemDanh.denNgay).format()
                : undefined
            "
          >
          </v-datepicker>
        </v-flex>
        <v-flex xs12>
          <template>
            <v-data-table
              :headers="headers"
              :items="diemDanhHocVien"
              :items-per-page="10"
              class="elevation-1"
            >
              <template v-slot:item.thoiGianDiemDanh="{ item }">
                {{ item.thoiGianDiemDanh | moment("DD/MM/YYYY") }}
              </template>
              <template v-slot:item.caGio="{ item }">
                {{
                  item.caHoc === 1
                    ? language.typeWatch[0]
                    : item.caHoc === 2
                    ? language.typeWatch[1]
                    : language.typeWatch[2]
                }}
                {{ item.thoiGianDiemDanh | moment("HH:mm") }}
              </template>
              <template v-slot:item.trangThai="{ item }">
                <span v-if="item.trangThaiDiemDanh === 3">
                  {{ language.xinNghi }}
                </span>
                <span v-else>
                  {{
                    tinhThoiGianDiMuon(
                      item.thoiGianDiemDanh,
                      item.caHoc
                    ).asMilliseconds() >= 0
                      ? language.typeAttandance[0] +
                        tinhThoiGianDiMuon(
                          item.thoiGianDiemDanh,
                          item.caHoc
                        ).humanize()
                      : language.typeAttandance[1] +
                        tinhThoiGianDiMuon(
                          item.thoiGianDiemDanh,
                          item.caHoc
                        ).humanize()
                  }}
                </span>
              </template>
            </v-data-table>
          </template>
        </v-flex>
      </v-layout>
    </v-card-text>
  </v-card>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import { DiemDanhHocVienDTO } from "@/models/DiemDanhHocVienDTO";
import { GetDiemDanhHocVienParams } from "@/apiResources/DiemDanhHocVienApi";
import HocVienApi from "../../apiResources/HocVienApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      diemDanh: {} as DiemDanhHocVienDTO,
      diemDanhHocVien: [] as DiemDanhHocVienDTO[],
      searchParamsDiemDanh: { itemsPerPage: 10 } as GetDiemDanhHocVienParams,
      loading: false,
      trangThaiDiemDanh: "null",
      headers: [
        //{ text: 'Môn', value: 'tenMon', align: 'center' },
        {
          text: this.$store.state.language().layout.caNhan.diemDanh.headerTitle[0],
          value: "thoiGianDiemDanh",
          align: "center",
        },
        {
          text: this.$store.state.language().layout.caNhan.diemDanh.headerTitle[1],
          value: "caGio",
          align: "center",
        },
        {
          text: this.$store.state.language().layout.caNhan.diemDanh.headerTitle[2],
          value: "trangThai",
          align: "center",
        },
      ],
      language: this.$store.state.language().layout.caNhan.diemDanh,
    };
  },
  mounted() {
    this.getDiemDanhHocVien(this.searchParamsDiemDanh);
  },
  methods: {
    getDiemDanhHocVien(searchParamsDiemDanh: GetDiemDanhHocVienParams): void {
      this.loading = true;
      HocVienApi.getLichSuDiemDanhCaNhan(searchParamsDiemDanh)
        .then((res) => {
          this.diemDanhHocVien = res.data;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error("Get data failed!");
        });
    },
    tinhThoiGianDiMuon(thoiGianDiemDanh: any, caHoc: number) {
      let thoiGianDiMuon = this.$moment.duration();
      let gioCaHoc = this.$moment();
      let gioDiemDanh = this.$moment.duration(
        this.$moment(thoiGianDiemDanh).format("HH:mm")
      );
      if (caHoc === 1) {
        gioCaHoc = this.$moment.duration("08:30");
      } else if (caHoc === 2) {
        gioCaHoc = this.$moment.duration("12:30");
      } else if (caHoc === 3) {
        gioCaHoc = this.$moment.duration("18:30");
      }
      thoiGianDiMuon = this.$moment.duration(gioCaHoc.subtract(gioDiemDanh));
      console.log(thoiGianDiMuon);
      return thoiGianDiMuon;
    },
  },
});
</script>
<style>
.v-text-field {
  padding-top: 0px;
}

.v-data-table-header-mobile__wrapper {
  padding-top: 10px;
}
</style>
