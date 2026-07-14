import { en } from "@/language/en";
import { jp } from "@/language/jp";
import { kr } from "@/language/kr";
import { vi } from "@/language/vi";

export const STORAGE_KEY = "jdow344dsmbd$e&5";
let Cookies = require("js-cookie");

let syncedData = {
  app: {
    clipped: false,
    drawer: true,
    chatDrawer: false,
    fixed: true,
    miniVariant: false,
    right: false,
    rightDrawer: false,
    title: "Title",
    sharingScreen: false,
  },
  dayspanState: {},
  user: {
    AccessToken: {
      IsAuthenticated: false,
      Token: null,
      UserName: null,
      RefreshToken: null,
      EffectiveTime: null,
      ExpiresTime: null,
    },
    Profile: {
      UserId: null,
      Username: null,
      Email: null,
      UserRoles: [] as string[],
    },
  },
  userOnlines: [],
  usersShareScreen: [],
  language: () => {
    const lang = localStorage.getItem("language");
    if (!lang) {
      localStorage.setItem("language", "vi");
    }
    switch (lang) {
      case "vi":
        return vi;
      case "en":
        return en;
      case "jp":
        return jp;
      case "kr":
        return kr;
      default:
    }
  },
};

// let notSyncedData = {};

// // Sync with local storage.
// if (Cookies.get(STORAGE_KEY)) {
//   let data = Cookies.get(STORAGE_KEY);
//   if (data) notSyncedData = JSON.parse(data);
// }
// Merge data and export it.
// export const state = Object.assign(syncedData, notSyncedData);
export const state = syncedData;
