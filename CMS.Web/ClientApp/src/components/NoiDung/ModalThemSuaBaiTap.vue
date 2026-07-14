<template>
  <v-dialog
    v-model="dialog"
    width="860"
    scrollable
    :fullscreen="$vuetify.breakpoint.smAndDown"
    transition="dialog-bottom-transition"
    :retain-focus="false"
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhatBaiTap : language.themMoiBaiTap"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="pt-2 pb-0">
        <v-row class="wrapper-filters">
          <v-col cols="12" md="8" class="mt-2 px-2 py-0">
            <span class="q-label mb-1">{{ language.tieuDe }}</span>
            <v-text-field
              solo
              flat
              dense
              v-model="baiTap.tieuDe"
              :error-messages="errors.collect(language.tieuDe, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tieuDe"
              class="mt-0"
            ></v-text-field>
          </v-col>
          <v-col cols="12" md="4" class="mt-n1 mt-md-2 px-2 py-0">
            <span class="q-label mb-1">{{ language.kyHieu }}</span>
            <v-tooltip top>
              <template v-slot:activator="{ on, attrs }">
                <v-text-field
                  v-bind="attrs"
                  v-on="on"
                  solo
                  flat
                  dense
                  v-model="baiTap.kyHieuBaiTap"
                  :error-messages="
                    errors.collect(language.kyHieu2, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  data-vv-scope="frmAddEdit"
                  :data-vv-name="language.kyHieu2"
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.kyHieuPhanHoc }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" md="4" class="mt-n1 px-2 py-0">
            <span class="q-label mb-1">Phần học</span>
            <v-autocomplete
              v-model="baiTap.chiTietMonHocId"
              :items="dsChiTietMonHoc"
              :error-messages="errors.collect(language.phanHoc2, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.phanHoc2"
              color="blue-grey lighten-2"
              item-text="kyHieu"
              item-value="id"
              solo
              flat
              dense
              class="mt-0"
            >
              <template v-slot:selection="data"
                >{{ data.item.kyHieu }}-{{ data.item.soThuTuHoc }}</template
              >
              <template v-slot:item="data">
                <template
                  >{{ data.item.kyHieu }} - {{ data.item.soThuTuHoc }}</template
                >
              </template>
            </v-autocomplete>
          </v-col>
          <v-col cols="12" md="4" class="mt-n1 px-2 py-0">
            <span class="q-label mb-1">{{ language.mucDo }}</span>
            <v-autocomplete
              v-model="baiTap.mucDo"
              :items="dsMucDo"
              item-value="value"
              item-text="ten"
              :error-messages="errors.collect(language.mucDo, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.mucDo"
              :placeholder="language.mucDo"
              persistent-hint
              solo
              flat
              dense
              class="mt-0"
            ></v-autocomplete>
          </v-col>
          <v-col
            cols="12"
            md="4"
            class="mt-n2 mb-6 mb-md-2 px-2 py-0 d-flex align-center flex-wrap"
          >
            <v-checkbox
              v-model="baiTap.laBatBuoc"
              class="mt-0 mr-2"
              hide-details
              :label="language.laBatBuoc"
            ></v-checkbox>
            <v-checkbox
              v-model="baiTap.showBaiGiaiMau"
              class="mt-0"
              hide-details
              :label="language.hienThiBaiGiaiMau"
            ></v-checkbox>
          </v-col>
          <v-col cols="12" class="mt-n1 mb-5 px-2 py-0">
            <span class="q-label mb-1">{{ language.link }}</span>
            <v-text-field
              v-model="baiTap.linkVideoHuongDanLam"
              hide-details
              solo
              flat
              dense
              class="mt-0"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="px-2 mb-3 py-0">
            <span class="q-label mb-1">{{ language.chonDe }}</span>
            <v-autocomplete
              v-model="baiTap.deThiId"
              :items="dsDeThi"
              item-value="id"
              item-text="tenDeThi"
              hide-details
              solo
              flat
              dense
              class="mt-0"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" class="pa-2">
            <span class="q-label mb-2">{{ language.deBai }}</span>
            <div
              class="red--text"
              v-if="errors.collect(language.deBai, 'frmAddEdit').length > 0"
            >
              {{ errors.collect(language.deBai, "frmAddEdit").join(";") }}
            </div>
            <v-ckeditor
              v-model="baiTap.deBai"
              :config="editorConfig"
              :error-messages="errors.collect(language.deBai, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.deBai"
            ></v-ckeditor>
          </v-col>
          <v-col cols="12" class="mt-3 pa-2">
            <template v-if="dsTepYeuCau.length <= 0">
              <v-btn
                depressed
                class="bg-gradient--lightblue"
                dark
                @click="addTab"
              >
                <v-icon left size="20">add</v-icon>
                {{ language.themTep }}
              </v-btn>
            </template>
            <v-card v-else flat outlined>
              <v-tabs v-model="tab" color="#1876f2">
                <v-tab
                  v-for="(item, i) in dsTepYeuCau"
                  :key="i"
                  :href="`#tab-${i}`"
                >
                  {{ item.tenTep }}
                  <v-icon
                    small
                    style="margin-left: 5px; color: red"
                    @click="xoaTep(i, dsTepYeuCau)"
                    >close</v-icon
                  >
                </v-tab>
                <v-btn
                  depressed
                  color="#E9F3FF"
                  dark
                  height="48"
                  @click="addTab"
                >
                  <v-icon color="#1876f2">add</v-icon>
                </v-btn>
                <v-tab-item
                  v-for="(item, i) in dsTepYeuCau"
                  :key="i"
                  :value="'tab-' + i"
                >
                  <v-card flat tile>
                    <v-card-text class="pb-0">
                      <div>
                        <span class="q-label mb-1">{{ language.yeuCau }}</span>
                        <v-ckeditor
                          v-model="item.yeuCau"
                          :config="editorConfig"
                        ></v-ckeditor>
                      </div>
                      <div class="mt-4">
                        <span class="q-label mb-1">{{ language.goiY }}</span>
                        <v-ckeditor
                          v-model="item.goiYLam"
                          :config="editorConfig"
                        ></v-ckeditor>
                      </div>
                      <div class="mt-4">
                        <span class="q-label mb-1">{{
                          language.baiGiaiMau
                        }}</span>
                        <editor
                          v-model="item.baiGiaiMau"
                          @init="editorInit"
                          :lang="item.ngonNgu"
                          :snippet="item.ngonNgu"
                          theme="chrome"
                          style="
                            width: 100%;
                            min-height: 250px;
                            font-size: 16px;
                            z-index: 0;
                          "
                        ></editor>
                      </div>
                    </v-card-text>
                  </v-card>
                </v-tab-item>
              </v-tabs>
            </v-card>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-5 pb-5 pt-3">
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
      <v-dialog v-model="dialogTepYeuCau" max-width="390">
        <v-card>
          <q-card-title
            :title="`Thêm tệp`"
            @click="dialogTepYeuCau = false"
          ></q-card-title>
          <v-card-text class="pa-5 pb-0">
            <v-row class="wrapper-filters">
              <v-col cols="12" class="py-0">
                <span class="q-label mb-1">{{ language.tenTep }}</span>
                <v-text-field
                  solo
                  flat
                  dense
                  v-model="tepYeuCauInsert.tenTep"
                  :error-messages="
                    errors.collect(language.tenTep, 'formTepYeuCau')
                  "
                  v-validate="'required'"
                  data-vv-scope="formTepYeuCau"
                  :data-vv-name="language.tenTep"
                  class="mt-0"
                ></v-text-field>
              </v-col>
              <v-col cols="12" class="py-0 mt-n2">
                <span class="q-label mb-1">{{ language.chonNgonNgu }}</span>
                <v-autocomplete
                  v-model="tepYeuCauInsert.ngonNgu"
                  :items="dsNgonNgu"
                  item-text="ten"
                  item-value="ten"
                  :error-messages="
                    errors.collect(language.chonNgonNgu, 'formTepYeuCau')
                  "
                  v-validate="'required'"
                  data-vv-scope="formTepYeuCau"
                  :data-vv-name="language.chonNgonNgu"
                  class="mt-0"
                  solo
                  flat
                  dense
                ></v-autocomplete>
              </v-col>
            </v-row>
          </v-card-text>
          <v-card-actions class="px-5 pb-5 pt-0">
            <v-btn
              class="bg-gradient--lightblue"
              depressed
              dark
              block
              @click.native="themTepYeuCau"
              :loading="loading"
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
import { BaiTapDTO } from "../../models/BaiTapDTO";
import { TepYeuCauDTO } from "../../models/TepYeuCauDTO";
import { ChiTietMonHocDTO } from "../../models/ChiTietMonHocDTO";
import BaiTapApi, { GetBaiTapParams } from "@/apiResources/BaiTapApi";
import DeThiApi from "@/apiResources/DeThiApi";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";

