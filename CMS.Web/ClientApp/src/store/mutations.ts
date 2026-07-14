import { en } from "@/language/en";
import { vi } from "@/language/vi";

export default {
  UPDATE_APP(state: any, app: any) {
    state.app = app;
  },
  UPDATE_USER(state: any, user: any) {
    state.user = user;
  },
  GET_PROFILE_USER(state: any, user: any) {
    if (user) {
      state.user.Profile.UserId = user.id;
      state.user.Profile.Username = user.account;
      state.user.Profile.Email = user.email;
    }
  },
  UPDATE_USER_ROLES(state: any, userRoles: any) {
    state.user.Profile.UserRoles = userRoles;
  },
  UPDATE_DAYSPAN(state: any, daySpanState: any) {
    state.daySpanState = daySpanState;
  },
  CLEAR_ALL_DATA(state: any) {
    state.user = {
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
        UserRoles: [],
      },
    };
  },
  UPDATE_ACADEMICYEAR(state: any, academicYear: any) {
    state.user.Profile.AcademicYear = academicYear;
  },
  GET_USERONLINES(state: any, userOnlines: any) {
    state.userOnlines = userOnlines;
  },
  UPDATE_USERSSHARESCREEN(state: any, usersShareScreen: any) {
    state.usersShareScreen = usersShareScreen;
  },
  CHECKOUT_LANGUAGE(state: any, type: any) {
    switch (type) {
      case "vi":
        localStorage.setItem("language", "vi");
        break;
      case "en":
        localStorage.setItem("language", "en");
        break;
      case "jp":
        localStorage.setItem("language", "jp");
        break;
      case "kr":
        localStorage.setItem("language", "kr");
        break;
      default:
        localStorage.setItem("language", "vi");
    }
  },
};
