"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var store_1 = require("../store/store");
var CommonFunctions = /** @class */ (function () {
    function CommonFunctions() {
    }
    CommonFunctions.prototype.checkRole = function (roleId) {
        return store_1.default.state.user.Profile.UserRole.indexOf(roleId) != -1;
    };
    CommonFunctions.prototype.shuffle = function (str) {
        var array = str.split('');
        var tmp, current, top = array.length;
        if (top)
            while (--top) {
                current = Math.floor(Math.random() * (top + 1));
                tmp = array[current];
                array[current] = array[top];
                array[top] = tmp;
            }
        return array.join('');
    };
    CommonFunctions.prototype.pick = function (str, min, max) {
        var n, chars = '';
        if (typeof max === 'undefined') {
            n = min;
        }
        else {
            n = min + Math.floor(Math.random() * (max - min));
        }
        for (var i = 0; i < n; i++) {
            chars += str.charAt(Math.floor(Math.random() * str.length));
        }
        return chars;
    };
    CommonFunctions.prototype.genPassword = function () {
        var specials = '!@#$%^&*()_+{}:"<>?\|[];\',./`~';
        var lowercase = 'abcdefghijklmnopqrstuvwxyz';
        var uppercase = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
        var numbers = '0123456789';
        var all = specials + lowercase + uppercase + numbers;
        var password = (this.pick(specials, 1) + this.pick(lowercase, 4) + this.pick(numbers, 1) + this.pick(uppercase, 1));
        password = this.shuffle(password);
        return password;
    };
    CommonFunctions.prototype.searchTree = function (element, childrenPropertyName, propertyName, matching) {
        if (element[propertyName] == matching) {
            return element;
        }
        else if (element[childrenPropertyName] != null) {
            var i = void 0;
            var result = null;
            for (i = 0; result == null && i < element[childrenPropertyName].length; i++) {
                result = this.searchTree(element[childrenPropertyName][i], childrenPropertyName, propertyName, matching);
            }
            return result;
        }
        return null;
    };
    return CommonFunctions;
}());
exports.default = {
    install: function (Vue) {
        Vue.prototype.$commonFunctions = new CommonFunctions();
    }
};
//# sourceMappingURL=CommonFunctions.js.map