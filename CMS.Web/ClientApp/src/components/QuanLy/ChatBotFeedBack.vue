<template>
  <div class="pa-0 pa-sm-2 mt-sm-3">
    <template v-if="!landing">
      <page-header
        :breadcrumbs="breadcrumbs"
        :title="language.chatBotFeedBack.title"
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
                    {{ language.chatBotFeedBack.titleShowLength }}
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
                    @click="getChatBotFeedBacks(filters)"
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
                    :placeholder="language.chatBotFeedBack.searchPlaceholder"
                    prepend-inner-icon="search"
                    v-model="keywords"
                    @keyup.enter="getChatBotFeedBacks(filters)"
                    clearable
                    class="mt-0"
                  ></v-text-field>
                </template>
                <span>{{ language.chatBotFeedBack.searchTitle }}</span>
              </v-tooltip>
            </div>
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
                  :placeholder="language.chatBotFeedBack.searchPlaceholder"
                  prepend-inner-icon="search"
                  v-model="keywords"
                  @keyup.enter="getChatBotFeedBacks(filters)"
                  clearable
                  class="mt-0"
                ></v-text-field>
              </template>
              <span>{{ language.chatBotFeedBack.searchTitle }}</span>
            </v-tooltip>
          </v-col>
          <v-col cols="12" class="pb-0">
            <v-data-table
              :items="danhSachChatBotFeedBack"
              :headers="tableHeader"
              :loading="loading"
              @update:options="getChatBotFeedBacks"
              :options.sync="filters"
              :server-items-length="totalItems"
              :page.sync="filters.page"
              hide-default-footer
              @page-count="pageCount = $event"
              class="q-datatable"
            >
              <template v-slot:item.chatBot.hocVien="{ item }">
                <div class="box-info-hocvien my-2 d-flex align-center">
                  <div class="avatar-border">
                    <v-avatar size="42">
                      <v-img
                        :src="
                          item.chatBot.hocVien.linkAnhCaNhan
                            ? HOST +
                              '/api/fileupload/download/' +
                              item.chatBot.hocVien.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                        "
                      ></v-img>
                    </v-avatar>
                  </div>
                  <div class="inner-box-info ml-2">
                    <router-link
                      :to="`/giamsat/hocvien/${item.chatBot.hocVien.id}/khoahoc`"
                      class="mb-0 inner-box-info__name text-decoration--none"
                      >{{
                        item.chatBot.hocVien.hoTen
                          ? item.chatBot.hocVien.hoTen
                          : "Lotusian"
                      }}</router-link
                    >
                    <p class="mb-0 inner-box-info__account">
                      {{
                        item.chatBot.hocVien.account
                          ? item.chatBot.hocVien.account
                          : ""
                      }}
                    </p>
                  </div>
                </div>
              </template>
              <template v-slot:item.cauHoi="{ item }">
                <v-menu offset-y bottom>
                  <template v-slot:activator="{ on }">
                    <v-chip v-on="on" class="my-2 q-chip" small>{{
                      language.chatBotFeedBack.btnTitleShowContent
                    }}</v-chip>
                  </template>
                  <v-card style="max-width: 400px">
                    <div
                      style="white-space: pre-wrap; padding: 20px"
                      v-html="item.cauHoi"
                    />
                  </v-card>
                </v-menu>
              </template>
              <template v-slot:item.cauTraLoi="{ item }">
                <v-menu offset-y bottom>
                  <template v-slot:activator="{ on }">
                    <v-chip v-on="on" class="my-2 q-chip" small>{{
                      language.chatBotFeedBack.btnTitleShowContent
                    }}</v-chip>
                  </template>
                  <v-card style="max-width: 400px">
                    <div
                      style="white-space: pre-wrap; padding: 20px"
                      v-html="item.cauTraLoi"
                    />
                  </v-card>
                </v-menu>
              </template>
              <template v-slot:item.moTa="{ item }">
                <v-menu offset-y bottom>
                  <template v-slot:activator="{ on }">
                    <v-chip v-on="on" class="my-2 q-chip" small>{{
                      language.chatBotFeedBack.btnTitleShowContent
                    }}</v-chip>
                  </template>
                  <v-card style="max-width: 400px">
                    <div
                      style="white-space: pre-wrap; padding: 20px"
                      v-html="item.moTa"
                    />
                  </v-card>
                </v-menu>
              </template>
              <template v-slot:item.ngayDanhGia="{ item }">
                {{ item.ngayDanhGia ? formatDate(item.ngayDanhGia) : "" }}
              </template>
              <template v-slot:item.diemDanhGia="{ item }">
                <v-rating
                  v-model="item.diemDanhGia"
                  bg-color="orange-lighten-1"
                  color="blue"
                  readonly
                ></v-rating>
              </template>
              <template v-slot:footer>
                <div class="table__footer--pagination d-flex justify-center">
                  <v-pagination
                    v-model="filters.page"
                    class="my-3"
                    :length="pageCount"
                    circle
                    total-visible="10"
                    @input="getChatBotFeedBacks(filters)"
                  ></v-pagination>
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
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ChatBotFeedBackApi, {
  GetChatBotFeedBackParams,
} from "../../apiResources/ChatBotFeedBackApi";
import { ChatBotFeedBackDTO } from "../../models/ChatBotFeedBackDTO";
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
          name: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .filterItemAll,
        },
      ],
      loading: false,
      landing: false,
      filters: {
        itemsPerPage: 15,
      } as GetChatBotFeedBackParams,
      totalItems: 0 as number | undefined,
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .headerItemStudent,
          value: "chatBot.hocVien",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .headerItemQuestion,
          value: "cauHoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .headerItemAnswer,
          value: "cauTraLoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .headerItemRate,
          value: "diemDanhGia",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .headerItemRateDate,
          value: "ngayDanhGia",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().layout.quanLy.chatBotFeedBack
            .headerItemDescription,
          value: "moTa",
          align: "center",
          sortable: false,
        },
      ],
      danhSachChatBotFeedBack: [] as ChatBotFeedBackDTO[],
      trungTamSelected: {} as ChatBotFeedBackDTO,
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
              this.danhSachChatBotFeedBack.length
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
        this.getChatBotFeedBacks(this.filters);
      }
    },
  },
  created() {
    console.log(this.$store.state.language().layout.quanLy.chatBotFeedBack.btnTitleShowContent);
    
    this.landing = true;
    this.getChatBotFeedBacks(this.filters); 
  },
  methods: {
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    getChatBotFeedBacks(filters: GetChatBotFeedBackParams) {
      this.loading = true;
      filters.keywords = this.keywords;
      ChatBotFeedBackApi.getChatBotFeedBack(filters)
        .then((res) => {
          this.danhSachChatBotFeedBack = res.data;
          this.totalItems = res.pagination.totalItems;
          this.loading = false;
          this.landing = false;
        })
        .catch((res) => {
          this.loading = false;
          this.landing = false;
          this.$snotify.error("Lấy danh sách feedback thất bại!");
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
