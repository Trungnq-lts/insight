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
            <span class="q-input-label">{{ language.tenMucThongTin }}</span>
            <v-text-field
              v-model="mucThongTin.tenMuc"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tenMucThongTin, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenMucThongTin"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">Icon</span>
            <v-text-field
              v-model="mucThongTin.icon"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect('Icon', 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              data-vv-name="Icon"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <v-checkbox
              class="mt-0"
              color="blue"
              v-model="mucThongTin.isPublicCreate"
              :label="language.des"
            ></v-checkbox>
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
import { MucThongTinDTO } from "../../models/MucThongTinDTO";
import MucThongTinApi from "../../apiResources/MucThongTinApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaMucThongTin,
      isUpdate: false,
      dialog: false,
      mucThongTin: {} as MucThongTinDTO,
      loading: false,
    };
  },
  methods: {
    show(isUpdate: boolean, mucThongTinId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getMucThongTinById(mucThongTinId);
      } else {
        this.mucThongTin = {} as MucThongTinDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getMucThongTinById(mucThongTinId: number) {
      this.loading = true;
      MucThongTinApi.getMucThongTinById(mucThongTinId)
        .then((res) => {
          this.mucThongTin = res;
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
            MucThongTinApi.updateMucThongTin(
              this.mucThongTin.id,
              this.mucThongTin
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
            MucThongTinApi.createMucThongTin(this.mucThongTin)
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
