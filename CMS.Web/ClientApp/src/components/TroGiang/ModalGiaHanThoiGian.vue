<template>
  <v-dialog
    v-model="dialog"
    max-width="350"
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title
        :title="language.giaHanThoiGian"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-4 py-1">
        <v-row>
          <v-col cols="12" class="pb-0">
            <span class="q-input-label"
              >{{ language.thoiGianBatDau }}
              {{
                tienDoHoc && tienDoHoc.thoiGianBatDau
                  ? formatDate(tienDoHoc.thoiGianBatDau)
                  : ""
              }}</span
            >
          </v-col>
          <v-col cols="12" class="pb-0">
            <span class="q-input-label"
              >{{ language.thoiGianCu }}
              {{
                tienDoHoc && tienDoHoc.thoiGianGioiHan
                  ? formatDate(tienDoHoc.thoiGianGioiHan)
                  : ""
              }}</span
            >
          </v-col>
          <v-col cols="12" class="pb-0">
            <span class="q-input-label"
              >{{ language.soLanDaGiaHan }}
              {{
                tienDoHoc && tienDoHoc.soLanDaGiaHan
                  ? tienDoHoc.soLanDaGiaHan
                  : 0
              }}</span
            >
          </v-col>
          <v-col cols="12" class="pb-0" v-if="newLimit">
            <span class="q-input-label"
              >{{ language.thoiGianMoi
              }}{{ newLimit ? formatDate(newLimit) : "" }}</span
            >
          </v-col>
          <v-col cols="12" class="mt-0 pb-0">
            <span class="q-input-label">{{ language.giaHanThem }}</span>
            <v-text-field
              v-model.number="soNgay"
              :error-messages="errors.collect(language.soNgay, 'frmGiaHan')"
              v-validate="'required|min_value:1'"
              data-vv-scope="frmGiaHan"
              :data-vv-name="language.soNgay"
              solo
              flat
              type="number"
              @input="onChangedTGGioiHan()"
              :readonly="!(tienDoHoc && tienDoHoc.thoiGianBatDau)"
              class="mt-0"
            ></v-text-field>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="pa-4 pt-0">
        <v-btn
          :loading="loading"
          :disabled="!tienDoHoc.thoiGianBatDau"
          block
          elevation="0"
          class="bg-gradient--lightblue white--text"
          @click.native="save"
          >{{ language.giaHan }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import TienDoHocApi from "@/apiResources/TienDoHocApi";
import { TienDoHocDTO } from "@/models/TienDoHocDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.giaHanThoiGian,
      soNgay: undefined as any,
      newLimit: undefined as any,
      dialog: false,
      loading: false,
      tienDoHocId: 0 as number,
      tienDoHoc: {} as TienDoHocDTO,
    };
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(tienDoHocId: number) {
      this.$validator.errors.clear();
      this.soNgay = undefined as any;
      this.newLimit = undefined as any;
      this.dialog = true;
      this.tienDoHocId = tienDoHocId;
      this.getTienDoHocById(tienDoHocId);
    },
    getTienDoHocById(id: number) {
      this.loading = true;
      TienDoHocApi.getTienDoHocById(id)
        .then((res) => {
          this.tienDoHoc = res;
          this.loading = false;
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai1);
        });
    },
    formatDate(date: Date) {
      return this.$moment(date).format("H:mm DD [thg] MM, YYYY");
    },
    onChangedTGGioiHan() {
      this.newLimit = this.$moment(this.tienDoHoc.thoiGianGioiHan).add(
        this.soNgay,
        "days"
      );
    },
    save(): void {
      this.$validator.validateAll("frmGiaHan").then((res) => {
        if (res) {
          this.loading = true;
          this.tienDoHoc.thoiGianGioiHan = this.newLimit;
          TienDoHocApi.updateTienDoHoc(this.tienDoHoc.id, this.tienDoHoc)
            .then((res) => {
              this.$emit("updated");
              this.loading = false;
              this.dialog = false;
              this.$snotify.success(this.language.thatBai2);
            })
            .catch((res) => {
              this.loading = false;
              this.dialog = false;
              this.$snotify.error(this.language.thatBai3);
            });
        }
      });
    },
  },
});
</script>
