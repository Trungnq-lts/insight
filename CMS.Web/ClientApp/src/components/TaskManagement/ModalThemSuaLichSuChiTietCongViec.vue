<template>
  <v-dialog v-model="dialog" max-width="600" scrollable persistent>
    <v-card style="height=800px">
      <v-card-title class="title primary py-1 px-2 white--text">
        <h3>
          {{
            isUpdate ? language.capNhat: language.themLichSu
          }}
        </h3>
        <v-spacer></v-spacer>
        <v-btn
          class="white--text ma-0"
          small
          @click.native="dialog = false"
          icon
          dark
        >
          <v-icon>close</v-icon>
        </v-btn>
      </v-card-title>
      <v-card-text>
        <v-layout row wrap>
          <v-card-text class="px-6">
            <v-form v-model="valid" scope="frmAddEdit">
              <v-row>
                <v-col cols="12">
                  <h3>{{ language.des }}</h3>
                </v-col>

                <v-col cols="12">
                  <h4>{{ language.trangThaiHienTai }}</h4>
                </v-col>
                <v-col cols="12">
                  <v-data-table
                    :items="dSTrangThaiDuAn"
                    :headers="headers"
                    :options.sync="filters"
                    :server-items-length="totalItemsTTDA"
                    class="elevation-0"
                  >
                  </v-data-table>
                </v-col>
              </v-row>
            </v-form>
          </v-card-text>
        </v-layout>
      </v-card-text>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { TrangThaiDuAnDTO } from "@/models/TaskManagement/TrangThaiDuAnDTO";
import { TrangThaiDTO } from "@/models/TaskManagement/TrangThaiDTO";
import TrangThaiDuAnApi, {
  GetTrangThaiDuAnParams,
} from "@/apiResources/TaskManagement/TrangThaiDuAnApi";
import TrangThaiApi from "@/apiResources/TaskManagement/TrangThaiApi";
import { DuAnDTO } from "@/models/TaskManagement/DuAnDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaLichSu,
      dialog: false,
      loading: false,
      trangThaiDuAn: {} as TrangThaiDuAnDTO,
      dSTrangThai: [] as TrangThaiDTO[],
      dSTrangThaiDuAn: [] as TrangThaiDuAnDTO[],
      filters: { itemsPerPage: 25 } as GetTrangThaiDuAnParams,
      totalItemsTTDA: 0 as number | undefined,
      duAn: {} as DuAnDTO,
      valid: false,
      dialogConfirmDelete: false,
      trangThaiDuAnSelected: {} as TrangThaiDuAnDTO,
      isUpdate: false,
      headers: [
        {
          text:this.$store.state.language().component.modalThemSuaLichSu.tenTrangThai,
          value: "trangThai.tenTrangThai",
          fixed: true,
          width: "150px",
          sortable: false,
          align: "center",
        },
        {
          text: this.$store.state.language().component.modalThemSuaLichSu.thaoTac,
          value: "thaoTac",
          fixed: true,
          width: "10px",
          sortable: false,
          align: "center",
        },
      ],
    };
  },
  methods: {
    show(isUpdate: boolean, item: any) {
      this.dialog = true;
      this.getTrangThai();
      this.duAn = item;
      this.filters.duAnId = item.id;
      this.getTrangThaiDuAn(this.filters);
      this.trangThaiDuAn = {} as TrangThaiDuAnDTO;
    },

    hide() {
      this.dialog = false;
      this.$emit("updated");
    },
    getTrangThai() {
      TrangThaiApi.getTrangThai({ itemsPerPage: -1 })
        .then((response) => {
          this.dSTrangThai = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getTrangThaiDuAn(filters: GetTrangThaiDuAnParams) {
      TrangThaiDuAnApi.getTrangThaiDuAnByDuAnId(filters)
        .then((response) => {
          this.dSTrangThaiDuAn = response.data;
          this.totalItemsTTDA = response.pagination.totalItems;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    confirmDelete(trangThaiDuAn: any): void {
      this.dialogConfirmDelete = true;
      this.trangThaiDuAnSelected = trangThaiDuAn;
    },
    deleteTrangThaiDuAn(): void {
      TrangThaiDuAnApi.deleteTrangThaiDuAn(this.trangThaiDuAnSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getTrangThaiDuAn(this.filters);
          this.$emit("updated");
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai3);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          this.trangThaiDuAn.duAnID = this.duAn.id;
          TrangThaiDuAnApi.createTrangThaiDuAn(this.trangThaiDuAn)
            .then((res) => {
              this.loading = false;
              this.$snotify.success(this.language.thatBai4);
              this.getTrangThaiDuAn(this.filters);
              this.$emit("updated");
            })
            .catch((res) => {
              this.$snotify.error(this.language.thatBai5);
              this.loading = false;
            });
        }
      });
    },
  },
});
</script>
