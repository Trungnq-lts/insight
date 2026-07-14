<template>
  <v-container class="pa-0 trang-tintuc">
    <v-row no-gutters>
      <v-col cols="12" md="9" xl="9">
        <v-container class="pa-0">
          <v-row no-gutters v-scroll="updateScrollState">
            <v-col
              cols="12"
              md="12"
              class="mt-2 mt-md-3 pl-md-2 px-0 px-md-2 py-0"
              id="divBaiViet"
            >
              <!-- carosel -->
              <!-- <v-card
                class="mx-auto mb-4 background-color"
                flat
                width="750"
                height="250"
              >
                <VueSlickCarousel v-bind="settings">
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                  <div class="img-item">
                    <div>
                      <img
                        src="https://gaixinhbikini.com/wp-content/uploads/2022/08/hinh-anh-gai-mat-vuong-xinh-dep-9.jpg"
                      />
                    </div>
                  </div>
                </VueSlickCarousel>
              </v-card> -->
              <!-- End carosel -->
              <!-- Tìm kiếm -->
              <!-- <v-card class="mx-auto border-radius15" flat width="750">
                <v-card-text class="pa-0 enterSearch border-radius15">
                  <v-text-field solo flat class="mt-0 mb-2 mb-md-3 mx-auto " hide-details
                    placeholder="Tìm kiếm theo tiêu đề..." v-model="searchParamsThongTin.keyword" clearable
                    @keyup.enter="getThongTin(searchParamsThongTin)" append-icon="mdi-magnify"
                    @click:append="getThongTin(searchParamsThongTin)" clear-icon="close"
                    @click:clear="getThongTin()"></v-text-field>
                </v-card-text>
              </v-card> -->
              <!-- End Tìm kiếm -->
              <!-- Tạo bài viết -->
              <v-card class="mx-auto border-radius15" flat width="750">
                <v-card-text class="pa-0 enterSearch border-radius15">
                  <v-card-title class="pa-0">
                    <v-list-item class="grow px-3">
                      <v-list-item-avatar
                        size="38"
                        class="mr-2 avaBinhLuan align my-auto"
                      >
                        <v-img :src="myProfile.linkAnhCaNhan"></v-img>
                      </v-list-item-avatar>
                      <v-list-item-content>
                        <div
                          class="input-btn"
                          @click="showModalTaoBaiViet(false, {}, -1)"
                        >
                          <span>{{ language2.createPost.holder }}</span>
                        </div>
                      </v-list-item-content>
                    </v-list-item>
                    <v-list-item class="grow px-3">
                      <div class="create-post">
                        <div
                          class="option"
                          @click="showModalTaoBaiViet(false, {}, -1)"
                        >
                          <div>
                            <img
                              src="../../assets/hinhanh-icon.png"
                              alt="icon"
                            />
                            <span>{{ language2.createPost.img }}</span>
                          </div>
                        </div>
                        <div
                          class="option"
                          @click="showModalTaoBaiViet(false, {}, -1)"
                        >
                          <div>
                            <img src="../../assets/matcuoi.png" alt="icon" />
                            <span>{{ language2.createPost.react }}</span>
                          </div>
                        </div>
                        <div></div>
                      </div>
                    </v-list-item>
                  </v-card-title>
                </v-card-text>
              </v-card>
              <!-- End bài viết -->
              <!-- Thông báo hiển thị trên đt -->
              <v-col cols="12" class="d-flex d-md-none pa-0">
                <v-card width="500" class="mt-0 mx-auto" flat outlined>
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
              </v-col>
              <v-col cols="12" class="d-flex d-md-none pa-0 mt-2 mt-md-3">
                <v-card width="500" flat outlined class="mx-auto">
                  <v-card-title class="px-3 py-0" style="font-size: 14px"
                    >{{ language.dangChuY }}
                    <v-icon size="16" color="#0000008a">mdi-bell-alert </v-icon>
                  </v-card-title>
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
                            item.hocvien ? item.hocVien.hoTen : "Người dùng"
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

              <!-- Phần bài viết mới nhất -->
              <template v-if="loadingBaiViet">
                <v-card
                  width="750"
                  flat
                  outlined
                  class="mx-auto mt-2 mt-md-3 cardLoading"
                  v-for="(skeleton, i) in 3"
                  :key="i"
                >
                  <v-skeleton-loader
                    type="list-item-avatar-two-line, image, article"
                  ></v-skeleton-loader>
                </v-card>
              </template>
              <v-card
                flat
                outlined
                class="mx-auto mt-2 mt-md-3 border-radius15"
                width="750"
                v-for="(item, index) in dsThongTin"
                :key="index"
              >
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
                        <!-- <v-tooltip top color="#212121" dark>
                          <template v-slot:activator="{ on }">
                            <v-icon
                              small
                              style="margin-bottom:3px"
                              v-on="on"
                            >{{item.laThongBao? 'notifications': item.mucThongTin.icon}}</v-icon>
                          </template>
                          <span>{{item.laThongBao? 'Thông báo':item.mucThongTin.tenMuc}}</span>
                        </v-tooltip>-->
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
                            @click="showModalTaoBaiViet(true, item, index)"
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
                  <div v-if="item.noiDung.length > 1500">
                    <p
                      class="noidung-baiviet"
                      v-html="trimWords(item.noiDung, 100, '...')"
                    ></p>
                    <div>
                      <router-link
                        class="link-baiviet"
                        target="_blank"
                        :to="`/baiviet/${item.id}`"
                        >{{ language.docTiep }}</router-link
                      >
                    </div>
                  </div>
                  <div
                    v-else-if="
                      item.noiDung.length >= 500 &&
                      item.noiDung.length < 1000 &&
                      !item.readMore
                    "
                  >
                    <p
                      class="noidung-baiviet"
                      v-html="trimWords(item.noiDung, 80, '...')"
                    ></p>
                    <div>
                      <a
                        style="font-size: 14px; color: #385898"
                        @click="readMore(item, index)"
                        >{{ language.xemThem }}</a
                      >
                    </div>
                  </div>
                  <div v-else>
                    <p class="noidung-baiviet" v-html="item.noiDung"></p>
                  </div>
                </v-card-text>
                <v-card-text class="pa-0" v-if="item.linkYoutube">
                  <iframe
                    width="750"
                    height="400"
                    :src="
                      `https://www.youtube.com/embed/` +
                      item.linkYoutube +
                      `?autoplay=1`
                    "
                    title="YouTube video player"
                    frameborder="0"
                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
                    allowfullscreen
                  ></iframe>
                </v-card-text>
                <v-card-text v-if="item.metaImage" class="pa-0">
                  <a @click="showModalChiTietTin(item)">
                    <v-img
                      class="showAnh"
                      :src="HOST + '/api/fileupload/download/' + item.metaImage"
                    >
                      <v-row
                        align="end"
                        class="lightbox white--text px-3 py-0 fill-height"
                      >
                        <v-col cols="8" class="imgTitle">
                          <div style="font-size: 18px">{{ item.tieuDe }}</div>
                        </v-col>
                      </v-row>
                    </v-img>
                  </a>
                </v-card-text>
                <v-card-text class="py-2 px-3 d-flex">
                  <v-spacer></v-spacer>
                  <a class="a-totalbinhluan" @click="showBinhLuan(item, index)">
                    <p class="mb-0 p-totalbinhluan d-flex justify-end">
                      {{ item.totalBinhLuan }} {{ language.binhLuan }}
                    </p>
                  </a>
                </v-card-text>
                <v-divider class="grey lighten-2 mx-3"></v-divider>
                <v-card-actions class="py-1 d-flex justify-center">
                  <!-- <v-spacer></v-spacer> -->
                  <!-- <v-btn text @click="showBinhLuan(item,index)">
                    <p class="mb-0" style="color:#216fda;"> Bình luận</p>
                  </v-btn>-->
                  <v-btn
                    height="32"
                    text
                    color="#606770"
                    @click="showBinhLuan(item, index)"
                  >
                    <v-icon size="20" color="#606770" left>mdi-chat</v-icon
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
                            >{{ language.xemThemTruoc }}</a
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
                        <template v-if="binhLuan.hocVien">
                          <div class="mr-2 avaBinhLuan">
                            <v-avatar size="38">
                              <v-img
                                :src="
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
                        </template>
                        <div>
                          <template
                            v-if="showBtnEditBinhLuanCuaHocVien(binhLuan)"
                          >
                            <v-menu bottom left transition="slide-y-transition">
                              <template v-slot:activator="{ on }">
                                <v-btn light icon v-on="on">
                                  <v-icon>mdi-dots-horizontal</v-icon>
                                </v-btn>
                              </template>

                              <v-list>
                                <v-list-item
                                  class="itemMenuEdit"
                                  @click="
                                    showModalEditBinhLuan(binhLuan, index)
                                  "
                                >
                                  <v-list-item-title class="titleMenu">{{
                                    language.chinhSua
                                  }}</v-list-item-title>
                                </v-list-item>
                                <v-list-item
                                  class="itemMenuEdit"
                                  @click="
                                    showModalXoaBinhLuan(
                                      binhLuan,
                                      item,
                                      index,
                                      i
                                    )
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
                    <div class="d-flex px-3 py-1 mt-1">
                      <div class="mr-2 avaBinhLuan">
                        <v-avatar size="42">
                          <v-img
                            :src="
                              hocVien && hocVien.linkAnhCaNhan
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
                                guiBinhLuan(
                                  tuongTac.noiDungBinhLuan,
                                  item,
                                  index
                                )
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
              <!-- End Phần bài viết mới nhất -->
            </v-col>
            <!-- Phần hiển thị thông báo, bài viết nổi bật lên laptop -->
            <!-- <v-col cols="12" md="4" class="mt-2 mt-md-3 pa-0 pr-md-3 d-none d-md-block">
              <div class="stickyThongBao">
                <v-card flat outlined class="mb-3">
                  <v-card-title class="px-3 py-0" style="font-size: 14px"> Thông báo <v-icon size="16"
                      color="#0000008a">mdi-bell</v-icon></v-card-title>
                  <v-divider></v-divider>
                  <template v-if="dsThongBao.length !== 0">
                    <v-card flat v-for="(thongBao, iThongBao) in dsThongBao" :key="iThongBao">
                      <v-divider v-if="iThongBao != 0" class="mx-3 grey lighten-2"></v-divider>
                      <v-card-text class="py-2 px-3 d-flex" v-if="iThongBao < 5">
                        <a @click="showModalChiTietTin(thongBao)" v-if="thongBao.tieuDe != null" class="
                                                                        a-baiViet
                                                                        pt-0
                                                                        pb-0
                                                                        px-0
                                                                        mb-0
                                                                        d-flex
                                                                        align-center
                                                                      ">{{ thongBao.tieuDe }}</a>
                        <template v-if="!laHocVien">
                          <v-spacer></v-spacer>
                          <v-menu bottom left transition="slide-y-transition">
                            <template v-slot:activator="{ on }">
                              <v-btn light icon v-on="on" class="d-flex align-center">
                                <v-icon>mdi-dots-horizontal</v-icon>
                              </v-btn>
                            </template>

                            <v-list>
                              <v-list-item class="itemMenuEdit" @click="
                                showModalTaoBaiViet(true, thongBao, iThongBao)
                                ">
                                <v-list-item-title class="titleMenu">
                                  Chỉnh sửa<v-icon size="18">mdi-pencil</v-icon></v-list-item-title>
                              </v-list-item>
                              <v-list-item class="itemMenuEdit" @click="confirmDelete(thongBao)">
                                <v-list-item-title class="titleMenu">Xóa<v-icon
                                    size="18">mdi-delete</v-icon></v-list-item-title>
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
                        Chưa có thông báo
                      </p>
                    </v-card-text>
                  </template>
                </v-card>
                <v-card flat outlined>
                  <v-card-title class="px-3 py-0" style="font-size: 14px">Đáng chú
                    ý<v-icon size="16" color="#0000008a">mdi-alert-box </v-icon></v-card-title>
                  <v-divider></v-divider>
                  <v-card flat v-for="(item, i) in dsThongTinNoiBat" :key="i">
                    <v-divider v-if="i != 0" class="grey lighten-2 mx-3"></v-divider>
                    <v-card-title class="pa-0">
                      <v-list-item class="grow px-3">
                        <v-list-item-avatar size="38" class="mr-2 avaBinhLuan">
                          <v-img :src="item.hocVien && item.hocVien.linkAnhCaNhan
                            ? HOST +
                            '/api/fileupload/download/' +
                            item.hocVien.linkAnhCaNhan
                            : '/static/img/default-avatar.png'
                            "></v-img>
                        </v-list-item-avatar>

                        <v-list-item-content>
                          <v-list-item-title v-if="item.hocVien" class="titleContent">
                            {{
                              item.hocVien ? item.hocVien.hoTen : "Người dùng"
                            }}
                          </v-list-item-title>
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
                              <v-list-item class="itemMenuEdit" @click="showModalTaoBaiViet(true, item, i)">
                                <v-list-item-title class="titleMenu">Chỉnh sửa</v-list-item-title>
                              </v-list-item>
                              <v-list-item class="itemMenuEdit" @click="confirmDelete(item)">
                                <v-list-item-title class="titleMenu">Xóa</v-list-item-title>
                              </v-list-item>
                            </v-list>
                          </v-menu>
                        </template>
                      </v-list-item>
                    </v-card-title>
                    <v-card-text class="pt-0 pb-2 px-3">
                      <a @click="showModalChiTietTin(item)" v-if="item.tieuDe != null"
                        class="a-baiViet pt-0 pb-0 px-0 mb-0">{{ item.tieuDe }}
                      </a>
                    </v-card-text>
                  </v-card>
                </v-card>
              </div>
            </v-col> -->
            <!-- End Phần hiển thị tìm kiếm, thông báo lên laptop -->
          </v-row>
        </v-container>
      </v-col>
      <!-- Nav trên laptop -->
      <v-col cols="3" md="3" xl="3" class="mt-3 px-2 d-none d-md-block">
        <div class="sticky">
          <!-- Phần thông tin học tập -->
          <v-row>
            <v-col cols="24" md="22" xl="14" class="py-0">
              <v-card flat class="background-color">
                <v-card-title
                  class="px-3 py-0"
                  style="font-size: 17px; color: #65676b"
                  >{{ language.thongTinHocTapCuaBan
                  }}<v-icon size="16" color="#65676b"
                    >mdi-calendar-edit</v-icon
                  ></v-card-title
                >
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
            <v-col cols="24" md="22" xl="14">
              <v-card flat class="mt-0 background-color">
                <v-card-title
                  class="px-3 py-0"
                  style="font-size: 17px; color: #65676b"
                >
                  {{ language.danhMuc }}
                  <v-icon size="18" color="#0000008a">mdi-tag-multiple</v-icon>
                </v-card-title>
                <v-divider></v-divider>
                <v-navigation-drawer
                  permanent
                  right
                  height="350"
                  class="background-color"
                >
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
                    <v-list-item-group color="#4267B2">
                      <v-list-item
                        link
                        v-for="(muc, index) in dsMucThongTin"
                        :key="index"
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
        <v-card-text class="pt-3">{{ language.banCoChac }}</v-card-text>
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
            >{{ language.xacNhanXoa }}</v-btn
          >
        </v-card-actions>
      </v-card>
    </v-dialog>

    <modal-tao-bai-viet
      ref="modalTaoBaiViet"
      @create="getThongTin(searchParamsThongTin)"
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
      language: this.$store.state.language().component.bangTin,
      myProfile: {} as any,
      settings: {
        centerMode: true,
        centerPadding: "70px",
        slidesToShow: 4,
        speed: 500,
        autoplay: true,
        arrows: true,
      },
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
      totalItems: 0 as number | any,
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
      language2: this.$store.state.language().layout.newsFeed,
    };
  },
  watch: {
    "$route.params.mucThongTinId": function (newVal) {
      Vue.set(this.searchParamsThongTin, "page", 1);
      this.getThongTin(this.searchParamsThongTin);
    },
  },
  created() {
    // let app = this.$store.state.app;
    // app.chatDrawer = true;
    // this.$store.commit("UPDATE_APP", app);
    this.onUpdateRoles(this.$store.state.user.Profile.UserRoles);
    this.$eventBus.$on("updateRoles", this.onUpdateRoles);
    this.getMucThongTin();
    this.getThongTin(this.searchParamsThongTin);
    this.getThongTinNoiBat();
    this.getThongTinThongBao();
    HocVienApi.getThongTinHocVien()
      .then((res) => {
        this.myProfile = res;
        this.$store.commit("GET_PROFILE_USER", res);
      })
      .catch((res) => {
        this.$snotify.error("Lấy thông tin học viên thất bại!");
      });
  },
  mounted() {},
  methods: {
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
        return this.$moment(date).format("[Hôm qua]");
      else if (totalDays > 1 && totalDays <= 365)
        return this.$moment(date).format("D [tháng] M [lúc] H:mm");
      else if (totalDays > 365)
        return this.$moment(date).format("D [tháng] M, YYYY");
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
          this.$snotify.error("Get bình luận thất bại!");
        });
    },
    getLaiThongTinSauUpdate(item: any) {
      //this.baiVietUpdate = item;
      Vue.set(this.dsThongTin, this.indexUpdate, item);
    },
    getLaiBinhLuanSauKhiXoa(index: number) {
      this.dsThongTin[index].tuongTac.splice(this.indexBinhLuan, 1);
      this.dsThongTin[index].totalBinhLuan -= 1;
    },
    getLaiBinhLuan(index: number) {
      Vue.set(
        this.dsThongTin[index],
        "tuongTac",
        this.dsThongTin[index].tuongTac
      );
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
    guiBinhLuan(noiDungBinhLuan: string, item: ThongTinDTO, index: number) {
      if (
        noiDungBinhLuan == null ||
        noiDungBinhLuan == "" ||
        (noiDungBinhLuan && noiDungBinhLuan.trim() === "")
      ) {
        this.$snotify.error("Hãy viết gì đó!");
      } else {
        let tuongTacNew = {
          thongTinId: item.id,
          noiDungBinhLuan: noiDungBinhLuan,
        } as TuongTacDTO;
        TuongTacApi.createTuongTac(tuongTacNew)
          .then((res) => {
            tuongTacNew = res;
            this.dsThongTin[index].tuongTac.push(tuongTacNew);
            item.totalBinhLuan += 1;
            this.tuongTac.noiDungBinhLuan = "";
            this.getThongTinThongBao();
            this.getThongTinNoiBat();
            //this.$snotify.success("Bình luận thành công!");
          })
          .catch((res) => {
            this.$snotify.error("Bình luận thất bại!");
          });
      }
    },
    // getThongTinMobile(id: number) {
    //   this.searchParamsThongTin.mucThongTinId = id;
    //   this.getThongTin(this.searchParamsThongTin);
    // },
    showModalHienThiAnh(item: any) {
      (this.$refs.modalHienThiAnh as any).show(item);
    },
    showModalEditBinhLuan(item: any, index: number) {
      (this.$refs.modalEditBinhLuan as any).show(item, index);
    },
    showModalXoaBinhLuan(
      item: TuongTacDTO,
      thongtin: ThongTinDTO,
      indexBaiViet: number,
      indexBinhLuan: number
    ) {
      this.indexBinhLuan = indexBinhLuan;
      (this.$refs.modalXoaBinhLuan as any).show(item, thongtin, indexBaiViet);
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
    readMore(item: any, index: number) {
      item.readMore = true;
      Vue.set(this.dsThongTin, index, item);
    },
    thuGon(item: any, index: number) {
      item.readMore = false;
      Vue.set(this.dsThongTin, index, item);
      //console.log(item);
    },
    showBinhLuan(item: any, index: number) {
      if (item.showBinhLuan === undefined) {
        Vue.set(item, "showBinhLuan", true);
        this.getDSTuongTacByThongTinId(item);
      } else {
        Vue.set(item, "showBinhLuan", !item.showBinhLuan);
      }
      Vue.set(
        this.dsThongTin[index],
        "tuongTac",
        this.dsThongTin[index].tuongTac
      );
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
          this.$snotify.error("Get danh sách danh mục thất bại!");
        });
    },
    getHocVien() {
      HocVienApi.getThongTinHocVien()
        .then((res) => {
          this.hocVien = res;
        })
        .catch((res) => {
          this.$snotify.error("Lấy thông tin học viên thất bại!");
        });
    },
    getThongTinHocTap() {
      HocVienApi.getThongTinHocTap()
        .then((res) => {
          this.thongTinHocTap = res;
        })
        .catch((res) => {
          this.$snotify.error("Lấy thông tin học tập thất bại!");
        });
    },
    getThongTin(searchParamsThongTin: GetThongTinParams): void {
      searchParamsThongTin.mucThongTinId = this.$route.params
        .mucThongTinId as any;
      this.loadingBaiViet = true;
      ThongTinApi.getThongTin(searchParamsThongTin)
        .then((res) => {
          this.dsThongTin = res.data;
          this.totalItems = res.pagination.totalItems;
          this.scrollToTop();
          this.loadingBaiViet = false;
        })
        .catch((res) => {
          this.$snotify.error("Get thông tin thất bại!");
          this.loadingBaiViet = false;
        });
    },
    getThongTinNoiBat(): void {
      ThongTinApi.getThongTinNoiBat()
        .then((res) => {
          this.dsThongTinNoiBat = res.data;
        })
        .catch((res) => {
          this.$snotify.error("Get thông tin nổi bật thất bại!");
        });
    },
    getThongTinThongBao(): void {
      ThongTinApi.getThongTinThongBao()
        .then((res) => {
          this.dsThongBao = res.data;
        })
        .catch((res) => {
          this.$snotify.error("Get thông báo thất bại!");
        });
    },
    showModalTaoBaiViet(isUpdate: boolean, item: any, index: number) {
      this.indexUpdate = index;
      (this.$refs.modalTaoBaiViet as any).show(isUpdate, item, this.laHocVien);
    },
    showModalLinkYoutube(isUpdate: boolean, item: any, index: number) {
      this.indexUpdate = index;
      (this.$refs.modalLinkYoutube as any).show(isUpdate, item, this.laHocVien);
    },
    showModalChiTietTin(item: any) {
      (this.$refs.modalChiTietTin as any).show(item, this.laHocVien);
    },
    deleteItem(): void {
      this.deleting = true;
      // call api delete
      ThongTinApi.deleteThongTin(this.selected.id)
        .then((res) => {
          this.$snotify.success("Xóa bài viết thành công!");
          this.getThongTin(this.searchParamsThongTin);
          this.getThongTinNoiBat();
        })
        .catch((res) => {
          this.$snotify.error("Xóa bài viết thất bại!");
        });
      this.dialogConfirmDelete = false;
      this.deleting = false;
    },
    confirmDelete(item: any): void {
      this.selected = item;
      this.dialogConfirmDelete = true;
    },
    updateScrollState(arg: any) {
      if (typeof window === "undefined") return;
      const top = window.pageYOffset || arg.target.scrollTop || 0;
      const scrollHeight = (document.getElementById("divBaiViet") as any)
        .scrollHeight;
      if (
        top >= scrollHeight - 1000 &&
        this.dsThongTin.length < this.totalItems &&
        !this.loadingMore
      ) {
        if (this.searchParamsThongTin && this.searchParamsThongTin.page)
          this.searchParamsThongTin.page++;
        else this.searchParamsThongTin.page = 0;
        this.loadingMore = true;
        ThongTinApi.getThongTin(this.searchParamsThongTin)
          .then((res) => {
            this.dsThongTin.push(...res.data);
            this.loadingMore = false;
          })
          .catch((res) => {
            this.$snotify.error("Get thông tin thất bại!");
            this.loadingMore = false;
          });
      }
    },
  },
});
</script>
<style>
.enterComment > .v-text-field--rounded > .v-input__control > .v-input__slot {
  padding: 0 10px !important;
}

