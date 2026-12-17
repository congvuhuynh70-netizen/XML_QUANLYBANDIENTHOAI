let state = {
  categories: [],
  phones: [],
  news: [],
  orders: [],
  orderDetails: [],
  cskh: [],
  chats: [],
  selectedBrand: 'all',
  cart: [],
  compareIds: ['DT001', 'DT002'],
  adminUser: null
};

const fmtVnd = n => Number(n || 0).toLocaleString('vi-VN') + '₫';

function oldPriceOf(price) {
  const p = Number(price || 0);
  return Math.round((p * 1.09) / 100000) * 100000;
}

function renderCardHtml(p, score, matchNote, showScore) {
  const isHot = p.BanChay === 'Có';
  const oldP = oldPriceOf(p.DonGia);
  const shortScreen = (p.ManHinh || '6.7"').split(' ')[0];
  return `
    <div class="tgdd-card" id="product-${p.MaDT}">
      <div class="card-badges">
        <span class="tag-installment">Trả góp 0%</span>
        ${showScore
          ? `<span class="tag-match">${score}% khớp</span>`
          : (isHot ? `<span class="tag-hot">🔥 Bán chạy</span>` : '')}
      </div>
      <div class="card-img" onclick="showDetail('${p.MaDT}')">
        <img src="/images/phones/${p.HinhAnh || 'iphone16promax.png'}" alt="${p.TenDT}" />
      </div>
      <div class="spec-chips">
        <span>${shortScreen}</span>
        <span>${p.RAM}</span>
        <span>${p.BoNho}</span>
      </div>
      <h4 class="card-title" onclick="showDetail('${p.MaDT}')">${p.TenDT}</h4>
      <div class="price-block">
        <div class="price-old-row">
          <span class="price-old">${fmtVnd(oldP)}</span>
          <span class="price-pct">-8%</span>
        </div>
        <div class="price-now">${fmtVnd(p.DonGia)}</div>
      </div>
      <div class="rating-row">
        <span class="star-gold">★ 4.9</span>
        <span>• Đã bán ${p.DaBan}</span>
      </div>
      ${showScore && matchNote ? `<div style="font-size:11px;color:#5925dc;margin-bottom:6px;">${matchNote}</div>` : ''}
      <div class="card-foot">
        <button class="btn-buy-sm" onclick="addToCart('${p.MaDT}')">Mua ngay</button>
        <button class="btn-cmp-link" onclick="toggleCompare('${p.MaDT}')">⊕ So sánh</button>
      </div>
    </div>`;
}

async function loadAllData() {
  const res = await fetch('/api/init');
  const data = await res.json();
  Object.assign(state, data);

  renderCategoryPills();
  renderFlashSale();
  await runSearch();
  renderCompare();
  renderCart();
  renderOrders();
  renderNews();
  renderCskh();
  if (state.adminUser) renderAdminTables();
}

function switchTab(tab) {
  document.querySelectorAll('main > section').forEach(s => s.classList.add('hidden'));
  const target = document.getElementById('tab-' + tab);
  if (target) target.classList.remove('hidden');

  document.querySelectorAll('[data-tab]').forEach(b => {
    b.classList.toggle('active', b.dataset.tab === tab);
  });

  if (tab === 'compare') renderCompare();
  if (tab === 'cart') renderCart();
  if (tab === 'orders') renderOrders();
  if (tab === 'admin' && state.adminUser) {
    renderAdminTables();
    loadXsdValidation();
    previewXslt();
  }
}

function goHomeStore() {
  switchTab('store');
  resetSearch();
}

function quickFilterHot() {
  switchTab('store');
  document.getElementById('selMode').value = 'banchay';
  runSearch();
}

function onHeaderSearch() {
  switchTab('store');
  runSearch();
}

function renderCategoryPills() {
  const wrap = document.getElementById('categoryPills');
  let html = `<button class="brand-pill ${state.selectedBrand === 'all' ? 'active' : ''}" onclick="selectBrand('all')">Tất cả (${state.phones.length})</button>`;
  state.categories.forEach(c => {
    const active = state.selectedBrand === c.MaDM ? 'active' : '';
    html += `<button class="brand-pill ${active}" onclick="selectBrand('${c.MaDM}')">${c.TenDM}</button>`;
  });
  wrap.innerHTML = html;
}

function renderFlashSale() {
  const hotPhones = state.phones
    .filter(p => p.BanChay === 'Có')
    .sort((a, b) => Number(b.DaBan || 0) - Number(a.DaBan || 0))
    .slice(0, 5);
  document.getElementById('flashSaleGrid').innerHTML = hotPhones
    .map(p => renderCardHtml(p, 100, '', false))
    .join('');
}

