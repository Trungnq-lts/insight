<template>
  <v-dialog v-model="dialogShowAnh" scrollable fullscreen>
    <v-btn
      fab
      height="40"
      width="40"
      depressed
      light
      fixed
      right
      top
      color="#e4e6eb"
      @click="dialogShowAnh = false"
    >
      <v-icon color="grey darken-1">mdi-close</v-icon>
    </v-btn>
    <v-card style="background-color: #050505" v-if="linkAnh">
      <v-img
        class="black"
        dark
        contain
        max-height="100%"
        :aspect-ratio="16 / 9"
        :src="HOST + '/api/fileupload/download/' + linkAnh"
      ></v-img>
    </v-card>
    <v-card v-else height="500" class="d-flex justify-center align-center">
      <span style="font-size: 30px">{{ language.chuaCo }}</span>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { ThongTinDTO } from "../../models/ThongTinDTO";

export default Vue.extend({
  components: {},
  data() {
    return {
      dialogShowAnh: false,
      linkAnh: "" as string,
      HOST: process.env.VUE_APP_ROOT_API,
      language:
        this.$store.state.language().layout.caNhan.modalShowAnhMinhHoa,
    };
  },
  methods: {
    show(linkAnhMinhHoa: string) {
      this.linkAnh = linkAnhMinhHoa;
      this.dialogShowAnh = true;
    },
  },
});
</script>
