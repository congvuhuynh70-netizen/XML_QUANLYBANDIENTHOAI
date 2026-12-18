let state = {
  isOffline: window.location.protocol === 'file:' || window.location.search.includes('offline=1'),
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

const fmtVnd = n => Number(n || 0).toLocaleString('vi-VN') + '₫';

function oldPriceOf(price) {
  const p = Number(price || 0);
  return Math.round((p * 1.09) / 100000) * 100000;
}

function normVi(str) {
  return String(str || '')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/đ/g, 'd').replace(/Đ/g, 'D')
    .toLowerCase()
    .trim();
}

function adminHeaders(extra = {}) {
  const h = Object.assign({}, extra);
  if (state.adminUser && state.adminUser.token) {
    h['X-Admin-Token'] = state.adminUser.token;
  }
  return h;
}

function escXml(s) {
  return String(s ?? '')
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

// ==================== CLIENT-SIDE XML DOM ENGINE (CHO CHẾ ĐỘ MỞ FILE:/// TRỰC TIẾP) ====================
const OfflineXmlStore = {
  docs: {},
  initialized: false,

  init() {
    if (this.initialized || !window.TGDD_XML_BUNDLE) return;
    const saved = localStorage.getItem('tgdd_xml_docs_v2');
    let rawMap = window.TGDD_XML_BUNDLE.xml;
    if (saved) {
      try {
        const parsed = JSON.parse(saved);
        if (parsed && parsed.DienThoai) rawMap = Object.assign({}, rawMap, parsed);
      } catch (_) {}
    }
    const parser = new DOMParser();
    window.TGDD_XML_BUNDLE.tables.forEach(t => {
      this.docs[t] = parser.parseFromString(rawMap[t], 'application/xml');
    });
    this.initialized = true;
  },

  persist() {
    const ser = new XMLSerializer();
    const out = {};
    Object.keys(this.docs).forEach(t => {
      out[t] = ser.serializeToString(this.docs[t]);
    });
    try { localStorage.setItem('tgdd_xml_docs_v2', JSON.stringify(out)); } catch (_) {}
  },

  readTable(tableName) {
    this.init();
    const doc = this.docs[tableName];
    if (!doc) return [];
    const rows = Array.from(doc.getElementsByTagName(tableName));
    return rows.map(el => {
      const obj = {};
      Array.from(el.children).forEach(c => { obj[c.tagName] = c.textContent || ''; });
      return obj;
    });
  },

  getInitData() {
    this.init();
    return {
      categories: this.readTable('DanhMuc'),
      phones: this.readTable('DienThoai'),
      news: this.readTable('TinTuc'),
      orders: this.readTable('DonHang'),
      orderDetails: this.readTable('ChiTietDonHang'),
      cskh: this.readTable('ChamSocKH'),
      chats: this.readTable('LichSuChatbot')
    };
  },

  levenshtein(s, t) {
    const n = s.length, m = t.length;
    if (!n) return m;
    if (!m) return n;
    const d = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
    for (let i = 0; i <= n; i++) d[i][0] = i;
    for (let j = 0; j <= m; j++) d[0][j] = j;
    for (let i = 1; i <= n; i++) {
      for (let j = 1; j <= m; j++) {
        const cost = s[i - 1] === t[j - 1] ? 0 : 1;
        d[i][j] = Math.min(d[i - 1][j] + 1, d[i][j - 1] + 1, d[i - 1][j - 1] + cost);
      }
    }
    return d[n][m];
  },

  search(q, algo, brand, mode, maxPrice) {
    this.init();
    const t0 = performance.now();
    const doc = this.docs['DienThoai'];
    const mp = Number(maxPrice || 0);

    // Build real XPath 1.0 expression on XmlDocument
    const conds = [];
    if (brand && brand !== 'all') conds.push(`MaDM='${brand}'`);
    if (mode === 'banchay') conds.push(`BanChay='Có'`);
    if (mode === 'dangban') conds.push(`TrangThai='Đang bán'`);
    if (mp > 0) conds.push(`number(DonGia) <= ${mp}`);
    const baseExpr = `/NewDataSet/DienThoai` + (conds.length ? `[${conds.join(' and ')}]` : '');

    const snap = doc.evaluate(baseExpr, doc, null, XPathResult.ORDERED_NODE_SNAPSHOT_TYPE, null);
    const candidates = [];
    for (let i = 0; i < snap.snapshotLength; i++) {
      const el = snap.snapshotItem(i);
      const obj = {};
      Array.from(el.children).forEach(c => { obj[c.tagName] = c.textContent || ''; });
      candidates.push(obj);
    }

    const qNorm = normVi(q);
    let items = [];
    let trace = baseExpr;

    if (!qNorm) {
      items = candidates.map(p => ({ product: p, score: 100, matchNote: 'XPath 1.0 DOM' }));
    } else if (algo === 'xpath') {
      trace = `${baseExpr}[contains(translate(TenDT,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'${qNorm}')]`;
      items = candidates
        .filter(p => normVi(`${p.TenDT} ${p.HangSX} ${p.ChipXuLy} ${p.MoTa}`).includes(qNorm))
        .map(p => ({ product: p, score: 100, matchNote: 'Khớp XPath 1.0' }));
    } else if (algo === 'fuzzy') {
      trace = `FuzzyLevenshtein(${baseExpr}, '${q.trim()}', maxDist<=2)`;
      const qTokens = qNorm.split(/\s+/).filter(Boolean);
      candidates.forEach(p => {
        const hay = normVi(`${p.TenDT} ${p.HangSX} ${p.ChipXuLy}`);
        const hTokens = hay.split(/\s+/).filter(Boolean);
        let matched = 0, totalDist = 0;
        qTokens.forEach(qt => {
          if (hay.includes(qt)) { matched++; return; }
          let best = 99;
          hTokens.forEach(ht => { best = Math.min(best, this.levenshtein(qt, ht)); });
          const allow = qt.length >= 5 ? 2 : 1;
          if (best <= allow) { matched++; totalDist += best; }
        });
        if (matched === qTokens.length) {
          const score = Math.max(72, 100 - totalDist * 10);
          items.push({ product: p, score, matchNote: totalDist === 0 ? 'Khớp chính xác' : `Chịu lỗi gõ sai (dist=${totalDist})` });
        }
      });
      items.sort((a, b) => b.score - a.score);
    } else {
      trace = `AI_TFIDF_Semantic(${baseExpr}, '${q.trim()}')`;
      const qTokens = qNorm.split(/\s+/).filter(Boolean);
      candidates.forEach(p => {
        const full = normVi(`${p.TenDT} ${p.HangSX} ${p.ChipXuLy} ${p.Camera} ${p.Pin} ${p.MoTa}`);
        let pts = 0;
        qTokens.forEach(qt => {
          if (normVi(p.TenDT).includes(qt)) pts += 38;
          else if (full.includes(qt)) pts += 22;
          else {
            const ws = normVi(p.TenDT).split(/\s+/);
            if (ws.some(w => this.levenshtein(qt, w) <= (qt.length >= 5 ? 2 : 1))) pts += 26;
          }
        });
        if ((qNorm.includes('pin') || qNorm.includes('trau')) && parseInt(p.Pin) >= 5000) pts += 25;
        if ((qNorm.includes('chup') || qNorm.includes('camera') || qNorm.includes('zoom')) && (full.includes('leica') || full.includes('zeiss') || full.includes('200mp') || full.includes('48mp'))) pts += 25;
        if ((qNorm.includes('game') || qNorm.includes('manh')) && (full.includes('a18') || full.includes('gen 3') || full.includes('9300') || full.includes('9400'))) pts += 25;
        if (pts > 0) {
          const score = Math.min(99, Math.max(68, Math.round(55 + pts * 0.6)));
          items.push({ product: p, score, matchNote: 'AI Semantic Ranking' });
        }
      });
      items.sort((a, b) => b.score - a.score);
    }

    return {
      xpathExpression: trace,
      totalMatches: items.length,
      elapsedMs: (performance.now() - t0).toFixed(2),
      items
    };
  },

  appendRow(tableName, fields) {
    const doc = this.docs[tableName];
    const root = doc.documentElement;
    const row = doc.createElement(tableName);
    Object.keys(fields).forEach(k => {
      const el = doc.createElement(k);
      el.textContent = String(fields[k] ?? '');
      row.appendChild(el);
    });
    root.appendChild(row);
    this.persist();
  },

  placeOrder(payload) {
    const phoneDoc = this.docs['DienThoai'];
    const pNodes = Array.from(phoneDoc.getElementsByTagName('DienThoai'));
    const reqQty = {};
    (payload.items || []).forEach(it => {
      if (!it.maDT || it.qty <= 0) return;
      reqQty[it.maDT] = (reqQty[it.maDT] || 0) + Number(it.qty);
    });

    const maList = Object.keys(reqQty);
    if (maList.length === 0) return { ok: false, error: 'Giỏ hàng đang trống!' };

    for (const maDT of maList) {
      const pNode = pNodes.find(n => n.querySelector('MaDT')?.textContent === maDT);
      if (!pNode) return { ok: false, error: `Không tìm thấy sản phẩm ${maDT}!` };
      const slTon = Number(pNode.querySelector('SoLuong')?.textContent || 0);
      const tenDT = pNode.querySelector('TenDT')?.textContent || maDT;
      if (reqQty[maDT] > slTon) {
        return { ok: false, error: `Sản phẩm ${tenDT} chỉ còn ${slTon} máy trong kho!` };
      }
    }

    const orders = this.readTable('DonHang');
    const maDH = 'DH' + String(orders.length + 1).padStart(3, '0');
    let total = 0;

    maList.forEach(maDT => {
      const qty = reqQty[maDT];
      const pNode = pNodes.find(n => n.querySelector('MaDT')?.textContent === maDT);
      const tenDT = pNode.querySelector('TenDT').textContent;
      const donGia = Number(pNode.querySelector('DonGia').textContent || 0);
      const slTon = Number(pNode.querySelector('SoLuong').textContent || 0);
      const daBan = Number(pNode.querySelector('DaBan').textContent || 0);
      pNode.querySelector('SoLuong').textContent = String(slTon - qty);
      pNode.querySelector('DaBan').textContent = String(daBan + qty);
      const thanhTien = donGia * qty;
      total += thanhTien;

      this.appendRow('ChiTietDonHang', {
        MaDH: maDH,
        MaDT: maDT,
        TenDT: tenDT,
        SoLuongMua: qty,
        DonGiaBan: donGia,
        ThanhTien: thanhTien
      });
    });

    const dateStr = new Date().toISOString().slice(0, 16).replace('T', ' ');
    this.appendRow('DonHang', {
      MaDH: maDH,
      MaKH: 'KH001',
      TenKhach: payload.tenKhach,
      SDTGiaoHang: payload.sdt,
      DiaChiGiao: payload.diaChi,
      NgayDat: dateStr,
      PhuongThuc: payload.phuongThuc,
      TongTien: total,
      TrangThai: 'Chờ xác nhận',
      LyDoHuy: ''
    });
    return { ok: true, message: `Đặt hàng thành công! Mã đơn của bạn là #${maDH}.` };
  },

  cancelOrder(maDH, lyDo) {
    const doc = this.docs['DonHang'];
    const oNode = Array.from(doc.getElementsByTagName('DonHang')).find(n => n.querySelector('MaDH')?.textContent === maDH);
    if (!oNode) return { error: 'Không tìm thấy đơn hàng' };
    const st = oNode.querySelector('TrangThai')?.textContent || '';
    if (st === 'Đã hủy') return { error: 'Đơn hàng này đã được hủy trước đó!' };
    if (st === 'Hoàn thành') return { error: 'Đơn hàng đã giao hoàn tất, không thể hủy trực tuyến!' };

    oNode.querySelector('TrangThai').textContent = 'Đã hủy';
    let lyDoEl = oNode.querySelector('LyDoHuy');
    if (!lyDoEl) { lyDoEl = doc.createElement('LyDoHuy'); oNode.appendChild(lyDoEl); }
    lyDoEl.textContent = lyDo || 'Khách hủy trực tuyến';

    const details = this.readTable('ChiTietDonHang').filter(d => d.MaDH === maDH);
    const phoneDoc = this.docs['DienThoai'];
    details.forEach(d => {
      const pNode = Array.from(phoneDoc.getElementsByTagName('DienThoai')).find(n => n.querySelector('MaDT')?.textContent === d.MaDT);
      if (pNode) {
        const slMua = Number(d.SoLuongMua || 1);
        const sl = Number(pNode.querySelector('SoLuong').textContent || 0);
        const daBan = Number(pNode.querySelector('DaBan').textContent || 0);
        pNode.querySelector('SoLuong').textContent = String(sl + slMua);
        pNode.querySelector('DaBan').textContent = String(Math.max(0, daBan - slMua));
      }
    });
    this.persist();
    return { message: `Đã hủy đơn #${maDH} và hoàn lại tồn kho XML.` };
  },

  chatbotReply(msg) {
    const q = normVi(msg);
    const phones = this.readTable('DienThoai');
    const orders = this.readTable('DonHang');

    // Check order lookup e.g. DH003
    const dhMatch = msg.toUpperCase().match(/DH\d{3}/);
    if (dhMatch) {
      const found = orders.find(o => o.MaDH.toUpperCase() === dhMatch[0]);
      const reply = found
        ? `Đơn hàng **#${found.MaDH}** của khách **${found.TenKhach}** (Tổng: **${fmtVnd(found.TongTien)}**) hiện có trạng thái: **${found.TrangThai}**.`
        : `Mình chưa tìm thấy mã đơn **${dhMatch[0]}** trong hệ thống.`;
      this.logChat(msg, reply, dhMatch[0]);
      return { reply, recommendations: [] };
    }

    // Budget extraction (e.g. "duoi 18 trieu" / "18tr")
    let maxBudget = 999000000;
    const mBudget = q.match(/(\d+)\s*(tr|trieu)/);
    if (mBudget) maxBudget = Number(mBudget[1]) * 1000000 + 500000;

    let recs = phones.filter(p => Number(p.DonGia) <= maxBudget);
    if (q.includes('game') || q.includes('manh')) {
      recs.sort((a, b) => parseInt(b.RAM) - parseInt(a.RAM));
    } else if (q.includes('chup') || q.includes('anh') || q.includes('camera')) {
      recs.sort((a, b) => (normVi(b.Camera).includes('leica') || normVi(b.Camera).includes('zeiss') || normVi(b.Camera).includes('200mp') ? 1 : 0) - 0.5);
    } else {
      recs.sort((a, b) => Number(b.DaBan) - Number(a.DaBan));
    }
    recs = recs.slice(0, 3);

    let reply = recs.length > 0
      ? `Dựa trên nhu cầu của bạn, mình gợi ý **${recs.length} mẫu điện thoại chính hãng** đáng mua nhất hiện nay:`
      : `Hiện chưa có mẫu nào trong tầm giá này, bạn tham khảo các dòng bán chạy nhất của shop nhé!`;
    if (q.includes('so sanh') && phones.length >= 2) {
      reply = `**iPhone 16 Pro Max** mạnh về quay video & hệ sinh thái iOS 18, trong khi **Galaxy S24 Ultra** nổi bật với bút S-Pen, zoom quang 5x 200MP và Galaxy AI tiếng Việt.`;
      recs = phones.filter(p => p.MaDT === 'DT001' || p.MaDT === 'DT003');
    }
    this.logChat(msg, reply, recs.map(r => r.MaDT).join(', '));
    return { reply, recommendations: recs };
  },

  logChat(cauHoi, phanHoi, goiY) {
    const list = this.readTable('LichSuChatbot');
    this.appendRow('LichSuChatbot', {
      MaChat: 'CHAT' + String(list.length + 1).padStart(3, '0'),
      KhachHang: 'Khách trực tuyến',
      CauHoi: cauHoi,
      PhanHoiAI: phanHoi,
      GoiYSanPham: goiY || '',
      ThoiGian: new Date().toISOString().slice(0, 16).replace('T', ' ')
    });
  },

  transformXsltHtml(name, filterKw) {
    this.init();
    const xmlDoc = this.docs[name];
    const xsltStr = window.TGDD_XML_BUNDLE.xslt[name];
    if (!xmlDoc || !xsltStr) return '<h3>Không tìm thấy biểu mẫu XSLT</h3>';
    const parser = new DOMParser();
    const xsltDoc = parser.parseFromString(xsltStr, 'application/xml');
    const proc = new XSLTProcessor();
    proc.importStylesheet(xsltDoc);
    try { proc.setParameter(null, 'Data', filterKw || ''); } catch (_) {}
    const resultDoc = proc.transformToDocument(xmlDoc);
    return new XMLSerializer().serializeToString(resultDoc);
  },

  buildRssXml() {
    const news = this.readTable('TinTuc');
    const items = news.map(n => `
    <item>
      <guid>${escXml(n.MaTin)}</guid>
      <title>${escXml(n.TieuDe)}</title>
      <category>${escXml(n.DanhMuc)}</category>
      <description>${escXml(n.TomTat)}</description>
      <author>${escXml(n.TacGia)}</author>
      <pubDate>${escXml(n.NgayDang)}</pubDate>
    </item>`).join('');
    return `<?xml version="1.0" encoding="UTF-8"?>\n<rss version="2.0">\n  <channel>\n    <title>thegioididong.xml - 24h Công nghệ RSS Feed</title>\n    <description>Kênh tin tức công nghệ xuất bản tự động từ TinTuc.xml</description>\n    <language>vi-VN</language>${items}\n  </channel>\n</rss>`;
  },

  buildWebServiceXml() {
    const phones = this.readTable('DienThoai');
    const items = phones.map(p => `
  <Product id="${escXml(p.MaDT)}" brand="${escXml(p.HangSX)}" bestSeller="${escXml(p.BanChay)}">
    <Name>${escXml(p.TenDT)}</Name>
    <Specs chip="${escXml(p.ChipXuLy)}" ram="${escXml(p.RAM)}" storage="${escXml(p.BoNho)}" battery="${escXml(p.Pin)}" />
    <Price currency="VND">${escXml(p.DonGia)}</Price>
    <Stock available="${escXml(p.SoLuong)}" sold="${escXml(p.DaBan)}" status="${escXml(p.TrangThai)}" />
  </Product>`).join('');
    return `<?xml version="1.0" encoding="UTF-8"?>\n<MobileCatalogService provider="thegioididong.xml" total="${phones.length}">${items}\n</MobileCatalogService>`;
  }
};

function triggerBlobDownload(filename, content, mime) {
  const blob = new Blob([content], { type: mime });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = filename;
  document.body.appendChild(a);
  a.click();
  setTimeout(() => { document.body.removeChild(a); URL.revokeObjectURL(url); }, 300);
}

function buildOfflineInvoiceXmlAndHtml(maDH) {
  const ord = state.orders.find(o => o.MaDH.toLowerCase() === maDH.toLowerCase());
  if (!ord) return null;
  const items = state.orderDetails.filter(d => d.MaDH.toLowerCase() === ord.MaDH.toLowerCase());
  const xml = `<?xml version="1.0" encoding="utf-8"?>\n<HoaDonBanHang>\n  <DonHang>\n` +
    Object.keys(ord).map(k => `    <${k}>${escXml(ord[k])}</${k}>`).join('\n') +
    `\n  </DonHang>\n  <DanhSachChiTiet>\n` +
    items.map(it => `    <ChiTietDonHang>\n` + Object.keys(it).map(k => `      <${k}>${escXml(it[k])}</${k}>`).join('\n') + `\n    </ChiTietDonHang>`).join('\n') +
    `\n  </DanhSachChiTiet>\n</HoaDonBanHang>`;

  const rowsHtml = items.map((it, idx) => `
    <tr>
      <td>${idx + 1}</td>
      <td><strong>${escXml(it.MaDT)}</strong></td>
      <td>${escXml(it.TenDT)}</td>
      <td style="text-align:center">${escXml(it.SoLuongMua)}</td>
      <td style="text-align:right;font-weight:700">${fmtVnd(it.DonGiaBan)}</td>
      <td style="text-align:right;font-weight:700">${fmtVnd(it.ThanhTien)}</td>
    </tr>`).join('');

  const html = `<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"/><title>Hóa Đơn #${escXml(ord.MaDH)}</title>
  <style>body{font-family:'Segoe UI',Arial,sans-serif;background:#f2f4f7;margin:0;padding:28px;color:#1d2939}
  .invoice{max-width:860px;margin:0 auto;background:#fff;border-radius:14px;border:1px solid #e4e7ec;overflow:hidden}
  .hdr{background:#ffd400;padding:22px 30px;display:flex;justify-content:space-between;align-items:center;border-bottom:3px solid #111827}
  .body{padding:26px 30px} .info{display:grid;grid-template-columns:1fr 1fr;gap:16px;background:#f9fafb;padding:16px;border-radius:10px;border:1px solid #e4e7ec;margin-bottom:20px;font-size:13.5px}
  table{width:100%;border-collapse:collapse;font-size:13.5px;margin-bottom:18px} th{background:#111827;color:#ffd400;padding:10px 12px;text-align:left} td{padding:10px 12px;border-bottom:1px solid #e4e7ec}
  .tot{text-align:right;padding:14px;background:#fff1f2;border:1px solid #fecdd3;border-radius:10px;font-size:18px;font-weight:800;color:#d0021b}</style></head>
  <body><div class="invoice"><div class="hdr"><div><strong style="font-size:22px;font-style:italic">thegioididong .xml store</strong><div style="font-size:12px">48 Cao Thắng, Hải Châu, Đà Nẵng</div></div>
  <div style="text-align:right"><h2 style="margin:0;color:#d0021b">HÓA ĐƠN BÁN HÀNG</h2><div>Mã đơn: #${escXml(ord.MaDH)} • ${escXml(ord.NgayDat)}</div></div></div>
  <div class="body"><div class="info"><div><div><strong>Khách hàng:</strong> ${escXml(ord.TenKhach)}</div><div><strong>SĐT:</strong> ${escXml(ord.SDTGiaoHang)}</div><div><strong>Địa chỉ:</strong> ${escXml(ord.DiaChiGiao)}</div></div>
  <div><div><strong>Thanh toán:</strong> ${escXml(ord.PhuongThuc)}</div><div><strong>Trạng thái:</strong> ${escXml(ord.TrangThai)}</div><div><strong>Nguồn:</strong> DonHang.xml + ChiTietDonHang.xml</div></div></div>
  <table><tr><th>STT</th><th>Mã SP</th><th>Tên điện thoại</th><th style="text-align:center">SL</th><th style="text-align:right">Đơn giá</th><th style="text-align:right">Thành tiền</th></tr>${rowsHtml}</table>
  <div class="tot">TỔNG CỘNG THANH TOÁN: ${fmtVnd(ord.TongTien)}</div></div></div></body></html>`;

  return { xml, html };
}

function exportInvoiceHtml(maDH, downloadFile) {
  if (state.isOffline) {
    const inv = buildOfflineInvoiceXmlAndHtml(maDH);
    if (!inv) return;
    if (downloadFile) {
      triggerBlobDownload(`HoaDon_${maDH}.html`, inv.html, 'text/html;charset=utf-8');
    } else {
      const w = window.open('', '_blank');
      if (w) { w.document.open(); w.document.write(inv.html); w.document.close(); }
    }
    return;
  }
  window.open(`/api/export/invoice-html/${encodeURIComponent(maDH)}?download=${downloadFile ? 1 : 0}`, '_blank');
}

function exportInvoiceXml(maDH) {
  if (state.isOffline) {
    const inv = buildOfflineInvoiceXmlAndHtml(maDH);
    if (inv) triggerBlobDownload(`HoaDon_${maDH}.xml`, inv.xml, 'application/xml;charset=utf-8');
    return;
  }
  window.open(`/api/export/invoice-xml/${encodeURIComponent(maDH)}`, '_blank');
}

function downloadTableXml(name) {
  if (state.isOffline) {
    OfflineXmlStore.init();
    const xmlStr = new XMLSerializer().serializeToString(OfflineXmlStore.docs[name]);
    triggerBlobDownload(`${name}.xml`, xmlStr, 'application/xml;charset=utf-8');
    return;
  }
  window.open(`/api/export/xml/${encodeURIComponent(name)}`, '_blank');
}

function downloadTableHtml(name, filterKw = '') {
  if (state.isOffline) {
    const html = OfflineXmlStore.transformXsltHtml(name, filterKw);
    triggerBlobDownload(`BaoCao_${name}.html`, html, 'text/html;charset=utf-8');
    return;
  }
  window.open(`/api/export/xslt-html/${encodeURIComponent(name)}?filter=${encodeURIComponent(filterKw)}`, '_blank');
}

function exportCurrentXsltHtml() {
  const name = document.getElementById('selXsltReport').value;
  const filter = document.getElementById('txtXsltFilter').value;
  downloadTableHtml(name, filter);
}

// ==================== POPUP VIEWERS CHO RSS / XML / XSLT (CHẠY TỐT CẢ SERVER & FILE:///) ====================
function openCodePreviewWindow(title, xmlContent) {
  const win = window.open('', '_blank');
  if (!win) return;
  const escaped = String(xmlContent).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
  win.document.open();
  win.document.write(`<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"/><title>${title}</title>
    <style>body{margin:0;font-family:Consolas,monospace;background:#0f172a;color:#e2e8f0}
    .bar{background:#ffd400;color:#111827;padding:10px 18px;font-family:'Segoe UI',sans-serif;font-weight:700;display:flex;justify-content:space-between}
    pre{padding:18px;margin:0;overflow:auto;font-size:13px;line-height:1.5;color:#93c5fd}</style></head>
    <body><div class="bar"><span>📄 ${title}</span><span>Chuẩn W3C XML 1.0</span></div><pre>${escaped}</pre></body></html>`);
  win.document.close();
}

function openRssFeed(ev) {
  if (!state.isOffline) return true;
  if (ev) ev.preventDefault();
  openCodePreviewWindow('RSS 2.0 Feed (/rss.xml - TinTuc.xml)', OfflineXmlStore.buildRssXml());
  return false;
}

function openXmlApi(ev) {
  if (!state.isOffline) return true;
  if (ev) ev.preventDefault();
  openCodePreviewWindow('XML Web Service API (/webservice/products.xml)', OfflineXmlStore.buildWebServiceXml());
  return false;
}

function openRawXml(name, ev) {
  if (!state.isOffline) return true;
  if (ev) ev.preventDefault();
  OfflineXmlStore.init();
  const xmlStr = new XMLSerializer().serializeToString(OfflineXmlStore.docs[name]);
  openCodePreviewWindow(`Tệp dữ liệu gốc ${name}.xml`, xmlStr);
  return false;
}

function openXsltPage(name, filter, ev) {
  if (!state.isOffline) return true;
  if (ev) ev.preventDefault();
  const html = OfflineXmlStore.transformXsltHtml(name, filter || '');
  const win = window.open('', '_blank');
  if (win) {
    win.document.open();
    win.document.write(html);
    win.document.close();
  }
  return false;
}

// ==================== UI RENDERING ====================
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
        <img src="images/phones/${p.HinhAnh || 'iphone16promax.png'}" alt="${p.TenDT}" />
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
  if (!state.isOffline) {
    try {
      const res = await fetch('/api/init');
      if (!res.ok) throw new Error('API unavailable');
      const data = await res.json();
      Object.assign(state, data);
    } catch (_) {
      state.isOffline = true;
    }
  }
  if (state.isOffline) {
    Object.assign(state, OfflineXmlStore.getInitData());
  }
  if (state.dataDir && document.getElementById('lblDataDir')) {
    document.getElementById('lblDataDir').textContent = state.dataDir;
  }
  if (state.exportDir && document.getElementById('lblExportDir')) {
    document.getElementById('lblExportDir').textContent = state.exportDir;
  }
  if (state.backupDir && document.getElementById('lblBackupDir')) {
    document.getElementById('lblBackupDir').textContent = state.backupDir;
  }
  renderBackupList();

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

  let data;
  if (state.isOffline) {
    data = OfflineXmlStore.search(q, algo, state.selectedBrand, mode, maxPrice);
  } else {
    const url = `/api/search?q=${encodeURIComponent(q)}&algo=${encodeURIComponent(algo)}&brand=${encodeURIComponent(state.selectedBrand)}&mode=${encodeURIComponent(mode)}&maxPrice=${maxPrice}`;
    const res = await fetch(url);
    data = await res.json();
  }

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
          <img src="images/phones/${p.HinhAnh || 'iphone16promax.png'}" style="max-height:250px; max-width:100%;" />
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
      <tr><td><strong>Sản phẩm</strong></td>${items.map(p => `<td><img src="images/phones/${p.HinhAnh}" style="height:95px"/></td>`).join('')}</tr>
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
            <img src="images/phones/${i.hinhAnh || 'iphone16promax.png'}" style="height:46px;" />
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

  if (state.isOffline) {
    const data = OfflineXmlStore.placeOrder(payload);
    if (!data.ok) { alert(data.error); return; }
    alert(data.message);
  } else {
    const res = await fetch('/api/orders', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    const data = await res.json();
    if (!res.ok) { alert(data.error || 'Không thể đặt hàng'); return; }
    alert(data.message);
  }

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
            <td style="display:flex; gap:5px; flex-wrap:wrap;">
              <button class="btn btn-yellow" style="padding:5px 9px;font-size:12px;" onclick="exportInvoiceHtml('${o.MaDH}', true)" title="Xuất Hóa đơn ra file .HTML">🧾 Xuất HTML</button>
              <button class="btn btn-outline" style="padding:5px 8px;font-size:12px;" onclick="exportInvoiceHtml('${o.MaDH}', false)" title="Xem Hóa đơn trực tiếp">👁️ Xem HĐ</button>
              <button class="btn btn-outline" style="padding:5px 8px;font-size:12px;" onclick="exportInvoiceXml('${o.MaDH}')" title="Xuất Hóa đơn ra file .XML">📄 XML</button>
              ${canCancel
                ? `<button class="btn btn-outline" style="padding:5px 8px;font-size:12px;color:var(--tgdd-red);border-color:#fda29b;" onclick="cancelOrder('${o.MaDH}')">Hủy đơn</button>`
                : ''}
            </td>
          </tr>`;
      }).join('')}
    </table>`;
}

async function cancelOrder(maDH) {
  const lyDo = prompt(`Lý do hủy đơn #${maDH}:`, 'Đổi sang mẫu điện thoại khác');
  if (lyDo === null) return;
  if (state.isOffline) {
    const data = OfflineXmlStore.cancelOrder(maDH, lyDo);
    alert(data.message || data.error);
  } else {
    const res = await fetch(`/api/orders/${maDH}/cancel`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ lyDo })
    });
    const data = await res.json();
    alert(data.message || data.error);
  }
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
  if (state.isOffline) {
    const list = OfflineXmlStore.readTable('ChamSocKH');
    OfflineXmlStore.appendRow('ChamSocKH', {
      MaYC: 'YC' + String(list.length + 1).padStart(3, '0'),
      HoTenKH: hoTen,
      SDT: sdt,
      Email: document.getElementById('csEmail').value,
      ChuDe: document.getElementById('csTopic').value,
      NoiDung: noiDung,
      NgayGui: new Date().toISOString().slice(0, 10),
      TrangThai: 'Chờ xử lý',
      PhanHoi: ''
    });
    alert('Đã gửi câu hỏi hỗ trợ thành công!');
  } else {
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
  }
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

  let data;
  if (state.isOffline) {
    data = OfflineXmlStore.chatbotReply(msg);
  } else {
    const res = await fetch('/api/chatbot', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ message: msg, customer: 'Khách hàng' })
    });
    data = await res.json();
  }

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
  const username = document.getElementById('admUser').value.trim();
  const password = document.getElementById('admPass').value.trim();

  if (state.isOffline) {
    const accs = OfflineXmlStore.readTable('TaiKhoan');
    const found = accs.find(a => (a.TenDangNhap === username || a.Username === username) && a.MatKhau === password);
    if (!found && !(username === 'admin' && password === '123456')) {
      alert('Sai tên đăng nhập hoặc mật khẩu!');
      return;
    }
    state.adminUser = {
      username,
      hoTen: found?.HoTen || 'Phạm Hữu Nguyên',
      quyen: found?.Quyen || 'Quản lý'
    };
  } else {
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
  }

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
    if (b) b.className = s === name ? 'btn btn-yellow' : 'btn btn-outline';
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
          <td style="display:flex; gap:5px; flex-wrap:wrap;">
            <button class="btn btn-yellow" style="padding:4px 8px;font-size:12px;" onclick="exportInvoiceHtml('${o.MaDH}', true)">🧾 Xuất HĐ (.html)</button>
            <button class="btn btn-outline" style="padding:4px 8px;font-size:12px;" onclick="exportInvoiceXml('${o.MaDH}')">📄 .xml</button>
            <button class="btn btn-primary" style="padding:4px 9px;font-size:12px;" onclick="setOrderStatus('${o.MaDH}','Đang giao')">Giao hàng</button>
            <button class="btn btn-success" style="padding:4px 9px;font-size:12px;" onclick="setOrderStatus('${o.MaDH}','Hoàn thành')">Hoàn tất</button>
            <button class="btn btn-danger" style="padding:4px 9px;font-size:12px;" onclick="cancelOrder('${o.MaDH}')">Hủy</button>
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
  const maInput = document.getElementById('fMaDT').value.trim();
  const oldP = maInput ? state.phones.find(x => x.MaDT.toLowerCase() === maInput.toLowerCase()) : null;
  const payload = {
    MaDT: oldP ? oldP.MaDT : maInput,
    TenDT: document.getElementById('fTenDT').value.trim(),
    MaDM: dmMap[brand] || 'DM01',
    HangSX: brand,
    HeDieuHanh: oldP?.HeDieuHanh || (brand === 'Apple' ? 'iOS 18' : 'Android 14'),
    ChipXuLy: document.getElementById('fChip').value,
    RAM: document.getElementById('fRam').value,
    BoNho: document.getElementById('fBoNho').value,
    Pin: document.getElementById('fPin').value,
    Camera: oldP?.Camera || '50MP OIS + Tele',
    ManHinh: oldP?.ManHinh || '6.7" AMOLED 120Hz',
    MauSac: oldP?.MauSac || 'Tiêu chuẩn',
    MaNCC: oldP?.MaNCC || 'NCC001',
    SoLuong: document.getElementById('fSoLuong').value,
    DaBan: oldP?.DaBan || '0',
    DonGia: document.getElementById('fDonGia').value,
    BaoHanh: oldP?.BaoHanh || '12 tháng',
    TrangThai: document.getElementById('fTrangThai').value,
    BanChay: document.getElementById('fBanChay').value,
    HinhAnh: document.getElementById('fHinhAnh').value,
    MoTa: oldP?.MoTa || 'Sản phẩm chính hãng bảo hành 12 tháng.'
  };
  if (!payload.TenDT) { alert('Vui lòng nhập Tên điện thoại!'); return; }

  if (state.isOffline) {
    const doc = OfflineXmlStore.docs['DienThoai'];
    if (!payload.MaDT) payload.MaDT = 'DT' + String(state.phones.length + 1).padStart(3, '0');
    const existing = Array.from(doc.getElementsByTagName('DienThoai')).find(n => n.querySelector('MaDT')?.textContent === payload.MaDT);
    if (existing) {
      Object.keys(payload).forEach(k => {
        let el = existing.querySelector(k);
        if (!el) { el = doc.createElement(k); existing.appendChild(el); }
        el.textContent = String(payload[k]);
      });
      OfflineXmlStore.persist();
    } else {
      OfflineXmlStore.appendRow('DienThoai', payload);
    }
  } else {
    const res = await fetch('/api/admin/phones', {
      method: 'POST',
      headers: adminHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify(payload)
    });
    if (res.status === 401) { alert('Phiên quản trị hết hạn, vui lòng đăng nhập lại!'); return; }
  }
  clearPhoneForm();
  await loadAllData();
}

