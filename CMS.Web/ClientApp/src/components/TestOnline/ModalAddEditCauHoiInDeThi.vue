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
        <v-form v-model="valid" scope="frmThemCauHoi">
          <v-row>
            <v-col cols="12" class="pt-3 pb-0 mb-3 box-noidung">
              <span class="q-input-label">{{ language.dangCauHoi }}</span>
              <v-autocomplete
                v-model="searchParamsCauHoi.dangCauHoiId"
                hide-details
                :items="dsDangCauHoi"
                item-value="id"
                item-text="tenDangCauHoi"
                solo
                flat
                @input="getAllCauHoi(searchParamsCauHoi)"
                persistent-hint
                clearable
                class="mt-0"
              ></v-autocomplete>
            </v-col>
            <!-- <v-col cols="12" md="6" class="pt-3 pb-0 mb-3 pl-md-2 box-noidung">
              <h4 class="mb-1">Kho câu hỏi</h4>
              <v-autocomplete
                v-model="searchParamsCauHoi.khoCauHoiId"
                hide-details
                :items="dsKhoCauHoi"
                item-value="id"
                item-text="tenKhoCauHoi"
                solo
                flat
                @input="getAllCauHoi(searchParamsCauHoi)"
                persistent-hint
                clearable
                class="mt-0"
              ></v-autocomplete>
            </v-col>-->
            <v-col cols="12" class="py-0 mt-1">
              <span class="q-input-label">{{ language.danhSachCauHoi }}</span>
              <v-autocomplete
                :error-messages="
                  errors.collect(language.cauHoi, 'frmThemCauHoi')
                "
                v-validate="'required'"
                data-vv-scope="frmThemCauHoi"
                :data-vv-name="language.cauHoi"
                v-model="chiTietDeThi.cauHoiId"
                :items="dsCauHoi"
                item-value="id"
                item-text="kyHieu"
                solo
                flat
                class="mt-0"
                :placeholder="language.timKiem"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.diemToiDa }}</span>
              <v-text-field
                v-model.number="chiTietDeThi.diemToiDa"
                :error-messages="errors.collect(language.diem, 'frmThemCauHoi')"
                v-validate="'required'"
                data-vv-scope="frmThemCauHoi"
                :data-vv-name="language.diem"
                solo
                flat
                class="mt-0"
              ></v-text-field>
            </v-col>
            <v-col v-if="isUpdate" cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.thuTuHienTai }}</span>
              <v-text-field
                v-model.number="chiTietDeThi.thuTu"
                :error-messages="
                  errors.collect(language.thuTu, 'frmThemCauHoi')
                "
                v-validate="'required'"
                data-vv-scope="frmThemCauHoi"
                :data-vv-name="language.thuTu"
                solo
                flat
                class="mt-0"
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="py-0 d-flex align-center">
              <v-switch
                v-model="chiTietDeThi.daoDapAn"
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
          >{{ isUpdate ? language.capNhat2 : language.themMoi2 }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { CauHoiDTO } from "@/models/TestOnline/CauHoiDTO";
import CauHoiApi, { GetCauHoiParams } from "../../apiResources/CauHoiApi";
import DangCauHoiApi from "@/apiResources/DangCauHoiApi";
import DapAnCauHoiApi from "@/apiResources/DapAnCauHoiApi";
import { DangCauHoiDTO } from "../../models/TestOnline/DangCauHoiDTO";
import { ChiTietDeThiDTO } from "../../models/TestOnline/ChiTietDeThiDTO";
import { KhoCauHoiDTO } from "../../models/TestOnline/KhoCauHoiDTO";
import KhoCauHoiApi from "@/apiResources/KhoCauHoiApi";
import ChiTietDeThiApi from "@/apiResources/ChiTietDeThiApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalAddEditCauHoiInDe,
      isUpdate: false,
      dialog: false,
      loading: false,
      valid: false,
      index: -1,
      searchParamsCauHoi: { itemsPerPage: -1 } as GetCauHoiParams,
      chiTietDeThi: {} as ChiTietDeThiDTO,
      dsCauHoi: [] as CauHoiDTO[],
      dsDangCauHoi: [] as DangCauHoiDTO[],
      dsKhoCauHoi: [] as KhoCauHoiDTO[],
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, chiTietDeThi: ChiTietDeThiDTO, index: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.index = index;
      this.chiTietDeThi = Object.assign({}, chiTietDeThi);
      this.getDSDangCauHoi();
      this.getDSKhoCauHoi();
      this.getAllCauHoi(this.searchParamsCauHoi);
    },
    getDSDangCauHoi() {
      DangCauHoiApi.getDangCauHoi({ itemsPerPage: -1 }).then((res) => {
        this.dsDangCauHoi = res.data;
      });
    },
    getDSKhoCauHoi() {
      KhoCauHoiApi.getKhoCauHoi({ itemsPerPage: -1 }).then((res) => {
        this.dsKhoCauHoi = res.data;
      });
    },
    getAllCauHoi(searchParamsCauHoi: GetCauHoiParams): void {
      this.loading = true;
      CauHoiApi.getCauHoi(searchParamsCauHoi)
        .then((res) => {
          this.dsCauHoi = res.data;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error("Get data failed!");
        });
    },
    save(): void {
      this.$validator.validateAll("frmThemCauHoi").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            this.chiTietDeThi.cauHoi = this.dsCauHoi.find(
              (x) => x.id == this.chiTietDeThi.cauHoiId
            ) as CauHoiDTO;
            this.$emit("updated", this.chiTietDeThi, this.index);
            this.loading = false;
            this.hide();
          } else {
            this.chiTietDeThi.cauHoi = this.dsCauHoi.find(
              (x) => x.id == this.chiTietDeThi.cauHoiId
            ) as CauHoiDTO;
            this.$emit("added", this.chiTietDeThi);
            this.loading = false;
            this.hide();
          }
        } else {
          this.$snotify.error(this.language.thatBai1);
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
