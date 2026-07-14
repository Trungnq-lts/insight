<template>
  <v-dialog
    v-model="dialog"
    max-width="750"
    :fullscreen="$vuetify.breakpoint.smAndDown"
    transition="dialog-bottom-transition"
    scrollable
    persistent
    :retain-focus="false"
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhatCauHoi : language.themMoiCauHoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-4 py-0">
        <v-form v-model="valid" scope="frmTaoCauHoi">
          <v-row class="wrapper-filters">
            <v-col cols="12" md="3" class="pb-0 pr-md-0 box-noidung">
              <span class="q-input-label">{{ language.dangCauHoi }}</span>
              <v-autocomplete
                v-model="cauHoi.dangCauHoiId"
                :items="dsDangCauHoi"
                item-value="id"
                item-text="tenDangCauHoi"
                :error-messages="
                  errors.collect(language.dangCauHoi, 'frmTaoCauHoi')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoCauHoi"
                :data-vv-name="language.dangCauHoi"
                solo
                flat
                dense
                @change="onChangedDangCauHoi"
                class="mt-0"
              ></v-autocomplete>
            </v-col>
            <v-col
              cols="12"
              md="3"
              class="py-0 pt-md-3 mt-n2 mt-md-0 pr-md-0 box-noidung"
            >
              <span class="q-input-label mb-2">{{ language.khoCauHoi }}</span>
              <v-autocomplete
                v-model="cauHoi.khoCauHoiId"
                :items="dsKhoCauHoi"
                item-value="id"
                item-text="tenKhoCauHoi"
                :error-messages="
                  errors.collect(language.khoCauHoi, 'frmTaoCauHoi')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoCauHoi"
                :data-vv-name="language.khoCauHoi"
                solo
                flat
                dense
                class="mt-0"
                @input="getSuggestKyHieu(cauHoi.khoCauHoiId)"
              ></v-autocomplete>
            </v-col>
            <v-col
              cols="12"
              md="3"
              class="py-0 pt-md-3 mt-n2 mt-md-0 pr-md-0 box-noidung"
            >
              <span class="q-input-label mb-2">{{ language.mucDo }}</span>
              <v-autocomplete
                v-model="cauHoi.mucDoId"
                :items="dsMucDo"
                item-value="id"
                item-text="tenMucDo"
                :error-messages="errors.collect(language.mucDo, 'frmTaoCauHoi')"
                v-validate="'required'"
                data-vv-scope="frmTaoCauHoi"
                :data-vv-name="language.mucDo"
                solo
                flat
                dense
                class="mt-0"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" md="3" class="py-0 pt-md-3 mt-n2 mt-md-0 pl-md-3">
              <span class="q-input-label mb-2">{{ language.kyHieu }}</span>
              <v-text-field
                v-model="cauHoi.kyHieu"
                solo
                flat
                dense
                :error-messages="
                  errors.collect(language.kyHieu, 'frmTaoCauHoi')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoCauHoi"
                :data-vv-name="language.kyHieu"
                class="mt-0"
              ></v-text-field>
            </v-col>
            <v-col cols="12" class="pb-3 pt-0 mt-n2">
              <span class="q-input-label mb-2">{{
                language.noiDungCauHoi
              }}</span>
              <div
                class="red--text"
                v-if="
                  errors.collect(language.noiDungCauHoi, 'frmTaoCauHoi')
                    .length > 0
                "
              >
                {{
                  errors
                    .collect(language.noiDungCauHoi, "frmTaoCauHoi")
                    .join(";")
                }}
              </div>
              <v-ckeditor
                v-model="cauHoi.tenCauHoi"
                :config="editorConfig"
                :error-messages="
                  errors.collect(language.noiDungCauHoi, 'frmTaoCauHoi')
                "
                v-validate="'required'"
                data-vv-scope="frmTaoCauHoi"
                :data-vv-name="language.noiDungCauHoi"
              ></v-ckeditor>
            </v-col>
            <!-- <v-col cols="12" md="3" class="py-0 pr-md-0 mt-n2 box-noidung">
              <span class="q-input-label mb-2">Mô tả</span>
              <v-textarea v-model="cauHoi.moTa" solo flat rows="1" auto-grow clearable class="mt-0"></v-textarea>
            </v-col>
            <v-col cols="12" md="3" class="py-0 pr-md-1 mt-n2">
              <span class="q-input-label mb-2">Tiền tố</span>
              <v-text-field v-model="cauHoi.tienTo" solo flat clearable class="mt-0"></v-text-field>
            </v-col>
            <v-col cols="12" md="3" class="py-0 pl-md-2 mt-n2">
              <span class="q-input-label mb-2">Hậu tố</span>
              <v-text-field v-model="cauHoi.hauTo" solo flat clearable class="mt-0"></v-text-field>
            </v-col>-->
            <v-col cols="12" class="py-0" v-if="showChonDapAnDung()">
              <span class="q-input-label mb-2">{{
                language.chonDapAnDung
              }}</span>
              <template v-if="isMultipleSelect">
                <v-autocomplete
                  v-model="dsDapAnDung"
                  solo
                  flat
                  multiple
                  :items="dsDapAn"
                  item-value="giaTri"
                  item-text="tenDapAn"
                  :error-messages="
                    errors.collect(language.dapAnDung, 'frmTaoCauHoi')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmTaoCauHoi"
                  :data-vv-name="language.dapAnDung"
                  class="mt-0"
                ></v-autocomplete>
              </template>
              <template v-else>
                <v-autocomplete
                  v-model="cauHoi.giaTriDapAn"
                  solo
                  flat
                  :items="dsDapAn"
                  item-value="giaTri"
                  item-text="tenDapAn"
                  :error-messages="
                    errors.collect(language.dapAnDung, 'frmTaoCauHoi')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmTaoCauHoi"
                  :data-vv-name="language.dapAnDung"
                  class="mt-0"
                ></v-autocomplete>
              </template>
            </v-col>
            <v-col cols="12" class="py-0" v-if="cauHoi.dangCauHoiId === 1">
              <span class="q-input-label mb-2">{{ language.dienDapAn }}</span>
              <v-text-field
                v-model="cauHoi.giaTriDapAn"
                solo
                flat
                :error-messages="errors.collect(language.dapAn, 'frmTaoCauHoi')"
                v-validate="'required'"
                data-vv-scope="frmTaoCauHoi"
                :data-vv-name="language.dapAn"
                class="mt-0"
              ></v-text-field>
            </v-col>
            <v-col
              cols="12"
              class="py-0"
              v-if="
                cauHoi.dangCauHoiId &&
                cauHoi.dangCauHoiId !== 1 &&
                cauHoi.dangCauHoiId !== 7 &&
                cauHoi.dangCauHoiId !== 8
              "
            >
              <div class="d-flex align-center mb-3">
                <span class="q-input-label">{{ language.danhSachDapAn }}</span>
                <v-spacer></v-spacer>
                <v-btn
                  height="34"
                  class="bg-gradient--lightblue elevation-0 px-3 ml-1"
                  dark
                  @click="showModalThemSuaDapAn(false, {})"
                  >{{ language.themMoi }}</v-btn
                >
              </div>

              <v-card flat>
                <v-data-table
                  :loading="loading"
                  :items="dsDapAn"
                  :headers="tableHeader"
                >
                  <template v-slot:item.thaotac="{ item }">
                    <v-btn
                      fab
                      x-small
                      dark
                      depressed
                      :loading="loading"
                      class="bg-gradient--lightblue ma-1"
                      @click="showModalThemSuaDapAn(true, item)"
                    >
                      <v-icon small>edit</v-icon>
                    </v-btn>
                    <v-btn
                      fab
                      x-small
                      dark
                      depressed
                      :loading="loading"
                      class="bg-gradient--cherry ma-1"
                      @click="confirmDeleteDapAn(item)"
                    >
                      <v-icon small>delete</v-icon>
                    </v-btn>
                  </template>
                </v-data-table>
              </v-card>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="pa-4">
        <v-btn
          :loading="loading"
          block
          class="bg-gradient--lightblue elevation-0"
          dark
          @click.native="save"
          >{{ isUpdate ? language.capNhat : language.them }}</v-btn
        >
      </v-card-actions>
    </v-card>
    <v-dialog v-model="dialogConfirmDeleteDapAn" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteDapAn = false" text
            >{{ language.huy }}</v-btn
          >
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteDapAn"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-add-edit-dap-an
      ref="modalAddEditDapAn"
      @added="onDapAnAdded"
      @updated="onDapAnUpdated"
    ></modal-add-edit-dap-an>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { CauHoiDTO } from "@/models/TestOnline/CauHoiDTO";
