<template>
  <v-dialog
    v-model="dialog"
    max-width="900"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title
        :title="`${isUpdate ? language.capNhat : language.themMoi} ${
          language.chiTietMon
        }`"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="pt-5 pb-0">
        <v-row class="wrapper-filters">
          <v-col md="6" cols="12" class="py-0 pr-md-1">
            <span class="q-input-label">{{ language.tenChiTietMon }}</span>
            <v-text-field
              v-model="chiTietMonHoc.tenChiTietMonHoc"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tenChiTietMon, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenChiTietMon"
            ></v-text-field>
          </v-col>
          <v-col md="6" cols="12" class="py-0 mt-n1 mt-md-0">
            <span class="q-input-label">{{ language.videoBaiGiang }}</span>
            <v-autocomplete
              v-model="chiTietMonHoc.videoBaiGiangId"
              :items="dsVideoBaiGiang"
              :placeholder="language.chonVideoChoHocPhan"
              item-text="tenVideo"
              item-value="id"
              class="mt-0"
              solo
              flat
              dense
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" md="3" class="py-0 mt-n1 pr-md-1">
            <span class="q-input-label">{{ language.soThuTu }}</span>
            <v-text-field
              v-model.number="chiTietMonHoc.soThuTuHoc"
              type="number"
              :error-messages="errors.collect(language.soThuTu, 'frmAddEdit')"
              v-validate="'required|min_value:0'"
              :min="0"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.soThuTu"
              class="mt-0"
              solo
              flat
              dense
            ></v-text-field>
          </v-col>
          <v-col cols="12" md="3" class="py-0 mt-n1 pr-md-1">
            <span class="q-input-label">{{ language.tongSoBaiLam }}</span>
            <v-text-field
              v-model.number="chiTietMonHoc.tongSoBaiTap"
              type="number"
              readonly
              class="mt-0"
              solo
              flat
              dense
            ></v-text-field>
          </v-col>
          <v-col cols="12" md="3" class="py-0 mt-n1 pr-md-1">
            <span class="q-input-label">{{ language.soBaiCanDat }}</span>
            <v-text-field
              v-model.number="chiTietMonHoc.soBaiCanDat"
              type="number"
              readonly
              class="mt-0"
              solo
              flat
              dense
            ></v-text-field>
          </v-col>
          <v-col cols="12" md="3" class="py-0">
            <v-checkbox
              v-model="chiTietMonHoc.trangThai"
              color="#1876f2"
              class="mt-0 mt-md-5"
              :label="language.hienThi"
            ></v-checkbox>
          </v-col>
          <v-col cols="12" class="py-0">
            <span class="q-input-label font-weight-bold">{{
              language.hocLieuLienQuan
            }}</span>
          </v-col>
          <v-col cols="12" class="py-0">
            <ul>
              <li
                v-for="(hocLieu, index) in dsHocLieu"
                :key="index"
                style="color: black"
              >
                <v-row>
                  <v-col cols="2">{{ hocLieu.tenLoai }}</v-col>
                  <v-col cols="10">
                    <div
                      v-if="
                        hocLieu.hocLieuChiTietMon &&
                        hocLieu.hocLieuChiTietMon.length > 0
                      "
                      style="margin: 0px 0px 0px 30px; padding-bottom: 10px"
                    >
                      <p style="margin-bottom: 0px">{{ language.tepCu }}</p>
                      <v-chip
                        class="ma-1"
                        v-for="(tenFile, idx) in hocLieu.hocLieuChiTietMon"
                        :key="idx"
                        >{{ tenFile.linkFile }}</v-chip
                      >
                    </div>

                    <v-file-input
                      v-model="hocLieu.files"
                      counter
                      :label="language.taiLenTep"
                      multiple
                      @change="addFile(hocLieu.files, hocLieu.id)"
                      :placeholder="language.chonTepMoi"
                      prepend-icon="mdi-paperclip"
                      :show-size="1000"
                      solo
                      dense
                      flat
                      class="mt-0"
                      hide-details
                    >
                      <template v-slot:selection="{ index, text }">
                        <v-chip
                          color="orange accent-4"
                          dark
                          outlined
                          close
                          label
                          @click:close="removeFile(hocLieu.files, index)"
                          >{{ text }}</v-chip
                        >
                      </template>
                    </v-file-input>
                  </v-col>
                </v-row>
              </li>
            </ul>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-5 pb-5 pt-3">
        <v-btn
          class="bg-gradient--lightblue"
          depressed
          dark
          block
          @click.native="save"
          :loading="loading"
          >{{ isUpdate ? language.capNhat : language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { ChiTietMonHocDTO } from "../../models/ChiTietMonHocDTO";
import { LoaiHocLieuDTO } from "../../models/LoaiHocLieuDTO";
import { HocLieuChiTietMonDTO } from "../../models/HocLieuChiTietMonDTO";
import { VideoBaiGiangDTO } from "../../models/VideoBaiGiangDTO";
import ChiTietMonHocApi, {
  GetChiTietMonHocParams,
} from "@/apiResources/ChiTietMonHocApi";
import VideoBaiGiangApi, {
  GetVideoBaiGiangParams,
} from "@/apiResources/VideoBaiGiangApi";
import FileUploadApi from "@/apiResources/FileUploadApi";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import LoaiHocLieuApi, {
  GetLoaiHocLieuParams,
} from "@/apiResources/LoaiHocLieuApi";
import { HTTP, HTTPDownload } from "../../HTTPServices";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.themSuaChiTietMonHoc,
      row: "all",
      isUpdate: false,
      dialog: false,
      loading: false,
      chiTietMonHoc: {} as ChiTietMonHocDTO,
      searchParamsChiTietMonHoc: { itemsPerPage: 10 } as GetChiTietMonHocParams,
      searchParamsMonHoc: { itemsPerPage: 10 } as GetMonHocParams,
      searchParamsLoaiHocLieu: { itemsPerPage: 0 } as GetLoaiHocLieuParams,
      searchParamsVideoBaiGiang: { itemsPerPage: 0 } as GetVideoBaiGiangParams,
      id: 0 as number,
      dsHocLieu: [] as LoaiHocLieuDTO[],
      rules: [
        (value: any) =>
          !value || value.size < 2000000 || this.$store.state.language().component.themSuaChiTietMonHoc.fileNho2mb,
      ],
      files: [],
      dsHocLieuChiTietMon: [] as HocLieuChiTietMonDTO[],
      HOST: process.env.VUE_APP_ROOT_API,
      dsVideoBaiGiang: [] as VideoBaiGiangDTO[],
    };
  },
  mounted() {},
  computed: {},
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, id: number, monId: number) {
      this.isUpdate = isUpdate;
      this.$validator.errors.clear();
      this.dialog = true;
      this.dsHocLieu = [] as LoaiHocLieuDTO[];
      this.dsHocLieuChiTietMon = [] as HocLieuChiTietMonDTO[];
      this.id = id;
      this.getDanhSachLoaiHocLieu(id);
      this.getDanhSachVideo();
      if (id > 0) {
        this.getChiTietMonHocID(id);
      } else {
        this.chiTietMonHoc = { trangThai: true } as ChiTietMonHocDTO;
        this.chiTietMonHoc.monHocId = monId;
      }
    },
    getDanhSachLoaiHocLieu(id: number) {
      if (this.isUpdate == true) this.searchParamsLoaiHocLieu.chiTietMonId = id;
      else this.searchParamsLoaiHocLieu.chiTietMonId = null as any;
      LoaiHocLieuApi.getLoaiHocLieu(this.searchParamsLoaiHocLieu).then(
        (res) => {
          for (let i = 0; i < res.data.length; i++) {
            this.dsHocLieu = res.data;
          }
        }
      );
    },
    getDanhSachVideo() {
      VideoBaiGiangApi.getVideoBaiGiang(this.searchParamsVideoBaiGiang).then(
        (res) => {
          this.dsVideoBaiGiang = res.data;
        }
      );
    },
    getChiTietMonHocID(id: number) {
      ChiTietMonHocApi.getChiTietMonHocById(id)
        .then((res) => {
          this.chiTietMonHoc = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    removeFile(item: any, index: number) {
      for (let i = 0; i < this.dsHocLieuChiTietMon.length; i++) {
        if (this.dsHocLieuChiTietMon[i].linkFile == item[index].key) {
          this.dsHocLieuChiTietMon.splice(i, 1);
          break;
        }
      }
      item.splice(index, 1);
    },
    addFile(dsfiles: any[], id: number): void {
      for (let i = 0; i < this.dsHocLieuChiTietMon.length; i++) {
        if (this.dsHocLieuChiTietMon[i].loaiHocLieuId == id) {
          this.dsHocLieuChiTietMon.splice(i, 1);
          i--;
        }
      }
      for (let j = 0; j < dsfiles.length; j++) {
        var formData = new FormData();
        let files = dsfiles[j];
        formData.append("file", files);
        FileUploadApi.uploadFile(formData)
          .then((res) => {
            var hocLieuCTM = {} as HocLieuChiTietMonDTO;
            hocLieuCTM.linkFile = res.key;
            hocLieuCTM.chiTietMonHocId = 0;
            hocLieuCTM.loaiHocLieuId = id;
            this.dsHocLieuChiTietMon.push(hocLieuCTM);
            dsfiles[j].key = res.key;
          })
          .catch((res) => {
            this.$snotify.error(this.language.thatBai2);
          });
      }
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.chiTietMonHoc.hocLieuChiTietMon = this.dsHocLieuChiTietMon;
          this.loading = true;
          if (this.isUpdate) {
            ChiTietMonHocApi.updateChiTietMonHoc(this.id, this.chiTietMonHoc)
              .then((res) => {
                this.chiTietMonHoc = res;
                this.loading = false;
                this.$snotify.success(this.language.thatBai3);
                this.isUpdate = true;
                this.hide();
                this.$emit("getLaiDsChiTietMon");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai4);
              });
          } else {
            ChiTietMonHocApi.createChiTietMonHoc(this.chiTietMonHoc)
              .then((res) => {
                this.chiTietMonHoc = res;
                this.isUpdate = true;
                this.loading = false;
                this.$snotify.success(this.language.thatBai5);
                this.hide();
                this.$emit("getLaiDsChiTietMon");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai6);
              });
          }
        }
      });
    },
  },
});
</script>
<style>
.theme--light.v-file-input .v-file-input__text--placeholder {
  padding-left: 5px;
}
</style>
