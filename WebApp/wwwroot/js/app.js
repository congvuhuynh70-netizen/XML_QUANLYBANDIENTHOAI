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
  compareIds: ['DT001', 'DT003'],
  adminUser: null
};

const fmtVnd = n => Number(n || 0).toLocaleString('vi-VN') + ' đ';

async function loadAllData() {
  const res = await fetch('/api/init');
  const data = await res.json();
  Object.assign(state, data);

  document.getElementById('stTotalModels').textContent = state.phones.length + ' dòng máy';
  const hotCount = state.phones.filter(p => p.BanChay === 'Có').length;
  document.getElementById('stBestSellers').textContent = hotCount + ' máy HOT';

  renderCategoryPills();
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

  document.querySelectorAll('.nav-btn[data-tab]').forEach(b => {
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

function renderCategoryPills() {
  const wrap = document.getElementById('categoryPills');
  let html = `<button class="pill ${state.selectedBrand === 'all' ? 'active' : ''}" onclick="selectBrand('all')">🌐 Tất cả thương hiệu (${state.phones.length})</button>`;
  state.categories.forEach(c => {
    const active = state.selectedBrand === c.MaDM ? 'active' : '';
    html += `<button class="pill ${active}" onclick="selectBrand('${c.MaDM}')">${c.TenDM}</button>`;
  });
  wrap.innerHTML = html;
}

function selectBrand(maDM) {
  state.selectedBrand = maDM;
  renderCategoryPills();
  runSearch();
}

function resetSearch() {
  document.getElementById('txtSearch').value = '';
  document.getElementById('selPrice').value = '0';
  document.getElementById('selMode').value = 'all';
  state.selectedBrand = 'all';
  renderCategoryPills();
  runSearch();
}

async function runSearch() {
  const q = document.getElementById('txtSearch').value;
  const algo = document.getElementById('selAlgo').value;
  const maxPrice = document.getElementById('selPrice').value;
  const mode = document.getElementById('selMode').value;

  const url = `/api/search?q=${encodeURIComponent(q)}&algo=${encodeURIComponent(algo)}&brand=${encodeURIComponent(state.selectedBrand)}&mode=${encodeURIComponent(mode)}&maxPrice=${maxPrice}`;
  const res = await fetch(url);
  const data = await res.json();

  document.getElementById('lblXpathTrace').textContent = data.xpathExpression;
  document.getElementById('lblMatchCount').textContent = data.totalMatches;
  document.getElementById('lblElapsed').textContent = data.elapsedMs;

  const grid = document.getElementById('productGrid');
  if (!data.items || data.items.length === 0) {
    grid.innerHTML = `<div class="card-panel" style="grid-column:1/-1;text-align:center;">Không tìm thấy sản phẩm khớp điều kiện. Hãy thử chuyển sang thuật toán <strong>Fuzzy Levenshtein</strong> hoặc hỏi <strong>Trợ lý AI Chatbot</strong>!</div>`;
    return;
  }

  grid.innerHTML = data.items.map(item => {
    const p = item.product;
    const isHot = p.BanChay === 'Có';
    const showScore = q.trim().length > 0;
    return `
      <div class="phone-card" id="product-${p.MaDT}">
        ${isHot ? '<span class="badge-hot">🔥 BÁN CHẠY</span>' : ''}
        ${showScore ? `<span class="badge-score">${item.score}% khớp</span>` : ''}
        <div class="phone-img-wrap" onclick="showDetail('${p.MaDT}')">
          <img src="/images/phones/${p.HinhAnh || 'iphone16promax.png'}" alt="${p.TenDT}" />
        </div>
        <div class="phone-brand">${p.HangSX} • ${p.HeDieuHanh}</div>
        <div class="phone-title" onclick="showDetail('${p.MaDT}')">${p.TenDT}</div>
        <div class="phone-specs">${p.ChipXuLy} • ${p.RAM}/${p.BoNho} • Pin ${p.Pin}</div>
        <div class="phone-price">${fmtVnd(p.DonGia)}</div>
        <div class="phone-meta">
          <span>Đã bán: <strong>${p.DaBan}</strong></span>
          <span>Kho: <strong>${p.SoLuong}</strong> máy</span>
        </div>
        ${showScore ? `<div style="font-size:11px;color:#6d28d9;margin-bottom:8px;">${item.matchNote}</div>` : ''}
        <div class="card-actions">
          <button class="btn btn-primary" onclick="addToCart('${p.MaDT}')">🛒 Mua ngay</button>
          <button class="btn btn-outline" title="Xem chi tiết" onclick="showDetail('${p.MaDT}')">📋</button>
          <button class="btn btn-outline" title="Đưa vào bảng So sánh AI" onclick="toggleCompare('${p.MaDT}')">⚖️</button>
        </div>
      </div>`;
  }).join('');
}

function showDetail(maDT) {
  const p = state.phones.find(x => x.MaDT === maDT);
  if (!p) return;
  const modal = document.getElementById('detailModal');
  document.getElementById('detailModalContent').innerHTML = `
    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:14px;">
      <h3 style="margin:0; color:var(--primary);">📱 Chi Tiết Sản Phẩm (${p.MaDT} - DienThoai.xml)</h3>
      <button class="btn btn-outline" onclick="closeModal()">Đóng ✕</button>
    </div>
    <div class="grid-2">
      <div style="display:flex; align-items:center; justify-content:center; background:#f8fafc; border-radius:12px; padding:20px;">
        <img src="/images/phones/${p.HinhAnh || 'iphone16promax.png'}" style="max-height:260px; max-width:100%;" />
      </div>
      <div>
        <span class="status-badge st-ship">${p.HangSX} • ${p.TrangThai}</span>
        ${p.BanChay === 'Có' ? '<span class="status-badge st-cancel">🔥 TOP BÁN CHẠY</span>' : ''}
        <h2 style="margin:8px 0;">${p.TenDT}</h2>
        <div style="font-size:24px; font-weight:800; color:var(--danger); margin-bottom:10px;">${fmtVnd(p.DonGia)}</div>
        <p style="font-size:13.5px; color:#334155;">${p.MoTa}</p>
        <table class="data-table" style="margin-bottom:14px;">
          <tr><td><strong>Vi xử lý (Chip)</strong></td><td>${p.ChipXuLy} (${p.HeDieuHanh})</td></tr>
          <tr><td><strong>RAM / Bộ nhớ</strong></td><td>${p.RAM} / ${p.BoNho}</td></tr>
          <tr><td><strong>Màn hình</strong></td><td>${p.ManHinh}</td></tr>
          <tr><td><strong>Camera</strong></td><td>${p.Camera}</td></tr>
          <tr><td><strong>Dung lượng Pin</strong></td><td>${p.Pin}</td></tr>
          <tr><td><strong>Màu sắc / Bảo hành</strong></td><td>${p.MauSac} • Chính hãng ${p.BaoHanh}</td></tr>
          <tr><td><strong>Tồn kho / Đã bán</strong></td><td>Còn ${p.SoLuong} máy • Đã bán ${p.DaBan} máy</td></tr>
        </table>
        <div style="display:flex; gap:10px;">
          <button class="btn btn-success" onclick="addToCart('${p.MaDT}'); closeModal();">🛒 Thêm vào giỏ &amp; Đặt mua</button>
          <button class="btn btn-purple" onclick="closeModal(); toggleChatbot(true); quickAsk('Đánh giá chi tiết ${p.TenDT}');">🤖 Hỏi AI về máy này</button>
        </div>
      </div>
    </div>`;
  modal.classList.remove('hidden');
}

function closeModal() {
  document.getElementById('detailModal').classList.add('hidden');
}

// ==================== AI SMART COMPARE ====================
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
    box.innerHTML = `<p>Chưa có sản phẩm nào trong bảng so sánh. Hãy bấm nút <strong>⚖️</strong> trên thẻ điện thoại bất kỳ!</p>`;
    return;
  }

  // AI Value Score calculation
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
    <div style="padding:12px 16px; background:#eff6ff; border-left:4px solid #2563eb; border-radius:8px; margin-bottom:16px; font-size:13.5px;">
      🤖 <strong>Nhận định từ AI Engine:</strong> Trong ${items.length} dòng máy đang đối chiếu, <strong>${best.TenDT}</strong> đạt chỉ số Hiệu năng / Giá thành cao nhất (<strong>${calcAiPoints(best)}/100 điểm AI</strong>) với chip <em>${best.ChipXuLy}</em>, RAM <em>${best.RAM}</em> và mức giá <strong>${fmtVnd(best.DonGia)}</strong>.
    </div>
    <table class="data-table">
      <tr>
        <th>Tiêu chí kỹ thuật</th>
        ${items.map(p => `<th>${p.TenDT} (${p.MaDT})</th>`).join('')}
      </tr>
      <tr><td><strong>Hình ảnh</strong></td>${items.map(p => `<td><img src="/images/phones/${p.HinhAnh}" style="height:95px"/></td>`).join('')}</tr>
      <tr><td><strong>Giá bán niêm yết</strong></td>${items.map(p => `<td style="color:var(--danger);font-weight:800">${fmtVnd(p.DonGia)}</td>`).join('')}</tr>
      <tr><td><strong>Điểm AI Đánh giá</strong></td>${items.map(p => `<td><span class="status-badge st-done">${calcAiPoints(p)} / 100 điểm AI</span></td>`).join('')}</tr>
      <tr><td><strong>Chip xử lý &amp; HĐH</strong></td>${items.map(p => `<td>${p.ChipXuLy} (${p.HeDieuHanh})</td>`).join('')}</tr>
      <tr><td><strong>RAM / Bộ nhớ trong</strong></td>${items.map(p => `<td>${p.RAM} / ${p.BoNho}</td>`).join('')}</tr>
      <tr><td><strong>Camera</strong></td>${items.map(p => `<td>${p.Camera}</td>`).join('')}</tr>
      <tr><td><strong>Màn hình &amp; Pin</strong></td>${items.map(p => `<td>${p.ManHinh} • Pin ${p.Pin}</td>`).join('')}</tr>
      <tr><td><strong>Lượt bán thực tế</strong></td>${items.map(p => `<td>Đã bán ${p.DaBan} máy (Tồn: ${p.SoLuong})</td>`).join('')}</tr>
      <tr><td><strong>Thao tác</strong></td>${items.map(p => `<td><button class="btn btn-primary" onclick="addToCart('${p.MaDT}')">🛒 Chọn mua</button></td>`).join('')}</tr>
    </table>`;
}

// ==================== CART & ONLINE ORDERING ====================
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
    wrap.innerHTML = `<p style="color:var(--muted);">Giỏ hàng chưa có sản phẩm. Hãy chọn điện thoại từ Cửa hàng hoặc nhờ AI Chatbot gợi ý!</p>`;
    return;
  }
  const sum = state.cart.reduce((s, i) => s + i.donGia * i.qty, 0);
  wrap.innerHTML = `
    <table class="data-table">
      <tr><th>Sản phẩm</th><th>Đơn giá</th><th>Số lượng</th><th>Thành tiền</th></tr>
      ${state.cart.map(i => `
        <tr>
          <td><strong>${i.tenDT}</strong></td>
          <td>${fmtVnd(i.donGia)}</td>
          <td>
            <button class="btn btn-outline" style="padding:2px 8px" onclick="updateCartQty('${i.maDT}',-1)">-</button>
            <strong style="margin:0 8px">${i.qty}</strong>
            <button class="btn btn-outline" style="padding:2px 8px" onclick="updateCartQty('${i.maDT}',1)">+</button>
          </td>
          <td style="font-weight:700;color:var(--danger)">${fmtVnd(i.donGia * i.qty)}</td>
        </tr>`).join('')}
    </table>
    <div style="text-align:right; font-size:19px; font-weight:800; color:var(--danger); margin-top:14px;">
      Tổng thanh toán: ${fmtVnd(sum)}
    </div>`;
}

async function submitOrder() {
  if (state.cart.length === 0) {
    alert('Giỏ hàng đang trống!');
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
    alert(data.error || 'Lỗi đặt hàng');
    return;
  }
  alert(data.message);
  state.cart = [];
  updateCartBadge();
  await loadAllData();
  switchTab('orders');
}

function badgeForStatus(st) {
  if (st === 'Hoàn thành') return '<span class="status-badge st-done">Hoàn thành</span>';
  if (st === 'Đang giao') return '<span class="status-badge st-ship">Đang giao</span>';
  if (st === 'Đã hủy') return '<span class="status-badge st-cancel">Đã hủy</span>';
  return '<span class="status-badge st-wait">Chờ xác nhận</span>';
}

function renderOrders() {
  const kw = (document.getElementById('txtOrderFilter')?.value || '').toLowerCase();
  const list = state.orders.slice().reverse().filter(o =>
    !kw || o.MaDH.toLowerCase().includes(kw) || o.TenKhach.toLowerCase().includes(kw) || (o.SDTGiaoHang || '').includes(kw)
  );

  const wrap = document.getElementById('ordersListWrap');
  wrap.innerHTML = `
    <table class="data-table">
      <tr><th>Mã ĐH</th><th>Khách hàng &amp; SĐT</th><th>Sản phẩm đặt mua</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái</th><th>Thao tác trực tuyến</th></tr>
      ${list.map(o => {
        const items = state.orderDetails.filter(d => d.MaDH === o.MaDH)
          .map(d => `${d.TenDT} (x${d.SoLuongMua})`).join('<br/>');
        const canCancel = o.TrangThai !== 'Đã hủy' && o.TrangThai !== 'Hoàn thành';
        return `
          <tr>
            <td><strong>${o.MaDH}</strong></td>
            <td><strong>${o.TenKhach}</strong><br/><small>${o.SDTGiaoHang} • ${o.DiaChiGiao}</small></td>
            <td>${items || '-'}</td>
            <td>${o.NgayDat}<br/><small style="color:var(--muted)">${o.PhuongThuc}</small></td>
            <td style="font-weight:700;color:var(--danger)">${fmtVnd(o.TongTien)}</td>
            <td>${badgeForStatus(o.TrangThai)}${o.LyDoHuy ? `<div style="font-size:11px;color:#b91c1c;margin-top:3px;">Lý do: ${o.LyDoHuy}</div>` : ''}</td>
            <td>
              ${canCancel
                ? `<button class="btn btn-danger" onclick="cancelOrder('${o.MaDH}')">✕ Hủy đơn hàng</button>`
                : `<span style="font-size:12px;color:var(--muted);">Đã khóa trạng thái</span>`}
            </td>
          </tr>`;
      }).join('')}
    </table>`;
}

async function cancelOrder(maDH) {
  const lyDo = prompt(`Nhập lý do hủy đơn hàng trực tuyến ${maDH}:`, 'Thay đổi phiên bản màu sắc / cấu hình máy');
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

// ==================== NEWS & CSKH ====================
function renderNews() {
  document.getElementById('newsGrid').innerHTML = state.news.slice().reverse().map(n => `
    <article class="news-card" id="news-${n.MaTin}">
      <div style="display:flex; justify-content:space-between; font-size:11.5px; color:var(--primary-light); font-weight:700;">
        <span>${n.DanhMuc}</span><span>👁️ ${n.LuotXem} lượt xem</span>
      </div>
      <h4 style="margin:8px 0; font-size:16px;">${n.TieuDe}</h4>
      <p style="font-size:13px; color:#334155; margin:0 0 10px;"><strong>${n.TomTat}</strong></p>
      <p style="font-size:13px; color:var(--muted); margin:0 0 12px;">${n.NoiDung}</p>
      <div style="margin-top:auto; font-size:12px; color:var(--muted); border-top:1px solid var(--border); padding-top:8px;">
        ✍️ ${n.TacGia} • 🕒 ${n.NgayDang}
      </div>
    </article>`).join('');
}

function renderCskh() {
  document.getElementById('cskhListWrap').innerHTML = state.cskh.slice().reverse().map(c => `
    <div style="border:1px solid var(--border); border-radius:10px; padding:12px; margin-bottom:10px; background:#f8fafc;">
      <div style="display:flex; justify-content:space-between;">
        <strong>[${c.MaYC}] ${c.ChuDe} — ${c.HoTenKH}</strong>
        <span class="status-badge ${c.TrangThai === 'Đã phản hồi' ? 'st-done' : 'st-wait'}">${c.TrangThai}</span>
      </div>
      <div style="font-size:13px; margin:6px 0;">"${c.NoiDung}"</div>
      ${c.PhanHoi ? `<div style="font-size:12.5px; color:#1d4ed8; background:#eff6ff; padding:8px; border-radius:6px;"><strong>CSKH UTE Mobile phản hồi:</strong> ${c.PhanHoi}</div>` : ''}
    </div>`).join('');
}

async function submitCskh() {
  const hoTen = document.getElementById('csName').value.trim();
  const sdt = document.getElementById('csPhone').value.trim();
  const noiDung = document.getElementById('csContent').value.trim();
  if (!hoTen || !sdt || !noiDung) {
    alert('Vui lòng điền Họ tên, SĐT và Nội dung cần tư vấn!');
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

// ==================== AI CHATBOT ====================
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
    body: JSON.stringify({ message: msg, customer: 'Khách Web UTE' })
  });
  const data = await res.json();

  const formatted = (data.reply || '').replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>');
  let recCards = '';
  if (data.recommendations && data.recommendations.length > 0) {
    recCards = `<div style="display:flex; flex-direction:column; gap:6px; margin-top:8px;">` +
      data.recommendations.map(p => `
        <div style="display:flex; justify-content:space-between; align-items:center; background:#f1f5f9; padding:6px 9px; border-radius:8px;">
          <div style="font-size:12px;"><strong>${p.TenDT}</strong><br/><span style="color:#dc2626;font-weight:700">${fmtVnd(p.DonGia)}</span></div>
          <button class="btn btn-primary" style="padding:4px 9px; font-size:11.5px;" onclick="addToCart('${p.MaDT}')">+ Giỏ</button>
        </div>`).join('') + `</div>`;
  }

  body.innerHTML += `<div class="msg msg-ai">${formatted}${recCards}</div>`;
  body.scrollTop = body.scrollHeight;
}

// ==================== ADMIN PANEL ====================
async function doAdminLogin() {
  const username = document.getElementById('admUser').value;
  const password = document.getElementById('admPass').value;
  const res = await fetch('/api/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  });
  if (!res.ok) {
    alert('Sai tài khoản hoặc mật khẩu trong TaiKhoan.xml!');
    return;
  }
  state.adminUser = await res.json();
  document.getElementById('adminLoginBox').classList.add('hidden');
  document.getElementById('adminWorkspace').classList.remove('hidden');
  document.getElementById('admWelcome').textContent =
    `Đang đăng nhập: ${state.adminUser.hoTen} (${state.adminUser.username}) • Quyền: ${state.adminUser.quyen}`;
  renderAdminTables();
  loadXsdValidation();
  previewXslt();
}

function showAdminSub(name) {
  ['phones', 'orders', 'news', 'xsd', 'xslt'].forEach(s => {
    document.getElementById('adm-sub-' + s).classList.toggle('hidden', s !== name);
  });
  if (name === 'xsd') loadXsdValidation();
  if (name === 'xslt') previewXslt();
}

function renderAdminTables() {
  document.getElementById('admPhonesTable').innerHTML = `
    <table class="data-table">
      <tr><th>Mã ĐT</th><th>Tên sản phẩm</th><th>Hãng</th><th>Cấu hình</th><th>Đơn giá</th><th>Tồn / Bán</th><th>Bán chạy</th><th>Thao tác XML</th></tr>
      ${state.phones.map(p => `
        <tr>
          <td><strong>${p.MaDT}</strong></td>
          <td>${p.TenDT}</td>
          <td>${p.HangSX}</td>
          <td>${p.ChipXuLy} • ${p.RAM}/${p.BoNho}</td>
          <td style="font-weight:700">${fmtVnd(p.DonGia)}</td>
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
      <tr><th>Mã ĐH</th><th>Khách hàng</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái hiện tại</th><th>Cập nhật trạng thái DonHang.xml</th></tr>
      ${state.orders.slice().reverse().map(o => `
        <tr>
          <td><strong>${o.MaDH}</strong></td>
          <td>${o.TenKhach} (${o.SDTGiaoHang})</td>
          <td>${o.NgayDat}</td>
          <td style="font-weight:700;color:var(--danger)">${fmtVnd(o.TongTien)}</td>
          <td>${badgeForStatus(o.TrangThai)}</td>
          <td style="display:flex; gap:6px;">
            <button class="btn btn-primary" style="padding:4px 9px" onclick="setOrderStatus('${o.MaDH}','Đang giao')">🚚 Giao hàng</button>
            <button class="btn btn-success" style="padding:4px 9px" onclick="setOrderStatus('${o.MaDH}','Hoàn thành')">✅ Hoàn thành</button>
            <button class="btn btn-danger" style="padding:4px 9px" onclick="cancelOrder('${o.MaDH}')">✕ Hủy</button>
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
      <strong>[${c.MaYC}] ${c.HoTenKH} (${c.ChuDe}):</strong> ${c.NoiDung}
      <div style="margin-top:6px; display:flex; gap:6px;">
        <input id="rep-${c.MaYC}" class="input" style="padding:5px 8px; font-size:12px;" value="${c.PhanHoi || ''}" placeholder="Nhập câu trả lời CSKH..." />
        <button class="btn btn-primary" style="padding:4px 10px" onclick="replyCskh('${c.MaYC}')">Trả lời</button>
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
  if (!confirm(`Xóa sản phẩm ${maDT} khỏi DienThoai.xml?`)) return;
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
  if (!TieuDe || !TomTat) { alert('Vui lòng nhập Tiêu đề và Tóm tắt tin tức!'); return; }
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
      <tr><th>STT</th><th>Tệp Dữ Liệu XML</th><th>Lược Đồ XSD</th><th>Biểu Diễn XSLT</th><th>Số Bản Ghi</th><th>Trạng Thái Kiểm Định</th><th>Chi Tiết</th></tr>
      ${rows.map(r => `
        <tr>
          <td>${r.stt}</td>
          <td><a href="/api/xml/raw/${r.name}" target="_blank"><strong>${r.xmlFile}</strong></a></td>
          <td><code>${r.xsdFile}</code></td>
          <td><a href="/xslt/${r.name}" target="_blank">${r.xsltFile}</a></td>
          <td><strong>${r.recordCount}</strong></td>
          <td><span class="status-badge ${r.valid ? 'st-done' : 'st-cancel'}">${r.valid ? '✓ HỢP LỆ (VALID)' : '✗ LỖI XSD'}</span></td>
          <td>${r.message}</td>
        </tr>`).join('')}
    </table>`;
}

async function syncXmlToSql() {
  const res = await fetch('/api/xml/sync-sql', { method: 'POST' });
  const data = await res.json();
  const box = document.getElementById('syncSqlAlert');
  box.classList.remove('hidden');
  box.innerHTML = `<strong>✅ ${data.message}</strong><pre style="margin:8px 0 0; padding:8px; background:#0f172a; color:#86efac; border-radius:6px; overflow-x:auto; font-size:11.5px;">${data.sqlPreview}</pre>`;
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
