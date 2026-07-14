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
        :title="isUpdate ? language.capNhat : language.themMoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-5 py-1" style="background-color: #f8f8f8">
        <v-row class="wrapper-filters">
          <v-col cols="12" md="8" class="pb-0">
            <template v-if="$vuetify.breakpoint.smAndDown">
              <div class="d-flex justify-center mt-2">
                <v-avatar size="160" class="avatar-border q-card-shadow white">
                  <v-img
                    :src="
                      trungTam.linkAnhDaiDien
                        ? HOST +
                          '/api/fileupload/download/' +
                          trungTam.linkAnhDaiDien
                        : '/static/img/default-avatar.png'
                    "
                  ></v-img>
                </v-avatar>
              </div>
              <div class="d-flex justify-center my-4">
                <input
                  type="file"
                  accept="image/*"
                  style="display: none"
                  ref="inpFile"
                  id="inpFile"
                  @change="changePhoto"
                />
                <v-btn
                  height="39"
                  depressed
                  dark
                  :loading="loading"
                  class="bg-gradient--lightblue rounded-lg mb-1"
                  @click="$refs.inpFile.click()"
                >
                  {{
                    trungTam.linkAnhDaiDien
                      ? language.thayDoiAnh
                      : language.themAnh
                  }}
                </v-btn>
              </div>
            </template>
            <v-row>
              <v-col cols="12" class="py-0">
                <span class="q-input-label">{{ language.tenTrungTam }}</span>
                <v-text-field
                  v-model="trungTam.tenTrungTam"
                  class="mt-0"
                  solo
                  flat
                  dense
                  :error-messages="
                    errors.collect(language.tenTrungTam, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.tenTrungTam"
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">{{ language.linhVuc }}</span>
                <v-text-field
                  v-model="trungTam.moTaNganhNghe"
                  class="mt-0"
                  solo
                  flat
                  dense
                  :error-messages="
                    errors.collect(language.linhVuc, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.linhVuc"
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">{{ language.soDienThoai }}</span>
                <v-text-field
                  v-model="trungTam.soDienThoai"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">{{ language.diaChi }}</span>
                <v-text-field
                  v-model="trungTam.diaChi"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">{{ language.gioiThieu }}</span>
                <v-textarea
                  v-model="trungTam.gioiThieu"
                  class="mt-0 custom-textarea"
                  solo
                  flat
                  dense
                  :error-messages="
                    errors.collect(language.gioiThieu, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.gioiThieu"
                  rows="10"
                ></v-textarea>
              </v-col>
            </v-row>
          </v-col>
          <v-col cols="12" md="4" class="pb-0">
            <template v-if="$vuetify.breakpoint.mdAndUp">
              <div class="d-flex justify-center mt-2">
                <v-avatar size="160" class="avatar-border q-card-shadow white">
                  <v-img
                    :src="
                      trungTam.linkAnhDaiDien
                        ? HOST +
                          '/api/fileupload/download/' +
                          trungTam.linkAnhDaiDien
                        : '/static/img/default-avatar.png'
                    "
                  ></v-img>
                </v-avatar>
              </div>
              <div class="d-flex justify-center my-4">
                <input
                  type="file"
                  accept="image/*"
                  style="display: none"
                  ref="inpFile"
                  id="inpFile"
                  @change="changePhoto"
                />
                <v-btn
                  height="39"
                  depressed
                  dark
                  :loading="loading"
                  class="bg-gradient--lightblue rounded-lg mb-1"
                  @click="$refs.inpFile.click()"
                >
                  {{
                    trungTam.linkAnhDaiDien
                      ? language.thayDoiAnh
                      : language.themAnh
                  }}
                </v-btn>
              </div>
            </template>
            <v-row>
              <v-col cols="12" class="py-0 mt-n1 mt-md-0">
                <span class="q-input-label">Link FaceBook</span>
                <v-text-field
                  v-model="trungTam.linkFaceBook"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">Link Skype</span>
                <v-text-field
                  v-model="trungTam.linkSkype"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">Link Youtube</span>
                <v-text-field
                  v-model="trungTam.linkYoutube"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">Link Website</span>
                <v-text-field
                  v-model="trungTam.linkWebsite"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n1">
                <span class="q-input-label">{{ language.linkKhac }}</span>
                <v-text-field
                  v-model="trungTam.linkKhac"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-text-field>
              </v-col>
            </v-row>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-5 pb-5 pt-0">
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
import { TrungTamDTO } from "../../models/TrungTamDTO";
import TrungTamApi from "../../apiResources/TrungTamApi";
import FileUploadApi from "@/apiResources/FileUploadApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalAddEditTrungTam,
      isUpdate: false,
      dialog: false,
      trungTam: {} as TrungTamDTO,
      loading: false,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(isUpdate: boolean, trungTamId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getTrungTamById(trungTamId);
      } else {
        this.trungTam = {} as TrungTamDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getTrungTamById(trungTamId: number) {
      this.loading = true;
      TrungTamApi.getTrungTamById(trungTamId)
        .then((res) => {
          this.trungTam = res;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            TrungTamApi.updateTrungTam(this.trungTam.id, this.trungTam)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai2);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai3);
              });
          } else {
            this.loading = true;
            TrungTamApi.createTrungTam(this.trungTam)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.$emit("updated");
                this.hide();
              })
              .catch((err) => {
                this.loading = false;
                if (err.response && err.response.data) {
                  this.$snotify.error(err.response.data.join(". "));
                } else {
                  this.$snotify.error(this.language.thatBai5);
                }
              });
          }
        }
      });
    },
    changePhoto(): void {
      var formData = new FormData();
      let image = (document.getElementById("inpFile") as any).value;
      if (
        image
          .toLowerCase()
          .match(
            /(\.jpg|\.png|\.JPG|\.PNG|\.jpeg|\.JPEG|\.svg|\.SVG|\.gif|\.GIF)$/
          )
      ) {
        let inpFile = document.querySelector("#inpFile") as any;
        if (inpFile.files[0].size > 1024 * 1024) {
          this.$snotify.error(this.language.thatBai7);
        } else {
          formData.append("img", inpFile.files[0]);
          inpFile.value = null;
          FileUploadApi.upload(formData)
            .then((res) => {
              // this.trungTam.linkAnhDaiDien = res.key;
              this.$set(this.trungTam, "linkAnhDaiDien", res.key);
            })
            .catch((res) => {
              this.$snotify.error(this.language.thatBai6);
            });
        }
      } else {
        this.$snotify.error(this.language.thatBai8);
      }
    },
  },
});
</script>
