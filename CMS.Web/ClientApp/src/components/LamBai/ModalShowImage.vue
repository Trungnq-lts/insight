<template>
  <v-dialog
    v-model="dialog"
    persistent
    fullscreen
    transition="dialog-bottom-transition"
  >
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
      @click="dialog = false"
    >
      <v-icon color="grey darken-1">mdi-close</v-icon>
    </v-btn>

    <v-carousel
      show-arrows-on-hover
      :value="index"
      hide-delimiters
      height="100%"
    >
      <v-carousel-item v-for="(item, i) in listItems" :key="i">
        <v-img
          v-if="item.preview"
          class="black"
          dark
          contain
          max-height="100%"
          :aspect-ratio="16 / 9"
          :src="item.preview"
        ></v-img>
        <v-img
          v-else-if="item.id"
          class="black"
          dark
          contain
          max-height="100%"
          :aspect-ratio="16 / 9"
          :src="`${apiUri}api/media/download/${item.id}/${item.name}`"
        >
        </v-img>
        <v-img
          v-else
          class="black"
          dark
          contain
          max-height="100%"
          :aspect-ratio="16 / 9"
          src="static/img/logo.png"
        >
        </v-img>
      </v-carousel-item>
    </v-carousel>
  </v-dialog>
</template>
 
<script lang="ts">
import { Vue } from "vue-property-decorator";
export default Vue.extend({
  props: {
    icons: Object,
  },
  data() {
    return {
      apiUri: process.env.VUE_APP_ROOT_API,
      dialog: false,
      index: 0,
      listItems: [] as any[],
    };
  },
  computed: {},
  methods: {
    show(listItems: any[], index: number) {
      this.listItems = listItems;
      this.index = index;
      this.dialog = true;
    },
  },
  watch: {},
});
</script>
