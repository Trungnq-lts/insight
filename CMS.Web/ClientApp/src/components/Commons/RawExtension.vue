<template>
  <div class="box-content-raw" v-html="content"></div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import hljs from "highlight.js";
import "highlight.js/styles/vs2015.css";
export default Vue.extend({
  props: {
    content: {
      type: String,
      default: "",
    },
  },
  data() {
    return {};
  },
  created() {
    this.getHighlight();
  },
  methods: {
    getHighlight() {
      setTimeout(() => {
        const blockRaw = this.$el.querySelector(".box-content-raw pre code");
        if (blockRaw) {
          hljs.highlightBlock(blockRaw as any);
        }
      }, 1000);
    },
  },
});
</script>
<style>
.box-content-raw img {
  width: 100% !important;
  height: auto !important;
  object-fit: cover;
}
</style>