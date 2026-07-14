<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.quanLyMauTinNhan"
      ></page-header>
      <v-card class="q-card-shadow rounded-lg">
        <v-row class="px-5">
          <v-col cols="12" class="d-flex align-center pt-5 pb-1">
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
                    {{ language.hienThi }}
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
                    @click="getMauTinNhans(filters)"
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
                    @keyup.enter="getMauTinNhans(filters)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{ language.nhanEnterDeTimKiem }}</span>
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
              >{{ language.themMoi }}</v-btn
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
                  @keyup.enter="getMauTinNhans(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.nhanEnterDeTimKiem }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="py-0">
            <v-data-iterator
              :loading="loading"
              :items="danhSachMauTinNhan"
              @update:options="getMauTinNhans"
              :options.sync="filters"
              :server-items-length="totalItems"
              :page.sync="filters.page"
              hide-default-footer
              @page-count="pageCount = $event"
              locale="vi-Vi"
            >
              <template v-slot:default="props">
                <v-row>
                  <template v-if="loading">
                    <v-col
                      v-for="(item, i) in 9"
                      :key="i"
                      cols="12"
                      sm="6"
                      md="4"
                    >
                      <v-card class="rounded-lg card-template-message">
                        <v-skeleton-loader type="article"></v-skeleton-loader>
                      </v-card>
                    </v-col>
                  </template>
                  <template v-else>
                    <v-col
                      v-for="(item, index) in props.items"
                      :key="index"
                      cols="12"
                      sm="6"
                      md="4"
                    >
                      <v-card class="rounded-lg card-template-message">
                        <v-card-title
                          class="template-message--name pr-3 pt-5 d-flex flex-nowrap align-start pb-2"
                        >
                          <span style="word-break: break-word">
                            {{
                              item.tenMau ? item.tenMau : language.tenMau
                            }}</span
                          >
                          <v-spacer></v-spacer>
                          <template>
                            <v-btn
                              icon
                              small
                              class="mt-n1"
                              color="grey"
                              @click="showPreview(item)"
                              ><v-icon size="22">{{
                                item.showPreview
                                  ? "mdi-chevron-up"
                                  : "mdi-information-outline"
                              }}</v-icon>
                            </v-btn>
                            <v-menu
                              transition="slide-y-transition"
                              offset-y
                              bottom
                              left
                              rounded="lg"
                            >
                              <template v-slot:activator="{ on, attrs }">
                                <v-btn
                                  v-bind="attrs"
                                  v-on="on"
                                  icon
                                  small
                                  class="mt-n1"
                                  color="grey"
                                  ><v-icon>mdi-dots-horizontal</v-icon>
                                </v-btn>
                              </template>
                              <v-list>
                                <v-list-item
                                  @click="showModalThemSua(true, item.id)"
                                >
                                  <v-list-item-title
                                    >{{ language.capNhat }}
                                  </v-list-item-title>
                                </v-list-item>
                                <v-list-item @click="confirmDelete(item)">
                                  <v-list-item-title>{{
                                    language.xoa
                                  }}</v-list-item-title>
                                </v-list-item>
                              </v-list>
                            </v-menu>
                          </template>
                        </v-card-title>
                        <v-card-text class="pa-0 pb-4">
                          <template
                            v-if="item.tinNhans && item.tinNhans.length !== 0"
                          >
                            <perfect-scrollbar
                              class="box-preview-message--scroll"
                            >
                              <v-card-text class="box-preview-message py-0">
                                <div
                                  v-for="(mess, indexMess) in item.tinNhans"
                                  :key="indexMess"
                                  class="preview-message-body"
                                >
                                  <div class="preview-message-content">
                                    <div
                                      class="preview-message-text"
                                      :style="
                                        getBorderRadius(
                                          indexMess,
                                          item.tinNhans.length
                                        )
                                      "
                                    >
                                      {{ mess.noiDung }}
                                    </div>
                                  </div>
                                </div>
                              </v-card-text>
                            </perfect-scrollbar>
                          </template>
                        </v-card-text>
                        <!-- <v-card-actions class="pt-1">
                          <v-spacer></v-spacer>
                          <v-btn
                            depressed
                            color="transparent"
                            @click="showPreview(item)"
                          >
                            <div class="btn-preview">
                              {{ !item.showPreview ? "Thông tin" : "Thu gọn" }}
                            </div>
                          </v-btn>
                          <v-btn
                            depressed
                            text
                            color="#50B5FF"
                            @click="showPreview(item)"
                          >
                            {{ !item.showPreview ? "Xem trước" : "Thu gọn" }}
                          </v-btn>
                        </v-card-actions> -->
                        <v-expand-transition>
                          <template v-if="item.showPreview">
                            <v-card-text class="pt-0">
                              <div
                                class="d-flex align-center justify-space-between template-message--info mb-1"
                              >
                                {{ language.duocTaoBoi }}
                                <div>
                                  <span>{{
                                    item.creator
                                      ? item.creator.hoTen
                                      : language.hocVien
                                  }}</span>
                                  <v-avatar size="24" class="ml-2">
                                    <v-img
                                      :src="
                                        item.creator
                                          ? HOST +
                                            '/api/fileupload/download/' +
                                            item.creator.linkAnhCaNhan
                                          : '/static/img/default-avatar.png'
                                      "
                                      class="grey lighten-3 border-img--1"
                                    ></v-img>
                                  </v-avatar>
                                </div>
                              </div>
                              <div
                                class="d-flex justify-space-between template-message--info"
                              >
                                Ngày tạo
                                <div>
                                  {{
                                    item.createdTime
                                      ? formatDate(item.createdTime)
                                      : ""
                                  }}
                                </div>
                              </div>
                              <div
                                v-if="item.updatedTime"
                                class="mt-1 template-message--updated"
                              >
                                {{ language.chinhSua }}
                                {{ formatDate(item.updatedTime) }}
                                {{ language.boi }}
                                {{ item.updater ? item.updater.hoTen : "" }}
                              </div>
                            </v-card-text>
                          </template>
                        </v-expand-transition>
                      </v-card>
                    </v-col>
                  </template>
                </v-row>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getMauTinNhans(filters)"
                  ></v-pagination>
                </div>
              </template>
            </v-data-iterator>
          </v-col>
        </v-row>
      </v-card>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteMauTinNhan"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-add-edit-mau-tin-nhan
      ref="modalAddEditMauTinNhan"
      @updated="getMauTinNhans(filters)"
    ></modal-add-edit-mau-tin-nhan>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import MauTinNhanApi, {
  GetMauTinNhanParams,
} from "../../apiResources/MarketingTools/MauTinNhanApi";
import { MauTinNhanDTO } from "../../models/MarketingTools/MauTinNhanDTO";
import ModalAddEditMauTinNhan from "./ModalAddEditMauTinNhan.vue";
export default Vue.extend({
  components: { ModalAddEditMauTinNhan },
  data() {
    return {
      language: this.$store.state.language().component.quanLyMauTinNhan,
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
          name: this.$store.state.language().component.quanLyMauTinNhan.tatCa,
        },
      ],
      loading: false,
      landing: false,
      filters: { itemsPerPage: 15 } as GetMauTinNhanParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().component.quanLyMauTinNhan.thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.quanLyMauTinNhan.tenMau,
          value: "tenMau",
          align: "start",
          sortable: false,
        },
      ],
      danhSachMauTinNhan: [] as MauTinNhanDTO[],
      mauTinNhanSelected: {} as MauTinNhanDTO,
      keywords: null as any,
      HOST: process.env.VUE_APP_ROOT_API,
    };
  },
  computed: {
    breadcrumbs(): any {
      return [
        {
          text: "Home",
          disabled: false,
          href: "#/",
          exact: true,
        },
        {
          text: this.language.danhSachMauTinNhan,
          disabled: true,
          href: "#/",
          exact: true,
        },
      ];
    },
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
              this.danhSachMauTinNhan.length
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
        this.getMauTinNhans(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getMauTinNhans(this.filters);
  },
  methods: {
    showPreview(item: MauTinNhanDTO) {
      if (item.showPreview === undefined) this.$set(item, "showPreview", true);
      else this.$set(item, "showPreview", !item.showPreview);
    },
    getBorderRadius(index: number, length: number) {
      if (index === 0) return " border-bottom-right-radius: 4px;";
      else if (index === length - 1) return " border-top-right-radius: 4px;";
      else
        return "border-bottom-right-radius: 4px;border-top-right-radius: 4px;";
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD [thg] MM, YYYY");
    },
    showModalThemSua(isUpdate: boolean, mauTinNhanId: any) {
      (this.$refs.modalAddEditMauTinNhan as any).show(isUpdate, mauTinNhanId);
    },
    getMauTinNhans(filters: GetMauTinNhanParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      MauTinNhanApi.getMauTinNhan(filters)
        .then((res) => {
          this.danhSachMauTinNhan = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    confirmDelete(mauTinNhan: any): void {
      this.dialogConfirmDelete = true;
      this.mauTinNhanSelected = mauTinNhan;
    },
    deleteMauTinNhan(): void {
      MauTinNhanApi.deleteMauTinNhan(this.mauTinNhanSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getMauTinNhans(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
  },
});
</script>
<style>
.card-template-message {
  box-shadow: rgba(100, 100, 111, 0.2) 0px 7px 29px 0px !important;
  transition: all 0.3s ease-in-out;
}
.card-template-message:hover {
  transform: translateY(-5px);
  box-shadow: rgba(17, 17, 26, 0.1) 0px 8px 24px,
    rgba(17, 17, 26, 0.1) 0px 16px 56px, rgba(17, 17, 26, 0.1) 0px 24px 80px !important;
  transition: all 0.3s ease-in-out;
}
.box-preview-message {
  background-color: #fff;
}
.box-preview-message .preview-message-body {
  display: flex;
  align-items: flex-end;
  justify-content: flex-end;
}
.box-preview-message .preview-message-body .preview-message-content {
  display: flex;
  align-items: flex-end;
  justify-content: flex-start;
  flex-direction: column;
  max-width: 80%;
}
.preview-message-text {
  /* background-color: #0084ff; */
  background-image: linear-gradient(to right, #34b9e5, #0089dc) !important;
  margin-bottom: 1px;
  margin-top: 1px;
  color: #fff;
  padding: 8px 12px;
  line-height: 16px;
  font-size: 15px;
  border-radius: 18px;
  max-width: 100%;
  letter-spacing: 0.1px;
  text-align: left;
  overflow-wrap: break-word;
  /* white-space: pre-wrap; */
  word-break: break-word;
}
.box-preview-message--scroll {
  max-height: 120px;
}
.template-message--name {
  font-size: 18px;
  color: #2c2c2c;
  line-height: 1.2;
  font-weight: 500;
  letter-spacing: 0.2px;
}
.template-message--info {
  color: #868686;
  font-size: 15px;
}
.template-message--updated {
  color: #868686;
  font-size: 14px;
  font-style: italic;
}
.btn-preview {
  font-weight: 600;
  background-image: linear-gradient(to right, #34b9e5, #0089dc) !important;
  background-clip: text;
  -webkit-text-fill-color: transparent;
}
</style>
