<template>
  <v-dialog v-model="dialog" max-width="900">
    <v-card>
      <v-card-title class="title primary py-1 px-2 white--text">
        {{ isUpdate ? language.capNhat : language.themMoi }}
        <v-spacer></v-spacer>
        <v-btn class="white--text ma-0" small @click="hide" icon dark>
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-card-text>
        <v-layout row nowrap>
          <v-flex md6 xs12 class="mt-3 pa-2">
            <v-text-field
              v-model="thongTin.tieuDe"
              :error-messages="errors.collect(language.tieuDe, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tieuDe"
              :label="language.tieuDe"
            ></v-text-field>
          </v-flex>
          <v-flex md6 xs12 class="mt-3 pa-2">
            <v-select
              v-model="thongTin.mucThongTinId"
              :items="dsMuc"
              item-value="id"
              item-text="tenMuc"
              :label="language.mucThongTin"
              :error-messages="
                errors.collect(language.mucThongTin, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.mucThongTin"
              :placeholder="language.chonMuc"
              persistent-hint
            ></v-select>
          </v-flex>
          <v-flex xs12 md12 class="pa-2 py-0">
            <v-radio-group
              hide-details
              v-model="thongTin.trangThai"
              style="margin-top: 0px !important"
              row
              nowrap
            >
              <v-radio
                :label="language.hien"
                color="primary"
                :value="true"
              ></v-radio>
              <v-radio
                :label="language.an"
                :value="false"
                color="primary"
              ></v-radio>
            </v-radio-group>
          </v-flex>
          <v-flex xs12 md12 class="pa-2">
            <h3 class="pb-2">{{ language.noiDung }}</h3>
            <v-ckeditor
              v-model="thongTin.noiDung"
              :config="editorConfig"
            ></v-ckeditor>
          </v-flex>
        </v-layout>
      </v-card-text>
      <v-card-actions>
        <v-spacer></v-spacer>
        <v-btn style="margin-top: -20px" class="primary" @click.native="save">{{
          isUpdate ? language.capNhat : language.themMoi
        }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { MucThongTinDTO } from "../../models/MucThongTinDTO";
import { ThongTinDTO } from "../../models/ThongTinDTO";
import ThongTinApi, { GetThongTinParams } from "@/apiResources/ThongTinApi";
import MucThongTinApi, {
  GetMucThongTinParams,
} from "@/apiResources/MucThongTinApi";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThongTin,
      row: "all",
      isUpdate: false,
      dialog: false,
      loading: false,
      taiKhoan: {} as any,
      items: [this.$store.state.language().component.modalThongTin.tatCa,this.$store.state.language().component.modalThongTin.suKien],
      a: this.$store.state.language().component.modalThongTin.tatCa,
      dsMuc: [] as MucThongTinDTO[],
      thongTin: {} as ThongTinDTO,
      searchParamsThongTin: { itemsPerPage: 10 } as GetThongTinParams,
      id: 0 as number,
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
      },
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, id: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.getDSMucThongTin();
      this.id = id;
      if (id > 0) {
        this.isUpdate = true;
        this.getThongTinID(id);
      } else {
        this.isUpdate = false;
        this.thongTin = {} as ThongTinDTO;
      }
    },
    getThongTinID(id: number) {
      ThongTinApi.getThongTinById(id)
        .then((res) => {
          this.thongTin = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getDSMucThongTin() {
      var searchParamsMucThongTin = { itemsPerPage: 0 } as GetMucThongTinParams;
      MucThongTinApi.getMucThongTin(searchParamsMucThongTin).then((res) => {
        this.dsMuc = res.data;
      });
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            ThongTinApi.updateThongTin(this.id, this.thongTin)
              .then((res) => {
                this.thongTin = res;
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
            ThongTinApi.createThongTin(this.thongTin)
              .then((res) => {
                this.thongTin = res;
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
  },
});
</script>
