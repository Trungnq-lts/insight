<template>
  <v-dialog v-model="dialog" max-width="390" persistent>
    <v-card>
      <q-card-title
        :title="`${isUpdate ? language.capNhat : language.themMoi} ${
          language.chuongTrinh
        }`"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-4 py-0">
        <v-row>
          <v-col cols="12" class="mt-0 py-0">
            <span class="q-label mb-2">{{ language.chuongTrinh2 }}</span>
            <v-autocomplete
              solo
              flat
              dense
              class="mt-0"
              v-model="goiKhoaHoc.goiChuongTrinhId"
              :items="dsChuongTrinh"
              item-text="tenGoiChuongTrinh"
              item-value="id"
              :error-messages="
                errors.collect(language.chuongTrinh2, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.chuongTrinh2"
            ></v-autocomplete>
          </v-col>
          <v-col cols="6" class="mt-n2 py-0 pr-md-2">
            <span class="q-label mb-1">{{ language.thuTu }}</span>
            <v-text-field
              v-model.number="goiKhoaHoc.thuTu"
              solo
              flat
              dense
              class="mt-0"
              type="number"
              :error-messages="errors.collect(language.thuTu, 'frmAddEdit')"
              v-validate="'required|numeric'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.thuTu"
            ></v-text-field>
          </v-col>
          <v-col cols="6" class="mt-n2 py-0 pl-md-2">
            <span class="q-label mb-1">{{ language.gia }}</span>
            <v-text-field
              v-model.number="goiKhoaHoc.giaThanh"
              solo
              flat
              dense
              class="mt-0"
              type="number"
              :error-messages="errors.collect(language.thuTu, 'frmAddEdit')"
              v-validate="'required|numeric'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.thuTu"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="mt-n2 py-0">
            <span class="q-label mb-1">{{ language.moTa }}</span>
            <v-textarea
              v-model="goiKhoaHoc.moTa"
              rows="3"
              auto-grow
              solo
              flat
              dense
              class="mt-0"
            ></v-textarea>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="pa-4 pt-0">
        <v-btn
          :loading="loading"
          outlined
          block
          class="blue white--text"
          @click.native="save"
          >{{ isUpdate ? language.capNhat : language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import GoiKhoaHocApi, {
  GetGoiKhoaHocParams,
} from "@/apiResources/GoiKhoaHocApi";
import GoiChuongTrinhApi from "@/apiResources/GoiChuongTrinhApi";
import { GoiKhoaHocDTO } from "@/models/GoiKhoaHocDTO";
import { GoiChuongTrinhDTO } from "../../models/GoiChuongTrinhDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.themGoiChuongTrinh,
      isUpdate: false,
      dialog: false,
      loading: false,
      goiKhoaHoc: {} as GoiKhoaHocDTO,
      khoaHocId: 0,
      dsChuongTrinh: [] as GoiChuongTrinhDTO[],
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, item: any, khoaHocId: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.goiKhoaHoc = item;
      this.goiKhoaHoc.khoaHocId = khoaHocId;
      this.khoaHocId = khoaHocId;
      this.getDanhSachChuongTrinh();
    },
    getDanhSachChuongTrinh() {
      GoiChuongTrinhApi.getGoiChuongTrinh({ itemsPerPage: -1 })
        .then((res) => {
          this.dsChuongTrinh = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            GoiKhoaHocApi.updateGoiKhoaHoc(this.goiKhoaHoc.id, this.goiKhoaHoc)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai2);
                this.hide();
                this.$emit("getLaiDs", this.khoaHocId);
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai3);
              });
          } else {
            GoiKhoaHocApi.createGoiKhoaHoc(this.goiKhoaHoc)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.hide();
                this.$emit("getLaiDs", this.khoaHocId);
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai5);
              });
          }
        }
      });
    },
  },
});
</script>