function selectBrand(maDM) {
  switchTab('store');
  state.selectedBrand = maDM;
  renderCategoryPills();
  runSearch();
}

function resetSearch() {
  document.getElementById('txtSearch').value = '';
  document.getElementById('selPrice').value = '0';
  document.getElementById('selMode').value = 'all';
  document.getElementById('selSort').value = 'default';
  state.selectedBrand = 'all';
  renderCategoryPills();
  runSearch();
}

async function runSearch() {
  const q = document.getElementById('txtSearch').value;
  const algo = document.getElementById('selAlgo').value;
  const maxPrice = document.getElementById('selPrice').value;
  const mode = document.getElementById('selMode').value;
  const sort = document.getElementById('selSort')?.value || 'default';

  const isFiltered = q.trim().length > 0 || state.selectedBrand !== 'all' || maxPrice !== '0' || mode !== 'all';
  document.getElementById('flashSaleBox').classList.toggle('hidden', isFiltered);
  document.getElementById('btnResetFilter').classList.toggle('hidden', !isFiltered);
  document.getElementById('searchTraceBadge').classList.toggle('hidden', q.trim().length === 0);

  const url = `/api/search?q=${encodeURIComponent(q)}&algo=${encodeURIComponent(algo)}&brand=${encodeURIComponent(state.selectedBrand)}&mode=${encodeURIComponent(mode)}&maxPrice=${maxPrice}`;
  const res = await fetch(url);
  const data = await res.json();

  document.getElementById('lblXpathTrace').textContent = data.xpathExpression;
  document.getElementById('lblMatchCount').textContent = data.totalMatches;
  document.getElementById('lblElapsed').textContent = data.elapsedMs;

  let items = (data.items || []).slice();
  if (sort === 'price_asc') items.sort((a, b) => Number(a.product.DonGia) - Number(b.product.DonGia));
  if (sort === 'price_desc') items.sort((a, b) => Number(b.product.DonGia) - Number(a.product.DonGia));
  if (sort === 'bestseller') items.sort((a, b) => Number(b.product.DaBan) - Number(a.product.DaBan));

  const grid = document.getElementById('productGrid');
  if (items.length === 0) {
    grid.innerHTML = `<div class="box-white" style="grid-column:1/-1;text-align:center;padding:32px;">
      Không tìm thấy điện thoại phù hợp. Bạn thử chọn chế độ <strong>Chịu gõ sai</strong> trên thanh tìm kiếm hoặc hỏi <strong>Tư vấn AI</strong> nhé!
    </div>`;
    return;
  }

  const showScore = q.trim().length > 0;
  grid.innerHTML = items.map(item => renderCardHtml(item.product, item.score, item.matchNote, showScore)).join('');
}

