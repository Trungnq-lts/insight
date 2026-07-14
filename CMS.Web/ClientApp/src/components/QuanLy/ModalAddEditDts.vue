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
            <span class="q-input-label">{{ language.tenDotTuyenSinh }}</span>
            <v-text-field
              v-model="dotTuyenSinh.tenDotTuyenSinh"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tenDotTuyenSinh, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenDotTuyenSinh"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="mt-n1 py-0">
            <span class="q-input-label">{{ language.tuNgay }}</span>
            <v-datepicker
              v-model="dotTuyenSinh.tuNgay"
              :error-messages="errors.collect(language.tuNgay, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tuNgay"
              class="datepicker-input"
              solo
              flat
              dense
            ></v-datepicker>
          </v-col>
          <v-col cols="12" class="mt-n1 py-0">
            <span class="q-input-label">{{ language.denNgay }}</span>
            <v-datepicker
              v-model="dotTuyenSinh.denNgay"
              :error-messages="errors.collect(language.denNgay, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.denNgay"
              class="datepicker-input"
              solo
              flat
              dense
            ></v-datepicker>
          </v-col>
          <v-col cols="12" class="mt-n1 pt-0">
            <div style="font-size: 16px">
              <b>{{ language.chuY }}</b
              >{{ language.des }}
            </div>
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
import { DotTuyenSinhDTO } from "../../models/DotTuyenSinhDTO";
import DotTuyenSinhApi from "../../apiResources/DotTuyenSinhApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalAddedit,
      isUpdate: false,
      dialog: false,
      dotTuyenSinh: {} as DotTuyenSinhDTO,
      loading: false,
    };
  },
  methods: {
    show(isUpdate: boolean, dotTuyenSinhId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getDotTuyenSinhById(dotTuyenSinhId);
      } else {
        this.dotTuyenSinh = {} as DotTuyenSinhDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getDotTuyenSinhById(dotTuyenSinhId: number) {
      this.loading = true;
      DotTuyenSinhApi.getDotTuyenSinhById(dotTuyenSinhId)
        .then((res) => {
          this.dotTuyenSinh = res;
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
            DotTuyenSinhApi.updateDotTuyenSinh(
              this.dotTuyenSinh.id,
              this.dotTuyenSinh
            )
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
            DotTuyenSinhApi.createDotTuyenSinh(this.dotTuyenSinh)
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
