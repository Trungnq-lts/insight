<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLy"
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
              <v-tab-item value="tab-linh-vuc-thi">
                <quan-ly-linh-vuc-thi></quan-ly-linh-vuc-thi>
              </v-tab-item>
              <v-tab-item value="tab-muc-do">
                <muc-do></muc-do>
              </v-tab-item>
              <v-tab-item value="tab-kho-cau-hoi">
                <quan-ly-kho-cau-hoi></quan-ly-kho-cau-hoi>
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
import QuanLyKhoCauHoi from "./QuanLyKhoCauHoi.vue";
import MucDo from "./MucDo.vue";
import QuanLyLinhVucThi from "./QuanLyLinhVucThi.vue";
export default Vue.extend({
  components: { QuanLyKhoCauHoi, MucDo, QuanLyLinhVucThi },
  data() {
    return {
       language: this.$store.state.language().component.quanLyCaiDat,
      landing: false,
      tab: null,
      items: [
        {
          title: this.$store.state.language().component.quanLyCaiDat.linhVucThi,
          link: "#tab-linh-vuc-thi",
        },
        {
          title:this.$store.state.language().component.quanLyCaiDat.mucDoCauHoi,
          link: "#tab-muc-do",
        },
        {
          title:this.$store.state.language().component.quanLyCaiDat.khoCauHoi,
          link: "#tab-kho-cau-hoi",
        },
      ],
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
          text: this.language.quanLy2,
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