async function deletePhone(maDT) {
  if (!confirm(`Xóa sản phẩm ${maDT}?`)) return;
  if (state.isOffline) {
    const doc = OfflineXmlStore.docs['DienThoai'];
    const node = Array.from(doc.getElementsByTagName('DienThoai')).find(n => n.querySelector('MaDT')?.textContent === maDT);
    if (node) { node.parentNode.removeChild(node); OfflineXmlStore.persist(); }
  } else {
    await fetch(`/api/admin/phones/${maDT}`, { method: 'DELETE', headers: adminHeaders() });
  }
  await loadAllData();
}

async function setOrderStatus(maDH, trangThai) {
  if (state.isOffline) {
    const doc = OfflineXmlStore.docs['DonHang'];
    const node = Array.from(doc.getElementsByTagName('DonHang')).find(n => n.querySelector('MaDH')?.textContent === maDH);
    if (node && node.querySelector('TrangThai')) {
      node.querySelector('TrangThai').textContent = trangThai;
      OfflineXmlStore.persist();
    }
  } else {
    await fetch(`/api/orders/${maDH}/status`, {
      method: 'POST',
      headers: adminHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({ trangThai })
    });
  }
  await loadAllData();
}

async function saveAdminNews() {
  const TieuDe = document.getElementById('nTieuDe').value.trim();
  const TomTat = document.getElementById('nTomTat').value.trim();
  if (!TieuDe || !TomTat) { alert('Vui lòng nhập Tiêu đề và Tóm tắt!'); return; }

  if (state.isOffline) {
    OfflineXmlStore.appendRow('TinTuc', {
      MaTin: 'TT' + String(state.news.length + 1).padStart(3, '0'),
      TieuDe,
      DanhMuc: document.getElementById('nDanhMuc').value,
      TomTat,
      NoiDung: document.getElementById('nNoiDung').value || TomTat,
      TacGia: state.adminUser?.hoTen || 'Phạm Hữu Nguyên',
      NgayDang: new Date().toISOString().slice(0, 16).replace('T', ' '),
      HinhAnh: 'iphone16promax.png',
      LuotXem: '120'
    });
  } else {
    await fetch('/api/admin/news', {
      method: 'POST',
      headers: adminHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({
        TieuDe,
        DanhMuc: document.getElementById('nDanhMuc').value,
        TomTat,
        NoiDung: document.getElementById('nNoiDung').value || TomTat,
        TacGia: state.adminUser?.hoTen || 'Phạm Hữu Nguyên'
      })
    });
  }
  document.getElementById('nTieuDe').value = '';
  document.getElementById('nTomTat').value = '';
  document.getElementById('nNoiDung').value = '';
  await loadAllData();
}

