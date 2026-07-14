<template>
  <v-dialog
    v-model="dialog"
    max-width="450"
    :fullscreen="$vuetify.breakpoint.smAndDown"
    transition="dialog-bottom-transition"
    scrollable
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhat : language.themMoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-4 py-0">
        <v-form v-model="valid" scope="frmAddEditDoKho">
          <v-row>
            <v-col cols="12" class="py-0 mt-2">
              <h4 class="mb-1">{{ language.danhSachMucDo }}</h4>
              <v-autocomplete
                :error-messages="
                  errors.collect(language.mucDo, 'frmAddEditDoKho')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEditDoKho"
                :data-vv-name="language.mucDo"
                v-model="doKho.mucDoId"
                :items="dsMucDo"
                item-value="id"
                item-text="tenMucDo"
                solo
                flat
                class="mt-0"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" class="py-0 mt-n2">
              <h4 class="mb-1">{{ language.soLuongCau }}</h4>
              <v-text-field
                type="number"
                v-model.number="doKho.soLuongCauHoi"
                :error-messages="
                  errors.collect(language.soLuongCau, 'frmAddEditDoKho')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEditDoKho"
                :data-vv-name="language.soLuongCau"
                solo
                flat
                class="mt-0"
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="py-0 mt-n2">
              <h4 class="mb-1">{{ language.diemChoMoiCauHoi }}</h4>
              <v-text-field
                type="number"
                v-model.number="doKho.diem"
                :error-messages="
                  errors.collect(language.diem, 'frmAddEditDoKho')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEditDoKho"
                :data-vv-name="language.diem"
                solo
                flat
                class="mt-0"
              ></v-text-field>
            </v-col>

            <v-col cols="12" class="py-0 d-flex align-center">
              <v-switch
                v-model="doKho.daoDapAn"
                :label="language.daoDapAn"
                class="mt-0"
              ></v-switch>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="pa-4 pt-0">
        <v-spacer></v-spacer>
        <v-btn
          :loading="loading"
          dark
          class="elevation-0 bg-gradient--lightblue px-4"
          @click.native="save"
          >{{ isUpdate ? language.capNhat : language.them }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { CauHinhDoKhoDTO } from "@/models/TestOnline/CauHinhDoKhoDTO";
import MucDoApi from "@/apiResources/MucDoApi";
import { MucDoDTO } from "@/models/TestOnline/MucDoDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalAddEditCauHinhDoKho,
      isUpdate: false,
      dialog: false,
      loading: false,
      valid: false,
      index: -1,
      doKho: {} as CauHinhDoKhoDTO,
      dsMucDo: [] as MucDoDTO[],
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, doKho: CauHinhDoKhoDTO, index: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.index = index;
      if (isUpdate) {
        this.doKho = Object.assign({}, doKho);
      } else
        this.doKho = {
          diem: 1,
        } as CauHinhDoKhoDTO;
      this.getMucDo();
    },
    getMucDo(): void {
      MucDoApi.getMucDo({})
        .then((res) => {
          this.dsMucDo = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save(): void {
      this.$validator.validateAll("frmAddEditDoKho").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            this.doKho.mucDo = this.dsMucDo.find(
              (x) => x.id == this.doKho.mucDoId
            ) as MucDoDTO;
            this.$emit("updated", this.doKho, this.index);
            this.loading = false;
            this.hide();
          } else {
            this.doKho.mucDo = this.dsMucDo.find(
              (x) => x.id == this.doKho.mucDoId
            ) as MucDoDTO;
            this.$emit("added", this.doKho);
            this.loading = false;
            this.hide();
          }
        } else {
          this.$snotify.error(this.language.thatBai2);
        }
      });
    },
  },
});
</script>
<style>
.modal-tencauhoi p {
  margin-bottom: 0;
}
</style>