function showDetail(maDT) {
  const p = state.phones.find(x => x.MaDT === maDT);
  if (!p) return;
  const oldP = oldPriceOf(p.DonGia);
  const modal = document.getElementById('detailModal');
  document.getElementById('detailModalContent').innerHTML = `
    <div style="display:flex; justify-content:space-between; align-items:center; border-bottom:1px solid var(--border); padding-bottom:10px; margin-bottom:16px;">
      <div>
        <strong style="font-size:18px;">${p.TenDT}</strong>
        <span class="tag-installment" style="margin-left:8px;">Trả góp 0%</span>
      </div>
      <button class="btn btn-outline" onclick="closeModal()">✕ Đóng</button>
    </div>
    <div class="grid-2">
      <div>
        <div style="display:flex; align-items:center; justify-content:center; background:#f9fafb; border-radius:12px; padding:22px;">
          <img src="/images/phones/${p.HinhAnh || 'iphone16promax.png'}" style="max-height:250px; max-width:100%;" />
        </div>
        <div class="policy-box-tgdd">
          <div>🔄 <strong>Hư gì đổi nấy 12 tháng</strong> tại hệ thống cửa hàng toàn quốc</div>
          <div>🛡️ <strong>Bảo hành chính hãng ${p.BaoHanh}</strong> tại trung tâm ủy quyền</div>
          <div>🚚 <strong>Giao hàng nhanh 1 giờ</strong> nội thành • Kiểm tra hàng trước khi thanh toán</div>
        </div>
      </div>
      <div>
        <div style="display:flex; align-items:baseline; gap:10px;">
          <span style="font-size:24px; font-weight:800; color:var(--tgdd-red);">${fmtVnd(p.DonGia)}</span>
          <span class="price-old">${fmtVnd(oldP)}</span>
          <span class="price-pct">-8%</span>
        </div>
        <div class="promo-box-tgdd">
          <div class="promo-box-hdr">🎁 Khuyến mãi trị giá 1.500.000₫</div>
          <div class="promo-box-body">
            <div>• Giảm ngay 500.000₫ khi thanh toán qua VietQR / VNPAY</div>
            <div>• Thu cũ đổi mới trợ giá thêm đến 1.000.000₫</div>
            <div>• Tặng ốp lưng chính hãng &amp; dán cường lực miễn phí</div>
          </div>
        </div>
        <table class="data-table" style="margin-bottom:14px;">
          <tr><td>Màn hình</td><td><strong>${p.ManHinh}</strong></td></tr>
          <tr><td>Chip xử lý</td><td><strong>${p.ChipXuLy} (${p.HeDieuHanh})</strong></td></tr>
          <tr><td>RAM / Bộ nhớ</td><td><strong>${p.RAM} / ${p.BoNho}</strong></td></tr>
          <tr><td>Camera sau</td><td><strong>${p.Camera}</strong></td></tr>
          <tr><td>Pin &amp; Sạc</td><td><strong>${p.Pin}</strong></td></tr>
          <tr><td>Màu sắc • Tồn kho</td><td>${p.MauSac} • Còn <strong>${p.SoLuong}</strong> máy</td></tr>
        </table>
        <div style="display:grid; grid-template-columns:1.4fr 1fr; gap:8px;">
          <button class="btn-buy-big" onclick="addToCart('${p.MaDT}'); closeModal();">
            <strong>MUA NGAY</strong>
            <span>Giao tận nơi hoặc nhận tại siêu thị</span>
          </button>
          <button class="btn btn-primary" style="font-size:13.5px;" onclick="closeModal(); toggleChatbot(true); quickAsk('Đánh giá ${p.TenDT}');">
            🤖 Hỏi AI tư vấn
          </button>
        </div>
      </div>
    </div>`;
  modal.classList.remove('hidden');
}

function closeModal() {
  document.getElementById('detailModal').classList.add('hidden');
}

// ==================== SO SÁNH & CHẤM ĐIỂM AI ====================
function toggleCompare(maDT) {
  if (!state.compareIds.includes(maDT)) {
    if (state.compareIds.length >= 3) state.compareIds.shift();
    state.compareIds.push(maDT);
  }
  document.getElementById('cmpCount').textContent = state.compareIds.length;
  switchTab('compare');
}

function clearCompare() {
  state.compareIds = [];
  document.getElementById('cmpCount').textContent = '0';
  renderCompare();
}

function renderCompare() {
  document.getElementById('cmpCount').textContent = state.compareIds.length;
  const box = document.getElementById('compareContainer');
  const items = state.compareIds.map(id => state.phones.find(p => p.MaDT === id)).filter(Boolean);
  if (items.length === 0) {
    box.innerHTML = `<p style="color:var(--muted);">Chưa có sản phẩm nào để so sánh. Hãy bấm <strong>⊕ So sánh</strong> ở dưới mỗi điện thoại!</p>`;
    return;
  }

  const calcAiPoints = p => {
    const ram = parseInt(p.RAM) || 8;
    const rom = parseInt(p.BoNho) || 128;
    const pin = parseInt(p.Pin) || 4500;
    const sold = parseInt(p.DaBan) || 50;
    const priceM = (Number(p.DonGia) || 20000000) / 1000000;
    return Math.min(98, Math.round(62 + ram * 1.2 + (rom >= 256 ? 6 : 3) + (pin >= 5000 ? 6 : 3) + sold / 35 - priceM * 0.18));
  };

  let best = items.reduce((a, b) => calcAiPoints(a) >= calcAiPoints(b) ? a : b);

  box.innerHTML = `
    <div style="padding:12px 16px; background:#fffbeb; border:1px solid #fde68a; border-radius:10px; margin-bottom:14px; font-size:13.5px;">
      🤖 <strong>Gợi ý từ AI:</strong> <strong>${best.TenDT}</strong> đang có điểm Hiệu năng / Giá bán tối ưu nhất (<strong>${calcAiPoints(best)}/100 điểm</strong>) với chip <em>${best.ChipXuLy}</em>, RAM <em>${best.RAM}</em>, giá <strong>${fmtVnd(best.DonGia)}</strong>.
    </div>
    <table class="data-table">
      <tr>
        <th>Thông số</th>
        ${items.map(p => `<th>${p.TenDT}</th>`).join('')}
      </tr>
      <tr><td><strong>Sản phẩm</strong></td>${items.map(p => `<td><img src="/images/phones/${p.HinhAnh}" style="height:95px"/></td>`).join('')}</tr>
      <tr><td><strong>Giá khuyến mãi</strong></td>${items.map(p => `<td style="color:var(--tgdd-red);font-weight:800;font-size:15px;">${fmtVnd(p.DonGia)}</td>`).join('')}</tr>
      <tr><td><strong>Điểm AI</strong></td>${items.map(p => `<td><span class="status-badge st-done">${calcAiPoints(p)} / 100</span></td>`).join('')}</tr>
      <tr><td><strong>Vi xử lý</strong></td>${items.map(p => `<td>${p.ChipXuLy} (${p.HeDieuHanh})</td>`).join('')}</tr>
      <tr><td><strong>RAM / Bộ nhớ</strong></td>${items.map(p => `<td>${p.RAM} • ${p.BoNho}</td>`).join('')}</tr>
      <tr><td><strong>Camera</strong></td>${items.map(p => `<td>${p.Camera}</td>`).join('')}</tr>
      <tr><td><strong>Màn hình &amp; Pin</strong></td>${items.map(p => `<td>${p.ManHinh} • Pin ${p.Pin}</td>`).join('')}</tr>
      <tr><td><strong>Chọn mua</strong></td>${items.map(p => `<td><button class="btn btn-yellow" onclick="addToCart('${p.MaDT}')">🛒 Mua ngay</button></td>`).join('')}</tr>
    </table>`;
}

