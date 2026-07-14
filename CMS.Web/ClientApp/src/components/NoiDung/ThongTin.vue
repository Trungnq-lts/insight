<template>
  <v-container style="background-color: #fff">
    <v-row>
      <v-col cols="12">
        <h3>{{ language.quanLyBaiViet }}</h3>
      </v-col>
      <v-col cols="12" xs="12" md="6">
        <v-text-field
          hide-details
          :label="language.timKiem"
          append-icon="search"
          :placeholder="language.timKiemTheoTieuDe"
          v-model="searchParamsThongTin.keyword"
          @input="getAllThongTin(searchParamsThongTin)"
        ></v-text-field>
      </v-col>
      <v-col cols="12" xs=" 12" md="3" class="pl-md-0">
        <v-autocomplete
          v-model="searchParamsThongTin.mucThongTinId"
          hide-details
          :items="dsMuc"
          item-value="id"
          item-text="tenMuc"
          label="Mục"
          :placeholder="language.chonMuc"
          @change="getAllThongTin(searchParamsThongTin)"
          persistent-hint
          clearable
        ></v-autocomplete>
      </v-col>
      <!-- <v-col cols="3" class="d-flex align-end">
        <v-btn color="#216fda" dark @click="showModalThemSua(false,0)">Thêm mới</v-btn>
      </v-col>-->
      <v-col cols="12" xs="12" md="12">
        <v-data-table
          :loading="loading"
          :items="thongTin"
          @update:options="getAllThongTin"
          :options.sync="searchParamsThongTin"
          :server-items-length="searchParamsThongTin.totalItems"
          :headers="tableHeader"
          :items-per-page="10"
          class="elevation-0"
        >
          <template v-slot:item.thaotac="{ item }">
            <v-btn
              fab
              x-small
              dark
              depressed
              class="bg-gradient--lightblue mr-3"
              @click="showModalTaoBaiViet(true, item)"
              @created="getAllThongTin(searchParamsThongTin)"
              @updated="getAllThongTin(searchParamsThongTin)"
            >
              <v-icon small>mdi-square-edit-outline</v-icon>
            </v-btn>
            <v-btn
              fab
              x-small
              dark
              depressed
              class="bg-gradient--cherry"
              @click="confirmDelete(item)"
            >
              <v-icon small>mdi-trash-can-outline</v-icon>
            </v-btn>
          </template>
          <template v-slot:item.trangThai="{ item }">
            <v-tooltip top>
              <template v-slot:activator="{ on }">
                <a v-on="on" @click="updateThongTin(item)">{{
                  item.trangThai == true ? language.dangHien : language.dangAn
                }}</a>
              </template>
              <span>{{ language.clickThayDoi }}</span>
            </v-tooltip>
          </template>
          <template v-slot:item.ngayDang="{ item }">{{
            item.ngayDang | moment("DD/MM/YYYY hh:mm")
          }}</template>
          <template v-slot:item.nguoiDang="{ item }">
            <p class="mb-0">
              {{ item.hocVien ? item.hocVien.hoTen : language.nguoiDung }}
            </p>
          </template>
        </v-data-table>
      </v-col>
    </v-row>
    <modal-tao-bai-viet
      ref="modalTaoBaiViet"
      @update="getAllThongTin(searchParamsThongTin)"
    ></modal-tao-bai-viet>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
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
  </v-container>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThongTin from "./ModalThongTin.vue";
import ModalTaoBaiViet from "../News/ModalTaoBaiViet.vue";
import ThongTinApi, { GetThongTinParams } from "@/apiResources/ThongTinApi";
import MucThongTinApi, {
  GetMucThongTinParams,
} from "@/apiResources/MucThongTinApi";
import { ThongTinDTO } from "@/models/ThongTinDTO";
import { MucThongTinDTO } from "@/models/MucThongTinDTO";
export default Vue.extend({
  components: {
    ModalThongTin,
    ModalTaoBaiViet,
  },
  data() {
    return {
      language: this.$store.state.language().component.thongTin,
      dialogConfirmDelete: false,
      thongTin: [] as ThongTinDTO[],
      dsMuc: [] as MucThongTinDTO[],
      loading: false,
      deleting: false,
      selected: {} as any,
      isUpdate: false,
      searchParamsThongTin: { itemsPerPage: 10 } as GetThongTinParams,
      tableHeader: [
        {
          text: this.$store.state.language().component.thongTin.muc,
          value: "mucThongTin.tenMuc",
          align: "left",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.thongTin.tieuDe,
          value: "tieuDe",
          align: "left",
          sortable: true,
          width: "400px",
        },
        {
          text: this.$store.state.language().component.thongTin.ngayDang,
          value: "ngayDang",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.thongTin.nguoiDang,
          value: "nguoiDang",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.thongTin.trangThai,
          value: "trangThai",
          align: "center",
          sortable: true,
        },
        {
          text: this.$store.state.language().component.thongTin.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: true,
        },
      ],
    };
  },
  mounted() {
    this.getAllThongTin(this.searchParamsThongTin);
    this.getDSMucThongTin();
  },
  methods: {
    showModalThemSua(isUpdate: boolean, id: number) {
      (this.$refs.modalThongTin as any).show(isUpdate, id);
    },
    showModalTaoBaiViet(isUpdate: boolean, item: any) {
      (this.$refs.modalTaoBaiViet as any).show(isUpdate, item, false);
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },

    getAllThongTin(searchParamsThongTin: GetThongTinParams): void {
      this.loading = true;
      ThongTinApi.getAllThongTin(searchParamsThongTin)
        .then((res) => {
          this.thongTin = res.data;

          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },

    deleteItem(): void {
      this.deleting = true;
      // call api delete
      ThongTinApi.deleteThongTin(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai2);
          this.getAllThongTin(this.searchParamsThongTin);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },

    getDSMucThongTin() {
      var searchParamsMucThongTin = { itemsPerPage: 0 } as GetMucThongTinParams;
      MucThongTinApi.getMucThongTin(searchParamsMucThongTin).then((res) => {
        this.dsMuc = res.data;
      });
    },
    updateThongTin(item: any) {
      item.trangThai = !item.trangThai;
      ThongTinApi.updateThongTin(item.id, item)
        .then((res) => {
          this.loading = false;
          this.getAllThongTin(this.searchParamsThongTin);
          this.isUpdate = true;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai4);
        });
    },
  },
});
</script>
