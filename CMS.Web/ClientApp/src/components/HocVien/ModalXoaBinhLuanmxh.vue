<template>
  <v-dialog v-model="dialogConfirmDelete" max-width="290">
    <v-card>
      <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
      <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
      <v-card-actions>
        <v-spacer></v-spacer>
        <v-btn @click.native="dialogConfirmDelete = false" text>{{ language.huy }}</v-btn>
        <v-btn color="red darken-1" @click="deleteBinhLuan()" text
          >{{ language.xacNhan }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import { ThongTinDTO } from "../../models/ThongTinDTO";
import BinhLuanBaiVietMXHApi from "@/apiResources/BinhLuanBaiVietMXHApi";
import { BinhLuanBaiVietMXHDTO } from "../../models/BinhLuanBaiVietMXHDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.xoaBinhLuanMxh,
      index: -1 as number,
      dialogConfirmDelete: false,
      binhLuan: {} as BinhLuanBaiVietMXHDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(item: BinhLuanBaiVietMXHDTO, indexBaiViet: number) {
      this.binhLuan = item;
      this.index = indexBaiViet;
      this.dialogConfirmDelete = true;
    },
    deleteBinhLuan() {
      BinhLuanBaiVietMXHApi.deleteBinhLuanBaiVietMXH(this.binhLuan.id)
        .then((res) => {
          this.$snotify.success(this.language.xoaBinhLuanThanhCong);
          this.dialogConfirmDelete = false;
          this.$emit("getLaiBinhLuanSauKhiXoa", this.index);
        })
        .catch((res) => {
          this.$snotify.error(this.language.xoaBinhLuanThatBai);
        });
    },
  },
});
</script>
