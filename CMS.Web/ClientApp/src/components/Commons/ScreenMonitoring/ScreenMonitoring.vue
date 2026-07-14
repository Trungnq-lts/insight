<template>
  <div></div>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
const signalhub = require("signalhub");
const Peer = require("simple-peer");

export default Vue.extend({
  name: "ScreenMonitoring",
  components: {},
  props: {},
  data() {
    return {
      hub: {} as any,
    };
  },
  watch: {},
  beforeCreate() {},
  created() {
    this.hub = signalhub("RTChub", ["https://localhost:44331/"]);
    const identifier = this.randomId()
    this.joinHub('roomId', identifier, true, (err: any) => {
      if (err) 
        return console.error('Couldn\'t join channel:', err);
    })
  },
  methods: {
    randomId(length = 6) {
      return Math.round(Math.random() * 36 ** length).toString(36)
    },
    async startScreenshare() {
      try {
        const stream = await (navigator.mediaDevices as any).getDisplayMedia({
          video: true,
          audio: true,
        });
        if (!stream)
          throw new Error("Failed to get stream. is SSL configured?");

        stream.getVideoTracks()[0].onended = () => {
          console.log("stream ended");
        };
        this.hub.peer.addStream(stream);
      } catch (err) {
        console.error(err);
      }
    },
    async initializePeer(initiator = false) {
      const peer = new Peer({ initiator });
      peer.on("signal", (data: any) => {
        this.hub.broadcast(this.hub.roomId, {
          from: this.hub.identifier,
          action: "signal",
          signalData: data,
        });
      });
      peer.on("connect", () => {
        console.log("Peer is connected");
      });
      peer.on("data", (data: any) => {
        console.log("data" + data);
      });
      peer.on("close", () => {
        console.log("Peer is closed");
      });
      peer.on("error", (err: any) => {
        console.log("Peer error", err);
      });
      peer.on("stream", (stream: any) => {
        console.log("stream started");
      });
      return peer;
    },
    joinHub(roomId: any, id: any, initiator = false, cb: any) {
      this.hub.roomId = roomId;
      this.hub.identifier = id;
      this.hub.initiator = initiator;
      this.hub.subscribe(roomId).on("data", async (data: any) => {
        const fromSelf = data.from === id;
        switch (data.action) {
          case "joined": {
            console.log(data.from + "joined");
            if (!this.hub.initiator) break;
            this.hub.peer = this.hub.peer || (await this.initializePeer());
            this.hub.broadcast(roomId, {
              from: id,
              action: "readyStatus",
            });
            break;
          }
          case "signal":
            if (fromSelf) break;
            console.log("Got signalling data, sending to peer");
            this.hub.peer.signal(data.signalData);
            break;
          case "readyStatus":
            if (fromSelf) break;
            console.log(data.from + "readyStatus");
            this.hub.peer = await this.initializePeer(true);
            console.log("got readyStatus, peer is ready to connect");
            break;
          default:
            throw new Error("Hub method not implemented!" + data.action);
        }
      });
      this.hub.broadcast(
        roomId,
        {
          from: id,
          action: "joined",
        },
        (err: any) => {
          return cb(err);
        }
      );
    },
  },
});
</script>