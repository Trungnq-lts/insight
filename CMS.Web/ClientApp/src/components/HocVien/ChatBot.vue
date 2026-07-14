<template>
  <div>
    <template v-if="!landing">
      <v-icon
        style="
          margin-left: 5px;
          width: 40px;
          height: 40px;
          background-color: #34b9e5;
          border-radius: 50%;
          position: fixed;
          bottom: 50px;
          right: 20px;
          z-index: 10000;
        "
        @click="scrollToBottom"
        v-if="!isBottomScroll"
        >mdi-arrow-down-bold</v-icon
      >
      <v-row>
        <v-col :cols="$route.params.baiTapId ? 9 : 12">
          <div style="margin-top: 10px; height: calc(100vh - 160px)">
            <div
              class="chat-box"
              ref="scrollContainer"
              @scroll="checkIfScrolledToBottom"
            >
              <div
                v-for="(message, index) in messages"
                :key="message.id"
                :class="{
                  'user-message-container': !message.machine,
                  'chatbot-message-container': message.machine,
                }"
              >
                <v-avatar
                  size="30"
                  style="margin-right: 5px"
                  v-if="message.machine"
                  ><img src="../../assets/Ency-avatar.png"
                /></v-avatar>
                <div
                  class="message-row"
                  :class="{
                    'user-message': !message.machine,
                    'chatbot-message': message.machine,
                  }"
                >
                  <div
                    :class="{
                      'message-card': true,
                      'message-card-complete':
                        !message.machine || !message.failedResponding,
                      'message-card-failed':
                        message.machine && message.failedResponding,
                    }"
                  >
                    <a class="index-row" href="#">
                      <div
                        v-html="message.content"
                        style="
                          white-space: pre-wrap;
                          padding: 20px;
                          border-radius: 20px;
                          font-weight: 600;
                        "
                      ></div>
                    </a>
                  </div>

                  <v-icon
                    style="
                      width: 30px;
                      height: 30px;
                      border-radius: 50%;
                      margin: auto;
                      margin-left: 10px;
                    "
                    @click="showFeedBackChatBot(message.id)"
                    v-if="message.machine && !message.failedResponding"
                    >mdi-dots-horizontal</v-icon
                  >
                  <v-icon
                    style="
                      width: 30px;
                      height: 30px;
                      border-radius: 50%;
                      margin: auto;
                      margin-left: 10px;
                    "
                    v-if="message.machine && message.failedResponding"
                    >mdi-alert</v-icon
                  >
                </div>
                <v-avatar
                  size="30"
                  style="margin-left: 5px"
                  v-if="!message.machine"
                  ><img :src="avatarHocVien"
                /></v-avatar>
              </div>
            </div>
            <div
              style="
                height: 24px;
                display: flex;
                justify-content: space-between;
                margin-top: 10px;
              "
            >
              <div>
                <span v-if="loading" style="font-size: 12px; margin-left: 12px">
                  Vui lòng đợi
                </span>
                <img
                  v-if="loading"
                  src="../../assets/typing.gif"
                  alt="loading"
                  style="height: 18px; width: 40px; margin-left: 4px"
                />
              </div>
              <div>
                <v-btn
                  v-if="$route.params.baiTapId"
                  outlined
                  style="margin: 0 10px"
                  @click="sendMessageFix('baitaptuongtu')"
                  >Bài tập tương tự</v-btn
                >
                <v-btn
                  v-if="$route.params.baiTapId"
                  outlined
                  style="margin: 0 10px"
                  @click="sendMessageFix('kienthuclienquan')"
                  >Kiến thức liên quan</v-btn
                >
                <!-- <v-btn
                  outlined
                  style="margin: 0 10px"
                  v-if="$route.params.baiTapId"
                  @click="
                    sendMessageFix(`${thongTinBaiTap.baiLam}`, 'kiemtraloi')
                  "
                  >Kiểm tra lỗi bài làm</v-btn
                > -->
              </div>
            </div>
            <div>
              <v-text-field
                style="border-radius: 20px"
                placeholder="Send a message"
                solo
                flat
                dense
                v-model="newMessage"
                @keydown.enter="sendMessage"
                hide-details
              ></v-text-field>
            </div>
          </div>
        </v-col>
        <v-col
          :cols="$route.params.baiTapId ? 3 : 0"
          v-if="$route.params.baiTapId"
        >
          <div style="margin-top: 10px; height: calc(100vh - 110px)">
            <v-card
              style="
                height: 100%;
                background: none;
                display: grid;
                grid-template-rows: auto auto auto 1fr;
                padding: 10px;
              "
            >
              <v-card-title>{{ thongTinBaiTap.baiTap.tieuDe }}</v-card-title>
              <template>
                <div class="text-center">
                  <v-btn color="primary" @click="dialogVideoHuongDan = true">
                    {{ language.xemVideoHuongDanTitle }}
                    <v-dialog
                      v-model="dialogVideoHuongDan"
                      activator="parent"
                      width="800"
                    >
                      <v-card>
                        <v-card-text>
                          <iframe
                            allowfullscreen
                            :src="thongTinBaiTap.baiTap.linkVideoHuongDanLam"
                            style="width: 100%; height: 700px; border: none"
                          ></iframe>
                        </v-card-text>
                      </v-card>
                    </v-dialog>
                  </v-btn>
                </div>
              </template>
              <div
                v-html="thongTinBaiTap.baiTap.deBai"
                style="
                  padding: 20px;
                  overflow-y: scroll;
                  max-height: 400px;
                  margin-top: 10px;
                "
              ></div>
              <div style="padding: 20px; overflow-y: scroll; max-height: 100%">
                <code style="white-space: pre-wrap">{{
                  thongTinBaiTap.baiLam
                }}</code>
              </div>
            </v-card>
          </div>
        </v-col>
      </v-row>
    </template>
    <template v-else>
      <circle-loading></circle-loading>
    </template>
    <FeedBackChatBot ref="feedBackChatBot"></FeedBackChatBot>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ChatBotApi from "../../apiResources/ChatBotApi";