// ==================== GIỎ HÀNG & ĐẶT HÀNG ====================
function addToCart(maDT) {
  const p = state.phones.find(x => x.MaDT === maDT);
  if (!p) return;
  const ex = state.cart.find(c => c.maDT === maDT);
  if (ex) ex.qty++;
  else state.cart.push({ maDT, tenDT: p.TenDT, donGia: Number(p.DonGia), hinhAnh: p.HinhAnh, qty: 1 });

  updateCartBadge();
  switchTab('cart');
}

function updateCartQty(maDT, delta) {
  const item = state.cart.find(c => c.maDT === maDT);
  if (!item) return;
  item.qty += delta;
  if (item.qty <= 0) state.cart = state.cart.filter(c => c.maDT !== maDT);
  updateCartBadge();
  renderCart();
}

function updateCartBadge() {
  const total = state.cart.reduce((s, i) => s + i.qty, 0);
  document.getElementById('cartCount').textContent = total;
}

function renderCart() {
  const wrap = document.getElementById('cartTableWrap');
  if (state.cart.length === 0) {
    wrap.innerHTML = `<p style="color:var(--muted); text-align:center; padding:18px 0;">Giỏ hàng của bạn đang trống.</p>`;
    return;
  }
  const sum = state.cart.reduce((s, i) => s + i.donGia * i.qty, 0);
  wrap.innerHTML = `
    <table class="data-table">
      <tr><th>Điện thoại</th><th>Đơn giá</th><th>Số lượng</th><th>Tạm tính</th></tr>
      ${state.cart.map(i => `
        <tr>
          <td style="display:flex;align-items:center;gap:10px;">
            <img src="/images/phones/${i.hinhAnh || 'iphone16promax.png'}" style="height:46px;" />
            <strong>${i.tenDT}</strong>
          </td>
          <td>${fmtVnd(i.donGia)}</td>
          <td>
            <button class="btn btn-outline" style="padding:2px 9px" onclick="updateCartQty('${i.maDT}',-1)">-</button>
            <strong style="margin:0 8px">${i.qty}</strong>
            <button class="btn btn-outline" style="padding:2px 9px" onclick="updateCartQty('${i.maDT}',1)">+</button>
          </td>
          <td style="font-weight:700;color:var(--tgdd-red)">${fmtVnd(i.donGia * i.qty)}</td>
        </tr>`).join('')}
    </table>
    <div style="display:flex; justify-content:space-between; align-items:center; margin-top:14px; padding-top:10px;">
      <span style="color:var(--muted);">Miễn phí giao hàng toàn quốc</span>
      <div style="font-size:18px; font-weight:800; color:var(--tgdd-red);">Tổng tiền: ${fmtVnd(sum)}</div>
    </div>`;
}

