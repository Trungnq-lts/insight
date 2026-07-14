<template>
  <v-app id="inspire">
    <v-navigation-drawer :value="false" :clipped="true" app permanent>
      <tree
        :path="path"
        :storage="activeStorage"
        :icons="icons"
        :endpoints="endpoints"
        :axios="axiosInstance"
        :refreshPending="refreshPending"
        v-on:path-changed="pathChanged"
        v-on:loading="loadingChanged"
        v-on:refreshed="refreshPending = false"
      ></tree>
    </v-navigation-drawer>

    <v-app-bar
      height="56"
      :clipped-left="true"
      color="#fff"
      app
      class="mfm-header-bar"
    >
      <!--<v-app-bar-nav-icon @@click.stop="drawer = !drawer"></v-app-bar-nav-icon>-->
      <v-toolbar-title class="d-flex align-center">
        <v-icon size="36" class="mr-2" color="#FFD767">mdi-folder</v-icon>
        <span>Media Files Manager</span>
      </v-toolbar-title>
      <v-spacer></v-spacer>
      <v-menu
        v-model="newFolderPopper"
        :close-on-content-click="false"
        :nudge-width="200"
        offset-y
      >
        <template v-slot:activator="{ on }">
          <v-btn
            :disabled="!path || path == null"
            icon
            v-on="on"
            title="Create Folder"
          >
            <v-icon size="30">create_new_folder</v-icon>
          </v-btn>
        </template>
        <v-card>
          <v-card-text>
            <v-text-field
              label="Name"
              v-model="newFolderName"
              hide-details
            ></v-text-field>
          </v-card-text>
          <v-card-actions class="px-4 pb-4">
            <div class="flex-grow-1"></div>
            <v-btn @click="newFolderPopper = false" depressed>Cancel</v-btn>
            <v-btn
              color="success"
              :disabled="!newFolderName"
              depressed
              @click="mkdir"
              >Create Folder</v-btn
            >
          </v-card-actions>
        </v-card>
      </v-menu>
      <v-btn
        :disabled="!path || path == null"
        icon
        @click="$refs.inputUpload.click()"
        title="Upload Files"
      >
        <v-icon size="30">cloud_upload</v-icon>
        <input
          v-show="false"
          ref="inputUpload"
          type="file"
          multiple
          @change="addFiles"
        />
      </v-btn>
    </v-app-bar>
    <v-main>
      <v-container class="fill-height pa-0" fluid>
        <v-row class="fill-height">
          <v-col cols="12" class="py-0">
            <list
              :path="path"
              :storage="activeStorage"
              :icons="icons"
              :endpoints="endpoints"
              :axios="axiosInstance"
              :refreshPending="refreshPending"
              v-on:path-changed="pathChanged"
              v-on:loading="loadingChanged"
              v-on:refreshed="refreshPending = false"
              v-on:file-deleted="refreshPending = true"
            ></list>
          </v-col>
        </v-row>
        <upload
          v-if="uploadingFiles !== false"
          :path="path"
          :storage="activeStorage"
          :files="uploadingFiles"
          :icons="icons"
          :axios="axiosInstance"
          :endpoint="endpoints.upload"
          :maxUploadFilesCount="maxUploadFilesCount"
          :maxUploadFileSize="maxUploadFileSize"
          v-on:add-files="addUploadingFiles"
          v-on:remove-file="removeUploadingFile"
          v-on:clear-files="uploadingFiles = []"
          v-on:cancel="uploadingFiles = false"
          v-on:uploaded="uploaded"
        ></upload>
      </v-container>
    </v-main>
  </v-app>
