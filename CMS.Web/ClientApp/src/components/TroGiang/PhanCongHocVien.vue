<template>
    <div class="pa-0 pa-sm-2 mt-sm-3">
        <template v-if="!landing">
            <page-header :breadcrumbs="breadcrumbs" :title="language.phanCongHocVien"></page-header>
            <v-card class="q-card-shadow rounded-lg mb-4">
                <v-card-title class="px-5 py-3">
                    <span class="q-card-title">{{language.timKiemNangCao}}</span>
                    <v-spacer></v-spacer>
                    <v-btn icon @click="showFilter = !showFilter">
                        <v-icon>{{
                            showFilter ? "mdi-chevron-up" : "mdi-chevron-down"
                        }}</v-icon>
                    </v-btn>
                </v-card-title>
                <v-expand-transition>
                    <div v-if="showFilter">
                        <v-card-text class="px-5 pt-0 mt-n1 wrapper-filters">
                            <v-row>
                                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">{{language.khoaHoc}}</span>
                                    <v-autocomplete v-model="searchParamsGiamSatHocTap.khoaHocId" hide-details solo flat
                                        dense :loading="loading" :disabled="loading" class="mt-0"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)" :items="dsKhoaHoc"
                                        item-value="id" item-text="tenKhoa" persistent-hint></v-autocomplete>
                                </v-col>
                                <!-- <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">Lớp học</span>
                                    <v-autocomplete hide-details solo flat dense :loading="loading" :disabled="loading"
                                        class="mt-0" v-model="searchParamsGiamSatHocTap.lopHocId" item-text="tenLopHoc"
                                        item-value="id" :items="danhSachLopHoc"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></v-autocomplete>
                                </v-col> -->
                                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">{{language.trungTam}}</span>
                                    <v-autocomplete hide-details v-model="searchParamsGiamSatHocTap.trangThaiId" solo flat
                                        dense :loading="loading" :disabled="loading" class="mt-0" item-text="tenTrungTam"
                                        item-value="id" :items="danhSachTrungTam"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></v-autocomplete>
                                </v-col>
                                <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">Sales</span>
                                    <v-autocomplete hide-details v-model="searchParamsGiamSatHocTap.troGiangId" solo flat
                                        dense :loading="loading" :disabled="loading" class="mt-0" item-text="tenTrungTam"
                                        item-value="id" :items="danhSachTrungTam"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></v-autocomplete>
                                </v-col>
                                <v-col cols="12" md="3" class="mb-2 py-0">
                                    <span class="q-input-label">{{language.caHoc}}</span>
                                    <v-autocomplete hide-details v-model="searchParamsGiamSatHocTap.caHoc" solo flat dense
                                        class="mt-0" item-text="ca" item-value="id" :items="dsCaHoc" :loading="loading"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"
                                        :disabled="loading"></v-autocomplete>
                                </v-col>
                                <!-- <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">Tình trạng bài tập</span>
                                    <v-autocomplete hide-details v-model="searchParamsGiamSatHocTap.tinhTrangBaiTap" solo
                                        flat dense class="mt-0" item-text="name" item-value="id" :items="dsTinhTrangBaiTap"
                                        :loading="loading" @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"
                                        :disabled="loading"></v-autocomplete>
                                </v-col> -->
                                <!-- <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">Bài tập đã làm từ</span>
                                    <v-text-field hide-details type="number" solo flat dense class="mt-0" :loading="loading"
                                        v-model="searchParamsGiamSatHocTap.baiTapDaLamTu"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></v-text-field>
                                </v-col> -->
                                <!-- <v-col cols="12" md="3" class="mb-2 py-0 pr-md-1">
                                    <span class="q-input-label">Bài tập đã làm đến</span>
                                    <v-text-field hide-details type="number" solo flat dense class="mt-0" :loading="loading"
                                        v-model="searchParamsGiamSatHocTap.baiTapDaLamDen"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></v-text-field>
                                </v-col> -->
                            </v-row>
                        </v-card-text>
                    </div>
                </v-expand-transition>
            </v-card>
            <v-card class="q-card-shadow rounded-lg">
                <v-row class="px-5">
                    <v-col cols="12" class="d-flex align-center pt-5 pb-1">
                        <v-menu offset-x max-width="80" rounded="lg">
                            <template v-slot:activator="{ on, attrs }">
                                <v-btn text outlined rounded color="#636363" class="pr-3 pl-5" large v-on="on"
                                    v-bind="attrs">
                                    <span>
                                        {{language.hienThi}}
                                        {{ getPageText }}
                                        <v-icon class="ml-n1" size="22">mdi-menu-down</v-icon>
                                    </span>
                                </v-btn>
                            </template>
                            <v-list width="80">
                                <v-list-item-group color="blue lighten-1" v-model="searchParamsGiamSatHocTap.itemsPerPage">
                                    <v-list-item v-for="(item, index) in itemsPerPageTextLst" :key="index" :value="item.num"
                                        class="text-center" @click="getDanhSachGiamSat(searchParamsGiamSatHocTap)">
                                        <v-list-item-title>{{ item.name }}</v-list-item-title>
                                    </v-list-item>
                                </v-list-item-group>
                            </v-list>
                        </v-menu>
                        <v-spacer></v-spacer>
                        <div v-if="!isMobile" style="width: 250px">
                            <v-tooltip top>
                                <template v-slot:activator="{ on, attrs }">
                                    <v-text-field v-bind="attrs" v-on="on" hide-details solo flat dense
                                        :placeholder="language.timKiem" prepend-inner-icon="search" v-model="keywords"
                                        @keyup.enter="getDanhSachGiamSat(searchParamsGiamSatHocTap)" clearable
                                        class="mt-0"></v-text-field>
                                </template>
                                <span>{{language.nhanEnterDeTimKiem}}</span>
                            </v-tooltip>
                        </div>
                        <div>
                            <v-menu offset-y bottom left>
                                <template v-slot:activator="{ on }">
                                    <v-btn height="38" v-on="on" elevation="0" class="pr-1 pl-3" color="blue" text>
                                        {{language.xapSep}}
                                        <v-icon size="22">mdi-menu-down</v-icon>
                                    </v-btn>
                                </template>
                                <v-list nav>
                                    <v-list-item-group color="blue" v-model="searchParamsGiamSatHocTap.sortType">
                                        <v-list-item v-for="(type, index) in dsSortType" :key="index" :value="type.id"
                                            @click.native="
                                                getDanhSachGiamSat(searchParamsGiamSatHocTap)
                                                ">
                                            <v-list-item-title>{{ type.name }}</v-list-item-title>
                                        </v-list-item>
                                    </v-list-item-group>
                                </v-list>
                            </v-menu>
                        </div>
                    </v-col>
                    <v-col cols="12" v-if="isMobile" class="py-2">
                        <v-tooltip top>
                            <template v-slot:activator="{ on, attrs }">
                                <v-text-field v-bind="attrs" v-on="on" hide-details solo flat dense :placeholder="language.timKiem"
                                    prepend-inner-icon="search" v-model="keywords"
                                    @keyup.enter="getDanhSachGiamSat(searchParamsGiamSatHocTap)" clearable
                                    class="mt-0"></v-text-field>
                            </template>
                            <span>{{language.nhanEnterDeTimKiem}}</span>
                        </v-tooltip>
                    </v-col>
                    <v-col cols="12" class="pb-0">
                        <v-data-table :items="dsGiamSat" :headers="tableHeader" :loading="loading"
                            @update:options="getDanhSachGiamSat" :options.sync="searchParamsGiamSatHocTap"
                            :server-items-length="totalItems" :page.sync="searchParamsGiamSatHocTap.page"
                            hide-default-footer @page-count="pageCount = $event" class="q-datatable">
                            <template v-slot:body="{ }">
                                <tbody>
                                    <tr v-for="(item, index) in dsGiamSat" :key="index">
                                        <td class="text-center" style="min-width: 110px; width: 110px">
                                            <v-tooltip top>
                                                <template v-slot:activator="{ on, attrs }">
                                                    <v-btn color="primary" icon v-bind="attrs" v-on="on"
                                                        @click="showModalThemSua(true, item.hocVienId)"
                                                        class="mx-1 bg-button">
                                                        <v-icon size="22">mdi-account-box</v-icon>
                                                    </v-btn>
                                                </template>
                                                <span>{{language.xemThongTinCaNhan}}</span>
                                            </v-tooltip>
                                            <v-tooltip top>
                                                <template v-slot:activator="{ on, attrs }">
                                                    <v-btn color="primary" icon v-bind="attrs" v-on="on"
                                                        class="mx-1 bg-button"
                                                        :to="`/giamsat/chitiettongket/${item.hocVienId}`">
                                                        <v-icon size="22">mdi-calendar-edit</v-icon>
                                                    </v-btn>
                                                </template>
                                                <span>{{language.phanCong}}</span>
                                            </v-tooltip>
                                        </td>
                                        <td style="width: 220px">
                                            <div class="box-info-hocvien my-2 d-flex align-center">
                                                <div class="avatar-border">
                                                    <v-avatar size="42">
                                                        <v-img :src="item.linkAnhCaNhan
                                                            ? HOST +
                                                            '/api/fileupload/download/' +
                                                            item.linkAnhCaNhan
                                                            : '/static/img/default-avatar.png'
                                                            "></v-img>
                                                    </v-avatar>
                                                </div>
                                                <div class="inner-box-info ml-2">
                                                    <router-link
                                                        :to="`/giamsat/hocvien/${item.hocVienId}/khoahoc/${item.id}`" class="
                              mb-0
                              inner-box-info__name
                              text-decoration--none
                            ">{{
                                item.tenHocVien ? item.tenHocVien : "Lotusian"
                            }}</router-link>
                                                    <p class="mb-0 inner-box-info__account">
                                                        {{ item.account ? item.account : "" }}
                                                    </p>
                                                </div>
                                            </div>
                                        </td>
                                        <td class="text-center">{{ item.tenKhoaHoc }}</td>
                                        <td class="text-center">{{ item.trungTam }}</td>


                                        <!-- <td style="width: 220px" v-if="item.troGiang">
                                            <div class="box-info-hocvien my-2 d-flex align-center">
                                                <div class="avatar-border">
                                                    <v-avatar size="42">
                                                        <v-img :src="item.troGiang.linkAnhCaNhan
                                                            ? HOST +
                                                            '/api/fileupload/download/' +
                                                            item.troGiang.linkAnhCaNhan
                                                            : '/static/img/default-avatar.png'
                                                            "></v-img>
                                                    </v-avatar>
                                                </div>
                                                <div class="inner-box-info ml-2">
                                                    <router-link
                                                        :to="`/giamsat/hocvien/${item.hocVienId}/khoahoc/${item.id}`" class="
                              mb-0
                              inner-box-info__name
                              text-decoration--none
                            ">{{
                                item.troGiang ? item.tenHocVien : "Lotusian"
                            }}</router-link>
                                                    <p class="mb-0 inner-box-info__account">
                                                        {{ item.account ? item.account : "" }}
                                                    </p>
                                                </div>
                                            </div>
                                        </td> -->


                                        <td class="text-center">{{ item.troGiang ? item.troGiang.hoTen : "" }}</td>
                                        <td class="text-center">{{ item.soBaiDaLam }}</td>
                                        <td style="width: 330px">
                                            <div class="d-flex justify-space-around">
                                                <v-tooltip top>
                                                    <template v-slot:activator="{ on, attrs }">
                                                        <v-chip dark class="mx-1" v-bind="attrs" v-on="on" color="#FFBA68">
                                                            <v-icon left>mdi-spin mdi-loading</v-icon>
                                                            <b>{{ item.soBaiDoi }}</b>
                                                        </v-chip>
                                                    </template>
                                                    <span>{{language.baiDoi}}</span>
                                                </v-tooltip>
                                                <v-tooltip top>
                                                    <template v-slot:activator="{ on, attrs }">
                                                        <v-chip v-bind="attrs" v-on="on" dark class="mx-1" color="#FF9B8A">
                                                            <v-icon left>mdi-close</v-icon>
                                                            <b>{{ item.soBaiSai }}</b>
                                                        </v-chip>
                                                    </template>
                                                    <span>{{language.baiSai}}</span> </v-tooltip><v-tooltip top>
                                                    <template v-slot:activator="{ on, attrs }">
                                                        <v-chip v-bind="attrs" v-on="on" dark class="mx-1" color="#1ee58e">
                                                            <v-icon left>mdi-check</v-icon>
                                                            <b>{{ item.soBaiDung }}</b>
                                                        </v-chip>
                                                    </template>
                                                    <span>{{language.baiDung}}</span> </v-tooltip><v-tooltip top>
                                                    <template v-slot:activator="{ on, attrs }">
                                                        <v-chip v-bind="attrs" v-on="on" class="mx-1">
                                                            <v-icon left>mdi-circle-off-outline</v-icon>
                                                            <b>{{ item.soBaiChuaLam }}</b>
                                                        </v-chip>
                                                    </template>
                                                    <span>{{language.baiChuaLam}}</span>
                                                </v-tooltip>
                                            </div>
                                        </td>
                                    </tr>
                                </tbody>
                            </template>
                            <!-- <template v-slot:footer.page-text="props">
                Custom page-text
              </template> -->
                            <template v-slot:footer>
                                <div class="table__footer--pagination d-flex justify-center">
                                    <div></div>
                                    <v-pagination v-model="searchParamsGiamSatHocTap.page" class="my-3" :length="pageCount"
                                        circle total-visible="10"
                                        @input="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></v-pagination>
                                </div>
                            </template>
                        </v-data-table>
                    </v-col>
                </v-row>
            </v-card>
        </template>
        <template v-else>
            <circle-loading></circle-loading>
        </template>
        <modal-quan-ly-hoc-vien ref="modalQuanLyHocVien"
            @updated="getDanhSachGiamSat(searchParamsGiamSatHocTap)"></modal-quan-ly-hoc-vien>
    </div>
