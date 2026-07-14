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
        :title="isUpdate ? language.capNhat:language.themMoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-5 py-1">
        <v-row class="wrapper-filters">
          <v-col cols="12" class="pb-0">
            <span class="q-input-label">{{ language.tenKhoCauHoi }}</span>
            <v-text-field
              v-model="khoCauHoi.tenKhoCauHoi"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.tenKhoCauHoi, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenKhoCauHoi"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{language.kyHieuKho}}</span>
            <v-text-field
              v-model="khoCauHoi.kyHieuKho"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.kyHieuKho, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.kyHieuKho"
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
          >{{ isUpdate ? language.capNhat :language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { KhoCauHoiDTO } from "../../models/TestOnline/KhoCauHoiDTO";
import KhoCauHoiApi from "../../apiResources/KhoCauHoiApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.themSuaKhoCauHoi,
      isUpdate: false,
      dialog: false,
      khoCauHoi: {} as KhoCauHoiDTO,
      loading: false,
    };
  },
  methods: {
    show(isUpdate: boolean, khoCauHoiId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getKhoCauHoiById(khoCauHoiId);
      } else {
        this.khoCauHoi = {} as KhoCauHoiDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getKhoCauHoiById(khoCauHoiId: number) {
      this.loading = true;
      KhoCauHoiApi.getKhoCauHoiById(khoCauHoiId)
        .then((res) => {
          this.khoCauHoi = res;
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
            KhoCauHoiApi.updateKhoCauHoi(this.khoCauHoi.id, this.khoCauHoi)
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
            KhoCauHoiApi.createKhoCauHoi(this.khoCauHoi)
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
  },
});
</script>
