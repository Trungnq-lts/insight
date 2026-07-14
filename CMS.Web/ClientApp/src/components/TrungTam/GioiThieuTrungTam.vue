<template>
  <div class="pa-0 pa-sm-2 mt-sm-3 instructor-profile-page">
    <template v-if="!landing">
      <v-container class="instructor-profile__container py-0">
        <v-row>
          <v-col cols="12" md="8" class="pr-md-0 pb-0">
            <div class="font-size-14 mb-3">
              <v-icon
                class="mr-1"
                color="#73726c"
                size="18"
                style="margin-bottom: 2px"
                >mdi-arrow-left</v-icon
              >
              <router-link
                class="text-decoration--none"
                style="color: #73726c !important"
                :to="'/hocvien/khoahoc'"
                >{{ language.quayLai }}</router-link
              >
            </div>

            <template v-if="$vuetify.breakpoint.smAndDown">
              <div class="d-flex d-md-none justify-center">
                <v-avatar size="200" class="avatar-border q-card-shadow white">
                  <v-img
                    :src="
                      trungTam.linkAnhDaiDien
                        ? HOST +
                          '/api/fileupload/download/' +
                          trungTam.linkAnhDaiDien
                        : '/static/img/logo.png'
                    "
                  ></v-img>
                </v-avatar>
              </div>
              <div class="d-flex flex-wrap my-4">
                <v-tooltip v-if="trungTam.diaChi" top>
                  <template v-slot:activator="{ on, attrs }">
                    <v-btn
                      height="50"
                      width="50"
                      class="mx-auto my-1 instructor-profile__social-link"
                      fab
                      :title="language.diaChi"
                      v-bind="attrs"
                      v-on="on"
                    >
                      <v-avatar size="28">
                        <v-img
                          src="https://img.icons8.com/fluent/48/000000/place-marker.png"
                        ></v-img>
                      </v-avatar>
                    </v-btn>
                  </template>
                  <span>{{ trungTam.diaChi }}</span>
                </v-tooltip>
                <v-tooltip v-if="trungTam.soDienThoai" top>
                  <template v-slot:activator="{ on, attrs }">
                    <v-btn
                      height="50"
                      width="50"
                      class="mx-auto my-1 instructor-profile__social-link"
                      fab
                      :title="language.soDienThoai"
                      v-bind="attrs"
                      v-on="on"
                    >
                      <v-avatar size="28">
                        <v-img
                          src="https://img.icons8.com/fluent/48/000000/phone.png"
                        ></v-img>
                      </v-avatar>
                    </v-btn>
                  </template>
                  <span>{{ trungTam.soDienThoai }}</span>
                </v-tooltip>
                <v-btn
                  v-if="trungTam.linkWebsite"
                  :href="trungTam.linkWebsite"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Website"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/domain.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkSkype"
                  :href="trungTam.linkSkype"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Skype"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/skype.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkFaceBook"
                  :href="trungTam.linkFaceBook"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Facebook"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/facebook-new.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkYoutube"
                  :href="trungTam.linkYoutube"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Youtube"
                >
                  <v-avatar size="26">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/youtube-play.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkKhac"
                  :href="trungTam.linkKhac"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  :title="language.linkKhac"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/link.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
              </div>
            </template>
            <div class="instructor-profile--label-color font-size-14">
              {{ language.trungTam }}
            </div>
            <div class="instructor-profile__name font-weight-bold">
              {{
                trungTam.tenTrungTam
                  ? trungTam.tenTrungTam
                  : language.tenTrungTam
              }}
            </div>
            <div class="instructor-profile__slogan my-1">
              {{
                trungTam.moTaNganhNghe
                  ? trungTam.moTaNganhNghe
                  : language.tenLinhVuc
              }}
            </div>
            <div
              class="instructor-profile--label-color mt-6 font-weight-bold font-size-14"
            >
              {{ language.tongSoHocVien }}
            </div>
            <div class="instructor-profile__total-student font-weight-bold">
              {{ trungTam.tongSoHocVien ? trungTam.tongSoHocVien : 0 }}
            </div>
            <div class="instructor-profile__title mt-6">
              {{ language.gioiThieu }}
            </div>
            <div class="instructor-profile__introduce">
              <pre>{{ trungTam.gioiThieu ? trungTam.gioiThieu : "" }}</pre>
            </div>
            <div class="instructor-profile__title mt-6">
              {{ language.khoaHoc }}
            </div>
            <div
              class="instructor-profile__course-cards d-flex flex-wrap mx-n2"
            >
              <v-card
                v-for="(dangKyHoc, i) in danhSachKhoaHoc"
                :key="i"
                width="280"
                :class="`q-card-shadow rounded-20 my-2 ${
                  $vuetify.breakpoint.smAndDown ? 'mx-auto' : 'mx-2'
                }`"
                :ripple="false"
              >
                <v-img
                  class="rounded-15"
                  :src="
                    dangKyHoc.anhDaiDien
                      ? HOST +
                        '/api/fileupload/download/' +
                        dangKyHoc.anhDaiDien
                      : '/static/img/logo.png'
                  "
                  height="180"
                  style="border: 0.5px solid #ddd"
                >
                </v-img>
                <v-card-title
                  class="instructor-profile__card-title pt-3 pb-2"
                  :title="dangKyHoc.tenKhoa"
                >
                  {{ dangKyHoc.tenKhoa ? trimWord(dangKyHoc.tenKhoa) : "" }}
                </v-card-title>
                <v-card-actions class="pa-3 pt-0">
                  <v-spacer></v-spacer>
                  <v-btn
                    v-if="dangKyHoc.id !== 0"
                    depressed
                    class="bg-gradient--lightblue pl-5"
                    dark
                    rounded
                    :to="'/hocvien/khoahoc/' + dangKyHoc.id"
                    >{{ language.vaoHoc }}
                    <v-icon size="20" right>mdi-arrow-right</v-icon>
                  </v-btn>
                  <v-btn
                    v-else
                    depressed
                    class="bg-gradient--lightblue px-5"
                    dark
                    rounded
                    @click="showModalDangKyKhoaHoc(dangKyHoc)"
                    >{{ language.dangKy }}</v-btn
                  >
                </v-card-actions>
              </v-card>
            </div>
            <!-- <v-data-iterator
              :loading="loading"
              :items="danhSachKhoaHoc"
              @update:options="getDanhSachKhoaHoc"
              :options.sync="getKhoaHocParams"
              :server-items-length="totalItems"
              :page.sync="getKhoaHocParams.page"
              hide-default-footer
              @page-count="pageCount = $event"
              locale="vi-Vi"
            >
              <template v-slot:default="props">
                <div
                  class="instructor-profile__course-cards d-flex flex-wrap mx-n2"
                >
                  <v-card
                    v-for="(dangKyHoc, i) in props.items"
                    :key="i"
                    width="280"
                    :class="`q-card-shadow rounded-20 my-2 ${
                      $vuetify.breakpoint.smAndDown ? 'mx-auto' : 'mx-2'
                    }`"
                    :ripple="false"
                  >
                    <v-img
                      class="rounded-15"
                      :src="
                        dangKyHoc.anhDaiDien
                          ? HOST +
                            '/api/fileupload/download/' +
                            dangKyHoc.anhDaiDien
                          : '/static/img/logo.png'
                      "
                      height="180"
                      style="border: 0.5px solid #ddd"
                    >
                    </v-img>
                    <v-card-title
                      class="instructor-profile__card-title pt-3 pb-2"
                      :title="dangKyHoc.tenKhoa"
                    >
                      {{ dangKyHoc.tenKhoa ? trimWord(dangKyHoc.tenKhoa) : "" }}
                    </v-card-title>
                    <v-card-actions class="pa-3 pt-0">
                      <v-spacer></v-spacer>
                      <v-btn
                        v-if="dangKyHoc.id !== 0"
                        depressed
                        class="bg-gradient--lightblue pl-5"
                        dark
                        rounded
                        :to="'/hocvien/khoahoc/' + dangKyHoc.id"
                        >Vào học
                        <v-icon size="20" right>mdi-arrow-right</v-icon>
                      </v-btn>
                      <v-btn
                        v-else
                        depressed
                        class="bg-gradient--lightblue px-5"
                        dark
                        rounded
                        @click="showModalDangKyKhoaHoc(dangKyHoc)"
                        >Đăng ký</v-btn
                      >
                    </v-card-actions>
                  </v-card>
                </div>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="getKhoaHocParams.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getDanhSachKhoaHoc(getKhoaHocParams)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-iterator> -->
          </v-col>
          <v-col
            v-if="$vuetify.breakpoint.mdAndUp"
            cols="12"
            md="4"
            class="px-md-0"
          >
            <div class="instructor-profile__box-right mx-auto">
              <div class="d-none d-md-flex">
                <v-avatar size="200" class="avatar-border q-card-shadow white">
                  <v-img
                    :src="
                      trungTam.linkAnhDaiDien
                        ? HOST +
                          '/api/fileupload/download/' +
                          trungTam.linkAnhDaiDien
                        : '/static/img/logo.png'
                    "
                  ></v-img>
                </v-avatar>
              </div>
              <div class="d-flex flex-md-column flex-wrap mt-4">
                <v-tooltip v-if="trungTam.diaChi" top>
                  <template v-slot:activator="{ on, attrs }">
                    <v-btn
                      height="50"
                      width="50"
                      class="mx-auto my-1 instructor-profile__social-link"
                      fab
                      title="Địa chỉ"
                      v-bind="attrs"
                      v-on="on"
                    >
                      <v-avatar size="28">
                        <v-img
                          src="https://img.icons8.com/fluent/48/000000/place-marker.png"
                        ></v-img>
                      </v-avatar>
                    </v-btn>
                  </template>
                  <span>{{ trungTam.diaChi }}</span>
                </v-tooltip>
                <v-tooltip v-if="trungTam.soDienThoai" top>
                  <template v-slot:activator="{ on, attrs }">
                    <v-btn
                      height="50"
                      width="50"
                      class="mx-auto my-1 instructor-profile__social-link"
                      fab
                      :title="language.soDienThoai"
                      v-bind="attrs"
                      v-on="on"
                    >
                      <v-avatar size="28">
                        <v-img
                          src="https://img.icons8.com/fluent/48/000000/phone.png"
                        ></v-img>
                      </v-avatar>
                    </v-btn>
                  </template>
                  <span>{{ trungTam.soDienThoai }}</span>
                </v-tooltip>
                <v-btn
                  v-if="trungTam.linkWebsite"
                  :href="trungTam.linkWebsite"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Website"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/domain.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkSkype"
                  :href="trungTam.linkSkype"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Skype"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/skype.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkFaceBook"
                  :href="trungTam.linkFaceBook"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Facebook"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/facebook-new.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkYoutube"
                  :href="trungTam.linkYoutube"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  title="Link Youtube"
                >
                  <v-avatar size="26">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/youtube-play.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
                <v-btn
                  v-if="trungTam.linkKhac"
                  :href="trungTam.linkKhac"
                  target="_blank"
                  height="50"
                  width="50"
                  class="mx-auto my-1 instructor-profile__social-link"
                  fab
                  :title="language.linkKhac"
                >
                  <v-avatar size="28">
                    <v-img
                      src="https://img.icons8.com/fluent/48/000000/link.png"
                    ></v-img>
                  </v-avatar>
                </v-btn>
              </div>
            </div>
          </v-col>
        </v-row>
      </v-container>
      <modal-dang-ky-khoa-hoc
        ref="modalDangKyKhoaHoc"
        @registed="registed"
      ></modal-dang-ky-khoa-hoc>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
  </div>
</template>
<script lang="ts">
import HocVienApi, {
  GetDanhSachKhoaHocDangKyParams,
} from "@/apiResources/HocVienApi";
import TrungTamApi from "@/apiResources/TrungTamApi";
import { TrungTamDTO } from "@/models/TrungTamDTO";
import ModalDangKyKhoaHoc from "@/components/CaNhan/ModalDangKyKhoaHoc.vue";

import { Vue } from "vue-property-decorator";
export default Vue.extend({
  components: { ModalDangKyKhoaHoc },
  data() {
    return {
      language: this.$store.state.language().component.gioiThieuTrungTam,
      landing: false,
      HOST: process.env.VUE_APP_ROOT_API,
      loading: false,
      danhSachKhoaHoc: [] as any[],
      danhSachKhoaHocChuaDangKy: [] as any[],
      trungTamId: 0 as number,
      trungTam: {} as TrungTamDTO,
      getKhoaHocParams: { itemsPerPage: -1 } as GetDanhSachKhoaHocDangKyParams,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: "Home",
          disabled: false,
          href: "#/",
          exact: true,
        },
        {
          text: this.$store.state.language().component.gioiThieuTrungTam
            .khoaHocCuaToi,
          disabled: true,
          href: "#/hocvien/khoahoc",
          exact: true,
        },
      ];
    },
    isMobile(): any {
      return this.$vuetify.breakpoint.xsOnly;
    },
  },
  created() {
    this.landing = true;
    this.trungTamId = parseInt(this.$route.params.trungTamId);
    this.getKhoaHocParams.trungTamId = this.trungTamId;
    this.getTrungTamById(this.trungTamId);
  },
  methods: {
    registed(dangKyHocId: number) {
      window.location.href = `#/hocvien/khoahoc/${dangKyHocId}`;
    },
    trimWord(s: string) {
      return s.length > 25 ? s.slice(0, 25) + "..." : s;
    },
    showModalDangKyKhoaHoc(dangKyHoc: any) {
      (this.$refs.modalDangKyKhoaHoc as any).show(dangKyHoc);
    },
    getTrungTamById(trungTamId: number) {
      this.loading = true;
      TrungTamApi.getTrungTamById(trungTamId)
        .then((res) => {
          this.trungTam = res;
          this.getDanhSachKhoaHoc(this.getKhoaHocParams);
        })
        .catch((res) => {
          this.landing = false;
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDanhSachKhoaHoc(getKhoaHocParams: GetDanhSachKhoaHocDangKyParams) {
      HocVienApi.getDanhSachKhoaHocDangKy(getKhoaHocParams)
        .then((res) => {
          this.danhSachKhoaHoc = res.data;
          this.getDanhSachKhoaHocChuaDangKy(getKhoaHocParams);
        })
        .catch((res) => {
          this.landing = false;
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDanhSachKhoaHocChuaDangKy(
      getKhoaHocParams: GetDanhSachKhoaHocDangKyParams
    ) {
      HocVienApi.getDanhSachKhoaHocChuaDangKy(getKhoaHocParams)
        .then((res) => {
          // this.danhSachKhoaHocChuaDangKy = res.data;
          this.danhSachKhoaHoc.push(...res.data);
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
});
</script>
<style>
.instructor-profile-page {
  color: #3c3b37;
}
.instructor-profile--label-color {
  color: #73726c;
}
.instructor-profile__container {
  max-width: 910px;
}
.instructor-profile__name {
  font-size: 40px;
  line-height: 48px;
}
.instructor-profile__slogan {
  font-size: 20px;
  font-weight: 700;
}
.instructor-profile__total-student {
  font-size: 30px;
  font-family: sf pro display, -apple-system, BlinkMacSystemFont, Roboto,
    segoe ui, Helvetica, Arial, sans-serif, apple color emoji, segoe ui emoji,
    segoe ui symbol !important;
}
.instructor-profile__title {
  font-size: 19px;
  font-weight: 700;
  margin-bottom: 12px;
}
.instructor-profile__card-title {
  font-size: 16px;
  font-weight: 700;
  color: #3c3b37;
}
.instructor-profile__box-right {
  position: -webkit-sticky;
  position: sticky;
  top: 80px;
  max-width: 200px;
}
.instructor-profile__social-link {
  box-shadow: 0 3px 10px 0 rgba(0, 0, 0, 0.2) !important;
}
.instructor-profile__introduce pre {
  white-space: pre-wrap; /* CSS 2.1 */
  word-wrap: break-word; /* IE7 */
}
</style>
