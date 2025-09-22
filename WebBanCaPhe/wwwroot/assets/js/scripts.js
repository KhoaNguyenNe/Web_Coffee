// DOM helpers: dùng $d/$$d để không đụng tới jQuery ($)
const $d = document.querySelector.bind(document);
const $$d = document.querySelectorAll.bind(document);

/**
 * Hàm tải template
 *
 * Cách dùng:
 * <div id="parent"></div>
 * <script>
 *  load("#parent", "./path-to-template.html");
 * </script>
 */
function load(selector, path) {
  const cached = localStorage.getItem(path);
  if (cached) {
    $d(selector).innerHTML = cached;
  }

  fetch(path)
    .then((res) => res.text())
    .then((html) => {
      if (html !== cached) {
        $d(selector).innerHTML = html;
        localStorage.setItem(path, html);
      }
    })
    .finally(() => {
      window.dispatchEvent(new Event("template-loaded"));
    });
}

/**
 * Hàm kiểm tra một phần tử
 * có bị ẩn bởi display: none không
 */
function isHidden(element) {
  if (!element) return true;

  if (window.getComputedStyle(element).display === "none") {
    return true;
  }

  let parent = element.parentElement;
  while (parent) {
    if (window.getComputedStyle(parent).display === "none") {
      return true;
    }
    parent = parent.parentElement;
  }

  return false;
}

/**
 * Hàm buộc một hành động phải đợi
 * sau một khoảng thời gian mới được thực thi
 */
function debounce(func, timeout = 300) {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => {
      func.apply(this, args);
    }, timeout);
  };
}

/**
 * Hàm tính toán vị trí arrow cho dropdown
 *
 * Cách dùng:
 * 1. Thêm class "js-dropdown-list" vào thẻ ul cấp 1
 * 2. CSS "left" cho arrow qua biến "--arrow-left-pos"
 */
const calArrowPos = debounce(() => {
  if (isHidden($d(".js-dropdown-list"))) return;

  const items = $$d(".js-dropdown-list > li");

  items.forEach((item) => {
    const arrowPos = item.offsetLeft + item.offsetWidth / 2;
    item.style.setProperty("--arrow-left-pos", `${arrowPos}px`);
  });
});

// Tính toán lại vị trí arrow khi resize trình duyệt
window.addEventListener("resize", calArrowPos);

// Tính toán lại vị trí arrow sau khi tải templateimage.png
window.addEventListener("template-loaded", calArrowPos);

/**
 * Giữ active menu khi hover
 *
 * Cách dùng:
 * 1. Thêm class "js-menu-list" vào thẻ ul menu chính
 * 2. Thêm class "js-dropdown" vào class "dropdown" hiện tại
 *  nếu muốn reset lại item active khi ẩn menu
 */
window.addEventListener("template-loaded", handleActiveMenu);

function handleActiveMenu() {
  const dropdowns = $$d(".js-dropdown");
  const menus = $$d(".js-menu-list");
  const activeClass = "menu-column__item--active";

  const removeActive = (menu) => {
    menu.querySelector(`.${activeClass}`)?.classList.remove(activeClass);
  };

  const init = () => {
    menus.forEach((menu) => {
      const items = menu.children;
      if (!items.length) return;

      removeActive(menu);
      if (window.innerWidth > 991) items[0].classList.add(activeClass);

      Array.from(items).forEach((item) => {
        item.onmouseenter = () => {
          if (window.innerWidth <= 991) return;
          removeActive(menu);
          item.classList.add(activeClass);
        };
        item.onclick = () => {
          if (window.innerWidth > 991) return;
          removeActive(menu);
          item.classList.add(activeClass);
          item.scrollIntoView();
        };
      });
    });
  };

  init();

  dropdowns.forEach((dropdown) => {
    dropdown.onmouseleave = () => init();
  });
}

/**
 * JS toggle
 *
 * Cách dùng:
 * <button class="js-toggle" toggle-target="#box">Click</button>
 * <div id="box">Content show/hide</div>
 */
window.addEventListener("template-loaded", initJsToggle);

function initJsToggle() {
  $$d(".js-toggle").forEach((button) => {
    const target = button.getAttribute("toggle-target");
    if (!target) {
      document.body.innerText = `Cần thêm toggle-target cho: ${button.outerHTML}`;
    }
    button.onclick = (e) => {
      e.preventDefault();

      if (!$d(target)) {
        return (document.body.innerText = `Không tìm thấy phần tử "${target}"`);
      }
      const isHidden = $d(target).classList.contains("hide");

      requestAnimationFrame(() => {
        $d(target).classList.toggle("hide", !isHidden);
        $d(target).classList.toggle("show", isHidden);
      });
    };
    document.onclick = function (e) {
      if (!e.target.closest(target)) {
        const isHidden = $d(target).classList.contains("hide");
        if (!isHidden) {
          button.click();
        }
      }
    };
  });
}