import HocVienApi from "../../apiResources/HocVienApi";
import FeedBackChatBot from "./FeedBackChatBot.vue";
export default Vue.extend({
  components: {
    FeedBackChatBot,
  },
  data() {
    return {
      messages: [] as {
        id: string;
        content: string;
        machine: boolean;
        failedResponding: boolean;
        flagged: boolean;
        conversation_id: string;
        created_at: number;
      }[],
      newMessage: "",
      targetConversationId: "",
      loading: false,
      landing: false,
      checkChatBot: false,
      isBottomScroll: true,
      thongTinBaiTap: {} as any,
      dialogVideoHuongDan: false,
      avatarHocVien: "",
      HOST: process.env.VUE_APP_ROOT_API,
      language: this.$store.state.language().layout.quanLy.chatBot,
      hocVien: {} as any,
    };
  },
  watch: {},
  async created() {
    this.landing = true;
    this.hocVien = await HocVienApi.getThongTinHocVien();
    const json = await ChatBotApi.getMessages(this.hocVien.id);
    this.messages = json;
    console.log(json);
    
    this.checkChatBot = await ChatBotApi.checkChatBot(this.hocVien.id);
    if (this.$route.params.baiTapId) {
      this.thongTinBaiTap = await ChatBotApi.getThongTinBaiTap(
        Number.parseInt(this.$route.params.baiTapId)
      );
    }

    this.avatarHocVien = this.hocVien.linkAnhCaNhan
      ? this.HOST + "/api/fileupload/download/" + this.hocVien.linkAnhCaNhan
      : "/static/img/default-avatar.png";
    this.landing = false;
    this.scrollToBottom();
  },
  mounted() {},
  computed: {},
  methods: {
    checkIfScrolledToBottom() {
      const container = this.$refs.scrollContainer as HTMLElement;
      if (
        container.scrollTop + container.clientHeight >=
        container.scrollHeight
      ) {
        this.isBottomScroll = true;
      } else {
        this.isBottomScroll = false;
      }
    },
    scrollToBottom() {
      this.$nextTick(() => {
        const scrollContainer = this.$refs.scrollContainer as HTMLElement;
        if (scrollContainer) {
          scrollContainer.scrollTop = scrollContainer.scrollHeight;
        }
      });
    },
    showFeedBackChatBot(idMgs: string) {
      const cauTraLoi = this.messages.filter((c) => c.id === idMgs)[0].content;
      var targetIndex = -1;
      for (var i = 0; i < this.messages.length; i++) {
        if (this.messages[i].id === idMgs) {
          targetIndex = i;
          break;
        }
      }
      const cauHoi = this.messages[targetIndex - 1].content;

      (this.$refs.feedBackChatBot as any).show(cauHoi, cauTraLoi);
    },
    generateGuid() {
      const s4 = () =>
        Math.floor((1 + Math.random()) * 0x10000)
          .toString(16)
          .substring(1);

      return (
        s4() +
        s4() +
        "-" +
        s4() +
        "-" +
        "4" +
        s4().substring(0, 3) +
        "-" +
        s4() +
        "-" +
        s4() +
        s4() +
        s4()
      );
    },
    async sendMessage() {
      if (this.loading || !this.checkChatBot) return;
      this.loading = true;
      const msg = this.newMessage;
      this.newMessage = "";
      if (msg.trim() === "") return;
      this.messages.push({
        id: this.generateGuid(),
        content: msg,
        machine: false,
        failedResponding: false,
        flagged: false,
        conversation_id: this.targetConversationId,
        created_at: Math.floor(new Date().getTime() / 1000),
      });
      this.scrollToBottom();
      const answer = await ChatBotApi.sendMessages(this.hocVien.id, msg);
      this.messages.push(answer);
      this.loading = false;
      this.scrollToBottom();
      this.checkChatBot = await ChatBotApi.checkChatBot(this.hocVien.id);
    },
    async sendMessageFix(type: string) {
      if (this.loading || !this.checkChatBot) return;
      this.loading = true;
      const answer = await ChatBotApi.sendMessagesFix(
        this.hocVien.id,
        this.thongTinBaiTap,
        type
      );
      this.messages.push(answer);
      this.loading = false;
      this.scrollToBottom();
      this.checkChatBot = await ChatBotApi.checkChatBot(this.hocVien.id);
    },
  },
});
</script>
<style>
.chat-box {
  height: calc(100% - 40px);
  overflow-y: scroll;
  padding: 0 20px;
}

.message-row {
  display: flex;
  justify-content: flex-start;
  margin-bottom: 10px;
  border-radius: 20px;
}

.user-message {
  justify-content: flex-end;
}

.chatbot-message {
  justify-content: flex-start;
}

.user-message-container {
  display: grid;
  grid-template-columns: 1fr auto;
}

.chatbot-message-container {
  display: grid;
  grid-template-columns: auto 1fr;
}

.message-card {
  width: 80%;
  border-radius: 15px;
}

.message-card-complete {
  background-image: linear-gradient(to right, #34b9e5, #0089dc);
}

.message-card-failed {
  background-image: linear-gradient(to right, #e53434, #dc8900);
}

.left-pane,
.right-pane {
  height: 100%;
  border: 1px solid #ccc;
}

.left-pane {
  background-color: #f0f0f0;
}

.right-pane {
  background-color: #e0e0e0;
}

.v-application p {
  margin-bottom: 0;
}

.v-application h5 {
  margin-bottom: 0;
}

a.index-row,
a.index-row:active,
a.index-row:visited {
  color: #000 !important;
  display: block;
  cursor: pointer;
  text-decoration: none;
}

a.index-row:focus,
a.index-row:hover {
  text-decoration: none;
  color: #000 !important;
}
</style>
