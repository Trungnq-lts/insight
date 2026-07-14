<template>
  <v-dialog v-model="dialog" max-width="500" scrollable persistent>
    <v-card>
      <v-card-title class="title primary py-1 px-2 white--text">
        <h3>
          {{ isUpdate ? language.capNhatTaiKhoan : language.themTaiKhoan }}
        </h3>
        <v-spacer></v-spacer>
        <v-btn
          class="white--text ma-0"
          small
          @click.native="dialog = false"
          icon
          dark
          ><v-icon>close</v-icon></v-btn
        >
      </v-card-title>
      <v-card-text class="pt-4">
        <v-layout row wrap>
          <v-flex md12>
            <v-autocomplete
              :items="danhSachTrangThai"
              item-text="tenTrangThai"
              item-value="id"
              :label="language.trangThai"
              v-model="trangThaiHocVien.trangThaiId"
              clearable
              :error-messages="errors.collect(language.trangThai, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.trangThai"
            ></v-autocomplete>
          </v-flex>
          <v-flex md12>
            <v-datepicker
              :label="language.ngayTao"
              v-model="trangThaiHocVien.ngayTao"
              required
              :error-messages="errors.collect(language.ngayTao, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.ngayTao"
            ></v-datepicker>
          </v-flex>
          <v-flex md12>
            <v-textarea
              :label="language.ghiChu"
              v-model="trangThaiHocVien.ghiChu"
              required
              :error-messages="errors.collect(language.ghiChu, 'frmAddEdit')"
              v-validate="''"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.ghiChu"
            ></v-textarea>
          </v-flex>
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
import { TrangThaiHocVienDTO } from "../../models/TrangThaiHocVienDTO";
import TrangThaiApi, {
  GetTrangThaiParams,
} from "../../apiResources/TrangThaiApi";
import { TrangThaiDTO } from "../../models/TrangThaiDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.themSuaTrangThai,
      isUpdate: false,
      dialog: false,
      trangThaiHocVien: {} as TrangThaiHocVienDTO,
      loading: false,
      danhSachTrangThai: [] as TrangThaiDTO[],
      index: -1 as number,
    };
  },
  mounted() {
    this.getDanhSachTrangThai();
  },
  methods: {
    show(isUpdate: boolean, trangThaiHocVien: any, index: number) {
      this.isUpdate = isUpdate;
      this.trangThaiHocVien = Object.assign({}, trangThaiHocVien);
      this.index = index;
      this.dialog = true;
      if (this.isUpdate !== true) {
        this.trangThaiHocVien = {} as any;
      } else {
        this.trangThaiHocVien.ngayTao = this.$moment().format();
      }
    },
    hide() {
      this.dialog = false;
    },
    getDanhSachTrangThai() {
      TrangThaiApi.getTrangThai({ itemsPerPage: -1 } as GetTrangThaiParams)
        .then((res) => {
          this.danhSachTrangThai = res.data;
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
            this.trangThaiHocVien.trangThai = this.danhSachTrangThai.find(
              (x) => x.id == this.trangThaiHocVien.trangThaiId
            ) as TrangThaiDTO;
            this.$emit("updated", this.trangThaiHocVien, this.index);
            this.loading = false;
            this.hide();
          } else {
            this.loading = true;
            this.trangThaiHocVien.trangThai = this.danhSachTrangThai.find(
              (x) => x.id == this.trangThaiHocVien.trangThaiId
            ) as TrangThaiDTO;
            this.$emit("added", this.trangThaiHocVien);
            this.loading = false;
            this.hide();
          }
        }
      });
    },
  },
});
</script>
