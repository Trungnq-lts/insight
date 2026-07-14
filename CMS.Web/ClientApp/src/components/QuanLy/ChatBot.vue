<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header :breadcrumbs="breadcrumbs" :title="language.chatBotMa.title"></page-header>
      <v-card class="q-card-shadow rounded-lg">
        <v-row class="px-5">
          <v-col cols="12" class="d-flex align-center pt-5 pb-1">
            <v-menu offset-x max-width="80" rounded="lg">
              <template v-slot:activator="{ on, attrs }">
                <v-btn text outlined rounded color="#636363" class="pr-3 pl-5" large v-on="on" v-bind="attrs">
                  <span>
                    Hiển thị
                    {{ getPageText }}
                    <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                  </span>
                </v-btn>
              </template>
              <v-list width="80">
                <v-list-item-group color="blue lighten-1" v-model="filters.itemsPerPage">
                  <v-list-item v-for="(item, index) in itemsPerPageTextLst" :key="index" :value="item.num"
                    class="text-center" @click="getChatBots(filters)">
                    <v-list-item-title>{{ item.name }}</v-list-item-title>
                  </v-list-item>
                </v-list-item-group>
              </v-list>
            </v-menu>
            <v-spacer></v-spacer>
            <div v-if="!isMobile" class="mr-3" style="width: 220px">
              <v-tooltip top>
                <template v-slot:activator="{ on, attrs }">
                  <v-text-field v-bind="attrs" v-on="on" hide-details solo flat dense :placeholder="language.chatBotMa.searchPlaceholder"
                    prepend-inner-icon="search" v-model="keywords" @keyup.enter="getChatBots(filters)" clearable
                    class="mt-0"></v-text-field>
                </template>
                <span>{{language.chatBotMa.searchTitle}}</span>
              </v-tooltip>
            </div>
          </v-col>
          <v-col cols="12" v-if="isMobile" class="py-2">
            <v-tooltip top>
              <template v-slot:activator="{ on, attrs }">
                <v-text-field v-bind="attrs" v-on="on" hide-details solo flat dense placeholder="Tìm kiếm"
                  prepend-inner-icon="search" v-model="keywords" @keyup.enter="getChatBots(filters)" clearable
                  class="mt-0"></v-text-field>
              </template>
              <span>Nhấn enter để tìm kiếm</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table :items="danhSachChatBot" :headers="tableHeader" :loading="loading" @update:options="getChatBots"
              :options.sync="filters" :server-items-length="totalItems" :page.sync="filters.page" hide-default-footer
              @page-count="pageCount = $event" class="q-datatable">
              <template v-slot:item.thaotac="{ item }">
                <v-btn fab x-small dark depressed :loading="loading" class="bg-gradient--lightblue ma-1"
                  @click="confirmUnBlock(item)">
                  <v-icon small>mdi-lock-open-variant</v-icon>
                </v-btn>
                <v-btn fab x-small dark depressed :loading="loading" class="bg-gradient--cherry ma-1"
                  @click="confirmBlock(item)">
                  <v-icon small>mdi-lock-open</v-icon>
                </v-btn>
                <v-btn fab x-small dark depressed :loading="loading" class="bg-gradient--cherry ma-1"
                  @click="confirmDelete(item)">
                  <v-icon small>mdi-trash-can-outline</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.hocVien="{ item }">
                <div class="box-info-hocvien my-2 d-flex align-center">
                  <div class="avatar-border">
                    <v-avatar size="42">
                      <v-img :src="item.hocVien.linkAnhCaNhan
                        ? HOST +
                        '/api/fileupload/download/' +
                        item.hocVien.linkAnhCaNhan
                        : '/static/img/default-avatar.png'
                        "></v-img>
                    </v-avatar>
                  </div>
                  <div class="inner-box-info ml-2">
                    <router-link :to="`/giamsat/hocvien/${item.hocVien.id}/khoahoc`" class="
                        mb-0
                        inner-box-info__name
                        text-decoration--none
                      ">{{
                        item.hocVien.hoTen ? item.hocVien.hoTen : "Lotusian"
                      }}</router-link>
                    <p class="mb-0 inner-box-info__account">
                      {{ item.hocVien.account ? item.hocVien.account : "" }}
                    </p>
                  </div>
                </div>
              </template>
              <template v-slot:item.ngayTao="{ item }">
                {{ item.ngayTao ? formatDate(item.ngayTao) : "" }}
              </template>
              <template v-slot:item.trangThai="{ item }">
                {{ item.trangThai === 1 ? "Hoạt động" : "Đã khóa" }}
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination v-model="filters.page" class="my-3" :length="pageCount" circle total-visible="10"
                    @input="getChatBots(filters)"></v-pagination>
                </div>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">Xác nhận xóa</v-card-title>
        <v-card-text class="pt-3">Bạn có chắc chắn muốn xóa?</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>Hủy</v-btn>
          <v-btn :loading="loading" color="red darken-1" text @click="deleteChatBot">Xác Nhận</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmBlock" max-width="290">
      <v-card>
        <v-card-title class="headline">Xác nhận khóa</v-card-title>
        <v-card-text class="pt-3">Bạn có chắc chắn muốn khóa?</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmBlock = false" text>Hủy</v-btn>
          <v-btn :loading="loading" color="red darken-1" text @click="blockChatBot">Xác Nhận</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmUnBlock" max-width="290">
      <v-card>
        <v-card-title class="headline">Xác nhận mở khóa</v-card-title>
        <v-card-text class="pt-3">Bạn có chắc chắn muốn mở khóa?</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmUnBlock = false" text>Hủy</v-btn>
          <v-btn :loading="loading" color="red darken-1" text @click="unBlockChatBot">Xác Nhận</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ChatBotApi, { GetChatBotParams } from "../../apiResources/ChatBotApi";
