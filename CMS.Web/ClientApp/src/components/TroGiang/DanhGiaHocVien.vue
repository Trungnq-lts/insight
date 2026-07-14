<template>
  <v-dialog
    v-model="dialog"
    max-width="800"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card style="padding: 20px">
      <v-card-text>
        <v-autocomplete
          v-model="indexdanhGiaHocVien"
          :items="lstdanhGiaHocVien"
          item-text="date"
          item-value="index"
          solo
          flat
          dense
          :error-messages="
            errors.collect(language.tapTrung, 'frmDanhGiaHocVien')
          "
          v-validate="'required'"
          data-vv-scope="frmDanhGiaHocVien"
          :data-vv-name="language.tapTrung"
          class="mt-0"
          @change="updateDanhGiaHocVien"
        ></v-autocomplete>
        <v-row>
          <v-col>
            <span class="q-input-label">{{ language.tapTrung }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.tapTrungId"
              :items="tapTrungs"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tapTrung, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.tapTrung"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.chiuKho }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.chiuKhoId"
              :items="chiuKhos"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.chiuKho, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.chiuKho"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.damMe }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.damMeId"
              :items="damMes"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.damMe, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.damMe"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.tuHoc }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.tuHocId"
              :items="tuHocs"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tuHoc, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.tuHoc"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.gioGiac }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.gioGiacId"
              :items="gioGiacs"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.gioGiac, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.gioGiac"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.tocDo }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.tocDoId"
              :items="tocDos"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tocDo, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.tocDo"
              class="mt-0"
            ></v-autocomplete>
          </v-col>
          <v-col>
            <span class="q-input-label">{{ language.maNguon }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.maNguonId"
              :items="maNguons"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.maNguon, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.maNguon"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.tuDuy }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.tuDuyId"
              :items="tuDuys"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tuDuy, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.tuDuy"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.hopTac }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.hopTacId"
              :items="hopTacs"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.hopTac, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.hopTac"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.hopTac }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.khaNangTuongTacId"
              :items="khaNangTuongTacs"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.hopTac, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.hopTac"
              class="mt-0"
            ></v-autocomplete>
            <span class="q-input-label">{{ language.suPham }}</span>
            <v-autocomplete
              v-model="danhGiaHocVien.suPhamId"
              :items="suPhams"
              item-text="tenLoai"
              item-value="id"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.suPham, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.suPham"
              class="mt-0"
            ></v-autocomplete>
            <span v-if="!isEdu" class="q-input-label">{{
              language.nhanXetCuaTroGiang
            }}</span>
            <v-textarea
              v-if="!isEdu"
              v-model="danhGiaHocVien.nhanXetTroGiang"
              class="mt-0"
              solo
              flat
              dense
              rows="5"
              :error-messages="
                errors.collect(language.nhanXetCuaTroGiang, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.nhanXetCuaTroGiang"
            ></v-textarea>
            <span v-if="isEdu" class="q-input-label">{{
              language.nhanXetEdu
            }}</span>
            <v-textarea
              v-if="isEdu"
              v-model="danhGiaHocVien.nhanXetEdu"
              class="mt-0"
              solo
              flat
              dense
              rows="5"
              :error-messages="
                errors.collect(language.nhanXetEdu, 'frmDanhGiaHocVien')
              "
              v-validate="'required'"
              data-vv-scope="frmDanhGiaHocVien"
              :data-vv-name="language.nhanXetEdu"
            ></v-textarea>
          </v-col>
        </v-row>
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
import DanhGiaHocVienAPI from "../../apiResources/DanhGiaHocVienAPI";
import { DanhGiaHocVienDTO } from "../../models/DanhGiaHocVienDTO";
import { ThuocTinhDanhGiaDTO } from "../../models/ThuocTinhDanhGiaDTO";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.danhGiaHocVien,
      danhGiaHocVien: {} as any,
      lstdanhGiaHocVien: [] as any,
      tapTrungs: [] as ThuocTinhDanhGiaDTO[],
      chiuKhos: [] as ThuocTinhDanhGiaDTO[],
      damMes: [] as ThuocTinhDanhGiaDTO[],
      tuHocs: [] as ThuocTinhDanhGiaDTO[],
      gioGiacs: [] as ThuocTinhDanhGiaDTO[],
      tocDos: [] as ThuocTinhDanhGiaDTO[],
      maNguons: [] as ThuocTinhDanhGiaDTO[],
      tuDuys: [] as ThuocTinhDanhGiaDTO[],
      hopTacs: [] as ThuocTinhDanhGiaDTO[],
      khaNangTuongTacs: [] as ThuocTinhDanhGiaDTO[],
      suPhams: [] as ThuocTinhDanhGiaDTO[],
      indexdanhGiaHocVien: 0,
      dialog: false,
      loading: false,
      hocVienId: 0,
      isEdu: false,
    };
  },
  async created() {},
  methods: {
    async show(idHocVien: number, isEdu: boolean) {
      this.$validator.errors.clear();
      this.hocVienId = idHocVien;
      this.lstdanhGiaHocVien = (
        await DanhGiaHocVienAPI.getDanhGiaHocVienByHocVienIdForMonth(idHocVien)
      ).map((c: any, i: any) => ({
        index: i,
        date: this.formatDate(c.start) + " - " + this.formatDate(c.end),
        danhGiaHocVien: c.danhGiaHocVien,
        mm: Number.parseInt(this.formatDate(c.start).split("/")[1]),
        yyyy: Number.parseInt(this.formatDate(c.start).split("/")[2]),
      }));
      this.indexdanhGiaHocVien = this.lstdanhGiaHocVien.length - 1;
      this.tapTrungs = await DanhGiaHocVienAPI.getThuocTinhDanhGia("taptrung");
      this.chiuKhos = await DanhGiaHocVienAPI.getThuocTinhDanhGia("chiukho");
      this.damMes = await DanhGiaHocVienAPI.getThuocTinhDanhGia("damme");
      this.tuHocs = await DanhGiaHocVienAPI.getThuocTinhDanhGia("tuhoc");
      this.gioGiacs = await DanhGiaHocVienAPI.getThuocTinhDanhGia("giogiac");
      this.tocDos = await DanhGiaHocVienAPI.getThuocTinhDanhGia("tocdo");
      this.maNguons = await DanhGiaHocVienAPI.getThuocTinhDanhGia("manguon");
      this.tuDuys = await DanhGiaHocVienAPI.getThuocTinhDanhGia("tuduy");
      this.hopTacs = await DanhGiaHocVienAPI.getThuocTinhDanhGia("hoptac");
      this.khaNangTuongTacs = await DanhGiaHocVienAPI.getThuocTinhDanhGia(
        "khanangtuongtac"
      );
      this.suPhams = await DanhGiaHocVienAPI.getThuocTinhDanhGia("supham");
      this.updateDanhGiaHocVien()
      this.isEdu = isEdu;
      this.dialog = true;
    },
    formatDate(date: Date) {
      return this.$moment(date).format("DD/MM/YYYY");
    },
    updateDanhGiaHocVien() {
      console.log(this.indexdanhGiaHocVien);
      this.danhGiaHocVien =
        this.lstdanhGiaHocVien[this.indexdanhGiaHocVien].danhGiaHocVien;
    },
    hide() {
      this.dialog = false;
    },
    save() {
      this.$validator.validateAll("frmDanhGiaHocVien").then(async (res) => {
        if (res) {
          this.loading = true;
          DanhGiaHocVienAPI.giangVienDanhGiaHocVien(
            this.hocVienId,
            this.danhGiaHocVien.tapTrungId,
            this.danhGiaHocVien.maNguonId,
            this.danhGiaHocVien.chiuKhoId,
            this.danhGiaHocVien.tuDuyId,
            this.danhGiaHocVien.damMeId,
            this.danhGiaHocVien.hopTacId,
            this.danhGiaHocVien.tuHocId,
            this.danhGiaHocVien.khaNangTuongTacId,
            this.danhGiaHocVien.gioGiacId,
            this.danhGiaHocVien.suPhamId,
            this.danhGiaHocVien.tocDoId,
            this.danhGiaHocVien.nhanXetTroGiang,
            this.danhGiaHocVien.nhanXetEdu,
            this.lstdanhGiaHocVien[this.indexdanhGiaHocVien].mm,
            this.lstdanhGiaHocVien[this.indexdanhGiaHocVien].yyyy
          )
            .then((res) => {
              this.loading = false;
              this.$snotify.success(this.language.thatBai1);
              this.hide();
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(this.language.thatBai2);
              this.hide();
            });
        }
      });
    },
  },
});
</script>