.enterComment .v-text-field .v-input__slot {
  border: 1px solid #68abe2;
  box-shadow: none;
}

.enterComment > .v-text-field > .v-input__control {
  border: 1px solid rgb(206, 206, 206);
}

.enterSearch .v-text-field .v-input__slot {
  box-shadow: none;
}

.cardLoading > .v-skeleton-loader > .v-skeleton-loader__image {
  height: 350px;
}

.trang-tintuc a:hover {
  text-decoration: underline;
}

.aTrangChu {
  color: #90949c !important;
  font-size: 15px !important;
  text-decoration: none;
}

.aTrangChu:hover {
  text-decoration: underline;
}

.a-baiViet {
  color: #216fda;
  font-size: 15px;
  font-weight: 450;
  line-height: 1.38;
}

.itemMenuEdit:hover {
  background-color: #4267b2;
}

.itemMenuEdit:hover .titleMenu {
  color: white;
}

.showAnh:hover {
  width: 100%;
  opacity: 0.8;
  transition: 0.5s all;
  -webkit-transition: 0.5s all;
  -moz-transition: 0.5s all;
  -o-transition: 0.5s all;
  -ms-transition: 0.5s all;
}

.btn-toggle {
  flex-direction: column;
}

.cardComment {
  background-color: #f2f3f5;
  border-radius: 18px;
  box-sizing: border-box;
  color: #1c1e21;
  display: inline-block;
  line-height: 16px;
  max-width: 100%;
  word-wrap: break-word;
  position: relative;
  white-space: normal;
  word-break: break-word;
  padding: 8px 10px;
}

