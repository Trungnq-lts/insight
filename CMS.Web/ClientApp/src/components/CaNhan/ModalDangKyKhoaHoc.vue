<template>
  <v-dialog v-model="dialog" max-width="450" scrollable persistent :fullscreen="$vuetify.breakpoint.smAndDown">
    <v-card>
      <q-card-title :title="`Đăng ký học`" @click="dialog = false"></q-card-title>
      <v-card-text class="px-5 pb-0">
        <v-row class="px-3">
          <v-col cols="12" class="pa-0">
            <div class="q-title mt-5 mb-2">
              <span>Khóa học:</span>
              <span style="font-weight: 500" class="ml-1">{{
                tenKhoaHoc ? tenKhoaHoc : ""
              }}</span>
            </div>
            <v-form v-model="valid" scope="frmAddEdit">
              <v-radio-group v-if="dsGoiKhoaHoc && dsGoiKhoaHoc.length !== 0" class="mt-0 mb-2" v-model="selectdIndex"
                :error-messages="errors.collect('Gói học phí', 'frmAddEdit')" v-validate="'required'"
                data-vv-scope="frmAddEdit" data-vv-name="Gói học phí" hide-details>
                <template v-slot:label>
                  <span class="q-label">Gói học phí</span>
                </template>
                <div v-for="(goi, iGoi) in dsGoiKhoaHoc" :key="iGoi">
                  <v-radio class="mt-2 mb-0" :value="iGoi">
                    <template v-slot:label>
                      <span class="ten-goi-khoa-hoc">{{
                        goi.goiChuongTrinh ? formatTenGoi(goi) : ""
                      }}</span>
                    </template>
                  </v-radio>
                  <template v-if="goi.moTa">
                    <template v-if="!goi.showMoTa">
                      <a class="ml-8" style="font-size: 15px; color: #576871" @click="showMoTaGoiHoc(goi)">Xem mô tả</a>
                    </template>
                    <template v-else>
                      <div class="ml-8 motakhoahoc" v-html="goi.moTa"></div>
                    </template>
                  </template>
                </div>
              </v-radio-group>
            </v-form>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-3">
        <v-spacer></v-spacer>
        <v-btn depressed class="bg-gradient--lightblue" dark block @click.native="save">Đăng ký</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { DangKyHocDTO } from "../../models/DangKyHocDTO";
import DangKyHocApi from "../../apiResources/DangKyHocApi";
import { GoiKhoaHocDTO } from "../../models/GoiKhoaHocDTO";
import GoiKhoaHocApi from "../../apiResources/GoiKhoaHocApi";

export default Vue.extend({
  components: {},
  data() {
    return {
      dialog: false,
      valid: false,
      khoaHocId: 0 as number,
      tenKhoaHoc: "" as string,
      khoaHoc: null as any,
      dangKyHoc: {} as DangKyHocDTO,
      HOST: process.env.VUE_APP_ROOT_API,
      loading: false,
      selectdIndex: -1,
      dsGoiKhoaHoc: [] as GoiKhoaHocDTO[],
    };
  },
  watch: {
    selectdIndex(newVal) {
      this.dangKyHoc.giaGoiChuongTrinh = this.dsGoiKhoaHoc[newVal].giaThanh;
    },
  },
  methods: {
    show(dangKyHoc: any) {
      this.dialog = true;
      this.tenKhoaHoc = dangKyHoc.tenKhoa;
      this.khoaHocId = dangKyHoc.khoaHocId;
      this.getDanhSachGoiKhoaHoc(this.khoaHocId);
    },
    showMoTaGoiHoc(goi: GoiKhoaHocDTO) {
      Vue.set(goi, "showMoTa", true);
    },
    onChangedKhoaHoc() {
      if (this.dsGoiKhoaHoc.length !== 0) {
        this.dangKyHoc.giaGoiChuongTrinh = this.dsGoiKhoaHoc[0].giaThanh;
        this.selectdIndex = 0;
      }
    },
    getDanhSachGoiKhoaHoc(khoaHocId: number) {
      GoiKhoaHocApi.getGoiKhoaHoc({ khoaHocId: khoaHocId, itemsPerPage: -1 })
        .then((res) => {
          this.dsGoiKhoaHoc = res.data;
          this.onChangedKhoaHoc();
        })
        .catch((res) => {
          this.$snotify.error("Lấy danh sách gói khóa học thất bại!");
        });
    },
    formatCurrency(amount: number) {
      let ans = new Intl.NumberFormat("vi-VI", {
        style: "currency",
        currency: "VND",
      });
      return ans.format(amount);
    },
    formatTenGoi(goi: GoiKhoaHocDTO) {
      return goi.goiChuongTrinh
        ? goi.goiChuongTrinh.tenGoiChuongTrinh +
        " · Giá: " +
        this.formatCurrency(goi.giaThanh)
        : "";
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          this.dangKyHoc.khoaHocId = this.khoaHocId;

          if (this.dangKyHoc.giaGoiChuongTrinh === 0) {
            this.dangKyHoc.laChinhThuc = false;
          } else this.dangKyHoc.laChinhThuc = true;
          DangKyHocApi.createDangKyHoc(this.dangKyHoc)
            .then((res) => {
              this.loading = false;
              this.$snotify.success("Đăng ký thành công!");
              this.dialog = false;
              this.$emit("registed", res.id);
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error("Đăng ký thất bại!");
            });
        } else {
          this.$snotify.error("Vui lòng điền đầy đủ thông tin");
        }
      });
    },
  },
});
</script>
<style>
.motakhoahoc {
  font-size: 15px;
  color: #576871;
}

.ten-goi-khoa-hoc {
  font-size: 16px;
  color: #0e141e;
}

.q-title {
  font-size: 17px;
  color: #0e141e;
}
</style>