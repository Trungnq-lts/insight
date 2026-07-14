<template>
  <v-dialog v-model="dialog" max-width="800" scrollable persistent>
    <v-card>
      <v-card-title class="title primary py-1 px-2 white--text">
        <h3>
          {{ isUpdate ? language.capNhatNhomViec : language.themNhomViec }}
        </h3>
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
          <v-card-text class="px-6 pt-4 pb-0">
            <v-form v-model="valid" scope="frmAddEdit">
              <v-row>
                <v-col cols="12" md="12" class="mt-0 mb-2 pb-0 pl-md-0">
                  <v-text-field
                    v-model="duAn.tenDuAn"
                    :label="language.tenNhomViec"
                    :error-messages="
                      errors.collect(language.tenNhomViec, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.tenNhomViec"
                    class="pa-0 ma-0"
                  ></v-text-field>
                </v-col>
                <v-col cols="12" md="12" class="mt-0 pt-0 mb-2 pb-0 pl-md-0">
                  <v-datepicker
                    v-model="duAn.thoiGianTao"
                    v-show="!isUpdate"
                    :error-messages="
                      errors.collect(language.thoiGianTao, 'frmAddEdit')
                    "
                    v-validate="''"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.thoiGianTao"
                    label="Thời gian tạo"
                    class="pa-0 mt-0"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="12" class="py-0 pb-2 pl-md-0">
                  <v-datepicker
                    v-model="duAn.thoiGianHetHan"
                    :error-messages="
                      errors.collect(language.thoiGianHetHan, 'frmAddEdit')
                    "
                    v-validate="''"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.thoiGianHetHan"
                    :label="language.thoiGianHetHan"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" md="12" class="pt-1 pb-0 pl-md-0">
                  <v-textarea
                    v-model="duAn.moTa"
                    :error-messages="
                      errors.collect(language.moTa, 'frmAddEdit')
                    "
                    v-validate="''"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.moTa"
                    :label="language.moTa"
                  ></v-textarea>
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
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaDuAn,
      isUpdate: false,
      dialog: false,
      loading: false,
      locked: false,
      duAn: {} as DuAnDTO,
      valid: false,
    };
  },
  methods: {
    show(isUpdate: boolean, item: any) {
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.duAn = item;
      if (isUpdate) {
        this.getDuAn(item.id);
      }
    },
    hide() {
      this.dialog = false;
    },
    getDuAn(duAnId: number) {
      DuAnApi.getDuAnById(duAnId)
        .then((res) => {
          this.duAn = res;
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
            DuAnApi.updateDuAn(this.duAn.id, this.duAn)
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
            DuAnApi.createDuAn(this.duAn)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai5);
              });
          }
        }
      });
    },
    formatDate(date: Date) {
      if (!date) {
        return this.language.thatBai6;
      } else return this.$moment(date).format("DD/MM/YYYY");
    },
  },
});
</script>
.
