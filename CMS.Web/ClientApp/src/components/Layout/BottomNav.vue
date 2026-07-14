<template>
  <div class="overflow-hidden">
    <v-bottom-navigation v-model="bottomNav" color="primary" fixed class="d-flex d-sm-none q-card-shadow"
      style="z-index: 9">
      <v-btn @click.stop="updateDrawer">
        <span>Menu</span>
        <v-icon>menu</v-icon>
      </v-btn>
      <v-btn @click="showModalTaoBaiViet">
        <span>Viết bài</span>
        <v-icon>create</v-icon>
      </v-btn>
      <v-btn :to="`/profile/${myProfile.account}`">
        <span>Profile</span>
        <v-icon>account_circle</v-icon>
      </v-btn>
      <v-btn @click="showChatMessages" v-if="totalUnSeenChatMessages > 0">
        <span>Chat</span>
        <v-badge color="error" :content="totalUnSeenChatMessages" small overlap>
          <v-icon>message</v-icon>
        </v-badge>
      </v-btn>
      <v-btn @click="showChatMessages" v-else>
        <span>Chat</span>
        <v-icon>message</v-icon>
      </v-btn>
      <v-menu top offset-y>
        <template v-slot:activator="{ on, attrs }">
          <v-btn v-bind="attrs" v-on="on">
            <span>{{ language.catalog.title }}</span>
            <v-icon>description</v-icon>
          </v-btn>
        </template>
        <v-list-item-group style="background: #fff">
          <v-list-item to="/">
            <v-list-item-icon class="mr-4">
              <v-icon>mdi-newspaper-variant</v-icon>
            </v-list-item-icon>
            <v-list-item-content>
              <v-list-item-title>Bảng tin</v-list-item-title>
            </v-list-item-content>
          </v-list-item>
          <v-list-item v-for="(muc, index) in dsMucThongTin" :key="index" :value="muc.id" :to="`/bangtin/${muc.id}`">
            <v-list-item-icon class="mr-4">
              <v-icon>{{ muc.icon }}</v-icon>
            </v-list-item-icon>

            <v-list-item-content>
              <v-list-item-title>{{ muc.tenMuc }}</v-list-item-title>
            </v-list-item-content>
          </v-list-item>
        </v-list-item-group>
      </v-menu>
    </v-bottom-navigation>
    <modal-tao-bai-viet ref="modalTaoBaiViet"></modal-tao-bai-viet>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import HocVienApi from "@/apiResources/HocVienApi";
import ModalTaoBaiViet from "@/components/News/ModalTaoBaiViet.vue";
import { MucThongTinDTO } from "../../models/MucThongTinDTO";
import MucThongTinApi from "../../apiResources/MucThongTinApi";
import ChatMessages from "@/components/ChatMessages/ChatMessages.vue";

export default Vue.extend({
  name: "App",
  components: { ModalTaoBaiViet, ChatMessages },
  props: {
    totalUnSeenChatMessages: {
      type: Number,
      default: 0,
      required: true,
    },
  },
  data() {
    return {
      dsMucThongTin: [] as MucThongTinDTO[],
      bottomNav: null,
      myProfile: {} as any, language:
        this.$store.state.language().home
    };
  },
  computed: {},
  created() {
    HocVienApi.getThongTinHocVien()
      .then((res) => {
        this.myProfile = res;
      })
      .catch((res) => {
        this.$snotify.error("Lấy thông tin học viên thất bại!");
      });
    this.getMucThongTin();
  },
  mounted() { },
  methods: {
    getMucThongTin(): void {
      MucThongTinApi.getMucThongTin({ itemsPerPage: -1 })
        .then((res) => {
          this.dsMucThongTin.push(...res.data);
        })
        .catch((res) => {
          this.$snotify.error("Get danh sách danh mục thất bại!");
        });
    },
    showModalTaoBaiViet() {
      (this.$refs.modalTaoBaiViet as any).show(false, {}, true);
    },
    updateDrawer() {
      let app = this.$store.state.app;
      app.drawer = !this.$store.state.app.drawer;
      this.$store.commit("UPDATE_APP", app);
    },
    showChatMessages() {
      this.$emit("showChatMessages");
    },
  },
});
</script>
<style></style>