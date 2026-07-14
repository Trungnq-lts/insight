<template>
  <div class="pa-0 px-sm-2">
    <v-card flat>
      <v-row class="px-3">
        <v-col cols="12" class="d-flex align-center py-1">
          <v-menu offset-x max-width="80" rounded="lg">
            <template v-slot:activator="{ on, attrs }">
              <v-btn
                text
                outlined
                rounded
                color="#636363"
                class="pr-3 pl-5"
                large
                v-on="on"
                v-bind="attrs"
              >
                <span>
                  {{language.hienThi}}
                  {{ getPageText }}
                  <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                </span>
              </v-btn>
            </template>
            <v-list width="80">
              <v-list-item-group
                color="blue lighten-1"
                v-model="filters.itemsPerPage"
              >
                <v-list-item
                  v-for="(item, index) in itemsPerPageTextLst"
                  :key="index"
                  :value="item.num"
                  class="text-center"
                  @click="getLinhVucThi(filters)"
                >
                  <v-list-item-title>{{ item.name }}</v-list-item-title>
                </v-list-item>
              </v-list-item-group>
            </v-list>
          </v-menu>
          <v-spacer></v-spacer>
          <div v-if="!isMobile" class="mr-3" style="width: 220px">
            <v-tooltip top>
              <template v-slot:activator="{ on, attrs }">
                <v-text-field
                  v-bind="attrs"
                  v-on="on"
                  hide-details
                  solo
                  flat
                  dense
                  :placeholder="language.timKiem"
                  prepend-inner-icon="search"
                  v-model="keywords"
                  @keyup.enter="getLinhVucThi(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{language.nhanEnterDeTimKiem}}</span>
            </v-tooltip>
          </div>
          <v-btn
            v-if="isMobile"
            fab
            height="40"
            width="40"
            depressed
            class="bg-gradient--lightblue"
            dark
            @click="showModalThemSua(false, 0)"
            ><v-icon>add</v-icon>
          </v-btn>
          <v-btn
            v-else
            class="elevation-0 bg-gradient--lightblue"
            dark
            @click="showModalThemSua(false, 0)"
            >{{language.themMoi}}</v-btn
          >
        </v-col>
        <v-col cols="12" v-if="isMobile" class="py-2">
          <v-tooltip top>
            <template v-slot:activator="{ on, attrs }">
              <v-text-field
                v-bind="attrs"
                v-on="on"
                hide-details
                solo
                flat
                dense
                :placeholder="language.timKiem"
                prepend-inner-icon="search"
                v-model="keywords"
                @keyup.enter="getLinhVucThi(filters)"
                clearable
                class="mt-0"
              ></v-text-field>
            </template>
            <span>{{language.nhanEnterDeTimKiem}}</span>
          </v-tooltip>
        </v-col>
        <v-col cols="12" class="pb-0">
          <v-data-table
            :items="danhSachLinhVucThi"
            :headers="tableHeader"
            :loading="loading"
            @update:options="getLinhVucThi"
            :options.sync="filters"
            :server-items-length="totalItems"
            :page.sync="filters.page"
            hide-default-footer
            @page-count="pageCount = $event"
            class="q-datatable"
          >
            <template v-slot:item.thaotac="{ item }">
              <v-btn
                fab
                x-small
                dark
                depressed
                :loading="loading"
                class="bg-gradient--lightblue ma-1"
                @click="showModalThemSua(true, item.id)"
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
            <template v-slot:footer>
              <div class="table__footer--pagination d-flex justify-center">
                <v-pagination
                  v-model="filters.page"
                  class="my-3"
                  :length="pageCount"
                  circle
                  total-visible="10"
                  @input="getLinhVucThi(filters)"
                ></v-pagination>
              </div>
            </template>
          </v-data-table>
        </v-col>
      </v-row>
    </v-card>
    <modal-them-sua-linh-vuc
      ref="modalThemSuaLinhVucThi"
      @updated="getLinhVucThi(filters)"
    ></modal-them-sua-linh-vuc>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{language.xacNhanXoa}}</v-card-title>
        <v-card-text class="pt-3">{{language.banCoChac}}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            :disabled="deleting"
            @click.native="dialogConfirmDelete = false"
            text
            >{{language.huy}}</v-btn
          >
          <v-btn
            :disabled="deleting"
            :loading="deleting"
            color="red darken-1"
            @click="deleteItem"
            text
            >{{language.xacNhan}}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalThemSuaLinhVuc from "./ModalThemSuaLinhVuc.vue";
import LinhVucThiApi, {
  GetLinhVucThiParams,
} from "@/apiResources/LinhVucThiApi";
import { LinhVucThiDTO } from "@/models/TestOnline/LinhVucThiDTO";
export default Vue.extend({
  components: {
    ModalThemSuaLinhVuc,
  },
  data() {
    return {
      language: this.$store.state.language().component.quanLyLinhVucThi,
      pageCount: 0 as number | any,
      itemsPerPageTextLst: [
        {
          num: 10,
          name: "10",
        },
        {
          num: 15,
          name: "15",
        },
        {
          num: 20,
          name: "20",
        },
        {
          num: -1,
          name:this.$store.state.language().component.quanLyLinhVucThi.tatCa,
        },
      ],
      loading: false,
      keywords: null as any,
      dialogConfirmDelete: false,
      deleting: false,
      selected: {} as any,
      danhSachLinhVucThi: [] as LinhVucThiDTO[],
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyLinhVucThi.thaoTac,
          sortable: false,
          value: "thaotac",
          align: "center",
        },
        {
          text: this.$store.state.language().component.quanLyLinhVucThi.tenLinhVuc,
          align: "center",
          sortable: false,
          value: "tenLinhVucThi",
        },
      ],
      filters: {
        itemsPerPage: 10,
      } as GetLinhVucThiParams,
      totalItems: 0 as number | undefined,
    };
  },
  computed: {
    isMobile(): any {
      return this.$vuetify.breakpoint.smAndDown;
    },
    getPageText(): any {
      let start =
        this.filters.page && this.filters.itemsPerPage
          ? (this.filters.page - 1) * this.filters.itemsPerPage + 1
          : 1;
      let end = undefined as any;
      if (this.filters.itemsPerPage === -1) {
        end = this.totalItems;
      } else {
        end =
          this.filters.page && this.filters.itemsPerPage
            ? (this.filters.page - 1) * this.filters.itemsPerPage +
              this.danhSachLinhVucThi.length
            : this.totalItems;
      }
      return start + " - " + end + " of " + this.totalItems;
    },
  },
  watch: {
    "filters.itemsPerPage": function (newVal) {
      if (newVal === -1) this.filters.page = 1;
    },
    keywords: function (newVal) {
      this.filters.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.getLinhVucThi(this.filters);
      }
    },
  },
  created() {
    this.getLinhVucThi(this.filters);
  },

  methods: {
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
    getLinhVucThi(filters: GetLinhVucThiParams): void {
      this.loading = true;
      filters.keywords = this.keywords;
      LinhVucThiApi.getLinhVucThi(filters)
        .then((res) => {
          this.danhSachLinhVucThi = res.data;
          this.totalItems = res.pagination.totalItems;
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
      LinhVucThiApi.deleteLinhVucThi(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.thatBai2);
          this.getLinhVucThi(this.filters);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    showModalThemSua(isUpdate: boolean, linhVucThiId: number) {
      (this.$refs.modalThemSuaLinhVucThi as any).show(isUpdate, linhVucThiId);
    },
  },
});
</script>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>