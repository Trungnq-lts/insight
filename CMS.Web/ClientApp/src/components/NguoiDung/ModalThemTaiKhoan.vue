<template>
  <v-dialog
    v-model="dialog"
    max-width="500"
    scrollable
    persistent
    :fullscreen="$vuetify.breakpoint.smAndDown"
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.capNhat : language.themMoi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="px-5 py-1">
        <v-row class="wrapper-filters">
          <v-col cols="12" class="pb-0">
            <span class="q-input-label">{{ language.tenDangNhap }}</span>
            <v-text-field
              :disabled="isUpdate"
              v-model="user.userName"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="
                errors.collect(language.tenDangNhap, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.tenDangNhap"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.matKhau }}</span>
            <v-text-field
              v-model="user.password"
              class="mt-0"
              solo
              flat
              dense
              :append-icon="showPass ? 'visibility_off' : 'visibility'"
              :type="showPass ? 'text' : 'password'"
              @click:append="showPass = !showPass"
              name="password"
              :error-messages="errors.collect(language.matKhau, 'frmAddEdit')"
              v-validate="'required|min:6'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.matKhau"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">Email</span>
            <v-text-field
              v-model="user.email"
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect('Email', 'frmAddEdit')"
              v-validate="'required|email'"
              data-vv-scope="frmAddEdit"
              data-vv-name="Email"
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.soDienThoai }}</span>
            <v-text-field
              v-model="user.phoneNumber"
              class="mt-0"
              solo
              flat
              dense
            ></v-text-field>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <span class="q-input-label">{{ language.quyen }}</span>
            <v-autocomplete
              :items="roles"
              item-text="name"
              item-value="id"
              v-model="user.roles"
              multiple
              class="mt-0"
              solo
              flat
              dense
              :error-messages="errors.collect(language.quyen, 'frmAddEdit')"
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.quyen"
            ></v-autocomplete>
          </v-col>
          <v-col cols="12" class="py-0 mt-n1">
            <v-checkbox
              class="mt-0"
              v-model="locked"
              hide-details
              :label="language.khoaTaiKhoan"
            ></v-checkbox>
          </v-col>
          <v-col cols="12" v-if="locked" class="pb-0">
            <span class="q-input-label">{{ language.thoiGianKhoaDen }}</span>
            <v-datetimepicker
              solo
              flat
              dense
              v-model="user.lockoutEnd"
              :error-messages="
                errors.collect(language.thoiGianKhoaDen, 'frmAddEdit')
              "
              v-validate="'required'"
              data-vv-scope="frmAddEdit"
              :data-vv-name="language.thoiGianKhoaDen"
              class="datepicker-input"
            ></v-datetimepicker>
          </v-col>
        </v-row>
      </v-card-text>
      <v-card-actions class="px-4 pb-4 pt-3">
        <v-btn
          class="bg-gradient--lightblue"
          depressed
          dark
          block
          @click.native="save"
          :loading="loading"
          >{{ isUpdate ? language.capNhat : language.themMoi }}</v-btn
        >
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { UserDTO } from "../../models/UserDTO";
import UserApi from "../../apiResources/UserApi";
export default Vue.extend({
  components: {},
  data() {
    return {
      language: this.$store.state.language().component.themTaiKhoan,
      roles: [
        {
          id: "Admin",
          name: "Admin",
        },
        {
          id: "TroGiang",
          name: this.$store.state.language().component.themTaiKhoan.troGiang,
        },
        {
          id: "HocVien",
          name: this.$store.state.language().component.themTaiKhoan.hocVien,
        },
        {
          id: "Marketing",
          name: this.$store.state.language().component.themTaiKhoan.marketing,
        },
      ],
      isUpdate: false,
      dialog: false,
      showPass: false,
      user: {} as UserDTO,
      loading: false,
      locked: false,
    };
  },
  methods: {
    show(isUpdate: boolean, user: any) {
      this.$validator.errors.clear();
      this.dialog = true;
      this.user = Object.assign({}, user);
      this.isUpdate = isUpdate;
      if (!this.isUpdate) {
        this.user = {} as any;
      } else {
        if (
          user.lockoutEnd &&
          this.$moment(user.lockoutEnd) >= this.$moment()
        ) {
          this.locked = true;
        }
      }
    },
    hide() {
      this.dialog = false;
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            if (!this.locked) this.user.lockoutEnd = null as any;
            UserApi.updateUser(this.user)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai1);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai2);
              });
          } else {
            this.loading = true;
            UserApi.createUser(this.user)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai3);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(res.response.data.Errors.join(", "));
              });
          }
        }
      });
    },
  },
});
</script>