.enterComment {
  width: 100%;
}

.titleContent {
  color: #385898;
  font: bold 15px Helvetica, Arial, sans-serif;
  line-height: 1.38;
  margin-bottom: 2px;
}

.subtitleContent {
  color: #616770 !important;
  font-weight: normal;
  font-size: 13px !important;
}

.commentContent {
  font: 500 14px Helvetica, Arial, sans-serif;
  line-height: 1.38;
  white-space: pre-wrap;
  white-space: -moz-pre-wrap !important;
}

.avaBinhLuan .v-image {
  border: 1px solid rgba(0, 0, 0, 0.1) !important;
}

.lightbox {
  box-shadow: 0 0 20px inset rgba(0, 0, 0, 0.1);
  background-image: linear-gradient(
    to top,
    rgba(0, 0, 0, 0.2) 0%,
    transparent 72px
  );
}

.imgTitle {
  background-image: linear-gradient(
    to bottom right,
    rgba(0, 0, 0, 0.2),
    rgba(0, 0, 0, 0.5)
  );
  border-top-right-radius: 50px;
  /* clip-path: polygon(0 0, 75% 0, 100% 100%, 0% 100%); */
}

.noidung-baiviet {
  margin-bottom: 6px !important;
}

.noidung-baiviet p {
  margin-bottom: 0px !important;
}