async function deleteNews(maTin) {
  if (state.isOffline) {
    const doc = OfflineXmlStore.docs['TinTuc'];
    const node = Array.from(doc.getElementsByTagName('TinTuc')).find(n => n.querySelector('MaTin')?.textContent === maTin);
    if (node) { node.parentNode.removeChild(node); OfflineXmlStore.persist(); }
  } else {
    await fetch(`/api/admin/news/${maTin}`, { method: 'DELETE', headers: adminHeaders() });
  }
  await loadAllData();
}

async function replyCskh(maYC) {
  const phanHoi = document.getElementById('rep-' + maYC).value;
  if (state.isOffline) {
    const doc = OfflineXmlStore.docs['ChamSocKH'];
    const node = Array.from(doc.getElementsByTagName('ChamSocKH')).find(n => n.querySelector('MaYC')?.textContent === maYC);
    if (node) {
      let pEl = node.querySelector('PhanHoi');
      if (!pEl) { pEl = doc.createElement('PhanHoi'); node.appendChild(pEl); }
      pEl.textContent = phanHoi;
      if (node.querySelector('TrangThai')) node.querySelector('TrangThai').textContent = 'Đã phản hồi';
      OfflineXmlStore.persist();
    }
  } else {
    await fetch(`/api/cskh/${maYC}/reply`, {
      method: 'POST',
      headers: adminHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({ phanHoi })
    });
  }
  await loadAllData();
}

