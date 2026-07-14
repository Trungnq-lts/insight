<template>
  <v-card flat tile min-height="380" class="d-flex flex-column">
    <v-toolbar v-if="path" dense flat class="shrink">
      <v-text-field
        solo
        flat
        hide-details
        label="Tìm kiếm"
        v-model="filter"
        prepend-inner-icon="mdi-filter-outline"
        class="ml-n3"
      ></v-text-field>
      <v-btn icon v-if="false">
        <v-icon>mdi-eye-settings-outline</v-icon>
      </v-btn>
      <v-btn-toggle small v-model="listView" mandatory>
        <v-btn small :value="false">
          <v-icon>view_module</v-icon>
        </v-btn>

        <v-btn small :value="true">
          <v-icon>view_list</v-icon>
        </v-btn>
      </v-btn-toggle>
      <v-btn icon @click="load">
        <v-icon>mdi-refresh</v-icon>
      </v-btn> </v-toolbar
    ><v-divider v-if="path"></v-divider>
    <confirm ref="confirm"></confirm>
    <v-card-text
      v-if="!path"
      class="grow d-flex justify-center align-center grey--text"
      >Chọn một thư mục để mở</v-card-text
    >
    <v-card-text
      v-else-if="isFile"
      class="grow d-flex justify-center align-center"
      >File: {{ path }}</v-card-text
    >
    <v-card-text
      scrollable
      v-else-if="dirs.length || files.length"
      class="grow pa-3"
    >
      <template v-if="listView">
        <v-list subheader v-if="dirs.length" nav>
          <v-subheader class="pa-0">Thư mục</v-subheader>
          <v-list-item
            v-for="item in dirs"
            :key="item.name"
            @click="changePath(item.id)"
            class="pl-0"
          >
            <v-list-item-avatar>
              <v-icon>mdi-folder-outline</v-icon>
            </v-list-item-avatar>
            <v-list-item-content>
              <v-list-item-title v-text="item.name"></v-list-item-title>
            </v-list-item-content>
            <v-list-item-action>
              <v-btn icon @click.stop="deleteItem(item, 'dir')">
                <v-icon size="20" color="grey darken-1"
                  >mdi-delete-outline</v-icon
                >
              </v-btn>
              <!-- <v-btn icon v-if="false">
                <v-icon color="grey lighten-1">mdi-information</v-icon>
              </v-btn> -->
            </v-list-item-action>
          </v-list-item>
        </v-list>
        <v-divider v-if="dirs.length && files.length"></v-divider>
        <v-list subheader v-if="files.length" nav>
          <v-subheader class="pa-0">Tệp</v-subheader>
          <v-list-item
            v-for="item in files"
            :key="item.id"
            @click="fileClicked(item)"
            @dblclick="fileDbClicked(item)"
            class="pl-0"
          >
            <v-list-item-avatar>
              <v-icon>{{
                icons[item.extension.toLowerCase()] || icons["other"]
              }}</v-icon>
            </v-list-item-avatar>

            <v-list-item-content class="py-2">
              <v-list-item-title>
                {{ item.name }}
              </v-list-item-title>
              <v-list-item-subtitle>
                {{ formatBytes(item.size) }}

                <!-- <v-btn small icon @click.stop="deleteItem(item, 'file')">
                  <v-icon small color="red">mdi-delete-outline</v-icon>
                </v-btn>
                <v-btn
                  icon
                  small
                  :href="`${apiUri}api/media/download/${item.id}/${item.name}`"
                  target="_blank"
                >
                  <v-icon small color="primary">mdi-download</v-icon>
                </v-btn> -->
              </v-list-item-subtitle>
            </v-list-item-content>

            <div class="d-flex">
              <v-btn small icon @click.stop="deleteItem(item, 'file')">
                <v-icon size="20" class="mx-2" color="grey darken-1"
                  >mdi-delete-outline</v-icon
                >
              </v-btn>
              <v-btn
                icon
                small
                :href="`${apiUri}api/media/download/${item.id}/${item.name}`"
                target="_blank"
              >
                <v-icon size="20" class="mx-2" color="grey darken-1"
                  >mdi-download</v-icon
                >
              </v-btn>
            </div>
          </v-list-item>
        </v-list>
      </template>
      <template v-else>
        <div class="d-flex flex-wrap">
          <v-card
            v-for="item in dirs"
            :key="item.name"
            flat
            outlined
            class="text-center ma-2"
            :title="item.name"
            @click="changePath(item.id)"
            @contextmenu="showFolderMenuContext(item, $event)"
            :ripple="false"
            width="238"
            height="238"
          >
            <v-icon size="190">folder</v-icon>
            <v-card-actions class="d-flex justify-center pa-3">
              <div class="text-truncate">
                {{ item.name }}
              </div>
            </v-card-actions>
          </v-card>
          <v-card
            v-for="item in files"
            :key="item.id"
            flat
            outlined
            class="text-center ma-2"
            :title="item.name"
            @click="fileClicked(item)"
            @dblclick="fileDbClicked(item)"
            @contextmenu="showFileMenuContext(item, $event)"
            :ripple="false"
            width="238"
            height="238"
          >
            <v-img
              height="190"
              class="grey lighten-3"
              :src="`${apiUri}api/media/download/${item.id}/${item.name}`"
              v-if="isImage(item.extension.toLowerCase())"
            >
            </v-img>
            <v-icon v-else size="190">{{
              icons[item.extension.toLowerCase()] || icons["other"]
            }}</v-icon>
            <v-card-actions class="py-3 px-4">
              <div :title="item.name" class="text-truncate">
                {{ item.name }}
              </div>
            </v-card-actions>
            <!-- <div>
                {{ formatBytes(item.size) }}
              </div> -->
          </v-card>
        </div>
      </template>
    </v-card-text>
    <v-card-text
      v-else-if="filter"
      class="grow d-flex justify-center align-center grey--text py-5"
      >Không tìm thấy tệp tin hoặc thư mục</v-card-text
    >
    <v-card-text
      v-else
      class="grow d-flex justify-center align-center grey--text py-5"
      >Thư mục này trống</v-card-text
    >

    <v-toolbar v-if="false && path" dense flat class="shrink">
      <v-btn icon>
        <v-icon>mdi-download</v-icon>
      </v-btn>
    </v-toolbar>
    <v-menu
      v-model="showFolderMenu"
      :position-x="x"
      :position-y="y"
      absolute
      offset-y
      rounded="lg"
    >
      <v-list v-if="itemSelected" dense>
        <v-list-item @click.stop="deleteItem(itemSelected, 'dir')">
          <v-list-item-title>Remove</v-list-item-title>
        </v-list-item>
      </v-list>
    </v-menu>
    <v-menu
      v-model="showFileMenu"
      :position-x="x"
      :position-y="y"
      absolute
      offset-y
      rounded="lg"
    >
      <v-list dense v-if="itemSelected">
        <v-list-item @click.stop="fileDbClicked(itemSelected)">
          <v-list-item-title>Select</v-list-item-title>
        </v-list-item>
        <v-list-item @click.stop="deleteItem(itemSelected, 'file')">
          <v-list-item-title>Remove</v-list-item-title>
        </v-list-item>
        <v-list-item
          :href="`${apiUri}api/media/download/${itemSelected.id}/${itemSelected.name}`"
          target="_blank"
        >
          <v-list-item-title>Download</v-list-item-title>
        </v-list-item>
      </v-list>
    </v-menu>
  </v-card>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import MediaApi from "@/apiResources/MediaApi";
