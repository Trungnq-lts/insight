<template>
 <v-container fluid fill-height>
  <v-layout  align-center justify-center class="login_page_wrapper">
        <v-flex xs12 sm8 md4>
            <div class="text-center">
                <img v-bind:src="'/static/img/logo.jpg'" height="150" alt="Logo">
                <h2 class="mb-3 mt-2 heading">
                    Waiting...
                </h2>
            </div>
          </v-flex>
  </v-layout>
 </v-container>
</template>

<script lang="ts">
    import { Vue } from 'vue-property-decorator';
    import { UserManager, WebStorageStateStore, User } from 'oidc-client';

    export default Vue.extend({
        components: {},
        data() {
            return {
                userManager: new UserManager({ response_mode: 'query', userStore: new WebStorageStateStore({ store: window.localStorage }), client_id: '', authority: '' })
            };
        },
        computed: {
        },
        mounted() {
            console.log('silent renew');
            this.userManager.signinSilentCallback();
        },
        methods: {
        }
    });
</script>
