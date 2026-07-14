<template>
  <v-layout row nowrap>
    <v-flex xs12 class="pl-0">
      <v-breadcrumbs class="px-0 py-0"
        ><v-btn outlined color="primary" small @click.prevent="back"
          ><v-icon small>arrow_back_ios</v-icon>{{ language.quayLai }}</v-btn
        ></v-breadcrumbs
      >
    </v-flex>
    <v-card width="100%" style="padding: 20px">
      <h1>{{ tieuDe }}</h1>
      <p v-html="noiDung"></p>
    </v-card>
  </v-layout>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";

import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import ThongTinApi, { GetThongTinParams } from "@/apiResources/ThongTinApi";

export default Vue.extend({
  data() {
    return {
      language: this.$store.state.language().component.chiTietThongTin,
      idMonHoc: 0,
      idKhoaHoc: 0,
      idThongTin: 0,
      tieuDe: "",
      noiDung: "",
    };
  },
  created() {
    if (this.$route.params.monHocId != undefined) {
      this.idMonHoc = parseInt(this.$route.params.monHocId);
      this.getMonHoc(this.idMonHoc);
    }
    if (this.$route.params.khoaHocId != undefined) {
      this.idKhoaHoc = parseInt(this.$route.params.khoaHocId);
      this.getKhoaHoc(this.idKhoaHoc);
    }
    if (this.$route.params.thongTinId != undefined) {
      this.idThongTin = parseInt(this.$route.params.thongTinId);
      this.getThongTin(this.idThongTin);
    }
  },
  methods: {
    getKhoaHoc(id: number) {
      KhoaHocApi.getKhoaHocById(id).then((res) => {
        this.tieuDe = "Giới thiệu về khóa học " + res.tenKhoa;
        this.noiDung = res.gioiThieu;
      });
    },
    getMonHoc(id: number) {
      MonHocApi.getMonHocById(id).then((res) => {
        this.tieuDe = "Giới thiệu về môn học " + res.tenMon;
        this.noiDung = res.gioiThieu;
      });
    },
    getThongTin(id: number) {
      ThongTinApi.getThongTinById(id).then((res) => {
        this.tieuDe = res.tieuDe;
        this.noiDung = res.noiDung;
      });
    },
    back() {
      this.$router.go(-1);
    },
  },
});
</script>
