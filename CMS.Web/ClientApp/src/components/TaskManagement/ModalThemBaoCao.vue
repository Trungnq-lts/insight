<template>
  <v-dialog v-model="dialog" max-width="600" scrollable persistent>
    <v-card style="height=800px">
      <v-card-title class="title primary py-1 px-2 white--text">
        <h3>{{ language.lichSu }}</h3>
        <v-spacer></v-spacer>
        <v-btn class="white--text ma-0" small @click.native="hide" icon dark>
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-card-text class="pb-0">
        <v-layout row wrap>
          <v-card-text class="px-6 pb-0">
            <v-form scope="frmAddEdit">
              <v-row>
                <v-col cols="12" class="pt-0">
                  <p
                    v-for="(item, index) in dSLichSuChiTietCongViec"
                    :key="index"
                    style="font-size: 16px; color: #050505"
                  >
                    {{ language.ngay }}
                    <span>{{ formatDate(item.ngayCapNhat) }}</span>
                    ,<span>{{ item.thanhVienDuAn.hocVien.hoTen }}</span>
                    <span v-if="item.thuTu != 1">
                      {{ language.daCapNhatTrangThai }}
                      <span v-if="item.trangThai.id != 1">{{
                        item.trangThai.tenTrangThai
                      }}</span>
                      <span v-if="item.trangThai.id != 4">{{ language.dangLam }}</span>
                      {{ language.choChiTiet }}
                    </span>
                    <span v-if="item.thuTu == 1"> {{ language.daTaoRa }}</span>
                    <span>{{ item.chiTietCongViec.tenChiTietCongViec }}</span>
                  </p>
                  <v-icon color="blue" class="pr-2">mdi-comment-text</v-icon>
                  <span
                    style="font-size: 16px; font-weight: 600; color: #223556"
                    >{{ language.hoatDong }}</span
                  >
                </v-col>
              </v-row>
              <v-row>
                <v-col cols="12" class="pb-0">
                  <div
                    class="mb-3 d-flex justify-space-between"
                    v-for="(item, index) in dSBaoCao"
                    :key="index"
                  >
                    <v-avatar size="42" class="mr-2">
                      <v-img
                        :src="
                          item.thanhVienDuAn
                            ? HOST +
                              '/api/fileupload/download/' +
                              myProfile.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                        class="grey lighten-3 border-img--1"
                      ></v-img>
                    </v-avatar>
                    <v-col
                      cols="11"
                      class="pb-1"
                      style="background: #f0f2f5; border-radius: 20px"
                    >
                      <span style="font-size: 16px; color: #050505">
                        {{ item.thanhVienDuAn.hocVien.hoTen }}
                      </span>
                      <span
                        class="ml-2"
                        style="font-size: 13px; color: #5e6c84"
                        >{{ formatDate(item.thoiGianTao) }}</span
                      >
                      <p class="mb-0" style="color: #172b4d">
                        {{ item.noiDung }}
                      </p>
                    </v-col>
                    <!-- </v-row> -->
                  </div>
                </v-col>
                <v-col cols="12" class="pt-0 pb-0">
                  <div class="mb-3 d-flex justify-space-between">
                    <v-avatar size="42" class="mr-2 mt-3">
                      <v-img
                        :src="
                          myProfile.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              myProfile.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                        class="grey lighten-3 border-img--1"
                      ></v-img>
                    </v-avatar>
                    <v-col cols="10" class="pt-0">
                      <v-textarea
                        class="pt-0"
                        auto-grow
                        dense
                        rows="1"
                        :placeholder="language.nhapVao"
                        v-model="baoCao.noiDung"
                        rounded
                      >
                      </v-textarea>
                    </v-col>
                    <v-col cols="1" class="text-left pl-0 pt-4">
                      <v-btn @click="themBaoCao()" fab dark small color="blue">
                        <v-icon>send</v-icon>
                      </v-btn>
                    </v-col>
                  </div>
                </v-col>
              </v-row>
            </v-form>
          </v-card-text>
        </v-layout>
      </v-card-text>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import LichSuChiTietCongViecApi, {
  GetLichSuChiTietCongViecParams,
} from "@/apiResources/TaskManagement/LichSuChiTietCongViecApi";
import { LichSuChiTietCongViecDTO } from "@/models/TaskManagement/LichSuChiTietCongViecDTO";
import BaoCaoApi, {
  GetBaoCaoParams,
} from "@/apiResources/TaskManagement/BaoCaoApi";
import { BaoCaoDTO } from "@/models/TaskManagement/BaoCaoDTO";
import HocVienApi from "@/apiResources/HocVienApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemBaoCao,
      dialog: false,
      loading: false,
      totalItems: 0 as number | undefined,
      isUpdate: false,
      dSLichSuChiTietCongViec: [] as LichSuChiTietCongViecDTO[],
      filtersLSCTCV: { itemsPerPage: -1 } as GetLichSuChiTietCongViecParams,
      dSBaoCao: [] as BaoCaoDTO[],
      filtersBaoCao: { itemsPerPage: -1 } as GetBaoCaoParams,
      baoCao: {} as BaoCaoDTO,
      chiTietCongViecId: 0 as number,
      myProfile: {} as any,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(item: any) {
      this.dialog = true;
      this.chiTietCongViecId = item.id;
      this.filtersLSCTCV.chiTietCongViecId = item.id;
      this.getLichSuChiTietCongViec(this.filtersLSCTCV);
      this.filtersBaoCao.chiTietCongViecId = item.id;
      this.getBaoCao(this.filtersBaoCao);
    },

    hide() {
      this.dialog = false;
      this.baoCao = {} as BaoCaoDTO;
    },
    getLichSuChiTietCongViec(filters: GetLichSuChiTietCongViecParams) {
      LichSuChiTietCongViecApi.getLichSuChiTietCongViec(filters)
        .then((response) => {
          this.dSLichSuChiTietCongViec = response.data;
        })
        .catch((err) => {
          this.$snotify.error(
            this.language.thatBai1
          );
        });
    },
    getBaoCao(filters: GetBaoCaoParams) {
      BaoCaoApi.getBaoCaoByChiTietCongViecId(filters)
        .then((response) => {
          this.dSBaoCao = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    themBaoCao() {
      this.loading = true;
      this.baoCao.chiTietCongViecId = this.chiTietCongViecId;
      BaoCaoApi.createBaoCao(this.baoCao)
        .then((res) => {
          this.loading = false;
          this.getBaoCao(this.filtersBaoCao);
          this.baoCao = {} as BaoCaoDTO;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
          this.loading = false;
        });
    },
    formatDate(date: Date) {
      if (!date) {
        return this.language.thatBai4;
      } else return this.$moment(date).format("DD/MM/YYYY HH:mm");
    },
    getThongTinUser() {
      HocVienApi.getThongTinHocVien()
        .then((res) => {
          this.myProfile = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai5);
        });
    },
  },
});
</script>
