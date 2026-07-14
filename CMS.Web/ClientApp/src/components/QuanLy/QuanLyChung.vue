<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyChung"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg">
        <v-row class="pl-5 pt-3">
          <v-col cols="12">
            <v-tabs v-model="tab" vertical class="custom-tabs">
              <v-tab
                class="custom-tabs__tentab d-flex justify-start pl-5"
                v-for="(item, i) in items"
                :key="i"
                :href="item.link"
              >
                {{ item.title }}
              </v-tab>
              <v-tabs-slider color="white"></v-tabs-slider>
              <v-tab-item value="tab-trang-thai">
                <trang-thai></trang-thai>
              </v-tab-item>
              <v-tab-item value="tab-muc-thong-tin">
                <muc-thong-tin></muc-thong-tin>
              </v-tab-item>
              <v-tab-item value="tab-lop-hoc">
                <lop-hoc></lop-hoc>
              </v-tab-item>
              <v-tab-item value="tab-dot-tuyen-sinh">
                <dot-tuyen-sinh></dot-tuyen-sinh>
              </v-tab-item>
              <v-tab-item value="tab-goi-chuong-trinh">
                <goi-chuong-trinh></goi-chuong-trinh>
              </v-tab-item>
              <v-tab-item value="tab-danh-gia">
                <v-tabs v-model="subTab" >
                  <v-tab class="custom-tabs__tentab d-flex justify-start pl-5" v-for="(item, i) in subItems" :key="i"
                    :href="item.link">
                    {{ item.title }}
                  </v-tab>
                  <v-tabs-slider color="white" ></v-tabs-slider>
                  <v-tab-item value="tab-danh-gia">
                    <danh-gia></danh-gia>
                  </v-tab-item>
                  <v-tab-item value="tab-chiu-kho">
                    <chiu-kho></chiu-kho>
                  </v-tab-item>
                  <v-tab-item value="tab-dam-me">
                    <dam-me></dam-me>
                  </v-tab-item>
                  <v-tab-item value="tab-gio-giac">
                    <gio-giac></gio-giac>
                  </v-tab-item>
                  <v-tab-item value="tab-hop-tac">
                    <hop-tac></hop-tac>
                  </v-tab-item>
                  <v-tab-item value="tab-tuong-tac">
                    <tuong-tac></tuong-tac>
                  </v-tab-item>
                  <v-tab-item value="tab-ma-nguon">
                    <ma-nguon></ma-nguon>
                  </v-tab-item>
                  <v-tab-item value="tab-su-pham">
                    <su-pham></su-pham>
                  </v-tab-item>
                  <v-tab-item value="tab-tap-trung">
                    <tap-trung></tap-trung>
                  </v-tab-item>
                  <v-tab-item value="tab-toc-do">
                    <toc-do></toc-do>
                  </v-tab-item>
                  <v-tab-item value="tab-tu-duy">
                    <tu-duy></tu-duy>
                  </v-tab-item>
                  <v-tab-item value="tab-tu-hoc">
                    <tu-hoc></tu-hoc>
                  </v-tab-item>
                </v-tabs>
              </v-tab-item>
            </v-tabs>
          </v-col>
        </v-row>
      </v-card>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import TrangThai from "./TrangThai.vue";
import LopHoc from "./LopHoc.vue";
import MucThongTin from "./MucThongTin.vue";
import GoiChuongTrinh from "./GoiChuongTrinh.vue";
import DotTuyenSinh from "./DotTuyenSinh.vue";
import ChiuKho from "./DanhGiaHocVien/ChiuKho.vue";
import DamMe from "./DanhGiaHocVien/DamMe.vue";
import GioGiac from "./DanhGiaHocVien/GioGiac.vue";
import HopTac from "./DanhGiaHocVien/HopTac.vue";
import TuongTac from "./DanhGiaHocVien/TuongTac.vue";
import MaNguon from "./DanhGiaHocVien/MaNguon.vue";
import SuPham from "./DanhGiaHocVien/SuPham.vue";
import TapTrung from "./DanhGiaHocVien/TapTrung.vue";
import TocDo from "./DanhGiaHocVien/TocDo.vue";
import TuDuy from "./DanhGiaHocVien/TuDuy.vue";
import TuHoc from "./DanhGiaHocVien/TuHoc.vue";
export default Vue.extend({
  components: { TrangThai, LopHoc, MucThongTin, GoiChuongTrinh, DotTuyenSinh, ChiuKho, DamMe, GioGiac, HopTac, TuongTac, MaNguon, SuPham, TapTrung, TocDo, TuDuy, TuHoc },
  data() {
    return {
      language: this.$store.state.language().component.quanLyChung,
      landing: false,
      tab: null,
      subTab: null,
      items: [
        {
          title: this.$store.state.language().component.quanLyChung.trangThai,
          link: "#tab-trang-thai",
        },
        {
          title: this.$store.state.language().component.quanLyChung.mucThongTin,
          link: "#tab-muc-thong-tin",
        },
        {
          title: this.$store.state.language().component.quanLyChung.lopHoc,
          link: "#tab-lop-hoc",
        },
        {
          title:
            this.$store.state.language().component.quanLyChung.dotTuyenSinh,
          link: "#tab-dot-tuyen-sinh",
        },
        {
          title:
            this.$store.state.language().component.quanLyChung.goiChuongTrinh,
          link: "#tab-goi-chuong-trinh",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.danhGiaHocVien,
          link: "#tab-danh-gia",
        },
      ],
      subItems: [
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.chiuKho,
          link: "#tab-chiu-kho",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.damMe,
          link: "#tab-dam-me",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.gioGiac,
          link: "#tab-gio-giac",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.hopTac,
          link: "#tab-hop-tac",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.tuongTac,
          link: "#tab-tuong-tac",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.maNguon,
          link: "#tab-ma-nguon",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.suPham,
          link: "#tab-su-pham",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.tapTrung,
          link: "#tab-tap-trung",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.tocDo,
          link: "#tab-toc-do",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.tuDuy,
          link: "#tab-tu-duy",
        },
        {
          title:
            this.$store.state.language().component.danhGiaHocVien.tuHoc,
          link: "#tab-tu-hoc",
        },
      ]
    };
  },
  created() {
    this.landing = true;
  },
  mounted() {
    this.landing = false;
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
          text: this.language.quanLyChung,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
  },
  methods: {},
});
</script>
<style scoped>
.custom-tabs .v-tab--active {
  background-color: #e9f3ff;
  border-radius: 8px;
  color: #1876f2;
}
.custom-tabs__tentab {
  font-size: 15px;
  color: #738f93;
  text-transform: capitalize !important;
}
</style>
