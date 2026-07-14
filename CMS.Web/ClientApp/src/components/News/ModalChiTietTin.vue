<template>
  <v-dialog v-model="dialog" max-width="650">
    <v-card>
      <v-card-title class="py-2 px-0">
        <v-list-item class="grow">
          <v-list-item-avatar size="44" class="mr-2 avaBinhLuan">
            <v-img
              :src="
                thongTin.hocVien && thongTin.hocVien.linkAnhCaNhan
                  ? HOST +
                    '/api/fileupload/download/' +
                    thongTin.hocVien.linkAnhCaNhan
                  : '/static/img/default-avatar.png'
              "
            ></v-img>
          </v-list-item-avatar>

          <v-list-item-content>
            <v-list-item-title class="titleContent"
              >{{ thongTin.hocVien ? thongTin.hocVien.hoTen : language.nguoiDung }}
            </v-list-item-title>
            <v-list-item-subtitle class="subtitleContent">
              {{ thongTin.ngayDang ? dateDiff(thongTin.ngayDang) : "" }}
              ·
              <v-tooltip top color="#212121" dark>
                <template v-slot:activator="{ on }">
                  <v-icon small style="margin-bottom: 2px" v-on="on">{{
                    thongTin.laThongBao
                      ? "notifications"
                      : thongTin.mucThongTin.icon
                  }}</v-icon>
                </template>
                <span>{{
                  thongTin.laThongBao
                    ? language.thongBao
                    : thongTin.mucThongTin
                    ? thongTin.mucThongTin.tenMuc
                    : ""
                }}</span>
              </v-tooltip>
            </v-list-item-subtitle>
          </v-list-item-content>
          <v-btn class="ma-0" small @click.native="dialog = false" icon>
            <v-icon>close</v-icon>
          </v-btn>
        </v-list-item>
      </v-card-title>
      <v-card-text class="py-0 px-5">
        <v-img
          contain
          :aspect-ratio="1920 / 1080"
          :src="HOST + '/api/fileupload/download/' + thongTin.metaImage"
          v-if="thongTin.metaImage"
          class="mb-3"
        ></v-img>
        <p
          style="font-size: 22px"
          class="py-3 px-0 my-0"
          v-html="thongTin.tieuDe"
        ></p>
        <p class="pb-4 mb-0 px-0 noidung-baiviet" v-html="thongTin.noiDung"></p>
      </v-card-text>
      <v-card-actions class="py-1">
        <v-spacer></v-spacer>
        <v-btn text>
          <p class="mb-0" style="color: #0089dc">
            {{ thongTin.tuongTac != null ? thongTin.tuongTac.length : 0 }}
            {{ language.binhLuan }}
          </p>
        </v-btn>
      </v-card-actions>
      <!-- Phần bình luận -->
      <v-expand-transition>
        <div>
          <v-divider class="grey lighten-2"></v-divider>
          <div
            class="d-flex px-3 py-1 mt-1"
            v-for="(binhLuan, i) in thongTin.tuongTac"
            :key="i"
          >
            <template v-if="binhLuan.hocVien">
              <div class="mr-2 avaBinhLuan">
                <v-avatar size="38">
                  <img
                    :src="
                      binhLuan.hocVien.linkAnhCaNhan
                        ? HOST +
                          '/api/fileupload/download/' +
                          binhLuan.hocVien.linkAnhCaNhan
                        : '/static/img/default-avatar.png'
                    "
                  />
                </v-avatar>
              </div>
              <div>
                <div class="cardComment">
                  <b class="titleContent">{{ binhLuan.hocVien.hoTen }}</b>
                  <pre class="commentContent">{{
                    binhLuan.noiDungBinhLuan
                  }}</pre>
                </div>
                <div>
                  <v-card-subtitle class="pa-0 px-3">{{
                    binhLuan.thoiGianTao != null
                      ? dateDiff(binhLuan.thoiGianTao)
                      : ""
                  }}</v-card-subtitle>
                </div>
              </div>
            </template>
            <div>
              <template v-if="showBtnEditBinhLuanCuaHocVien(binhLuan)">
                <v-menu bottom left transition="slide-y-transition">
                  <template v-slot:activator="{ on }">
                    <v-btn light icon v-on="on">
                      <v-icon>mdi-dots-horizontal</v-icon>
                    </v-btn>
                  </template>

                  <v-list>
                    <v-list-item
                      class="itemMenuEdit"
                      @click="showModalEditBinhLuan(binhLuan, i)"
                    >
                      <v-list-item-title class="titleMenu">{{
                        language.chinhSua
                      }}</v-list-item-title>
                    </v-list-item>
                    <v-list-item
                      class="itemMenuEdit"
                      @click="showModalXoaBinhLuan(binhLuan, thongTin)"
                    >
                      <v-list-item-title class="titleMenu"
                        >{{ language.xoa }}</v-list-item-title
                      >
                    </v-list-item>
                  </v-list>
                </v-menu>
              </template>
            </div>
          </div>
          <!-- Phần viết bình luận -->
          <div class="d-flex px-3 py-1 mt-1">
            <div class="mr-2 avaBinhLuan">
              <v-avatar size="42">
                <img
                  :src="
                    hocVien && hocVien.linkAnhCaNhan
                      ? HOST +
                        '/api/fileupload/download/' +
                        hocVien.linkAnhCaNhan
                      : '/static/img/default-avatar.png'
                  "
                />
              </v-avatar>
            </div>
            <div class="enterComment">
              <v-textarea
                v-model="tuongTac.noiDungBinhLuan"
                flat
                background-color="#f2f3f5"
                rounded
                :placeholder="language.vietBinhLuan"
                hide-details
                clearable
                class="mt-0 mb-1 px-0"
                rows="1"
                auto-grow
                clear-icon="cancel"
              >
                <template v-slot:append-outer>
                  <v-btn
                    fab
                    small
                    class="mt-n1"
                    dark
                    style="
                      box-shadow: initial;
                      background: linear-gradient(#34b9e5, #0089dc);
                    "
                    @click.native="
                      guiBinhLuan(tuongTac.noiDungBinhLuan, thongTin.id)
                    "
                  >
                    <v-icon>mdi-send</v-icon>
                  </v-btn>
                </template>
              </v-textarea>
            </div>
          </div>
          <!-- End Phần viết bình luận -->
        </div>
      </v-expand-transition>
      <!-- End Phần bình luận -->
    </v-card>
    <modal-edit-binh-luan
      ref="modalEditBinhLuan"
      @getLaiBinhLuan="getLaiBinhLuan"
    ></modal-edit-binh-luan>
    <modal-xoa-binh-luan
      ref="modalXoaBinhLuan"
      @getLaiBinhLuanSauKhiXoa="getLaiBinhLuanSauKhiXoa"
    ></modal-xoa-binh-luan>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { ThongTinDTO } from "../../models/ThongTinDTO";
import ThongTinApi, { GetThongTinParams } from "@/apiResources/ThongTinApi";
import TuongTacApi from "@/apiResources/TuongTacApi";
import { TuongTacDTO } from "../../models/TuongTacDTO";
import { MucThongTinDTO } from "@/models/MucThongTinDTO";
import ModalEditBinhLuan from "./ModalEditBinhLuan.vue";
import ModalXoaBinhLuan from "./ModalXoaBinhLuan.vue";
import HocVienApi from "@/apiResources/HocVienApi";
import { HocVienDTO } from "../../models/HocVienDTO";

export default Vue.extend({
  components: { ModalEditBinhLuan, ModalXoaBinhLuan },
  data() {
    return {
      language: this.$store.state.language().component.modalChiTietTin,
      laHocVien: true as boolean,
      dialog: false,
      tuongTac: {} as TuongTacDTO,
      hocVien: {} as HocVienDTO,
      thongTin: {} as ThongTinDTO,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  methods: {
    show(item: any, laHocVien: boolean) {
      this.thongTin = item;
      this.dialog = true;
      this.laHocVien = laHocVien;
      this.getHocVien();
    },
    dateDiff(date: Date) {
      let now = this.$moment();
      let ngayDang = this.$moment(date);
      let totalDays = now.diff(ngayDang, "days");
      if (totalDays >= 2 && totalDays <= 7)
        return this.$moment(date).format(this.language.luc);
      else if (totalDays > 7 && totalDays <= 365)
        return this.$moment(date).format(this.language.thangLuc);
      else if (totalDays > 365)
        return this.$moment(date).format(this.language.thang2);
      else return this.$moment(date).fromNow(true);
    },
    showBtnEditBinhLuanCuaHocVien(binhLuan: any): boolean {
      if (this.laHocVien && binhLuan.hocVienId != null) {
        if (binhLuan.hocVienId === this.hocVien.id) return true;
        else return false;
      }
      if (!this.laHocVien) {
        return true;
      }
      return false;
    },
    getLaiBinhLuan(index: number) {
      Vue.set(this.thongTin, "tuongTac", this.thongTin.tuongTac);
    },
    showModalEditBinhLuan(item: any, index: number) {
      (this.$refs.modalEditBinhLuan as any).show(item, index);
    },
    showModalXoaBinhLuan(item: TuongTacDTO, thongtin: ThongTinDTO) {
      //this.indexUpdate = index;
      (this.$refs.modalXoaBinhLuan as any).show(item, thongtin);
    },
    getHocVien() {
      HocVienApi.getThongTinHocVien()
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    guiBinhLuan(noiDungBinhLuan: string, thongTinId: number) {
      if (noiDungBinhLuan === "" || noiDungBinhLuan === " ") {
        this.$snotify.error(this.language.thatBai2);
      } else {
        let tuongTacNew = {
          thongTinId: thongTinId,
          noiDungBinhLuan: noiDungBinhLuan,
        } as TuongTacDTO;
        TuongTacApi.createTuongTac(tuongTacNew)
          .then((res) => {
            tuongTacNew = res;
            this.thongTin.tuongTac.push(tuongTacNew);
            Vue.set(this.thongTin, "tuongTac", this.thongTin.tuongTac);
            this.tuongTac.noiDungBinhLuan = "";
            this.$emit("getLaiThongBao");
            this.$emit("getLaiThongTinNoiBat");
            //this.$snotify.success("Bình luận thành công!");
          })
          .catch((res) => {
            this.$snotify.error(this.language.thatBai3);
          });
      }
    },
    getLaiBinhLuanSauKhiXoa(item: ThongTinDTO) {
      TuongTacApi.getTuongTacByThongTinId(item.id, { itemsPerPage: 10 }).then(
        (res) => {
          item.tuongTac = [];
          item.tuongTac.push(...res.data);
        }
      );
    },
  },
});
</script>
<style scoped>
.v-divider {
  background-color: #e9ebee;
}
p {
  font-size: 14px;
  font-weight: normal;
  line-height: 1.38;
  color: #1d2129;
}
.enterComment {
  width: 100%;
}
.itemMenuEdit:hover {
  background-color: #4267b2;
}
.itemMenuEdit:hover .titleMenu {
  color: white;
}
.avaBinhLuan img {
  border: 1px solid rgba(0, 0, 0, 0.1) !important;
}
</style>
