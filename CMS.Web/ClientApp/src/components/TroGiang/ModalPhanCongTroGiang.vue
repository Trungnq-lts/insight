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
        :title="language.phanCongTroGiang"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="pa-6 pb-0">
        <v-form v-model="valid" scope="frmAddEdit">
          <v-row class="wrapper-filters">
            <v-col cols="12" class="mt-n2 py-0">
              <span class="q-input-label">{{ language.troGiang }}</span>
              <v-autocomplete
                solo
                flat
                dense
                class="mt-0"
                v-model="phanCong.troGiangId"
                :items="troGiangs"
                item-text="hoTen"
                item-value="id"
                :error-messages="
                  errors.collect(language.troGiang, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.troGiang"
                :loading="loading"
              >
                <template v-slot:item="data">
                  <v-list-item-avatar>
                    <v-img
                      class="grey lighten-2"
                      :src="
                        data.item.linkAnhCaNhan
                          ? HOST +
                            '/api/fileupload/download/' +
                            data.item.linkAnhCaNhan
                          : '/static/img/default-avatar.png'
                      "
                    ></v-img>
                  </v-list-item-avatar>
                  <v-list-item-content>
                    <v-list-item-title
                      v-html="data.item.hoTen"
                    ></v-list-item-title>
                  </v-list-item-content>
                </template>
              </v-autocomplete>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="px-4 pb-6 pt-0 d-flex justify-center">
        <v-btn
          class="bg-gradient--lightblue px-4"
          dark
          depressed
          @click.native="save"
          :loading="loading"
          >{{ language.luu }}
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { HocVienDTO } from "../../models/HocVienDTO";
import { PhanCongTroGiangDTO } from "../../models/PhanCongTroGiangDTO";
import UserApi, { GetUsersParams } from "@/apiResources/UserApi";
import PhanCongTroGiangApi from "../../apiResources/PhanCongTroGiangApi";

export default Vue.extend({
  data() {
    return {
      language: this.$store.state.language().component.phanCongTroGiang,
      valid: false,
      dialog: false,
      isUpdate: false,
      loading: false,
      hocVienId: null as any,
      phanCong: {} as PhanCongTroGiangDTO,
      troGiangs: [] as HocVienDTO[],
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(hocVienId: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.hocVienId = hocVienId;
      this.getTroGiangs();
      this.getPhanCongByHocVien(hocVienId);
    },
    hide() {
      this.dialog = false;
    },
    getPhanCongByHocVien(hocVienId: number) {
      PhanCongTroGiangApi.getPhanCongTroGiangByHocVienId(hocVienId)
        .then((res) => {
          if (res) {
            this.phanCong = res;
            this.isUpdate = true;
          } else
            this.phanCong = {
              hocVienId: hocVienId,
            } as PhanCongTroGiangDTO;
        })
        .catch(() => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getTroGiangs() {
      this.loading = true;
      UserApi.getTutors({ itemsPerPage: -1 } as GetUsersParams)
        .then((res) => {
          this.troGiangs = res.data;
          this.loading = false;
        })
        .catch(() => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            PhanCongTroGiangApi.updatePhanCongTroGiang(
              this.phanCong.id,
              this.phanCong
            )
              .then((res) => {
                this.$emit("updated");
                this.$snotify.success(this.language.thatBai3);
                this.loading = false;
                this.hide();
              })
              .catch((res) => {
                this.$snotify.error(this.language.thatBai4);
                this.loading = false;
              });
          } else {
            PhanCongTroGiangApi.createPhanCongTroGiang(this.phanCong)
              .then((res) => {
                this.$emit("updated");
                this.$snotify.success(this.language.thatBai5);
                this.loading = false;
                this.hide();
              })
              .catch((res) => {
                this.$snotify.error(this.language.thatBai6);
                this.loading = false;
              });
          }
        }
      });
    },
  },
});
</script>