window.addEventListener("template-loaded", () => {
  const links = $$d(".js-dropdown-list > li > a");

  links.forEach((link) => {
    link.onclick = () => {
      if (window.innerWidth > 991) return;
      const item = link.closest("li");
      item.classList.toggle("navbar__item--active");
    };
  });
});

// Price range slider sync and currency format (VNĐ)
window.addEventListener("DOMContentLoaded", initPriceRange);
window.addEventListener("template-loaded", initPriceRange);

function initPriceRange() {
  const slider = document.getElementById("price-slider");
  const minInput = document.getElementById("minPriceInput");
  const maxInput = document.getElementById("maxPriceInput");
  if (!slider || !minInput || !maxInput) return;

  const MIN = 0;
  const dataMax = Number(slider.getAttribute("data-max-price")) || 0;
  const MAX = Math.ceil(dataMax / 1000) * 1000;
  const STEP = 1000;

  const parseNumber = (str) => Number(String(str).replace(/[^0-9]/g, "")) || 0;
  const formatVND = (value) =>
    Number(value).toLocaleString("vi-VN", {
      style: "currency",
      currency: "VND",
      maximumFractionDigits: 0,
    });

  // Lấy lại giá trị từ input (nếu có) để tránh reset về 0 sau khi submit
  const initialMin = Number(String(minInput.value).replace(/[^0-9]/g, ""));
  const initialMax = Number(String(maxInput.value).replace(/[^0-9]/g, ""));
  let minValue = Number.isFinite(initialMin) && initialMin > 0 ? initialMin : 0;
  let maxValue =
    Number.isFinite(initialMax) && initialMax > 0 ? initialMax : dataMax;

  const clampValues = () => {
    if (minValue > maxValue - STEP) minValue = maxValue - STEP;
    if (maxValue < minValue + STEP) maxValue = minValue + STEP;
    minValue = Math.max(MIN, Math.min(MAX, Math.round(minValue / STEP) * STEP));
    maxValue = Math.max(MIN, Math.min(MAX, Math.round(maxValue / STEP) * STEP));
  };

  const valueToPercent = (v) => ((v - MIN) / (MAX - MIN)) * 100;
  const percentToValue = (p) => MIN + (p / 100) * (MAX - MIN);

  const isFocused = (el) => document.activeElement === el;

  const render = () => {
    clampValues();
    const start = valueToPercent(minValue);
    const end = valueToPercent(maxValue);
    slider.style.setProperty("--min-value", `${start}%`);
    slider.style.setProperty("--max-value", `${end}%`);
    if (!isFocused(minInput)) minInput.value = formatVND(minValue);
    if (!isFocused(maxInput)) maxInput.value = formatVND(maxValue);
  };

  const getPercentFromClientX = (clientX) => {
    const rect = slider.getBoundingClientRect();
    const ratio = (clientX - rect.left) / rect.width;
    return Math.min(100, Math.max(0, ratio * 100));
  };

  let dragging = null; // 'min' | 'max' | null

  const onPointerMove = (e) => {
    if (!dragging) return;
    const clientX = e.touches ? e.touches[0].clientX : e.clientX;
    const percent = getPercentFromClientX(clientX);
    const val = Math.round(percentToValue(percent) / STEP) * STEP;
    if (dragging === "min") minValue = val;
    else maxValue = val;
    render();
  };

  const endDrag = () => {
    dragging = null;
    window.removeEventListener("mousemove", onPointerMove);
    window.removeEventListener("touchmove", onPointerMove);
    window.removeEventListener("mouseup", endDrag);
    window.removeEventListener("touchend", endDrag);
  };

  const startDrag = (which, e) => {
    dragging = which;
    onPointerMove(e);
    window.addEventListener("mousemove", onPointerMove);
    window.addEventListener("touchmove", onPointerMove, { passive: true });
    window.addEventListener("mouseup", endDrag);
    window.addEventListener("touchend", endDrag);
  };

  // Xác định nút gần nhất dựa trên vị trí click
  slider.addEventListener("mousedown", (e) => {
    const clientX = e.clientX;
    const p = getPercentFromClientX(clientX);
    const distToMin = Math.abs(p - valueToPercent(minValue));
    const distToMax = Math.abs(p - valueToPercent(maxValue));
    startDrag(distToMin <= distToMax ? "min" : "max", e);
  });
  slider.addEventListener(
    "touchstart",
    (e) => {
      const clientX = e.touches[0].clientX;
      const p = getPercentFromClientX(clientX);
      const distToMin = Math.abs(p - valueToPercent(minValue));
      const distToMax = Math.abs(p - valueToPercent(maxValue));
      startDrag(distToMin <= distToMax ? "min" : "max", e);
    },
    { passive: true }
  );

  // Cho phép nhập tay vào 2 ô có sẵn (định dạng khi blur/change)
  minInput.addEventListener("change", () => {
    minValue = parseNumber(minInput.value);
    render();
  });
  maxInput.addEventListener("change", () => {
    maxValue = parseNumber(maxInput.value);
    render();
  });

  // Cập nhật slider theo thời gian thực khi đang gõ
  const realtimeUpdate = debounce(() => {
    const rawMin = minInput.value.trim();
    const rawMax = maxInput.value.trim();
    // Nếu rỗng, đừng ép về 0; giữ nguyên giá trị hiện tại và không định dạng lại ngay
    if (rawMin !== "") {
      const newMin = parseNumber(rawMin);
      if (!Number.isNaN(newMin)) minValue = newMin;
    }
    if (rawMax !== "") {
      const newMax = parseNumber(rawMax);
      if (!Number.isNaN(newMax)) maxValue = newMax;
    }
    // Render sẽ không ghi đè ô đang focus
    render();
  }, 150);
  minInput.addEventListener("input", realtimeUpdate);
  maxInput.addEventListener("input", realtimeUpdate);

  render();
}