.noidung-baiviet img {
  width: 100% !important;
  object-fit: cover;
}

.noidung-baiviet pre code {
  box-shadow: none;
  color: #385898;
  width: 100%;
  font-size: 14px;
  font-weight: 500;
}

.tieude-baiviet {
  font-size: 18px !important;
  font-weight: 550 !important;
}

.link-baiviet {
  font-size: 14px;
  color: #385898 !important;
  text-decoration: none;
}

.link-baiviet:hover {
  text-decoration: underline;
}
</style>
<style scoped>
.container.trang-tintuc {
  max-width: 100%;
}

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

.border-radius15 {
  border-radius: 15px;
}

.background-color {
  background-color: transparent;
}

.img-item {
  height: 250px;
  width: 160px !important;
  justify-content: center;
  display: flex;
  align-items: center;
  padding-left: 10px;
  padding-right: 10px;
}

.img-item div {
  height: 250px;
  border-radius: 10px;
  overflow: hidden;
  justify-content: center;
  display: flex;
  align-items: center;
}

.img-item div:hover {
  cursor: pointer;
}

.img-item img {
  height: 250px;
  width: auto;
}

.input-btn {
  width: 650px;
  border-radius: 20px;
  height: 40px;
  display: flex;
  align-items: center;
  padding-left: 18px;
}

.input-btn span {
  font-size: 16px;
  color: #65676b;
}

.input-btn:hover {
  background-color: #e9ebee;
  cursor: pointer;
}

.create-post {
  display: flex;
  width: 100%;
  flex-direction: row;
  border-top: 1px solid #eeeff3;
  align-items: center;
  height: 64px;
}

.create-post .option {
  width: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 10px;
  height: 54px;
}

.create-post .option:hover {
  cursor: pointer;
  background-color: #eeeff3;
}

.create-post .option div img {
  height: 26px;
  width: auto;
  vertical-align: middle;
}

.create-post .option div span {
  font-size: 15px;
  color: #65676b;
  vertical-align: middle;
  margin-left: 4px;
}
</style>