export default Vue.extend({
  components: {
    editor: require("vue2-ace-editor"),
  },
  data() {
    return {
      language: this.$store.state.language().component.themSuaBaiTap,
      row: "all",
      isUpdate: false,
      dialog: false,
      loading: false,
      tab: null,
      dsDeThi: [] as DeThiDTO[],
      dsTepYeuCau: [] as TepYeuCauDTO[],
      baiTap: {} as BaiTapDTO,
      searchParamsBaiTap: { itemsPerPage: 10 } as GetBaiTapParams,
      id: 0 as number,
      dsbaiTap: [] as BaiTapDTO[],
      dialogTepYeuCau: false,
      tepYeuCauInsert: { tenTep: "source" } as TepYeuCauDTO,
      dsNgonNgu: [
        { ten: "csharp" },
        { ten: "java" },
        { ten: "javascript" },
        { ten: "html" },
        { ten: "php" },
        { ten: "c_cpp" },
        { ten: "less" },
      ],
      dsMucDo: [
        {
          ten: this.$store.state.language().component.themSuaBaiTap.de,
          value: 1,
        },
        {
          ten: this.$store.state.language().component.themSuaBaiTap.trungBinh,
          value: 2,
        },
        {
          ten: this.$store.state.language().component.themSuaBaiTap.kho,
          value: 3,
        },
        {
          ten: this.$store.state.language().component.themSuaBaiTap.tongHop,
          value: 4,
        },
      ],
      dsChiTietMonHoc: [] as ChiTietMonHocDTO[],
      editorConfig: {
        height: 150,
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
  mounted() {},
  computed: {},

  methods: {
    hide() {
      this.dialog = false;
    },
    editorInit() {
      require("brace/ext/language_tools"); //language extension prerequsite...
      //languages
      require("brace/mode/html");
      require("brace/mode/javascript");
      require("brace/mode/java");
      require("brace/mode/less");
      require("brace/mode/csharp");
      require("brace/mode/c_cpp");
      require("brace/mode/php");
      // snippets
      require("brace/snippets/javascript");
      require("brace/snippets/java");
      require("brace/snippets/csharp");
      require("brace/snippets/c_cpp");
      require("brace/snippets/html");
      require("brace/snippets/php");
      // theme
      require("brace/theme/chrome");
    },
    show(isUpdate: boolean, id: number, dsChiTietMon: ChiTietMonHocDTO[]) {
      this.$validator.errors.clear();
      this.dsTepYeuCau = [] as TepYeuCauDTO[];
      this.baiTap.tepYeuCau = [] as any;
      this.dialog = true;
      this.dsChiTietMonHoc = dsChiTietMon;
      this.id = id;
      this.isUpdate = isUpdate;
      this.getDeThis();
      if (isUpdate) {
        this.getBaiTapById(id);
      } else {
        this.baiTap = { deBai: "" } as BaiTapDTO;
      }
    },
    addTab() {
      this.dialogTepYeuCau = true;
      this.tepYeuCauInsert.tenTep = "source";
    },
    themTepYeuCau() {
      this.$validator.validateAll("formTepYeuCau").then((res) => {
        if (res) {
          if (this.baiTap.id > 0)
            this.tepYeuCauInsert.baiTapId = this.baiTap.id;
          this.dsTepYeuCau.push(this.tepYeuCauInsert);
          this.dialogTepYeuCau = false;
          this.tepYeuCauInsert = {} as TepYeuCauDTO;
        }
      });
    },
    getBaiTapById(id: number) {
      this.loading = true;
      BaiTapApi.getBaiTapById(id)
        .then((res) => {
          this.baiTap = res;
          this.dsTepYeuCau = res.tepYeuCau;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    xoaTep(index: number, item: any) {
      item.splice(index, 1);
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          this.baiTap.tepYeuCau = this.dsTepYeuCau;
          if (this.isUpdate) {
            BaiTapApi.updateBaiTap(this.id, this.baiTap)
              .then((res) => {
                this.baiTap = res;
                this.loading = false;
                this.$snotify.success(this.language.thatBai2);
                this.isUpdate = true;
                this.hide();
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai3);
              });
          } else {
            BaiTapApi.createBaiTap(this.baiTap)
              .then((res) => {
                this.baiTap = res;
                this.isUpdate = true;
                this.loading = false;
                this.$snotify.success(this.language.thatBai4);
                this.hide();
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai5);
              });
          }
        }
      });
    },
    getDeThis(): void {
      DeThiApi.getDeThi({ itemsPerPage: -1 })
        .then((res) => {
          this.dsDeThi = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai6);
        });
    },
  },
});
</script>