import CauHoiApi from "../../apiResources/CauHoiApi";
import DangCauHoiApi from "@/apiResources/DangCauHoiApi";
import DapAnCauHoiApi from "@/apiResources/DapAnCauHoiApi";
import { DangCauHoiDTO } from "../../models/TestOnline/DangCauHoiDTO";
import { DapAnCauHoiDTO } from "../../models/TestOnline/DapAnCauHoiDTO";
import ModalAddEditDapAn from "./ModalAddEditDapAn.vue";
import { KhoCauHoiDTO } from "../../models/TestOnline/KhoCauHoiDTO";
import KhoCauHoiApi from "@/apiResources/KhoCauHoiApi";
import MucDoApi from "@/apiResources/MucDoApi";
import { MucDoDTO } from "@/models/TestOnline/MucDoDTO";
export default Vue.extend({
  components: { ModalAddEditDapAn },
  data() {
    return {
      language: this.$store.state.language().component.modalAddEditCauHoi,
      cauHoiId: 0 as number,
      isUpdate: false,
      dialog: false,
      dialogConfirmDeleteDapAn: false,
      loading: false,
      loadingAnhBaiViet: false,
      valid: false,
      cauHoi: {} as CauHoiDTO,
      dsDangCauHoi: [] as DangCauHoiDTO[],
      dsKhoCauHoi: [] as KhoCauHoiDTO[],
      dsMucDo: [] as MucDoDTO[],
      tableHeader: [
        {
          text: this.$store.state.language().component.modalAddEditCauHoi.thuTu,
          value: "thuTu",
          align: "center",
          sortable: false,
        },
        {
          text:this.$store.state.language().component.modalAddEditCauHoi.tenDapAn,
          value: "tenDapAn",
          align: "left",
          sortable: false,
          width: "400px",
        },
        {
          text: this.$store.state.language().component.modalAddEditCauHoi.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
      ],
      dsDapAn: [] as DapAnCauHoiDTO[],
      dsDapAnDung: [] as any[],
      dapAnSelected: {} as DapAnCauHoiDTO,
      HOST: process.env.VUE_APP_ROOT_API,
      editorConfig: {
        height: 120,
        language: "vi",
        toolbarGroups: [
          { name: "document", groups: ["mode", "document", "doctools"] },
          { name: "clipboard", groups: ["clipboard", "undo"] },
          {
            name: "editing",
            groups: ["find", "selection", "spellchecker", "editing"],
          },
          { name: "forms", groups: ["forms"] },
          { name: "basicstyles", groups: ["basicstyles", "cleanup"] },
          {
            name: "paragraph",
            groups: ["list", "indent", "blocks", "align", "bidi", "paragraph"],
          },
          { name: "links", groups: ["links"] },
          { name: "insert", groups: ["insert"] },
          { name: "styles", groups: ["styles"] },
          { name: "colors", groups: ["colors"] },
          { name: "tools", groups: ["tools"] },
          { name: "others", groups: ["others"] },
          { name: "about", groups: ["about"] },
        ],
        removeButtons:
          "NewPage,ExportPdf,Preview,Print,Templates,Save,PasteText,PasteFromWord,Replace,Scayt,CopyFormatting,RemoveFormat,Anchor,Styles,Format,Font,ShowBlocks",
      },
    };
  },
  computed: {
    isMultipleSelect(): any {
      if (
        (this.cauHoi && this.cauHoi.dangCauHoiId === 2) ||
        this.cauHoi.dangCauHoiId === 4
      )
        return true;
      else return false;
    },
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, id: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.getDSDangCauHoi();
      this.getDSKhoCauHoi();
      this.getDSMucDo();
      if (isUpdate) {
        this.cauHoiId = id;
        this.getCauHoiById(id);
        this.getDapAnCauHoi(id);
      } else {
        this.cauHoi = {
          dangCauHoiId: 5,
          mucDoId: 1,
          tenCauHoi: "",
        } as CauHoiDTO;
        this.dsDapAn = [];
        this.dsDapAnDung = [];
      }
    },
    getSuggestKyHieu(khoCauHoiId: number) {
      CauHoiApi.getSuggestKyHieu(khoCauHoiId)
        .then((res) => {
          Vue.set(this.cauHoi, "kyHieu", res.kyHieu);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    showModalThemSuaDapAn(isUpdate: boolean, dapAn: DapAnCauHoiDTO) {
      let index = this.dsDapAn.indexOf(dapAn);
      let currentThuTu = this.dsDapAn.length;
      (this.$refs.modalAddEditDapAn as any).show(
        isUpdate,
        dapAn,
        index,
        currentThuTu
      );
    },
    onChangedDangCauHoi() {
      if (
        this.cauHoi.dangCauHoiId === 1 ||
        this.cauHoi.dangCauHoiId === 7 ||
        this.cauHoi.dangCauHoiId === 8
      ) {
        this.dsDapAn = [];
        this.dsDapAnDung = [];
      } else {
        this.dsDapAnDung = [];
      }
    },
    showChonDapAnDung() {
      if (
        this.cauHoi &&
        this.cauHoi.dangCauHoiId !== null &&
        this.cauHoi.dangCauHoiId !== 1 &&
        this.cauHoi.dangCauHoiId !== 7 &&
        this.cauHoi.dangCauHoiId !== 8 &&
        this.dsDapAn &&
        this.dsDapAn.length !== 0
      )
        return true;
      else return false;
    },
    getDSDangCauHoi() {
      DangCauHoiApi.getDangCauHoi({ itemsPerPage: -1 }).then((res) => {
        this.dsDangCauHoi = res.data;
      });
    },
    getDSKhoCauHoi() {
      KhoCauHoiApi.getKhoCauHoi({ itemsPerPage: -1 }).then((res) => {
        this.dsKhoCauHoi = res.data;
      });
    },
    getDSMucDo() {
      MucDoApi.getMucDo({ itemsPerPage: -1 }).then((res) => {
        this.dsMucDo = res.data;
      });
    },
    getCauHoiById(id: number) {
      CauHoiApi.getCauHoiById(id)
        .then((res) => {
          this.cauHoi = res;
          let val = "";
          try {
            val = JSON.parse(res.giaTriDapAn);
          } catch (e) {
            val = res.giaTriDapAn;
          }
          if (Array.isArray(val)) {
            this.dsDapAnDung = val;
          }
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDapAnCauHoi(cauHoiId: number) {
      DapAnCauHoiApi.getDapAnCauHoi({ cauHoiId: cauHoiId, itemsPerPage: -1 })
        .then((res) => {
          this.dsDapAn = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
    onDapAnAdded(dapAn: any) {
      this.dsDapAn.push(dapAn);
    },
    onDapAnUpdated(dapAn: any, index: number) {
      Vue.set(this.dsDapAn, index, dapAn);
    },
    confirmDeleteDapAn(dapAn: any): void {
      this.dialogConfirmDeleteDapAn = true;
      this.dapAnSelected = dapAn;
    },
    deleteDapAn(): void {
      let index = this.dsDapAn.indexOf(this.dapAnSelected);
      this.dsDapAn.splice(index, 1);
      this.dialogConfirmDeleteDapAn = false;
    },
    save(): void {
      this.$validator.validateAll("frmTaoCauHoi").then((res) => {
        if (res) {
          this.loading = true;
          this.cauHoi.dapAnCauHoi = this.dsDapAn;
          if (
            this.cauHoi.dangCauHoiId === 2 ||
            this.cauHoi.dangCauHoiId === 4
          ) {
            this.cauHoi.giaTriDapAn = JSON.stringify(this.dsDapAnDung);
          }
          if (this.isUpdate) {
            CauHoiApi.updateCauHoi(this.cauHoi.id, this.cauHoi)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.dialog = false;
                this.$emit("updated");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai5);
              });
          } else {
            CauHoiApi.createCauHoi(this.cauHoi)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai6);
                this.dialog = false;
                this.$emit("updated");
              })
              .catch((err) => {
                if (err.response && err.response.data) {
                  this.$snotify.error(err.response.data.join(";"));
                } else {
                  this.$snotify.error(this.language.thatBai7);
                }
                this.loading = false;
              });
          }
        } else {
          this.$snotify.error(this.language.thatBai8);
        }
      });
    },
  },
});
</script>
<style>
.box-noidung
  .v-textarea
  .v-input__control
  .v-input__slot
  .v-text-field__slot
  textarea {
  margin-top: 4px !important;
}
.box-noidung .v-textarea .v-input__control .v-input__slot {
  margin-bottom: 6px;
}
/* .box-noidung .v-text-field.v-text-field--solo .v-input__control{
    min-height: 38px;
} */
</style>
