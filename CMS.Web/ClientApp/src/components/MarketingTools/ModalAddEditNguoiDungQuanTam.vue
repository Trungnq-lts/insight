<template>
  <v-dialog
    v-model="dialog"
    max-width="500"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <v-card-title
        :class="
          $vuetify.breakpoint.smAndDown
            ? 'custom-toolbar'
            : 'custom-toolbar d-flex justify-center'
        "
      >
        <span class="mb-0" style="font-weight: bold">
          {{ isUpdate ? language.capNhat : language.themMoi }}
        </span>
        <v-btn
          fab
          height="40"
          width="40"
          depressed
          light
          color="#e4e6eb"
          absolute
          right
          @click="dialog = false"
        >
          <v-icon color="grey darken-1">mdi-close</v-icon>
        </v-btn>
      </v-card-title>
      <v-divider class="grey lighten-2"></v-divider>
      <v-card-text class="px-5 py-1">
        <v-row class="wrapper-filters">
          <v-col cols="12" class="pb-0">
            <span class="q-input-label">Link Facebook</span>
            <v-text-field
              v-model="nguoiDungQuanTam.linkFacebook"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect('Link Facebook', 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              data-vv-name="Link Facebook"
            ></v-text-field>
          </v-col>
          <template v-if="nguoiDungQuanTam.linkFacebook && isUpdate">
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">Facebook User Id</span>
              <v-text-field
                v-model="nguoiDungQuanTam.facebookUserId"
                class="mt-0"
                solo
                flat
                dense
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.hoTen }}</span>
              <v-text-field
                v-model="nguoiDungQuanTam.hoTen"
                class="mt-0"
                solo
                flat
                dense
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.sdt }}</span>
              <v-text-field
                v-model="nguoiDungQuanTam.sdt"
                class="mt-0"
                solo
                flat
                dense
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.trangThaiHienTai }}</span>
              <v-autocomplete
                solo
                flat
                dense
                class="mt-0"
                v-model="nguoiDungQuanTam.trangThaiHienTai"
                :items="danhSachTrangThai"
                item-text="name"
                item-value="id"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.ghiChu }}</span>
              <v-textarea
                v-model="nguoiDungQuanTam.ghiChu"
                class="mt-0 custom-textarea"
                solo
                flat
                dense
                rows="1"
                auto-grow
              ></v-textarea>
            </v-col>
          </template>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-0">
        <v-btn
          class="bg-gradient--lightblue"
          depressed
          dark
          block
          @click.native="save"
          :loading="loading"
          >{{ isUpdate ? language.capNhat : language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { NguoiDungQuanTamDTO } from "../../models/MarketingTools/NguoiDungQuanTamDTO";
import NguoiDungQuanTamApi from "../../apiResources/MarketingTools/NguoiDungQuanTamApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.addEditNguoiDung,
      isUpdate: false,
      dialog: false,
      nguoiDungQuanTam: {} as NguoiDungQuanTamDTO,
      loading: false,
      danhSachTrangThai: [
        {
          id: 1,
          name: this.$store.state.language().component.addEditNguoiDung.themMoi,
        },
        {
          id: 2,
          name: this.$store.state.language().component.addEditNguoiDung.daGuiTinNhan,
        },
        {
          id: 5,
          name: this.$store.state.language().component.addEditNguoiDung.daGuiTinNhanThemBan,
        },
        {
          id: 3,
          name: this.$store.state.language().component.addEditNguoiDung.daTraLoi,
        },
        {
          id: 4,
          name: this.$store.state.language().component.addEditNguoiDung.daThemVaoCongViecMarketing,
        },
        {
          id: 6,
          name: this.$store.state.language().component.addEditNguoiDung.loiGui,
        },
      ],
    };
  },
  methods: {
    show(isUpdate: boolean, nguoiDungQuanTamId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getNguoiDungQuanTamById(nguoiDungQuanTamId);
      } else {
        this.nguoiDungQuanTam = {} as NguoiDungQuanTamDTO;
      }
    },
    hide() {
      this.dialog = false;
    },
    getNguoiDungQuanTamById(nguoiDungQuanTamId: number) {
      this.loading = true;
      NguoiDungQuanTamApi.getNguoiDungQuanTamById(nguoiDungQuanTamId)
        .then((res) => {
          this.nguoiDungQuanTam = res;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            NguoiDungQuanTamApi.updateNguoiDungQuanTam(
              this.nguoiDungQuanTam.id,
              this.nguoiDungQuanTam
            )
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
            NguoiDungQuanTamApi.createNguoiDungQuanTam(this.nguoiDungQuanTam)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.$emit("updated");
                this.hide();
              })
              .catch((err) => {
                this.loading = false;
                if (err.response && err.response.data) {
                  this.$snotify.error(err.response.data.join(". "));
                } else {
                  this.$snotify.error(this.language.thatBai5);
                }
              });
          }
        }
      });
    },
  },
});
</script>