async function submitOrder() {
  if (state.cart.length === 0) {
    alert('Vui lòng chọn ít nhất 1 sản phẩm vào giỏ hàng!');
    return;
  }
  const payload = {
    tenKhach: document.getElementById('chkName').value,
    sdt: document.getElementById('chkPhone').value,
    diaChi: document.getElementById('chkAddr').value,
    phuongThuc: document.getElementById('chkMethod').value,
    items: state.cart.map(c => ({ maDT: c.maDT, qty: c.qty }))
  };
  const res = await fetch('/api/orders', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  const data = await res.json();
  if (!res.ok) {
    alert(data.error || 'Không thể đặt hàng');
    return;
  }
  alert(data.message);
  state.cart = [];
  updateCartBadge();
  await loadAllData();
  switchTab('orders');
}

function badgeForStatus(st) {
  if (st === 'Hoàn thành') return '<span class="status-badge st-done">Đã giao</span>';
  if (st === 'Đang giao') return '<span class="status-badge st-ship">Đang giao</span>';
  if (st === 'Đã hủy') return '<span class="status-badge st-cancel">Đã hủy</span>';
  return '<span class="status-badge st-wait">Chờ xác nhận</span>';
}

function renderOrders() {
  const kw = (document.getElementById('txtOrderFilter')?.value || '').toLowerCase();
  const list = state.orders.slice().reverse().filter(o =>
    !kw || o.MaDH.toLowerCase().includes(kw) || o.TenKhach.toLowerCase().includes(kw) || (o.SDTGiaoHang || '').includes(kw)
  );

  document.getElementById('ordersListWrap').innerHTML = `
    <table class="data-table">
      <tr><th>Mã đơn</th><th>Người nhận</th><th>Sản phẩm</th><th>Ngày mua</th><th>Tổng tiền</th><th>Trạng thái</th><th>Thao tác</th></tr>
      ${list.map(o => {
        const items = state.orderDetails.filter(d => d.MaDH === o.MaDH)
          .map(d => `${d.TenDT} (x${d.SoLuongMua})`).join('<br/>');
        const canCancel = o.TrangThai !== 'Đã hủy' && o.TrangThai !== 'Hoàn thành';
        return `
          <tr>
            <td><strong>#${o.MaDH}</strong></td>
            <td><strong>${o.TenKhach}</strong><br/><small style="color:var(--muted)">${o.SDTGiaoHang} • ${o.DiaChiGiao}</small></td>
            <td>${items || '-'}</td>
            <td>${o.NgayDat}<br/><small style="color:var(--muted)">${o.PhuongThuc}</small></td>
            <td style="font-weight:700;color:var(--tgdd-red)">${fmtVnd(o.TongTien)}</td>
            <td>${badgeForStatus(o.TrangThai)}${o.LyDoHuy ? `<div style="font-size:11px;color:#b91c1c;margin-top:3px;">${o.LyDoHuy}</div>` : ''}</td>
            <td>
              ${canCancel
                ? `<button class="btn btn-outline" style="color:var(--tgdd-red);border-color:#fda29b;" onclick="cancelOrder('${o.MaDH}')">Hủy đơn</button>`
                : `<span style="font-size:12px;color:var(--muted);">—</span>`}
            </td>
          </tr>`;
      }).join('')}
    </table>`;
}

async function cancelOrder(maDH) {
  const lyDo = prompt(`Lý do hủy đơn #${maDH}:`, 'Đổi sang mẫu điện thoại khác');
  if (lyDo === null) return;
  const res = await fetch(`/api/orders/${maDH}/cancel`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ lyDo })
  });
  const data = await res.json();
  alert(data.message || data.error);
  await loadAllData();
}

// ==================== 24H CÔNG NGHỆ & CSKH ====================
function renderNews() {
  document.getElementById('newsGrid').innerHTML = state.news.slice().reverse().map(n => `
    <article class="news-card">
      <div style="display:flex; justify-content:space-between; font-size:11.5px; color:var(--tgdd-blue); font-weight:700;">
        <span>${n.DanhMuc}</span><span>👁️ ${n.LuotXem}</span>
      </div>
      <h4 style="margin:8px 0; font-size:15.5px;">${n.TieuDe}</h4>
      <p style="font-size:13px; color:#344054; margin:0 0 8px;"><strong>${n.TomTat}</strong></p>
      <p style="font-size:13px; color:var(--muted); margin:0 0 12px;">${n.NoiDung}</p>
      <div style="margin-top:auto; font-size:12px; color:var(--muted); border-top:1px solid var(--border); padding-top:8px;">
        ${n.TacGia} • ${n.NgayDang}
      </div>
    </article>`).join('');
}

