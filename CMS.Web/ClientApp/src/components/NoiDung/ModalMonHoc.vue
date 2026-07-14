<template>
  <v-dialog
    v-model="dialog"
    scrollable
    persistent
    fullscreen
    transition="dialog-bottom-transition"
    :retain-focus="false"
  >
    <v-card>
      <q-card-title
        :title="`${isUpdate ? language.capNhat : language.themMoi} ${
          monHoc && monHoc.tenMon ? monHoc.tenMon : ''
        }`"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="pb-0">
        <v-row>
          <v-col cols="12" md="3" class="pt-10">
            <div class="d-flex justify-center">
              <v-avatar
                width="240"
                height="300"
                class="avatar-border q-card-shadow grey lighten-2 rounded-lg"
              >
                <v-img
                  :src="
                    monHoc.linkIcon
                      ? HOST + '/api/fileupload/download/' + monHoc.linkIcon
                      : '/static/img/default-avatar.png'
                  "
                ></v-img>
              </v-avatar>
            </div>
            <div class="d-flex justify-center mt-6">
              <input
                type="file"
                accept="image/*"
                style="display: none"
                ref="inpFile"
                id="inpFile"
                @change="changePhoto"
              />
              <v-btn
                height="39"
                depressed
                dark
                :loading="loading"
                class="bg-gradient--lightblue rounded-lg mb-1"
                @click="$refs.inpFile.click()"
              >
                {{ monHoc.linkIcon ? language.thayDoiAnh : language.themAnh }}
              </v-btn>
            </div>
          </v-col>
          <v-col cols="12" md="9" class="pt-md-6">
            <v-row class="wrapper-filters">
              <v-col cols="12" md="3" class="py-0 pr-md-1">
                <span class="q-input-label">{{ language.tenMon }}</span>
                <v-text-field
                  solo
                  flat
                  dense
                  class="mt-0"
                  v-model="monHoc.tenMon"
                  :error-messages="
                    errors.collect(language.tenMon, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.tenMon"
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="3" class="py-0 pr-md-1">
                <span class="q-input-label">{{ language.kyHieu }}</span>
                <v-text-field
                  solo
                  flat
                  dense
                  class="mt-0"
                  v-model="monHoc.kyHieu"
                  :error-messages="
                    errors.collect(language.kyHieu, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.kyHieu"
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="3" class="py-0 pr-md-1">
                <span class="q-input-label">{{ language.gioiHanNgay }}</span>
                <v-text-field
                  solo
                  flat
                  dense
                  class="mt-0"
                  v-model.number="monHoc.soNgayHoanThanh"
                  type="number"
                  :error-messages="
                    errors.collect(language.gioiHan, 'frmAddEdit')
                  "
                  v-validate="''"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.gioiHan"
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="3" class="py-0">
                <span class="q-input-label">{{ language.tiLeCanDat }}</span>
                <v-text-field
                  solo
                  flat
                  dense
                  class="mt-0"
                  v-model.number="monHoc.tiLeCanDat"
                  type="number"
                  readonly
                  :error-messages="
                    errors.collect(language.tiLeCanDat, 'frmAddEdit')
                  "
                  v-validate="''"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.tiLeCanDat"
                ></v-text-field>
              </v-col>
              <v-col v-if="hien" cols="12" class="pt-0 d-flex align-center">
                <span class="q-input-label">{{ language.khoaHoc }}</span>
                <v-chip
                  class="mx-1 bg-gradient--lightblue"
                  v-for="(mh, i) in monHoc.tenKhoaHoc"
                  :key="i"
                  dark
                  >{{ mh }}</v-chip
                >
              </v-col>
              <v-col cols="12" class="pt-0">
                <span class="q-input-label">{{ language.vietGioiThieu }}</span>
                <v-ckeditor
                  v-model="monHoc.gioiThieu"
                  :config="editorConfig"
                ></v-ckeditor>
              </v-col>
            </v-row>
          </v-col>
        </v-row>
        <v-row v-if="hien">
          <v-col cols="12" class="d-flex pb-2">
            <span class="q-input-label d-flex align-center">{{
              language.phanHoc
            }}</span>
            <v-spacer></v-spacer>
            <v-btn
              dark
              depressed
              class="bg-gradient--lightblue"
              @click="showModalThemSuaChiTietMon(false, 0)"
              >{{ language.themMoi }}</v-btn
            >
          </v-col>
          <v-col cols="12" class="pt-0">
            <v-data-table
              hide-details
              :loading="loading"
              :items="dsChiTietMonHoc"
              :headers="tableHeader"
              @update:options="getChiTietMonHoc"
              :options.sync="searchParamsChiTietMonHoc"
              :server-items-length="totalChiTietMonHoc"
            >
              <template v-slot:item.thaotac="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--lightblue ma-1"
                  @click="showModalThemSuaChiTietMon(true, item.id)"
                >
                  <v-icon small>mdi-square-edit-outline</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--cherry ma-1"
                  @click="confirmDelete1(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.phan="{ item }"
                >{{ item.kyHieu }}-{{ item.soThuTuHoc }}:
                {{ item.tenChiTietMonHoc }}</template
              >
              <template v-slot:item.baiTap="{ item }"
                >{{ item.soBaiCanDat }} / {{ item.tongSoBaiTap }}</template
              >
              <template v-slot:item.trangThai="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--lightblue ma-1"
                  @click="capNhatTrangThaiChiTietMon(item)"
                >
                  <v-icon>{{
                    item.trangThai ? "mdi-eye" : "mdi-eye-off"
                  }}</v-icon>
                </v-btn>
              </template>
            </v-data-table>
          </v-col>

          <v-col cols="12" class="d-flex align-center justify-end">
            <span class="q-input-label">{{ language.danhSachBaiTap }}</span>
            <v-spacer></v-spacer>
            <div>
              <v-autocomplete
                v-model="searchParamsBaiTap.chiTietMonHocId"
                :disabled="isUpdating"
                :items="dsChiTietMonHoc"
                hide-details
                color="blue-grey lighten-2"
                :placeholder="language.chonPhanHoc"
                solo
                flat
                dense
                class="mt-0 wrapper-filters"
                @change="getBaiTap(searchParamsBaiTap)"
                item-text="kyHieu"
                clearable
                item-value="id"
              >
                <template v-slot:selection="data"
                  >{{ data.item.kyHieu }} - {{ data.item.soThuTuHoc }}</template
                >
                <template v-slot:item="data">
                  <template
                    >{{ data.item.kyHieu }} -
                    {{ data.item.soThuTuHoc }}</template
                  >
                </template>
              </v-autocomplete>
            </div>
            <v-btn
              dark
              depressed
              class="bg-gradient--lightblue ml-3"
              @click="showModalThemSuaBaiTap(false, 0)"
              >{{ language.themMoi }}
            </v-btn>
          </v-col>
          <v-col cols="12" class="py-0">
            <v-data-table
              hide-details
              :loading="loading"
              :items="dsBaiTap"
              :headers="tableHeaderBaiTap"
              @update:options="getBaiTap"
              :options.sync="searchParamsBaiTap"
              :server-items-length="totalItems"
            >
              <template v-slot:item.thaotac="{ item }">
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--lightblue ma-1"
                  @click="showModalThemSuaBaiTap(true, item.id)"
                >
                  <v-icon small>mdi-square-edit-outline</v-icon>
                </v-btn>
                <v-btn
                  fab
                  x-small
                  dark
                  depressed
                  :loading="loading"
                  class="bg-gradient--cherry ma-1"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.mucDo="{ item }">{{
                item.mucDo == 1
                  ? language.de
                  : item.mucDo == 2
                  ? language.trungBinh
                  : item.mucDo == 3
                  ? language.kho
                  : item.mucDo == 4
                  ? language.tongHop
                  : ""
              }}</template>
              <template v-slot:item.laBatBuoc="{ item }">
                <span v-if="item.laBatBuoc === true">Có</span>
                <span v-else>Không</span>
              </template>
              <template v-slot:item.phan="{ item }"
                >{{ item.chiTietMonHoc.kyHieu }}-{{
                  item.chiTietMonHoc.soThuTuHoc
                }}</template
              >
            </v-data-table>
          </v-col>
        </v-row>
      </v-card-text>
      <!-- <v-divider class="grey lighten-2"></v-divider> -->
      <v-card-actions class="px-4 pb-4 pt-3 d-flex justify-center">
        <v-btn
          dark
          depressed
          class="bg-gradient--lightblue px-5"
          @click.native="save"
          :loading="loading"
          :disabled="loading"
          >{{ isUpdate ? language.capNhat : language.luu }}</v-btn
        >
      </v-card-actions>
      <modal-them-su-chi-tiet-mon
        ref="modalThemSuChiTietMon"
        @getLaiDsChiTietMon="getChiTietMonHoc(searchParamsChiTietMonHoc)"
      ></modal-them-su-chi-tiet-mon>
      <modal-them-sua-bai-tap
        ref="modalThemSuaBaiTap"
        @getLaiDs="getBaiTap(searchParamsBaiTap)"
      ></modal-them-sua-bai-tap>
      <v-dialog v-model="dialogConfirmDelete1" max-width="290">
        <v-card>
          <v-card-title class="headline">{{
            language.xacNhanXoa
          }}</v-card-title>
          <v-card-text class="pt-3">{{
            language.banCoChacMuonXoa
          }}</v-card-text>
          <v-card-actions>
            <v-spacer></v-spacer>
            <v-btn
              :disabled="deleting"
              @click.native="dialogConfirmDelete1 = false"
              text
              >{{ language.huy }}</v-btn
            >
            <v-btn
              :disabled="deleting"
              :loading="deleting"
              color="red darken-1"
              @click="deleteItem"
              text
              >{{ language.xacNhan }}</v-btn
            >
          </v-card-actions>
        </v-card>
      </v-dialog>
      <v-dialog v-model="dialogConfirmDelete" max-width="290">
        <v-card>
          <v-card-title class="headline">{{
            language.xacNhanXoa
          }}</v-card-title>
          <v-card-text class="pt-3">{{
            language.banCoChacMuonXoa
          }}</v-card-text>
          <v-card-actions>
            <v-spacer></v-spacer>
            <v-btn
              :disabled="deleting"
              @click.native="dialogConfirmDelete = false"
              text
              >{{ language.huy }}</v-btn
            >
            <v-btn
              :disabled="deleting"
              :loading="deleting"
              color="red darken-1"
              @click="deleteItemBaiTap"
              text
              >{{ language.xacNhan }}</v-btn
            >
          </v-card-actions>
        </v-card>
      </v-dialog>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { MonHocDTO } from "../../models/MonHocDTO";
import ModalThemSuChiTietMon from "./ModalThemSuChiTietMon.vue";
import ModalThemSuaBaiTap from "./ModalThemSuaBaiTap.vue";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import { ChiTietMonHocDTO } from "../../models/ChiTietMonHocDTO";
import { BaiTapDTO } from "../../models/BaiTapDTO";
import BaiTapApi, { GetBaiTapParams } from "@/apiResources/BaiTapApi";
import ChiTietMonHocApi, {
  GetChiTietMonHocParams,
} from "@/apiResources/ChiTietMonHocApi";
// import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
// import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import FileUploadApi from "@/apiResources/FileUploadApi";

export default Vue.extend({
  components: {
    ModalThemSuChiTietMon,
    ModalThemSuaBaiTap,
  },
  computed: {},
  data() {
    return {
      language: this.$store.state.language().component.monHoc,
      dsChiTietMonHoc: [] as ChiTietMonHocDTO[],
      dsBaiTap: [] as BaiTapDTO[],
      monHoc: {} as MonHocDTO,
      baiTap: {} as BaiTapDTO,
      searchParamsMonHoc: { itemsPerPage: 10 } as GetMonHocParams,
      id: 0 as number,
      dialogConfirmDelete1: false,
      dialogConfirmDelete: false,
      loading: false,
      isUpdating: false,
      deleting: false,
      selected: {} as any,
      editorConfig: {
        height: 160,
        language: "vi",
        toolbarGroups: [
          { name: "document", groups: ["mode", "document", "doctools"] },
          { name: "clipboard", groups: ["clipboard", "undo"] },
          {
            name: "editing",
            groups: ["find", "selection", "spellchecker", "editing"],
          },
          { name: "forms", groups: ["forms"] },
          "/",
          { name: "basicstyles", groups: ["basicstyles", "cleanup"] },
          {
            name: "paragraph",
            groups: ["list", "indent", "blocks", "align", "bidi", "paragraph"],
          },
          { name: "links", groups: ["links"] },
          { name: "insert", groups: ["insert"] },
          "/",
          { name: "styles", groups: ["styles"] },
          { name: "colors", groups: ["colors"] },
          { name: "tools", groups: ["tools"] },
          { name: "others", groups: ["others"] },
          { name: "about", groups: ["about"] },
        ],
      },
      row: "all",
      hien: false,
      isUpdate: false,
      dialog: false,
      searchParamsBaiTap: { itemsPerPage: 10 } as GetBaiTapParams,
      searchParamsChiTietMonHoc: { itemsPerPage: 10 } as GetChiTietMonHocParams,
      taiKhoan: {} as any,
      HOST: process.env.VUE_APP_ROOT_API,
      tableHeader: [
        { text: this.$store.state.language().component.monHoc.phan, value: "phan", sortable: false },
        {
          text: this.$store.state.language().component.monHoc.canDat,
          value: "baiTap",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.monHoc.hocLieu,
          value: "hocLieu",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.monHoc.anHien,
          value: "trangThai",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.monHoc.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
      ],
      tableHeaderBaiTap: [
        { text: this.$store.state.language().component.monHoc.phan, value: "phan", sortable: false, align: "center" },
        { text: "No", value: "kyHieuBaiTap", sortable: false, align: "center" },
        { text: this.$store.state.language().component.monHoc.tieuDe, value: "tieuDe", sortable: false, align: "center" },
        { text: this.$store.state.language().component.monHoc.doKho, value: "mucDo", sortable: false, align: "center" },
        {
          text: this.$store.state.language().component.monHoc.batBuoc,
          value: "laBatBuoc",
          sortable: false,
          align: "center",
        },
        {
          text:this.$store.state.language().component.monHoc.thaoTac,
          value: "thaotac",
          sortable: false,
          align: "center",
        },
      ],
      totalItems: 0 as number | undefined,
      totalChiTietMonHoc: 0 as number | undefined,
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
    confirmDelete1(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete1 = true;
    },
    deleteItem(): void {
      this.deleting = true;

      ChiTietMonHocApi.deleteChiTietMonHoc(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai1);
          this.getChiTietMonHoc(this.searchParamsChiTietMonHoc);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai2);
        });
      this.dialogConfirmDelete1 = false;
      this.deleting = false;
    },
    deleteItemBaiTap(): void {
      this.deleting = true;
      // call api delete
      BaiTapApi.deleteBaiTap(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai3);
          this.getBaiTap(this.searchParamsBaiTap);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai4);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    capNhatTrangThaiChiTietMon(item: any) {
      item.trangThai = !item.trangThai;
      item.monHoc = undefined;
      this.loading = true;
      ChiTietMonHocApi.updateChiTietMonHoc(item.id, item)
        .then((res) => {
          this.loading = false;
          this.getChiTietMonHoc(this.searchParamsChiTietMonHoc);
          // this.$emit("getLaiDs");
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai5);
        });
    },
    getMonHocById(id: number) {
      this.loading = true;
      MonHocApi.getMonHocById(id)
        .then((res) => {
          this.monHoc = res;
          this.loading = false;
          // this.getChiTietMonHoc(this.searchParamsChiTietMonHoc);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai6);
        });
    },
    getBaiTap(searchParamsBaiTap: GetBaiTapParams): void {
      this.loading = true;
      BaiTapApi.getBaiTap(searchParamsBaiTap)
        .then((res) => {
          this.dsBaiTap = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai7);
        });
    },
    getChiTietMonHoc(searchParamsChiTietMonHoc: GetChiTietMonHocParams): void {
      this.loading = true;
      ChiTietMonHocApi.getChiTietMonHoc(searchParamsChiTietMonHoc)
        .then((res) => {
          this.dsChiTietMonHoc = res.data;
          this.totalChiTietMonHoc = res.pagination.totalItems;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error("Get data failed!");
        });
    },
    showModalThemSuaChiTietMon(isUpdate: boolean, id: number) {
      (this.$refs.modalThemSuChiTietMon as any).show(
        isUpdate,
        id,
        this.monHoc.id
      );
    },
    showModalThemSuaBaiTap(isUpdate: boolean, id: number) {
      (this.$refs.modalThemSuaBaiTap as any).show(
        isUpdate,
        id,
        this.dsChiTietMonHoc
      );
    },
    show(isUpdate: boolean, id: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.monHoc.gioiThieu = " ";
      this.isUpdate = isUpdate;
      this.id = id;
      this.searchParamsChiTietMonHoc.monHocId = id;
      this.searchParamsBaiTap.monHocId = id;
      this.hien = isUpdate;
      if (isUpdate) {
        this.getMonHocById(id);
        this.getChiTietMonHoc(this.searchParamsChiTietMonHoc);
        this.getBaiTap(this.searchParamsBaiTap);
      } else {
        this.monHoc = { gioiThieu: " " } as MonHocDTO;
      }
    },
    changePhoto(): void {
      var formData = new FormData();
      let image = (document.getElementById("inpFile") as any).value;
      if (
        image
          .toLowerCase()
          .match(
            /(\.jpg|\.png|\.JPG|\.PNG|\.jpeg|\.JPEG|\.svg|\.SVG|\.gif|\.GIF)$/
          )
      ) {
        let inpFile = document.querySelector("#inpFile") as any;
        if (inpFile.files[0].size > 1024 * 1024) {
          this.$snotify.error(this.language.thatBai8);
        } else {
          formData.append("img", inpFile.files[0]);
          inpFile.value = null;
          FileUploadApi.upload(formData)
            .then((res) => {
              this.monHoc.linkIcon = res.key;
            })
            .catch((res) => {
              this.$snotify.error(this.language.thatBai9);
            });
        }
      } else {
        this.$snotify.error(this.language.thatBai10);
      }
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            MonHocApi.updateMonHoc(this.id, this.monHoc)
              .then((res) => {
                this.monHoc = res;
                this.loading = false;
                this.$snotify.success(this.language.thatBai11);
                this.isUpdate = true;
                this.hide();
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai12);
              });
          } else {
            MonHocApi.createMonHoc(this.monHoc)
              .then((res) => {
                this.monHoc = res;
                this.searchParamsChiTietMonHoc.monHocId = res.id;
                this.searchParamsBaiTap.monHocId = res.id;
                this.isUpdate = true;
                this.hien = true;
                this.loading = false;
                this.$snotify.success(this.language.thatBai13);
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai14);
              });
          }
        }
      });
    },
  },
});
</script>