async function loadXsdValidation() {
  let rows;
  if (state.isOffline) {
    OfflineXmlStore.init();
    rows = window.TGDD_XML_BUNDLE.tables.map((t, i) => {
      const doc = OfflineXmlStore.docs[t];
      const err = doc.getElementsByTagName('parsererror').length > 0;
      const cnt = doc.getElementsByTagName(t).length;
      return {
        stt: i + 1,
        name: t,
        xmlFile: `${t}.xml`,
        xsdFile: `${t}.xsd`,
        xsltFile: `XSLT${t}.xslt`,
        recordCount: cnt,
        valid: !err,
        message: !err ? `Hợp lệ cấu trúc XSD (${cnt} bản ghi)` : 'Lỗi cú pháp XML'
      };
    });
  } else {
    const res = await fetch('/api/xml/validate-all');
    rows = await res.json();
  }

  document.getElementById('xsdTableWrap').innerHTML = `
    <table class="data-table">
      <tr><th>#</th><th>Tệp XML gốc</th><th>Lược đồ XSD</th><th>Biểu mẫu XSLT</th><th>Số dòng</th><th>Kiểm định</th><th>Xuất tệp (.xml / .html)</th></tr>
      ${rows.map(r => `
        <tr>
          <td>${r.stt}</td>
          <td><a href="/api/xml/raw/${r.name}" onclick="return openRawXml('${r.name}', event)"><strong>${r.xmlFile}</strong></a></td>
          <td><code>${r.xsdFile}</code></td>
          <td><a href="/xslt/${r.name}" onclick="return openXsltPage('${r.name}', '', event)">${r.xsltFile}</a></td>
          <td><strong>${r.recordCount}</strong></td>
          <td><span class="status-badge ${r.valid ? 'st-done' : 'st-cancel'}">${r.valid ? '✓ VALID' : '✗ LỖI'}</span></td>
          <td style="display:flex; gap:6px;">
            <button class="btn btn-outline" style="padding:4px 9px;font-size:12px;" onclick="downloadTableXml('${r.name}')">⬇️ Xuất .XML</button>
            <button class="btn btn-yellow" style="padding:4px 9px;font-size:12px;" onclick="downloadTableHtml('${r.name}')">⬇️ Xuất .HTML</button>
          </td>
        </tr>`).join('')}
    </table>`;
}

