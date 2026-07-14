<template>
  <v-dialog
    v-model="dialog"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
    class="rounded-lg"
    transition="dialog-bottom-transition"
    overlay-color="rgba(231,238,239,.9)"
    overlay-opacity="0.8"
    max-width="640"
  >
    <v-card light class="rounded-lg card--shadow" :loading="loading">
      <v-card-title class="custom-toolbar">
        <span class="mb-0" style="font-weight: bold">{{
          language.taiLenTep
        }}</span>
        <v-spacer></v-spacer>
        <v-menu
          rounded="lg"
          bottom
          left
          offset-y
          :close-on-content-click="false"
          transition="scale-transition"
          origin="top right"
          class="card--shadow"
        >
          <template v-slot:activator="{ on }">
            <v-icon
              :title="language.thongTin"
              v-on="on"
              size="26"
              color="grey lighten-1"
              class="mr-2"
              >mdi-information-outline</v-icon
            >
          </template>
          <v-card flat>
            <v-card-text>
              <div v-if="maxUploadFilesCount">
                <span style="color: #868686; font-size: 16px"
                  >{{ language.soTepToiDa }} {{ maxUploadFilesCount }}</span
                >
              </div>
              <div v-if="maxUploadFileSize">
                <span style="color: #868686; font-size: 16px"
                  >{{ language.dungLuongTepToiDa }}
                  {{ formatBytes(maxUploadFileSize) }}</span
                >
              </div>
            </v-card-text>
          </v-card>
        </v-menu>
        <v-btn
          fab
          height="40"
          width="40"
          depressed
          light
          color="#e4e6eb"
          @click="cancel"
        >
          <v-icon color="grey darken-1">mdi-close</v-icon>
        </v-btn>
      </v-card-title>
      <v-divider class="grey lighten-2 mx-6"></v-divider>
      <v-card-text v-if="listItems.length" class="px-4 py-0">
        <v-list two-line v-if="listItems.length" nav>
          <v-list-item
            v-for="(file, index) in listItems"
            :key="index"
            class="mb-0"
          >
            <v-list-item-avatar rounded="lg" class="my-3" size="48">
              <v-img
                v-if="file.preview"
                :src="file.preview"
                class="grey lighten-3"
              ></v-img>
              <v-img
                class="grey lighten-3"
                :src="`${apiUri}api/media/download/${file.id}/${file.name}`"
                v-else-if="
                  !file.preview &&
                  file.extension &&
                  isImage(file.extension.toLowerCase())
                "
              >
              </v-img>
              <v-img
                :src="icons[file.extension] || 'static/img/Icons/file.png'"
                v-else
                style="background: transparent"
              >
              </v-img>
            </v-list-item-avatar>
            <v-list-item-content>
              <v-list-item-title
                style="color: #292929"
                v-text="file.name"
              ></v-list-item-title>
              <v-list-item-subtitle style="color: #868686">{{
                formatBytes(file.size)
              }}</v-list-item-subtitle>
            </v-list-item-content>
            <v-list-item-action>
              <v-btn title="Xóa" icon @click="remove(index)">
                <v-icon color="grey lighten-1">delete</v-icon>
              </v-btn>
            </v-list-item-action>
          </v-list-item>
        </v-list>
      </v-card-text>
      <div
        v-else
        class="mx-6 mt-4 mb-2 d-flex align-center justify-center box-add-files"
        @click="$refs.inputUpload.click()"
      >
        <v-icon color="#cccccc" size="36" left>upload</v-icon
        >{{ language.clickDeChonTep }}
      </div>
      <v-card-actions class="pa-6 pt-3">
        <v-spacer></v-spacer>
        <v-btn
          outlined
          color="grey lighten-2"
          @click="clear"
          class="mx-1 px-5 card--shadow"
          :disabled="isDisabled"
          height="40"
          min-width="90"
        >
          <span style="color: black">{{ language.xoa }}</span>
        </v-btn>
        <v-btn
          v-if="listItems.length > 0"
          :disabled="
            maxUploadFilesCount > 0 && listItems.length >= maxUploadFilesCount
          "
          color="info"
          @click="$refs.inputUpload.click()"
          class="mx-1 px-5 card--shadow"
          height="40"
          min-width="90"
        >
          {{ language.themTep }}
        </v-btn>
        <input
          v-show="false"
          ref="inputUpload"
          type="file"
          multiple
          @change="add"
        />
        <v-btn
          color="success"
          @click="upload"
          class="ml-1 px-5 card--shadow"
          height="40"
          min-width="90"
        >
          {{ language.xong }}
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { formatBytes } from "./util";
import MediaApi from "../../apiResources/Media/MediaApi";
const imageMimeTypes = ["image/png", "image/jpeg"];
export default Vue.extend({
  props: {
    path: Number,
    storage: String,
    endpoint: Object,
    files: { type: Array, default: () => [] },
    icons: Object,
    axios: Function,
    maxUploadFilesCount: { type: Number, default: 0 },
    maxUploadFileSize: { type: Number, default: 0 },
  },
  data() {
    return {
      language: this.$store.state.language().component.upload,
      apiUri: process.env.VUE_APP_ROOT_API,
      dialog: true,
      loading: false,
      uploading: false,
      progress: 0,
      listItems: [] as any[],
    };
  },
  computed: {
    isDisabled(): any {
      return this.listItems.length === 0;
    },
  },
  methods: {
    formatBytes,
    async filesMap(files: any) {
      let promises = Array.from(files).map((file: any) => {
        let result = {
          name: file.name,
          type: file.type,
          size: file.size,
          extension: file.name.split(".").pop(),
        } as any;
        return new Promise((resolve) => {
          if (!imageMimeTypes.includes(result.type)) {
            return resolve(result);
          }
          var reader = new FileReader();
          reader.onload = function (e: any) {
            result.preview = e.target.result;
            resolve(result);
          };
          reader.readAsDataURL(file);
        });
      });
      return await Promise.all(promises);
    },
    async add(event: any) {
      let files = Array.from(event.target.files);
      this.$emit("add-files", files);
      (this.$refs.inputUpload as any).value = "";
    },
    remove(index: any) {
      this.$emit("remove-file", index);
      this.listItems.splice(index, 1);
    },
    clear() {
      this.$emit("clear-files");
      this.listItems = [];
    },
    cancel() {
      this.$emit("cancel");
    },
    upload() {
      this.$emit("uploaded", this.listItems, this.files);
    },
    isImage(extension: string) {
      return (
        extension === "png" ||
        extension === "jpg" ||
        extension === "jpeg" ||
        extension === "gif"
      );
    },
  },
  watch: {
    files: {
      deep: true,
      immediate: true,
      async handler() {
        this.loading = true;
        this.listItems = await this.filesMap(this.files);
        this.loading = false;
      },
    },
  },
});
</script>

<style lang="scss" scope>
// ::v-deep .v-overlay__content {
//   width: 90%;
//   max-width: 500px;
//   .files-list-wrapper {
//     max-height: 250px;
//     overflow-y: auto;
//   }
// }
.card--shadow {
  box-shadow: 0 6px 16px 0 rgba(0, 0, 0, 0.2) !important;
}
.box-add-files {
  border: 4px dashed #e0e2e7;
  height: 250px;
  color: #cccccc;
  font-size: 26px;
}
.box-add-files:hover {
  cursor: pointer;
}
</style>
