<template>
  <div class="page-trang-ca-nhan">
    <div style="background-color: black" class="mx-md-n3">
      <!-- Phần ảnh bìa + ảnh avatar -->
      <div class="boxAnhBia">
        <v-container class="pa-0">
          <div class="mx-md-12">
            <!-- Phần ảnh bìa -->
            <v-img
              class="d-none d-md-block img-anh-bia mx-auto"
              height="390"
              width="950"
              :src="
                taiKhoan.linkAnhBia
                  ? HOST + '/api/fileupload/download/' + taiKhoan.linkAnhBia
                  : ''
              "
              :alt="language.anhBia"
            ></v-img>
            <v-img
              class="d-flex d-md-none img-anh-bia-dt"
              :alt="language.anhBia"
              height="240"
              :src="
                taiKhoan.linkAnhBia
                  ? HOST + '/api/fileupload/download/' + taiKhoan.linkAnhBia
                  : HOST + '/api/fileupload/download/l3ek0q53m5t6wgwkba2v'
              "
            ></v-img>
            <!-- End Phần ảnh bìa -->
            <div class="boxAvatar">
              <v-row>
                <!-- Phần avatar -->
                <v-col
                  cols="12"
                  class="d-flex pr-md-0 py-10 py-md-3 justify-center"
                >
                  <div>
                    <a class="a-avatar">
                      <v-avatar size="180">
                        <v-img
                          class="grey lighten-3"
                          :src="
                            taiKhoan.linkAnhDaiDien
                              ? HOST +
                                '/api/fileupload/download/' +
                                taiKhoan.linkAnhDaiDien
                              : '/static/img/default-avatar.png'
                          "
                        />
                      </v-avatar>
                    </a>
                  </div>
                </v-col>
                <!-- End Phần avatar -->
                <!-- Phần tên, biệt danh, btn chỉnh sửa -->
                <v-row>
                  <v-col
                    cols="12"
                    class="d-flex justify-center pa-0 pb-3"
                    v-if="taiKhoan.hocVien"
                  >
                    <p class="p-Name mb-0 pt-5 pb-4 mt-n12 mt-md-n4">
                      {{ taiKhoan.hocVien.hoTen }}
                    </p>
                    <p
                      v-if="taiKhoan.bietDanh"
                      class="biet-danh d-none d-md-block mb-0 mt-1 ml-2"
                    >
                      ({{ taiKhoan ? taiKhoan.bietDanh : "" }})
                    </p>
                  </v-col>

                  <v-col
                    cols="12"
                    class="d-flex d-md-none justify-center pa-0 mt-n5"
                    v-if="taiKhoan.bietDanh"
                  >
                    <p class="biet-danh mb-0">
                      ({{ taiKhoan ? taiKhoan.bietDanh : "" }})
                    </p>
                  </v-col>
                  <v-col
                    v-if="checkRoles(['Admin', 'TroGiang'])"
                    cols="12"
                    md="4"
                    class="d-flex justify-center justify-md-start pa-0 pl-md-12 mt-2 mt-md-n6"
                  >
                    <v-btn
                      v-if="
                        taiKhoan &&
                        taiKhoan.hocVien &&
                        taiKhoan.hocVien.linkFaceBook
                      "
                      :href="taiKhoan.hocVien.linkFaceBook"
                      target="_blank"
                      color="#4267B2"
                      icon
                      class="ma-0 ml-4"
                    >
                      <v-icon size="39">mdi-facebook-box</v-icon>
                    </v-btn>
                    <v-btn
                      color="primary"
                      icon
                      @click="showModalThemSua(true, taiKhoan.hocVienId)"
                      class="ma-0 ml-md-2"
                    >
                      <v-icon size="39">mdi-account</v-icon>
                    </v-btn>
                  </v-col>
                  <v-col
                    cols="12"
                    md="4"
                    class="d-flex justify-center pa-0 mt-md-n6"
                    v-if="taiKhoan.tieuSuCaNhan"
                  >
                    <p class="mb-0 p-gioithieu py-1 mx-1 mb-4">
                      {{ taiKhoan.tieuSuCaNhan }}
                    </p>
                  </v-col>
                  <v-col
                    cols="12"
                    class="d-flex justify-center py-2"
                    v-if="checkTaiKhoan()"
                  >
                    <v-btn
                      class="btn-update-info mb-2 mt-n4"
                      color="#E4E6EB"
                      light
                      @click.native="showModalEditTrangCaNhan()"
                    >
                      <v-icon left small>edit</v-icon
                      >{{ language.chinhSuaTrangCaNhan }}
                    </v-btn>
                  </v-col>
                </v-row>
                <!-- End Phần tên, biệt danh, btn chỉnh sửa -->
              </v-row>
            </div>
          </div>
        </v-container>
      </div>
      <!-- End Phần ảnh bìa + ảnh avatar -->
    </div>
    <v-container :class="checkTaiKhoan() ? 'pt-1' : 'pt-0'">
      <v-row class="trang-ca-nhan">
        <v-card
          flat
          class="mx-auto"
          width="910"
          style="box-shadow: none; background: none"
        >
          <v-row>
            <!-- Phần giới thiệu trên đt -->
            <v-row class="d-flex d-md-none px-3">
              <v-col cols="12" class="pt-3 pb-1">
                <v-card class="mb-4">
                  <v-card-title class="px-3 pt-3 pb-1 title-right">{{
                    language.gioiThieu
                  }}</v-card-title>
                  <v-card-text class="px-3 pt-0">
                    <template v-if="taiKhoan.hocVien">
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.tinhThanh"
                      >
                        <v-icon left class="mb-1">mdi-home</v-icon
                        >{{ "Sống tại" }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.tinhThanh
                            ? taiKhoan.hocVien.tinhThanh.tenTinhThanh
                            : ""
                        }}</span>
                      </p>
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.tinhThanh"
                      >
                        <v-icon left class="mb-1">mdi-map-marker</v-icon
                        >{{ language.denTu }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.tinhThanh
                            ? taiKhoan.hocVien.tinhThanh.tenTinhThanh
                            : ""
                        }}</span>
                      </p>
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.truongDaiHoc"
                      >
                        <v-icon left class="mb-1">mdi-school</v-icon
                        >{{ language.hocTai }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.truongDaiHoc
                            ? taiKhoan.hocVien.truongDaiHoc.tenTruongDaiHoc
                            : ""
                        }}</span>
                      </p>
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.dangKyHoc"
                      >
                        <v-icon left class="mb-1">business_center</v-icon
                        >{{ language.khoaHocHienTai }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.dangKyHoc &&
                          taiKhoan.hocVien.dangKyHoc.length !== 0
                            ? taiKhoan.hocVien.dangKyHoc[0].tenKhoaHoc
                            : ""
                        }}</span>
                      </p>
                    </template>
                  </v-card-text>
                </v-card>
                <v-card v-if="danhSachDangKyHoc">
                  <v-card-title class="px-3 pt-3 pb-1 title-right"
                    >Khóa học hiện tại</v-card-title
                  >
                  <v-card-subtitle class="px-3 pt-3 pb-1"
                    >{{
                      danhSachDangKyHoc && danhSachDangKyHoc.length !== 0
                        ? danhSachDangKyHoc.length
                        : 0
                    }}
                    khóa</v-card-subtitle
                  >
                  <v-card-text class="px-3 pt-0">
                    <p
                      class="mb-0 p-nhom py-1"
                      v-for="khoaHoc in danhSachDangKyHoc"
                      :key="khoaHoc.id"
                    >
                      <router-link
                        class="text-decoration--none"
                        :to="
                          checkRoles(['Admin', 'TroGiang'])
                            ? `/giamsat/hocvien/${taiKhoan.hocVienId}/khoahoc/${khoaHoc.id}`
                            : `/hocvien/khoahoc/${khoaHoc.id}`
                        "
                        >{{ khoaHoc.tenKhoa }}</router-link
                      >
                    </p>
                  </v-card-text>
                </v-card>
                <!-- <v-card class="mb-4">
                  <v-card-title class="px-3 pt-3 pb-1 title-right">
                    Nhóm
                    <v-spacer></v-spacer>
                    <v-tooltip top>
                      <template v-slot:activator="{ on }">
                        <v-btn class="ma-0" small icon v-on="on">
                          <v-icon>add</v-icon>
                        </v-btn>
                      </template>
                      <span>Tạo nhóm</span>
                    </v-tooltip>
                  </v-card-title>
                  <v-card-subtitle class="px-3 pt-3 pb-1">4 nhóm</v-card-subtitle>
                  <v-card-text class="px-3 pt-0">
                    <p class="mb-0 p-nhom py-1">Nhóm những người đam mê lập trình</p>
                    <p class="mb-0 p-nhom py-1">Kiến thức là vô tận</p>
                    <p class="mb-0 p-nhom py-1">Chia sẻ kiến thức lập trình</p>
                  </v-card-text>
                </v-card>
                <v-card>
                  <v-card-title class="px-3 pt-3 pb-1 title-right">Công việc của tôi</v-card-title>
                  <v-card-subtitle class="px-3 pt-3 pb-1">2 công việc</v-card-subtitle>
                  <v-card-text class="px-3 pt-0">
                    <p class="mb-0 p-nhom py-1">Viết bài</p>
                    <p class="mb-0 p-nhom py-1">Chia sẻ</p>
                  </v-card-text>
                </v-card>-->
              </v-col>
            </v-row>
            <!-- End Phần giới thiệu trên đt -->
            <v-col cols="12" md="7" class="pl-md-0">
              <v-row v-if="checkTaiKhoan()">
                <v-col cols="12" class="mx-md-8 pr-md-8 py-0">
                  <!-- Phần tạo bài viết -->
                  <v-card class="mb-4">
                    <v-card-title class="px-4 pt-3 pb-0 title-right">{{
                      language.taoBaiViet
                    }}</v-card-title>
                    <v-card-text class="pt-3 px-4 pb-1">
                      <div class="d-flex text-taobaiviet">
                        <v-avatar size="46" class="mr-2 avaBinhLuan">
                          <v-img
                            :src="
                              taiKhoanCuaToi.linkAnhDaiDien
                                ? HOST +
                                  '/api/fileupload/download/' +
                                  taiKhoanCuaToi.linkAnhDaiDien
                                : '/static/img/default-avatar.png'
                            "
                          ></v-img>
                        </v-avatar>
                        <v-text-field
                          rounded
                          background-color="#F2F3F5"
                          height="46"
                          :placeholder="language.banDangNghiGi"
                          class="mt-0"
                          @click="showModalTaoBaiViet(false, {})"
                        ></v-text-field>
                      </div>
                    </v-card-text>
                  </v-card>
                  <!-- End Phần tạo bài viết -->
                </v-col>
              </v-row>
              <!-- Phần bài viết -->
              <v-timeline
                align-top
                dense
                class="pt-0 ml-n4 ml-md-0 timeline-baiviet"
                v-if="baiViets"
              >
                <v-timeline-item
                  class="pb-0"
                  fill-dot
                  small
                  v-for="(nhomBaiViet, indexNhomBV) in dsBaiVietTheoNgay"
                  :key="indexNhomBV"
                >
                  <v-row class="px-3 px-md-0">
                    <v-col cols="12" class="pt-0 pl-1 pl-md-4 pb-2">
                      <strong>{{ formatDate(nhomBaiViet.ngay) }}</strong>
                    </v-col>
                    <v-col
                      cols="12"
                      class="pa-0"
                      v-for="(item, indexBV) in nhomBaiViet.danhSachBaiViet"
                      :key="indexBV"
                    >
                      <v-card class="mb-4 ml-md-4">
                        <v-card-title class="pa-0">
                          <v-list-item class="grow px-4">
                            <v-list-item-avatar
                              size="46"
                              class="mr-2 mt-3 avaBinhLuan"
                              v-if="item.taiKhoanMXH"
                            >
                              <v-img
                                :src="
                                  item.taiKhoanMXH.linkAnhDaiDien
                                    ? HOST +
                                      '/api/fileupload/download/' +
                                      item.taiKhoanMXH.linkAnhDaiDien
                                    : '/static/img/default-avatar.png'
                                "
                              ></v-img>
                            </v-list-item-avatar>
                            <v-list-item-content>
                              <router-link
                                v-if="item.taiKhoanMXH.hocVien"
                                class="mb-0 a-creatorContent"
                                :to="`/profile/${item.taiKhoanMXH.hocVien.account}`"
                              >
                                <v-list-item-title class="creatorContent">{{
                                  item.taiKhoanMXH.hocVien
                                    ? item.taiKhoanMXH.hocVien.hoTen
                                    : ""
                                }}</v-list-item-title>
                              </router-link>
                              <v-list-item-subtitle class="timeContent">{{
                                item.thoiGianTao
                                  ? dateDiff(item.thoiGianTao)
                                  : ""
                              }}</v-list-item-subtitle>
                            </v-list-item-content>

                            <template v-if="showBtnEditBaiVietCuaHocVien(item)">
                              <v-spacer></v-spacer>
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

                                <v-list nav width="120">
                                  <v-list-item
                                    @click="showModalTaoBaiViet(true, item)"
                                  >
                                    <v-list-item-title>{{
                                      language.chinhSua
                                    }}</v-list-item-title>
                                  </v-list-item>
                                  <v-list-item @click="confirmDelete(item)">
                                    <v-list-item-title>{{
                                      language.xoa
                                    }}</v-list-item-title>
                                  </v-list-item>
                                </v-list>
                              </v-menu>
                            </template>
                          </v-list-item>
                        </v-card-title>
                        <!-- Phần nội dung bài viết -->
                        <v-card-text class="pt-0 pb-2 px-4" v-if="item.noiDung">
                          <div
                            v-if="item.noiDung.length > 500 && !item.readMore"
                          >
                            <p
                              class="mb-0 p-noidung"
                              v-html="item.noiDung.slice(0, 500) + '...'"
                            ></p>
                            <div>
                              <a
                                @click="readMore(item, indexNhomBV, indexBV)"
                                class="a-readMore"
                                >{{ language.xemThem }}</a
                              >
                            </div>
                          </div>
                          <div v-else-if="item.noiDung.length > 1500">
                            <p class="mb-0 p-noidung" v-html="item.noiDung"></p>
                            <div>
                              <a
                                @click="thuGon(item, indexNhomBV, indexBV)"
                                class="a-readMore"
                                >{{ language.anBot }}</a
                              >
                            </div>
                          </div>
                          <div v-else>
                            <p class="mb-0 p-noidung" v-html="item.noiDung"></p>
                          </div>
                        </v-card-text>
                        <!-- End Phần nội dung bài viết -->
                        <!-- Phần ảnh bài viết -->
                        <v-card-text class="pa-0" v-if="item.linkAnhBaiViet">
                          <v-img
                            class="showAnh"
                            :src="
                              item.linkAnhBaiViet
                                ? HOST +
                                  '/api/fileupload/download/' +
                                  item.linkAnhBaiViet
                                : ''
                            "
                          ></v-img>
                        </v-card-text>
                        <!-- End Phần ảnh bài viết -->
                        <v-card-text class="pt-3 pb-2 px-4 d-flex">
                          <v-menu
                            offset-x
                            bottom
                            open-on-hover
                            open-delay="300"
                            transition="slide-y-transition"
                          >
                            <template v-slot:activator="{ on }">
                              <div class="icon-heart">
                                <v-icon
                                  class="inner-icon-heart"
                                  size="12"
                                  dark
                                  left
                                  >mdi-heart</v-icon
                                >
                              </div>
                              <a>
                                <p class="mb-0 p-totalLike" v-on="on">
                                  {{
                                    item.camXucBaiVietMXH
                                      ? item.camXucBaiVietMXH.length
                                      : 0
                                  }}
                                </p>
                              </a>
                            </template>
                            <v-card class="py-2 px-4" dark>
                              <v-card-text
                                class="pa-0"
                                v-if="item.camXucBaiVietMXH"
                              >
                                <div
                                  v-for="(
                                    camXuc, indexCamXuc
                                  ) in item.camXucBaiVietMXH"
                                  :key="indexCamXuc"
                                >
                                  <router-link
                                    class="mb-0 a-creatorContent"
                                    v-if="camXuc.taiKhoanMXH.hocVien"
                                    :to="`/profile/${camXuc.taiKhoanMXH.hocVien.account}`"
                                  >
                                    <p style="color: #ffffff" class="mb-0">
                                      {{ checkNameInDsCamXucBaiViet(camXuc) }}
                                    </p>
                                  </router-link>
                                </div>
                              </v-card-text>
                            </v-card>
                          </v-menu>
                          <v-spacer></v-spacer>
                          <a
                            class="a-totalbinhluan"
                            @click="showBinhLuan(item, indexNhomBV, indexBV)"
                          >
                            <p class="mb-0 p-totalbinhluan d-flex justify-end">
                              {{ item.totalBinhLuan }} {{ language.binhLuan }}
                            </p>
                          </a>
                        </v-card-text>
                        <v-divider class="grey lighten-2 mx-4"></v-divider>
                        <v-card-actions
                          class="py-1 d-flex justify-space-around"
                        >
                          <v-btn
                            text
                            color="#606770"
                            @click="onChangeCamXucBaiViet(item)"
                          >
                            <v-icon
                              :color="
                                checkLiked(item) || item.liked
                                  ? '#ED4956'
                                  : '#606770'
                              "
                              left
                              >{{
                                checkLiked(item) || item.liked
                                  ? "mdi-heart"
                                  : "mdi-heart-outline"
                              }}</v-icon
                            >{{ language.yeuThich }}
                          </v-btn>
                          <v-btn
                            text
                            color="#606770"
                            @click="showBinhLuan(item, indexNhomBV, indexBV)"
                          >
                            <v-icon color="#606770" left
                              >mdi-comment-outline</v-icon
                            >{{ language.binhLuan }}
                          </v-btn>
                        </v-card-actions>

                        <!-- Phần bình luận -->
                        <v-expand-transition>
                          <div v-if="item.showBinhLuan">
                            <v-divider
                              class="grey lighten-2 mb-2 mx-4"
                            ></v-divider>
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
                                class="px-4 py-0 d-flex justify-space-between"
                                v-if="showTagReadMoreBinhLuan(item)"
                              >
                                <div>
                                  <a
                                    style="
                                      font-size: 15px;
                                      font-weight: 500;
                                      color: #65676b;
                                    "
                                    @click="getDSBinhLuanByBaiViet(item)"
                                    >{{ language.xemThemBinhLuanTruoc }}</a
                                  >
                                </div>
                                <div v-if="item.binhLuanBaiVietMXH">
                                  <a class="mb-0 a-totalbinhluan">
                                    <p class="mb-0 p-totalbinhluan pt-1">
                                      {{ item.binhLuanBaiVietMXH.length }}/{{
                                        item.totalBinhLuan
                                      }}
                                    </p>
                                  </a>
                                </div>
                              </div>
                              <div
                                class="d-flex px-4 py-1"
                                v-for="(
                                  binhLuan, indexBL
                                ) in item.binhLuanBaiVietMXH"
                                :key="indexBL"
                              >
                                <template v-if="binhLuan.taiKhoanMXH">
                                  <div class="mr-2 avaBinhLuan">
                                    <v-avatar size="36">
                                      <v-img
                                        :src="
                                          binhLuan.taiKhoanMXH.linkAnhDaiDien
                                            ? HOST +
                                              '/api/fileupload/download/' +
                                              binhLuan.taiKhoanMXH
                                                .linkAnhDaiDien
                                            : '/static/img/default-avatar.png'
                                        "
                                      />
                                    </v-avatar>
                                  </div>
                                  <div>
                                    <div class="cardComment">
                                      <router-link
                                        class="mb-0 a-creatorContent"
                                        v-if="binhLuan.taiKhoanMXH.hocVien"
                                        :to="`/profile/${binhLuan.taiKhoanMXH.hocVien.account}`"
                                      >
                                        <b class="creatorComment">{{
                                          binhLuan.taiKhoanMXH.hocVien.hoTen
                                        }}</b>
                                      </router-link>
                                      <pre class="contentComment">{{
                                        binhLuan.noiDungBinhLuan
                                      }}</pre>
                                    </div>
                                    <div>
                                      <v-card-subtitle class="pa-0 px-3">{{
                                        binhLuan.thoiGianTao
                                          ? dateDiff(binhLuan.thoiGianTao)
                                          : ""
                                      }}</v-card-subtitle>
                                    </div>
                                  </div>
                                </template>

                                <div>
                                  <template
                                    v-if="
                                      showBtnEditBinhLuanCuaHocVien(binhLuan)
                                    "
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

                                      <v-list nav>
                                        <v-list-item
                                          @click="
                                            showModalEditBinhLuan(
                                              binhLuan,
                                              indexNhomBV,
                                              indexBV
                                            )
                                          "
                                        >
                                          <v-list-item-title>{{
                                            language.chinhSua
                                          }}</v-list-item-title>
                                        </v-list-item>
                                        <v-list-item
                                          @click="
                                            showModalXoaBinhLuan(
                                              binhLuan,
                                              indexNhomBV,
                                              indexBV,
                                              indexBL
                                            )
                                          "
                                        >
                                          <v-list-item-title>{{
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
                            <div class="d-flex px-3 py-1">
                              <div class="mr-2 avaBinhLuan">
                                <v-avatar size="42">
                                  <v-img
                                    :src="
                                      taiKhoanCuaToi.linkAnhDaiDien
                                        ? HOST +
                                          '/api/fileupload/download/' +
                                          taiKhoanCuaToi.linkAnhDaiDien
                                        : '/static/img/default-avatar.png'
                                    "
                                  ></v-img>
                                </v-avatar>
                              </div>
                              <div class="enterComment">
                                <v-textarea
                                  v-model="noiDungBinhLuan"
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
                                        background: linear-gradient(
                                          #34b9e5,
                                          #0089dc
                                        );
                                      "
                                      @click.native="
                                        guiBinhLuan(
                                          noiDungBinhLuan,
                                          item,
                                          indexNhomBV,
                                          indexBV
                                        )
                                      "
                                    >
                                      <v-icon>mdi-send</v-icon>
                                    </v-btn>
                                  </template>
                                </v-textarea>
                              </div>
                            </div>
                            <!-- End Phần viết bình luận-->
                          </div>
                        </v-expand-transition>
                        <!-- End Phần bình luận -->
                      </v-card>
                    </v-col>
                  </v-row>
                </v-timeline-item>
              </v-timeline>
              <!-- End Phần bài viết -->
            </v-col>
            <!-- Phần giới thiệu trên PC -->
            <v-col
              cols="12"
              md="5"
              :class="
                checkTaiKhoan()
                  ? 'pr-md-6 pl-md-4 d-none d-md-block'
                  : 'pr-md-6 pl-md-4 mt-8 d-none d-md-block'
              "
            >
              <div class="sticky">
                <v-card class="mb-4">
                  <v-card-title class="px-3 pt-3 pb-1 title-right">{{
                    language.gioiThieu
                  }}</v-card-title>
                  <v-card-text class="px-3 pt-0">
                    <template v-if="taiKhoan.hocVien">
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.tinhThanh"
                      >
                        <v-icon left class="mb-1">mdi-home</v-icon
                        >{{ language.songTai }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.tinhThanh
                            ? taiKhoan.hocVien.tinhThanh.tenTinhThanh
                            : ""
                        }}</span>
                      </p>
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.tinhThanh"
                      >
                        <v-icon left class="mb-1">mdi-map-marker</v-icon
                        >{{ language.denTu }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.tinhThanh
                            ? taiKhoan.hocVien.tinhThanh.tenTinhThanh
                            : ""
                        }}</span>
                      </p>
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.truongDaiHoc"
                      >
                        <v-icon left class="mb-1">mdi-school</v-icon
                        >{{ language.hocTai }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.truongDaiHoc
                            ? taiKhoan.hocVien.truongDaiHoc.tenTruongDaiHoc
                            : ""
                        }}</span>
                      </p>
                      <p
                        class="mb-0 p-gioithieu py-1"
                        v-if="taiKhoan.hocVien.dangKyHoc"
                      >
                        <v-icon left class="mb-1">business_center</v-icon
                        >{{ language.khoaHocHienTai }}
                        <span class="inner-p-gioithieu">{{
                          taiKhoan.hocVien.dangKyHoc &&
                          taiKhoan.hocVien.dangKyHoc.length !== 0
                            ? taiKhoan.hocVien.dangKyHoc[0].tenKhoaHoc
                            : ""
                        }}</span>
                      </p>
                    </template>
                  </v-card-text>
                </v-card>
                <v-card class="mb-4" v-if="danhSachDangKyHoc">
                  <v-card-title class="px-3 pt-3 pb-1 title-right">{{
                    language.khoaHocHienTai
                  }}</v-card-title>
                  <v-card-subtitle class="px-3 pt-3 pb-1"
                    >{{
                      danhSachDangKyHoc && danhSachDangKyHoc.length !== 0
                        ? danhSachDangKyHoc.length
                        : 0
                    }}
                    khóa</v-card-subtitle
                  >
                  <v-card-text class="px-3 pt-0">
                    <p
                      class="mb-0 p-nhom py-1"
                      v-for="khoaHoc in danhSachDangKyHoc"
                      :key="khoaHoc.id"
                    >
                      <router-link
                        class="text-decoration--none"
                        :to="
                          checkRoles(['Admin', 'TroGiang'])
                            ? `/giamsat/hocvien/${taiKhoan.hocVienId}/khoahoc/${khoaHoc.id}`
                            : `/hocvien/khoahoc/${khoaHoc.id}`
                        "
                        >{{ khoaHoc.tenKhoa }}</router-link
                      >
                    </p>
                  </v-card-text>
                </v-card>
              </div>
            </v-col>
            <!-- End Phần giới thiệu trên PC -->
          </v-row>
        </v-card>
      </v-row>
    </v-container>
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
            >Hủy</v-btn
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
    <modal-edit-trang-ca-nhan
      ref="modalEditTrangCaNhan"
      @updated="getTaiKhoanByUsername"
      @updated1="getBaiVietMXHByUsername(getBaiVietMXHByUsernameParams)"
    ></modal-edit-trang-ca-nhan>
    <modal-tao-bai-vietmxh
      ref="modalTaoBaiVietmxh"
      @updated="getBaiVietMXHByUsername(getBaiVietMXHByUsernameParams)"
    ></modal-tao-bai-vietmxh>
    <modal-edit-binh-luanmxh
      ref="modalEditBinhLuanmxh"
      @getLaiBinhLuan="getLaiBinhLuan"
    ></modal-edit-binh-luanmxh>
    <modal-xoa-binh-luanmxh
      ref="modalXoaBinhLuanmxh"
      @getLaiBinhLuanSauKhiXoa="getLaiBinhLuanSauKhiXoa"
    ></modal-xoa-binh-luanmxh>
    <modal-quan-ly-hoc-vien
      ref="modalQuanLyHocVien"
      @updated="getTaiKhoanByUsername(taiKhoan.hocVien.account)"
    ></modal-quan-ly-hoc-vien>
  </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import TaiKhoanMXHApi from "@/apiResources/TaiKhoanMXHApi";
