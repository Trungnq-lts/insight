<template>
  <v-dialog
    v-model="dialog"
    max-width="400"
    :fullscreen="$vuetify.breakpoint.smAndDown"
    transition="dialog-bottom-transition"
    scrollable
    persistent
  >
    <v-card>
      <v-card-title
        :class="
          $vuetify.breakpoint.smAndDown
            ? 'custom-toolbar'
            : 'custom-toolbar d-flex justify-center'
        "
      >
        <span class="mb-0" style="font-weight: bold">
          {{ isUpdate ? language.capNhat : language.themMoi }}
        </span>
        <v-btn
          fab
          height="40"
          width="40"
          depressed
          light
          color="#e4e6eb"
          absolute
          right
          @click="dialog = false"
        >
          <v-icon color="grey darken-1">mdi-close</v-icon>
        </v-btn>
      </v-card-title>
      <v-divider class="grey lighten-2"></v-divider>
      <v-card-text class="px-5 py-1">
        <v-row class="wrapper-filters">
          <v-col cols="12" class="pb-0">
            <span class="q-input-label">{{ language.noiDung }}</span>
            <v-textarea
              v-model="tinNhan.noiDung"
              class="mt-0 custom-textarea"
              solo
              flat
              dense
              rows="4"
              auto-grow
              :error-messages="errors.collect(language.noiDung, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.noiDung"
            ></v-textarea>
          </v-col>
          <v-col v-if="isUpdate" cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.thuTu }}</span>
            <v-text-field
              v-model.number="tinNhan.thuTu"
              class="mt-0"
              solo
              flat
              dense
              type="number"
              :error-messages="errors.collect(language.thuTu, 'frmAddEdit')"
              v-validate="'required|numeric|min_value:1'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.thuTu"
            ></v-text-field>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-5 pb-5 pt-1">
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
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { TinNhanDTO } from "../../models/MarketingTools/TinNhanDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.editTinNhan,
      isUpdate: false,
      dialog: false,
      loading: false,
      valid: false,
      index: -1,
      tinNhan: {} as TinNhanDTO,
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, tinNhan: TinNhanDTO, index: number) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.isUpdate = isUpdate;
      this.index = index;
      this.tinNhan = Object.assign({}, tinNhan);
    },
    save(): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.loading = true;
          if (this.isUpdate) {
            this.$emit("updated", this.tinNhan, this.index);
            this.loading = false;
            this.hide();
          } else {
            this.$emit("added", this.tinNhan);
            this.loading = false;
            this.hide();
          }
        } else {
          this.$snotify.error(this.language.thatBai1);
        }
      });
    },
  },
});
</script>
<style>
.modal-tencauhoi p {
  margin-bottom: 0;
}
</style>
