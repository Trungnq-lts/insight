<template>
    <v-container fluid fill-height>
        <v-layout align-center justify-center class="login_page_wrapper">
            <v-flex xs12 sm8 md4>
                <div class="text-center">
                    <img v-bind:src="'/static/img/logo.jpg'" height="150" alt="Logo">
                    <h2 class="mb-3 mt-2 heading">
                        NGUYEN SIEU INSIGHT
                    </h2>
                </div>
                <v-card class="elevation-12">
                    <v-card-text>
                        <p v-if="msg" class="error--text text-center">{{msg}}</p>
                        <h3 class="info--text text-center">
                            Authenticating...
                        </h3>
                        <v-btn block color="primary" :loading="loggingIn" :disabled="loggingIn" @click="login">Login</v-btn>
                    </v-card-text>
                </v-card>
            </v-flex>
        </v-layout>
    </v-container>
</template>

<script lang="ts">
    import { Vue } from 'vue-property-decorator';
    import AuthService from '@/AuthService';
    const auth = new AuthService();

    export default Vue.extend({
        components: {},
        data() {
            return {
                credentials: {
                    username: '',
                    remember: false,
                    password: ''
                },
                loggingIn: false,
                msg: '',
                currentUser: '',
                accessTokenExpired: false as any,
                isLoggedIn: false
            };
        },
        computed: {
            username(): string {
                return this.currentUser;
            }
        },
        mounted() {
            this.$store.commit('CLEAR_ALL_DATA');
            this.login();
        },
        methods: {
            login() {
                this.loggingIn = true;
                this.$eventBus.$emit('logged');
                this.$store.commit('UPDATE_USER', {
                    AccessToken: {
                        IsAuthenticated: true,
                        Token: 'abc',
                        UserName: 'Admin',
                        RefreshToken: null,
                        EffectiveTime: null,
                        ExpiresTime: null
                    },
                    Profile: {
                        UserId: 1,
                        Username: 'Admin',
                        Email: null,
                        UserRole: []
                    }
                });
                this.$router.push({
                    name: 'dashboard'
                });
                //auth.login().then(res => {
                //    // this.loggingIn = false;
                //});
            },
            logout() {
                //auth.logout();
            },
            submit() {
                this.loggingIn = true;
            }
        }
    });
</script>
