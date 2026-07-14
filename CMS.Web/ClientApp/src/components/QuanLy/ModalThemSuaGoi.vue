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
            <span class="q-input-label">{{ language.tenGoiChuongTrinh }}</span>
            <v-text-field
              v-model="goiChuongTrinh.tenGoiChuongTrinh"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tenGoiChuongTrinh, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenGoiChuongTrinh"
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
import { GoiChuongTrinhDTO } from "../../models/GoiChuongTrinhDTO";
import GoiChuongTrinhApi from "../../apiResources/GoiChuongTrinhApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaGoi,
      isUpdate: false,
      dialog: false,
      goiChuongTrinh: {} as GoiChuongTrinhDTO,
      loading: false,
    };
  },
  methods: {
    show(isUpdate: boolean, goiChuongTrinhId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getGoiChuongTrinhById(goiChuongTrinhId);
      } else {
        this.goiChuongTrinh = {} as GoiChuongTrinhDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getGoiChuongTrinhById(goiChuongTrinhId: number) {
      this.loading = true;
      GoiChuongTrinhApi.getGoiChuongTrinhById(goiChuongTrinhId)
        .then((res) => {
          this.goiChuongTrinh = res;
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
            GoiChuongTrinhApi.updateGoiChuongTrinh(
              this.goiChuongTrinh.id,
              this.goiChuongTrinh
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
            GoiChuongTrinhApi.createGoiChuongTrinh(this.goiChuongTrinh)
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