function renderCskh() {
  document.getElementById('cskhListWrap').innerHTML = state.cskh.slice().reverse().map(c => `
    <div style="border:1px solid var(--border); border-radius:10px; padding:12px; margin-bottom:10px;">
      <div style="display:flex; justify-content:space-between; align-items:center;">
        <strong>${c.HoTenKH} • <span style="color:var(--tgdd-blue);font-weight:600">${c.ChuDe}</span></strong>
        <span class="status-badge ${c.TrangThai === 'Đã phản hồi' ? 'st-done' : 'st-wait'}">${c.TrangThai}</span>
      </div>
      <div style="font-size:13px; margin:6px 0; color:#344054;">${c.NoiDung}</div>
      ${c.PhanHoi ? `<div style="font-size:12.5px; background:#fffbeb; border-left:3px solid var(--tgdd-yellow-dark); padding:8px 10px; border-radius:6px;"><strong>Quản trị viên:</strong> ${c.PhanHoi}</div>` : ''}
    </div>`).join('');
}

async function submitCskh() {
  const hoTen = document.getElementById('csName').value.trim();
  const sdt = document.getElementById('csPhone').value.trim();
  const noiDung = document.getElementById('csContent').value.trim();
  if (!hoTen || !sdt || !noiDung) {
    alert('Vui lòng nhập Họ tên, SĐT và Nội dung câu hỏi!');
    return;
  }
  const res = await fetch('/api/cskh', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      hoTen, sdt,
      email: document.getElementById('csEmail').value,
      chuDe: document.getElementById('csTopic').value,
      noiDung
    })
  });
  const data = await res.json();
  alert(data.message);
  document.getElementById('csContent').value = '';
  await loadAllData();
}

// ==================== CHATBOT TƯ VẤN AI ====================
function toggleChatbot(forceOpen) {
  const d = document.getElementById('chatbotDrawer');
  if (typeof forceOpen === 'boolean') d.classList.toggle('hidden', !forceOpen);
  else d.classList.toggle('hidden');
}

function quickAsk(q) {
  toggleChatbot(true);
  document.getElementById('chatInput').value = q;
  sendChat();
}

async function sendChat() {
  const input = document.getElementById('chatInput');
  const msg = input.value.trim();
  if (!msg) return;
  input.value = '';

  const body = document.getElementById('chatBody');
  body.innerHTML += `<div class="msg msg-user">${msg}</div>`;
  body.scrollTop = body.scrollHeight;

  const res = await fetch('/api/chatbot', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message: msg, customer: 'Khách hàng' })
  });
  const data = await res.json();

  const formatted = (data.reply || '').replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>');
  let recCards = '';
  if (data.recommendations && data.recommendations.length > 0) {
    recCards = `<div style="display:flex; flex-direction:column; gap:6px; margin-top:8px;">` +
      data.recommendations.map(p => `
        <div style="display:flex; justify-content:space-between; align-items:center; background:#f9fafb; border:1px solid var(--border); padding:6px 9px; border-radius:8px;">
          <div style="font-size:12px;"><strong>${p.TenDT}</strong><br/><span style="color:var(--tgdd-red);font-weight:700">${fmtVnd(p.DonGia)}</span></div>
          <button class="btn btn-yellow" style="padding:4px 10px; font-size:11.5px;" onclick="addToCart('${p.MaDT}')">Mua</button>
        </div>`).join('') + `</div>`;
  }

  body.innerHTML += `<div class="msg msg-ai">${formatted}${recCards}</div>`;
  body.scrollTop = body.scrollHeight;
}

