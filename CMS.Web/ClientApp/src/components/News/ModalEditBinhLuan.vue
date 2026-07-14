<template>
  <v-dialog v-model="dialogEditBinhLuan" max-width="500" scrollable>
    <v-card>
      <v-card-title
        class="px-3 py-0"
        style="background-color: #f5f6f7; font-size: 14px"
      >
        {{ language.chinhSuaBinhLuan }}
        <v-spacer></v-spacer>
        <v-btn
          class="ma-0"
          small
          @click.native="dialogEditBinhLuan = false"
          icon
        >
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-divider></v-divider>
      <v-card-text class="py-0 px-3">
        <v-textarea
          v-model="noiDungBinhLuan"
          filled
          auto-grow
          rows="1"
          hide-details
        ></v-textarea>
      </v-card-text>
      <v-card-actions class="px-3">
        <v-spacer></v-spacer>
        <v-btn small color="#4267b2" dark @click="save">{{
          language.luu
        }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { TuongTacDTO } from "../../models/TuongTacDTO";
import TuongTacApi from "../../apiResources/TuongTacApi";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalEditBinhLuan,
      indexThongTin: -1 as number,
      loading: false,
      dialogEditBinhLuan: false,
      noiDungBinhLuan: "" as string,
      binhLuan: {} as TuongTacDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(item: any, index: number) {
      this.binhLuan = item;
      this.indexThongTin = index;
      this.noiDungBinhLuan = item.noiDungBinhLuan;
      this.dialogEditBinhLuan = true;
    },
    save() {
      this.loading = true;
      this.binhLuan.noiDungBinhLuan = this.noiDungBinhLuan;
      TuongTacApi.updateTuongTac(this.binhLuan.id, this.binhLuan)
        .then((res) => {
          this.binhLuan = res;
          this.loading = false;
          this.$snotify.success(this.language.thatBai1);
          this.dialogEditBinhLuan = false;
          this.$emit("getLaiBinhLuan", this.indexThongTin);
          this.$emit("getLaiThongBao");
          this.$emit("getLaiThongTinNoiBat");
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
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
