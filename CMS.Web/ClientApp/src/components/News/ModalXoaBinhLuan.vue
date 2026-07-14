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
import TuongTacApi from "@/apiResources/TuongTacApi";
import { TuongTacDTO } from "../../models/TuongTacDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalXoaBinhLuan,
      index: -1 as number,
      dialogConfirmDelete: false,
      item: {} as TuongTacDTO,
      baiViet: {} as ThongTinDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(item: TuongTacDTO, thongTin: ThongTinDTO, indexBaiViet: number) {
      this.item = item;
      this.index = indexBaiViet;
      this.baiViet = thongTin;
      this.dialogConfirmDelete = true;
    },
    deleteBinhLuan() {
      TuongTacApi.deleteTuongTac(this.item.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai1);
          this.dialogConfirmDelete = false;
          this.$emit("getLaiBinhLuanSauKhiXoa", this.index);
          this.$emit("getLaiThongBao");
          this.$emit("getLaiThongTinNoiBat");
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
});
</script>
