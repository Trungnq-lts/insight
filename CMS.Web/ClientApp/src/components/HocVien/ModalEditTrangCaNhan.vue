<template>
  <v-dialog
    v-model="dialog"
    max-width="700"
    hide-overlay
    :fullscreen="checkWidth()"
    transition="dialog-bottom-transition"
  >
    <v-card>
      <v-toolbar
        color="white"
        flat
        :class="
          checkWidth()
            ? 'custom-toolbar'
            : 'custom-toolbar d-flex justify-center'
        "
      >
        <v-toolbar-title>
          <p class="mb-0" style="font-weight: bold">
            {{ language.chinhSuaTrangCaNhan }}
          </p>
        </v-toolbar-title>
        <template v-if="checkWidth()">
          <v-spacer></v-spacer>
          <v-btn icon @click="dialog = false">
            <v-icon>mdi-close</v-icon>
          </v-btn>
        </template>
      </v-toolbar>
      <v-divider class="grey lighten-2"></v-divider>
      <v-card-text class="px-4 py-0">
        <v-row>
          <v-col cols="12" class="pt-5 pb-1 d-flex">
            <span class="title-trangcanhan">{{ language.anhDaiDien }}</span>
            <v-spacer></v-spacer>
            <a class="a-title-trangcanhan" @click="$refs.inpFile.click()">{{
              taiKhoan.linkAnhDaiDien ? language.chinhSua : language.them
            }}</a>
          </v-col>
          <v-col cols="12" class="py-2 d-flex justify-center">
            <v-avatar size="180">
              <v-img
                :src="
                  taiKhoan.linkAnhDaiDien
                    ? HOST +
                      '/api/fileupload/download/' +
                      taiKhoan.linkAnhDaiDien
                    : '/static/img/default-avatar.png'
                "
              />
            </v-avatar>
            <input
              type="file"
              accept="image/*"
              style="display: none"
              ref="inpFile"
              id="inpFile"
              @change="changePhoto"
            />
          </v-col>
          <v-col cols="12" class="pt-2 pb-1 d-flex">
            <span class="title-trangcanhan">{{ language.anhBia }}</span>
            <v-spacer></v-spacer>
            <a class="a-title-trangcanhan" @click="$refs.inpFile1.click()">{{
              taiKhoan.linkAnhBia ? language.chinhSua : language.them
            }}</a>
          </v-col>
          <v-col cols="12" class="py-2 d-flex justify-center">
            <v-img
              height="200"
              class="anh-bai-viet grey lighten-3"
              :src="
                taiKhoan.linkAnhBia
                  ? HOST + '/api/fileupload/download/' + taiKhoan.linkAnhBia
                  : ''
              "
              max-width="500"
            ></v-img>
            <input
              type="file"
              accept="image/*"
              style="display: none"
              ref="inpFile1"
              id="inpFile1"
              @change="changeAnhBia"
            />
          </v-col>
          <v-col cols="12" class="pt-2 pb-1 d-flex">
            <span class="title-trangcanhan">{{ language.gioiThieuBanThan }}</span>
          </v-col>
          <v-col cols="12" class="py-2 d-flex justify-center">
            <v-card flat width="390">
              <v-textarea
                v-model="taiKhoan.tieuSuCaNhan"
                :placeholder="language.vietGioiThieu"
                outlined
                auto-grow
                rows="1"
                hide-details
              ></v-textarea>
            </v-card>
          </v-col>
          <v-col cols="12" class="pt-5 pb-1 d-flex">
            <span class="title-trangcanhan">{{ language.bietDanhCuaToi }}</span>
          </v-col>
          <v-col cols="12" class="py-2 d-flex justify-center">
            <v-card flat width="300">
              <v-text-field
                v-model="taiKhoan.bietDanh"
                :placeholder="language.hauDat1BietDanhNaoDo"
                outlined
                hide-details
              ></v-text-field>
            </v-card>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="pa-4">
        <v-btn
          block
          large
          color="#E7F3FF"
          class="primary--text"
          style="box-shadow: none"
          @click.native="save"
        >
          <span style="font-size: 16px; font-weight: bold"
            >{{ language.capNhat }}</span
          >
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import FileUploadApi from "@/apiResources/FileUploadApi";
import { TaiKhoanMXHDTO } from "../../models/TaiKhoanMXHDTO";
import { BaiVietMXHDTO } from "../../models/BaiVietMXHDTO";
import BaiVietMXHApi from "../../apiResources/BaiVietMXHApi";
import TaiKhoanMXHApi from "../../apiResources/TaiKhoanMXHApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalEditTrangCaNhan,
      isUpdate: false,
      dialog: false,
      loading: false,
      loadingAnhBaiViet: false,
      taiKhoan: {} as TaiKhoanMXHDTO,
      baiVietMXH: {} as BaiVietMXHDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(id: number) {
      this.dialog = true;
      this.getTaiKhoanById(id);
    },
    getTaiKhoanById(id: number) {
      TaiKhoanMXHApi.getTaiKhoanMXHById(id)
        .then((res) => {
          this.taiKhoan = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save(): void {
      this.loading = true;
      TaiKhoanMXHApi.updateTaiKhoanMXH(this.taiKhoan.id, this.taiKhoan)
        .then((res) => {
          this.loading = false;
          this.$snotify.success(this.language.thatBai2);
          this.dialog = false;
          this.$emit("updated", this.taiKhoan.tenTaiKhoan);
          this.$emit("updated1");
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai3);
        });
    },
    changePhoto(): void {
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          Vue.set(this.taiKhoan, "linkAnhDaiDien", res.key);
          // this.taiKhoan.linkAnhDaiDien = res.key;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai4);
        });
    },
    changeAnhBia(): void {
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile1") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          Vue.set(this.taiKhoan, "linkAnhBia", res.key);
          // this.taiKhoan.linkAnhBia = res.key;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai5);
        });
    },
    checkWidth() {
      if (window.outerWidth <= 700) return true;
      else return false;
    },
  },
});
</script>
<style>
.title-trangcanhan {
  color: #050505;
  font: bold 20px Helvetica, Arial, sans-serif;
}
.a-title-trangcanhan {
  font-size: 16px;
  padding-top: 2px;
}
</style>
