<template>
 <v-container fluid fill-height>
  <v-layout  align-center justify-center class="login_page_wrapper">
        <v-flex xs12 sm8 md4>
            <div class="text-center">
                <img v-bind:src="'/static/img/logo.jpg'" height="150" alt="Logo">
                <div class="mt-4">
                    <v-progress-circular :size="50"
                                         color="primary"
                                         indeterminate></v-progress-circular>
                </div>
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
            this.userManager.signinRedirectCallback()
                .then((user) => {
                    this.$eventBus.$emit('logged');
                    this.$store.commit('UPDATE_USER', {
                        AccessToken: {
                            IsAuthenticated: true,
                            Token: user.access_token,
                            UserName: user.profile.name,
                            RefreshToken: null,
                            EffectiveTime: null,
                            ExpiresTime: null
                        },
                        Profile: {
                            UserId: 1,
                            Username: user.profile.name,
                            Email: null,
                            UserRole: []
                        }
                    });
                    this.$router.push({
                        name: 'dashboard'
                    });
            }).catch(function (err) {
                console.log(err);
            });
        },
        methods: {
        }
    });
</script>
