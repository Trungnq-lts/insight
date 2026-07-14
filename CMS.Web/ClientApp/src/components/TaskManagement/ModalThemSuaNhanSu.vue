<template>
  <v-dialog
    v-model="dialog"
    max-width="900"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
    class="rounded-lg"
  >
    <v-card color="#f8f8f8">
      <q-card-title
        :title="language.nhanSuNhomViec"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-5 pt-4">
        <div class="mb-3">
          <span class="q-input-label">{{ language.thanhVienHienTai }}</span>
          <template v-if="!loading">
            <v-row v-if="dSThanhVienDuAn && dSThanhVienDuAn.length !== 0">
              <v-col
                v-for="(item, index) in dSThanhVienDuAn"
                :key="index"
                cols="12"
                md="4"
                sm="6"
              >
                <v-card class="q-card-shadow rounded-lg">
                  <v-card-text class="d-flex pa-3 pb-1">
                    <v-avatar rounded="lg" size="42" class="mr-3 avatar-border">
                      <v-img
                        :src="
                          item.hocVien && item.hocVien.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.hocVien.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                        class="grey lighten-2"
                      ></v-img>
                    </v-avatar>
                    <div>
                      <div class="info__name">
                        {{ item.hocVien ? item.hocVien.hoTen : language.lts }}
                      </div>
                      <div class="" style="color: #868686; font-size: 15px">
                        {{ language.vaiTro }}
                        {{
                          item.quyenDuAn && item.quyenDuAn.quyen
                            ? item.quyenDuAn.quyen.tenQuyen
                            : "Role name"
                        }}
                      </div>
                      <div class="" style="color: #868686; font-size: 15px">
                        {{ language.ngayThamGia }}
                        {{
                          item.ngayThamGia
                            ? formatDate(item.ngayThamGia)
                            : "None"
                        }}
                      </div>

                      <div v-if="isAdminProject" class="mt-2 ml-n3">
                        <v-btn
                          class="px-3"
                          text
                          color="#FF9B8A"
                          :disabled="isProjectExpired"
                          @click="confirmDelete(item)"
                        >
                          {{ language.xoaKhoiNhomViec }}
                        </v-btn>
                      </div>
                    </div>
                  </v-card-text>
                </v-card>
              </v-col>
            </v-row>
            <template v-else>
              <div
                class="d-flex justify-center"
                style="font-size: 18px; color: #292929"
              >
                {{ language.chuaCoThanhVien }}
              </div>
            </template>
          </template>
          <template v-else>
            <v-row>
              <v-col v-for="item in 6" :key="item" cols="12" md="4" sm="6">
                <v-card class="q-card-shadow rounded-lg">
                  <v-skeleton-loader
                    type="list-item-avatar-three-line"
                  ></v-skeleton-loader>
                </v-card>
              </v-col>
            </v-row>
          </template>
        </div>
        <div v-if="isAdminProject && !isProjectExpired">
          <span class="q-input-label">{{ language.themThanhVien }}</span>
          <v-row class="wrapper-filters mt-2">
            <v-col cols="12" sm="6" md="4" class="py-0 pr-md-1">
              <span class="q-input-label">{{ language.hocVien }}</span>
              <v-autocomplete
                :items="dSHocVien"
                v-model="thanhVienDuAn.hocVienId"
                item-text="hoTen"
                item-value="id"
                solo
                flat
                dense
                class="mt-0"
                :error-messages="errors.collect(language.hocVien, 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.hocVien"
                :placeholder="language.chonHocVien"
                :loading="loading"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" sm="6" md="4" class="py-0 pr-md-1">
              <span class="q-input-label">{{ language.vaiTro2 }}</span>
              <v-autocomplete
                :items="dSQuyenDuAn"
                v-model="thanhVienDuAn.quyenDuAnId"
                item-text="quyen.tenQuyen"
                item-value="id"
                :error-messages="errors.collect(language.vaiTro2, 'frmAddEdit')"
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.vaiTro2"
                :placeholder="language.chonVaiTro"
                solo
                flat
                dense
                class="mt-0"
                :loading="loading"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" sm="6" md="4" class="py-0">
              <span class="q-input-label">{{ language.ngayThamGia2 }}</span>
              <v-datepicker
                v-model="thanhVienDuAn.ngayThamGia"
                :error-messages="
                  errors.collect(language.ngayThamGia2, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.ngayThamGia2"
                class="datepicker-input"
                solo
                flat
                dense
              ></v-datepicker>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.ghiChu }}</span>
              <v-textarea
                v-model="thanhVienDuAn.ghiChu"
                class="custom-textarea mt-0"
                rows="1"
                :placeholder="language.ghiChu2"
                auto-grow
                solo
                flat
                dense
                hide-details
              ></v-textarea>
            </v-col>
          </v-row>
          <div class="mt-4">
            <v-btn
              :disabled="isProjectExpired"
              :loading="loading"
              @click="save"
              class="bg-gradient--lightblue"
              depressed
              dark
            >
              {{language.them}}
            </v-btn>
          </div>
        </div>
      </v-card-text>
    </v-card>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{ language.huy }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteThanhVienDuAn"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { DuAnDTO } from "@/models/TaskManagement/DuAnDTO";
