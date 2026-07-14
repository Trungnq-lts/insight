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
                            Logout...
                        </h3>
                        <v-btn block color="primary" :loading="loggingIn" :disabled="loggingIn">Login</v-btn>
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
                loggingIn: false,
                msg: ''
            };
        },
        mounted() {
            this.logout();
        },
        methods: {
            logout() {
                this.loggingIn = true;
                //auth.logout();
                this.$store.commit('CLEAR_ALL_DATA');
            },
        }
    });
</script>