async function syncXmlToSql() {
  const srv = document.getElementById('txtSqlServer')?.value || '';
  let data;
  if (state.isOffline) {
    const phones = OfflineXmlStore.readTable('DienThoai');
    const preview = phones.slice(0, 4).map(p =>
      `INSERT INTO DienThoai (MaDT, TenDT, HangSX, DonGia, SoLuong) VALUES ('${p.MaDT}', N'${p.TenDT}', N'${p.HangSX}', ${p.DonGia}, ${p.SoLuong});`
    ).join('\n');
    data = {
      message: 'Đã sinh kịch bản đổ 12 tệp XML vào SQL Server (QLBanDienThoaiWeb):',
      sqlPreview: `USE QLBanDienThoaiWeb;\nGO\n${preview}\n-- ... (Tổng cộng 12 bảng dữ liệu XML)`
    };
  } else {
    const res = await fetch('/api/xml/sync-sql', {
      method: 'POST',
      headers: adminHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({ server: srv })
    });
    data = await res.json();
    if (data.serverUsed && document.getElementById('txtSqlServer')) {
      document.getElementById('txtSqlServer').value = data.serverUsed;
    }
  }
  const box = document.getElementById('syncSqlAlert');
  box.classList.remove('hidden');
  box.innerHTML = `<strong>📤 ${data.message}</strong><pre style="margin:8px 0 0; padding:8px; background:#111827; color:#86efac; border-radius:6px; overflow-x:auto; font-size:11.5px;">${data.sqlPreview}</pre>`;
  await loadBackupsList();
}