import BaiVietMXHApi, {
  GetBaiVietMXHByUsernameParams,
} from "@/apiResources/BaiVietMXHApi";
import BinhLuanBaiVietMXHApi from "@/apiResources/BinhLuanBaiVietMXHApi";
import CamXucBaiVietMXHApi from "@/apiResources/CamXucBaiVietMXHApi";
import HocVienApi from "@/apiResources/HocVienApi";
import ModalTaoBaiVietmxh from "./ModalTaoBaiVietmxh.vue";
import ModalEditBinhLuanmxh from "./ModalEditBinhLuanmxh.vue";
import ModalXoaBinhLuanmxh from "./ModalXoaBinhLuanmxh.vue";
import ModalEditTrangCaNhan from "./ModalEditTrangCaNhan.vue";
import ModalQuanLyHocVien from "@/components/NguoiDung/ModalQuanLyHocVien.vue";
import { BaiVietMXHDTO } from "../../models/BaiVietMXHDTO";
import { TaiKhoanMXHDTO } from "../../models/TaiKhoanMXHDTO";
import { BinhLuanBaiVietMXHDTO } from "../../models/BinhLuanBaiVietMXHDTO";
import { CamXucBaiVietMXHDTO } from "../../models/CamXucBaiVietMXHDTO";
export default Vue.extend({
  components: {
    ModalTaoBaiVietmxh,
    ModalEditBinhLuanmxh,
    ModalXoaBinhLuanmxh,
    ModalEditTrangCaNhan,
    ModalQuanLyHocVien,
  },
  data() {
    return {
      dialogConfirmDelete: false,
      like: false,
      loadingBinhLuan: false,
      noiDungBinhLuan: "",
      taiKhoan: {} as TaiKhoanMXHDTO,
      taiKhoanCuaToi: {} as TaiKhoanMXHDTO,
      baiViets: [] as BaiVietMXHDTO[],
      dsBaiVietTheoNgay: [] as any[],
      HOST: process.env.VUE_APP_ROOT_API,
      getBaiVietMXHByUsernameParams: {
        itemsPerPage: -1,
      } as GetBaiVietMXHByUsernameParams,
      itemPerPage: 10 as number,
      deleting: false,
      selected: {} as any,
      currIndexNhomBV: -1,
      indexBinhLuanSelected: -1,
      danhSachDangKyHoc: [] as any[],
      language: this.$store.state.language().component.trangCaNhan,
    };
  },
  watch: {
    "$route.params.username": function (newVal) {
      this.getTaiKhoanByUsername(newVal);
      Vue.set(this.getBaiVietMXHByUsernameParams, "username", newVal);
      this.getBaiVietMXHByUsername(this.getBaiVietMXHByUsernameParams);
      this.goToTop();
    },
  },
  created() {
    console.log(this.$store.state.language().component.trangCaNhan);

    // Vue.set(
    //   this.getBaiVietMXHByUsernameParams,
    //   "username",
    //   this.$route.params.username
    // );
    this.getTaiKhoanByUsername(this.$route.params.username);
    this.getBaiVietMXHByUsername({
      username: this.$route.params.username,
    } as GetBaiVietMXHByUsernameParams);
  },
  mounted() {},
  computed: {
    currentRoles() {
      return this.$store.state.user.Profile.UserRoles;
    },
  },
  methods: {
    getDanhSachDangKyHoc(hocVienId: number) {
      HocVienApi.getDanhSachKhoaHocHocVien(hocVienId, { itemsPerPage: -1 })
        .then((res) => {
          this.danhSachDangKyHoc = res.data;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layDanhSachKhoaHocThatBai);
        });
    },
    showModalThemSua(isUpdate: boolean, item: any) {
      (this.$refs.modalQuanLyHocVien as any).show(isUpdate, item);
    },
    checkLiked(baiViet: BaiVietMXHDTO) {
      if (baiViet.camXucBaiVietMXH) {
        if (
          baiViet.camXucBaiVietMXH.findIndex(
            (x) => x.taiKhoanMXHId === this.taiKhoanCuaToi.id
          ) !== -1
        ) {
          Vue.set(baiViet, "liked", true);
        } else {
          Vue.set(baiViet, "liked", false);
          return false;
        }
      } else return false;
    },
    checkNameInDsCamXucBaiViet(camXucBaiViet: CamXucBaiVietMXHDTO) {
      if (camXucBaiViet.taiKhoanMXHId === this.taiKhoanCuaToi.id)
        return this.language.ban;
      if (camXucBaiViet.taiKhoanMXH.hocVien)
        return camXucBaiViet.taiKhoanMXH.hocVien.hoTen;
      return "Unknown";
    },
    onChangeCamXucBaiViet(item: BaiVietMXHDTO) {
      // debugger
      if (item.liked === undefined) {
        Vue.set(item, "liked", true);
      } else {
        Vue.set(item, "liked", !item.liked);
      }
      let newCamXuc = {
        loaiCamXuc: item.liked ? 1 : 0,
      } as CamXucBaiVietMXHDTO;

      CamXucBaiVietMXHApi.createCamXucBaiVietMXH(item.id, newCamXuc)
        .then((res) => {
          newCamXuc = res;
          item.camXucBaiVietMXH = item.camXucBaiVietMXH || [];
          if (
            item.camXucBaiVietMXH.findIndex(
              (x) => x.taiKhoanMXHId === newCamXuc.taiKhoanMXHId
            ) === -1
          ) {
            item.camXucBaiVietMXH.push(newCamXuc);
          } else {
            item.camXucBaiVietMXH.splice(
              item.camXucBaiVietMXH.indexOf(newCamXuc),
              1
            );
          }
        })
        .catch((res) => {
          this.$snotify.error(this.language.thaTimThatBai);
        });
    },
    scrollToTop() {
      window.scrollTo(0, 0);
    },
    goToTop() {
      this.$vuetify.goTo(0, { easing: "easeInOutCubic", duration: 700 });
    },
    showBinhLuan(item: any, indexNhomBV: number, indexBV: number) {
      if (item.showBinhLuan === undefined) {
        Vue.set(item, "showBinhLuan", true);
        this.getDSBinhLuanByBaiViet(item);
      } else {
        Vue.set(item, "showBinhLuan", !item.showBinhLuan);
      }
      // Vue.set(
      //   this.dsThongTin[index],
      //   "tuongTac",
      //   this.dsThongTin[index].tuongTac
      // );
    },
    guiBinhLuan(
      noiDungBinhLuan: string,
      item: BaiVietMXHDTO,
      indexNhomBV: number,
      indexBV: number
    ) {
      if (
        noiDungBinhLuan == null ||
        noiDungBinhLuan == "" ||
        (noiDungBinhLuan && noiDungBinhLuan.trim() === "")
      ) {
        this.$snotify.error(this.language.hayVietGiDo);
      } else {
        let newBinhLuan = {
          baiVietMXHId: item.id,
          noiDungBinhLuan: noiDungBinhLuan,
        } as BinhLuanBaiVietMXHDTO;
        BinhLuanBaiVietMXHApi.createBinhLuanBaiVietMXH(newBinhLuan)
          .then((res) => {
            newBinhLuan = res;
            this.dsBaiVietTheoNgay[indexNhomBV].danhSachBaiViet[
              indexBV
            ].binhLuanBaiVietMXH.push(newBinhLuan);
            item.totalBinhLuan += 1;
            this.noiDungBinhLuan = "";
            //this.$snotify.success("Bình luận thành công!");
          })
          .catch((res) => {
            this.$snotify.error(this.language.binhLuanThatBai);
          });
      }
    },
    getDSBinhLuanByBaiViet(item: BaiVietMXHDTO) {
      this.loadingBinhLuan = true;
      let totalPage =
        item.totalBinhLuan % this.itemPerPage === 0
          ? Math.floor(item.totalBinhLuan / this.itemPerPage)
          : Math.floor(item.totalBinhLuan / this.itemPerPage) + 1;
      if (item.totalBinhLuan === 0) {
        totalPage = 1;
      }
      BinhLuanBaiVietMXHApi.getBinhLuanByBaiVietMXHId(item.id, {
        itemsPerPage: this.itemPerPage,
        page: item.currPage !== undefined ? item.currPage - 1 : totalPage,
        totalPages: totalPage,
      })
        .then((res) => {
          item.binhLuanBaiVietMXH = item.binhLuanBaiVietMXH || [];
          item.currPage = res.pagination.page;
          item.binhLuanBaiVietMXH.unshift(...res.data);
          this.loadingBinhLuan = false;
        })
        .catch((res) => {
          this.loadingBinhLuan = false;
          this.$snotify.error(this.language.layBinhLuanThatBai);
        });
    },
    showTagReadMoreBinhLuan(item: BaiVietMXHDTO) {
      if (
        item.binhLuanBaiVietMXH &&
        item.binhLuanBaiVietMXH.length !== item.totalBinhLuan
      ) {
        return true;
      } else return false;
    },
    readMore(item: any, indexNhomBV: number, indexBV: number) {
      Vue.set(item, "readMore", true);
      Vue.set(
        this.dsBaiVietTheoNgay[indexNhomBV].danhSachBaiViet,
        indexBV,
        item
      );
    },
    thuGon(item: any, indexNhomBV: number, indexBV: number) {
      Vue.set(item, "readMore", false);
      Vue.set(
        this.dsBaiVietTheoNgay[indexNhomBV].danhSachBaiViet,
        indexBV,
        item
      );
    },
    checkTaiKhoan() {
      if (
        this.taiKhoan &&
        this.taiKhoanCuaToi &&
        this.taiKhoan.id === this.taiKhoanCuaToi.id
      )
        return true;
      else return false;
    },
    dateDiff(date: Date) {
      let now = this.$moment();
      let ngayDang = this.$moment(date);
      let totalDays = now.diff(ngayDang, "days", true);
      if (totalDays >= 0.75 && totalDays <= 1)
        return this.$moment(date).format(this.language.homQua);
      else if (totalDays > 1 && totalDays <= 365)
        return this.$moment(date).format(this.language.thangLuc);
      else if (totalDays > 365)
        return this.$moment(date).format(this.language.thang);
      else return this.$moment(date).fromNow(true);
    },
    getDSBaiVietGroupTheoNgay(baiViets: BaiVietMXHDTO[]) {
      //debugger;
      if (baiViets.length !== 0) {
        let ngayHienTai = this.$moment(baiViets[0].thoiGianTao);
        this.dsBaiVietTheoNgay = [
          {
            ngay: ngayHienTai,
            danhSachBaiViet: [baiViets[0]],
          },
        ];
        let indexNgayHienTai = 0;
        if (baiViets.length > 1) {
          for (let i = 1; i < baiViets.length; i++) {
            let ngayBaiViet = this.$moment(baiViets[i].thoiGianTao);
            if (
              ngayBaiViet.format("DD/MM/YYYY") ===
              ngayHienTai.format("DD/MM/YYYY")
            ) {
              this.dsBaiVietTheoNgay[indexNgayHienTai].danhSachBaiViet.push(
                baiViets[i]
              );
            } else {
              ngayHienTai = ngayBaiViet;
              this.dsBaiVietTheoNgay.push({
                ngay: ngayHienTai,
                danhSachBaiViet: [baiViets[i]],
              });
              indexNgayHienTai++;
            }
          }
        }
      } else {
        this.dsBaiVietTheoNgay = [];
      }
    },
    formatDate(date: Date) {
      return this.$moment(date).format(this.language.thang2);
    },
    getTaiKhoanByUsername(username: string) {
      TaiKhoanMXHApi.getTaiKhoanMXHByUsername(username)
        .then((res) => {
          this.taiKhoan = res;
          this.getTaiKhoanCuaToi();
          if (res && res.hocVienId) {
            this.getDanhSachDangKyHoc(res.hocVienId);
          }
        })
        .catch((res) => {
          this.$snotify.error(this.language.layBaiVietThatBai);
        });
    },
    getTaiKhoanCuaToi() {
      TaiKhoanMXHApi.getTaiKhoanMXHCuaToi()
        .then((res) => {
          this.taiKhoanCuaToi = res;
        })
        .catch((res) => {
          this.$snotify.error(this.language.layThongTinTaiKhoanThatBai);
        });
    },
    getBaiVietMXHByUsername(
      getBaiVietMXHByUsernameParams: GetBaiVietMXHByUsernameParams
    ) {
      BaiVietMXHApi.getBaiVietMXHByUsername(getBaiVietMXHByUsernameParams)
        .then((res) => {
          this.baiViets = res.data;
          this.getDSBaiVietGroupTheoNgay(this.baiViets);
        })
        .catch((res) => {
          this.$snotify.error(this.language.layBaiVietThatBai);
        });
    },
    showModalTaoBaiViet(isUpdate: boolean, item: any) {
      (this.$refs.modalTaoBaiVietmxh as any).show(
        isUpdate,
        item,
        this.taiKhoanCuaToi
      );
    },
    showModalEditTrangCaNhan() {
      (this.$refs.modalEditTrangCaNhan as any).show(this.taiKhoan.id);
    },
    showModalEditBinhLuan(item: any, indexNhomBV: number, indexBV: number) {
      this.currIndexNhomBV = indexNhomBV;
      (this.$refs.modalEditBinhLuanmxh as any).show(item, indexBV);
    },
    showModalXoaBinhLuan(
      binhLuan: BinhLuanBaiVietMXHDTO,
      indexNhomBV: number,
      indexBaiViet: number,
      indexBinhLuan: number
    ) {
      this.currIndexNhomBV = indexNhomBV;
      this.indexBinhLuanSelected = indexBinhLuan;
      (this.$refs.modalXoaBinhLuanmxh as any).show(binhLuan, indexBaiViet);
    },
    getLaiBinhLuan(indexBV: number) {
      Vue.set(
        this.dsBaiVietTheoNgay[this.currIndexNhomBV].danhSachBaiViet,
        indexBV,
        this.dsBaiVietTheoNgay[this.currIndexNhomBV].danhSachBaiViet[indexBV]
      );
    },
    getLaiBinhLuanSauKhiXoa(index: number) {
      this.dsBaiVietTheoNgay[this.currIndexNhomBV].danhSachBaiViet[
        index
      ].binhLuanBaiVietMXH.splice(this.indexBinhLuanSelected, 1);
      this.dsBaiVietTheoNgay[this.currIndexNhomBV].danhSachBaiViet[
        index
      ].totalBinhLuan -= 1;
    },
    showBtnEditBaiVietCuaHocVien(baiVietMXH: BaiVietMXHDTO) {
      if (this.checkRoles(["Admin", "TroGiang"])) return true;
      if (baiVietMXH && baiVietMXH.taiKhoanMXHId === this.taiKhoanCuaToi.id) {
        return true;
      }
      return false;
    },
    showBtnEditBinhLuanCuaHocVien(binhLuan: any): boolean {
      if (this.checkRoles(["Admin", "TroGiang"])) return true;
      if (binhLuan && binhLuan.taiKhoanMXHId === this.taiKhoanCuaToi.id) {
        return true;
      }
      return false;
    },
    checkRole(role: string) {
      if (this.currentRoles) {
        return this.currentRoles.indexOf(role) !== -1;
      }
      return false;
    },
    checkRoles(roles: string[]) {
      if (this.currentRoles) {
        for (let i = 0; i < roles.length; i++) {
          if (this.currentRoles.indexOf(roles[i]) !== -1) return true;
        }
      }
      return false;
    },
    deleteItem(): void {
      this.deleting = true;
      // call api delete
      BaiVietMXHApi.deleteBaiVietMXH(this.selected.id)
        .then((res) => {
          this.$snotify.success(this.language.xoaBaiVietThanhCong);
          this.getBaiVietMXHByUsername(this.getBaiVietMXHByUsernameParams);
        })
        .catch((res) => {
          this.$snotify.error(this.language.xoaBaiVietThatBai);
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
<style>
.boxAvatar {
  position: relative;
  margin-top: -170px;
  /* border-bottom: 1px solid #D3D6DB */
}
.a-avatar .v-avatar {
  border: 4px solid #ffffff;
}

.p-Name {
  color: #050505;
  font: bold 32px Helvetica, Arial, sans-serif;
  line-height: 1;
}
.biet-danh {
  font: normal 28px Helvetica, Arial, sans-serif;
}
.btn-update-info {
  box-shadow: none;
}
.img-anh-bia {
  border-radius: 0 0 10px 10px;
  border: 1px solid #eeeeee;
  border-top: none;
  box-shadow: none;
}
.img-anh-bia-dt {
  border: 1px solid #eeeeee;
  border-top: none;
}
.p-gioithieu {
  color: #050505;
  font-size: 16px;
  line-height: 1.38;
}
.inner-p-gioithieu {
  color: #050505;
  font-size: 16px;
  font-weight: 500;
}
.p-totalbinhluan {
  color: #898a8d;
  font: normal 16px Helvetica, Arial, sans-serif;
}
.p-noidung {
  font-size: 16px;
  font-weight: normal;
  line-height: 1.38;
  color: #1d2129;
}
.p-noidung-binhluan {
  font: normal 14px Helvetica, Arial, sans-serif;
}

.page-trang-ca-nhan .v-timeline--dense:not(.v-timeline--reverse):before,
.v-application--is-rtl .v-timeline--reverse.v-timeline--dense:before {
  right: auto;
  left: 15px;
  background-color: skyblue;
}
.timeline-baiviet .v-timeline-item__body {
  max-width: calc(100% - 30px);
}
.timeline-baiviet .v-timeline-item__divider {
  min-width: 29px;
}
.timeline-baiviet .v-timeline-item__dot--small {
  height: 20px;
  width: 20px;
}
.timeline-baiviet .v-timeline-item--fill-dot .v-timeline-item__inner-dot {
  background: linear-gradient(#34b9e5, #0089dc);
}
.text-taobaiviet .v-text-field--rounded > .v-input__control > .v-input__slot {
  padding: 0 10px;
}
.text-taobaiviet .v-text-field .v-input__slot {
  box-shadow: none;
}
.text-taobaiviet .v-text-field .v-input__control .v-input__slot:hover {
  background-color: #e4e6e9 !important;
}
.trang-ca-nhan .v-card {
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.2);
}
.trang-ca-nhan .v-card:not(.v-sheet--tile):not(.v-card--shaped) {
  border-radius: 8px;
}
.title-right {
  font-size: 1.25rem;
  color: #050505;
  font-weight: 700;
}
.p-nhom {
  color: #216fda;
  font-size: 16px;
  font-weight: 500;
}
.creatorContent {
  color: #050505;
  font-size: 16px;
  margin-top: 2px;
  margin-bottom: 2px !important;
}
.timeContent {
  color: #65676b;
  font: bold 14px "Segoe UI Historic", "Segoe UI", Helvetica, Arial, sans-serif;
}
.a-creatorContent {
  text-decoration: none;
}
.a-creatorContent:hover {
  text-decoration-color: #050505;
}
.a-readMore {
  color: #050505 !important;
  font-size: 15px;
  font-weight: 500;
}
.creatorComment {
  color: #050505;
  font-size: 15px;
  font-weight: 500;
  line-height: 1.48;
}
.contentComment {
  color: #050505;
  font: 500 15px Helvetica, Arial, sans-serif;
  line-height: 1.38;
  white-space: pre-wrap;
  white-space: -moz-pre-wrap !important;
}
.a-totalbinhluan:hover {
  text-decoration-color: #898a8d;
}
/* .card-camxuc {
  border-radius: 50px !important;
} */
.icon-heart {
  width: 18px;
  height: 18px;
  border-radius: 50%;
  background-image: linear-gradient(#fd607d, #e82044);
  margin-right: 6px;
  margin-top: -1px;
}
.inner-icon-heart {
  margin-bottom: 3px;
  margin-left: 3px;
}
.p-totalLike {
  margin-top: -2px;
  font-size: 15px;
  color: #898a8d;
}
</style>
<style scoped>
.sticky {
  position: -webkit-sticky;
  position: sticky;
  top: 50px;
}
.boxAnhBia {
  background-image: linear-gradient(
    to top,
    #ffffff,
    #ffffff,
    #ffffff,
    rgba(255, 255, 255, 0.7),
    rgba(255, 255, 255, 0.3)
  );
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.1);
}
</style>
