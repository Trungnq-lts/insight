<template>
  <div class="page-header">
    <div class="page-header__breadcrumbs">
      <v-breadcrumbs class="px-3 py-0 item-bread" :items="breadcrumbs">
        <template v-slot:divider>
          <v-icon>mdi-chevron-right</v-icon>
        </template>
        <template v-slot:item="{ item }">
          <v-breadcrumbs-item :href="item.href" :disabled="item.disabled">{{
            item.text
          }}</v-breadcrumbs-item>
        </template>
      </v-breadcrumbs>
    </div>
    <div class="mb-3 px-3 page-header__title">
      {{ title }}
    </div>
  </div>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().home
    };
  },
  props: {
    breadcrumbs: {
      type: Array,
      default: () => [
        {
          text: "Home",
          disabled: false,
          href: "#/",
          exact: true,
        },
      ],
    },
    title: {
      type: String,
      default: "Page Title",
    },
  },
});
</script>
<style>
.item-bread .v-breadcrumbs__item {
  color: #738f93;
  font-size: 14px;
}
</style>