import { formatBytes } from "./util";
import Confirm from "./Confirm.vue";
export default Vue.extend({
  props: {
    icons: Object,
    storage: String,
    path: Number,
    endpoints: Object,
    axios: Function,
    refreshPending: Boolean,
  },
  components: {
    Confirm,
  },
  data() {
    return {
      isFile: false,
      items: [] as any,
      filter: "",
      filesSelected: [] as any[],
      isMultilSelect: false,
      apiUri: process.env.VUE_APP_ROOT_API,
      listView: false,
      showFileMenu: false,
      showFolderMenu: false,
      x: 0,
      y: 0,
      itemSelected: null as any,
    };
  },
  computed: {
    dirs(): any {
      if (!this.items.children) return [];
      return this.items.children.filter((item: any) =>
        item.name.includes(this.filter)
      );
    },
    files(): any {
      if (!this.items.files) return [];
      return this.items.files.filter((item: any) =>
        item.name.includes(this.filter)
      );
    },
  },
  methods: {
    showFolderMenuContext(itemSelected: any, e: any) {
      this.itemSelected = itemSelected;
      e.preventDefault();
      this.showFolderMenu = false;
      this.x = e.clientX;
      this.y = e.clientY;
      this.$nextTick(() => {
        this.showFolderMenu = true;
      });
    },
    showFileMenuContext(itemSelected: any, e: any) {
      this.itemSelected = itemSelected;
      e.preventDefault();
      this.showFileMenu = false;
      this.x = e.clientX;
      this.y = e.clientY;
      this.$nextTick(() => {
        this.showFileMenu = true;
      });
    },
    isImage(extension: string) {
      if (
        extension === "png" ||
        extension === "jpg" ||
        extension === "jpeg" ||
        extension === "gif"
      )
        return true;
      return false;
    },
    formatBytes,
    changePath(path: any) {
      this.$emit("path-changed", path);
    },
    fileClicked(item: any) {
      let index = this.filesSelected.indexOf(item);
      if (index == -1) {
        this.filesSelected.push(item);
      } else {
        this.filesSelected.splice(index, 1);
      }
      // console.log(item);
    },
    fileDbClicked(item: any) {
      var selectActionFunction = this.getUrlParam("selectActionFunction");
      if (window.opener && window.opener.selectActionFunction)
        window.opener.selectActionFunction(
          `${this.apiUri}api/media/download/${item.id}/${item.name}`
        );
      let funcNum = this.getUrlParam("CKEditorFuncNum");
      if (funcNum)
        window.opener.CKEDITOR.tools.callFunction(
          funcNum,
          `${this.apiUri}api/media/download/${item.id}/${item.name}`
        );
      window.close();
    },
    getUrlParam(paramName: any) {
      var reParam = new RegExp("(?:[?&]|&)" + paramName + "=([^&]+)", "i");
      var match = window.location.search.match(reParam);

      return match && match.length > 1 ? match[1] : null;
    },
    async load() {
      if (this.path == null) return;
      this.$emit("loading", true);
      MediaApi.getMyFolderDetail(this.path).then((res) => {
        this.items = res;
      });
      this.$emit("loading", false);
    },
    async deleteItem(item: any, type: string) {
      let confirmed = await (this.$refs.confirm as any).open(
        "Delete",
        `Are you sure<br>you want to delete this ${
          type === "dir" ? "folder" : "file"
        }?<br><em>${item.name}</em>`
      );
      if (confirmed) {
        this.$emit("loading", true);
        if (type === "dir") {
          MediaApi.deleteMyFolder(item.id).then((res) => {
            // console.log("delete folder");
            this.$emit("file-deleted");
            this.$emit("loading", false);
          });
        } else {
          MediaApi.deleteMyFile(item.id).then((res) => {
            // console.log("delete file");
            this.$emit("file-deleted");
            this.$emit("loading", false);
          });
        }
      }
    },
  },
  watch: {
    async path() {
      this.items = [];
      await this.load();
    },
    async refreshPending() {
      if (this.refreshPending) {
        await this.load();
        this.$emit("refreshed");
      }
    },
  },
});
</script>

<style lang="scss" scoped>
.v-card {
  height: 100%;
}
</style>