// ==================== QUẢN TRỊ CỬA HÀNG & XML ====================
async function doAdminLogin() {
  const username = document.getElementById('admUser').value;
  const password = document.getElementById('admPass').value;
  const res = await fetch('/api/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  });
  if (!res.ok) {
    alert('Sai tên đăng nhập hoặc mật khẩu!');
    return;
  }
  state.adminUser = await res.json();
  document.getElementById('adminLoginBox').classList.add('hidden');
  document.getElementById('adminWorkspace').classList.remove('hidden');
  document.getElementById('admWelcome').textContent =
    `${state.adminUser.hoTen} (${state.adminUser.username}) • ${state.adminUser.quyen}`;
  renderAdminTables();
  loadXsdValidation();
  previewXslt();
}

function showAdminSub(name) {
  ['phones', 'orders', 'news', 'xsd', 'xslt'].forEach(s => {
    document.getElementById('adm-sub-' + s).classList.toggle('hidden', s !== name);
    const b = document.getElementById('admBtn-' + s);
    if (b) {
      b.className = s === name ? 'btn btn-yellow' : 'btn btn-outline';
    }
  });
  if (name === 'xsd') loadXsdValidation();
  if (name === 'xslt') previewXslt();
}

function renderAdminTables() {
  document.getElementById('admPhonesTable').innerHTML = `
    <table class="data-table">
      <tr><th>Mã</th><th>Tên điện thoại</th><th>Hãng</th><th>Cấu hình</th><th>Giá bán</th><th>Kho / Đã bán</th><th>Bán chạy</th><th>Thao tác</th></tr>
      ${state.phones.map(p => `
        <tr>
          <td><strong>${p.MaDT}</strong></td>
          <td>${p.TenDT}</td>
          <td>${p.HangSX}</td>
          <td>${p.ChipXuLy} • ${p.RAM}/${p.BoNho}</td>
          <td style="font-weight:700;color:var(--tgdd-red)">${fmtVnd(p.DonGia)}</td>
          <td>${p.SoLuong} / ${p.DaBan}</td>
          <td>${p.BanChay}</td>
          <td>
            <button class="btn btn-outline" style="padding:4px 8px" onclick="editPhone('${p.MaDT}')">Sửa</button>
            <button class="btn btn-danger" style="padding:4px 8px" onclick="deletePhone('${p.MaDT}')">Xóa</button>
          </td>
        </tr>`).join('')}
    </table>`;

  document.getElementById('admOrdersTable').innerHTML = `
    <table class="data-table">
      <tr><th>Mã đơn</th><th>Khách hàng</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái</th><th>Xử lý</th></tr>
      ${state.orders.slice().reverse().map(o => `
        <tr>
          <td><strong>#${o.MaDH}</strong></td>
          <td>${o.TenKhach} (${o.SDTGiaoHang})</td>
          <td>${o.NgayDat}</td>
          <td style="font-weight:700;color:var(--tgdd-red)">${fmtVnd(o.TongTien)}</td>
          <td>${badgeForStatus(o.TrangThai)}</td>
          <td style="display:flex; gap:6px;">
            <button class="btn btn-primary" style="padding:4px 9px" onclick="setOrderStatus('${o.MaDH}','Đang giao')">Giao hàng</button>
            <button class="btn btn-success" style="padding:4px 9px" onclick="setOrderStatus('${o.MaDH}','Hoàn thành')">Hoàn tất</button>
            <button class="btn btn-danger" style="padding:4px 9px" onclick="cancelOrder('${o.MaDH}')">Hủy</button>
          </td>
        </tr>`).join('')}
    </table>`;

  document.getElementById('admNewsList').innerHTML = state.news.map(n => `
    <div style="display:flex; justify-content:space-between; align-items:center; padding:8px; border-bottom:1px solid var(--border); font-size:13px;">
      <span><strong>${n.MaTin}:</strong> ${n.TieuDe}</span>
      <button class="btn btn-danger" style="padding:3px 8px" onclick="deleteNews('${n.MaTin}')">Xóa</button>
    </div>`).join('');

  document.getElementById('admCskhList').innerHTML = state.cskh.map(c => `
    <div style="padding:9px; border:1px solid var(--border); border-radius:8px; margin-bottom:8px; font-size:12.5px;">
      <strong>${c.HoTenKH} (${c.ChuDe}):</strong> ${c.NoiDung}
      <div style="margin-top:6px; display:flex; gap:6px;">
        <input id="rep-${c.MaYC}" class="input" style="padding:5px 8px; font-size:12px;" value="${c.PhanHoi || ''}" placeholder="Nhập phản hồi..." />
        <button class="btn btn-yellow" style="padding:4px 10px" onclick="replyCskh('${c.MaYC}')">Gửi</button>
      </div>
    </div>`).join('');
}

function editPhone(maDT) {
  const p = state.phones.find(x => x.MaDT === maDT);
  if (!p) return;
  document.getElementById('fMaDT').value = p.MaDT;
  document.getElementById('fTenDT').value = p.TenDT;
  document.getElementById('fHangSX').value = p.HangSX;
  document.getElementById('fChip').value = p.ChipXuLy;
  document.getElementById('fRam').value = p.RAM;
  document.getElementById('fBoNho').value = p.BoNho;
  document.getElementById('fPin').value = p.Pin;
  document.getElementById('fDonGia').value = p.DonGia;
  document.getElementById('fSoLuong').value = p.SoLuong;
  document.getElementById('fBanChay').value = p.BanChay;
  document.getElementById('fTrangThai').value = p.TrangThai;
  document.getElementById('fHinhAnh').value = p.HinhAnh || 'iphone16promax.png';
}

function clearPhoneForm() {
  document.getElementById('fMaDT').value = '';
  document.getElementById('fTenDT').value = '';
}

async function saveAdminPhone() {
  const brand = document.getElementById('fHangSX').value;
  const dmMap = { Apple: 'DM01', Samsung: 'DM02', Xiaomi: 'DM03', OPPO: 'DM04', Vivo: 'DM05', Realme: 'DM05' };
  const payload = {
    MaDT: document.getElementById('fMaDT').value,
    TenDT: document.getElementById('fTenDT').value,
    MaDM: dmMap[brand] || 'DM01',
    HangSX: brand,
    ChipXuLy: document.getElementById('fChip').value,
    RAM: document.getElementById('fRam').value,
    BoNho: document.getElementById('fBoNho').value,
    Pin: document.getElementById('fPin').value,
    DonGia: document.getElementById('fDonGia').value,
    SoLuong: document.getElementById('fSoLuong').value,
    BanChay: document.getElementById('fBanChay').value,
    TrangThai: document.getElementById('fTrangThai').value,
    HinhAnh: document.getElementById('fHinhAnh').value
  };
  if (!payload.TenDT) { alert('Vui lòng nhập Tên điện thoại!'); return; }
  await fetch('/api/admin/phones', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  clearPhoneForm();
  await loadAllData();
}

async function deletePhone(maDT) {
  if (!confirm(`Xóa sản phẩm ${maDT}?`)) return;
  await fetch(`/api/admin/phones/${maDT}`, { method: 'DELETE' });
  await loadAllData();
}

async function setOrderStatus(maDH, trangThai) {
  await fetch(`/api/orders/${maDH}/status`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ trangThai })
  });
  await loadAllData();
}

