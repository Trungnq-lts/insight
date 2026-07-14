<template>
  <v-overlay>
    <v-card flat light class="mx-auto" :loading="loading">
      <v-card-text class="py-3 text-center">
        <div>
          <!--<span class="grey--text">Upload to:</span>
                    <v-chip color="info" class="mx-1">{{ storage }}</v-chip>
                    <v-chip>{{ path }}</v-chip>-->
        </div>
        <div v-if="maxUploadFilesCount">
          <span style="color: #868686"
            >Max files count: {{ maxUploadFilesCount }}</span
          >
        </div>
        <div v-if="maxUploadFileSize">
          <span style="color: #868686"
            >Max file size: {{ formatBytes(maxUploadFileSize) }}</span
          >
        </div>
      </v-card-text>
      <v-divider></v-divider>
      <v-card-text v-if="listItems.length" class="pa-0 files-list-wrapper">
        <v-list two-line v-if="listItems.length" nav>
          <v-list-item
            v-for="(file, index) in listItems"
            :key="index"
            link
            class="mb-0"
          >
            <v-list-item-avatar>
              <v-img v-if="file.preview" :src="file.preview"></v-img>
              <v-icon
                v-else
                v-text="icons[file.extension] || 'mdi-file'"
                class="mdi-36px"
                color="grey"
              ></v-icon>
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
              <v-btn icon @click="remove(index)">
                <v-icon color="grey">mdi-close</v-icon>
              </v-btn>
            </v-list-item-action>
          </v-list-item>
        </v-list>
      </v-card-text>
      <v-card-text v-else class="py-6 text-center">
        <v-btn depressed large @click="$refs.inputUpload.click()">
          <v-icon color="grey" left>mdi-plus-circle</v-icon>Add files
        </v-btn>
      </v-card-text>
      <v-divider></v-divider>
      <v-card-actions>
        <v-spacer></v-spacer>
        <v-btn text @click="cancel" class="mx-1">Cancel</v-btn>
        <v-btn
          depressed
          color="warning"
          @click="clear"
          class="mx-1"
          :disabled="!files"
        >
          <v-icon>mdi-close</v-icon>Clear
        </v-btn>
        <v-btn
          :disabled="
            maxUploadFilesCount > 0 && listItems.length >= maxUploadFilesCount
          "
          depressed
          color="info"
          @click="$refs.inputUpload.click()"
          class="mx-1"
        >
          <v-icon left>mdi-plus-circle</v-icon>Add Files
          <input
            v-show="false"
            ref="inputUpload"
            type="file"
            multiple
            @change="add"
          />
        </v-btn>
        <v-btn
          depressed
          color="success"
          @click="upload"
          class="ml-1"
          :disabled="!files"
        >
          Upload
          <v-icon right>mdi-upload-outline</v-icon>
        </v-btn>
      </v-card-actions>
      <v-overlay
        :value="uploading"
        :absolute="true"
        color="white"
        opacity="0.9"
      >
        <v-progress-linear
          v-model="progress"
          height="25"
          striped
          rounded
          reactive
        >
          <strong>{{ Math.ceil(progress) }}%</strong>
        </v-progress-linear>
      </v-overlay>
    </v-card>
  </v-overlay>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { formatBytes } from "./util";
import MediaApi from "../../apiResources/MediaApi";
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
      loading: false,
      uploading: false,
      progress: 0,
      listItems: [] as any[],
    };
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
      let formData = new FormData();
      // files
      for (let file of this.files) {
        formData.append("files", file as any, (file as any).name);
      }
      let url = this.endpoint.url
        .replace(new RegExp("{storage}", "g"), this.storage)
        .replace(new RegExp("{path}", "g"), this.path);
      let config = {
        url,
        method: this.endpoint.method || "post",
        data: formData,
        onUploadProgress: (progressEvent: any) => {
          this.progress = (progressEvent.loaded / progressEvent.total) * 100;
        },
      };
      this.uploading = true;
      MediaApi.uploadFile(this.path, formData, (progressEvent: any) => {
        // console.log(progressEvent);
        this.progress = (progressEvent.loaded / progressEvent.total) * 100;
      })
        .then((res) => {
          // console.log(res);
          this.uploading = false;
          this.$emit("uploaded");
        })
        .catch((res) => {
          this.uploading = false;
        });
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

<style lang="scss" scoped>
::v-deep .v-overlay__content {
  width: 90%;
  max-width: 500px;
  .files-list-wrapper {
    max-height: 250px;
    overflow-y: auto;
  }
}
</style>