import HocVienApi, { GetHocVienParams } from "@/apiResources/HocVienApi";
import QuyenDuAnApi, {
  GetQuyenDuAnParams,
} from "@/apiResources/TaskManagement/QuyenDuAnApi";
import { ThanhVienDuAnDTO } from "@/models/TaskManagement/ThanhVienDuAnDTO";
import { HocVienDTO } from "@/models/HocVienDTO";
import { QuyenDuAnDTO } from "@/models/TaskManagement/QuyenDuAnDTO";
import ThanhVienDuAnApi, {
  GetThanhVienDuAnParams,
} from "@/apiResources/TaskManagement/ThanhVienDuAnApi";
import UserApi from "@/apiResources/UserApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaNhanSu,
      dialog: false,
      loading: false,
      duAn: {} as DuAnDTO,
      duAnId: 0 as number,
      valid: false,
      dialogConfirmDelete: false,
      thanhVienDuAn: {} as ThanhVienDuAnDTO,
      dSThanhVienDuAn: [] as ThanhVienDuAnDTO[],
      filters: { itemsPerPage: -1 } as GetThanhVienDuAnParams,
      dSHocVien: [] as HocVienDTO[],
      dSQuyenDuAn: [] as QuyenDuAnDTO[],
      filtersQuyenDuAn: { itemsPerPage: -1 } as GetQuyenDuAnParams,
      thanhVienDuAnSelected: {} as ThanhVienDuAnDTO,
      today: new Date(),
      HOST: process.env.VUE_APP_ROOT_API,
      dsRole: [] as any[],
    };
  },
  mounted() {},
  computed: {
    currentRoles() {
      return this.$store.state.user.Profile.UserRoles;
    },
    myProfile(): any {
      return this.$store.state.user.Profile;
    },
    isPresentInProject(): any {
      return (
        this.dSThanhVienDuAn.findIndex(
          (x) => x.hocVienId === this.myProfile.UserId
        ) !== -1
      );
    },
    myRoleOfProject(): any {
      let role = this.dSThanhVienDuAn.find(
        (x) =>
          x.hocVienId === this.myProfile.UserId &&
          x.quyenDuAn.duAnId == this.duAnId
      );
      if (role) return role.quyenDuAn.quyen.tenQuyen;
      else return "Guest";
    },
    isAdminProject(): any {
      return this.isPresentInProject && this.myRoleOfProject === "Admin";
    },
    isProjectExpired(): any {
      return (
        this.duAn &&
        this.duAn.thoiGianHetHan &&
        this.isOverdue(this.duAn.thoiGianHetHan)
      );
    },
  },
  methods: {
    show(item: any) {
      this.dialog = true;
      this.duAn = item;
      this.duAnId = this.duAn.id;
      this.thanhVienDuAn = {
        ngayThamGia: this.today,
      } as ThanhVienDuAnDTO;
      this.getDSHocVien();
      this.filtersQuyenDuAn.duAnId = this.duAn.id;
      this.getQuyenDuAn(this.filtersQuyenDuAn);
      this.filters.duAnId = this.duAn.id;
      this.getThanhVienDuAn(this.filters);
    },
    hide() {
      this.dialog = false;
    },
    getDSHocVien() {
      this.loading = true;
      HocVienApi.getHocVien({ itemsPerPage: -1 })
        .then((response) => {
          this.dSHocVien = response.data;
          this.loading = false;
        })
        .catch((err) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getQuyenDuAn(filters: GetQuyenDuAnParams) {
      QuyenDuAnApi.getQuyenDuAnByDuAnId(filters)
        .then((response) => {
          this.dSQuyenDuAn = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getThanhVienDuAn(filters: GetThanhVienDuAnParams) {
      ThanhVienDuAnApi.getThanhVienDuAn(filters)
        .then((response) => {
          this.dSThanhVienDuAn = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
    formatDate(date: Date) {
      if (!date) {
        return this.language.thatBai4;
      } else return this.$moment(date).format("DD/MM/YYYY");
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          ThanhVienDuAnApi.createThanhVienDuAn(this.thanhVienDuAn)
            .then((res) => {
              this.loading = false;
              this.thanhVienDuAn = {} as ThanhVienDuAnDTO;
              this.thanhVienDuAn.ngayThamGia = this.today;
              this.$snotify.success(this.language.thatBai5);
              this.getThanhVienDuAn(this.filters);
              this.$emit("updated");
              this.$emit("updatedQLCV");
            })
            .catch((res) => {
              this.$snotify.error(this.language.thatBai6);
              this.loading = false;
            });
        }
      });
    },
    confirmDelete(item: any) {
      this.thanhVienDuAnSelected = item;
      this.dialogConfirmDelete = true;
    },
    deleteThanhVienDuAn(): void {
      ThanhVienDuAnApi.deleteThanhVienDuAn(this.thanhVienDuAnSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getThanhVienDuAn(this.filters);
          this.$emit("updated");
          this.$emit("updatedQLCV");
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai7);
        });
    },
    isOverdue(date: Date) {
      return this.$moment(this.today).isAfter(date, "day");
    },
  },
});
</script>
<style>
.info__name {
  font-size: 16px;
  color: #292929;
}
</style>
