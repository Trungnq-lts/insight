<template>
  <v-dialog v-model="dialogShowAnh" max-width="1000">
    <v-card>
      <v-img contain :aspect-ratio="1920/1080" :src="HOST + '/api/fileupload/download/' + item.metaImage"></v-img>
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
      item: {} as ThongTinDTO,
      HOST: process.env.VUE_APP_ROOT_API
    };
  },
  methods: {
    show(item: any) {
      this.item = item;
      this.dialogShowAnh = true;
    }
  }
});
</script>