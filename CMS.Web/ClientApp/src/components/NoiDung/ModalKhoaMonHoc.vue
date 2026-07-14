<template>
  <v-dialog v-model="dialog" max-width="700">
    <v-card>
      <v-card-title class="title primary py-1 px-2 white--text">
        {{ language.loTrinhKhoa }}
        <v-spacer></v-spacer>
        <v-btn class="white--text ma-0" small @click="hide" icon dark>
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-card-text>
        <v-layout row nowrap>
          <v-flex md6 xs12 class="mt-3 pa-2">
            <v-text-field
              v-model.number="khoaMonHoc.soThuTu"
              type="number"
              hide-details
              :label="language.soThuHoc"
            ></v-text-field>
          </v-flex>
          <v-flex md6 xs12 class="mt-3 pa-2">
            <v-select
              v-model="khoaMonHoc.monHocId"
              :items="dsMon"
              item-value="id"
              item-text="tenMon"
              :label="language.chonMon"
              hide-details
              :placeholder="language.chonMon"
              persistent-hint
            ></v-select>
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
import { MonHocDTO } from "../../models/MonHocDTO";
import KhoaMonHocApi, {
  GetKhoaMonHocParams,
} from "@/apiResources/KhoaMonHocApi";
import MonHocApi, { GetMonHocParams } from "@/apiResources/MonHocApi";
import { KhoaMonHocDTO } from "../../models/KhoaMonHocDTO";
//  import MucThongTinApi, { GetMucThongTinParams } from '@/apiResources/MucThongTinApi';

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.khoaMonHoc,
      row: "all",
      isUpdate: false,
      dialog: false,
      loading: false,
      khoaMonHoc: {} as KhoaMonHocDTO,
      searchParamsKhoaMonHoc: { itemsPerPage: 10 } as GetKhoaMonHocParams,
      id: 0 as number,
      dsMon: [] as MonHocDTO[],
    };
  },
  mounted() {
    this.getDSMonHoc();
  },
  computed: {},

  methods: {
    hide() {
      this.dialog = false;
    },

    show(isUpdate: boolean, id: number, khoaHocId: number) {
      this.$validator.errors.clear();
      this.khoaMonHoc.khoaHocId = khoaHocId;
      this.dialog = true;
      if (id > 0) {
        this.isUpdate = true;
      } else {
        this.isUpdate = false;
        // debugger
        this.khoaMonHoc = {} as KhoaMonHocDTO;
        this.khoaMonHoc.khoaHocId = khoaHocId;
      }
    },
    getDSMonHoc() {
      var searchParamsMonHoc = { itemsPerPage: 0 } as GetMonHocParams;
      MonHocApi.getMonHoc(searchParamsMonHoc).then((res) => {
        this.dsMon = res.data;
      });
    },

    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;

          if (this.isUpdate) {
          } else {
            KhoaMonHocApi.createKhoaMonHoc(this.khoaMonHoc)
              .then((res) => {
                this.khoaMonHoc = res;
                this.isUpdate = true;
                this.loading = false;
                this.$snotify.success(this.language.thatBai1);
                this.hide();
                this.$emit("getLaiDs");
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai2);
              });
          }
        }
      });
    },
  },
});
</script>
