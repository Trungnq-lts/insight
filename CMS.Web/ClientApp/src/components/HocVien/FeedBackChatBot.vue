<template>
  <v-dialog
    v-model="dialog"
    max-width="390"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <v-card-text class="px-5 py-1">
        <span class="q-input-label">{{ language.moTa }}</span>
        <v-text-field
          v-model="moTa"
          class="mt-0"
          solo
          flat
          dense
          :error-messages="errors.collect(language.moTa, 'frmFeedBackChatBot')"
          v-validate="'required'"
          data-vv-scope="frmFeedBackChatBot"
          :data-vv-name="language.moTa"
        ></v-text-field>
        <v-rating
          v-model="diemDanhGia"
          bg-color="orange-lighten-1"
          color="blue"
        ></v-rating>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-0">
        <v-row>
          <v-col>
            <v-btn
              class="bg-gradient--lightblue"
              depressed
              dark
              block
              @click.native="save"
              :loading="loading"
              >{{ language.danhGia }}</v-btn
            ></v-col
          >
          <v-col>
            <v-btn
              class="bg-gradient--lightblue"
              depressed
              dark
              block
              @click.native="
                () => {
                  dialog = false;
                }
              "
              :loading="loading"
              >{{ language.huy }}</v-btn
            ></v-col
          >
        </v-row>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import ChatBotApi from "../../apiResources/ChatBotApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      dialog: false,
      moTa: "",
      loading: false,
      cauHoi: "",
      cauTraLoi: "",
      diemDanhGia: 0,
      language: this.$store.state.language().layout.quanLy.feedBack,
    };
  },
  methods: {
    show(cauHoi: string, cauTraLoi: string) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.cauHoi = cauHoi;
      this.cauTraLoi = cauTraLoi;
    },
    hide() {
      this.dialog = false;
    },
    save() {
      this.$validator.validateAll("frmFeedBackChatBot").then(async (res) => {
        if (res) {
          this.loading = true;
          ChatBotApi.feedBackMessage(
            this.$store.state.user.Profile.UserId,
            this.cauHoi,
            this.cauTraLoi,
            this.diemDanhGia,
            this.moTa
          )
            .then((res) => {
              this.loading = false;
              this.$snotify.success(this.language.thongBaoThanhCong);
              this.hide();
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(this.language.danhGiaThatBai);
              this.hide();
            });
        }
      });
    },
  },
});
</script>
