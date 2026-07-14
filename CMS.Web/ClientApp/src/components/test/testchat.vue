<template>
    <div>
        <Chat v-if="currentConversation"
              :participants="currentConversation.participants"
              :myself="myself"
              :messages="currentConversation.chatMessages"
              :chat-title="currentConversation.title"
              :placeholder="placeholder"
              :colors="colors"
              :border-style="borderStyle"
              :hide-close-button="hideCloseButton"
              :close-button-icon-size="closeButtonIconSize"
              :submit-icon-size="submitIconSize"
              :submit-image-icon-size="submitImageIconSize"
              :load-more-messages="toLoad.length > 0 ? loadMoreMessages : null"
              :async-mode="asyncMode"
              :scroll-bottom="scrollBottom"
              :display-header="true"
              :send-images="true"
              :profile-picture-config="profilePictureConfig"
              :timestamp-config="timestampConfig"
              @onImageClicked="onImageClicked"
              @onImageSelected="onImageSelected"
              @onMessageSubmit="onMessageSubmit"
              @onType="onType"
              @onClose="onClose"
              style="position:fixed; bottom: 10px; right: 220px; width: 250px; height: 350px" />
        <v-speed-dial v-model="fab"
                      absolute
                      fixed
                      bottom
                      direction="top"
                      right>
            <template v-slot:activator>

                <v-badge color="error"
                         :content="totalUnSeenChatMessages"
                         overlap
                         v-if="totalUnSeenChatMessages>0">
                    <v-btn v-model="fab"
                           color="blue darken-2"
                           dark
                           fab
                           @click="showChatContacts"
                           :loading="loadingHub">
                        <v-icon v-if="fab">mdi-close</v-icon>
                        <v-icon v-else>chat</v-icon>
                    </v-btn>
                </v-badge>
                <v-btn v-else v-model="fab"
                       color="blue darken-2"
                       dark
                       fab
                       @click="showChatContacts"
                       :loading="loadingHub">
                    <v-icon v-if="fab">mdi-close</v-icon>
                    <v-icon v-else>chat</v-icon>
                </v-btn>
            </template>
        </v-speed-dial>

        <v-card v-if="showChat"
                width="200"
                height="400"
                style="right:10px; position:fixed; bottom: 80px; overflow:auto"
                class="mx-auto">

            <v-list subheader dense>
                <v-subheader>{{language.troGiang}}</v-subheader>

                <v-list-item v-for="item in supporterContacts"
                             :key="item.id"
                             @click="openSupportContact(item)">
                    <v-list-item-content>
                        <v-list-item-title>
                            <v-avatar color="primary" size="30">
                                <v-img :src="HOST + '/api/fileupload/download/' + item.linkAnhCaNhan"></v-img>
                            </v-avatar>
                            <span>
                                {{item.hoTen}}
                            </span>
                        </v-list-item-title>
                    </v-list-item-content>
                </v-list-item>
            </v-list>

            <v-divider></v-divider>

            <v-list subheader class="text-center">
                <v-subheader>{{language.des}}</v-subheader>
                <v-progress-circular v-if="loadingConversationHistories" indeterminate
                                     color="primary"></v-progress-circular>
                <v-list-item v-else v-for="item in conversationHistories"
                             :key="item.id"
                             @click="openConversation(item)"
                             dense>
                    <v-list-item-content class="text-left">
                        <v-list-item-title>
                            <v-avatar color="primary" size="30">
                                <v-img :src="HOST + '/api/fileupload/download/' + item.profilePicture"></v-img>
                            </v-avatar>
                            <span>
                                {{item.name}}
                            </span>
                        </v-list-item-title>
                    </v-list-item-content>
                    <v-list-item-icon>

                        <v-badge color="error"
                                 v-if="item.totalUnSeenChatMessages>0"
                                 :content="item.totalUnSeenChatMessages"
                                 small
                                 overlap>
                            <v-icon :color="'primary'">chat_bubble</v-icon>
                        </v-badge>
                        <v-icon v-else :color="'gray'">chat_bubble</v-icon>
                    </v-list-item-icon>
                </v-list-item>
            </v-list>
            <!--<v-toolbar color="primary"
                       dense
                       dark>
                <v-toolbar-title>Trò chuyện</v-toolbar-title>

                <v-spacer></v-spacer>

                <v-btn icon>
                    <v-icon>mdi-magnify</v-icon>
                </v-btn>
            </v-toolbar>-->
        </v-card>
    </div>
</template>

