<template>
  <v-dialog
    v-model="dialog"
    max-width="350"
    overlay-color="white"
    transition="dialog-bottom-transition"
    scrollable
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card flat>
      <v-card-title class="pb-2 d-flex justify-center">
        <p class="mb-0" style="font-weight: bold">{{ language.vietDanhGia }}</p>
        <template v-if="checkWidth()">
          <v-spacer></v-spacer>
          <v-btn icon @click="dialog = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </template>
      </v-card-title>
      <v-divider class="grey lighten-2"></v-divider>
      <v-card-text class="px-4 py-0">
        <v-form v-model="valid" scope="frmRating">
          <v-row>
            <v-col cols="12" class="pt-2 pb-0 d-flex justify-center">
              <v-rating
                v-model="myRating.diemDanhGia"
                half-increments
                background-color="#FC8712"
                color="#FC8712"
                dense
                size="28"
              ></v-rating>
            </v-col>
            <v-col cols="12" class="pt-2 pb-0 mt-n1 d-flex justify-center">
              <div>{{ language.chonSoSaoDeDanhGia }}</div>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <v-text-field
                v-model="myRating.tieuDe"
                :placeholder="language.tieuDe"
                hide-details
                solo
                flat
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="pt-0 pb-3">
              <v-textarea
                v-model="myRating.noiDung"
                :placeholder="language.noiDung"
                rows="3"
                auto-grow
                hide-details
                solo
                flat
              ></v-textarea>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="pa-4 pt-1">
        <v-btn
          block
          color="#1877F2"
          class="white--text"
          style="box-shadow: none"
          @click.native="save"
          >{{ language.guiDanhGia }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { DanhGiaBaiTapDTO } from "../../models/DanhGiaBaiTapDTO";
import DanhGiaBaiTapApi from "../../apiResources/DanhGiaBaiTapApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalRating,
      laHocVien: true as boolean,
      isUpdate: false,
      dialog: false,
      loading: false,
      loadingAnhBaiViet: false,
      valid: false,
      baiTapId: 0 as number,
      myRating: {} as DanhGiaBaiTapDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(baiTapId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.baiTapId = baiTapId;
      this.getDanhGiaBaiTapCuaToi(this.baiTapId);
    },
    getDanhGiaBaiTapCuaToi(baiTapId: number) {
      DanhGiaBaiTapApi.getDanhGiaBaiTapCuaToi(baiTapId)
        .then((res) => {
          this.myRating = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layDanhGiaThatBai);
        });
    },
    save(): void {
      this.$validator.validateAll("frmRating").then((res) => {
        if (res) {
          DanhGiaBaiTapApi.createDanhGiaBaiTap(this.myRating)
            .then((res) => {
              this.$snotify.success(this.language.vietNhanXetThanhCong);
              this.dialog = false;
              this.$emit("created", this.baiTapId);
              this.$emit("getLaiBT");
            })
            .catch((res) => {
              this.$snotify.error(this.language.vietNhanXetThatBai);
            });
        } else {
          this.$snotify.error(this.language.banChuaVietNoiDungGi);
        }
      });
    },
    checkWidth() {
      if (window.outerWidth <= 700) return true;
      else return false;
    },
  },
});
</script>
