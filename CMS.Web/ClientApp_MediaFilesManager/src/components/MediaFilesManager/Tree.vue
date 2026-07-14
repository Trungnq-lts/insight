<template>
  <v-card
    flat
    tile
    width="100%"
    min-height="380"
    class="d-flex flex-column folders-tree-card pa-0"
  >
    <v-toolbar dense flat class="shrink">
      <v-text-field
        solo
        flat
        hide-details
        label="Filter"
        v-model="filter"
        prepend-inner-icon="mdi-filter-outline"
        class="ml-n3"
      ></v-text-field>
      <v-tooltip top>
        <template v-slot:activator="{ on }">
          <v-btn icon @click="init" v-on="on">
            <v-icon>mdi-collapse-all-outline</v-icon>
          </v-btn>
        </template>
        <span>Collapse All</span>
      </v-tooltip>
    </v-toolbar>
    <v-divider></v-divider>
    <div class="grow">
      <v-treeview
        :open="open"
        :active="active"
        :items="items"
        :search="filter"
        :load-children="readFolder"
        v-on:update:active="activeChanged"
        item-key="id"
        item-text="name"
        dense
        activatable
        transition
        class="folders-tree"
      >
        <template v-slot:prepend="{ open }">
          <v-icon>{{
            open ? "mdi-folder-open-outline" : "mdi-folder-outline"
          }}</v-icon>
        </template>
        <template v-slot:label="{ item }">
          {{ item.name }}
          <v-btn
            icon
            v-if="item.type === 'dir'"
            @click.stop="readFolder(item)"
            class="ml-1"
          >
            <v-icon class="pa-0 mdi-18px" color="grey lighten-1"
              >mdi-refresh</v-icon
            >
          </v-btn>
        </template>
      </v-treeview>
    </div>
  </v-card>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import MediaApi from "../../apiResources/MediaApi";
export default Vue.extend({
  props: {
    icons: Object,
    storage: String,
    path: Number,
    endpoints: Object,
    refreshPending: Boolean,
  },
  data() {
    return {
      open: [] as any[],
      active: [] as any[],
      items: [],
      filter: "",
    };
  },
  methods: {
    init() {
      this.open = [];
      this.items = [];
      // if (this.path !== null) {
      //     this.$emit("path-changed", null);
      // }
      this.readFolder({ id: null });
    },
    async readFolder(item: any) {
      if (item == null) return;
      this.$emit("loading", true);
      let response = await MediaApi.getMyFolders({
        itemsPerPage: -1,
        parentId: item.id,
      });
      // eslint-disable-next-line require-atomic-updates
      if (!this.items || this.items.length == 0) {
        let data = response.data.map((item: any) => {
          item.children = [];
          return item;
        });
        this.items = data as any;
      } else {
        item.children = response.data.map((item: any) => {
          item.children = [];
          return item;
        });
      }
      this.$emit("loading", false);
    },
    activeChanged(active: any) {
      this.active = active;
      let path = null;
      if (active.length) {
        path = active[0];
      }
      if (this.path != path) {
        this.$emit("path-changed", path);
      }
    },
    findItem(path: any) {
      let stack = [];
      stack.push(this.items[0]);
      while (stack.length > 0) {
        let node = stack.pop() as any;
        if (node.id == path) {
          return node;
        } else if (node.children && node.children.length) {
          for (let i = 0; i < node.children.length; i++) {
            stack.push(node.children[i]);
          }
        }
      }
      return null;
    },
  },
  watch: {
    storage() {
      this.init();
    },
    path() {
      this.active = [this.path];
      if (!this.open.includes(this.path)) {
        this.open.push(this.path);
      }
    },
    async refreshPending() {
      if (this.refreshPending) {
        let item = this.findItem(this.path);
        await this.readFolder(item);
        this.$emit("refreshed");
      }
    },
  },
  created() {
    this.init();
  },
});
</script>

<style lang="scss" scoped>
.folders-tree-card {
  height: 100%;
  .scroll-x {
    overflow-x: auto;
  }
  ::v-deep .folders-tree {
    width: fit-content;
    min-width: 250px;
    .v-treeview-node {
      cursor: pointer;
      &:hover {
        background-color: rgba(0, 0, 0, 0.02);
      }
    }
  }
}
</style>