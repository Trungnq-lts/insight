<template>
  <v-dialog v-model="dialog" max-width="400" scrollable persistent>
    <v-card>
      <v-card-title class="primary px-4 py-2 white--text">
        <h4>{{ language.themChiTietCongViec }}</h4>
        <v-spacer></v-spacer>
        <v-btn class="white--text ma-0" small @click.native="hide" icon dark>
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-card-text class="px-6 py-4">
        <v-form v-model="valid" scope="frmAddEdit">
          <v-row>
            <v-col cols="12" class="pt-3 pl-md-0">
              <v-textarea
                v-model="chiTietCongViec.tenChiTietCongViec"
                class="mt-0 pt-0"
                auto-grow
                dense
                rows="1"
                :label="language.tenChiTietCongViec"
                :error-messages="
                  errors.collect(language.tenChiTietCongViec, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.tenChiTietCongViec"
              ></v-textarea>
            </v-col>
            <v-col cols="12" class="py-0 pl-md-0">
              <v-datepicker
                v-model="chiTietCongViec.ngayHetHan"
                class="mt-0 pt-0"
                :min="new Date()"
                :max="congViec.ngayHetHan"
                :label="language.ngayHetHan"
                :error-messages="
                  errors.collect(language.ngayHetHan, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.ngayHetHan"
              ></v-datepicker>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="px-4 pb-4">
        <v-spacer></v-spacer>
        <v-btn class="primary px-4" @click.native="save" :loading="loading"
          >{{ language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { ChiTietCongViecDTO } from "@/models/TaskManagement/ChiTietCongViecDTO";
import ChiTietCongViecApi from "@/apiResources/TaskManagement/ChiTietCongViecApi";
import { CongViecDTO } from "@/models/TaskManagement/CongViecDTO";
import CongViecApi, {
  GetCongViecParams,
} from "../../apiResources/TaskManagement/CongViecApi";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaChiTietCong,
      valid: false,
      loading: false,
      dialog: false,
      chiTietCongViec: {} as ChiTietCongViecDTO,
      congViecId: 0 as number,
      congViec: {} as CongViecDTO,
      today: new Date(),
    };
  },
  methods: {
    show(congViecId: number) {
      this.dialog = true;
      this.congViecId = congViecId;
      this.getCongViecById(congViecId);
      this.chiTietCongViec.ngayHetHan = this.today;
    },
    hide() {
      this.dialog = false;
      this.chiTietCongViec = {} as ChiTietCongViecDTO;
      this.chiTietCongViec.ngayHetHan = this.today;
      this.$emit("updated");
    },
    getCongViecById(congViecId: number) {
      CongViecApi.getCongViecById(congViecId)
        .then((response) => {
          this.congViec = response;
        })
        .catch((response) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          this.chiTietCongViec.congViecId = this.congViecId;
          this.chiTietCongViec.trangThaiId = 1;
          ChiTietCongViecApi.createChiTietCongViec(this.chiTietCongViec)
            .then((res) => {
              this.loading = false;
              this.$snotify.success(this.language.thatbai2);
              this.hide();
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(res.response.data.Errors.join(", "));
            });
        }
      });
    },
  },
});
</script>