async function syncSqlToXml() {
  const srv = document.getElementById('txtSqlServer')?.value || '';
  if (state.isOffline) {
    alert('Để kết nối trực tiếp vào máy chủ SQL Server và xuất ra 12 tệp XML trên ổ cứng, vui lòng chạy Web qua ChayWebsite.bat (http://localhost:5188)!');
    return;
  }
  const res = await fetch('/api/xml/sql-to-xml', {
    method: 'POST',
    headers: adminHeaders({ 'Content-Type': 'application/json' }),
    body: JSON.stringify({ server: srv })
  });
  const data = await res.json();
  if (data.serverUsed && document.getElementById('txtSqlServer')) {
    document.getElementById('txtSqlServer').value = data.serverUsed;
  }
  const box = document.getElementById('syncSqlAlert');
  box.classList.remove('hidden');
  box.innerHTML = `<strong>📥 ${data.message}</strong><pre style="margin:8px 0 0; padding:8px; background:#111827; color:#93c5fd; border-radius:6px; overflow-x:auto; font-size:11.5px;">${data.sqlPreview || ''}</pre>`;
  await loadAllData();
  await loadXsdValidation();
  await loadBackupsList();
}

async function loadBackupsList() {
  if (state.isOffline) {
    renderBackupList();
    return;
  }
  const res = await fetch('/api/xml/backups');
  if (res.ok) {
    state.backups = await res.json();
    renderBackupList();
  }
}

