<template>
  <v-dialog
    v-model="dialog"
    max-width="450"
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
            <span class="q-input-label">Key</span>
            <v-text-field
              v-model="item.key"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect('Key', 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              data-vv-name="Key"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.noiLuuTru }}</span>
            <v-autocomplete
              :items="hosts"
              item-text="name"
              item-value="id"
              v-model="item.hostId"
              clearable
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.noiLuuTru, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.noiLuuTru"
            >
            </v-autocomplete>
          </v-col>
          <v-col md="12" class="py-0 mt-n1" v-if="item.hostId === 1">
            <span class="q-input-label">Server name</span>
            <v-text-field
              v-model="item.server"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect('Server name', 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              data-vv-name="Server name"
            ></v-text-field>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-0">
        <v-btn
          class="bg-gradient--lightblue"
          depressed
          dark
          block
          @click.native="save"
          :loading="loading"
          >{{ isUpdate ? language.capNhat2 : language.themMoi2}}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { LinkVideoBaiGiangDTO } from "../../models/LinkVideoBaiGiangDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.modalThemSuaLink,
      dialog: false,
      loading: false,
      isUpdate: false,
      index: -1,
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
      item: {} as LinkVideoBaiGiangDTO,
    };
  },
  mounted() {},
  methods: {
    show(isUpdate: boolean, item: any, index: number) {
      this.dialog = true;
      this.$validator.errors.clear();
      this.isUpdate = isUpdate;
      this.item = Object.assign({}, item);
      this.index = index;
    },
    hide() {
      this.dialog = false;
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            this.$emit("updated", this.item);
            this.loading = false;
            this.hide();
          } else {
            this.loading = true;
            this.$emit("added", this.item);
            this.loading = false;
            this.hide();
          }
        }
      });
    },
  },
});
</script>
