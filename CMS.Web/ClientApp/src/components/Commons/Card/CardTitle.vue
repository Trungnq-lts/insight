<template>
  <div>
    <v-card-title
      :class="`custom-toolbar ${
        $vuetify.breakpoint.smAndDown ? '' : 'd-flex justify-center'
      }`"
      style="padding-bottom: 10px"
    >
      <span class="font-weight-bold">
        {{ title }}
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
        @click="onCloseClick"
      >
        <v-icon color="grey darken-1">mdi-close</v-icon>
      </v-btn>
    </v-card-title>
    <v-divider v-if="divider" class="grey lighten-2"></v-divider>
  </div>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
export default Vue.extend({
  components: {},
  props: {
    title: {
      type: String,
      default: "Title",
      required: true,
    },
    divider: {
      type: Boolean,
      default: true,
    },
  },
  methods: {
    onCloseClick() {
      this.$emit("click");
    },
  },
});
</script>
<style>
</style>