async function saveAdminNews() {
  const TieuDe = document.getElementById('nTieuDe').value.trim();
  const TomTat = document.getElementById('nTomTat').value.trim();
  if (!TieuDe || !TomTat) { alert('Vui lòng nhập Tiêu đề và Tóm tắt!'); return; }
  await fetch('/api/admin/news', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      TieuDe,
      DanhMuc: document.getElementById('nDanhMuc').value,
      TomTat,
      NoiDung: document.getElementById('nNoiDung').value || TomTat,
      TacGia: state.adminUser?.hoTen || 'Phạm Hữu Nguyên'
    })
  });
  document.getElementById('nTieuDe').value = '';
  document.getElementById('nTomTat').value = '';
  document.getElementById('nNoiDung').value = '';
  await loadAllData();
}

async function deleteNews(maTin) {
  await fetch(`/api/admin/news/${maTin}`, { method: 'DELETE' });
  await loadAllData();
}

async function replyCskh(maYC) {
  const phanHoi = document.getElementById('rep-' + maYC).value;
  await fetch(`/api/cskh/${maYC}/reply`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ phanHoi })
  });
  await loadAllData();
}

async function loadXsdValidation() {
  const res = await fetch('/api/xml/validate-all');
  const rows = await res.json();
  document.getElementById('xsdTableWrap').innerHTML = `
    <table class="data-table">
      <tr><th>#</th><th>Tệp XML</th><th>Lược đồ XSD</th><th>Báo cáo XSLT</th><th>Số dòng</th><th>Kết quả</th><th>Ghi chú</th></tr>
      ${rows.map(r => `
        <tr>
          <td>${r.stt}</td>
          <td><a href="/api/xml/raw/${r.name}" target="_blank"><strong>${r.xmlFile}</strong></a></td>
          <td><code>${r.xsdFile}</code></td>
          <td><a href="/xslt/${r.name}" target="_blank">${r.xsltFile}</a></td>
          <td><strong>${r.recordCount}</strong></td>
          <td><span class="status-badge ${r.valid ? 'st-done' : 'st-cancel'}">${r.valid ? '✓ VALID' : '✗ LỖI'}</span></td>
          <td>${r.message}</td>
        </tr>`).join('')}
    </table>`;
}

async function syncXmlToSql() {
  const res = await fetch('/api/xml/sync-sql', { method: 'POST' });
  const data = await res.json();
  const box = document.getElementById('syncSqlAlert');
  box.classList.remove('hidden');
  box.innerHTML = `<strong>✅ ${data.message}</strong><pre style="margin:8px 0 0; padding:8px; background:#111827; color:#86efac; border-radius:6px; overflow-x:auto; font-size:11.5px;">${data.sqlPreview}</pre>`;
}

function previewXslt() {
  const name = document.getElementById('selXsltReport').value;
  const filter = document.getElementById('txtXsltFilter').value;
  document.getElementById('xsltFrame').src = `/xslt/${name}?filter=${encodeURIComponent(filter)}`;
}

function openXsltNewTab() {
  const name = document.getElementById('selXsltReport').value;
  const filter = document.getElementById('txtXsltFilter').value;
  window.open(`/xslt/${name}?filter=${encodeURIComponent(filter)}`, '_blank');
}

window.addEventListener('DOMContentLoaded', loadAllData);
