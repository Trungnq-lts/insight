<template>
  <v-app light>
    <left-side-bar v-if="isLoggedIn"></left-side-bar>
    <v-app-bar
      v-if="isLoggedIn"
      id="headermenu"
      color="#fff"
      light
      :app="$vuetify.breakpoint.smAndUp"
      height="60"
      class="q-shadow"
      clipped-left
      clipped-right
    >
      <v-app-bar-nav-icon
        @click.stop="updateDrawer"
        style="height: 42px; width: 42px; color: white !important"
      >
      </v-app-bar-nav-icon>
      <template>
        <a href="/">
          <v-img src="/static/img/logo_new.png" width="120px" alt="Insight" />
        </a>
        <!-- <router-link to="/" style="text-decoration: none">
          <v-toolbar-title class="ml-2">
            <p
              :class="`${
                smAndDownScreen ? 'brand-name-mobile' : 'brand-name'
              } mb-0`"
            >
              LTS EDU
            </p>
          </v-toolbar-title>
        </router-link> -->
      </template>
      <v-spacer></v-spacer>
      <div class="d-flex align-center">
        <div class="box-header-profile pr-0 pr-sm-3">
          <router-link
            class="d-flex align-center color-white"
            :to="`/profile/${myProfile.account}`"
            style="text-decoration: none !important"
          >
            <v-avatar
              :size="$vuetify.breakpoint.smAndUp ? 32 : 40"
              class="mr-0 mr-sm-2"
            >
              <v-img
                :src="
                  myProfile.linkAnhCaNhan
                    ? HOST +
                      '/api/fileupload/download/' +
                      myProfile.linkAnhCaNhan
                    : '/static/img/default-avatar.png'
                "
                class="grey lighten-2 border-img--1"
              ></v-img>
            </v-avatar>
            <span
              v-if="myProfile && myProfile.hoTen && $vuetify.breakpoint.smAndUp"
              class="header-profile-name"
            >
              {{ myProfile.hoTen }}
            </span>
          </router-link>
        </div>
        <template v-if="$vuetify.breakpoint.smAndUp">
          <v-btn
            fab
            height="40"
            width="40"
            elevation="0"
            class="ml-2"
            :color="$store.state.app.sharingScreen ? '#E7F3FF' : '#f5f5f5'"
            @click="startScreenshare"
          >
            <v-icon
              size="22"
              :color="$store.state.app.sharingScreen ? '#1876F2' : '#0866FF'"
              >mdi-monitor-share
            </v-icon>
          </v-btn>
          <v-menu
            v-if="isAdminOrTroGiang && usersShare && usersShare.length > 0"
            rounded="lg"
            bottom
            left
            offset-y
            :close-on-content-click="false"
            transition="slide-y-transition"
          >
            <template v-slot:activator="{ on }">
              <v-btn
                fab
                v-on="on"
                height="40"
                width="40"
                elevation="0"
                light
                class="ml-2"
                color="white"
              >
                <v-icon color="#0866FF">monitor</v-icon>
              </v-btn>
            </template>
            <v-list nav>
              <div class="my-2">Người dùng đang chia sẻ</div>
              <v-list-item
                class="mb-0"
                v-for="(userShare, iUserShare) in usersShare"
                :key="iUserShare"
                @click="showMonitor(userShare)"
              >
                <v-list-item-avatar size="36" class="mr-2 my-2">
                  <v-img
                    :src="
                      userShare.linkAnhCaNhan
                        ? HOST +
                          '/api/fileupload/download/' +
                          userShare.linkAnhCaNhan
                        : '/static/img/default-avatar.png'
                    "
                    class="grey lighten-2 border-img--1"
                  ></v-img>
                </v-list-item-avatar>
                <v-list-item-content>
                  <div class="mr-1" style="font-size: 16px; color: #050505">
                    {{ userShare.hoTen ? userShare.hoTen : "Lotusian" }}
                  </div>
                </v-list-item-content>
              </v-list-item>
            </v-list>
          </v-menu>
          <v-badge
            color="#EA5455"
            :content="totalUnSeenChatMessages"
            overlap
            v-if="totalUnSeenChatMessages > 0"
          >
            <v-btn
              fab
              height="40"
              width="40"
              elevation="0"
              class="ml-2"
              :color="$store.state.app.chatDrawer ? '#E7F3FF' : '#f5f5f5'"
              @click="showChatMessagesDrawer"
            >
              <v-icon
                size="22"
                :color="$store.state.app.chatDrawer ? '#1876F2' : '#0866FF'"
              >
                mdi-message-text
              </v-icon>
            </v-btn>
          </v-badge>
          <v-btn
            v-else
            fab
            height="40"
            width="40"
            elevation="0"
            class="ml-2"
            :color="$store.state.app.chatDrawer ? '#E7F3FF' : '#f5f5f5'"
            @click="showChatMessagesDrawer"
          >
            <v-icon
              size="22"
              :color="$store.state.app.chatDrawer ? '#1876F2' : '#0866FF'"
            >
              mdi-message-text
            </v-icon>
          </v-btn>
        </template>
        <v-menu
          rounded="lg"
          bottom
          left
          offset-y
          :close-on-content-click="false"
          transition="scale-transition"
          origin="top right"
        >
          <template v-slot:activator="{ on }">
            <v-btn
              fab
              v-on="on"
              height="40"
              width="40"
              elevation="0"
              light
              class="ml-2"
              color="#f5f5f5"
            >
              <v-icon size="24" color="#0866FF">mdi-translate</v-icon>
            </v-btn>
          </template>
          <v-list nav>
            <v-list-item-group color="blue">
              <v-list-item
                :href="'/'"
                class="mb-0"
                v-for="(languaItem, index) in language.header.language"
                :key="index"
                @click="checkoutLanguage(languaItem.type)"
              >
                <v-list-item-avatar size="36" class="mr-2 my-2" color="#DFE1E5">
                  <v-avatar size="42">
                    <v-img :src="languaItem.src" style="width: 42px"></v-img>
                  </v-avatar>
                </v-list-item-avatar>
                <v-list-item-content>
                  <div class="mr-1" style="font-size: 16px; color: #050505">
                    {{ languaItem.name }}
                  </div>
                </v-list-item-content>
              </v-list-item>
            </v-list-item-group>
          </v-list>
        </v-menu>
        <v-menu
          rounded="lg"
          bottom
          left
          offset-y
          :close-on-content-click="false"
          transition="scale-transition"
          origin="top right"
        >
          <template v-slot:activator="{ on }">
            <v-btn
              fab
              v-on="on"
              height="40"
              width="40"
              elevation="0"
              light
              class="ml-2"
              color="#f5f5f5"
            >
              <v-icon size="34" color="#0866FF">mdi-chevron-down</v-icon>
            </v-btn>
          </template>
          <v-list nav>
            <v-list-item-group color="blue">
              <v-list-item class="mb-0" :href="'/identity/account/manage'">
                <v-list-item-avatar size="36" class="mr-2 my-2" color="#DFE1E5">
                  <v-icon size="24" color="#1D1F23">mdi-cog</v-icon>
                </v-list-item-avatar>
                <v-list-item-content>
                  <div class="mr-1" style="font-size: 16px; color: #050505">
                    {{ language.header.myAccount }}
                  </div>
                </v-list-item-content>
              </v-list-item>
              <v-list-item class="mb-0" @click="logout">
                <v-list-item-avatar size="36" class="mr-2 my-2" color="#DFE1E5">
                  <v-icon size="24" color="#1D1F23">mdi-logout</v-icon>
                </v-list-item-avatar>
                <v-list-item-content>
                  <div class="mr-1" style="font-size: 16px; color: #050505">
                    {{ language.header.signOut }}
                  </div>
                </v-list-item-content>
              </v-list-item></v-list-item-group
            >
          </v-list>
        </v-menu>
      </div>
    </v-app-bar>
    <v-main
      style="background-color: #f0f2f5; padding-bottom: 50px"
      class="pt-sm-11 pb-sm-0"
    >
      <v-container fluid grid-list-md class="mt-md-1 px-3">
        <transition
          name="fade"
          mode="out-in"
          @beforeLeave="beforeLeave"
          @enter="enter"
          @afterEnter="afterEnter"
        >
          <router-view></router-view>
        </transition>
        <chat-messages
          ref="chatMessages"
          @pushTotalUnSeenChatMessages="onPushTotalUnSeenChatMessages"
        />
        <vue-snotify></vue-snotify>
      </v-container>
      <bottom-nav
        :totalUnSeenChatMessages="totalUnSeenChatMessages"
        @showChatMessages="showChatMessages"
        v-if="$vuetify.breakpoint.xsOnly"
      ></bottom-nav>
    </v-main>
  </v-app>
</template>
<script lang="ts">
import "vue-snotify/styles/material.css";
import { Vue } from "vue-property-decorator";
import LeftSideBar from "@/components/Layout/LeftSideBar.vue";
import BottomNav from "@/components/Layout/BottomNav.vue";
import AuthService from "@/AuthService";
const auth2 = new AuthService();
import ChatMessages from "@/components/ChatMessages/ChatMessages.vue";
import HocVienApi from "./apiResources/HocVienApi";
import LichSuTruyCapApi from "./apiResources/LichSuTruyCapApi";
import { LichSuTruyCapDTO } from "./models/LichSuTruyCapDTO";
import axios from "axios";
import Bowser from "bowser";
export default Vue.extend({
  name: "App",
  components: { LeftSideBar, ChatMessages, BottomNav },
  data() {
    return {
      bottomNav: null,
      clipped: false,
      drawer: this.$store.state.app.drawer,
      fixed: true,
      miniVariant: false,
      right: true,
      rightDrawer: false,
      title: "",
      user: this.$store.state.user.Profile,
      myProfile: {} as any,
      totalUnSeenChatMessages: 0,
      prevHeight: 0 as any,
      HOST: process.env.VUE_APP_ROOT_API,
      lichSuTruyCap: {} as LichSuTruyCapDTO,
      timer: null as any,
      language: this.$store.state.language().layout,
    };
  },
  computed: {
    isLoggedIn(): boolean {
      return true;
      // this.user = this.$store.state.user.Profile;
      // return (
      //   this.$store.state.user &&
      //   this.$store.state.user.AccessToken &&
      //   this.$store.state.user.AccessToken.IsAuthenticated
      // );
    },
    isHocVien(): boolean {
      return this.$store.state.user.Profile.UserRoles.indexOf("HocVien") !== -1;
    },
    isAdminOrTroGiang(): boolean {
      return (
        this.$store.state.user.Profile.UserRoles.indexOf("Admin") !== -1 ||
        this.$store.state.user.Profile.UserRoles.indexOf("TroGiang") !== -1
      );
    },
    usersShare(): any[] {
      return this.$store.state.usersShareScreen;
    },
  },
  // watch: {
  //   "$store.state.user.Profile.UserRoles": function (newVal) {
  //     this.checkRolesForShareScreen(newVal);
  //   },
  // },
  created() {
    if (this.timer) {
      clearInterval(this.timer);
      this.timer = null;
    }
    this.getBrowserName();
    this.getIpAddress();
    HocVienApi.getThongTinHocVien()
      .then((res) => {
        this.myProfile = res;
        this.$store.commit("GET_PROFILE_USER", res);
      })
      .catch((res) => {
        this.$snotify.error("Lấy thông tin học viên thất bại!");
      });
  },
  mounted() {
    this.$store.commit("CLEAR_ALL_DATA");
  },
  methods: {
    checkoutLanguage(type: any) {
      this.$store.commit("CHECKOUT_LANGUAGE", type);
    },
    logout() {
      this.$store.commit("CLEAR_ALL_DATA");
      (window as any).location.href = "/identity/account/manage/confirmlogout";
    },
    updateDrawer() {
      let app = this.$store.state.app;
      app.drawer = !this.$store.state.app.drawer;
      this.$store.commit("UPDATE_APP", app);
    },
    onPushTotalUnSeenChatMessages(totalUnSeenChatMessages: any) {
      this.totalUnSeenChatMessages = totalUnSeenChatMessages;
    },
    showMonitor(user: any) {
      (this.$refs.chatMessages as any).showMonitor(user);
    },
    showChatMessages() {
      (this.$refs.chatMessages as any).show();
    },
    checkRolesForShareScreen(myRoles: any[]) {
      if (
        myRoles &&
        myRoles.length === 1 &&
        myRoles.indexOf("HocVien") !== -1
      ) {
        this.startScreenshare();
      }
    },
    startScreenshare() {
      if (this.$store.state.app.sharingScreen)
        this.$snotify.info("Bạn đang chia sẻ màn hình");
      else (this.$refs.chatMessages as any).startScreenshare();
    },
    showChatMessagesDrawer() {
      (this.$refs.chatMessages as any).showChatContacts();
    },
    beforeLeave(element: any) {
      this.prevHeight = getComputedStyle(element).height;
    },
    enter(element: any) {
      const { height } = getComputedStyle(element);

      element.style.height = this.prevHeight;

      setTimeout(() => {
        element.style.height = height;
      });
    },
    afterEnter(element: any) {
      element.style.height = "auto";
    },
    getIpAddress() {
      axios
        .get("https://api.ipify.org/?format=json")
        .then((res) => {
          this.lichSuTruyCap.clientIpAddress = res.data.ip;
          this.truyCapApp();
        })
        .catch((res) => {
          this.lichSuTruyCap.clientIpAddress = "Unknown";
          this.truyCapApp();
        });
    },
    getBrowserName() {
      if (window.navigator.userAgent.indexOf("coc_coc_browser") !== -1)
        this.lichSuTruyCap.browser = "Cốc cốc";
      else {
        const browser = Bowser.getParser(window.navigator.userAgent);
        this.lichSuTruyCap.browser = browser.getBrowserName();
      }
    },
    truyCapApp() {
      LichSuTruyCapApi.createLichSuTruyCap(this.lichSuTruyCap)
        .then((res) => {
          this.lichSuTruyCap = res;
          this.startTimer();
        })
        .catch((res) => {
          this.$snotify.error("Truy cập thất bại!");
        });
    },
    updateThoiGianTruyCap() {
      axios
        .get("https://api.ipify.org/?format=json")
        .then((res) => {
          this.lichSuTruyCap.clientIpAddress = res.data.ip;
          this.updateLichSu();
        })
        .catch((res) => {
          this.lichSuTruyCap.clientIpAddress = "Unknown";
          this.updateLichSu();
        });
    },
    updateLichSu() {
      LichSuTruyCapApi.updateLichSuTruyCap(
        this.lichSuTruyCap.id,
        this.lichSuTruyCap
      )
        .then((res) => {
          this.lichSuTruyCap = res;
        })
        .catch((res) => {
          this.$snotify.error("Cập nhật thời gian online thất bại!");
        });
    },
    startTimer() {
      this.timer = setInterval(() => this.updateThoiGianTruyCap(), 60000);
    },
  },
});
</script>
<style>
.v-text-field .v-input__slot {
  border-color: #f0f2f5;
}

tbody tr:hover {
  background-color: #f0f2f5;
}

.v-list .v-list-item--active {
  color: #0866ff;
}

.v-application .blue--text {
  color: #0866ff !important;
  caret-color: #0866ff !important;
}

.v-navigation-drawer__border {
  display: none;
}

.theme--light.v-card,
.v-divider {
  /* border-color: #FCEDDA; */
  border: none;
}

.color-white {
  color: white !important;
}

.drawer-menu--scroll {
  height: calc(100vh - 65px);
  overflow: auto;
}

#headermenu .v-text-field.v-text-field--solo .v-input__control {
  min-height: 35px;
}

.v-select__selections,
.v-chip,
.v-chip__content,
.v-chip__content span {
  max-width: 100%;
}

.q-shadow {
  box-shadow: 0px 0px 20px 0px rgba(44, 101, 144, 0.1) !important;
}

/* transition */
.fade-enter-active,
.fade-leave-active {
  transition-duration: 0.3s;
  transition-property: height, opacity;
  transition-timing-function: ease;
  overflow: hidden;
}

.fade-enter,
.fade-leave-active {
  opacity: 0;
}

.box-header-profile {
  /* background: #e4e6eb; */
  border-radius: 50px;
  transition: all 0.2s ease-in-out;
}

.box-header-profile:hover {
  background: #e4e6eb;
}

.header-profile-name {
  color: #3f414d;
  font-size: 16px;
  font-weight: 600;
}

.brand-name {
  color: white;
  font: 600 21px Helvetica, serif;
}

.brand-name-mobile {
  color: white;
  font: 600 18px Helvetica, serif;
}
</style>
<style scoped>
.v-toolbar__content .v-icon {
  color: #0866ff !important;
}
</style>