<script lang="ts">
    import { Vue } from 'vue-property-decorator';
    import * as signalR from "@microsoft/signalr";
    import Chat from '@/components/Commons/Chat/Chat.vue';
    import HocVienApi from '../../apiResources/HocVienApi';

    export default Vue.extend({
        components: { Chat },
        data() {
            return {
                language: this.$store.state.language().component.testChat,
                showChat: false,
                HOST: process.env.VUE_APP_ROOT_API,
                connection: {} as any,
                supporterContacts: [],
                conversationHistories: [] as any[],
                fab: false,
                // chat
                visible: true,
                participants: [],
                myself: {
                    account: '',
                    name: '',
                    id: 0,
                    profilePicture: ''
                },
                messages: [] as any[],
                chatTitle: '',
                placeholder: '',
                colors: {
                    header: {
                        bg: '#d30303',
                        text: '#fff'
                    },
                    message: {
                        myself: {
                            bg: '#fff',
                            text: '#525252'
                        },
                        others: {
                            bg: '#fb4141',
                            text: '#fff'
                        },
                        messagesDisplay: {
                            bg: '#f7f3f3'
                        }
                    },
                    submitIcon: '#b91010',
                    submitImageIcon: '#b91010',
                },
                borderStyle: {
                    topLeft: "10px",
                    topRight: "10px",
                    bottomLeft: "10px",
                    bottomRight: "10px",
                },
                hideCloseButton: false,
                submitIconSize: 24,
                submitImageIconSize: 24,
                closeButtonIconSize: "20px",
                asyncMode: true,
                toLoad: [],
                scrollBottom: {
                    messageSent: true,
                    messageReceived: false
                },
                profilePictureConfig: {
                    others: true,
                    myself: true,
                    styles: {
                        width: '30px',
                        height: '30px',
                        borderRadius: '50%'
                    }
                },
                timestampConfig: {
                    format: 'HH:ss, DD/MM/YYYY',
                    relative: false
                },
                conversations: [] as any[],
                currentConversation: null as any,
                totalUnSeenChatMessages: 0 as number,
                loadingConversationHistories: true,
                loadingHub: true
            };
        },
        computed: {
        },
        watch: {
        },
        created() {
            this.getMyProfile();
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl(process.env.VUE_APP_ROOT_API + "/chathub")
                .build();
            this.connection.on("ReceiveMessage", (username: string, message: string) => {
                console.log(username, message);
            });

            this.connection.start()
                .catch((err: any) => console.log(err));
            this.connection.on("PushConversations", (res: any) => {
                this.loadingConversationHistories = false;
                console.log(res);
                this.conversationHistories = res.data;
            });

            this.connection.on("PushSupporterContacts", (res: any) => {
                this.loadingHub = false;
                console.log(res);
                this.supporterContacts = res.data;
            });

            this.connection.on("PushAddOrOpenConversation", (res: any) => {
                console.log(res);
                this.currentConversation = res;
                this.conversations.push(res.data);
            });

            this.connection.on("PushNewChatMessage", (res: any) => {
                console.log(res);
                if (this.currentConversation && this.currentConversation != null
                    && this.currentConversation.id == res.conversationId) {
                    this.currentConversation.chatMessages.push(res);
                    this.connection
                        .invoke("MarkSeenChatMessage", res.id)
                        .catch((err: any) => {
                            console.error(err)
                        });
                }
                else {
                    // this.totalUnSeenChatMessages += 1;
                    // for (let i = 0; i < this.conversationHistories.length; i++) {
                    //     if (this.conversationHistories[i].id == res.conversationId) {
                    //         this.conversationHistories[i].totalUnSeenChatMessages += 1;
                    //         break;
                    //     }
                    // }
                    this.openConversation({ id: res.conversationId })
                }
            });

            this.connection.on("PushTotalUnSeenChatMessages", (res: any) => {
                console.log(res);
                this.totalUnSeenChatMessages = res;
            });
        },
        mounted() {
        },
        methods: {
            getMyProfile() {
                HocVienApi.getThongTinHocVien()
                    .then(res => {
                        this.myself = {
                            account: res.account,
                            name: res.hoTen,
                            id: res.id,
                            profilePicture: res.linkAnhCaNhan
                        };
                    })
                    .catch(res => {
                        this.$snotify.error(this.language.thatBai1);
                    });
            },
            showChatContacts() {
                this.showChat = !this.showChat;
            },
            openConversation(conversation: any) {
                this.totalUnSeenChatMessages -= conversation.totalUnSeenChatMessages;
                conversation.totalUnSeenChatMessages = 0;
                this.connection
                    .invoke("AddOrOpenConversation", conversation)
                    .catch((err: any) => {
                        console.error(err)
                    });
            },
            openSupportContact(contact: any) {
                let conversation = {
                    title: contact.hoTen,
                    participants: [{
                        account: contact.account,
                        isCreator: false
                    }]
                }
                this.connection
                    .invoke("AddOrOpenConversation", conversation)
                    .catch((err: any) => {
                        console.error(err)
                    });
            },
            //chat
            // eslint-disable-next-line
            onType: function (e: any) {
                // eslint-disable-next-line
                console.log('typing');
            },
            loadMoreMessages(resolve: any) {
                setTimeout(() => {
                    resolve(this.toLoad);
                    //Make sure the loaded messages are also added to our local messages copy or they will be lost
                    this.messages.unshift(...this.toLoad);
                    this.toLoad = [];
                }, 1000);
            },
            onMessageSubmit(message: any) {
                /*
                * example simulating an upload callback.
                * It's important to notice that even when your message wasn't send
                * yet to the server you have to add the message into the array
                */
                message.loading = true;
                message.viewed = false;
                this.messages.push(message);

                /*
                * you can update message state after the server response
                */
                // timeout simulating the request
                this.connection
                    .invoke("SendMessage", this.currentConversation.id, message.content)
                    .then((res: any) => {
                        message.loading = false;
                        message.viewed = true;
                    })
                    .catch((err: any) => {
                        console.error(err)
                    });
            },
            onClose(param: any) {
                this.currentConversation = null;
            },
            onImageSelected({ file, message }: any) {
                let src = 'https://149364066.v2.pressablecdn.com/wp-content/uploads/2017/03/vue.jpg'
                this.messages.push(message);
                /**
                 * This timeout simulates a requisition that uploads the image file to the server.
                 * It's up to you implement the request and deal with the response in order to
                 * update the message status and the message URL
                 */
                setTimeout((res: any) => {
                    message.uploaded = true
                    message.src = res.src
                }, 3000, { src });
            },
            onImageClicked(message: any) {
                /**
                 * This is the callback function that is going to be executed when some image is clicked.
                 * You can add your code here to do whatever you need with the image clicked. A common situation is to display the image clicked in full screen.
                 */
                console.log('Image clicked', message.src)
            },
            sendMessage() {
            },
            //
        }
    });
</script>

<style>
</style>