</template>
<script lang="ts">
import "vue-snotify/styles/material.css";
import { Vue } from "vue-property-decorator";
import Tree from "@/components/MediaFilesManager/Tree.vue";
import List from "@/components/MediaFilesManager/List.vue";
import Upload from "@/components/MediaFilesManager/Upload.vue";
import AuthService from "@/AuthService";
import MediaApi from "./apiResources/MediaApi";
import { MediaFolderDTO } from "./models/MediaFolderDTO";
const auth2 = new AuthService();
const availableStorages = [
  {
    name: "Local",
    code: "local",
    icon: "mdi-folder-multiple-outline",
  },
  {
    name: "Amazon S3",
    code: "s3",
    icon: "mdi-amazon-drive",
  },
  /*{
            name: "Dropbox",
            code: "dropbox",
            icon: "mdi-dropbox"
        }*/
];
const endpoints = {
  list: { url: "/storage/{storage}/list?path={path}", method: "get" },
  upload: { url: "/storage/{storage}/upload?path={path}", method: "post" },
  mkdir: { url: "/storage/{storage}/mkdir?path={path}", method: "post" },
  delete: { url: "/storage/{storage}/delete?path={path}", method: "post" },
};
const fileIcons = {
  zip: "mdi-folder-zip-outline",
  rar: "mdi-folder-zip-outline",
  htm: "mdi-language-html5",
  html: "mdi-language-html5",
  js: "mdi-nodejs",
  json: "mdi-json",
  md: "mdi-markdown",
  pdf: "mdi-file-pdf-box",
  png: "mdi-file-image",
  jpg: "mdi-file-image",
  jpeg: "mdi-file-image",
  mp4: "mdi-filmstrip",
  mkv: "mdi-filmstrip",
  avi: "mdi-filmstrip",
  wmv: "mdi-filmstrip",
  mov: "mdi-filmstrip",
  txt: "mdi-file-document-outline",
  xls: "mdi-file-excel-box",
  xlsx: "mdi-file-excel-box",
  doc: "mdi-file-word-box",
  docx: "mdi-file-word-box",
  ppt: "mdi-file-powerpoint-box",
  pptx: "mdi-file-powerpoint-box",
  sql: "mdi-database",
  other: "mdi-file-outline",
};
export default Vue.extend({
  name: "App",
  components: { Tree, List, Upload },
  props: {
    // comma-separated list of active storage codes
    storages: {
      type: String,
      default: () => availableStorages.map((item) => item.code).join(","),
    },
    // code of default storage
    storage: { type: String, default: "local" },
    // show tree view
    tree: { type: Boolean, default: true },
    // file icons set
    icons: { type: Object, default: () => fileIcons },
    // custom backend endpoints
    endpoints: { type: Object, default: () => endpoints },
    // custom axios instance
    axios: { type: Function },
    // custom configuration for internal axios instance
    axiosConfig: { type: Object, default: () => {} },
    // max files count to upload at once. Unlimited by default
    maxUploadFilesCount: { type: Number, default: 99 },
    // max file size to upload. Unlimited by default
    maxUploadFileSize: { type: Number, default: 104857600 },
  },
  data() {
    return {
      drawer: null,
      loading: 0,
      path: null as any,
      activeStorage: null as any,
      uploadingFiles: false as any, // or an Array of files
      refreshPending: false,
      axiosInstance: null,

      newFolderPopper: false,
      newFolderName: "",
    };
  },
  computed: {
    storagesArray() {
      let storageCodes = this.storages.split(",");
      let result = [] as any;
      storageCodes.forEach((code) => {
        result.push(availableStorages.find((item) => item.code == code));
      });
      return result;
    },
  },
  created() {
    this.activeStorage = this.storage;
  },
  mounted() {
    if (!this.path && !(this.tree && this.$vuetify.breakpoint.smAndUp)) {
      this.pathChanged("/");
    }
  },
  methods: {
    loadingChanged(loading: any) {
      if (loading) {
        this.loading++;
      } else if (this.loading > 0) {
        this.loading--;
      }
    },
    storageChanged(storage: any) {
      this.activeStorage = storage;
    },
    addUploadingFiles(files: any) {
      files = Array.from(files);
      if (this.maxUploadFileSize) {
        files = files.filter(
          (file: any) => file.size <= this.maxUploadFileSize
        );
      }
      if (this.uploadingFiles === false) {
        this.uploadingFiles = [];
      }

      if (
        this.maxUploadFilesCount &&
        this.uploadingFiles.length + files.length > this.maxUploadFilesCount
      ) {
        files = files.slice(
          0,
          this.maxUploadFilesCount - this.uploadingFiles.length
        );
      }
      this.uploadingFiles.push(...files);
    },
    removeUploadingFile(index: any) {
      this.uploadingFiles.splice(index, 1);
    },
    uploaded() {
      this.uploadingFiles = false;
      this.refreshPending = true;
    },
    pathChanged(path: any) {
      this.path = path;
      this.$emit("change", path);
      // console.log(1, path);
    },
    async addFiles(event: any) {
      this.$emit("add-files", event.target.files);
      this.addUploadingFiles(event.target.files);
      (this.$refs.inputUpload as any).value = "";
    },
    mkdir() {
      this.$emit("loading", true);
      MediaApi.createMyFolder({
        name: this.newFolderName,
        parentId: this.path,
        isPublic: true,
      } as MediaFolderDTO)
        .then((res) => {
          this.$emit("folder-created", this.newFolderName);
          this.newFolderPopper = false;
          this.newFolderName = "";
          this.refreshPending = true;
          this.$emit("loading", false);
        })
        .catch((res) => {
          this.$emit("loading", false);
        });
    },
  },
});
</script>
<style>
#inspire {
  font-family: Montserrat, Helvetica, Arial, sans-serif;
}
.mfm-header-bar {
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.2) !important;
}
</style>