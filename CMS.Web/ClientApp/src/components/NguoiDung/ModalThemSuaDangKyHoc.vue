<template>
  <v-dialog v-model="dialog" max-width="800" scrollable persistent>
    <v-card>
      <v-card-title class="px-4 pt-3 pb-2 primary white--text">
        <h3>{{ isUpdate ? language.capNhat : language.themDangKy }}</h3>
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
      <v-card-text class="pa-4">
        <v-row>
          <v-col cols="12" md="6" class="pb-0">
            <v-autocomplete
              :items="danhSachTrungTam"
              item-text="tenTrungTam"
              item-value="id"
              :label="language.trungTam"
              v-model="dangKyHoc.trungTamId"
              clearable
              :error-messages="errors.collect(language.trungTam, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.trungTam"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-autocomplete
              :items="danhSachKhoaHoc"
              item-text="tenKhoa"
              item-value="id"
              :label="language.khoaHoc"
              v-model="dangKyHoc.khoaHocId"
              :disabled="isUpdate"
              clearable
              :error-messages="errors.collect(language.khoaHoc, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.khoaHoc"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-autocomplete
              :items="danhSachDotTuyenSinh"
              item-text="tenDotTuyenSinh"
              item-value="id"
              :label="language.dotTuyenSinh"
              v-model="dangKyHoc.dotTuyenSinhId"
              clearable
              :error-messages="
                errors.collect(language.dotTuyenSinh, 'frmAddEdit')
              "
              v-validate="''"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.dotTuyenSinh"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-autocomplete
              :items="danhSachLopHoc"
              item-text="tenLopHoc"
              item-value="id"
              :label="language.lopHoc"
              v-model="dangKyHoc.lopHocId"
              clearable
              :error-messages="errors.collect(language.lopHoc, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.lopHoc"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-datepicker
              :label="language.ngayDangKy"
              v-model="dangKyHoc.ngayDangKy"
              required
              :error-messages="
                errors.collect(language.ngayDangKy, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.ngayDangKy"
            ></v-datepicker>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-datepicker
              :label="language.ngayDuKienHoanThanh"
              v-model="dangKyHoc.ngayDuKienHoanThanh"
              required
              :error-messages="
                errors.collect(language.ngayDuKienHoanThanh, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.ngayDuKienHoanThanh"
            ></v-datepicker>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-checkbox
              v-model="dangKyHoc.dongHocPhi"
              :label="language.daDongHocPhi"
            ></v-checkbox>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-text-field
              :label="language.soTienDaDong"
              type="number"
              v-model.number="dangKyHoc.soTienDaDong"
              :error-messages="
                errors.collect(language.soTienDaDong, 'frmAddEdit')
              "
              v-validate="''"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.soTienDaDong"
            ></v-text-field>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-datepicker
              :label="language.ngayHenDong"
              v-model="dangKyHoc.ngayHenDong"
              required
              :error-messages="
                errors.collect(language.ngayHenDong, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.ngayHenDong"
            ></v-datepicker>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-datepicker
              :label="language.ngayHoanThanhHocPhi"
              v-model="dangKyHoc.ngayDongHocPhi"
              :error-messages="
                errors.collect(language.ngayHoanThanhHocPhi, 'frmAddEdit')
              "
              v-validate="''"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.ngayHoanThanhHocPhi"
            ></v-datepicker>
          </v-col>
          <v-col cols="12" md="6" class="pb-0">
            <v-autocomplete
              :items="danhSachGoiChuongTrinh"
              item-text="name"
              item-value="id"
              :label="language.goiChuongTrinh"
              v-model="dangKyHoc.giaGoiChuongTrinh"
              clearable
              :error-messages="
                errors.collect(language.goiChuongTrinh, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.goiChuongTrinh"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" md="6" class="pb-0 d-flex">
            <v-checkbox
              v-model="dangKyHoc.isActive"
              class="mr-3"
              label="Active"
            ></v-checkbox>
            <v-checkbox
              v-model="dangKyHoc.laChinhThuc"
              class="mr-3"
              :label="language.hocChinhThuc"
            ></v-checkbox>
            <v-checkbox
              v-model="dangKyHoc.laOnline"
              :label="language.hocOnline"
            ></v-checkbox>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-textarea
              v-model="dangKyHoc.ghiChu"
              :label="language.ghiChu"
            ></v-textarea>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="pa-4">
        <v-spacer></v-spacer>
        <v-btn class="primary px-4" @click.native="save" :loading="loading">{{
          isUpdate ? language.capNhat : language.themMoi
        }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { HocVienDTO } from "../../models/HocVienDTO";
import { DangKyHocDTO } from "../../models/DangKyHocDTO";
import TrungTamApi, { GetTrungTamParams } from "../../apiResources/TrungTamApi";
import KhoaHocApi, { GetKhoaHocParams } from "../../apiResources/KhoaHocApi";
import DotTuyenSinhApi, {
  GetDotTuyenSinhParams,
} from "../../apiResources/DotTuyenSinhApi";
import LopHocApi, { GetLopHocParams } from "../../apiResources/LopHocApi";
import DangHocApi, { GetDangHocParams } from "../../apiResources/DangHocApi";
import { TrungTamDTO } from "../../models/TrungTamDTO";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import { LopHocDTO } from "../../models/LopHocDTO";
import { DotTuyenSinhDTO } from "../../models/DotTuyenSinhDTO";
import { DangHocDTO } from "../../models/DangHocDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaDangKyHoc,
      dialog: false,
      loading: false,
      isUpdate: false,
      index: -1,
      dangKyHoc: {} as DangKyHocDTO,
      hocVien: {} as HocVienDTO,
      tableHeader: [
        {
          text: this.$store.state.language().component.modalThemSuaDangKyHoc
            .thaoTac,
          value: "thaotac",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.modalThemSuaDangKyHoc
            .tenKhoa,
          value: "tenKhoa",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.modalThemSuaDangKyHoc
            .ngayDangKy,
          value: "ngayDangKy",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.modalThemSuaDangKyHoc
            .trungTam,
          value: "trungTam.tenTrungTam",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.modalThemSuaDangKyHoc
            .hocPhi,
          value: "soTienDaDong",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.modalThemSuaDangKyHoc
            .cacKhoaHoc,
          value: "dangKyHoc",
          align: "center",
          sortable: true,
        },
      ],
      danhSachDangKyHoc: [] as DangKyHocDTO[],
      danhSachTrungTam: [] as TrungTamDTO[],
      danhSachKhoaHoc: [] as KhoaHocDTO[],
      danhSachLopHoc: [] as LopHocDTO[],
      danhSachDotTuyenSinh: [] as DotTuyenSinhDTO[],
      danhSachDangHoc: [] as DangHocDTO[],
      danhSachGoiChuongTrinh: [
        {
          id: 0,
          name: this.$store.state.language().component.modalThemSuaDangKyHoc
            .hocThu,
        },
        {
          id: 5000000,
          name: this.$store.state.language().component.modalThemSuaDangKyHoc
            .hocXong,
        },
        {
          id: 7000000,
          name: this.$store.state.language().component.modalThemSuaDangKyHoc
            .hocXongLuyenPhongVan,
        },
        {
          id: 8000000,
          name: this.$store.state.language().component.modalThemSuaDangKyHoc
            .hocXongLuyenDuAnThat,
        },
        {
          id: 10000000,
          name: this.$store.state.language().component.modalThemSuaDangKyHoc
            .tatCa,
        },
      ] as any[],
    };
  },
  mounted() {
    this.getDanhSachTrungTam();
    this.getDanhSachKhoaHoc();
    this.getDanhSachDotTuyenSinh();
    this.getDanhSachLopHoc();
    this.getDanhSachDangHoc();
  },
  methods: {
    show(isUpdate: boolean, item: any, index: number) {
      this.isUpdate = isUpdate;
      this.dangKyHoc = item;
      this.index = index;
      this.dialog = true;
    },
    hide() {
      this.dialog = false;
    },
    getDanhSachTrungTam() {
      TrungTamApi.getTrungTam({ itemsPerPage: -1 } as GetTrungTamParams)
        .then((res) => {
          this.danhSachTrungTam = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDanhSachKhoaHoc() {
      KhoaHocApi.getKhoaHoc({ itemsPerPage: -1 } as GetKhoaHocParams)
        .then((res) => {
          this.danhSachKhoaHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDanhSachDotTuyenSinh() {
      DotTuyenSinhApi.getDotTuyenSinh({
        itemsPerPage: -1,
      } as GetDotTuyenSinhParams)
        .then((res) => {
          this.danhSachDotTuyenSinh = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
    getDanhSachLopHoc() {
      LopHocApi.getLopHoc({ itemsPerPage: -1 } as GetLopHocParams)
        .then((res) => {
          this.danhSachLopHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai4);
        });
    },
    getDanhSachDangHoc() {
      DangHocApi.getDangHoc({ itemsPerPage: -1 } as GetDangHocParams)
        .then((res) => {
          this.danhSachDangHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai5);
        });
    },
    findTrungTamById(trungTamId: number): TrungTamDTO {
      for (let i = 0; i < this.danhSachTrungTam.length; i++) {
        if (this.danhSachTrungTam[i].id === trungTamId)
          return this.danhSachTrungTam[i];
      }
      return {} as TrungTamDTO;
    },
    findKhoaHocById(khoaHocId: number): KhoaHocDTO {
      for (let i = 0; i < this.danhSachKhoaHoc.length; i++) {
        if (this.danhSachKhoaHoc[i].id === khoaHocId)
          return this.danhSachKhoaHoc[i];
      }
      return {} as KhoaHocDTO;
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            this.dangKyHoc.tenKhoa = this.findKhoaHocById(
              this.dangKyHoc.khoaHocId
            ).tenKhoa;
            this.dangKyHoc.trungTam = this.findTrungTamById(
              this.dangKyHoc.trungTamId
            );
            this.$emit("updated", this.dangKyHoc, this.index);
            this.loading = false;
            this.hide();
          } else {
            this.loading = true;
            this.dangKyHoc.tenKhoa = this.findKhoaHocById(
              this.dangKyHoc.khoaHocId
            ).tenKhoa;
            this.dangKyHoc.trungTam = this.findTrungTamById(
              this.dangKyHoc.trungTamId
            );
            this.$emit("added", this.dangKyHoc);
            this.loading = false;
            this.hide();
          }
        }
      });
    },
  },
});
</script>
