<template>
  <v-dialog
    v-model="dialog"
    :fullscreen="$vuetify.breakpoint.smAndDown"
    max-width="800"
    scrollable
  >
    <v-card>
      <q-card-title
        :title="isUpdate ? language.chinhSuaDeThi : language.taoDeThi"
        @click="dialog = false"
      ></q-card-title>
      <v-card-text class="pa-5 pb-0">
        <v-form scope="frmAddEdit">
          <v-row class="q-form">
            <v-col cols="12" md="6" class="py-0 mt-n1 pr-md-2" v-if="!isUpdate">
              <span class="q-input-label">{{ language.saoChepTuDeThi }}</span>
              <v-autocomplete
                :items="dsDeThi"
                item-value="id"
                item-text="tenDeThi"
                v-model="deThiIdCopy"
                solo
                flat
                class="mt-0"
                @input="copyThongTinCaiDat(deThiIdCopy)"
              ></v-autocomplete>
            </v-col>
            <v-col
              cols="12"
              md="6"
              :class="`py-0 mt-n1 ${isUpdate ? 'pr' : 'pl'}-md-2`"
            >
              <span class="q-input-label">{{ language.tenDeThi }}</span>
              <v-text-field
                v-model="deThi.tenDeThi"
                :clearable="!isXuatBan"
                solo
                flat
                class="mt-0"
                data-vv-scope="frmAddEdit"
                :error-messages="
                  errors.collect(language.tenDeThi, 'frmAddEdit')
                "
                v-validate="'required'"
                :data-vv-name="language.tenDeThi"
                :disabled="isXuatBan"
              ></v-text-field>
            </v-col>
            <v-col
              cols="12"
              md="6"
              :class="`py-0 mt-n1 ${isUpdate ? 'pl' : 'pr'}-md-2`"
            >
              <span class="q-input-label">{{ language.thuocLinhVuc }}</span>
              <v-autocomplete
                v-model="deThi.linhVucThiId"
                :items="dsLinhVucThi"
                item-value="id"
                item-text="tenLinhVucThi"
                solo
                flat
                class="mt-0"
                :disabled="isXuatBan"
                data-vv-scope="frmAddEdit"
                :error-messages="
                  errors.collect(language.linhVucThi, 'frmAddEdit')
                "
                v-validate="'required'"
                :data-vv-name="language.linhVucThi"
              ></v-autocomplete>
            </v-col>
            <v-col
              cols="12"
              md="6"
              :class="`py-0 mt-n1 ${isUpdate ? 'pr' : 'pl'}-md-2`"
            >
              <span class="q-input-label">{{ language.chonCauHoiTuKho }}</span>
              <v-autocomplete
                chips
                :items="dsKhoCauHoi"
                item-value="id"
                item-text="tenKhoCauHoi"
                v-model="dsKhoCauHoiIdSelected"
                multiple
                :clearable="!isXuatBan"
                data-vv-scope="frmAddEdit"
                :error-messages="
                  errors.collect(language.khoCauHoi, 'frmAddEdit')
                "
                v-validate="'required'"
                :data-vv-name="language.khoCauHoi"
                solo
                flat
                class="mt-0"
                :disabled="isXuatBan || daTungXuatBan"
              >
                <template v-slot:selection="data">
                  <v-chip class="bg-gradient--lightblue" dark small>
                    {{ data.item.tenKhoCauHoi }}
                  </v-chip>
                </template>
              </v-autocomplete>
            </v-col>
            <v-col cols="12" class="py-0 mt-n1 box-noidung">
              <span class="q-input-label">{{ language.gioiThieu }}</span>
              <v-textarea
                rows="1"
                auto-grow
                v-model="deThi.moTa"
                :clearable="!isXuatBan"
                solo
                flat
                class="mt-0"
                :disabled="isXuatBan"
              ></v-textarea>
            </v-col>
            <v-col cols="12" md="4" class="py-0 mt-n1">
              <span class="q-input-label">{{ language.hieuLuc }}</span>
              <v-datepicker
                v-model="deThi.thoiGianHieuLuc"
                data-vv-scope="frmAddEdit"
                :error-messages="errors.collect(language.hieuLuc, 'frmAddEdit')"
                :v-validate="deThi.laVoHanHieuLuc ? '' : 'required'"
                :data-vv-name="language.hieuLuc"
                :disabled="deThi.laVoHanHieuLuc || isXuatBan"
                solo
                flat
                :min="new Date()"
                class="datepicker-input"
              ></v-datepicker>
            </v-col>
            <v-col cols="12" md="2" class="py-0 mt-n1">
              <v-checkbox
                v-model="deThi.laVoHanHieuLuc"
                hide-details
                class="mt-0 mt-md-7 mb-4"
                :label="language.voHan"
                color="blue lighten-1"
                :disabled="isXuatBan"
              ></v-checkbox>
            </v-col>
            <v-col cols="12" md="3" class="py-0 mt-n1 px-md-2">
              <span class="q-input-label">{{ language.thoiGian }}</span>
              <v-text-field
                v-model.number="deThi.thoiGianLamBai"
                data-vv-scope="frmAddEdit"
                :error-messages="
                  errors.collect(language.thoiGianLamBai, 'frmAddEdit')
                "
                v-validate="'required|numeric|min_value:1'"
                :data-vv-name="language.thoiGianLamBai"
                solo
                flat
                class="mt-0"
                prepend-inner-icon="mdi-clock-outline"
                :disabled="isXuatBan || daTungXuatBan"
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="3" class="py-0 mt-n1 pl-md-2">
              <span class="q-input-label">{{ language.soCau }}</span>
              <v-text-field
                v-model.number="deThi.soCau"
                data-vv-scope="frmAddEdit"
                :error-messages="errors.collect(language.soCau, 'frmAddEdit')"
                v-validate="'required|numeric|min_value:1'"
                :data-vv-name="language.soCau"
                solo
                flat
                class="mt-0"
                :disabled="isXuatBan || daTungXuatBan"
              ></v-text-field>
            </v-col>
            <v-col cols="12" md="6" class="pt-0 mt-n1 pb-0 pr-md-2">
              <v-radio-group
                :label="language.caiDatBaoCao"
                class="mt-0"
                data-vv-scope="frmAddEdit"
                :error-messages="
                  errors.collect(language.baoKetQua, 'frmAddEdit')
                "
                v-validate="'required'"
                :data-vv-name="language.baoKetQua"
                v-model="deThi.baoNgayKetQua"
                hide-details
                :disabled="isXuatBan"
              >
                <v-radio
                  class="mt-2"
                  :label="language.ngaySauKhiNopBai"
                  color="blue lighten-1"
                  :value="true"
                ></v-radio>
                <v-radio
                  :label="language.baoThuCong"
                  class="mb-3"
                  color="blue lighten-1"
                  :value="false"
                ></v-radio>
              </v-radio-group>
            </v-col>
            <v-col cols="12" md="6" class="pt-0 mt-n1 pb-0 pl-md-2">
              <v-radio-group
                :label="language.caiDatHienThi"
                v-model="deThi.isShowPublic"
                class="mt-0"
                data-vv-scope="frmAddEdit"
                :error-messages="errors.collect(language.hienThi, 'frmAddEdit')"
                v-validate="'required'"
                :data-vv-name="language.hienThi"
                hide-details
                :disabled="isXuatBan"
              >
                <v-radio
                  class="mt-2"
                  color="blue lighten-1"
                  :label="language.toanBoHocVien"
                  :value="true"
                ></v-radio>
                <v-radio
                  :label="language.danhChoHocVienKhoaHoc"
                  color="blue lighten-1"
                  class="mb-3"
                  :value="false"
                ></v-radio>
              </v-radio-group>
              <template
                v-if="deThi.isShowPublic !== undefined && !deThi.isShowPublic"
              >
                <span class="q-input-label">{{ language.khoaHoc }}</span>
                <v-autocomplete
                  :items="dsKhoaHoc"
                  v-model="dsKhoaHocIdSelected"
                  item-value="id"
                  item-text="tenKhoa"
                  class="mt-0"
                  multiple
                  solo
                  flat
                  :clearable="!isXuatBan"
                  chips
                  data-vv-scope="frmAddEdit"
                  :error-messages="
                    errors.collect(language.khoaHoc, 'frmAddEdit')
                  "
                  v-validate="'required'"
                  :data-vv-name="language.khoaHoc"
                  :disabled="isXuatBan"
                >
                  <template v-slot:selection="data">
                    <v-chip class="bg-gradient--lightblue" dark small>
                      {{ data.item.tenKhoa }}
                    </v-chip>
                  </template>
                </v-autocomplete>
              </template>
            </v-col>
            <v-col cols="12" class="py-0">
              <v-radio-group
                :row="$vuetify.breakpoint.mdAndUp"
                :label="language.phuongThucTao"
                class="mt-0"
                hide-details
                v-model="deThi.phuongThucTao"
                :disabled="isXuatBan || daTungXuatBan"
              >
                <v-radio
                  class="mt-2 mt-md-0"
                  color="blue lighten-1"
                  :label="language.ngongNhienDao"
                  :value="1"
                ></v-radio>
                <v-radio
                  :label="language.ngongNhienTheoDoKho"
                  color="blue lighten-1"
                  :value="2"
                ></v-radio>
                <v-radio
                  :label="language.tuyChinh"
                  color="blue lighten-1"
                  :value="3"
                ></v-radio>
                <!-- <v-radio label="Dùng để luyện tập" :value="4"></v-radio> -->
              </v-radio-group>
            </v-col>
            <v-col
              cols="12"
              class="py-1 mt-3"
              v-if="
                (deThi.phuongThucTao === 2 || deThi.phuongThucTao === 3) &&
                !daTungXuatBan
              "
            >
              <template v-if="deThi && deThi.phuongThucTao === 2">
                <div class="d-flex align-center mb-3">
                  <span class="q-input-label">{{
                    language.danhSachCauHinhDoKho
                  }}</span>
                  <v-spacer></v-spacer>
                  <v-btn
                    height="34"
                    class="bg-gradient--lightblue elevation-0 px-3 ml-1"
                    dark
                    :disabled="isXuatBan || daTungXuatBan"
                    @click="showModalThemSuaDoKho(false, {})"
                    >{{ language.themMoi }}</v-btn
                  >
                </div>
                <v-card flat>
                  <v-data-table
                    :loading="loading"
                    :items="dsCauHinhDoKho"
                    :headers="tableHeaderNgauNhien"
                    hide-default-footer
                  >
                    <template v-slot:item.thaotac="{ item }">
                      <v-btn
                        color="blue lighten-1"
                        icon
                        small
                        class="ma-0"
                        :disabled="isXuatBan || daTungXuatBan"
                        @click="showModalThemSuaDoKho(true, item)"
                      >
                        <v-icon small>edit</v-icon>
                      </v-btn>
                      <v-btn
                        color="red"
                        icon
                        small
                        class="ma-0"
                        :disabled="isXuatBan || daTungXuatBan"
                        @click="confirmDeleteDoKho(item)"
                      >
                        <v-icon small>delete</v-icon>
                      </v-btn>
                    </template>
                    <template v-slot:item.daoDapAn="{ item }">
                      <v-icon color="blue lighten-1">
                        {{
                          item.daoDapAn
                            ? "mdi-checkbox-marked"
                            : "mdi-checkbox-blank-outline"
                        }}
                      </v-icon>
                    </template>
                  </v-data-table>
                </v-card>
              </template>
              <template v-if="deThi && deThi.phuongThucTao === 3">
                <div class="d-flex align-center mb-3">
                  <span class="q-input-label">{{
                    language.danhSachCauHoi
                  }}</span>
                  <v-spacer></v-spacer>
                  <v-btn
                    height="34"
                    class="bg-gradient--lightblue elevation-0 px-3 ml-1"
                    dark
                    :disabled="isXuatBan || daTungXuatBan"
                    @click="showModalThemSuaCauHoi(false, {})"
                    >{{ language.themMoi }}</v-btn
                  >
                </div>

                <v-card flat>
                  <v-data-table
                    :items="dsCauHoi"
                    :items-per-page="5"
                    :headers="tableHeaderTuyChinh"
                  >
                    <template v-slot:item.thaotac="{ item }">
                      <v-btn
                        color="blue lighten-1"
                        icon
                        small
                        class="ma-0"
                        :disabled="isXuatBan || daTungXuatBan"
                        @click="showModalThemSuaCauHoi(true, item)"
                      >
                        <v-icon small>edit</v-icon>
                      </v-btn>
                      <v-btn
                        color="red"
                        icon
                        small
                        class="ma-0"
                        :disabled="isXuatBan || daTungXuatBan"
                        @click="confirmDeleteCauHoiDeThi(item)"
                      >
                        <v-icon small>delete</v-icon>
                      </v-btn>
                    </template>
                    <template v-slot:item.daoDapAn="{ item }">
                      <v-icon color="blue lighten-1">
                        {{
                          item.daoDapAn
                            ? "mdi-checkbox-marked"
                            : "mdi-checkbox-blank-outline"
                        }}
                      </v-icon>
                    </template>
                    <template v-slot:item.tenDang="{ item }">
                      {{
                        item.cauHoi && item.cauHoi.dangCauHoi
                          ? item.cauHoi.dangCauHoi.tenDangCauHoi
                          : ""
                      }}
                    </template>
                    <template v-slot:item.khoCauHoi="{ item }">
                      {{
                        item.cauHoi && item.cauHoi.khoCauHoi
                          ? item.cauHoi.khoCauHoi.tenKhoCauHoi
                          : ""
                      }}
                    </template>
                    <template v-slot:item.mucDo="{ item }">
                      {{
                        item.cauHoi && item.cauHoi.mucDo
                          ? item.cauHoi.mucDo.tenMucDo
                          : ""
                      }}
                    </template>
                    <template v-slot:item.cauHoi="{ item }">
                      <v-btn text color="blue lighten-1">{{
                        language.hienThi
                      }}</v-btn>
                      <!-- <span class="modal-tencauhoi" v-html="item.cauHoi.tenCauHoi"></span> -->
                    </template>
                  </v-data-table>
                </v-card>
              </template>
            </v-col>
            <template v-if="isUpdate">
              <v-col cols="12" class="pt-1 pb-0">
                <div class="d-flex align-center my-2">
                  <span class="q-input-label">{{
                    language.danhSachCauHoiHienTai
                  }}</span>
                </div>
                <v-card flat>
                  <v-data-table
                    :loading="loading"
                    :items="dsCauHoi"
                    :items-per-page="5"
                    :headers="tableHeaderTuyChinh"
                  >
                    <template v-slot:item.daoDapAn="{ item }">
                      <v-icon color="blue lighten-1">
                        {{
                          item.daoDapAn
                            ? "mdi-checkbox-marked"
                            : "mdi-checkbox-blank-outline"
                        }}
                      </v-icon>
                    </template>
                    <template v-slot:item.tenDang="{ item }">
                      {{
                        item.cauHoi && item.cauHoi.dangCauHoi
                          ? item.cauHoi.dangCauHoi.tenDangCauHoi
                          : ""
                      }}
                    </template>
                    <template v-slot:item.khoCauHoi="{ item }">
                      {{
                        item.cauHoi && item.cauHoi.khoCauHoi
                          ? item.cauHoi.khoCauHoi.tenKhoCauHoi
                          : ""
                      }}
                    </template>
                    <template v-slot:item.mucDo="{ item }">
                      {{
                        item.cauHoi && item.cauHoi.mucDo
                          ? item.cauHoi.mucDo.tenMucDo
                          : ""
                      }}
                    </template>
                    <template v-slot:item.cauHoi="{ item }">
                      <v-btn text color="blue lighten-1">{{
                        language.hienThi
                      }}</v-btn>
                      <!-- <span class="modal-tencauhoi" v-html="item.cauHoi.tenCauHoi"></span> -->
                    </template>
                  </v-data-table>
                </v-card>
              </v-col>
            </template>
            <v-col cols="12">
              <v-expansion-panels focusable class="mt-2 rounded-lg">
                <v-expansion-panel>
                  <v-expansion-panel-header class="px-4"
                    >SEO</v-expansion-panel-header
                  >
                  <v-expansion-panel-content class="pt-4">
                    <v-row>
                      <v-col cols="12" class="py-0 px-2">
                        <span class="q-input-label">Meta title</span>
                        <v-text-field
                          v-model="deThi.metaTitle"
                          data-vv-scope="frmAddEdit"
                          :error-messages="
                            errors.collect('Meta title', 'frmAddEdit')
                          "
                          v-validate="''"
                          data-vv-name="Meta title"
                          solo
                          flat
                          counter
                          clearable
                          maxlength="120"
                          class="mt-0"
                        ></v-text-field>
                      </v-col>
                      <v-col cols="12" class="py-0 px-2">
                        <span class="q-input-label">Meta Url</span>
                        <v-text-field
                          v-model="metaUrl"
                          data-vv-scope="frmAddEdit"
                          :error-messages="
                            errors.collect('Meta Url', 'frmAddEdit')
                          "
                          v-validate="''"
                          data-vv-name="Meta Url"
                          solo
                          flat
                          counter
                          readonly
                          maxlength="180"
                          class="mt-0"
                        ></v-text-field>
                      </v-col>
                      <v-col cols="12" class="py-0 px-2 mb-2">
                        <span class="q-input-label">{{
                          language.seoMeta
                        }}</span>
                        <v-choose-file
                          v-model="deThi.metaImage"
                          maxlength="250"
                          type="image"
                          :error-messages="
                            errors.collect('Meta Image', 'frmAddEdit')
                          "
                          :basePath="'images/bai-viet'"
                          v-validate="''"
                          data-vv-scope="frmAddEdit"
                          data-vv-name="Meta Image"
                          hide-details
                          append-outer-icon="add_photo_alternate"
                          clearable
                          solo
                          flat
                          class="datepicker-input mb-3"
                        ></v-choose-file>
                      </v-col>
                      <v-col cols="12" class="py-0 px-2">
                        <span class="q-input-label">Meta description</span>
                        <v-textarea
                          rows="1"
                          auto-grow
                          v-model="deThi.metaDescription"
                          counter
                          clearable
                          maxlength="250"
                          solo
                          flat
                          class="mt-0 custom-textarea"
                        ></v-textarea>
                      </v-col>
                      <v-col cols="12" class="py-0 px-2">
                        <span class="q-input-label">Meta robots</span>
                        <v-textarea
                          rows="1"
                          auto-grow
                          v-model="deThi.metaRobots"
                          counter
                          clearable
                          maxlength="250"
                          solo
                          flat
                          class="mt-0 custom-textarea"
                        ></v-textarea>
                      </v-col>
                    </v-row>
                  </v-expansion-panel-content>
                </v-expansion-panel>
              </v-expansion-panels>
            </v-col>
          </v-row>
        </v-form>
      </v-card-text>
      <v-divider class="grey lighten-2 mt-4"></v-divider>
      <v-card-actions class="px-5 py-4 d-flex align-center">
        <template v-if="!isUpdate">
          <v-btn
            class="elevation-0 px-3"
            :loading="loading"
            outlined
            text
            color="#292929"
            @click="save(false)"
            :disabled="isXuatBan"
            >{{ language.luuNhap }}</v-btn
          >
          <v-btn
            class="elevation-0 px-3"
            :loading="loading"
            outlined
            text
            color="#292929"
            @click="clearDeThi"
            :disabled="isXuatBan"
            >Clear</v-btn
          >
          <v-spacer></v-spacer>
          <v-btn
            :loading="loading"
            dark
            class="bg-gradient--lightblue px-4 elevation-0"
            @click="save(true)"
            >{{ language.xuatBan }}</v-btn
          >
        </template>
        <template v-else>
          <v-btn
            v-if="isLuuNhap && onUpdateDeThiWithPTT12"
            class="elevation-0 px-3"
            :loading="loading"
            outlined
            text
            color="#292929"
            @click="dialogConfirmUpdateDeThi = true"
            :disabled="isXuatBan"
            >{{ language.capNhat }}</v-btn
          >
          <v-btn
            v-else-if="isLuuNhap && !onUpdateDeThiWithPTT12"
            class="elevation-0 px-3"
            :loading="loading"
            outlined
            text
            color="#292929"
            @click="save(false)"
            :disabled="isXuatBan"
            >{{ language.capNhat }}</v-btn
          >
          <v-btn
            v-else-if="!isLuuNhap"
            class="elevation-0 px-3"
            :loading="loading"
            outlined
            text
            color="#292929"
            @click="updateXuatBan(false)"
            :disabled="isXuatBan"
            >{{ language.capNhat }}</v-btn
          >
          <v-spacer></v-spacer>
          <template v-if="isLuuNhap">
            <v-btn
              :loading="loading"
              dark
              class="bg-gradient--lightblue px-4 elevation-0"
              @click="updateXuatBan(true)"
              >{{ language.xuatBan }}</v-btn
            >
          </template>
          <template v-else>
            <v-btn
              v-if="isXuatBan"
              :loading="loading"
              dark
              class="bg-gradient--lightblue px-4 elevation-0"
              @click="goXuatBan()"
              >{{ language.goXuatBan }}</v-btn
            >
            <v-btn
              v-else
              :loading="loading"
              dark
              class="bg-gradient--lightblue px-4 elevation-0"
              @click="updateXuatBan(true)"
              >{{ language.xuatBan }}</v-btn
            >
          </template>
        </template>
      </v-card-actions>
    </v-card>
    <modal-add-edit-cau-hoi-in-de-thi
      ref="modalAddEditCauHoiInDeThi"
      @added="onCauHoiAdded"
      @updated="onCauHoiUpdated"
    ></modal-add-edit-cau-hoi-in-de-thi>
    <modal-add-edit-cau-hinh-do-kho
      ref="modalAddEditCauHinhDoKho"
      @added="onDoKhoAdded"
      @updated="onDoKhoUpdated"
    ></modal-add-edit-cau-hinh-do-kho>
    <v-dialog v-model="dialogConfirmDeleteCauHoiKS" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteCauHoiKS = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteCauHoiDeThi"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmDeleteDoKho" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmDeleteDoKho = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="deleteDoKho"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogConfirmUpdateDeThi" max-width="350">
      <v-card>
        <v-card-title class="headline">{{
          language.xacNhanCapNhat
        }}</v-card-title>
        <v-card-text style="color: #050505; font-size: 16px">
          {{ language.des }}
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn @click.native="dialogConfirmUpdateDeThi = false" text>{{
            language.huy
          }}</v-btn>
          <v-btn
            :loading="loading"
            color="red darken-1"
            text
            @click="save(false)"
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-dialog>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import ModalAddEditCauHoiInDeThi from "./ModalAddEditCauHoiInDeThi.vue";
import ModalAddEditCauHinhDoKho from "./ModalAddEditCauHinhDoKho.vue";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { LinhVucThiDTO } from "@/models/TestOnline/LinhVucThiDTO";
import { CauHoiDTO } from "@/models/TestOnline/CauHoiDTO";
import { KhoCauHoiDTO } from "@/models/TestOnline/KhoCauHoiDTO";
import { CauHinhDoKhoDTO } from "@/models/TestOnline/CauHinhDoKhoDTO";
import { MucDoDTO } from "@/models/TestOnline/MucDoDTO";
import KhoCauHoiApi, { GetKhoCauHoiParams } from "@/apiResources/KhoCauHoiApi";
import LinhVucThiApi, {
  GetLinhVucThiParams,
} from "@/apiResources/LinhVucThiApi";
import DeThiApi, { GetDeThiParams } from "@/apiResources/DeThiApi";
import CauHoiApi, { GetCauHoiParams } from "@/apiResources/CauHoiApi";
import MucDoApi, { GetMucDoParams } from "@/apiResources/MucDoApi";
import HienThiDeThiApi from "@/apiResources/HienThiDeThiApi";
import KhoaHocApi from "@/apiResources/KhoaHocApi";
import ChiTietDeThiApi from "@/apiResources/ChiTietDeThiApi";
import moment from "moment";
import { HienThiDeThiDTO } from "@/models/TestOnline/HienThiDeThiDTO";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { ChiTietDeThiDTO } from "@/models/TestOnline/ChiTietDeThiDTO";
import { NguonDeThiDTO } from "@/models/TestOnline/NguonDeThiDTO";
import { TrangThaiDeThi } from "@/models/TestOnline/TrangThaiDeThi";
import VChooseFile from "@/components/Commons/VChooseFile/VChooseFile.vue";