import { ChatBotDTO } from "../../models/ChatBotDTO";
export default Vue.extend({
  data() {
    return {
      language: this.$store.state.language().layout.quanLy,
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
          name: this.$store.state.language().layout.quanLy.chatBotMa
            .filterItemAll,
        },
      ],
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: 15,
      } as GetChatBotParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      dialogConfirmBlock: false,
      dialogConfirmUnBlock: false,
      tableHeader: [
        {
          text: this.$store.state.language().layout.quanLy.chatBotMa
            .column1,
          value: "thaotac",
          align: "center",
          sortable: false,
          width: 150,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotMa
            .column2,
          value: "maChatBot",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotMa
            .column3,
          value: "hocVien",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotMa
            .column4,
          value: "ngayTao",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotMa
            .column5,
          value: "soLuotDaDung",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotMa
            .column6,
          value: "trangThai",
          align: "start",
          sortable: false,
        },
      ],
      danhSachChatBot: [] as ChatBotDTO[],
      chatBotSelected: {} as ChatBotDTO,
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
          text: "Trung tâm",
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
            this.danhSachChatBot.length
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
        this.getChatBots(this.filters);
      }
    },
  },
  created() {
    this.landing = true;
    this.getChatBots(this.filters);
  },
  methods: {
    confirmBlock(trungTam: any) {
      this.dialogConfirmBlock = true;
      this.chatBotSelected = trungTam;
    },
    confirmUnBlock(trungTam: any) {
      this.dialogConfirmUnBlock = true;
      this.chatBotSelected = trungTam;
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    getChatBots(filters: GetChatBotParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      ChatBotApi.getChatBot(filters)
        .then((res) => {
          this.danhSachChatBot = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error("Lấy danh sách chatbot thất bại!");
        });
    },
    confirmDelete(trungTam: any): void {
      this.dialogConfirmDelete = true;
      this.chatBotSelected = trungTam;
    },
    deleteChatBot(): void {
      ChatBotApi.deleteChatBot(this.chatBotSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getChatBots(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.dialogConfirmDelete = false;
          this.$snotify.error("Xóa thất bại!");
        });
    },
    blockChatBot(): void {
      ChatBotApi.blockChatBot(this.chatBotSelected.id)
        .then((res) => {
          this.dialogConfirmBlock = false;
          this.getChatBots(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.dialogConfirmDelete = false;
          this.$snotify.error("Khóa thất bại!");
        });
    },
    unBlockChatBot(): void {
      ChatBotApi.unBlockChatBot(this.chatBotSelected.id)
        .then((res) => {
          this.dialogConfirmUnBlock = false;
          this.getChatBots(this.filters);
        })
        .catch((res) => {
          this.loading = false;
          this.dialogConfirmDelete = false;
          this.$snotify.error("Khóa thất bại!");
        });
    },
  },
});
</script>
<style lang="scss" scoped>
.v-data-table .v-btn--round .v-btn__content .v-icon {
  color: white !important;
}
</style>