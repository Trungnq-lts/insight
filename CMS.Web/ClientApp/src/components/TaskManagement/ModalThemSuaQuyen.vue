<template>
  <v-dialog v-model="dialog" max-width="800" scrollable persistent>
    <v-card>
      <v-card-title class="title primary py-1 px-2 white--text">
        <h3>{{ isUpdate ? language.capNhatVaiTro : language.themVaiTro }}</h3>
        <v-spacer></v-spacer>
        <v-btn
          class="white--text ma-0"
          small
          @click.native="dialog = false"
          icon
          dark
        >
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-card-text class="pt-4">
        <v-layout row wrap>
          <v-card-text class="px-6 py-4">
            <v-form v-model="valid" scope="frmAddEdit">
              <v-row>
                <v-col cols="12" md="12" class="py-1 pl-md-0">
                  <v-text-field
                    v-model="quyen.tenQuyen"
                    :label="language.tenVaiTro"
                    :error-messages="
                      errors.collect(language.tenVaiTro, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.tenVaiTro"
                  ></v-text-field>
                </v-col>
              </v-row>
            </v-form>
          </v-card-text>
        </v-layout>
      </v-card-text>
      <v-card-actions>
        <v-spacer></v-spacer>
        <v-btn class="primary" @click.native="save" :loading="loading">{{
          isUpdate ? language.capNhat : language.themMoi
        }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { DuAnDTO } from "../../models/TaskManagement/DuAnDTO";
import DuAnApi from "../../apiResources/TaskManagement/DuAnApi";
import { QuyenDTO } from "@/models/TaskManagement/QuyenDTO";
import QuyenApi, {
  GetQuyenParams,
} from "../../apiResources/TaskManagement/QuyenApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaQuyen,
      isUpdate: false,
      dialog: false,
      loading: false,
      locked: false,
      duAn: {} as DuAnDTO,
      valid: false,
      quyen: {} as QuyenDTO,
    };
  },
  methods: {
    show(isUpdate: boolean, item: any) {
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.quyen = item;
      if (isUpdate) {
        this.getQuyen(item.id);
      }
    },
    hide() {
      this.dialog = false;
    },
    getQuyen(quyenId: number) {
      QuyenApi.getQuyenById(quyenId)
        .then((res) => {
          this.quyen = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            QuyenApi.updateQuyen(this.quyen.id, this.quyen)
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
            QuyenApi.createQuyen(this.quyen)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(res.response.data.Errors.join(", "));
              });
          }
        }
      });
    },
  },
});
</script>
.
