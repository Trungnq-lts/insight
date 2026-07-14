<template>
  <v-dialog
    v-model="dialog"
    max-width="700"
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
            <span class="q-input-label">{{ language.tenMau }}</span>
            <v-text-field
              v-model="mauTinNhan.tenMau"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.tenMau, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenMau"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.ghiChu }}</span>
            <v-textarea
              v-model="mauTinNhan.ghiChu"
              class="mt-0 custom-textarea"
              solo
              flat
              dense
              rows="1"
              auto-grow
            ></v-textarea>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <div class="d-flex align-center mb-3">
              <span class="q-input-label">{{ language.tinNhan }}</span>
              <v-spacer></v-spacer>
              <v-btn
                height="34"
                class="bg-gradient--lightblue elevation-0 px-3 ml-1"
                dark
                @click="showModalThemSuaTinNhan(false, {})"
                >{{ language.themMoi }}</v-btn
              >
            </div>

            <v-data-table
              :items="danhSachTinNhan"
              :headers="tableHeader"
              :loading="loading"
              class="q-datatable"
            >
              <template v-slot:item.thaotac="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  class="bg-gradient--lightblue mx-1 my-2"
                  @click="showModalThemSuaTinNhan(true, item)"
                >
                  <v-icon small>edit</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  class="bg-gradient--cherry mx-1 my-2"
                  @click="confirmDeleteTinNhan(item)"
                >
                  <v-icon small>delete</v-icon>
                </v-btn>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-3">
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
    <v-dialog v-model="dialogConfirmDeleteTinNhan" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.coChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteTinNhan = false" text
            >Hủy</v-btn
          >
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteTinNhan"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-add-edit-tin-nhan
      ref="modalAddEditTinNhan"
      @added="onTinNhanAdded"
      @updated="onTinNhanUpdated"
    ></modal-add-edit-tin-nhan>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { MauTinNhanDTO } from "../../models/MarketingTools/MauTinNhanDTO";
import MauTinNhanApi from "../../apiResources/MarketingTools/MauTinNhanApi";
import { TinNhanDTO } from "@/models/MarketingTools/TinNhanDTO";
import ModalAddEditTinNhan from "./ModalAddEditTinNhan.vue";
export default Vue.extend({
  components: { ModalAddEditTinNhan },
  data() {
    return {
      language: this.$store.state.language().component.marketingAddEditMauTin,
      isUpdate: false,
      dialog: false,
      mauTinNhan: {} as MauTinNhanDTO,
      loading: false,
      danhSachTinNhan: [] as TinNhanDTO[],
      tinNhan: {} as TinNhanDTO,
      dialogConfirmDeleteTinNhan: false,
      tinNhanSelected: {} as TinNhanDTO,
      tableHeader: [
        {
          text: this.$store.state.language().component.marketingAddEditMauTin
            .thuTu,
          value: "thuTu",
          align: "center",
          sortable: false,
          width: 100,
        },
        {
          text: this.$store.state.language().component.marketingAddEditMauTin
            .noiDung,
          value: "noiDung",
          align: "start",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.marketingAddEditMauTin
            .thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 110,
        },
      ],
      totalItems: 0 as number | undefined,
    };
  },
  methods: {
    show(isUpdate: boolean, mauTinNhanId: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      if (isUpdate) {
        this.getMauTinNhanById(mauTinNhanId);
      } else {
        this.mauTinNhan = {} as MauTinNhanDTO;
        this.danhSachTinNhan = [];
      }
    },
    hide() {
      this.dialog = false;
    },
    showModalThemSuaTinNhan(isUpdate: boolean, tinNhan: TinNhanDTO) {
      let index = this.danhSachTinNhan.indexOf(tinNhan);
      (this.$refs.modalAddEditTinNhan as any).show(isUpdate, tinNhan, index);
    },
    updateThuTu() {
      this.danhSachTinNhan.map((x: TinNhanDTO, index) => {
        x.thuTu = index + 1;
        return x;
      });
    },
    onTinNhanAdded(tinNhan: any) {
      this.danhSachTinNhan.push(tinNhan);
      this.updateThuTu();
    },
    onTinNhanUpdated(tinNhan: TinNhanDTO, index: number) {
      if (this.danhSachTinNhan[index].thuTu === tinNhan.thuTu) {
        Vue.set(this.danhSachTinNhan, index, tinNhan);
        return;
      }
      if (
        this.danhSachTinNhan.filter((x) => x.thuTu === tinNhan.thuTu).length > 0
      )
        this.$snotify.error(
          this.language.thuTu + tinNhan.thuTu + this.language.daTonTai
        );
      else Vue.set(this.danhSachTinNhan, index, tinNhan);
    },
    confirmDeleteTinNhan(tinNhan: any): void {
      this.dialogConfirmDeleteTinNhan = true;
      this.tinNhanSelected = tinNhan;
    },
    deleteTinNhan(): void {
      let index = this.danhSachTinNhan.indexOf(this.tinNhanSelected);
      this.danhSachTinNhan.splice(index, 1);
      this.updateThuTu();
      this.dialogConfirmDeleteTinNhan = false;
    },
    getMauTinNhanById(mauTinNhanId: number) {
      this.loading = true;
      MauTinNhanApi.getMauTinNhanById(mauTinNhanId)
        .then((res) => {
          this.mauTinNhan = res;
          if (res.tinNhans) this.danhSachTinNhan = res.tinNhans;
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
          if (this.danhSachTinNhan.length !== 0) {
            this.mauTinNhan.tinNhans = this.danhSachTinNhan;
            if (this.isUpdate) {
              this.loading = true;
              MauTinNhanApi.updateMauTinNhan(
                this.mauTinNhan.id,
                this.mauTinNhan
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
              MauTinNhanApi.createMauTinNhan(this.mauTinNhan)
                .then((res) => {
                  this.loading = false;
                  this.$snotify.success(this.language.thatBai4);
                  this.$emit("updated");
                  this.hide();
                })
                .catch((err) => {
                  this.loading = false;
                  this.$snotify.error(this.language.thatBai5);
                });
            }
          } else
            this.$snotify.error(
            this.language.thatBai6
            );
        }
      });
    },
  },
});
</script>
