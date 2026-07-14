<template>
  <v-dialog
    v-model="dialog"
    max-width="600"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhat : language.themMoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-5 py-1">
        <v-row class="wrapper-filters">
          <v-col cols="12" class="pb-0">
            <span class="q-input-label">{{ language.tenVideo }}</span>
            <v-text-field
              v-model="videoBaiGiang.tenVideo"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.tenVideo, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenVideo"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.thoiLuong }}</span>
            <v-text-field
              v-model.number="videoBaiGiang.thoiLuong"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.thoiLuong2, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.thoiLuong2"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.noiLuuTru }}</span>
            <v-autocomplete
              :items="hosts"
              item-text="name"
              item-value="id"
              v-model="videoBaiGiang.defaultHostId"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.noiLuuTru, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.noiLuuTru"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" class="py-0 d-flex align-center">
            <span class="q-input-label">{{ language.danhSach }}</span>
            <v-spacer></v-spacer>
            <v-btn
              depressed
              dark
              class="bg-gradient--lightblue"
              @click="showModalThemSuaLinkVideo(false, {})"
              >{{ language.themMoi }}
            </v-btn>
          </v-col>
          <v-col cols="12">
            <v-data-table
              :items="danhSachLinkVideo"
              :headers="tableHeader"
              :items-per-page="-1"
            >
              <template v-slot:item.thaoTac="{ item }">
                <v-btn
                  text
                  color="primary"
                  icon
                  small
                  @click="showModalThemSuaLinkVideo(true, item)"
                  class="ma-0"
                >
                  <v-icon small>edit</v-icon>
                </v-btn>
                <v-btn
                  text
                  color="red"
                  icon
                  small
                  class="ma-0"
                  @click="confirmDelete(item)"
                >
                  <v-icon small>delete</v-icon>
                </v-btn>
              </template>
              <template v-slot:item.hostId="{ item }">
                <span v-if="item.hostId === 1">Plex</span>
                <span v-else-if="item.hostId === 2">Google Drive</span>
              </template>
            </v-data-table>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-3">
        <v-btn
          class="bg-gradient--lightblue"
          depressed
          dark
          block
          @click.native="save"
          :loading="loading"
          >{{ isUpdate ? language.capNhat : language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
    <modal-them-sua-link-video
      ref="modalThemSuaLinkVideo"
      @added="onLinkVideoAdded"
      @updated="onLinkVideoUpdated"
    ></modal-them-sua-link-video
    ><v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteLinkVideo"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { UserDTO } from "../../models/UserDTO";
import UserApi from "../../apiResources/UserApi";
import VideoBaiGiangApi from "../../apiResources/VideoBaiGiangApi";
import { VideoBaiGiangDTO } from "../../models/VideoBaiGiangDTO";
import { LinkVideoBaiGiangDTO } from "../../models/LinkVideoBaiGiangDTO";
import ModalThemSuaLinkVideo from "./ModalThemSuaLinkVideo.vue";
export default Vue.extend({
  components: {
    ModalThemSuaLinkVideo,
  },
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaVideo,
      isUpdate: false,
      dialog: false,
      loading: false,
      hosts: [
        {
          id: 1,
          name: "Plex",
        },
        {
          id: 2,
          name: "Google Drive",
        },
        {
          id: 3,
          name: "One Drive",
        },
        {
          id: 4,
          name: "Youtube",
        },
        {
          id: 5,
          name: "Hippo Video",
        },
      ],
      dialogConfirmDelete: false,
      tableHeader: [
        {
          text:  this.$store.state.language().component.modalThemSuaVideo.thaoTac,
          value: "thaoTac",
          align: "center",
          sortable: false,
        },
        { text: "Key", value: "key", align: "center", sortable: false },
        {
          text:  this.$store.state.language().component.modalThemSuaVideo.noiLuuTru2,
          value: "hostId",
          align: "center",
          sortable: false,
        },
      ],
      danhSachLinkVideo: [] as LinkVideoBaiGiangDTO[],
      linkVideoSelected: {} as LinkVideoBaiGiangDTO,
      videoBaiGiang: {} as VideoBaiGiangDTO,
    };
  },
  methods: {
    show(isUpdate: boolean, videoBaiGiang: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.videoBaiGiang = Object.assign({}, videoBaiGiang);
      this.danhSachLinkVideo = this.videoBaiGiang.linkVideoBaiGiang;
      this.isUpdate = isUpdate;
      if (this.isUpdate !== true) {
        this.videoBaiGiang = {} as any;
      }
    },
    hide() {
      this.dialog = false;
    },
    showModalThemSuaLinkVideo(isUpdate: boolean, item: any) {
      let index = -1;
      if (!isUpdate && this.danhSachLinkVideo)
        index = this.danhSachLinkVideo.indexOf(item);
      (this.$refs.modalThemSuaLinkVideo as any).show(isUpdate, item, index);
    },
    onLinkVideoAdded(item: any) {
      if (!this.danhSachLinkVideo) this.danhSachLinkVideo = [item];
      else this.danhSachLinkVideo.push(item);
    },
    onLinkVideoUpdated(item: any, index: number) {
      Vue.set(this.danhSachLinkVideo, index, item);
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.videoBaiGiang.linkVideoBaiGiang = this.danhSachLinkVideo;
          if (this.isUpdate) {
            this.loading = true;
            VideoBaiGiangApi.updateVideoBaiGiang(
              this.videoBaiGiang.id,
              this.videoBaiGiang
            )
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai1);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai2);
              });
          } else {
            this.loading = true;
            VideoBaiGiangApi.createVideoBaiGiang(this.videoBaiGiang)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai3);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(res.response.data.Errors.join(", "));
              });
          }
        }
      });
    },
    confirmDelete(linkVideoSelected: any): void {
      this.dialogConfirmDelete = true;
      this.linkVideoSelected = linkVideoSelected;
    },
    deleteLinkVideo(): void {
      let index = this.danhSachLinkVideo.indexOf(this.linkVideoSelected);
      this.danhSachLinkVideo.splice(index, 1);
      this.dialogConfirmDelete = false;
    },
  },
});
</script>
