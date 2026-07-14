<template>
  <v-dialog
    v-model="dialog"
    max-width="700"
    :fullscreen="checkWidth()"
    transition="dialog-bottom-transition"
    persistent
    scrollable
    :retain-focus="false"
  >
    <v-card>
      <v-card-title
        class="px-3 py-0"
        style="background-color: #f5f6f7; font-size: 14px"
      >
        {{ isUpdate ? language.chinhSuaBaiViet : language.taoBaiViet }}
        <v-spacer></v-spacer>
        <v-btn class="ma-0" small @click.native="dialog = false" icon>
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-divider></v-divider>
      <v-card-text class="px-5 py-0 pb-0">
        <v-form v-model="valid" scope="frmTaoBaiViet">
          <v-row>
            <v-col cols="12" md="7" class="pb-0 pr-2 pr-md-0">
              <v-text-field
                solo
                flat
                height="42"
                v-model="baiViet.tieuDe"
                :placeholder="language.tieuDe"
                :error-messages="
                  errors.collect(language.tieuDe, 'frmTaoBaiViet')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoBaiViet"
                :data-vv-name="language.tieuDe"
                clearable
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="5" class="pb-0 pr-2" v-if="!laHocVien">
              <v-autocomplete
                solo
                flat
                v-model="baiViet.mucThongTinId"
                :items="dsMucThongTin"
                item-text="tenMuc"
                item-value="id"
                :placeholder="language.chonChuDe"
                :error-messages="
                  errors.collect(language.chuDe, 'frmTaoBaiViet')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoBaiViet"
                :data-vv-name="language.chuDe"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" md="5" class="pb-1 pr-2" v-if="laHocVien">
              <v-autocomplete
                solo
                flat
                v-model="baiViet.mucThongTinId"
                :items="dsMucThongTinHocVien"
                item-text="tenMuc"
                item-value="id"
                :placeholder="language.chonChuDe"
                :error-messages="
                  errors.collect(language.chuDe, 'frmTaoBaiViet')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoBaiViet"
                :data-vv-name="language.chuDe"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" md="5" v-if="!laHocVien" class="pt-1 pb-2">
              <v-switch
                class="mt-n2"
                v-model="baiViet.laThongBao"
                :label="language.themVaoThongBao"
                hide-details
              ></v-switch>
            </v-col>
            <v-col cols="12" md="5" v-if="!laHocVien" class="pt-md-1 pb-2">
              <v-switch
                class="mt-n2"
                v-model="baiViet.laNoiBat"
                :label="language.themVaoDangChuY"
                hide-details
              ></v-switch>
            </v-col>
            <v-col cols="12" md="4" v-if="baiViet.metaImage">
              <v-img
                width="200"
                height="200"
                class="grey lighten-3"
                :src="
                  baiViet.metaImage
                    ? HOST + '/api/fileupload/download/' + baiViet.metaImage
                    : ''
                "
                aspect-ratio="0.5"
                contain
              ></v-img>
            </v-col>
            <v-col cols="12" md="4" v-if="baiViet.linkYoutube">
              <iframe
                width="700"
                height="400"
                :src="`https://www.youtube.com/embed/` + baiViet.linkYoutube"
                title="YouTube video player"
                frameborder="0"
                allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
                allowfullscreen
              ></iframe>
            </v-col>
            <v-col cols="12" md="4" v-if="loadingAnhBaiViet">
              <div
                class="d-flex justify-center align-center"
                style="width: 200px; height: 200px; border: 1px solid #c4c4c4"
              >
                <v-progress-circular
                  size="26"
                  indeterminate
                  color="grey"
                ></v-progress-circular>
              </div>
            </v-col>
            <input
              type="file"
              accept="image/*"
              style="display: none"
              ref="inpFile"
              id="inpFile"
              @change="changePhoto"
            />
            <v-col cols="12" class="pr-2">
              <v-ckeditor
                label="Nội dung"
                :config="editorConfig"
                :error-messages="
                  errors.collect(language.noiDung, 'frmTaoBaiViet')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoBaiViet"
                :data-vv-name="language.noiDung"
                v-model="baiViet.noiDung"
              ></v-ckeditor>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-divider class="grey lighten-2 ml-5 mr-6"></v-divider>
      <v-card-actions class="pr-2 pl-1 py-0">
        <v-card width="100%" class="d-flex align-center" height="48" flat>
          <v-card-text class="d-flex">
            <span class="them-vao-bv">{{ language.themAnhVaoBaiViet }}</span>
            <v-spacer></v-spacer>
            <v-btn
              class="px-5"
              rounded
              height="32"
              width="120"
              color="#EBEDF0"
              style="box-shadow: none"
              :loading="loadingAnhBaiViet"
              @click="handleSetMetaImage"
            >
              <v-icon size="20" left>mdi-instagram</v-icon>{{ language.anh }}
            </v-btn>
          </v-card-text>
        </v-card>
      </v-card-actions>
      <v-card-actions class="pr-2 pl-1 py-0">
        <v-card width="100%" class="d-flex align-center" height="48" flat>
          <v-card-text class="d-flex">
            <span class="them-vao-bv">{{ language.themVideo }}</span>
            <v-spacer></v-spacer>
            <v-btn
              class="px-5"
              rounded
              height="32"
              width="120"
              color="#EBEDF0"
              style="box-shadow: none"
              :loading="loadingAnhBaiViet"
              @click="dialog2 = true"
            >
              <v-icon size="20" left>mdi-youtube</v-icon>Video
            </v-btn>
          </v-card-text>
        </v-card>
      </v-card-actions>
      <v-card-actions class="pt-2 pb-4 px-5">
        <v-spacer></v-spacer>
        <v-btn
          :disabled="baiViet.noiDung === ''"
          block
          height="30"
          :color="baiViet.metaImage ? '#4267B2' : 'blue'"
          class="white--text"
          style="box-shadow: none"
          @click="save"
          >{{ isUpdate ? language.capNhat : language.dang }}</v-btn
        >
      </v-card-actions>
    </v-card>
    <v-dialog v-model="dialogThongBao" max-width="350px">
      <v-card elevation="0">
        <v-alert class="mb-0" type="info"
          >{{ language.traLoi }}</v-alert
        >
      </v-card>
    </v-dialog>
    <v-dialog
      v-model="dialog2"
      max-width="700"
      transition="dialog-bottom-transition"
      persistent
      scrollable
      :retain-focus="false"
    >
      <v-card>
        <v-card-title
          class="px-3 py-0"
          style="background-color: #f5f6f7; font-size: 14px"
        >
          Link Video youtube
          <v-spacer></v-spacer>
          <v-btn class="ma-0" small @click.native="dialog2 = false" icon>
            <v-icon>close</v-icon>
          </v-btn>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text class="px-5 py-0 pb-0">
          <v-row>
            <v-col cols="12" md="12" class="pb-0 pr-md-0">
              <v-text-field
                solo
                flat
                height="42"
                v-model="linkYoutube"
                placeholder="Link youtube"
              ></v-text-field>
            </v-col>
          </v-row>
        </v-card-text>
        <v-divider class="grey lighten-2 ml-5 mr-6"></v-divider>
        <v-card-actions class="pt-2 pb-4 px-5">
          <v-spacer></v-spacer>
          <v-btn
            block
            height="30"
            :color="baiViet.metaImage ? '#4267B2' : 'blue'"
            class="white--text"
            style="box-shadow: none"
            @click="handleSetLinkYoutube"
            >{{ language.dongY }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import FileUploadApi from "@/apiResources/FileUploadApi";
import MucThongTinApi, {
  GetMucThongTinParams,
} from "@/apiResources/MucThongTinApi";
import { MucThongTinDTO } from "../../models/MucThongTinDTO";
import { ThongTinDTO } from "../../models/ThongTinDTO";
import ThongTinApi from "../../apiResources/ThongTinApi";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalTaoBaiViet,
      loadingAnhBaiViet: false,
      laHocVien: true as boolean,
      isUpdate: false,
      dialog: false,
      loading: false,
      dialogThongBao: false,
      valid: false,
      baiViet: {} as ThongTinDTO,
      dsMucThongTin: [] as MucThongTinDTO[],
      dsMucThongTinHocVien: [] as MucThongTinDTO[],
      editorConfig: {
        height: "500",
        language: "vi",
        toolbarGroups: [
          { name: "document", groups: ["mode"] },
          { name: "clipboard", groups: ["clipboard", "undo"] },
          { name: "basicstyles", groups: ["basicstyles"] },
          { name: "colors" },
          {
            name: "paragraph",
            groups: ["list", "indent", "blocks", "align", "bidi"],
          },
          { name: "tools", groups: ["tools"] },
          { name: "insert", groups: ["insert"] },
          { name: "styles" },
        ],
        removeButtons:
          "Flash,SpecialChar,Iframe,Table,CreateDiv,Language,BidiLtr,BidiRtl,Save,NewPage,Preview,Print,Templates,ShowBlocks",
      },
      dialog2: false,
      linkYoutube: "",
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    getMucThongTin(): void {
      MucThongTinApi.getMucThongTin({ itemsPerPage: -1 })
        .then((res) => {
          this.dsMucThongTin = res.data;
          if (this.dsMucThongTin.length != 0) {
            this.dsMucThongTinHocVien = this.dsMucThongTin.filter(
              (x) => x.isPublicCreate === true
            );
          }
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    hide() {
      this.dialogThongBao = false;
    },
    getThongTinID(id: number) {
      ThongTinApi.getThongTinById(id)
        .then((res) => {
          this.baiViet = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    handleSetLinkYoutube() {
      this.baiViet.linkYoutube = this.linkYoutube;
      this.baiViet.metaImage = "";
      this.dialog2 = false;
    },
    handleSetMetaImage() {
      // @ts-ignore
      this.$refs.inpFile.click();
      this.baiViet.linkYoutube = "";
    },
    show(isUpdate: boolean, item: any, laHocVien: boolean) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.laHocVien = laHocVien;
      this.getMucThongTin();
      this.baiViet = item;
      if (isUpdate) {
        this.getThongTinID(item.id);
      }
    },
    save(): void {
      this.$validator.validateAll("frmTaoBaiViet").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            ThongTinApi.updateThongTin(this.baiViet.id, this.baiViet)
              .then((res) => {
                this.baiViet = res;
                this.loading = false;
                this.$snotify.success(this.language.thatBai3);
                this.dialog = false;
                this.linkYoutube = "";
                this.$emit("update", this.baiViet);
                this.$emit("updateThongTinNoiBat");
                this.$emit("updateThongBao");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai4);
              });
          } else {
            ThongTinApi.createThongTin(this.baiViet)
              .then((res) => {
                this.baiViet = res;
                this.loading = false;
                this.$snotify.success(this.language.thatBai5);
                this.dialog = false;
                this.linkYoutube = "";
                this.$emit("create");
                this.$emit("updateThongTinNoiBat");
                this.$emit("updateThongBao");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai6);
              });
          }
        } else {
          this.$snotify.error(this.language.thatBai7);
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
          Vue.set(this.baiViet, "metaImage", res.key);
          // this.baiViet.metaImage = res.key;
          this.loadingAnhBaiViet = false;
        })
        .catch((res) => {
          this.loadingAnhBaiViet = false;
          this.$snotify.error(this.language.thatBai8);
        });
    },
    checkWidth() {
      if (window.outerWidth <= 700) return true;
      else return false;
    },
    showModalLinkYoutube(isUpdate: boolean, item: any, index: number) {
      // this.indexUpdate = index;
      (this.$refs.modalLinkYoutube as any).show(isUpdate, item, this.laHocVien);
    },
  },
});
</script>
<style scoped>
.v-divider {
  background-color: #e9ebee;
}
</style>
