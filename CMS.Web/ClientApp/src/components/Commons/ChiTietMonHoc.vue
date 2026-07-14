<template>
  <v-layout row nowrap style="white-space: nowrap; overflow: auto">
    <v-data-table
      :items="lstChiTietMonHoc"
      :loading="loading"
      style="width: 100%"
      hide-default-footer
      hide-default-header
    >
      <template v-slot:body="{ }">
        <thead>
          <td style="font-weight: 600; border: none!important">{{ language.noiDung }}</td>
          <td style="font-weight: 600; border: none!important">{{ language.video }}</td>
          <td style="font-weight: 600; border: none!important">{{ language.taiLieu }}</td>
          <td style="font-weight: 600; border: none!important">{{ language.soBaiTapCanDat }}</td>
          <td style="font-weight: 600; border: none!important">{{ language.hienTai }}</td>
        </thead>
        <tbody>
          <tr v-for="(item, index) in lstChiTietMonHoc" :key="index">
            <td
              style="border: none!important;"
            >{{ item.kyHieu }} - {{item.soThuTuHoc}}: {{item.tenChiTietMonHoc}}</td>
            <td style="border: none!important">
              <v-btn
                v-if="item.videoBaiGiangId"
                x-small
                @click="playVideo(item.id, item.videoBaiGiangId)"
                :loading="loadingVideo"
              >Xem</v-btn>
            </td>
            <td style="border: none!important">
              <v-btn x-small @click="showModalTaiLieu(item)">{{ language.taiXuong }}</v-btn>
            </td>
            <td style="border: none!important">{{ item.soBaiCanDat }}/{{ item.tongSoBaiTap }}</td>
            <td
              style="border: none!important"
            >{{ item.soBaiDung }}/{{ item.soBaiSai }}/{{ item.soBaiDoi }}/{{ item.soBaiChuaLam }}</td>
          </tr>
        </tbody>
      </template>
    </v-data-table>
  </v-layout>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
export default Vue.extend({
  props: {
    lstChiTietMonHoc: Array,
    loading: Boolean,
    loadingVideo: Boolean
  },
  data() {
    return {
        language: this.$store.state.language().component.chiTietMonHoc,
    };
  },
  created() {},
  methods: {
    playVideo(id: number, videoId: number) {
      this.$emit("playVideo", id, videoId);
    },
    showModalTaiLieu(item: any) {
      this.$emit("showModalTaiLieu", item);
    }
  }
});
</script>