<template>
  <v-dialog
    v-model="dialog"
    max-width="520"
    hide-overlay
    :fullscreen="checkWidth()"
    transition="dialog-bottom-transition"
    scrollable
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
            {{ isUpdate ? language.chinhSuaBaiViet : language.taoBaiViet }}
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
      <v-card-title class="py-0 px-4">
        <v-list-item class="grow px-0">
          <v-list-item-avatar
            size="50"
            class="mr-2 mt-4 avaBinhLuan"
            v-if="taiKhoanCuaToi"
          >
            <v-img
              :src="
                taiKhoanCuaToi.linkAnhDaiDien
                  ? HOST +
                    '/api/fileupload/download/' +
                    taiKhoanCuaToi.linkAnhDaiDien
                  : '/static/img/default-avatar.png'
              "
            ></v-img>
          </v-list-item-avatar>
          <v-list-item-content>
            <v-list-item-title
              v-if="taiKhoanCuaToi.nhanVien"
              class="creatorContent"
              >{{
                taiKhoanCuaToi.nhanVien ? taiKhoanCuaToi.nhanVien.hoTen : ""
              }}</v-list-item-title
            >
            <v-list-item-title
              v-if="taiKhoanCuaToi.hocVien"
              class="creatorContent"
              >{{
                taiKhoanCuaToi.hocVien ? taiKhoanCuaToi.hocVien.hoTen : ""
              }}</v-list-item-title
            >
            <!-- <v-list-item-subtitle class="timeContent">Công khai</v-list-item-subtitle> -->
          </v-list-item-content>
        </v-list-item>
      </v-card-title>
      <v-card-text class="px-4 py-0">
        <v-form v-model="valid" scope="frmTaoBaiViet">
          <v-row>
            <v-col cols="12" class="py-3 box-noidung">
              <v-ckeditor
                :config="editorConfig"
                :error-messages="
                  errors.collect(language.noiDung, 'frmTaoBaiViet')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoBaiViet"
                :data-vv-name="language.noiDung"
                v-model="baiVietMXH.noiDung"
              ></v-ckeditor>
            </v-col>
            <!-- Phần ảnh bài viết -->
            <v-col cols="12" class="pr-md-1 py-4">
              <v-img
                height="auto"
                v-if="baiVietMXH.linkAnhBaiViet"
                class="anh-bai-viet"
                :src="
                  baiVietMXH.linkAnhBaiViet
                    ? HOST +
                      '/api/fileupload/download/' +
                      baiVietMXH.linkAnhBaiViet
                    : ''
                "
              ></v-img>
              <input
                type="file"
                accept="image/*"
                style="display: none"
                ref="inpFile"
                id="inpFile"
                @change="changePhoto"
              />
            </v-col>
            <!-- End Phần ảnh bài viết -->
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="px-4 py-0">
        <v-card
          width="100%"
          class="d-flex align-center"
          height="55"
          flat
          outlined
        >
          <v-card-text class="d-flex">
            <span class="them-vao-bv">{{ language.themVaoBaiViet }}</span>
            <v-spacer></v-spacer>
            <v-btn
              fab
              small
              color="#E4F0D5"
              style="box-shadow: none"
              :loading="loadingAnhBaiViet"
              @click="$refs.inpFile.click()"
            >
              <v-icon size="30" color="green">mdi-instagram</v-icon>
            </v-btn>
          </v-card-text>
        </v-card>
      </v-card-actions>
      <v-card-actions class="pa-4">
        <v-btn
          :disabled="baiVietMXH.noiDung === ''"
          block
          color="#1877F2"
          class="white--text"
          style="box-shadow: none"
          @click.native="save"
          >{{ isUpdate ? language.capNhat : language.dang }}</v-btn
        >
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
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.taoBaiVietMangXaHoi,
      laHocVien: true as boolean,
      isUpdate: false,
      dialog: false,
      loading: false,
      loadingAnhBaiViet: false,
      valid: false,
      editorConfig: {
        height: 300,
        language: "vi",
        toolbarGroups: [
          { name: "document", groups: ["mode"] },
          { name: "clipboard", groups: ["clipboard", "undo"] },
          { name: "basicstyles", groups: ["basicstyles"] },
          { name: "colors" },
          { name: "links", groups: ["links"] },
          {
            name: "paragraph",
            groups: ["list", "indent", "blocks", "align", "bidi"],
          },
          { name: "tools", groups: ["tools"] },
          { name: "insert", groups: ["insert"] },
          { name: "styles" },
        ],
        removeButtons:
          "Image,Flash,SpecialChar,Iframe,Table,CreateDiv,Language,BidiLtr,BidiRtl,Save,NewPage,Preview,Print,Templates,ShowBlocks,Anchor",
      },
      taiKhoanCuaToi: {} as TaiKhoanMXHDTO,
      baiVietMXH: {} as BaiVietMXHDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, item: any, taiKhoanCuaToi: TaiKhoanMXHDTO) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.taiKhoanCuaToi = taiKhoanCuaToi;
      this.baiVietMXH = item;
      if (isUpdate) {
        this.getBaiVietById(item.id);
      }
    },
    getBaiVietById(id: number) {
      BaiVietMXHApi.getBaiVietMXHById(id)
        .then((res) => {
          this.baiVietMXH = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layBaiVietThatBai);
        });
    },
    save(): void {
      this.$validator.validateAll("frmTaoBaiViet").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            BaiVietMXHApi.updateBaiVietMXH(this.baiVietMXH.id, this.baiVietMXH)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.capNhatBaiVietThanhCong);
                this.dialog = false;
                this.$emit("updated");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.capNhatBaiVietThatBai);
              });
          } else {
            BaiVietMXHApi.createBaiVietMXH(this.baiVietMXH)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.themMoiBaiVietThanhCong);
                this.dialog = false;
                this.$emit("updated");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.themMoiBaiVietThatBai);
              });
          }
        } else {
          this.$snotify.error(this.language.banChuaVietNoiDungGi);
        }
      });
    },
    changePhoto(): void {
      this.loadingAnhBaiViet = true;
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          Vue.set(this.baiVietMXH, "linkAnhBaiViet", res.key);
          this.loadingAnhBaiViet = false;
        })
        .catch((res) => {
          this.loadingAnhBaiViet = false;
          this.$snotify.error(this.language.uploadAnhThatBai);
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
.box-noidung .ckeditor .cke_chrome {
  border: none;
  box-shadow: none;
}
.box-noidung .ckeditor .cke_chrome .cke_inner .cke_top {
  background: none;
  border: none;
  padding: 0;
}
.box-noidung .ckeditor .cke_chrome .cke_inner .cke_bottom {
  display: none;
}
.anh-bai-viet {
  border-radius: 12px;
}
.them-vao-bv {
  color: #050505;
  font: 600 15px "Segoe UI Historic", "Segoe UI", Helvetica, Arial, sans-serif;
  align-self: center;
  margin-bottom: 2px;
}
.custom-toolbar .v-toolbar__content {
  height: 60px !important;
}
</style>
