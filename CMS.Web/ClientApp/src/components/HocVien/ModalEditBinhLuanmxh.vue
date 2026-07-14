<template>
  <v-dialog v-model="dialogEditBinhLuan" max-width="450" scrollable>
    <v-card>
      <v-card-title class="px-4 pt-2 pb-1" style=" font-size: 16px">
        Chỉnh sửa bình luận
        <v-spacer></v-spacer>
        <v-btn class="ma-0" small @click.native="dialogEditBinhLuan=false" icon>
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-divider></v-divider>
      <v-card-text class="pt-0 pb-2 px-4">
        <v-textarea v-model="noiDungBinhLuan" auto-grow rows="1" clearable hide-details></v-textarea>
      </v-card-text>
      <v-card-actions class="px-4 pb-4">
        <v-spacer></v-spacer>
        <v-btn
          small
          color="#1877F2"
          style="box-shadow:none;"
          dark
          @click="save"
        >Lưu</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import BinhLuanBaiVietMXHApi from "../../apiResources/BinhLuanBaiVietMXHApi";
import { BinhLuanBaiVietMXHDTO } from "../../models/BinhLuanBaiVietMXHDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      indexBaiViet: -1 as number,
      loading: false,
      dialogEditBinhLuan: false,
      noiDungBinhLuan: "" as string,
      binhLuan: {} as BinhLuanBaiVietMXHDTO,
      HOST: process.env.VUE_APP_ROOT_API
    };
  },
  methods: {
    show(item: any, indexBaiViet: number) {
      this.binhLuan = item;
      this.indexBaiViet = indexBaiViet;
      this.noiDungBinhLuan = item.noiDungBinhLuan;
      this.dialogEditBinhLuan = true;
    },
    save() {
      this.loading = true;
      this.binhLuan.noiDungBinhLuan = this.noiDungBinhLuan;
      BinhLuanBaiVietMXHApi.updateBinhLuanBaiVietMXH(
        this.binhLuan.id,
        this.binhLuan
      )
        .then(res => {
          this.binhLuan = res;
          this.loading = false;
          this.$snotify.success("Chỉnh sửa thành công!");
          this.dialogEditBinhLuan = false;
          this.$emit("getLaiBinhLuan", this.indexBaiViet);
        })
        .catch(res => {
          this.loading = false;
          this.$snotify.error("Chỉnh sửa thất bại!");
        });
    }
  }
});
</script>
<style scoped>
.v-divider {
  background-color: #e9ebee;
}
p {
  font-size: 14px;
  font-weight: normal;
  line-height: 1.38;
  color: #1d2129;
}
</style>