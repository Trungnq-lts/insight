<template>
  <v-dialog
    v-model="dialog"
    max-width="390"
    :fullscreen="$vuetify.breakpoint.smAndDown"
    transition="dialog-bottom-transition"
    scrollable
    persistent
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhat : language.themMoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-4 py-0">
        <v-form v-model="valid" scope="frmThemDapAn">
          <v-row class="wrapper-filters">
            <v-col cols="12" class="pt-3 pb-0 box-noidung">
              <span class="q-input-label">{{ language.tenDapAn }}</span>
              <v-textarea
                v-model="dapAn.tenDapAn"
                solo
                dense
                flat
                rows="1"
                auto-grow
                :error-messages="
                  errors.collect(language.tenDapAn, 'frmThemDapAn')
                "
                v-validate="'required'"
                data-vv-scope="frmThemDapAn"
                :data-vv-name="language.tenDapAn"
                clearable
                class="mt-0 custom-textarea"
              ></v-textarea>
            </v-col>
            <v-col cols="12" md="6" class="py-0 pr-md-2 mt-n1">
              <span class="q-input-label">{{ language.thuTu }}</span>
              <v-text-field
                :error-messages="errors.collect(language.thuTu, 'frmThemDapAn')"
                v-validate="'required'"
                data-vv-scope="frmThemDapAn"
                :data-vv-name="language.thuTu"
                v-model.number="dapAn.thuTu"
                solo
                flat
                dense
                type="number"
                class="mt-0"
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="6" class="py-0 pl-md-2 mt-n1">
              <span class="q-input-label">{{ language.giaTri }}</span>
              <v-text-field
                v-model="dapAn.giaTri"
                :error-messages="
                  errors.collect(language.giaTri, 'frmThemDapAn')
                "
                v-validate="'required'"
                data-vv-scope="frmThemDapAn"
                :data-vv-name="language.giaTri"
                solo
                flat
                dense
                class="mt-0"
              ></v-text-field>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="pa-4 pt-2">
        <v-btn
          block
          :loading="loading"
          class="bg-gradient--lightblue elevation-0"
          dark
          @click.native="save"
          >{{ isUpdate ? language.capNhat : language.them }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { CauHoiDTO } from "@/models/TestOnline/CauHoiDTO";
import CauHoiApi from "../../apiResources/CauHoiApi";
import DangCauHoiApi from "@/apiResources/DangCauHoiApi";
import DapAnCauHoiApi from "@/apiResources/DapAnCauHoiApi";
import { DangCauHoiDTO } from "../../models/TestOnline/DangCauHoiDTO";
import { DapAnCauHoiDTO } from "../../models/TestOnline/DapAnCauHoiDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalAddEditDapAn,
      isUpdate: false,
      dialog: false,
      loading: false,
      valid: false,
      index: -1,
      dapAn: {} as DapAnCauHoiDTO,
      dsDapAn: [] as DapAnCauHoiDTO[],
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(
      isUpdate: boolean,
      dapAn: DapAnCauHoiDTO,
      index: number,
      currentThuTu: number
    ) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.index = index;
      this.dapAn = Object.assign({}, dapAn);
      if (!isUpdate) {
        this.dapAn.thuTu = currentThuTu + 1;
        this.dapAn.giaTri = (currentThuTu + 1).toString();
      }
    },
    getDapAnCauHoi(cauHoiId: number) {
      DapAnCauHoiApi.getDapAnCauHoi({ cauHoiId: cauHoiId, itemsPerPage: -1 })
        .then((res) => {
          this.dsDapAn = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save(): void {
      this.$validator.validateAll("frmThemDapAn").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            this.$emit("updated", this.dapAn, this.index);
            this.loading = false;
            this.hide();
          } else {
            this.$emit("added", this.dapAn);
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