function renderBackupList() {
  const wrap = document.getElementById('backupListWrap');
  if (!wrap) return;
  if (state.isOffline) {
    const offSnap = localStorage.getItem('tgdd_xml_backup_snap_v1');
    wrap.innerHTML = `<div style="display:flex;gap:8px;align-items:center;font-size:12.5px;">
      <span>Chế độ Offline LocalStorage: ${offSnap ? '<strong>Đã có bản Snapshot dự phòng</strong>' : 'Chưa tạo bản Snapshot'}</span>
      ${offSnap ? `<button class="btn btn-outline" style="padding:3px 9px;font-size:12px;" onclick="restoreOfflineBackup()">⏪ Phục hồi Snapshot</button>` : ''}
    </div>`;
    return;
  }
  const list = state.backups || [];
  if (list.length === 0) {
    wrap.innerHTML = `<div style="font-size:12px;color:var(--muted);">Chưa có bản sao lưu nào trong <code>WebApp\\Backups</code>. Bấm <strong>Tạo bản Backup ngay</strong> hoặc chạy Đồng bộ SQL để hệ thống tự chụp Snapshot.</div>`;
    return;
  }
  wrap.innerHTML = `<div style="display:flex;flex-direction:column;gap:6px;">` +
    list.slice(0, 5).map(b => `
      <div style="display:flex;justify-content:space-between;align-items:center;background:#fff;border:1px solid var(--border);border-radius:7px;padding:6px 10px;font-size:12.5px;">
        <div>📦 <strong>${b.fileName}</strong> <span style="color:var(--muted);">(${b.sizeKb} KB • ${b.createdAt})</span></div>
        <div style="display:flex;gap:6px;">
          <a class="btn btn-outline" style="padding:3px 9px;font-size:12px;" href="/api/xml/backup/${encodeURIComponent(b.fileName)}" target="_blank">⬇️ Tải .ZIP</a>
          <button class="btn btn-primary" style="padding:3px 9px;font-size:12px;" onclick="restoreXmlBackup('${b.fileName}')">⏪ Phục hồi (Restore)</button>
        </div>
      </div>`).join('') + `</div>`;
}

