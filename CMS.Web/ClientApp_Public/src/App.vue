<template>
  <v-app light>
    <v-app-bar
      id="headermenu"
      color="white"
      light
      :app="$vuetify.breakpoint.smAndUp"
      height="60"
      class="q-shadow"
      clipped-left
      clipped-right
    >
      <a
        href="https://lotusacademy.edu.vn/"
        target="_blank"
        style="text-decoration: none"
        class="d-flex align-center"
      >
        <v-img
          src="static/img/logo.svg"
          :width="$vuetify.breakpoint.smAndDown ? 42 : 60"
          alt="Lotus Academy"
        />
        <v-toolbar-title class="ml-2">
          <p
            :class="`${
              $vuetify.breakpoint.smAndDown ? 'brand-name-mobile' : 'brand-name'
            } mb-0`"
          >
            Lotus Academy
          </p>
        </v-toolbar-title>
      </a>
    </v-app-bar>
    <v-main>
      <v-container fluid>
        <router-view></router-view>
        <vue-snotify></vue-snotify>
      </v-container>
    </v-main>
  </v-app>
</template>
<script lang="ts">
import "vue-snotify/styles/material.css";
import { Vue } from "vue-property-decorator";

export default Vue.extend({
  name: "App",
  components: {},
  data() {
    return {
      clipped: false,
      drawer: this.$store.state.app.drawer,
      fixed: true,
      miniVariant: false,
      right: true,
      rightDrawer: false,
      title: "",
      user: this.$store.state.user.Profile,
    };
  },
  computed: {
    isLoggedIn(): boolean {
      this.user = this.$store.state.user.Profile;
      return (
        this.$store.state.user &&
        this.$store.state.user.AccessToken &&
        this.$store.state.user.AccessToken.IsAuthenticated
      );
    },
  },
  mounted() {},
  methods: {
    checkRole(roleId: number): boolean {
      return this.$store.state.user.Profile.UserRole.indexOf(roleId) !== -1;
    },
    logout() {
      this.$router.push({
        name: "/logout",
      });
    },
    updateDrawer() {
      let app = this.$store.state.app;
      app.drawer = !this.$store.state.app.drawer;
      this.$store.commit("UPDATE_APP", app);
    },
  },
});
</script>
<style>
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
  color: #04a6e1;
  font: 600 21px Helvetica, serif;
}
.brand-name-mobile {
  color: #04a6e1;
  font: 600 18px Helvetica, serif;
}
</style>