<template>
  <v-container class="pa-0 trang-tintuc">
    <v-row no-gutters>
      <v-col cols="12" md="9" xl="8">
        <v-container class="pa-0">
          <v-row no-gutters>
            <v-col
              cols="12"
              md="8"
              class="mt-2 mt-md-3 pl-md-10 px-0 px-md-2 py-0"
              id="divBaiViet"
            >
              <!-- Thông báo hiển thị trên đt -->
              <v-col cols="12" class="d-flex d-md-none pa-0">
                <v-card width="500" class="mt-0 mx-auto" flat outlined>
                  <v-card-title class="px-3 py-0" style="font-size: 14px"
                    >{language.thongBao}
                  </v-card-title>
                  <v-divider></v-divider>
                  <template v-if="dsThongBao.length !== 0">
                    <v-card
                      flat
                      v-for="(thongBao, iThongBao) in dsThongBao"
                      :key="iThongBao"
                    >
                      <v-divider
                        v-if="iThongBao != 0"
                        class="mx-3 grey lighten-2"
                      ></v-divider>
                      <v-card-text
                        class="py-2 px-3 d-flex"
                        v-if="iThongBao < 5"
                      >
                        <a
                          @click="showModalChiTietTin(thongBao)"
                          v-if="thongBao.tieuDe != null"
                          class="a-baiViet pt-0 pb-0 px-0 mb-0 d-flex align-center"
                          >{{ thongBao.tieuDe }}</a
                        >
                        <template v-if="!laHocVien">
                          <v-spacer></v-spacer>
                          <v-menu bottom left transition="slide-y-transition">
                            <template v-slot:activator="{ on }">
                              <v-btn
                                light
                                icon
                                v-on="on"
                                class="d-flex align-center"
                              >
                                <v-icon>mdi-dots-horizontal</v-icon>
                              </v-btn>
                            </template>

                            <v-list>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="
                                  showModalTaoBaiViet(true, thongBao, iThongBao)
                                "
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.chinhSua
                                }}</v-list-item-title>
                              </v-list-item>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="confirmDelete(thongBao)"
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.xoa
                                }}</v-list-item-title>
                              </v-list-item>
                            </v-list>
                          </v-menu>
                        </template>
                      </v-card-text>
                    </v-card>
                  </template>
                  <template v-else>
                    <v-card-text class="py-2 px-3">
                      <p style="font-size: 14px" class="pt-0 pb-2 px-0 mb-0">
                        {{ language.chuaCoThongBao }}
                      </p>
                    </v-card-text>
                  </template>
                </v-card>
              </v-col>
              <v-col cols="12" class="d-flex d-md-none pa-0 mt-2 mt-md-3">
                <v-card width="500" flat outlined class="mx-auto">
                  <v-card-title class="px-3 py-0" style="font-size: 14px">{{
                    language.dangChuY
                  }}</v-card-title>
                  <v-divider></v-divider>
                  <v-card flat v-for="(item, i) in dsThongTinNoiBat" :key="i">
                    <v-divider
                      v-if="i != 0"
                      class="grey lighten-2 mx-3"
                    ></v-divider>
                    <v-card-title class="pa-0">
                      <v-list-item class="grow px-3">
                        <v-list-item-avatar size="38" class="mr-2 avaBinhLuan">
                          <v-img
                            :src="
                              item.hocVien && item.hocVien.linkAnhCaNhan
                                ? HOST +
                                  '/api/fileupload/download/' +
                                  item.hocVien.linkAnhCaNhan
                                : '/static/img/default-avatar.png'
                            "
                          ></v-img>
                        </v-list-item-avatar>

                        <v-list-item-content>
                          <v-list-item-title class="titleContent">{{
                            item.hocVien
                              ? item.hocVien.hoTen
                              : language.nguoiDung
                          }}</v-list-item-title>
                        </v-list-item-content>
                        <template v-if="!laHocVien">
                          <v-spacer></v-spacer>
                          <v-menu bottom left transition="slide-y-transition">
                            <template v-slot:activator="{ on }">
                              <v-btn light icon v-on="on">
                                <v-icon>mdi-dots-horizontal</v-icon>
                              </v-btn>
                            </template>

                            <v-list>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="showModalTaoBaiViet(true, item, i)"
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.chinhSua
                                }}</v-list-item-title>
                              </v-list-item>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="confirmDelete(item)"
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.xoa
                                }}</v-list-item-title>
                              </v-list-item>
                            </v-list>
                          </v-menu>
                        </template>
                      </v-list-item>
                    </v-card-title>
                    <v-card-text class="pt-0 pb-2 px-3">
                      <a
                        @click="showModalChiTietTin(item)"
                        v-if="item.tieuDe != null"
                        class="a-baiViet pt-0 pb-0 px-0 mb-0"
                        >{{ item.tieuDe }}</a
                      >
                    </v-card-text>
                  </v-card>
                </v-card>
              </v-col>
              <!-- Phần thông tin học tập -->
              <v-col
                v-if="laHocVien"
                cols="12"
                class="d-flex d-md-none pa-0 mt-2 mt-md-3"
              >
                <v-card width="500" class="mt-0 mx-auto" flat outlined>
                  <v-card-title class="px-3 py-0" style="font-size: 14px">{{
                    language.thongTinHocTap
                  }}</v-card-title>
                  <v-divider></v-divider>
                  <v-card-text class="pa-3">
                    <b>{{ language.thoiGianDaHoc }}</b
                    >:
                    <span class="primary--text"
                      >{{
                        thongTinHocTap.thoiGianDaHoc
                          ? Math.round(
                              thongTinHocTap.thoiGianDaHoc.totalDays / 7
                            )
                          : 0
                      }}
                      {{ language.tuan }}</span
                    >
                    <br />
                    <b>{{ language.soBuoiDaThamGia }}</b
                    >:
                    <span class="primary--text"
                      >{{ thongTinHocTap.soBuoiDaHoc }}
                      {{ language.slot }}</span
                    >
                    <br />
                    <b>{{ language.soBuoiNghi }}</b
                    >:
                    <span class="primary--text"
                      >{{ thongTinHocTap.soBuoiNghi }} {{ language.slot }}</span
                    >
                    <br />
                    <b>{{ language.soBaiTapDaLam }}</b
                    >:
                    <span class="primary--text"
                      >{{ thongTinHocTap.soBaiTapDaLam }}
                      {{ language.bai }}</span
                    >
                    <br />
                    <b>{{ language.monHocHienTai }}</b
                    >:
                    <span class="primary--text">{{
                      thongTinHocTap.tenMonHocHienTai
                    }}</span>
                    <br />
                  </v-card-text>
                </v-card>
              </v-col>
              <!-- End Phần thông tin học tập -->
              <!-- End Thông báo hiển thị trên đt -->

              <!-- Phần bài viết -->
              <template v-if="loadingBaiViet">
                <v-card width="500" flat outlined class="mx-auto cardLoading">
                  <v-skeleton-loader
                    type="list-item-avatar-two-line, image, article"
                  ></v-skeleton-loader>
                </v-card>
              </template>
              <template v-else>
                <v-card
                  v-if="notFound"
                  flat
                  outlined
                  class="mx-auto d-flex justify-center align-center"
                  width="500"
                  height="150"
                >
                  <v-card-text class="d-flex align-center">
                    <v-icon left size="56">mdi-emoticon-sad-outline</v-icon>
                    <span style="font-size: 30px">{{
                      language.khongTimThayBaiViet
                    }}</span>
                  </v-card-text>
                </v-card>
                <v-card v-else flat outlined class="mx-auto" width="500">
                  <v-card-title class="pa-0">
                    <v-list-item class="grow px-3" style="margin-top: 2px">
                      <v-list-item-avatar size="44" class="mr-2 avaBinhLuan">
                        <v-img
                          :src="
                            item.hocVien && item.hocVien.linkAnhCaNhan
                              ? HOST +
                                '/api/fileupload/download/' +
                                item.hocVien.linkAnhCaNhan
                              : '/static/img/default-avatar.png'
                          "
                        ></v-img>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <router-link
                          v-if="item.hocVien"
                          class="mb-0 a-creatorContent"
                          :to="`/profile/${item.hocVien.account}`"
                        >
                          <v-list-item-title class="titleContent">{{
                            item.hocVien.hoTen
                          }}</v-list-item-title>
                        </router-link>

                        <v-list-item-subtitle class="subtitleContent">
                          {{
                            item.ngayDang != null ? dateDiff(item.ngayDang) : ""
                          }}
                          ·
                          <span>
                            <v-icon small style="margin-bottom: 3px">{{
                              item.laThongBao
                                ? "notifications"
                                : item.mucThongTin.icon
                            }}</v-icon>
                          </span>
                          ·
                          <router-link
                            style="color: #616770; text-decoration: none"
                            :to="`/bangtin/${item.mucThongTinId}`"
                            >{{ " " + item.mucThongTin.tenMuc }}</router-link
                          >
                        </v-list-item-subtitle>
                      </v-list-item-content>
                      <template v-if="showBtnEditBaiVietCuaHocVien(item)">
                        <v-menu bottom left transition="slide-y-transition">
                          <template v-slot:activator="{ on }">
                            <v-btn light icon v-on="on">
                              <v-icon>mdi-dots-horizontal</v-icon>
                            </v-btn>
                          </template>

                          <v-list>
                            <v-list-item
                              class="itemMenuEdit"
                              @click="showModalTaoBaiViet(true, item, -1)"
                            >
                              <v-list-item-title class="titleMenu">{{
                                language.chinhSua
                              }}</v-list-item-title>
                            </v-list-item>
                            <v-list-item
                              class="itemMenuEdit"
                              @click="confirmDelete(item)"
                            >
                              <v-list-item-title class="titleMenu">{{
                                language.xoa
                              }}</v-list-item-title>
                            </v-list-item>
                          </v-list>
                        </v-menu>
                      </template>
                    </v-list-item>
                  </v-card-title>
                  <v-card-text class="py-1 px-3">
                    <p
                      v-if="item.tieuDe"
                      class="py-0 mb-2 px-0 mb-0 tieude-baiviet d-flex align-center"
                    >
                      {{ item.tieuDe ? item.tieuDe : "" }}
                    </p>
                    <div>
                      <p class="noidung-baiviet" v-html="item.noiDung"></p>
                    </div>
                  </v-card-text>
                  <v-card-text v-if="item.metaImage" class="pa-0">
                    <a @click="showModalChiTietTin(item)">
                      <v-img
                        class="showAnh"
                        :src="
                          HOST + '/api/fileupload/download/' + item.metaImage
                        "
                      >
                        <!-- <v-row align="end" class="lightbox white--text px-3 py-0 fill-height">
                        <v-col cols="8" class="imgTitle">
                          <div style="font-size:18px">{{item.tieuDe}}</div>
                        </v-col>
                        </v-row>-->
                      </v-img>
                    </a>
                  </v-card-text>
                  <v-card-text class="py-2 px-3 d-flex">
                    <v-spacer></v-spacer>
                    <a class="a-totalbinhluan" @click="showBinhLuan(item)">
                      <p class="mb-0 p-totalbinhluan d-flex justify-end">
                        {{ item.totalBinhLuan }} {{ language.binhLuan }}
                      </p>
                    </a>
                  </v-card-text>
                  <v-divider class="grey lighten-2 mx-3"></v-divider>
                  <v-card-actions class="py-1 d-flex justify-center">
                    <v-btn
                      height="32"
                      text
                      color="#606770"
                      @click="showBinhLuan(item)"
                    >
                      <v-icon size="20" color="#606770" left
                        >mdi-comment-outline</v-icon
                      >{{ language.binhLuan }}
                    </v-btn>
                  </v-card-actions>

                  <!-- Phần bình luận -->
                  <v-expand-transition>
                    <div v-if="item.showBinhLuan">
                      <v-divider class="grey lighten-2"></v-divider>
                      <template v-if="loadingBinhLuan">
                        <div class="d-flex justify-center my-3">
                          <v-progress-circular
                            size="20"
                            indeterminate
                            color="grey"
                          ></v-progress-circular>
                        </div>
                      </template>
                      <template v-else>
                        <div
                          class="px-3 pt-3 pb-0 d-flex justify-space-between"
                          v-if="showTagReadMoreBinhLuan(item)"
                        >
                          <div>
                            <a
                              style="font-size: 14px; color: #385898"
                              @click="getDSTuongTacByThongTinId(item)"
                              >{{ language.xemThemBinhLuan }}</a
                            >
                          </div>
                          <div v-if="item.tuongTac">
                            <a
                              class="mb-0"
                              style="font-size: 14px; color: #385898"
                              >{{ item.tuongTac.length }}/{{
                                item.totalBinhLuan
                              }}</a
                            >
                          </div>
                        </div>
                        <div
                          class="d-flex px-3 py-1 mt-1"
                          v-for="(binhLuan, i) in item.tuongTac"
                          :key="i"
                        >
                          <div class="mr-2 avaBinhLuan">
                            <v-avatar size="38">
                              <v-img
                                :src="
                                  binhLuan.HocVien &&
                                  binhLuan.hocVien.linkAnhCaNhan
                                    ? HOST +
                                      '/api/fileupload/download/' +
                                      binhLuan.hocVien.linkAnhCaNhan
                                    : '/static/img/default-avatar.png'
                                "
                              />
                            </v-avatar>
                          </div>
                          <div>
                            <div class="cardComment">
                              <router-link
                                v-if="binhLuan.hocVien"
                                class="mb-0 a-creatorContent"
                                :to="`/profile/${binhLuan.hocVien.account}`"
                              >
                                <b class="titleContent">{{
                                  binhLuan.hocVien.hoTen
                                }}</b>
                              </router-link>
                              <pre class="commentContent">{{
                                binhLuan.noiDungBinhLuan
                              }}</pre>
                            </div>
                            <div>
                              <v-card-subtitle class="pa-0 px-3">{{
                                binhLuan.thoiGianTao != null
                                  ? dateDiff(binhLuan.thoiGianTao)
                                  : ""
                              }}</v-card-subtitle>
                            </div>
                          </div>
                          <div>
                            <template
                              v-if="showBtnEditBinhLuanCuaHocVien(binhLuan)"
                            >
                              <v-menu
                                bottom
                                left
                                transition="slide-y-transition"
                              >
                                <template v-slot:activator="{ on }">
                                  <v-btn light icon v-on="on">
                                    <v-icon>mdi-dots-horizontal</v-icon>
                                  </v-btn>
                                </template>

                                <v-list>
                                  <v-list-item
                                    class="itemMenuEdit"
                                    @click="showModalEditBinhLuan(binhLuan)"
                                  >
                                    <v-list-item-title class="titleMenu">{{
                                      language.chinhSua
                                    }}</v-list-item-title>
                                  </v-list-item>
                                  <v-list-item
                                    class="itemMenuEdit"
                                    @click="
                                      showModalXoaBinhLuan(binhLuan, item, i)
                                    "
                                  >
                                    <v-list-item-title class="titleMenu">{{
                                      language.xoa
                                    }}</v-list-item-title>
                                  </v-list-item>
                                </v-list>
                              </v-menu>
                            </template>
                          </div>
                        </div>
                      </template>

                      <!-- Phần viết bình luận -->
                      <!-- <v-divider class="grey lighten-2"></v-divider> -->
                      <div class="d-flex px-3 py-1 mt-1">
                        <div class="mr-2 avaBinhLuan">
                          <v-avatar size="42">
                            <v-img
                              :src="
                                hocVien.linkAnhCaNhan
                                  ? HOST +
                                    '/api/fileupload/download/' +
                                    hocVien.linkAnhCaNhan
                                  : '/static/img/default-avatar.png'
                              "
                            />
                          </v-avatar>
                        </div>
                        <div class="enterComment">
                          <v-textarea
                            v-model="tuongTac.noiDungBinhLuan"
                            flat
                            background-color="#F2F3F5"
                            rounded
                            :placeholder="language.vietBinhLuan"
                            hide-details
                            clearable
                            class="mt-0 mb-1 px-0"
                            rows="1"
                            auto-grow
                            clear-icon="cancel"
                          >
                            <template v-slot:append-outer>
                              <v-btn
                                fab
                                small
                                class="mt-n1"
                                dark
                                style="
                                  box-shadow: initial;
                                  background: linear-gradient(#34b9e5, #0089dc);
                                "
                                @click.native="
                                  guiBinhLuan(tuongTac.noiDungBinhLuan, item)
                                "
                              >
                                <v-icon>mdi-send</v-icon>
                              </v-btn>
                            </template>
                          </v-textarea>
                        </div>
                      </div>
                      <!-- End Phần viết bình luận -->
                    </div>
                  </v-expand-transition>
                  <!-- End Phần bình luận -->
                </v-card>
              </template>
              <!-- End Phần bài viết mới nhất -->
            </v-col>
            <!-- Phần hiển thị thông báo, bài viết nổi bật lên laptop -->
            <v-col
              cols="12"
              md="4"
              class="mt-2 mt-md-3 pa-0 pr-md-3 d-none d-md-block"
            >
              <div class="stickyThongBao">
                <v-card flat outlined class="mb-3">
                  <v-card-title class="px-3 py-0" style="font-size: 14px">{{
                    language.thongBao
                  }}</v-card-title>
                  <v-divider></v-divider>
                  <template v-if="dsThongBao.length !== 0">
                    <v-card
                      flat
                      v-for="(thongBao, iThongBao) in dsThongBao"
                      :key="iThongBao"
                    >
                      <v-divider
                        v-if="iThongBao != 0"
                        class="mx-3 grey lighten-2"
                      ></v-divider>
                      <v-card-text
                        class="py-2 px-3 d-flex"
                        v-if="iThongBao < 5"
                      >
                        <a
                          @click="showModalChiTietTin(thongBao)"
                          v-if="thongBao.tieuDe != null"
                          class="a-baiViet pt-0 pb-0 px-0 mb-0 d-flex align-center"
                          >{{ thongBao.tieuDe }}</a
                        >
                        <template v-if="!laHocVien">
                          <v-spacer></v-spacer>
                          <v-menu bottom left transition="slide-y-transition">
                            <template v-slot:activator="{ on }">
                              <v-btn
                                light
                                icon
                                v-on="on"
                                class="d-flex align-center"
                              >
                                <v-icon>mdi-dots-horizontal</v-icon>
                              </v-btn>
                            </template>

                            <v-list>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="
                                  showModalTaoBaiViet(true, thongBao, iThongBao)
                                "
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.chinhSua
                                }}</v-list-item-title>
                              </v-list-item>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="confirmDelete(thongBao)"
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.xoa
                                }}</v-list-item-title>
                              </v-list-item>
                            </v-list>
                          </v-menu>
                        </template>
                      </v-card-text>
                    </v-card>
                  </template>
                  <template v-else>
                    <v-card-text class="py-2 px-3">
                      <p style="font-size: 14px" class="pt-0 pb-2 px-0 mb-0">
                        {{ language.chuaCoThongBao }}
                      </p>
                    </v-card-text>
                  </template>
                </v-card>
                <v-card flat outlined>
                  <v-card-title class="px-3 py-0" style="font-size: 14px">{{
                    language.dangChuY
                  }}</v-card-title>
                  <v-divider></v-divider>
                  <v-card flat v-for="(item, i) in dsThongTinNoiBat" :key="i">
                    <v-divider
                      v-if="i != 0"
                      class="grey lighten-2 mx-3"
                    ></v-divider>
                    <v-card-title class="pa-0">
                      <v-list-item class="grow px-3">
                        <v-list-item-avatar size="38" class="mr-2 avaBinhLuan">
                          <v-img
                            :src="
                              item.hocVien && item.hocVien.linkAnhCaNhan
                                ? HOST +
                                  '/api/fileupload/download/' +
                                  item.hocVien.linkAnhCaNhan
                                : '/static/img/default-avatar.png'
                            "
                          ></v-img>
                        </v-list-item-avatar>

                        <v-list-item-content>
                          <v-list-item-title class="titleContent">{{
                            item.hocVien
                              ? item.hocVien.hoTen
                              : language.nguoiDung
                          }}</v-list-item-title>
                        </v-list-item-content>
                        <template v-if="!laHocVien">
                          <v-spacer></v-spacer>
                          <v-menu bottom left transition="slide-y-transition">
                            <template v-slot:activator="{ on }">
                              <v-btn light icon v-on="on">
                                <v-icon>mdi-dots-horizontal</v-icon>
                              </v-btn>
                            </template>

                            <v-list>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="showModalTaoBaiViet(true, item, i)"
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.chinhSua
                                }}</v-list-item-title>
                              </v-list-item>
                              <v-list-item
                                class="itemMenuEdit"
                                @click="confirmDelete(item)"
                              >
                                <v-list-item-title class="titleMenu">{{
                                  language.xoa
                                }}</v-list-item-title>
                              </v-list-item>
                            </v-list>
                          </v-menu>
                        </template>
                      </v-list-item>
                    </v-card-title>
                    <v-card-text class="pt-0 pb-2 px-3">
                      <a
                        @click="showModalChiTietTin(item)"
                        v-if="item.tieuDe != null"
                        class="a-baiViet pt-0 pb-0 px-0 mb-0"
                        >{{ item.tieuDe }}</a
                      >
                    </v-card-text>
                  </v-card>
                </v-card>
              </div>
            </v-col>
            <!-- End Phần hiển thị tìm kiếm, thông báo lên laptop -->
          </v-row>
        </v-container>
      </v-col>
      <!-- Nav trên laptop -->
      <v-col cols="3" md="3" xl="3" class="mt-3 px-2 d-none d-md-block">
        <div class="sticky">
          <!-- Phần thông tin học tập -->
          <v-row>
            <v-col cols="12" md="11" xl="7" offset-xl="2" class="py-0">
              <v-card flat outlined>
                <v-card-title class="px-3 py-0" style="font-size: 14px">{{
                  language.thongTinHocTap
                }}</v-card-title>
                <v-divider></v-divider>
                <v-card-text class="pa-3">
                  <b>{{ language.thoiGianDaHoc }}</b
                  >:
                  <span class="primary--text"
                    >{{
                      thongTinHocTap.thoiGianDaHoc
                        ? Math.round(thongTinHocTap.thoiGianDaHoc.totalDays / 7)
                        : 0
                    }}
                    {{ language.tuan }}</span
                  >
                  <br />
                  <b>{{ language.soBuoiDaThamGia }}</b
                  >:
                  <span class="primary--text"
                    >{{ thongTinHocTap.soBuoiDaHoc }} {{ language.slot }}</span
                  >
                  <br />
                  <b>{{ language.soBuoiNghi }}</b
                  >:
                  <span class="primary--text"
                    >{{ thongTinHocTap.soBuoiNghi }} {{ language.slot }}</span
                  >
                  <br />
                  <b>{{ language.soBaiTapDaLam }}</b
                  >:
                  <span class="primary--text"
                    >{{ thongTinHocTap.soBaiTapDaLam }} {{ language.bai }}</span
                  >
                  <br />
                  <b>{{ language.monHocHienTai }}</b
                  >:
                  <span class="primary--text">{{
                    thongTinHocTap.tenMonHocHienTai
                  }}</span>
                  <br />
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
          <!-- End Phần thông tin học tập -->
          <v-row>
            <v-col cols="12" md="11" xl="7" offset-xl="2">
              <v-card flat outlined style="border-left: none" class="mt-0">
                <v-navigation-drawer permanent right height="350">
                  <template v-slot:prepend>
                    <v-list-item two-line class="px-3">
                      <v-list-item-avatar size="42" class="mr-2 avaBinhLuan">
                        <v-img
                          :src="
                            hocVien.linkAnhCaNhan
                              ? HOST +
                                '/api/fileupload/download/' +
                                hocVien.linkAnhCaNhan
                              : '/static/img/default-avatar.png'
                          "
                        />
                      </v-list-item-avatar>

                      <v-list-item-content>
                        <router-link
                          class="mb-0 a-creatorContent"
                          :to="`/profile/${hocVien.account}`"
                        >
                          <v-list-item-title style="color: #050505">{{
                            hocVien.hoTen
                          }}</v-list-item-title>
                        </router-link>
                        <v-list-item-subtitle>{{
                          hocVien.email
                        }}</v-list-item-subtitle>
                      </v-list-item-content>
                    </v-list-item>
                  </template>
                  <v-divider></v-divider>
                  <v-list dense nav>
                    <v-list-item @click="showModalTaoBaiViet(false, {}, -1)">
                      <v-list-item-icon class="mr-4">
                        <v-icon>mdi-account-edit</v-icon>
                      </v-list-item-icon>

                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.vietBai
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item :to="`/profile/${hocVien.account}`">
                      <v-list-item-icon class="mr-4">
                        <v-icon>mdi-home</v-icon>
                      </v-list-item-icon>

                      <v-list-item-content>
                        <v-list-item-title>{{
                          language.trangCuaToi
                        }}</v-list-item-title>
                      </v-list-item-content>
                    </v-list-item>
                    <!-- <v-list-item-group color="#4267B2" class="mb-1">
                      <v-list-item @click="getThongBao()">
                        <v-list-item-icon class="mr-4">
                          <v-icon>notifications</v-icon>
                        </v-list-item-icon>

                        <v-list-item-content>
                          <v-list-item-title>Thông báo</v-list-item-title>
                        </v-list-item-content>
                      </v-list-item>
                    </v-list-item-group>-->
                    <v-list-item-group
                      v-model="searchParamsThongTin.mucThongTinId"
                      color="#4267B2"
                    >
                      <v-list-item link :value="0" to="/">
                        <v-list-item-icon class="mr-4">
                          <v-icon>mdi-newspaper-variant</v-icon>
                        </v-list-item-icon>

                        <v-list-item-content>
                          <v-list-item-title>{{
                            language.bangTin
                          }}</v-list-item-title>
                        </v-list-item-content>
                      </v-list-item>
                      <v-list-item
                        v-for="(muc, index) in dsMucThongTin"
                        :key="index"
                        :value="muc.id"
                        :to="`/bangtin/${muc.id}`"
                      >
                        <v-list-item-icon class="mr-4">
                          <v-icon>{{ muc.icon }}</v-icon>
                        </v-list-item-icon>

                        <v-list-item-content>
                          <v-list-item-title>{{
                            muc.tenMuc
                          }}</v-list-item-title>
                        </v-list-item-content>
                      </v-list-item>
                    </v-list-item-group>
                  </v-list>
                </v-navigation-drawer>
              </v-card>
            </v-col>
          </v-row>
        </div>
      </v-col>
      <!-- End Nav trên laptop -->
      <!-- Btn trên mobile -->
      <div id="btnMobile" class="d-flex d-md-none">
        <v-speed-dial
          v-model="btnFABMobile"
          left
          bottom
          direction="top"
          transition="slide-y-transition"
        >
          <template v-slot:activator>
            <v-btn
              small
              v-model="btnFABMobile"
              style="
                box-shadow: initial;
                background: linear-gradient(#216fda, #4267b2);
              "
              dark
              fab
            >
              <v-icon v-if="btnFABMobile">mdi-close</v-icon>
              <v-icon size="28" v-else>mdi-apps</v-icon>
            </v-btn>
          </template>
          <div class="d-flex flex-column-reverse" style="margin-left: 150px">
            <v-btn
              dark
              small
              class="btnMobile"
              @click="showModalTaoBaiViet(false, {}, -1)"
            >
              <v-icon size="22" left>mdi-account-edit</v-icon
              >{{ language.vietBai }}
            </v-btn>
            <v-btn
              dark
              small
              class="btnMobile"
              :to="`/profile/${hocVien.account}`"
            >
              <v-icon size="22" left>mdi-home</v-icon>{{ language.trangCuaToi }}
            </v-btn>
            <v-btn
              dark
              small
              v-for="(item, i) in dsMucThongTin"
              :key="i"
              class="btnMobile"
              :to="`/bangtin/${item.id}`"
            >
              <v-icon size="22" left>{{ item.icon }}</v-icon>
              {{ item.tenMuc }}
            </v-btn>
          </div>
        </v-speed-dial>
      </div>
      <!-- End Btn trên mobile -->
      <!-- Btn to top -->
      <div>
        <v-fab-transition>
          <v-btn
            small
            v-scroll="onScroll"
            v-show="showBtnToTop"
            class="btnToTop"
            fab
            dark
            color="red"
            @click="goToTop()"
          >
            <v-icon>mdi-chevron-up</v-icon>
          </v-btn>
        </v-fab-transition>
      </div>
      <!-- End Btn to top -->
    </v-row>
    <v-dialog v-model="dialogConfirmDelete" max-width="290">
      <v-card>
        <v-card-title class="headline">{{ language.xacNhanXoa }}</v-card-title>
        <v-card-text class="pt-3">{{ language.banCoChacMuonXoa }}</v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            :disabled="deleting"
            @click.native="dialogConfirmDelete = false"
            text
            >{{ language.huy }}</v-btn
          >
          <v-btn
            :disabled="deleting"
            :loading="deleting"
            color="red darken-1"
            @click="deleteItem()"
            text
            >{{ language.xacNhan }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>

    <modal-tao-bai-viet
      ref="modalTaoBaiViet"
      @create="goToHome"
      @update="getLaiThongTinSauUpdate"
      @updateThongTinNoiBat="getThongTinNoiBat()"
      @updateThongBao="getThongTinThongBao"
    ></modal-tao-bai-viet>
    <modal-chi-tiet-tin
      ref="modalChiTietTin"
      @getLaiThongBao="getThongTinThongBao"
      @getLaiThongTinNoiBat="getThongTinNoiBat"
    ></modal-chi-tiet-tin>
    <modal-hien-thi-anh ref="modalHienThiAnh"></modal-hien-thi-anh>
    <modal-edit-binh-luan
      ref="modalEditBinhLuan"
      @getLaiBinhLuan="getLaiBinhLuan"
      @getLaiThongBao="getThongTinThongBao"
      @getLaiThongTinNoiBat="getThongTinNoiBat"
    ></modal-edit-binh-luan>
    <modal-xoa-binh-luan
      ref="modalXoaBinhLuan"
      @getLaiBinhLuanSauKhiXoa="getLaiBinhLuanSauKhiXoa"
      @getLaiThongBao="getThongTinThongBao"
      @getLaiThongTinNoiBat="getThongTinNoiBat"
    ></modal-xoa-binh-luan>
  </v-container>
</template>
<script lang="ts">
import Vue from "vue";
import MucThongTinApi, {
  GetMucThongTinParams,
} from "@/apiResources/MucThongTinApi";
import ThongTinApi, { GetThongTinParams } from "@/apiResources/ThongTinApi";
import TuongTacApi from "@/apiResources/TuongTacApi";
import { TuongTacDTO } from "../../models/TuongTacDTO";
import { MucThongTinDTO } from "@/models/MucThongTinDTO";
import { ThongTinDTO } from "@/models/ThongTinDTO";
import ModalTaoBaiViet from "./ModalTaoBaiViet.vue";
import ModalChiTietTin from "./ModalChiTietTin.vue";
import ModalHienThiAnh from "./ModalHienThiAnh.vue";
import ModalEditBinhLuan from "./ModalEditBinhLuan.vue";
import ModalXoaBinhLuan from "./ModalXoaBinhLuan.vue";
import HocVienApi, {
  GetLichSuDiemDanhCaNhanParams,
} from "@/apiResources/HocVienApi";
import { HocVienDTO } from "../../models/HocVienDTO";
import { ThongTinHocTapDTO } from "../../models/ThongTinHocTapDTO";

export default Vue.extend({
  components: {
    ModalTaoBaiViet,
    ModalChiTietTin,
    ModalHienThiAnh,
    ModalEditBinhLuan,
    ModalXoaBinhLuan,
  },
  data() {
    return {
      language: this.$store.state.language().component.chiTietBaiViet,
      showBtnToTop: false as boolean,
      indexUpdate: -1 as number,
      indexBinhLuan: -1 as number,
      tuongTac: {
        noiDungBinhLuan: "",
      } as TuongTacDTO,
      btnFABMobile: false,
      dialogShowAnh: false,
      laHocVien: true,
      hocVien: {} as HocVienDTO,
      thongTinHocTap: {} as ThongTinHocTapDTO,
      item: {} as ThongTinDTO,
      dsMucThongTin: [] as MucThongTinDTO[],
      dsThongTin: [] as ThongTinDTO[],
      dsThongTinNoiBat: [] as ThongTinDTO[],
      dsThongBao: [] as ThongTinDTO[],
      searchParamsThongTin: {
        itemsPerPage: 10,
        page: 1,
      } as GetThongTinParams,
      searchParamsThongBao: {
        itemsPerPage: -1,
      } as GetThongTinParams,
      getLichSuDiemDanhCaNhanParams: {
        itemsPerPage: -1,
        trangThaiDiemDanh: 1,
      } as GetLichSuDiemDanhCaNhanParams,
      totalItems: 0 as number | undefined,
      dsRoles: [] as string[],
      loading: true,
      loadingBaiViet: false,
      loadingBinhLuan: false,
      deleting: false,
      selected: {} as any,
      selectedAnh: {} as ThongTinDTO,
      isUpdate: false,
      dialogConfirmDelete: false,
      HOST: process.env.VUE_APP_ROOT_API,
      itemPerPage: 10 as number,
      updateScroll: true,
      loadingMore: false,
      notFound: false,
    };
  },
  watch: {
    "$route.params.id": function (newVal) {
      this.getThongTinById(newVal);
    },
  },
  created() {
    this.onUpdateRoles(this.$store.state.user.Profile.UserRoles);
    this.$eventBus.$on("updateRoles", this.onUpdateRoles);
    this.getMucThongTin();
    this.getThongTinById(this.$route.params.id);
    this.getThongTinNoiBat();
    this.getThongTinThongBao();
  },
  mounted() {},
  methods: {
    getThongTinById(id: any) {
      this.loadingBaiViet = true;
      ThongTinApi.getThongTinById(id)
        .then((res) => {
          this.item = res;
          this.notFound = false;
          this.loadingBaiViet = false;
        })
        .catch((err) => {
          if (err.response && err.response.data) {
            this.$snotify.error(err.response.data.join(";"));
          } else {
            this.$snotify.error(this.language.thatBai1);
          }
          this.notFound = true;
          this.loadingBaiViet = false;
        });
    },
    trimWords(str: string, numWords: number, more = "") {
      // Đếm số từ, nếu số từ trong câu lớn hơn số từ cần cắt mới phải cắt
      let countWords = str;
      countWords = countWords.replace(/(^\s*)|(\s*$)/gi, "");
      countWords = countWords.replace(/[ ]{2,}/gi, " ");
      countWords = countWords.replace(/\n /, "\n");
      if (countWords.split(" ").length > numWords) {
        str = str.split(" ").splice(0, numWords).join(" ");
        str += more;
      }
      return str;
    },
    dateDiff(date: Date) {
      let now = this.$moment();
      let ngayDang = this.$moment(date);
      let totalDays = now.diff(ngayDang, "days", true);
      if (totalDays >= 0.75 && totalDays <= 1)
        return this.$moment(date).format(this.language.homQua);
      else if (totalDays > 1 && totalDays <= 365)
        return this.$moment(date).format(this.language.thang);
      else if (totalDays > 365)
        return this.$moment(date).format(this.language.thang2);
      else return this.$moment(date).fromNow(true);
    },
    showTagReadMoreBinhLuan(item: ThongTinDTO) {
      if (item.tuongTac && item.tuongTac.length !== item.totalBinhLuan) {
        return true;
      } else return false;
    },
    getDSTuongTacByThongTinId(item: ThongTinDTO) {
      this.loadingBinhLuan = true;
      let totalPage =
        item.totalBinhLuan % this.itemPerPage === 0
          ? Math.floor(item.totalBinhLuan / this.itemPerPage)
          : Math.floor(item.totalBinhLuan / this.itemPerPage) + 1;
      if (item.totalBinhLuan === 0) {
        totalPage = 1;
      }
      TuongTacApi.getTuongTacByThongTinId(item.id, {
        itemsPerPage: this.itemPerPage,
        page: item.currPage !== undefined ? item.currPage - 1 : totalPage,
        totalPages: totalPage,
      })
        .then((res) => {
          item.tuongTac = item.tuongTac || [];
          item.currPage = res.pagination.page;
          item.tuongTac.unshift(...res.data);
          this.loadingBinhLuan = false;
        })
        .catch((res) => {
          this.loadingBinhLuan = false;
          this.$snotify.error(this.language.thatBai2);
        });
    },
    getLaiThongTinSauUpdate(item: any) {
      this.getThongTinById(item.id);
    },
    goToHome() {
      window.location.href = "/";
    },
    getLaiBinhLuanSauKhiXoa(index: number) {
      this.item.tuongTac.splice(this.indexBinhLuan, 1);
      this.item.totalBinhLuan -= 1;
    },
    getLaiBinhLuan(index: number) {
      Vue.set(this.item, "tuongTac", this.item.tuongTac);
    },
    scrollToTop() {
      window.scrollTo(0, 0);
    },
    onScroll(e: any) {
      if (typeof window === "undefined") return;
      const top = window.pageYOffset || e.target.scrollTop || 0;
      this.showBtnToTop = top > 60;
    },
    goToTop() {
      this.$vuetify.goTo(0, { easing: "easeInOutCubic", duration: 500 });
    },
    guiBinhLuan(noiDungBinhLuan: string, item: ThongTinDTO) {
      if (
        noiDungBinhLuan == null ||
        noiDungBinhLuan == "" ||
        (noiDungBinhLuan && noiDungBinhLuan.trim() === "")
      ) {
        this.$snotify.error(this.language.thatBai3);
      } else {
        let tuongTacNew = {
          thongTinId: item.id,
          noiDungBinhLuan: noiDungBinhLuan,
        } as TuongTacDTO;
        TuongTacApi.createTuongTac(tuongTacNew)
          .then((res) => {
            tuongTacNew = res;
            this.item.tuongTac.push(tuongTacNew);
            item.totalBinhLuan += 1;
            this.tuongTac.noiDungBinhLuan = "";
            this.getThongTinThongBao();
            this.getThongTinNoiBat();
            //this.$snotify.success("Bình luận thành công!");
          })
          .catch((res) => {
            this.$snotify.error(this.language.thatBai4);
          });
      }
    },
    getThongTinMobile(id: number) {
      this.searchParamsThongTin.mucThongTinId = id;
      this.getThongTin(this.searchParamsThongTin);
    },
    showModalHienThiAnh(item: any) {
      (this.$refs.modalHienThiAnh as any).show(item);
    },
    showModalEditBinhLuan(item: any) {
      (this.$refs.modalEditBinhLuan as any).show(item, -1);
    },
    showModalXoaBinhLuan(
      item: TuongTacDTO,
      thongtin: ThongTinDTO,
      indexBinhLuan: number
    ) {
      this.indexBinhLuan = indexBinhLuan;
      (this.$refs.modalXoaBinhLuan as any).show(item, thongtin, -1);
    },
    showBtnEditBinhLuanCuaHocVien(binhLuan: any): boolean {
      if (this.laHocVien && binhLuan.hocVienId != null) {
        if (binhLuan.hocVienId === this.hocVien.id) return true;
        else return false;
      }
      if (!this.laHocVien) {
        return true;
      }
      return false;
    },
    showBtnEditBaiVietCuaHocVien(thongTin: any): boolean {
      if (this.laHocVien && thongTin.hocVienId != null) {
        if (thongTin.hocVienId === this.hocVien.id) return true;
        else return false;
      }
      if (!this.laHocVien) {
        return true;
      }
      return false;
    },
    showBinhLuan(item: any) {
      if (item.showBinhLuan === undefined) {
        Vue.set(item, "showBinhLuan", true);
        this.getDSTuongTacByThongTinId(item);
      } else {
        Vue.set(item, "showBinhLuan", !item.showBinhLuan);
      }
    },
    checkRole(role: string) {
      if (this.dsRoles) {
        return this.dsRoles.indexOf(role) !== -1;
      }
      return false;
    },
    checkRoles(roles: string[]) {
      if (this.dsRoles) {
        for (let i = 0; i < roles.length; i++) {
          if (this.dsRoles.indexOf(roles[i]) !== -1) return true;
        }
      }
      return false;
    },
    onUpdateRoles(userRoles: string[]) {
      this.dsRoles = userRoles;
      this.getHocVien();
      this.getThongTinHocTap();
      if (this.checkRoles(["Admin", "TroGiang"])) {
        this.laHocVien = false;
      }
    },
    getMucThongTin(): void {
      MucThongTinApi.getMucThongTin({ itemsPerPage: -1 })
        .then((res) => {
          this.dsMucThongTin.push(...res.data);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai5);
        });
    },
    getHocVien() {
      HocVienApi.getThongTinHocVien()
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai6);
        });
    },
    getThongTinHocTap() {
      HocVienApi.getThongTinHocTap()
        .then((res) => {
          this.thongTinHocTap = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai7);
        });
    },
    getThongBao() {
      this.loadingBaiViet = true;
      Vue.set(this.searchParamsThongTin, "mucThongTinId", null);
      ThongTinApi.getThongTinThongBao()
        .then((res) => {
          this.dsThongTin = res.data;
          this.loadingBaiViet = false;
          this.scrollToTop();
        })
        .catch((res) => {
          this.loadingBaiViet = false;
          this.$snotify.error(this.language.thatBai8);
        });
    },
    getThongTin(searchParamsThongTin: GetThongTinParams): void {
      this.loadingBaiViet = true;
      // Vue.set(this.searchParamsThongBao, "mucThongTinId", null);
      ThongTinApi.getThongTin(searchParamsThongTin)
        .then((res) => {
          this.dsThongTin = res.data;
          this.scrollToTop();
          this.loadingBaiViet = false;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai9);
          this.loadingBaiViet = false;
        });
    },
    getThongTinNoiBat(): void {
      ThongTinApi.getThongTinNoiBat()
        .then((res) => {
          this.dsThongTinNoiBat = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai10);
        });
    },
    getThongTinThongBao(): void {
      ThongTinApi.getThongTinThongBao()
        .then((res) => {
          this.dsThongBao = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai11);
        });
    },
    showModalTaoBaiViet(isUpdate: boolean, item: any, index: number) {
      this.indexUpdate = index;
      (this.$refs.modalTaoBaiViet as any).show(isUpdate, item, this.laHocVien);
    },
    showModalChiTietTin(item: any) {
      (this.$refs.modalChiTietTin as any).show(item, this.laHocVien);
    },
    deleteItem(): void {
      this.deleting = true;
      // call api delete
      ThongTinApi.deleteThongTin(this.selected.id)
        .then((res) => {
          this.$snotify.success(
         this.language.thatBai12
          );
          setTimeout(this.goToHome, 2500);
        })
        .catch((res) => {
          this.$snotify.error(this.language.thatBai13);
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
  },
});
</script>
<style scoped>
div.stickyThongBao {
  position: -webkit-sticky;
  position: sticky;
  top: -180px;
}
div.sticky {
  position: -webkit-sticky;
  position: sticky;
  top: 50px;
}
div.sticky1 {
  position: -webkit-sticky;
  position: sticky;
  top: -80px;
}
.v-divider {
  background-color: #e9ebee;
}
#btnMobile .v-speed-dial {
  position: fixed;
}
#btnMobile .v-btn--floating {
  position: relative;
}
p {
  font-size: 14px;
  font-weight: normal;
  line-height: 1.38;
  color: #1d2129;
}

.btnMobile {
  justify-content: flex-start;
  box-shadow: inherit;
  background-image: linear-gradient(#4688e4, #426cc0);
}
.btnToTop {
  position: fixed;
  bottom: 80px;
  right: 24px;
}
</style>