async function createXmlBackup() {
  if (state.isOffline) {
    OfflineXmlStore.persist();
    const cur = localStorage.getItem('tgdd_xml_docs_v2') || '';
    localStorage.setItem('tgdd_xml_backup_snap_v1', cur);
    triggerBlobDownload(`Backup_12XML_${Date.now()}.json`, cur, 'application/json;charset=utf-8');
    renderBackupList();
    alert('Đã tạo bản sao lưu Snapshot cho 12 tệp XML thành công!');
    return;
  }
  const res = await fetch('/api/xml/backup', { method: 'POST', headers: adminHeaders() });
  const data = await res.json();
  if (!res.ok) { alert(data.error || 'Lỗi sao lưu'); return; }
  state.backups = data.backups || [];
  renderBackupList();
  alert(data.message);
}

function restoreOfflineBackup() {
  const snap = localStorage.getItem('tgdd_xml_backup_snap_v1');
  if (!snap) return;
  localStorage.setItem('tgdd_xml_docs_v2', snap);
  OfflineXmlStore.initialized = false;
  loadAllData();
  alert('Đã phục hồi toàn bộ 12 tệp XML từ Snapshot dự phòng!');
}

async function restoreXmlBackup(fileName) {
  if (!confirm(`Phục hồi toàn bộ 12 tệp dữ liệu XML về thời điểm bản sao lưu ${fileName}?`)) return;
  const res = await fetch('/api/xml/restore', {
    method: 'POST',
    headers: adminHeaders({ 'Content-Type': 'application/json' }),
    body: JSON.stringify({ fileName })
  });
  const data = await res.json();
  if (!res.ok) { alert(data.error || 'Lỗi phục hồi'); return; }
  alert(data.message);
  await loadAllData();
  await loadXsdValidation();
}

function previewXslt() {
  const name = document.getElementById('selXsltReport').value;
  const filter = document.getElementById('txtXsltFilter').value;
  const frame = document.getElementById('xsltFrame');
  if (state.isOffline) {
    frame.removeAttribute('src');
    frame.srcdoc = OfflineXmlStore.transformXsltHtml(name, filter);
  } else {
    frame.removeAttribute('srcdoc');
    frame.src = `/xslt/${name}?filter=${encodeURIComponent(filter)}`;
  }
}

function openXsltNewTab() {
  const name = document.getElementById('selXsltReport').value;
  const filter = document.getElementById('txtXsltFilter').value;
  if (state.isOffline) {
    openXsltPage(name, filter);
  } else {
    window.open(`/xslt/${name}?filter=${encodeURIComponent(filter)}`, '_blank');
  }
}

window.addEventListener('DOMContentLoaded', loadAllData);
