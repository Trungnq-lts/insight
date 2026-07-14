<template>
  <v-dialog
    v-model="dialog"
    max-width="420"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title :title="language.diemDanh" @click="hide"></q-card-title>
      <v-card-text class="pa-5">
        <v-row>
          <v-col cols="12" class="py-0">
            <span class="q-input-label">{{ language.trangThaiDiemDanh }}</span>
            <v-radio-group
              v-model="diemDanhModel.trangThaiDiemDanh"
              row
              class="mt-0"
              :error-messages="
                errors.collect(language.trangThaiDiemDanh, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.trangThaiDiemDanh"
              color="#50b5ff"
            >
              <v-radio
                on-icon="$checkboxOn"
                off-icon="$checkboxOff"
                :label="language.daDen"
                :value="1"
              ></v-radio>
              <v-radio
                on-icon="$checkboxOn"
                off-icon="$checkboxOff"
                :label="language.xinNghi"
                :value="3"
              ></v-radio>
            </v-radio-group>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1 wrapper-filters">
            <template v-if="diemDanhModel.trangThaiDiemDanh !== 3">
              <div class="mb-5">
                <span class="q-input-label">{{
                  language.thoiGianDiemDanh
                }}</span>
                <v-datetimepicker
                  :error-messages="
                    errors.collect(language.thoiGianDiemDanh, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.thoiGianDiemDanh"
                  v-model="diemDanhModel.thoiGianDiemDanh"
                  solo
                  flat
                  dense
                  class="datepicker-input"
                  hide-details
                ></v-datetimepicker>
              </div>
              <div>
                <span class="q-input-label">{{ language.ghiChu }}</span>
                <v-textarea
                  v-model="diemDanhModel.ghiChu"
                  rows="3"
                  auto-grow
                  class="custom-textarea mt-0"
                  solo
                  flat
                  dense
                  hide-details
                ></v-textarea>
              </div>
              <div v-if="diemDanhModel.linkAnhChungNhan" class="mt-4">
                <span class="q-input-label">{{ language.anhChungNhan }}</span>
                <v-img
                  :src="
                    HOST +
                    '/api/fileupload/download/' +
                    diemDanhModel.linkAnhChungNhan
                  "
                ></v-img>
              </div>
            </template>
            <template v-else>
              <span class="q-input-label">{{ language.lyDoNghiHoc }}</span>
              <v-textarea
                v-model="diemDanhModel.lyDoNghi"
                rows="3"
                :error-messages="
                  errors.collect(language.lyDoNghiHoc, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.lyDoNghiHoc"
                auto-grow
                class="custom-textarea mt-0"
                solo
                flat
                dense
                hide-details
              ></v-textarea>
            </template>
            <div></div>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="pa-5 pt-0">
        <v-spacer></v-spacer>
        <v-btn
          class="bg-gradient--lightblue px-4"
          depressed
          dark
          @click="$refs.inpFileUpload.click()"
          :loading="loading"
          >{{ language.themAnh }}</v-btn
        >
        <v-btn
          class="bg-gradient--lightblue"
          depressed
          dark
          @click.native="save"
          :loading="loading"
          >{{ language.luu }}</v-btn
        >
      </v-card-actions>
      <input
        type="file"
        accept="image/*"
        style="display: none"
        ref="inpFileUpload"
        id="inpFileUpload"
        @change="uploadAnhChungNhan"
      />
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import FileUploadApi from "@/apiResources/FileUploadApi";
import { LichHocDTO } from "@/models/LichHocDTO";
import { DiemDanhHocVienDTO } from "@/models/DiemDanhHocVienDTO";
import HocVienApi from "@/apiResources/HocVienApi";
import { TrangThaiDiemDanh } from "@/models/TrangThaiDiemDanh";

export default Vue.extend({
  data() {
    return {
      language: this.$store.state.language().component.diemDanhHocVien2,
      valid: false,
      dialog: false,
      isUpdate: false,
      loading: false,
      lichHocSelected: {} as LichHocDTO,
      diemDanhModel: {} as DiemDanhHocVienDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  computed: {
    getUserOnlines(): any[] {
      return this.$store.state.userOnlines;
    },
    myProfile(): any {
      return this.$store.state.user.Profile;
    },
  },
  methods: {
    show(lichHoc: LichHocDTO) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.lichHocSelected = lichHoc;
      if (lichHoc.diemDanhHocVien.length > 0) {
        this.diemDanhModel = Object.assign({}, lichHoc.diemDanhHocVien[0]);
        if (this.diemDanhModel.trangThaiDiemDanh === TrangThaiDiemDanh.MUON)
          this.diemDanhModel.trangThaiDiemDanh = TrangThaiDiemDanh.DUNG_GIO;
      } else
        this.diemDanhModel = {
          lichHocId: lichHoc.id,
          caHoc: lichHoc.ca,
          trangThaiDiemDanh: TrangThaiDiemDanh.DUNG_GIO,
          thoiGianDiemDanh: this.$moment().format(),
        } as DiemDanhHocVienDTO;
    },
    hide() {
      this.dialog = false;
    },
    hocVienSelectedIsOnline() {
      return (
        this.getUserOnlines &&
        this.getUserOnlines.findIndex(
          (x) => x.id === this.lichHocSelected.hocVienId
        ) !== -1
      );
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (!this.hocVienSelectedIsOnline()) {
            if (this.lichHocSelected.hocVienId !== this.myProfile.UserId) {
              this.$set(this.diemDanhModel, "isOnline", true);
              HocVienApi.diemDanhHocVienAsync(this.diemDanhModel)
                .then((res) => {
                  if (res) {
                    this.$snotify.success(this.language.thatBai1);
                    this.$emit("updated");
                    this.hide();
                  } else this.$snotify.error(this.language.thatBai2);
                })
                .catch((res) => {
                  this.$snotify.error(this.language.thatBai3);
                });
            } else {
              this.$snotify.error(this.language.thatBai4);
              this.hide();
            }
          } else {
            this.$snotify.error(this.language.thatBai5);
            this.hide();
          }
        } else {
          this.$snotify.error(this.language.thatBai6);
        }
      });
    },
    uploadAnhChungNhan(): void {
      const formData = new FormData();
      const image = (document.getElementById("inpFileUpload") as any).value;
      if (
        image
          .toLowerCase()
          .match(
            /(\.jpg|\.png|\.JPG|\.PNG|\.jpeg|\.JPEG|\.svg|\.SVG|\.gif|\.GIF)$/
          )
      ) {
        let inpFileUpload = document.querySelector("#inpFileUpload") as any;
        if (inpFileUpload.files[0].size > 1024 * 1024 * 20) {
          this.$snotify.error(this.language.thatBai7);
        } else {
          formData.append("img", inpFileUpload.files[0]);
          inpFileUpload.value = null;
          this.loading = true;
          FileUploadApi.upload(formData)
            .then((res) => {
              this.$set(this.diemDanhModel, "linkAnhChungNhan", res.key);
              this.loading = false;
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(this.language.thatBai8);
            });
        }
      } else {
        this.$snotify.error(this.language.thatBai9);
      }
    },
  },
});
</script>
