<template>
  <v-dialog
    v-model="dialog"
    scrollable
    max-width="900"
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhat : language.themMoiKhoaHoc"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text>
        <v-form v-model="valid" scope="frmAddEdit">
          <v-row class="mt-3 wrapper-filters">
            <v-col
              cols="12"
              class="py-0"
              v-if="khoaHoc.anhDaiDien || khoaHoc.linkAnhMinhHoa"
            >
              <v-row>
                <v-col cols="12" md="6" class="pt-2" v-if="khoaHoc.anhDaiDien">
                  <span class="q-label mb-1">{{ language.anhDaiDien }}</span>
                  <v-img
                    height="200"
                    class="grey lighten-2"
                    :src="
                      HOST + '/api/fileupload/download/' + khoaHoc.anhDaiDien
                    "
                    aspect-ratio="0.75"
                    contain
                  ></v-img>
                </v-col>
                <v-col
                  cols="12"
                  md="6"
                  class="pt-2"
                  v-if="khoaHoc.linkAnhMinhHoa"
                >
                  <span class="q-label mb-1">{{ language.anhMinhHoa }}</span>
                  <v-img
                    height="200"
                    class="grey lighten-2"
                    :src="
                      HOST +
                      '/api/fileupload/download/' +
                      khoaHoc.linkAnhMinhHoa
                    "
                    aspect-ratio="0.75"
                    contain
                  ></v-img>
                </v-col>
              </v-row>
            </v-col>
            <input
              type="file"
              accept=".jpg, .png, .jpeg"
              style="display: none"
              ref="inpFile"
              id="inpFile"
              @change="changePhoto"
            />
            <input
              type="file"
              accept=".jpg, .png, .jpeg"
              style="display: none"
              ref="inpFile1"
              id="inpFile1"
              @change="changePhoto1"
            />
            <v-col cols="12" md="4" class="pa-3 pb-0 pr-md-0">
              <span class="q-label mb-2">{{ language.tenKhoaHoc }}</span>
              <v-text-field
                v-model="khoaHoc.tenKhoa"
                :error-messages="
                  errors.collect(language.tenKhoaHoc, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.tenKhoaHoc"
                solo
                flat
                class="mt-0"
                dense
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="4" class="pa-3 pb-0 pr-md-0">
              <span class="q-label mb-2">{{ language.kyHieu }}</span>
              <v-text-field
                v-validate="{ required: true, max: 5, min: 2 }"
                v-model="khoaHoc.kyHieu"
                :error-messages="errors.collect(language.kyHieu, 'frmAddEdit')"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.kyHieu"
                solo
                flat
                class="mt-0"
                dense
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="4" class="pa-3 pb-0">
              <span class="q-label mb-2">{{ language.trungTam }}</span>
              <v-autocomplete
                solo
                flat
                class="mt-0"
                dense
                v-model="khoaHoc.trungTamId"
                :items="dsTrungTam"
                item-text="tenTrungTam"
                item-value="id"
                :error-messages="
                  errors.collect(language.trungTam, 'frmAddEdit')
                "
                v-validate="'required'"
                data-vv-scope="frmAddEdit"
                :data-vv-name="language.trungTam"
              ></v-autocomplete>
            </v-col>
            <v-col cols="12" md="3" class="pt-0">
              <v-checkbox
                v-model="khoaHoc.hienThi"
                class="mt-0 pt-0"
                hide-details
                color="#1872f2"
              >
                <template v-slot:label>
                  <span class="q-label">Active</span>
                </template>
              </v-checkbox>
            </v-col>
            <v-col cols="12" md="9" class="py-0 px-3 d-flex justify-end">
              <v-btn
                @click="$refs.inpFile.click()"
                depressed
                dark
                class="bg-gradient--lightblue mr-3"
                :loading="loadingAnh"
                >{{ khoaHoc.anhDaiDien ? language.sua : language.them }}
                {{ language.anhDaiDien }}</v-btn
              >
              <v-btn
                depressed
                dark
                @click="$refs.inpFile1.click()"
                :loading="loadingAnh"
                class="bg-gradient--lightblue"
                >{{ khoaHoc.linkAnhMinhHoa ? language.sua : language.them
                }}{{ language.anhMinhHoa }}</v-btn
              >
            </v-col>
            <v-col cols="12" class="pt-0">
              <span class="q-label mb-2">{{ language.vietGioiThieu }}</span>
              <v-ckeditor
                v-model="khoaHoc.gioiThieu"
                :config="editorConfig"
              ></v-ckeditor>
            </v-col>
            <v-col cols="12" class="py-0" v-if="showLoTrinh">
              <v-row>
                <v-col cols="12" class="d-flex">
                  <span style="font-size: 18px; color: #050505">{{
                    language.chuongTrinhHoc
                  }}</span>
                  <v-spacer></v-spacer>
                  <v-btn
                    depressed
                    dark
                    class="bg-gradient--lightblue"
                    small
                    @click="showModalThemSuaCT(false, {})"
                    >{{ language.themMoi }}</v-btn
                  >
                </v-col>
                <v-col cols="12" class="py-0">
                  <v-data-table
                    :loading="loading || loadingbtn"
                    :items="dsGoiKhoaHoc"
                    :headers="headersChuongTrinh"
                    :server-items-length="totalChuongTrinhs"
                  >
                    <template v-slot:item.thaotac="{ item }">
                      <v-btn
                        fab
                        x-small
                        dark
                        depressed
                        class="bg-gradient--lightblue ma-1"
                        @click="showModalThemSuaCT(true, item)"
                      >
                        <v-icon small>edit</v-icon>
                      </v-btn>
                      <v-btn
                        fab
                        x-small
                        dark
                        depressed
                        class="bg-gradient--cherry ma-1"
                        @click="confirmDeleteCT(item)"
                      >
                        <v-icon small>delete</v-icon>
                      </v-btn>
                    </template>
                  </v-data-table>
                </v-col>
              </v-row>
              <v-row>
                <v-col cols="12" class="pb-0">
                  <span style="font-size: 18px; color: #050505">{{
                    language.loTrinhKhoaHoc
                  }}</span>
                </v-col>
                <v-col cols="6" class="pt-2 pb-0">
                  <span class="q-label mb-1">{{ language.mon }}</span>
                  <v-autocomplete
                    solo
                    flat
                    dense
                    class="mt-0"
                    v-model="khoaMonHoc.monHocId"
                    :items="danhSachMonHoc"
                    item-text="tenMon"
                    item-value="id"
                    :error-messages="
                      errors.collect(language.mon, 'formKhoaMonHoc')
                    "
                    v-validate="'required'"
                    data-vv-scope="formKhoaMonHoc"
                    :data-vv-name="language.mon"
                    required
                  ></v-autocomplete>
                </v-col>
                <v-col cols="3" class="px-1 pt-2 pb-0">
                  <span class="q-label mb-1">{{ language.soThuTu }}</span>
                  <v-text-field
                    v-model.number="khoaMonHoc.soThuTu"
                    solo
                    flat
                    dense
                    class="mt-0"
                    type="number"
                    :error-messages="
                      errors.collect(language.soThuTu, 'formKhoaMonHoc')
                    "
                    v-validate="'required|numeric'"
                    data-vv-scope="formKhoaMonHoc"
                    :data-vv-name="language.soThuTu"
                  ></v-text-field>
                </v-col>
                <v-col cols="3" class="d-flex align-center justify-end">
                  <v-btn
                    class="mr-3 bg-gradient--lightblue"
                    fab
                    dark
                    small
                    depressed
                    @click="saveKhoaMonHoc()"
                  >
                    <v-icon>{{
                      isUpdateChiTiet == false ? "add" : "save"
                    }}</v-icon>
                  </v-btn>
                  <v-btn
                    fab
                    dark
                    small
                    depressed
                    class="bg-gradient--lightblue"
                    @click="reload()"
                  >
                    <v-icon>autorenew</v-icon>
                  </v-btn>
                </v-col>

                <v-col cols="12" class="pt-0">
                  <v-data-table
                    :loading="loading || loadingbtn"
                    :items="dskhoaMonHoc"
                    :headers="tableHeader"
                    @update:options="getDSKhoaMonHoc"
                    :options.sync="searchParamsKhoaMonHoc"
                    :server-items-length="totalItems"
                    class="elevation-0"
                  >
                    <template v-slot:body="{}">
                      <tbody>
                        <tr
                          v-for="item in dskhoaMonHoc"
                          :key="item.id"
                          @click.stop="selectedRow(item)"
                          style="cursor: pointer"
                        >
                          <td class="text-center">
                            {{ item.monHoc.kyHieu }}-{{ item.monHoc.tenMon }}
                          </td>
                          <td class="text-center">{{ item.soThuTu }}</td>
                          <td class="text-center">
                            <v-btn
                              fab
                              x-small
                              dark
                              depressed
                              class="bg-gradient--cherry ma-1"
                              @click.stop="confirmDelete(item)"
                            >
                              <v-icon small>delete</v-icon>
                            </v-btn>
                          </td>
                        </tr>
                      </tbody>
                    </template>
                  </v-data-table>
                </v-col>
              </v-row>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-card-actions class="pa-4">
        <v-spacer></v-spacer>
        <v-btn
          class="bg-gradient--lightblue px-4"
          depressed
          dark
          :loading="loading || loadingbtn"
          :disabled="loading || loadingbtn"
          @click.native="save"
          >{{ isUpdate ? language.capNhat2 : language.luu }}</v-btn
        >
      </v-card-actions>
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
              >Hủy</v-btn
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
      <v-dialog v-model="dialogConfirmDeleteCT" max-width="290">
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
              @click.native="dialogConfirmDeleteCT = false"
              text
              >Hủy</v-btn
            >
            <v-btn
              :disabled="deleting"
              :loading="deleting"
              color="red darken-1"
              @click="deleteChuongTrinh"
              text
              >{{ language.xacNhan }}</v-btn
            >
          </v-card-actions>
        </v-card>
      </v-dialog>
      <modal-them-sua-chuong-trinh
        ref="modalThemSuaChuongTrinh"
        @getLaiDs="getDanhSachGoiKhoaHoc"
      ></modal-them-sua-chuong-trinh>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemSuaChuongTrinh from "./ModalThemSuaChuongTrinh.vue";
import { MonHocDTO } from "../../models/MonHocDTO";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import { KhoaHocDTO } from "../../models/KhoaHocDTO";
import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import { KhoaMonHocDTO } from "../../models/KhoaMonHocDTO";
import KhoaMonHocApi, {
  GetKhoaMonHocParams,
} from "@/apiResources/KhoaMonHocApi";
import FileUploadApi from "../../apiResources/FileUploadApi";
import { GoiKhoaHocDTO } from "../../models/GoiKhoaHocDTO";
import GoiKhoaHocApi from "../../apiResources/GoiKhoaHocApi";
import { TrungTamDTO } from "@/models/TrungTamDTO";
import TrungTamApi, { GetTrungTamParams } from "@/apiResources/TrungTamApi";
export default Vue.extend({
  components: {
    ModalThemSuaChuongTrinh,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyKhoaHoc,
      dsTrungTam: [] as TrungTamDTO[],
      valid: false,
      loadingAnh: false,
      HOST: process.env.VUE_APP_ROOT_API,
      isUpdate: false,
      dialog: false,
      isUpdateChiTiet: false,
      dialogConfirmDelete: false,
      dialogConfirmDeleteCT: false,
      showLoTrinh: false,
      khoaMonHoc: {} as KhoaMonHocDTO,
      dskhoaMonHoc: [] as KhoaMonHocDTO[],
      khoaHoc: {} as KhoaHocDTO,
      searchParamsKhoaMonHoc: { itemsPerPage: 10 } as GetKhoaMonHocParams,
      deleting: false,
      selected: {} as any,
      chuongTrinhSelected: {} as any,
      danhSachMonHoc: [] as MonHocDTO[],
      loading: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyKhoaHoc.mon,
          value: "mon",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyKhoaHoc.thuTu,
          value: "soThuTu",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyKhoaHoc.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
      ],
      headersChuongTrinh: [
        {
          text: this.$store.state.language().component.quanLyKhoaHoc
            .tenChuongTrinh,
          value: "goiChuongTrinh.tenGoiChuongTrinh",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyKhoaHoc.thuTu,
          value: "thuTu",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyKhoaHoc.gia,
          value: "giaThanh",
          align: "center",
          sortable: false,
        },
        {
          text:  this.$store.state.language().component.quanLyKhoaHoc.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
      ],
      editorConfig: {
        height: 200,
        language: "vi",
        toolbarGroups: [
          { name: "document", groups: ["mode", "document", "doctools"] },
          { name: "clipboard", groups: ["clipboard", "undo"] },
          { name: "forms" },
          { name: "basicstyles", groups: ["basicstyles"] },
          { name: "colors" },
          { name: "tools" },
          { name: "others" },
          { name: "about" },
          {
            name: "paragraph",
            groups: ["list", "indent", "blocks", "align", "bidi"],
          },
          { name: "links" },
          { name: "insert" },
          { name: "styles" },
        ],
        filebrowserBrowseUrl: "/MediaFilesManager",
        filebrowserImageBrowseUrl: "/MediaFilesManager?type=Images",
        filebrowserUploadUrl: "/MediaFilesManager",
        filebrowserImageUploadUrl: "/MediaFilesManager?type=Images",
      },
      loadingbtn: false,
      totalItems: 0 as number | undefined,
      totalChuongTrinhs: 0 as number | undefined,
      dsGoiKhoaHoc: [] as GoiKhoaHocDTO[],
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    showModalThemSuaCT(isUpdate: boolean, item: any) {
      (this.$refs.modalThemSuaChuongTrinh as any).show(
        isUpdate,
        item,
        this.khoaHoc.id
      );
    },
    getDSKhoaMonHoc(searchParamsKhoaMonHoc: GetKhoaMonHocParams): void {
      searchParamsKhoaMonHoc.khoaHocId = this.khoaHoc.id;
      KhoaMonHocApi.getKhoaMonHoc(searchParamsKhoaMonHoc)
        .then((res) => {
          this.dskhoaMonHoc = res.data;
          this.totalItems = res.pagination.totalItems;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    show(isUpdate: boolean, id: number) {
      this.$validator.errors.clear();
      this.isUpdate = isUpdate;
      this.showLoTrinh = isUpdate;
      this.getMonHocs();
      this.getTrungTams();
      this.khoaMonHoc = {} as KhoaMonHocDTO;
      if (isUpdate) {
        this.getKhoaHocById(id);
        this.searchParamsKhoaMonHoc.khoaHocId = id;
        this.getDanhSachGoiKhoaHoc(id);
      } else {
        this.khoaHoc = { gioiThieu: "" } as KhoaHocDTO;
      }
      this.dialog = true;  
      console.log(this.language.chonMon);
      
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
    deleteItem(): void {
      this.deleting = true;
      // call api delete
      KhoaMonHocApi.deleteKhoaMonHoc(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai2);
          this.getDSKhoaMonHoc(this.searchParamsKhoaMonHoc);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    confirmDeleteCT(item: any): void {
      this.chuongTrinhSelected = item;
      this.dialogConfirmDeleteCT = true;
    },
    deleteChuongTrinh(): void {
      this.deleting = true;
      // call api delete
      GoiKhoaHocApi.deleteGoiKhoaHoc(this.chuongTrinhSelected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai4);
          this.getDanhSachGoiKhoaHoc(this.khoaHoc.id);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai5);
        });
      this.dialogConfirmDeleteCT = false;
      this.deleting = false;
    },
    getKhoaHocById(id: number) {
      this.loading = true;
      KhoaHocApi.getKhoaHocById(id)
        .then((res) => {
          this.khoaHoc = res;
          if (this.khoaHoc.gioiThieu) this.khoaHoc.gioiThieu = " ";
          this.getDSKhoaMonHoc(this.searchParamsKhoaMonHoc);
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai6);
        });
    },
    getMonHocs() {
      MonHocApi.getMonHoc({
        itemsPerPage: -1,
        isInclude: false,
      } as GetMonHocParams)
        .then((res) => {
          this.danhSachMonHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai7);
        });
    },
    reload() {
      this.isUpdateChiTiet = false;
      this.$validator.reset();
      this.khoaMonHoc = {} as KhoaMonHocDTO;
    },
    selectedRow(value: any) {
      this.khoaMonHoc = value;
      this.isUpdateChiTiet = true;
    },
    saveKhoaMonHoc(): void {
      this.khoaMonHoc.khoaHocId = this.khoaHoc.id;
      this.khoaMonHoc.monHoc = undefined as any;
      this.$validator.validateAll("formKhoaMonHoc").then((res) => {
        if (res) {
          if (this.isUpdateChiTiet) {
            this.loading = true;
            KhoaMonHocApi.updateKhoaMonHoc(this.khoaMonHoc.id, this.khoaMonHoc)
              .then((res) => {
                this.loading = false;
                this.isUpdateChiTiet = false;
                this.$emit("getLaiDs");
                this.khoaMonHoc = {} as KhoaMonHocDTO;
                this.getDSKhoaMonHoc(this.searchParamsKhoaMonHoc);
                this.$snotify.success(this.language.thatBai8);
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai9);
              });
          } else {
            this.loading = true;
            KhoaMonHocApi.createKhoaMonHoc(this.khoaMonHoc)
              .then((res) => {
                this.khoaMonHoc = res;
                this.isUpdateChiTiet = false;
                this.loading = false;
                this.$emit("getLaiDs");
                this.khoaMonHoc = {} as KhoaMonHocDTO;
                this.getDSKhoaMonHoc(this.searchParamsKhoaMonHoc);
                this.$snotify.success(this.language.thatBai10);
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai11);
              });
          }
        }
      });
    },
    getDanhSachGoiKhoaHoc(khoaHocId: number) {
      GoiKhoaHocApi.getGoiKhoaHoc({ khoaHocId: khoaHocId, itemsPerPage: -1 })
        .then((res) => {
          this.dsGoiKhoaHoc = res.data;
          this.totalChuongTrinhs = res.pagination.totalItems;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai12);
        });
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          this.loadingbtn = true;
          if (this.isUpdate) {
            KhoaHocApi.updateKhoaHoc(this.khoaHoc.id, this.khoaHoc)
              .then((res) => {
                this.khoaHoc = res;
                this.loading = false;
                this.loadingbtn = false;
                this.$snotify.success(this.language.thatBai13);
                this.isUpdate = true;
                this.hide();
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.loadingbtn = false;
                this.$snotify.error(this.language.thatBai14);
              });
          } else {
            KhoaHocApi.createKhoaHoc(this.khoaHoc)
              .then((res) => {
                this.khoaHoc = res;
                this.isUpdate = true;
                this.loading = false;
                this.loadingbtn = false;
                this.showLoTrinh = true;
                this.$snotify.success(this.language.thatBai15);
                this.getDSKhoaMonHoc(this.searchParamsKhoaMonHoc);
                this.getDanhSachGoiKhoaHoc(this.khoaHoc.id);
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.loadingbtn = false;
                this.$snotify.error(this.language.thatBai16);
              });
          }
        }
      });
    },
    changePhoto(): void {
      this.loadingAnh = true;
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          Vue.set(this.khoaHoc, "anhDaiDien", res.key);
          this.loadingAnh = false;
        })
        .catch((res) => {
          this.loadingAnh = false;
          this.$snotify.error(this.language.thatBai17);
        });
    },
    changePhoto1(): void {
      this.loadingAnh = true;
      var formData = new FormData();
      let inpFile = document.querySelector("#inpFile1") as any;
      formData.append("img", inpFile.files[0]);
      inpFile.value = null;
      FileUploadApi.upload(formData)
        .then((res) => {
          Vue.set(this.khoaHoc, "linkAnhMinhHoa", res.key);
          this.loadingAnh = false;
        })
        .catch((res) => {
          this.loadingAnh = false;
          this.$snotify.error(this.language.thatBai18);
        });
    },
    getTrungTams() {
      TrungTamApi.getTrungTam({ itemsPerPage: -1 } as GetTrungTamParams)
        .then((res) => {
          this.dsTrungTam = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai19);
        });
    },
  },
});
</script>
