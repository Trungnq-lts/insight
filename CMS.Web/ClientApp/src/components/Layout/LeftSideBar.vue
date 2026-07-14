<template>
  <v-navigation-drawer
    id="appDrawer"
    persistent
    v-model="$store.state.app.drawer"
    fixed
    width="270"
    app
    floating
    clipped
  >
    <v-toolbar v-if="smAndDownScreen" elevation="0" light height="60" to="/">
      <a href="/">
        <v-img
          src="static/img/logo.png"
          :width="smAndDownScreen ? 42 : 60"
          alt="Insight"
        />
      </a>
      <router-link to="/" style="text-decoration: none">
        <v-toolbar-title class="ml-2">
          <p
            :class="`${
              smAndDownScreen ? 'brand-name-mobile' : 'brand-name'
            } mb-0`"
          >
            Lotus Academy
          </p>
        </v-toolbar-title>
      </router-link>
    </v-toolbar>
    <perfect-scrollbar class="left-drawer--scrollbar">
      <v-list id="leftSideBar" shaped>
        <template v-if="menus.length !== 0">
          <template v-for="(item, i) in menus">
            <!--group with subitems-->
            <v-list-group
              v-if="item.items && item.show"
              :key="item.name"
              :group="item.group"
              no-action="no-action"
              color="#1876f2"
            >
              <v-list-item class="pa-0" slot="activator" v-if="item.link">
                <v-list-item-icon class="mr-4">
                  <v-icon>{{ item.icon }}</v-icon>
                </v-list-item-icon>
                <v-list-item-content>
                  <v-list-item-title>{{ item.title }}</v-list-item-title>
                </v-list-item-content>
              </v-list-item>
              <template v-for="(subItem, i) in item.items">
                <!--sub group-->
                <v-list-group
                  v-if="subItem.items && subItem.show"
                  :key="subItem.name"
                  :group="subItem.group"
                  sub-group="sub-group"
                >
                  <v-list-item class="pa-0" slot="activator" ripple="ripple">
                    <v-list-item-content>
                      <v-list-item-title>
                        {{ subItem.title }}
                      </v-list-item-title>
                    </v-list-item-content>
                  </v-list-item>
                  <v-list-item
                    v-for="(grand, i) in subItem.children"
                    :key="i"
                    exact
                    :to="grand.link"
                    :href="grand.href"
                    ripple="ripple"
                  >
                    <v-list-item-content>
                      <v-list-item-title>{{ grand.title }}</v-list-item-title>
                    </v-list-item-content>
                  </v-list-item>
                </v-list-group>
                <!--child item-->
                <v-list-item
                  v-else-if="subItem.show"
                  :key="i"
                  exact
                  :to="subItem.link"
                  :href="subItem.href"
                  :disabled="subItem.disabled"
                  :target="subItem.target"
                  ripple="ripple"
                  class="pl-14"
                >
                  <v-list-item-icon class="mr-4">
                    <v-icon>{{ subItem.icon }}</v-icon>
                  </v-list-item-icon>
                  <v-list-item-content>
                    <v-list-item-title>
                      <span>{{ subItem.title }}</span>
                    </v-list-item-title>
                  </v-list-item-content>
                  <v-list-item-action v-if="subItem.action">
                    <v-icon :class="[subItem.actionClass || 'success--text']">{{
                      subItem.action
                    }}</v-icon>
                  </v-list-item-action>
                </v-list-item>
              </template>
            </v-list-group>
            <v-subheader v-else-if="item.header && item.show" :key="i">
              {{ item.header }}
            </v-subheader>
            <v-divider
              v-else-if="item.divider && item.show"
              :key="i"
            ></v-divider>
            <!--top-level link-->
            <v-list-item
              v-else-if="item.show"
              exact
              :to="item.link"
              :href="item.href"
              ripple="ripple"
              :disabled="item.disabled"
              :target="item.target"
              rel="noopener"
              :key="item.name"
              color="#1876f2"
              class="px-4"
            >
              <v-list-item-icon v-if="item.icon" class="mr-4">
                <v-icon>{{ item.icon }}</v-icon>
              </v-list-item-icon>
              <v-list-item-content v-if="item.link">
                <v-list-item-title>{{ item.title }}</v-list-item-title>
              </v-list-item-content>
              <v-list-item-content v-if="item.href">
                <a
                  style="text-decoration: none; color: #401111"
                  :href="item.href"
                  target="_blank"
                >
                  <v-list-item-title>{{ item.title }}</v-list-item-title>
                </a>
              </v-list-item-content>
              <v-list-item-action v-if="item.subAction">
                <v-icon class="success--text">{{ item.subAction }}</v-icon>
              </v-list-item-action>
            </v-list-item>
          </template>
        </template>
      </v-list>
    </perfect-scrollbar>
  </v-navigation-drawer>
</template>

<script>
import AuthService from "@/AuthService";
import ChatBotApi from "../../apiResources/ChatBotApi";
import HocVienApi from "../../apiResources/HocVienApi";
const authService = new AuthService();

export default {
  data() {
    return {
      scrollSettings: {
        maxScrollbarLength: 160,
      },
      clipped: false,
      drawer: true,
      fixed: true,
      miniVariant: false,
      right: true,
      rightDrawer: false,
      title: "",
      language: this.$store.state.language().layout,
      isAllowChatBot: false,
    };
  },
  computed: {
    smAndDownScreen() {
      return this.$vuetify.breakpoint.smAndDown;
    },
    menus() {
      this.checkChatBot();
      return [
        {
          icon: "mdi-home-circle",
          title: this.language.navBar.newFeed,
          show: true,
          link: "/",
        },
        {
          icon: "mdi-account-circle",
          title: this.language.navBar.userInfomation,
          show: true,
          link: "/hocvien/thongtincanhan",
        },
        {
          icon: "mdi-account",
          title: this.language.navBar.student.title,
          show: this.checkRoles(["HocVien"]),
          link: "/",
          items: [
            {
              icon: "mdi-marker",
              title: this.language.navBar.student.sub.attandance,
              link: "/hocvien/diemdanh",
              show: this.checkRoles(["HocVien"]),
            },
            {
              icon: "mdi-marker",
              title: this.language.navBar.student.sub.myCourse,
              show: this.checkRoles(["HocVien"]),
              link: "/hocvien/khoahoc",
            },
            {
              icon: "mdi-chat",
              title: this.language.navBar.student.sub.chatBot,
              link: "/hocvien/chatbot",
              show: this.checkRoles(["HocVien"]) && this.isAllowChatBot,
            },
            {
              icon: "mdi-chart-arc",
              title: this.language.navBar.student.sub.danhGia,
              show: this.checkRoles(["HocVien"]),
              link: "/hocvien/danhgiacuatoi",
            },
          ],
        },
        {
          icon: "mdi-tooltip-account",
          title: this.language.navBar.mentor.title,
          show: this.checkRoles(["TroGiang"]),
          link: "/",
          items: [
            {
              icon: "mdi-account-box",
              title: this.language.navBar.mentor.sub.myStudent,
              show: this.checkRoles(["TroGiang"]),
              link: "/my-students",
            },
            {
              icon: "mdi-account-supervisor-circle",
              title: this.language.navBar.mentor.sub.takeCare,
              show: this.checkRoles(["TroGiang"]),
              link: "/giamsat/hocvien",
            },
            {
              icon: "mdi-check-outline",
              title: this.language.navBar.mentor.sub.studentAttendance,
              link: "/giamsat/diemdanhhocvien",
              show: this.checkRoles(["TroGiang"]),
            },
            {
              icon: "mdi-view-list-outline",
              title: this.language.navBar.mentor.sub.assignStudent,
              show: this.checkRoles(["TroGiang"]),
              link: "/giamsat/phanconghocvien",
            },
          ],
        },
        {
          icon: "mdi-account-group",
          title: this.language.navBar.user.title,
          show: this.checkRoles(["Admin"]),
          link: "/",
          items: [
            {
              icon: "mdi-clipboard-list-outline",
              title: this.language.navBar.user.sub.listStudent,
              show: this.checkRoles(["Admin"]),
              link: "/nguoidung/quanlyhocvien",
            },
            {
              icon: "mdi-view-list-outline",
              title: this.language.navBar.user.sub.listAccount,
              show: this.checkRoles(["Admin"]),
              link: "/nguoidung/quanlytaikhoan",
            },
          ],
        },
        {
          icon: "assignment",
          title: this.language.navBar.content.title,
          show: this.checkRoles(["Admin"]),
          link: "/noidung",
          items: [
            {
              icon: "mdi-information",
              title: this.language.navBar.content.sub.information,
              show: this.checkRoles(["Admin"]),
              link: "/noidung/thongtin",
            },
            {
              icon: "mdi-subway-alert-variant",
              title: this.language.navBar.content.sub.subjects,
              show: this.checkRoles(["Admin"]),
              link: "/noidung/monhoc",
            },
            {
              icon: "mdi-counter",
              title: this.language.navBar.content.sub.courses,
              show: this.checkRoles(["Admin"]),
              link: "/noidung/khoahoc",
            },
            {
              icon: "mdi-file-video",
              title: this.language.navBar.content.sub.video,
              show: this.checkRoles(["Admin"]),
              link: "/noidung/videobaigiang",
            },
          ],
        },
        {
          icon: "dashboard",
          title: this.language.navBar.manage.title,
          show: this.checkRoles(["Admin"]),
          link: "/quanly",
          items: [
            {
              icon: "mdi-clipboard-text",
              title: this.language.navBar.manage.sub.assign,
              link: "/assignments",
              show: this.checkRoles(["Admin"]),
            },
            {
              icon: "mdi-history",
              title: this.language.navBar.manage.sub.history,
              link: "/lich-su-truy-cap",
              show: this.checkRoles(["Admin"]),
            },
            {
              icon: "mdi-clipboard-check",
              title: this.language.navBar.manage.sub.takeCareAttandance,
              link: "/giamsat/diemdanh",
              show: this.checkRoles(["Admin"]),
            },
            {
              icon: "mdi-check-outline",
              title: this.language.navBar.manage.sub.studentAttandance,
              link: "/giamsat/diemdanhhocvien",
              show: this.checkRoles(["Admin"]),
            },
            {
              icon: "mdi-set-center",
              title: this.language.navBar.manage.sub.center,
              show: this.checkRoles(["Admin"]),
              link: "/quanly/trungtam",
            },
            {
              icon: "mdi-clipboard-check-multiple-outline",
              title: this.language.navBar.manage.sub.commonManage,
              show: this.checkRoles(["Admin"]),
              link: "/quanly/quanlychung",
            },
            {
              icon: "mdi-face-agent",
              title: this.language.navBar.manage.sub.chatBot,
              link: "/quanly/chatbot",
              show: this.checkRoles(["Admin"]),
            },
            {
              icon: "mdi-comment-quote-outline",
              title: this.language.navBar.manage.sub.chatBotFeedBack,
              link: "/quanly/chatbotfeedback",
              show: this.checkRoles(["Admin"]),
            },
          ],
        },
        {
          icon: "mdi-format-list-text",
          title: this.language.navBar.testOnline.title,
          show: true,
          link: "/",
          items: [
            {
              icon: "mdi-marker",
              title: this.language.navBar.testOnline.sub.check,
              show: this.checkRoles(["HocVien"]),
              link: "/thu-vien-de-thi",
            },
            {
              icon: "mdi-marker",
              title: this.language.navBar.testOnline.sub.testLibrary,
              show: this.checkRoles(["Admin"]),
              link: "/quanly/dethi",
            },
            {
              icon: "mdi-head-question-outline",
              title: this.language.navBar.testOnline.sub.quizLibrary,
              show: this.checkRoles(["Admin"]),
              link: "/quanly/khocauhoi",
            },
            {
              icon: "mdi-cog",
              title: this.language.navBar.testOnline.sub.settingManage,
              show: this.checkRoles(["Admin"]),
              link: "/quanly/test-online/cai-dat",
            },
          ],
        },
        {
          icon: "mdi-calendar-multiple-check",
          title: this.language.navBar.job.title,
          show: true,
          link: "/congviec",
          items: [
            {
              icon: "mdi-briefcase",
              title: this.language.navBar.job.sub.jobGroupManage,
              show: this.checkRoles(["Admin"]),
              link: "/congviec/quanlynhomviec",
            },
            {
              icon: "mdi-cogs",
              title: this.language.navBar.job.sub.setting,
              show: this.checkRoles(["Admin"]),
              link: "/congviec/cauhinh",
            },
            {
              icon: "mdi-account-tie",
              title: this.language.navBar.job.sub.myJobGroup,
              show: this.checkRoles(["HocVien"]),
              link: "/congviec/nhomvieccuatoi",
            },
          ],
        },
        {
          icon: "mdi-toolbox",
          title: this.language.navBar.marketingTools.title,
          show: this.checkRoles(["Admin", "Marketing"]),
          link: "/",
          items: [
            {
              icon: "mdi-message-text",
              title: this.language.navBar.marketingTools.sub.templateMessage,
              show: this.checkRoles(["Admin", "Marketing"]),
              link: "/marketing-tools/mau-tin-nhan",
            },
            {
              icon: "mdi-face-agent",
              title: this.language.navBar.marketingTools.sub.studentInterested,
              show: this.checkRoles(["Admin", "Marketing"]),
              link: "/marketing-tools/hoc-vien-quan-tam",
            },
          ],
        },
      ];
    },
    myRoles() {
      return this.$store.state.user.Profile.UserRoles;
    },
  },
  methods: {
    checkRole(role) {
      if (this.myRoles) {
        return this.myRoles.indexOf(role) !== -1;
      }
      return false;
    },
    checkRoles(roles) {
      if (this.myRoles) {
        for (let i = 0; i < roles.length; i++) {
          if (this.myRoles.indexOf(roles[i]) !== -1) return true;
        }
      }
      return false;
    },
    async checkChatBot() {
      const hocVien = await HocVienApi.getThongTinHocVien();
      this.isAllowChatBot = await ChatBotApi.checkChatBotExist(hocVien.id);
    },
  },
};
</script>
<style>
.left-drawer--scrollbar {
  height: calc(100vh - 65px);
}

.v-application--is-ltr .v-list-item__action:first-child,
.v-application--is-ltr .v-list-item__icon:first-child {
  margin-right: 0;
}

#appDrawer {
  box-shadow: 0px 0px 20px 0px rgba(44, 101, 144, 0.1);
}
</style>
<style lang="scss" scoped>
.v-list-item--active {
  color: #0866ff !important;
}

.v-application .pl-14 {
  padding-left: 28px !important;
}

.v-application .mr-4 {
  margin-right: 10px !important;
}
</style>