</template>
<script lang="ts">
import { Vue } from "vue-property-decorator";
import KhoaHocApi, { GetKhoaHocParams } from "@/apiResources/KhoaHocApi";
import MonHocApi from "@/apiResources/MonHocApi";
import DangKyHocApi, {
    GetGiamSatHocTapParams,
} from "@/apiResources/DangKyHocApi";
import { KhoaHocDTO } from "@/models/KhoaHocDTO";
import { GiamSatHocTapDTO } from "@/models/GiamSatHocTapDTO";
import { LopHocDTO } from "../../models/LopHocDTO";
import LopHocApi, { GetLopHocParams } from "../../apiResources/LopHocApi";
import { TrangThaiDTO } from "../../models/TrangThaiDTO";
import TrangThaiApi from "../../apiResources/TrangThaiApi";
import UserApi from "../../apiResources/UserApi";
import ModalQuanLyHocVien from "@/components/NguoiDung/ModalQuanLyHocVien.vue";

import TrungTamApi from "../../apiResources/TrungTamApi";
import { HocVienDTO } from "@/models/HocVienDTO";
import { TrungTamDTO } from "@/models/TrungTamDTO";
export default Vue.extend({
    components: { ModalQuanLyHocVien },
    data() {
        return {
             language: this.$store.state.language().component.phanCongHocVien,
            keywords: null as any,
            pageCount: 0 as number | any,
            itemsPerPageTextLst: [
                {
                    num: 10,
                    name: "10",
                },
                {
                    num: 15,
                    name: "15",
                },
                {
                    num: 20,
                    name: "20",
                },
                {
                    num: -1,
                    name:this.$store.state.language().component.phanCongHocVien.tatCa,
                },
            ],
            loading: false,
            landing: false,
            showFilter: true,
            danhSachTrangThai: [] as TrangThaiDTO[],
            danhSachLopHoc: [] as LopHocDTO[],
            danhSachTrungTam: [] as TrungTamDTO[],
            dsCaHoc: [
                { ca: this.$store.state.language().component.phanCongHocVien.tatCa, id: 0 },
                { ca: this.$store.state.language().component.phanCongHocVien.sang, id: 1 },
                { ca: this.$store.state.language().component.phanCongHocVien.chieu, id: 2 },
                { ca:this.$store.state.language().component.phanCongHocVien.toi, id: 3 },
            ],
            dsTinhTrangBaiTap: [
                { name: this.$store.state.language().component.phanCongHocVien.tatCa, id: 0 },
                { name: this.$store.state.language().component.phanCongHocVien.conBaiSai, id: 2 },
                { name: this.$store.state.language().component.phanCongHocVien.conBaiDoi, id: 3 },
            ],
            dsKhoaHoc: [] as KhoaHocDTO[],
            dsGiamSat: [] as GiamSatHocTapDTO[],
            searchParamsKhoaHoc: { itemsPerPage: -1 } as GetKhoaHocParams,
            searchParamsGiamSatHocTap: {
                itemsPerPage: 25,
                page: 1,
                caHoc: 0,
                tinhTrangBaiTap: 0,
                khoaHocId: null as any,
                lopHocId: null as any,
                trangThaiId: 2,
                troGiangId: null as any,
            } as GetGiamSatHocTapParams,
            tableHeader: [
                {
                    text: this.$store.state.language().component.phanCongHocVien.thaoTac,
                    value: "actions",
                    align: "center",
                    sortable: false,
                },
                {
                    text: this.$store.state.language().component.phanCongHocVien.hocVien,
                    value: "tenHocVien",
                    align: "center",
                    sortable: false,
                },
                {
                    text:this.$store.state.language().component.phanCongHocVien.khoaHoc,
                    value: "tenKhoaHoc",
                    align: "center",
                    sortable: false,
                },
                {
                    text: this.$store.state.language().component.phanCongHocVien.trungTam,
                    value: "trungTam",
                    align: "center",
                    sortable: false,
                },
                {
                    text:  this.$store.state.language().component.phanCongHocVien.ngayDangKy,
                    value: "troGiang",
                    align: "center",
                    sortable: false,
                },
                { text: "Sale", value: "daLam", align: "center", sortable: false },
                { text:  this.$store.state.language().component.phanCongHocVien.caHoc, value: "baiTap", align: "center", sortable: false },
            ],
            totalItems: 0 as number | undefined,
            dsSortType: [
                {
                    id: 1,
                    name:this.$store.state.language().component.phanCongHocVien.soBai1,
                },
                {
                    id: 2,
                    name: this.$store.state.language().component.phanCongHocVien.soBai2,
                },
                {
                    id: 3,
                    name:this.$store.state.language().component.phanCongHocVien.soBai3,
                },
                {
                    id: 4,
                    name: this.$store.state.language().component.phanCongHocVien.soBai4,
                },
                {
                    id: 5,
                    name:this.$store.state.language().component.phanCongHocVien.soBai5,
                },
                {
                    id: 6,
                    name: this.$store.state.language().component.phanCongHocVien.soBai6,
                },
            ] as any[],
            HOST: process.env.VUE_APP_ROOT_API,
        };
    },
    created() {
        this.landing = true;
        this.getDanhSachGiamSat(this.searchParamsGiamSatHocTap);
        this.getDanhSachKhoaHoc();
        this.getDanhSachLopHoc();
        this.getDanhSachTrangThai();
        this.getDanhSachTrungTam();
    },
    computed: {
        breadcrumbs(): any {
            return [
                {
                    text: "Home",
                    disabled: false,
                    href: "#/",
                    exact: true,
                },
                {
                    text: this.language.giamSatHocTap,
                    disabled: true,
                    href: "#/giamsat/hocvien",
                    exact: true,
                },
            ];
        },
        isMobile(): any {
            return this.$vuetify.breakpoint.xsOnly;
        },
        getPageText(): any {
            let start =
                this.searchParamsGiamSatHocTap.page &&
                    this.searchParamsGiamSatHocTap.itemsPerPage
                    ? (this.searchParamsGiamSatHocTap.page - 1) *
                    this.searchParamsGiamSatHocTap.itemsPerPage +
                    1
                    : 1;
            let end = undefined as any;
            if (this.searchParamsGiamSatHocTap.itemsPerPage === -1) {
                end = this.totalItems;
            } else {
                end =
                    this.searchParamsGiamSatHocTap.page &&
                        this.searchParamsGiamSatHocTap.itemsPerPage
                        ? (this.searchParamsGiamSatHocTap.page - 1) *
                        this.searchParamsGiamSatHocTap.itemsPerPage +
                        this.dsGiamSat.length
                        : this.totalItems;
            }
            return start + " - " + end + " of " + this.totalItems;
        },
        changeFilters(): any {
            return `${this.searchParamsGiamSatHocTap.caHoc}
             |${this.searchParamsGiamSatHocTap.khoaHocId}
             |${this.searchParamsGiamSatHocTap.lopHocId}
             |${this.searchParamsGiamSatHocTap.trangThaiId}
             |${this.searchParamsGiamSatHocTap.tinhTrangBaiTap}
             |${this.searchParamsGiamSatHocTap.baiTapDaLamTu}
             |${this.searchParamsGiamSatHocTap.baiTapDaLamDen}
             |${this.searchParamsGiamSatHocTap.sortType}`;
        },
    },
    watch: {
        "searchParamsGiamSatHocTap.itemsPerPage": function (newVal) {
            if (newVal === -1) this.searchParamsGiamSatHocTap.page = 1;
        },
        keywords: function (newVal) {
            this.searchParamsGiamSatHocTap.page = 1;
            if (newVal === null || newVal === undefined || newVal === "") {
                this.keywords = null;
                this.getDanhSachGiamSat(this.searchParamsGiamSatHocTap);
            }
        },
        changeFilters: function (newVal, oldVal) {
            this.searchParamsGiamSatHocTap.page = 1;
        },
    },
    methods: {
        getDanhSachLopHoc() {
            LopHocApi.getLopHoc({ itemsPerPage: -1 } as GetLopHocParams)
                .then((res) => {
                    this.danhSachLopHoc = res.data;
                    this.danhSachLopHoc.unshift({
                        id: null as any,
                        tenLopHoc: "Tất cả",
                    } as LopHocDTO);
                })
                .catch((res) => {
                    this.$snotify.error(this.language.thatBai1);
                });
        },
        getDanhSachKhoaHoc() {
            KhoaHocApi.getKhoaHoc(this.searchParamsKhoaHoc).then((res) => {
                this.dsKhoaHoc.push({
                    tenKhoa: "Tất cả",
                    id: null as any,
                } as KhoaHocDTO);
                this.dsKhoaHoc.push(...res.data);
            });
        },
        getDanhSachGiamSat(searchParamsGiamSatHocTap: GetGiamSatHocTapParams) {
            this.loading = true;
            searchParamsGiamSatHocTap.tenHocVien = this.keywords;
            DangKyHocApi.getGiamSatHocTap(searchParamsGiamSatHocTap)
                .then((res) => {
                    this.dsGiamSat = res.data;
                    this.loading = false;
                    this.landing = false;
                    this.totalItems = res.pagination.totalItems;
                })
                .catch((res) => {
                    this.loading = false;
                    this.landing = false;
                    this.$snotify.error(this.language.thatBai2);
                });
        },
        getDanhSachTrangThai() {
            TrangThaiApi.getTrangThai({ itemsPerPage: -1 })
                .then((res) => {
                    this.danhSachTrangThai = res.data;
                    this.danhSachTrangThai.unshift({
                        id: null as any,
                        tenTrangThai: this.language.tatCa,
                    } as TrangThaiDTO);
                })
                .catch((res) => {
                    this.$snotify.error(this.language.thatBai3);
                });
        },
        getDanhSachTrungTam() {
            TrungTamApi.getTrungTam({ itemsPerPage: -1 })
                .then((res) => {
                    this.danhSachTrungTam = res.data;
                    this.danhSachTrungTam.unshift({
                        id: null as any,
                        tenTrungTam: this.language.tatCa,
                    } as TrungTamDTO);
                })
                .catch((res) => {
                    this.$snotify.error(this.language.thatBai4);
                });
        },
        showModalThemSua(isUpdate: boolean, id: any) {
            (this.$refs.modalQuanLyHocVien as any).show(isUpdate, id);
        },
    },
});
</script>
<style>
.v-text-field {
    padding-top: 0px;
}

.bg-button {
    background-color: #dbe9f8;
}
</style>