window.addEventListener("template-loaded", () => {
  const tabsSelector = "prod-tab__item";
  const contentsSelector = "prod-tab__content";

  const tabActive = `${tabsSelector}--current`;
  const contentActive = `${contentsSelector}--current`;

  const tabContainers = $$d(".js-tabs");
  tabContainers.forEach((tabContainer) => {
    const tabs = tabContainer.querySelectorAll(`.${tabsSelector}`);
    const contents = tabContainer.querySelectorAll(`.${contentsSelector}`);
    tabs.forEach((tab, index) => {
      tab.onclick = () => {
        tabContainer
          .querySelector(`.${tabActive}`)
          ?.classList.remove(tabActive);
        tabContainer
          .querySelector(`.${contentActive}`)
          ?.classList.remove(contentActive);
        tab.classList.add(tabActive);
        contents[index].classList.add(contentActive);
      };
    });
  });
});

window.addEventListener("template-loaded", () => {
  const switchBtn = document.querySelector("#switch-theme-btn");
  if (switchBtn) {
    switchBtn.onclick = function () {
      const isDark = localStorage.dark === "true";
      document.querySelector("html").classList.toggle("dark", !isDark);
      localStorage.setItem("dark", !isDark);
      switchBtn.querySelector("span").textContent = isDark
        ? "Dark mode"
        : "Light mode";
    };
    const isDark = localStorage.dark === "true";
    switchBtn.querySelector("span").textContent = isDark
      ? "Light mode"
      : "Dark mode";
  }
});

const isDark = localStorage.dark === "true";
document.querySelector("html").classList.toggle("dark", isDark);

window.addEventListener("DOMContentLoaded", function () {
  var QtyInput = (function () {
    var jq = window.jQuery || window.$;
    if (!jq) return;
    var $qtyInputs = jq(".qty-input");

    if (!$qtyInputs.length) {
      return;
    }

    var $inputs = $qtyInputs.find(".product-qty");
    var $countBtn = $qtyInputs.find(".qty-count");
    var qtyMin = parseInt($inputs.attr("min"));
    var qtyMax = parseInt($inputs.attr("max"));

    $inputs.change(function () {
      var $this = jq(this);
      var $minusBtn = $this.siblings(".qty-count--minus");
      var $addBtn = $this.siblings(".qty-count--add");
      var qty = parseInt($this.val());

      if (isNaN(qty) || qty <= qtyMin) {
        $this.val(qtyMin);
        $minusBtn.attr("disabled", true);
      } else {
        $minusBtn.attr("disabled", false);

        if (qty >= qtyMax) {
          $this.val(qtyMax);
          $addBtn.attr("disabled", true);
        } else {
          $this.val(qty);
          $addBtn.attr("disabled", false);
        }
      }
    });

    $countBtn.click(function () {
      var operator = this.dataset.action;
      var $this = jq(this);
      var $input = $this.siblings(".product-qty");
      var qty = parseInt($input.val());

      if (operator == "add") {
        qty += 1;
        if (qty >= qtyMin + 1) {
          $this.siblings(".qty-count--minus").attr("disabled", false);
        }

        if (qty >= qtyMax) {
          $this.attr("disabled", true);
        }
      } else {
        qty = qty <= qtyMin ? qtyMin : (qty -= 1);

        if (qty == qtyMin) {
          $this.attr("disabled", true);
        }

        if (qty < qtyMax) {
          $this.siblings(".qty-count--add").attr("disabled", false);
        }
      }

      $input.val(qty).trigger("change");
    });
  })();
});
