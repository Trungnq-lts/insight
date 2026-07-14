<template>
    <v-dialog
      v-model="dialog"
      max-width="390"
      scrollable
      persistent
      :fullscreen="$vuetify.breakpoint.smAndDown"
    >
      <v-card>
        <q-card-title
          :title="isUpdate ? language.capNhat : language.themMoi"
          @click="dialog = false"
        ></q-card-title>
        <v-card-text class="px-5 py-1">
          <v-row class="wrapper-filters">
            <v-col cols="12" class="pb-0">
              <span class="q-input-label">{{ language.tenLoai }}</span>
              <v-text-field
                v-model="maNguon.tenLoai"
                class="mt-0"
                solo
                flat
                dense
                :error-messages="errors.collect(`${language.tenLoai}`, 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.tenLoai"
                :disabled="isUpdate && maNguon.tenLoai === 'Tiêu chuẩn'"
              ></v-text-field>
              <span class="q-input-label">{{ language.diemSo }}</span>
              <v-text-field
                v-model="maNguon.soDiem"
                class="mt-0"
                solo
                flat
                dense
                :error-messages="errors.collect(`${language.soDiem}`, 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.soDiem"
              ></v-text-field>
            </v-col>
          </v-row>
        </v-card-text>
        <v-card-actions class="px-4 pb-4 pt-0">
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
  import { ThuocTinhDanhGiaDTO } from "@/models/ThuocTinhDanhGiaDTO";
  import MaNguonApi from "@/apiResources/MaNguonApi";
  export default Vue.extend({
    components: {},
    data() {
      return {
        language: this.$store.state.language().component.danhGiaHocVien,
        isUpdate: false,
        dialog: false,
        maNguon: {} as ThuocTinhDanhGiaDTO,
        loading: false,
      };
    },
    methods: {
      show(isUpdate: boolean, maNguonId: any) {
        this.$validator.errors.clear();
        this.dialog = true;
        this.isUpdate = isUpdate;
        if (isUpdate) {
          this.getMaNguonById(maNguonId);
        } else {
          this.maNguon = {} as ThuocTinhDanhGiaDTO;
        }
      },
      hide() {
        this.dialog = false;
      },
      getMaNguonById(maNguonId: number) {
        this.loading = true;
        MaNguonApi.getMaNguonById(maNguonId)
          .then((res) => {
            this.maNguon = res;
            this.loading = false;
          })
          .catch((res) => {
            this.loading = false;
            this.$snotify.error(this.language.layThongTinThatBai);
          });
      },
      save() {
        this.$validator.validateAll("frmAddEdit").then((res) => {
          if (res) {
            this.maNguon.soDiem = Number.parseInt(this.maNguon.soDiem.toString())
            
            if (this.isUpdate) {
              this.loading = true;
              MaNguonApi.updateMaNguon(this.maNguon.id, this.maNguon)
                .then((res) => {
                  this.loading = false;
                  this.$snotify.success(this.language.capNhatThanhCong);
                  this.$emit("updated");
                  this.hide();
                })
                .catch((res) => {
                  this.loading = false;
                  this.$snotify.error(this.language.capNhatThatBai);
                });
            } else {
              this.loading = true;
              MaNguonApi.createMaNguon(this.maNguon)
                .then((res) => {
                  this.loading = false;
                  this.$snotify.success(this.language.themMoiThanhCong);
                  this.$emit("updated");
                  this.hide();
                })
                .catch((err) => {
                  this.loading = false;
                  if (err.response && err.response.data) {
                    this.$snotify.error(err.response.data.join(". "));
                  } else {
                    this.$snotify.error(this.language.themMoiThatBai);
                  }
                });
            }
          }
        });
      },
    },
  });
  </script>