export default Vue.extend({
  components: {
    ModalAddEditCauHoiInDeThi,
    ModalAddEditCauHinhDoKho,
    VChooseFile,
  },
  data() {
    return {
      language: this.$store.state.language().component.modalAddEditDeThi,
      deThi: {} as DeThiDTO,
      isUpdate: false,
      dialog: false,
      loading: false,
      tableHeaderNgauNhien: [
        {
          text: this.$store.state.language().component.modalAddEditDeThi.mucDo,
          value: "mucDo.tenMucDo",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi.diem,
          value: "diem",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .soLuongCau,
          value: "soLuongCauHoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .daoDapAn,
          value: "daoDapAn",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
      ],
      tableHeaderTuyChinh: [
        {
          text: this.$store.state.language().component.modalAddEditDeThi.stt,
          value: "thuTu",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .tenCauHoi,
          value: "cauHoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi.kyHieu,
          value: "cauHoi.kyHieu",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .thuocKho,
          value: "khoCauHoi",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi.mucDo,
          value: "mucDo",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi.dang,
          value: "tenDang",
          align: "center",
          sortable: false,
        },

        {
          text: this.$store.state.language().component.modalAddEditDeThi.diem,
          value: "diemToiDa",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .daoDapAn,
          value: "daoDapAn",
          align: "center",
          sortable: false,
        },
        {
          text: this.$store.state.language().component.modalAddEditDeThi
            .thaoTac,
          value: "thaotac",
          align: "center",
          sortable: false,
        },
      ],
      dsCauHinhDoKho: [] as CauHinhDoKhoDTO[],
      dsKhoCauHoi: [] as KhoCauHoiDTO[],
      dsKhoCauHoiIdSelected: [] as any[],
      dsCauHoi: [] as any[],
      dsLinhVucThi: [] as LinhVucThiDTO[],
      dsDeThi: [] as DeThiDTO[],
      dsKhoaHoc: [] as KhoaHocDTO[],
      dsKhoaHocIdSelected: [] as any[],
      dialogConfirmDeleteCauHoiKS: false,
      dialogConfirmDeleteDoKho: false,
      dialogConfirmUpdateDeThi: false,
      cauHoiKSSelected: {} as ChiTietDeThiDTO,
      doKhoSelected: {} as CauHinhDoKhoDTO,
      deThiIdCopy: 0 as number,
      HOST_NAME: "https://insight.lotusacademy.edu.vn",
    };
  },
  created() {},
  computed: {
    validateSoCauHoi(): any {
      if (this.deThi && this.deThi.soCau) {
        if (this.deThi.phuongThucTao === 1) return true;
        else if (this.deThi.phuongThucTao === 2) {
          let soCauDuKien = this.dsCauHinhDoKho.reduce((accumulator, doKho) => {
            return accumulator + doKho.soLuongCauHoi;
          }, 0);
          if (soCauDuKien === this.deThi.soCau) return true;
          else return false;
        } else if (this.deThi.phuongThucTao === 3) {
          if (this.dsCauHoi.length === this.deThi.soCau) return true;
          else return false;
        }
      }
      return false;
    },
    getError(): any {
      if (this.deThi && this.deThi.soCau) {
        if (this.deThi.phuongThucTao === 2) {
          if (this.dsCauHinhDoKho.length !== 0) {
            let soCauDuKien = this.dsCauHinhDoKho.reduce(
              (accumulator, doKho) => {
                return accumulator + doKho.soLuongCauHoi;
              },
              0
            );
            if (soCauDuKien > this.deThi.soCau) return this.language.thatBai1;
            else if (soCauDuKien < this.deThi.soCau)
              return this.language.thatBai2;
          } else return this.language.thatBai3;
        } else if (this.deThi.phuongThucTao === 3) {
          if (this.dsCauHoi.length === 0) return this.language.thatBai4;
          else {
            if (this.dsCauHoi.length > this.deThi.soCau)
              return this.language.thatBai5;
            else if (this.dsCauHoi.length < this.deThi.soCau)
              return this.language.thatBai6;
          }
        }
      }
    },
    isXuatBan(): any {
      if (this.isUpdate) {
        return (
          this.deThi.isActive &&
          this.deThi.trangThaiXuatBan === TrangThaiDeThi.DA_XUAT_BAN
        );
      } else return false;
    },
    isLuuNhap(): any {
      if (!this.isUpdate) return false;
      return (
        !this.deThi.isActive &&
        this.deThi.trangThaiXuatBan === TrangThaiDeThi.LUU_NHAP
      );
    },
    daTungXuatBan(): any {
      if (!this.isUpdate) return false;
      return this.deThi.trangThaiXuatBan !== TrangThaiDeThi.LUU_NHAP;
    },
    onUpdateDeThiWithPTT12(): any {
      if (this.isUpdate) {
        return this.deThi.phuongThucTao === 1 || this.deThi.phuongThucTao === 2;
      }
    },
    metaUrl(): string {
      return (
        this.HOST_NAME +
        "/test-online/" +
        this.$commonFunctions.toFriendlyUrl(this.deThi.metaTitle)
      );
    },
  },
  methods: {
    hide() {
      this.dialog = false;
    },
    show(isUpdate: boolean, deThiId: number): void {
      this.$validator.errors.clear();
      this.isUpdate = isUpdate;
      this.getKhoCauHoi();
      this.getLinhVucThi();
      this.getDeThi();
      this.getKhoaHoc();
      if (isUpdate) {
        this.getThongTinCaiDatDeThi(deThiId);
      } else {
        this.deThiIdCopy = 0;
        this.deThi = {
          phuongThucTao: 1,
          isShowPublic: true,
          baoNgayKetQua: true,
        } as DeThiDTO;
        this.dsKhoCauHoiIdSelected = [];
        this.dsKhoaHocIdSelected = [];
        this.dsCauHinhDoKho = [];
        this.dsCauHoi = [];
      }
      this.dialog = true;
    },
    getKhoCauHoi(): void {
      KhoCauHoiApi.getKhoCauHoi({})
        .then((res) => {
          this.dsKhoCauHoi = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai7);
        });
    },
    getLinhVucThi(): void {
      LinhVucThiApi.getLinhVucThi({ itemsPerPage: -1 })
        .then((res) => {
          this.dsLinhVucThi = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai8);
        });
    },
    getDeThi(): void {
      DeThiApi.getDeThi({})
        .then((res) => {
          this.dsDeThi = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai9);
        });
    },
    getThongTinCaiDatDeThi(deThiId: number): void {
      DeThiApi.getThongTinCaiDatDeThi(deThiId)
        .then((res) => {
          this.deThi = res;
          if (res.nguonDeThi) {
            this.dsKhoCauHoiIdSelected = res.nguonDeThi.map(
              (x) => x.khoCauHoiId
            );
          }
          if (!res.isShowPublic && res.hienThiDeThi) {
            this.dsKhoaHocIdSelected = res.hienThiDeThi.map((x) => x.khoaHocId);
          }
          if (res.cauHinhDoKho) {
            this.dsCauHinhDoKho = res.cauHinhDoKho;
          }
          this.getChiTietDeThi(res.id);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai10);
        });
    },
    copyThongTinCaiDat(deThiId: number): void {
      DeThiApi.getThongTinCaiDatDeThi(deThiId)
        .then((res) => {
          this.deThi.tenDeThi = res.tenDeThi;
          this.deThi.linhVucThiId = res.linhVucThiId;
          this.deThi.moTa = res.moTa;
          this.deThi.thoiGianHieuLuc = res.thoiGianHieuLuc;
          this.deThi.isShowPublic = res.isShowPublic;
          this.deThi.soCau = res.soCau;
          this.deThi.thoiGianLamBai = res.thoiGianLamBai;
          this.deThi.laVoHanHieuLuc = res.laVoHanHieuLuc;
          this.deThi.phuongThucTao = res.phuongThucTao;
          this.deThi.baoNgayKetQua = res.baoNgayKetQua;
          if (res.nguonDeThi) {
            this.dsKhoCauHoiIdSelected = res.nguonDeThi.map(
              (x) => x.khoCauHoiId
            );
          }
          if (!res.isShowPublic && res.hienThiDeThi) {
            this.dsKhoaHocIdSelected = res.hienThiDeThi.map((x) => x.khoaHocId);
          }
          if (res.phuongThucTao === 2) {
            this.dsCauHinhDoKho = res.cauHinhDoKho.map((x) => {
              x.id = null as any;
              x.deThiId = null as any;
              return x;
            });
          }
          if (res.phuongThucTao === 3) {
            this.getChiTietDeThi(res.id);
          }
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai11);
        });
    },
    getChiTietDeThi(deThiId: number) {
      ChiTietDeThiApi.getChiTietDeThi({
        deThiId: deThiId,
        itemsPerPage: -1,
      })
        .then((res) => {
          this.dsCauHoi = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai12);
        });
    },
    getKhoaHoc(): void {
      KhoaHocApi.getKhoaHoc({})
        .then((res) => {
          this.dsKhoaHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai13);
        });
    },
    save(isXuatBan: boolean): void {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          this.deThi.metaUrl = this.metaUrl;
          if (this.validateSoCauHoi) {
            // debugger;
            this.loading = true;
            this.deThi.nguonDeThi = this.deThi.nguonDeThi || [];
            this.dsKhoCauHoiIdSelected.forEach((x: any) => {
              if (
                this.deThi.nguonDeThi.findIndex(
                  (y: any) => y.khoCauHoiId === x
                ) === -1
              ) {
                let nguonDeThi = {
                  khoCauHoiId: x,
                } as NguonDeThiDTO;
                this.deThi.nguonDeThi.push(nguonDeThi);
              }
            });
            if (!this.deThi.isShowPublic) {
              this.deThi.hienThiDeThi = [];
              this.dsKhoaHocIdSelected.forEach((x: any) => {
                let hienThiDeThi = {
                  khoaHocId: x,
                } as HienThiDeThiDTO;
                this.deThi.hienThiDeThi.push(hienThiDeThi);
              });
            } else this.deThi.hienThiDeThi = null as any;
            if (this.deThi.phuongThucTao === 2) {
              this.deThi.cauHinhDoKho = this.dsCauHinhDoKho;
            }
            if (this.deThi.phuongThucTao === 3) {
              this.deThi.chiTietDeThi = this.dsCauHoi;
            }
            if (this.isUpdate) {
              DeThiApi.updateDeThi(this.deThi.id, this.deThi)
                .then((res) => {
                  this.loading = false;
                  this.$snotify.success(this.language.thatBai14);
                  this.dialog = false;
                  this.$emit("updated");
                })
                .catch((err) => {
                  if (err.response && err.response.data) {
                    this.$snotify.error(err.response.data.join(";"));
                  } else {
                    this.$snotify.error(this.language.thatBai15);
                  }
                  this.loading = false;
                });
            } else {
              if (isXuatBan) {
                DeThiApi.xuatBanDeThi(this.deThi)
                  .then((res) => {
                    this.loading = false;
                    this.$snotify.success(this.language.thatBai16);
                    this.dialog = false;
                    this.$emit("updated");
                  })
                  .catch((err) => {
                    if (err.response && err.response.data) {
                      this.$snotify.error(err.response.data.join(";"));
                    } else {
                      this.$snotify.error(this.language.thatBai17);
                    }
                    this.loading = false;
                  });
              } else {
                DeThiApi.luuNhapDeThi(this.deThi)
                  .then((res) => {
                    this.loading = false;
                    this.$snotify.success(this.language.thatBai18);
                    this.dialog = false;
                    this.$emit("updated");
                  })
                  .catch((err) => {
                    if (err.response && err.response.data) {
                      this.$snotify.error(err.response.data.join(";"));
                    } else {
                      this.$snotify.error(this.language.thatBai19);
                    }
                    this.loading = false;
                  });
              }
            }
          } else this.$snotify.error(this.getError);
        } else {
          this.$snotify.error(this.language.thatBai20);
        }
      });
    },
    clearDeThi() {
      this.deThi = {} as DeThiDTO;
      this.deThiIdCopy = 0;
      this.dsKhoaHocIdSelected = [];
      this.dsKhoCauHoiIdSelected = [];
      this.dsCauHinhDoKho = [];
      this.dsCauHoi = [];
    },
    updateXuatBan(isXuatBan: boolean) {
      this.$validator.validateAll("frmAddEdit").then((res) => {
        if (res) {
          if (this.validateSoCauHoi) {
            // debugger;
            this.deThi.metaUrl = this.metaUrl;
            if (!this.deThi.isShowPublic) {
              this.deThi.hienThiDeThi = [];
              this.dsKhoaHocIdSelected.forEach((x: any) => {
                let hienThiDeThi = {
                  khoaHocId: x,
                } as HienThiDeThiDTO;
                this.deThi.hienThiDeThi.push(hienThiDeThi);
              });
            } else this.deThi.hienThiDeThi = null as any;
            if (isXuatBan) {
              this.deThi.isActive = true;
              this.deThi.trangThaiXuatBan = TrangThaiDeThi.DA_XUAT_BAN;
            } else {
              this.deThi.isActive = false;
              this.deThi.trangThaiXuatBan = TrangThaiDeThi.CHUA_XUAT_BAN;
            }
            DeThiApi.updateDeThi(this.deThi.id, this.deThi)
              .then((res) => {
                this.deThi.isActive = res.isActive;
                this.deThi.trangThaiXuatBan = res.trangThaiXuatBan;
                this.loading = false;
                this.$snotify.success(this.language.thatBai21);
                this.dialog = false;
                this.$emit("updated");
              })
              .catch((err) => {
                if (err.response && err.response.data) {
                  this.$snotify.error(err.response.data.join(";"));
                } else {
                  this.$snotify.error(this.language.thatBai22);
                }
                this.loading = false;
              });
          } else this.$snotify.error(this.getError);
        } else {
          this.$snotify.error(this.language.thatBai23);
        }
      });
    },
    goXuatBan() {
      this.loading = true;
      this.deThi.isActive = false;
      this.deThi.trangThaiXuatBan = TrangThaiDeThi.CHUA_XUAT_BAN;
      DeThiApi.updateDeThi(this.deThi.id, this.deThi)
        .then((res) => {
          this.deThi.isActive = res.isActive;
          this.deThi.trangThaiXuatBan = res.trangThaiXuatBan;
          this.loading = false;
          this.$snotify.success(this.language.thatBai24);
          this.dialog = false;
          this.$emit("updated");
        })
        .catch((err) => {
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai25);
          }
          this.loading = false;
        });
    },
    showModalThemSuaCauHoi(isUpdate: boolean, chiTietDeThi: ChiTietDeThiDTO) {
      let index = this.dsCauHoi.indexOf(chiTietDeThi);
      (this.$refs.modalAddEditCauHoiInDeThi as any).show(
        isUpdate,
        chiTietDeThi,
        index
      );
    },
    showModalThemSuaDoKho(isUpdate: boolean, doKho: CauHinhDoKhoDTO) {
      let index = this.dsCauHinhDoKho.indexOf(doKho);
      (this.$refs.modalAddEditCauHinhDoKho as any).show(isUpdate, doKho, index);
    },
    updateThuTu() {
      this.dsCauHoi.map((x: ChiTietDeThiDTO, index) => {
        x.thuTu = index + 1;
        return x;
      });
    },
    onCauHoiAdded(chiTietDeThi: any) {
      if (
        this.dsCauHoi.findIndex((x) => x.cauHoiId === chiTietDeThi.cauHoiId) ===
        -1
      ) {
        let soCauDuKien = this.dsCauHoi.length + 1;
        if (this.deThi && this.deThi.soCau) {
          if (soCauDuKien <= this.deThi.soCau) this.dsCauHoi.push(chiTietDeThi);
          else
            this.$snotify.error(
             this.language.thatBai26
            );
        } else this.$snotify.error(this.language.thatBai27);
      } else this.$snotify.error(this.language.thatBai28);
      this.updateThuTu();
    },
    onCauHoiUpdated(chiTietDeThi: any, index: number) {
      if (
        this.dsCauHoi.findIndex((x) => x.cauHoiId === chiTietDeThi.cauHoiId) ===
        -1
      ) {
        Vue.set(this.dsCauHoi, index, chiTietDeThi);
      } else this.$snotify.error(this.language.thatBai29);
    },
    confirmDeleteCauHoiDeThi(cauHoiKs: any): void {
      this.dialogConfirmDeleteCauHoiKS = true;
      this.cauHoiKSSelected = cauHoiKs;
    },
    deleteCauHoiDeThi(): void {
      let index = this.dsCauHoi.indexOf(this.cauHoiKSSelected);
      this.dsCauHoi.splice(index, 1);
      this.updateThuTu();
      this.dialogConfirmDeleteCauHoiKS = false;
    },
    onDoKhoAdded(doKho: any) {
      if (
        this.dsCauHinhDoKho.findIndex((x) => x.mucDoId === doKho.mucDoId) === -1
      ) {
        let soCauDuKien =
          this.dsCauHinhDoKho.reduce((accumulator, doKho) => {
            return accumulator + doKho.soLuongCauHoi;
          }, 0) + doKho.soLuongCauHoi;
        if (this.deThi && this.deThi.soCau) {
          if (soCauDuKien <= this.deThi.soCau) this.dsCauHinhDoKho.push(doKho);
          else
            this.$snotify.error(
             this.language.thatBai30
            );
        } else this.$snotify.error(this.language.thatBai31);
      } else this.$snotify.error(this.language.thatBai32);
    },
    onDoKhoUpdated(doKho: any, index: number) {
      let doKhoOld = this.dsCauHinhDoKho[index];
      Vue.set(this.dsCauHinhDoKho, index, doKho);
      let soCauDuKien = this.dsCauHinhDoKho.reduce((accumulator, doKho) => {
        return accumulator + doKho.soLuongCauHoi;
      }, 0);
      if (this.deThi && this.deThi.soCau) {
        if (soCauDuKien > this.deThi.soCau) {
          this.$snotify.error(
           this.language.thatBai33
          );
          Vue.set(this.dsCauHinhDoKho, index, doKhoOld);
        }
      } else this.$snotify.error(this.language.thatBai34);
    },
    confirmDeleteDoKho(doKho: any): void {
      this.dialogConfirmDeleteDoKho = true;
      this.doKhoSelected = doKho;
    },
    deleteDoKho(): void {
      let index = this.dsCauHinhDoKho.indexOf(this.doKhoSelected);
      this.dsCauHinhDoKho.splice(index, 1);
      this.dialogConfirmDeleteDoKho = false;
    },
  },
});
</script>
<style>
.q-form .v-label {
  color: #292929 !important;
}
</style>
