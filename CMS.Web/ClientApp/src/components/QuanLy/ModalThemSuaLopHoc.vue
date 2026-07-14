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
            <span class="q-input-label">{{ language.tenLopHoc }}</span>
            <v-text-field
              v-model="lopHoc.tenLopHoc"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.tenLopHoc, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenLopHoc"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.troGiang }}</span>
            <v-autocomplete
              v-model="lopHoc.troGiangId"
              :items="troGiangs"
              item-text="hoTen"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tenTroGiang, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenTroGiang"
              class="mt-0"
            ></v-autocomplete>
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
import { LopHocDTO } from "../../models/LopHocDTO";
import LopHocApi from "../../apiResources/LopHocApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import HocVienApi, { GetHocVienParams } from "@/apiResources/HocVienApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaLopHoc,
      isUpdate: false,
      dialog: false,
      lopHoc: {} as LopHocDTO,
      loading: false,
      troGiangs: [] as HocVienDTO[],
    };
  },
  methods: {
    show(isUpdate: boolean, lopHocId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.getDSHocVien();
      if (isUpdate) {
        this.getLopHocById(lopHocId);
      } else {
        this.lopHoc = {} as LopHocDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getLopHocById(lopHocId: number) {
      this.loading = true;
      LopHocApi.getLopHocById(lopHocId)
        .then((res) => {
          this.lopHoc = res;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDSHocVien() {
      HocVienApi.getHocVien({ itemsPerPage: -1 } as GetHocVienParams)
        .then((res) => {
          this.troGiangs = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            LopHocApi.updateLopHoc(this.lopHoc.id, this.lopHoc)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai3);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai4);
              });
          } else {
            this.loading = true;
            LopHocApi.createLopHoc(this.lopHoc)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai5);
                this.$emit("updated");
                this.hide();
              })
              .catch((err) => {
                this.loading = false;
                if (err.response && err.response.data) {
                  this.$snotify.error(err.response.data.join(". "));
                } else {
                  this.$snotify.error(this.language.thatBai6);
                }
              });
          }
        }
      });
    },
  },
});
</script>
