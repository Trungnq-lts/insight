<template>
    <v-dialog v-model="dialog" max-width="900" scrollable persistent>
        <v-card>
            <v-card-title class="primary white--text">
                <h3>{{ language.title }}</h3>
                <v-spacer></v-spacer>
                <v-btn class="white--text ma-0" small @click.native="hide" icon dark><v-icon>close</v-icon></v-btn>
            </v-card-title>
            <v-card-text>
                <iframe allowfullscreen :src="linkVideo" style="width:100%; min-height: 500px"></iframe>
            </v-card-text>
        </v-card>
    </v-dialog>
</template>

<script lang="ts">
    import { Vue } from "vue-property-decorator";

    export default Vue.extend({
        components: {},
        data() {
            return {
                dialog: false,
                linkVideo: "" as string,
                HOST: process.env.VUE_APP_ROOT_API,
                  language: this.$store.state.language().caNhan.modalXemVideo
            };
        },
        methods: {
            show(linkVideo: string) {
                this.linkVideo = linkVideo;
                this.dialog = true;
            },
            hide() {
                this.dialog = false;
            }
        }
    });
</script>