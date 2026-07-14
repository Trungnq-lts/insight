<template>
  <v-tooltip top>
    <template v-slot:activator="{ on, attrs }">
      <v-text-field
        v-bind="attrs"
        v-on="on"
        hide-details
        solo
        flat
        dense
        :placeholder="language.timKiem"
        prepend-inner-icon="search"
        v-model="keywords"
        @keyup.enter="searching"
        clearable
        class="mt-0"
      ></v-text-field>
    </template>
    <span>{{ language.nhanEnter }}</span>
  </v-tooltip>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
export default Vue.extend({
  components: {},
  props: {
    filters: {
      type: Object,
      default: {} as any,
      required: true,
    },
    // divider: {
    //   type: Boolean,
    //   default: true,
    // },
  },
  data() {
    return {
      keywords: null as any,
      language: this.$store.state.language().component.searchBar,
    };
  },
  watch: {
    keywords(newVal) {
      console.log(
        "🚀 ~ file: SearchBar.vue ~ line 43 ~ keywords ~ newVal",
        newVal
      );
      this.filters.page = 1;
      if (newVal === null || newVal === undefined || newVal === "") {
        this.keywords = null;
        this.searching();
      }
    },
  },
  methods: {
    searching() {
      console.log(
        "🚀 ~ file: SearchBar.vue ~ line 57 ~ searching ~ keywords",
        this.keywords
      );
      this.$emit("search", this.filters, this.keywords);
    },
  },
});
</script>
<style></style>
