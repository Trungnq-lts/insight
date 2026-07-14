<template>
  <div>
    <v-dialog
      v-model="dialog"
      max-width="750"
      scrollable
      persistent
      :fullscreen="$vuetify.breakpoint.smAndDown"
      class="rounded-lg"
    >
      <v-card class="rounded-lg">
        <q-card-title
          :title="isUpdate ? language.capNhat : language.themMoi"
          @click="dialog = false"
        ></q-card-title>
        <v-card-text class="px-5 pt-1">
          <v-row>
            <v-col cols="12" sm="8" class="py-0 pr-sm-1">
              <v-row class="wrapper-filters">
                <v-col cols="12" class="pb-0">
                  <span class="q-input-label">{{ language.quanLy }}</span>
                  <v-textarea
                    v-model="congViec.tenCongViec"
                    class="mt-0 custom-textarea"
                    solo
                    flat
                    dense
                    :error-messages="
                      errors.collect(language.quanLy, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.quanLy"
                    auto-grow
                    rows="1"
                    @input="getPhoneNumber($event)"
                  ></v-textarea>
                </v-col>
                <v-col
                  v-if="dSPhanViec && dSPhanViec.length !== 0"
                  cols="12"
                  class="py-0 mt-n1 mb-4 d-flex"
                >
                  <div>
                    <span class="q-input-label">{{ language.thanhVien }}</span>
                    <div class="d-flex align-center ml-2 mt-1">
                      <div
                        v-for="(phanViec, indexPV) in dSPhanViec"
                        :key="indexPV"
                        class="avatar-group-member--item"
                      >
                        <v-menu offset-y bottom rounded="lg">
                          <template v-slot:activator="{ on: menu, attrs }">
                            <v-tooltip top>
                              <template v-slot:activator="{ on: tooltip }">
                                <v-avatar
                                  size="36"
                                  v-bind="attrs"
                                  v-on="{ ...tooltip, ...menu }"
                                >
                                  <v-img
                                    :src="
                                      phanViec &&
                                      phanViec.thanhVienDuAn &&
                                      phanViec.thanhVienDuAn.hocVien &&
                                      phanViec.thanhVienDuAn.hocVien
                                        .linkAnhCaNhan
                                        ? HOST +
                                          '/api/fileupload/download/' +
                                          phanViec.thanhVienDuAn.hocVien
                                            .linkAnhCaNhan
                                        : '/static/img/default-avatar.png'
                                    "
                                    class="grey lighten-2"
                                  ></v-img>
                                </v-avatar>
                              </template>
                              <span>{{
                                phanViec.thanhVienDuAn &&
                                phanViec.thanhVienDuAn.hocVien
                                  ? phanViec.thanhVienDuAn.hocVien.hoTen
                                  : language.lts
                              }}</span>
                            </v-tooltip>
                          </template>
                          <v-list class="py-0">
                            <v-list-item
                              v-if="!isProjectExpired"
                              class="pl-2 pr-3"
                              @click="confirmDeletePhanViec(phanViec)"
                            >
                              <v-list-item-avatar class="mr-2">
                                <v-avatar size="36">
                                  <v-img
                                    :src="
                                      phanViec &&
                                      phanViec.thanhVienDuAn &&
                                      phanViec.thanhVienDuAn.hocVien &&
                                      phanViec.thanhVienDuAn.hocVien
                                        .linkAnhCaNhan
                                        ? HOST +
                                          '/api/fileupload/download/' +
                                          phanViec.thanhVienDuAn.hocVien
                                            .linkAnhCaNhan
                                        : '/static/img/default-avatar.png'
                                    "
                                    class="grey lighten-2"
                                  ></v-img>
                                </v-avatar>
                              </v-list-item-avatar>
                              <v-list-item-content>
                                <v-list-item-title>{{
                                  language.goBo
                                }}</v-list-item-title>
                              </v-list-item-content>
                            </v-list-item>
                          </v-list>
                        </v-menu>
                      </div>
                    </div>
                  </div>
                </v-col>
                <v-col
                  v-if="
                    congViec.tagCongViec && congViec.tagCongViec.length !== 0
                  "
                  cols="12"
                  class="py-0 mt-n1 mb-4 d-flex"
                >
                  <div>
                    <span class="q-input-label">Tag</span>
                    <div class="d-flex flex-wrap" style="margin-top: 6px">
                      <v-chip
                        v-for="(tagCV, indexTag) in congViec.tagCongViec"
                        :key="indexTag"
                        label
                        dark
                        color="#50B5FF"
                        class="pr-2 py-1 mr-1 mb-1"
                        close
                        @click:close="deleteTagCV(tagCV.id)"
                      >
                        <v-icon size="16" left>mdi-tag-outline</v-icon>
                        {{ tagCV.tag ? tagCV.tag.tenTag : "Tag" }}
                      </v-chip>
                    </div>
                  </div>
                </v-col>
                <v-col cols="12" class="py-0 mt-n1">
                  <span class="q-input-label">{{ language.moTa }}</span>
                  <v-textarea
                    v-model="congViec.moTaCongViec"
                    class="mt-0 custom-textarea"
                    solo
                    flat
                    dense
                    auto-grow
                    rows="1"
                  ></v-textarea>
                </v-col>
                <v-col cols="12" class="py-0 mt-n1">
                  <span class="q-input-label">{{ language.sdt }}</span>
                  <v-text-field
                    solo
                    flat
                    dense
                    v-model="congViec.lienHe"
                    class="mt-0"
                  ></v-text-field>
                </v-col>
                <v-col
                  v-if="dSChiTietCongViec && dSChiTietCongViec.length !== 0"
                  cols="12"
                  class="py-0 mt-n1 mb-1"
                >
                  <span class="q-input-label">{{ language.chiTietViec }}</span>
                  <v-list class="pt-0" two-line>
                    <v-list-item
                      v-for="(item, index) in dSChiTietCongViec"
                      :key="index"
                      class="pa-0"
                    >
                      <v-list-item-action class="mb-2 mt-n1 mr-3">
                        <v-checkbox
                          color="#61BD4F"
                          :disabled="isProjectExpired"
                          v-model="item.trangThaiId"
                          :value="4"
                          @change="updateChiTietCongViec(item)"
                        ></v-checkbox>
                      </v-list-item-action>

                      <v-list-item-content class="py-0">
                        <v-list-item-title
                          style="color: #292929; font-size: 15px"
                          >{{
                            item ? item.tenChiTietCongViec : ""
                          }}</v-list-item-title
                        >

                        <v-list-item-subtitle
                          class="mt-1"
                          style="color: #545454; font-size: 13px"
                        >
                          {{ language.han }}
                          {{
                            item.ngayHetHan ? formatDate(item.ngayHetHan) : ""
                          }}
                        </v-list-item-subtitle>
                      </v-list-item-content>

                      <v-list-item-action class="d-block mt-2 mb-4">
                        <v-tooltip top>
                          <template v-slot:activator="{ on }">
                            <v-btn
                              v-on="on"
                              color="#E3E4E6"
                              depressed
                              height="28"
                              width="28"
                              fab
                              class="mr-1"
                              @click="ShowModalThemBaoCao(item)"
                            >
                              <v-icon size="16" color="#172b4d"
                                >mdi-comment-text-outline</v-icon
                              >
                            </v-btn>
                          </template>
                          <span>{{ language.xemLichSu }}</span>
                        </v-tooltip>
                        <v-tooltip top>
                          <template v-slot:activator="{ on }">
                            <v-btn
                              v-on="on"
                              color="#E3E4E6"
                              depressed
                              height="28"
                              width="28"
                              fab
                              @click="confirmDelete(item)"
                              :disabled="isProjectExpired"
                              v-if="isAdminProject"
                            >
                              <v-icon size="16" color="#172b4d">delete</v-icon>
                            </v-btn>
                          </template>
                          <span>{{ language.xoa }}</span>
                        </v-tooltip>
                      </v-list-item-action>
                    </v-list-item>
                  </v-list>
                </v-col>
                <v-col cols="12" class="py-0 mt-n1">
                  <span class="q-input-label">{{ language.ngayHetHan }}</span>
                  <v-datepicker
                    solo
                    flat
                    dense
                    v-model="congViec.ngayHetHan"
                    class="datepicker-input"
                    :error-messages="
                      errors.collect(language.ngayHetHan, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.ngayHetHan"
                  ></v-datepicker>
                </v-col>
                <v-col cols="12" class="py-0 mt-n1">
                  <span class="q-input-label">{{ language.loaiCongViec }}</span>
                  <v-autocomplete
                    v-model="congViec.loaiCongViecId"
                    solo
                    flat
                    dense
                    :items="dSLoaiCongViec"
                    item-text="tenLoaiCongViec"
                    item-value="id"
                    class="mt-0"
                    :error-messages="
                      errors.collect(language.loaiCongViec, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.loaiCongViec"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" class="py-0 mt-n1">
                  <span class="q-input-label">{{ language.mucUuTien }}</span>
                  <v-autocomplete
                    v-model="congViec.doUuTien"
                    solo
                    flat
                    dense
                    :items="dSUuTien"
                    item-text="name"
                    item-value="id"
                    class="mt-0"
                    :error-messages="
                      errors.collect(language.mucUuTien, 'frmAddEdit')
                    "
                    v-validate="'required'"
                    data-vv-scope="frmAddEdit"
                    :data-vv-name="language.mucUuTien"
                  ></v-autocomplete>
                </v-col>
                <v-col cols="12" class="py-0 mt-n1">
                  <v-checkbox
                    v-model="congViec.isActive"
                    label="Active"
                    color="#50B5FF"
                    class="pt-0 mt-0 mb-2"
                    hide-details
                  ></v-checkbox>
                </v-col>
              </v-row>
            </v-col>
            <v-col cols="12" sm="4" class="pb-0">
              <span class="q-input-label">{{ language.themCongViec }}</span>
              <v-menu offset-y :close-on-content-click="false">
                <template v-slot:activator="{ on, attrs }">
                  <v-chip
                    label
                    color="#ececec"
                    class="mb-1"
                    style="width: 100%; color: #172b4d"
                    :disabled="isProjectExpired || !isUpdate"
                    v-bind="attrs"
                    v-on="on"
                  >
                    <v-icon size="22" color="#172b4d" left
                      >mdi-account-outline</v-icon
                    >
                    {{ language.thanhVien }}
                  </v-chip>
                </template>
                <v-card flat>
                  <v-card-title
                    class="d-flex justify-center pt-2 pb-1"
                    style="font-size: 14px; color: #626262"
                  >
                    Thành viên
                  </v-card-title>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-text class="pa-3">
                    <v-autocomplete
                      solo
                      flat
                      dense
                      v-model="phanViec.thanhVienDuAnId"
                      :items="dSThanhVienDuAn"
                      item-value="id"
                      item-text="hocVien.hoTen"
                      :placeholder="language.chonThanhVien"
                      class="mt-0 wrapper-filters"
                      hide-details
                    ></v-autocomplete>
                  </v-card-text>
                  <v-card-actions class="px-3 pb-3">
                    <v-btn
                      depressed
                      dark
                      height="34"
                      block
                      class="bg-gradient--lightblue"
                      @click="savePhanViec"
                      :loading="loading"
                      >{{ language.them }}</v-btn
                    >
                  </v-card-actions>
                </v-card>
              </v-menu>
              <v-menu offset-y :close-on-content-click="false">
                <template v-slot:activator="{ on, attrs }">
                  <v-chip
                    label
                    color="#ececec"
                    class="my-1"
                    style="width: 100%; color: #172b4d"
                    :disabled="isProjectExpired || !isUpdate"
                    v-bind="attrs"
                    @click="onClickAddTag"
                    v-on="on"
                  >
                    <v-icon size="22" color="#172b4d" left
                      >mdi-tag-outline</v-icon
                    >
                    Tag
                  </v-chip>
                </template>
                <v-card v-if="!onCreateNewTag" flat>
                  <v-card-title
                    class="d-flex justify-center pt-2 pb-1"
                    style="font-size: 14px; color: #626262"
                  >
                    Tag
                  </v-card-title>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-text class="pa-3">
                    <v-autocomplete
                      solo
                      flat
                      dense
                      v-model="tagCV.tagId"
                      :items="dSTag"
                      item-value="id"
                      item-text="tenTag"
                      class="mt-0 wrapper-filters"
                      hide-details
                    ></v-autocomplete>
                  </v-card-text>
                  <v-card-actions class="px-3 pb-3">
                    <v-btn
                      depressed
                      height="34"
                      block
                      color="#EBEDF0"
                      @click="onCreateNewTag = true"
                      :loading="loading"
                      ><span class="font-weight-regular">{{
                        language.taoTag
                      }}</span></v-btn
                    >
                  </v-card-actions>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-actions class="px-3 pb-3">
                    <v-btn
                      depressed
                      dark
                      height="34"
                      block
                      class="bg-gradient--lightblue"
                      @click="createTagCV"
                      :loading="loading"
                      >{{ language.them }}</v-btn
                    >
                  </v-card-actions>
                </v-card>
                <v-card v-else flat>
                  <v-card-title
                    class="d-flex justify-center pt-2 pb-1"
                    style="font-size: 14px; color: #626262"
                  >
                    {{ language.taoTag }}
                  </v-card-title>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-text class="pa-3 pb-0">
                    <v-form v-model="valid" scope="frmAddTag">
                      <v-row class="wrapper-filters">
                        <v-col cols="12" class="py-0">
                          <span class="q-input-label">{{
                            language.tenTag
                          }}</span>
                          <v-text-field
                            v-model="tag.tenTag"
                            class="mt-0"
                            solo
                            flat
                            dense
                            :error-messages="
                              errors.collect(language.tenTag, 'frmAddTag')
                            "
                            v-validate="'required'"
                            data-vv-scope="frmAddTag"
                            :data-vv-name="language.tenTag"
                          ></v-text-field>
                        </v-col>
                      </v-row>
                    </v-form>
                  </v-card-text>
                  <v-card-actions class="px-3 pb-3 pt-0">
                    <v-btn
                      depressed
                      dark
                      height="34"
                      block
                      class="bg-gradient--lightblue"
                      @click="createNewTag"
                      :loading="loading"
                      >{{ language.them }}</v-btn
                    >
                  </v-card-actions>
                </v-card>
              </v-menu>
              <v-menu offset-y :close-on-content-click="false">
                <template v-slot:activator="{ on, attrs }">
                  <v-chip
                    label
                    color="#ececec"
                    class="my-1"
                    style="width: 100%; color: #172b4d"
                    :disabled="isProjectExpired || !isUpdate"
                    v-bind="attrs"
                    v-on="on"
                  >
                    <v-icon size="22" color="#172b4d" left
                      >mdi-checkbox-marked-outline</v-icon
                    >
                    {{ language.chiTietViec }}
                  </v-chip>
                </template>
                <v-card flat>
                  <v-card-title
                    class="d-flex justify-center pt-2 pb-1"
                    style="font-size: 14px; color: #626262"
                  >
                    {{ language.chiTietViec }}
                  </v-card-title>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-text class="pa-3 pb-0">
                    <v-form v-model="valid" scope="frmAddChiTiet">
                      <v-row class="wrapper-filters">
                        <v-col cols="12" class="py-0">
                          <span class="q-input-label">{{
                            language.tenChiTiet
                          }}</span>
                          <v-textarea
                            v-model="chiTietCongViec.tenChiTietCongViec"
                            class="mt-0 custom-textarea"
                            auto-grow
                            solo
                            flat
                            dense
                            rows="1"
                            :error-messages="
                              errors.collect(
                                language.tenChiTiet,
                                'frmAddChiTiet'
                              )
                            "
                            v-validate="'required'"
                            data-vv-scope="frmAddChiTiet"
                            :data-vv-name="language.tenChiTiet"
                          ></v-textarea>
                        </v-col>
                        <v-col cols="12" class="py-0">
                          <span class="q-input-label">{{
                            language.ngayHetHan
                          }}</span>
                          <v-datepicker
                            v-model="chiTietCongViec.ngayHetHan"
                            class="datepicker-input"
                            solo
                            flat
                            dense
                            :min="new Date()"
                            :max="congViec.ngayHetHan"
                            :error-messages="
                              errors.collect(
                                language.ngayHetHan,
                                'frmAddChiTiet'
                              )
                            "
                            v-validate="'required'"
                            data-vv-scope="frmAddChiTiet"
                            :data-vv-name="language.ngayHetHan"
                          ></v-datepicker>
                        </v-col>
                      </v-row>
                    </v-form>
                  </v-card-text>
                  <v-card-actions class="px-3 pb-3 pt-0">
                    <v-btn
                      depressed
                      dark
                      height="34"
                      block
                      class="bg-gradient--lightblue"
                      @click="saveChiTiet"
                      :loading="loading"
                      >{{ language.them }}</v-btn
                    >
                  </v-card-actions>
                </v-card>
              </v-menu>
              <v-menu offset-y :close-on-content-click="false">
                <template v-slot:activator="{ on, attrs }">
                  <v-chip
                    label
                    color="#ececec"
                    class="my-1"
                    style="width: 100%; color: #172b4d"
                    :disabled="isProjectExpired || !isUpdate"
                    v-bind="attrs"
                    v-on="on"
                  >
                    <v-icon size="22" color="#172b4d" left
                      >mdi-arrow-right</v-icon
                    >
                    {{ language.diChuyen }}
                  </v-chip>
                </template>
                <v-card flat>
                  <v-card-title
                    class="d-flex justify-center pt-2 pb-1"
                    style="font-size: 14px; color: #626262"
                  >
                    {{ language.diChuyen }}
                  </v-card-title>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-text class="pa-3">
                    <span class="q-input-label">{{
                      language.diChuyenDen
                    }}</span>
                    <v-autocomplete
                      solo
                      flat
                      dense
                      v-model="congViec.trangThaiId"
                      :items="dSTrangThaiDuAn"
                      item-value="trangThaiId"
                      item-text="trangThai.tenTrangThai"
                      class="mt-0 wrapper-filters"
                      hide-details
                    ></v-autocomplete>
                  </v-card-text>
                  <v-card-actions class="px-3 pb-3 pt-0">
                    <v-btn
                      depressed
                      dark
                      height="34"
                      block
                      class="bg-gradient--lightblue"
                      @click="save"
                      :loading="loading"
                      >{{ language.diChuyen }}</v-btn
                    >
                  </v-card-actions>
                </v-card>
              </v-menu>
            </v-col>
          </v-row>
        </v-card-text>
        <v-card-actions v-if="isAdminProject" class="px-4 pb-4 pt-0">
          <v-spacer></v-spacer>
          <v-btn
            dark
            depressed
            class="bg-gradient--lightblue px-4"
            @click.native="save"
            :loading="loading"
            :disabled="isProjectExpired"
            >{{ isUpdate ? language.capNhat : language.luu }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-- dialog xoa chi tiet cong viec -->
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDelete = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteChiTietCongViec"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-- dialog xoa phan viec -->
    <v-dialog v-model="dialogConfirmDeletePhanViec" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeletePhanViec = false" text
            >{{ language.huy }}</v-btn
          >
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deletePhanViec"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <modal-them-bao-cao ref="ModalThemBaoCao"></modal-them-bao-cao>
  </div>
</template>

<script lang="ts">
import { Vue } from "vue-property-decorator";
import { LoaiCongViecDTO } from "@/models/TaskManagement/LoaiCongViecDTO";
import LoaiCongViecApi, {
  GetLoaiCongViecParams,
} from "../../apiResources/TaskManagement/LoaiCongViecApi";
import { DuAnDTO } from "@/models/TaskManagement/DuAnDTO";
import DuAnApi, {
  GetDuAnParams,
} from "../../apiResources/TaskManagement/DuAnApi";
import { CongViecDTO } from "@/models/TaskManagement/CongViecDTO";
import CongViecApi, {
  GetCongViecParams,
} from "../../apiResources/TaskManagement/CongViecApi";
import { PhanViecDTO } from "@/models/TaskManagement/PhanViecDTO";
import PhanViecApi, {
  GetPhanViecParams,
} from "../../apiResources/TaskManagement/PhanViecApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import { ChiTietCongViecDTO } from "@/models/TaskManagement/ChiTietCongViecDTO";
import ChiTietCongViecApi, {
  GetChiTietCongViecParams,
} from "../../apiResources/TaskManagement/ChiTietCongViecApi";
import { ThanhVienDuAnDTO } from "@/models/TaskManagement/ThanhVienDuAnDTO";
import ThanhVienDuAnApi, {
  GetThanhVienDuAnParams,
} from "../../apiResources/TaskManagement/ThanhVienDuAnApi";
import ModalThemBaoCao from "./ModalThemBaoCao.vue";
import UserApi from "../../apiResources/UserApi";
import AccountApi from "../../apiResources/TaskManagement/AccountApi";
import { TagDTO } from "@/models/TaskManagement/TagDTO";
import TagApi, { GetTagParams } from "../../apiResources/TaskManagement/TagApi";
import TagCongViecApi from "@/apiResources/TaskManagement/TagCongViecApi";
import { TagCongViecDTO } from "@/models/TaskManagement/TagCongViecDTO";
import TrangThaiDuAnApi, {
  GetTrangThaiByDuAnIdParams,
} from "@/apiResources/TaskManagement/TrangThaiDuAnApi";
import { TrangThaiDuAnDTO } from "@/models/TaskManagement/TrangThaiDuAnDTO";

export default Vue.extend({
  components: {
    ModalThemBaoCao,
  },
  data() {
    return {
      language: this.$store.state.language().component.modalQuanLyCongViec,
      onCreateNewTag: false,
      valid: false,
      dialog: false,
      loading: false,
      isUpdate: false,
      chiTietCongViec: {} as ChiTietCongViecDTO,
      congViec: {} as CongViecDTO,
      dSLoaiCongViec: [] as LoaiCongViecDTO[],
      dSPhanViec: [] as PhanViecDTO[],
      filtersPhanViec: { itemsPerPage: -1 } as GetPhanViecParams,
      dSChiTietCongViec: [] as ChiTietCongViecDTO[],
      filtersChiTietCongViec: { itemsPerPage: -1 } as GetChiTietCongViecParams,
      dSUuTien: [
        {
          id: "bình thường",
          name: this.$store.state.language().component.modalQuanLyCongViec.binhThuong,
        },
        {
          id: "cao",
          name:this.$store.state.language().component.modalQuanLyCongViec.cao,
        },
        {
          id: "rất cao",
          name: this.$store.state.language().component.modalQuanLyCongViec.ratCao,
        },
      ],
      duAnId: 0 as number,
      chiTietCongViecSelected: {} as ChiTietCongViecDTO,
      dialogConfirmDelete: false,
      phanViec: {} as PhanViecDTO,
      phanViecSelected: {} as PhanViecDTO,
      dialogConfirmDeletePhanViec: false,
      thanhVienDuAn: {} as ThanhVienDuAnDTO,
      today: new Date(),
      duAn: {} as DuAnDTO,
      HOST: process.env.VUE_APP_ROOT_API,
      dSThanhVienDuAn: [] as ThanhVienDuAnDTO[],
      dSTag: [] as TagDTO[],
      filtersTag: { itemsPerPage: -1 } as GetTagParams,
      tag: {} as TagDTO,
      tagCV: {} as TagCongViecDTO,
      dSTrangThaiDuAn: [] as TrangThaiDuAnDTO[],
      regex: /([\+84|84|0]+(3|5|7|8|9|1[2|6|8|9]))+([0-9]{8})/g,
    };
  },
  mounted() {},
  computed: {
    currentRoles() {
      return this.$store.state.user.Profile.UserRoles;
    },
    myProfile(): any {
      return this.$store.state.user.Profile;
    },
    isPresentInProject(): any {
      return (
        this.dSThanhVienDuAn.findIndex(
          (x) => x.hocVienId === this.myProfile.UserId
        ) !== -1
      );
    },
    myRoleOfProject(): any {
      let role = this.dSThanhVienDuAn.find(
        (x) =>
          x.hocVienId === this.myProfile.UserId &&
          x.quyenDuAn.duAnId == this.duAnId
      );
      if (role) return role.quyenDuAn.quyen.tenQuyen;
      else return "Guest";
    },
    isAdminProject(): any {
      return this.isPresentInProject && this.myRoleOfProject === "Admin";
    },
    isProjectExpired(): any {
      return (
        this.duAn &&
        this.duAn.thoiGianHetHan &&
        this.isOverdue(this.duAn.thoiGianHetHan)
      );
    },
  },
  methods: {
    show(isUpdate: boolean, item: any, duAnId: number) {
      this.$validator.errors.clear();
      this.isUpdate = isUpdate;
      this.dialog = true;
      this.duAnId = duAnId;
      this.getDSLoaiCongViec();
      this.getDuAnById(duAnId);
      this.getDSTag({ itemsPerPage: -1 } as GetTagParams);
      if (isUpdate) {
        this.getCongViecById(item.id);
      } else {
        this.congViec = {
          isActive: true,
          ngayHetHan: this.today,
          doUuTien: "bình thường",
          loaiCongViecId:
            this.dSLoaiCongViec.length !== 0 ? this.dSLoaiCongViec[0].id : 1,
        } as CongViecDTO;
        this.dSChiTietCongViec = [];
        this.dSPhanViec = [];
      }
    },
    getPhoneNumber(text: string) {
      let phoneNumber = text.match(this.regex);
      this.congViec.lienHe = phoneNumber
        ? phoneNumber[0].toString()
        : (null as any);
    },
    getTrangThaiDuAn(duAnId: number) {
      TrangThaiDuAnApi.getTrangThaiByDuAnId(duAnId, {
        itemsPerPage: -1,
      } as GetTrangThaiByDuAnIdParams)
        .then((response) => {
          this.dSTrangThaiDuAn = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai1);
        });
    },
    getThanhVienDuAn(filters: GetThanhVienDuAnParams) {
      ThanhVienDuAnApi.getThanhVienDuAn(filters)
        .then((response) => {
          this.dSThanhVienDuAn = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getDuAnById(duAnId: number) {
      DuAnApi.getDuAnById(duAnId)
        .then((res) => {
          this.duAn = res;
          this.getThanhVienDuAn({
            itemsPerPage: -1,
            duAnId: this.duAnId,
          } as GetThanhVienDuAnParams);
          this.getTrangThaiDuAn(duAnId);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai3);
        });
    },
    ShowModalThemBaoCao(item: any) {
      (this.$refs.ModalThemBaoCao as any).show(item);
    },
    hide() {
      this.dialog = false;
    },
    getCongViecById(congViecId: number) {
      this.loading = true;
      CongViecApi.getCongViecById(congViecId)
        .then((response) => {
          this.congViec = response;
          this.filtersPhanViec.congViecId = response.id;
          this.getPhanViec(this.filtersPhanViec);
          this.filtersChiTietCongViec.congViecId = this.congViec.id;
          this.getDSChiTietCongViec(this.filtersChiTietCongViec);
        })
        .catch((response) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai4);
        });
    },
    getDSLoaiCongViec() {
      LoaiCongViecApi.getLoaiCongViec({ itemsPerPage: -1 })
        .then((response) => {
          this.dSLoaiCongViec = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai5);
        });
    },
    getPhanViec(filters: GetPhanViecParams) {
      PhanViecApi.getPhanViecByCongViecId(filters)
        .then((response) => {
          this.dSPhanViec = response.data;
          this.loading = false;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai6);
        });
    },
    getDSChiTietCongViec(filters: GetChiTietCongViecParams) {
      ChiTietCongViecApi.getChiTietCongViecByCongViecId(filters)
        .then((response) => {
          this.dSChiTietCongViec = response.data;
          this.loading = false;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai7);
        });
    },
    formatDate(date: Date) {
      if (!date) {
        return this.language.thatBai8;
      } else return this.$moment(date).format("DD/MM/YYYY");
    },
    updateChiTietCongViec(chiTietCongViec: any) {
      ChiTietCongViecApi.updateChiTietCongViec(
        chiTietCongViec.id,
        chiTietCongViec
      )
        .then((res) => {
          this.loading = false;
          this.$snotify.success(this.language.thatBai9);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai10);
        });
    },
    save() {
      this.$validator.validateAll("frmAddEdit").then((res: any) => {
        if (res) {
          if (this.isUpdate) {
            this.loading = true;
            CongViecApi.updateCongViec(this.congViec.id, this.congViec)
              .then((res) => {
                this.loading = false;
                this.$snotify.success(this.language.thatBai11);
                this.$emit("updated");
                this.hide();
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai12);
              });
          } else {
            this.loading = true;
            this.congViec.duAnId = this.duAnId;
            this.congViec.tyLeHoanThanh = 0;
            CongViecApi.createCongViec(this.congViec)
              .then((res) => {
                this.congViec = res;
                this.loading = false;
                this.$snotify.success(this.language.thatBai13);
                this.$emit("updated");
                this.isUpdate = true;
                this.filtersPhanViec.congViecId = this.congViec.id;
                this.getPhanViec(this.filtersPhanViec);
              })
              .catch((res) => {
                this.loading = false;
                this.$snotify.error(this.language.thatBai14);
              });
          }
        }
      });
    },
    savePhanViec() {
      if (this.phanViec.thanhVienDuAnId) {
        this.loading = true;
        this.phanViec.congViecId = this.congViec.id;
        PhanViecApi.createPhanViec(this.phanViec)
          .then((res) => {
            this.loading = false;
            this.$snotify.success(this.language.thatBai15);
            this.phanViec = {} as PhanViecDTO;
            this.filtersPhanViec.congViecId = this.congViec.id;
            this.getPhanViec(this.filtersPhanViec);
          })
          .catch((res) => {
            this.$snotify.error(this.language.thatBai16);
            this.loading = false;
          });
      } else this.$snotify.error(this.language.thatBai17);
    },
    saveChiTiet() {
      this.$validator.validateAll("frmAddChiTiet").then((res: any) => {
        if (res) {
          this.loading = true;
          this.chiTietCongViec.congViecId = this.congViec.id;
          this.chiTietCongViec.trangThaiId = 1;
          ChiTietCongViecApi.createChiTietCongViec(this.chiTietCongViec)
            .then((res) => {
              this.loading = false;
              this.$snotify.success(this.language.thatBai18);
              this.chiTietCongViec = {} as ChiTietCongViecDTO;
              this.filtersChiTietCongViec.congViecId = this.congViec.id;
              this.getDSChiTietCongViec(this.filtersChiTietCongViec);
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(this.language.thatBai19);
            });
        }
      });
    },
    confirmDelete(chiTietCongViec: any): void {
      this.dialogConfirmDelete = true;
      this.chiTietCongViecSelected = chiTietCongViec;
    },
    deleteChiTietCongViec() {
      ChiTietCongViecApi.deleteChiTietCongViec(this.chiTietCongViecSelected.id)
        .then((res) => {
          this.dialogConfirmDelete = false;
          this.getDSChiTietCongViec(this.filtersChiTietCongViec);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai20);
        });
    },
    confirmDeletePhanViec(phanViec: any): void {
      this.dialogConfirmDeletePhanViec = true;
      this.phanViecSelected = phanViec;
    },
    deletePhanViec() {
      PhanViecApi.deletePhanViec(this.phanViecSelected.id)
        .then((res) => {
          this.dialogConfirmDeletePhanViec = false;
          this.getPhanViec(this.filtersPhanViec);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai21);
        });
    },
    isOverdue(date: Date) {
      return this.$moment(this.today).isAfter(date, "day");
    },
    checkRoles(roles: any) {
      if (this.currentRoles) {
        for (let i = 0; i < roles.length; i++) {
          if (this.currentRoles.indexOf(roles[i]) !== -1) return true;
        }
      }
      return false;
    },
    //begin tag input
    createNewTag() {
      this.$validator.validateAll("frmAddChiTiet").then((res: any) => {
        if (res) {
          this.loading = true;
          TagApi.createTag(this.tag)
            .then((res) => {
              this.loading = false;
              this.getDSTag({ itemsPerPage: -1 } as GetTagParams);
              this.onCreateNewTag = false;
              this.$snotify.success(this.language.thatBai22);
            })
            .catch((res) => {
              this.loading = false;
              this.$snotify.error(this.language.thatBai23);
            });
        }
      });
    },
    onClickAddTag() {
      this.$validator.errors.clear();
      this.onCreateNewTag = false;
    },
    deleteTagCV(id: number) {
      TagCongViecApi.deleteTagCongViec(id)
        .then((res) => {
          this.getCongViecById(this.congViec.id);
        })
        .catch((res) => {
          this.loading = false;
          this.$snotify.error(this.language.thatBai24);
        });
    },
    createTagCV() {
      if (this.tagCV.tagId || this.tagCV.tagId !== 0) {
        this.loading = true;
        this.tagCV.congViecId = this.congViec.id;
        TagCongViecApi.createTagCongViec(this.tagCV)
          .then((res) => {
            this.getCongViecById(this.congViec.id);
            this.tagCV = {} as TagCongViecDTO;
            this.loading = false;
          })
          .catch((res) => {
            this.loading = false;
            this.$snotify.error(this.language.thatBai25);
          });
      } else this.$snotify.error(this.language.thatBai26);
    },
    getDSTag(filters: GetTagParams) {
      TagApi.getTag(filters)
        .then((response) => {
          this.dSTag = response.data;
        })
        .catch((err) => {
          this.$snotify.error(this.language.thatBai27);
        });
    },
    //end tag input
  },
});
</script>
