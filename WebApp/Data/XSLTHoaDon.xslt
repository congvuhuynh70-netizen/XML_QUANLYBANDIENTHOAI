<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:template match="/HoaDonBanHang">
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Hóa Đơn Bán Hàng #<xsl:value-of select="DonHang/MaDH"/></title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f2f4f7; margin: 0; padding: 28px; color: #1d2939; }
          .invoice { max-width: 860px; margin: 0 auto; background: #fff; border-radius: 14px; box-shadow: 0 10px 30px rgba(16,24,40,0.08); overflow: hidden; border: 1px solid #e4e7ec; }
          .hdr { background: #ffd400; padding: 22px 30px; display: flex; justify-content: space-between; align-items: center; border-bottom: 3px solid #111827; }
          .brand { font-size: 24px; font-weight: 900; font-style: italic; color: #111827; }
          .brand span { font-style: normal; font-size: 13px; background: #111827; color: #ffd400; padding: 2px 8px; border-radius: 4px; margin-left: 6px; }
          .inv-code { text-align: right; }
          .inv-code h2 { margin: 0; font-size: 20px; color: #d0021b; }
          .body { padding: 26px 30px; }
          .info-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 16px; background: #f9fafb; border: 1px solid #e4e7ec; border-radius: 10px; padding: 16px; margin-bottom: 22px; font-size: 13.5px; }
          .info-grid div p { margin: 5px 0; }
          table { width: 100%; border-collapse: collapse; font-size: 13.5px; margin-bottom: 18px; }
          th { background: #111827; color: #ffd400; padding: 11px 12px; text-align: left; }
          td { padding: 11px 12px; border-bottom: 1px solid #e4e7ec; }
          .num { text-align: right; font-weight: 700; }
          .total-box { text-align: right; padding: 14px 16px; background: #fff1f2; border: 1px solid #fecdd3; border-radius: 10px; font-size: 18px; font-weight: 800; color: #d0021b; }
          .signs { display: grid; grid-template-columns: 1fr 1fr; text-align: center; margin-top: 32px; padding-bottom: 36px; font-size: 13.5px; }
          .toolbar { text-align: right; max-width: 860px; margin: 0 auto 12px; }
          .btn-print { background: #111827; color: #ffd400; border: none; padding: 9px 18px; border-radius: 8px; font-weight: 700; cursor: pointer; }
          @media print { body { background: #fff; padding: 0; } .toolbar { display: none; } .invoice { box-shadow: none; border: none; } }
        </style>
      </head>
      <body>
        <div class="toolbar">
          <button class="btn-print" onclick="window.print()">🖨️ In hóa đơn / Lưu PDF</button>
        </div>
        <div class="invoice">
          <div class="hdr">
            <div>
              <div class="brand">thegioididong<span>.xml store</span></div>
              <div style="font-size:12.5px;margin-top:4px;">48 Cao Thắng, Quận Hải Châu, TP. Đà Nẵng • Hotline: 1900 232 460</div>
            </div>
            <div class="inv-code">
              <h2>HÓA ĐƠN BÁN HÀNG</h2>
              <div style="font-size:13px;font-weight:700;">Mã đơn: #<xsl:value-of select="DonHang/MaDH"/></div>
              <div style="font-size:12px;color:#344054;">Ngày lập: <xsl:value-of select="DonHang/NgayDat"/></div>
            </div>
          </div>
          <div class="body">
            <div class="info-grid">
              <div>
                <p><strong>Khách hàng:</strong> <xsl:value-of select="DonHang/TenKhach"/> (<xsl:value-of select="DonHang/MaKH"/>)</p>
                <p><strong>Số điện thoại:</strong> <xsl:value-of select="DonHang/SDTGiaoHang"/></p>
                <p><strong>Địa chỉ nhận:</strong> <xsl:value-of select="DonHang/DiaChiGiao"/></p>
              </div>
              <div>
                <p><strong>Thanh toán:</strong> <xsl:value-of select="DonHang/PhuongThuc"/></p>
                <p><strong>Trạng thái đơn:</strong> <xsl:value-of select="DonHang/TrangThai"/></p>
                <p><strong>Nguồn dữ liệu:</strong> DonHang.xml &amp; ChiTietDonHang.xml (XSLT 1.0)</p>
              </div>
            </div>

            <table>
              <tr>
                <th>STT</th>
                <th>Mã SP</th>
                <th>Tên điện thoại</th>
                <th style="text-align:center">Số lượng</th>
                <th style="text-align:right">Đơn giá (VNĐ)</th>
                <th style="text-align:right">Thành tiền (VNĐ)</th>
              </tr>
              <xsl:for-each select="DanhSachChiTiet/ChiTietDonHang">
                <tr>
                  <td><xsl:value-of select="position()"/></td>
                  <td><strong><xsl:value-of select="MaDT"/></strong></td>
                  <td><xsl:value-of select="TenDT"/></td>
                  <td style="text-align:center"><xsl:value-of select="SoLuongMua"/></td>
                  <td class="num"><xsl:value-of select="format-number(DonGiaBan, '#,##0')"/> ₫</td>
                  <td class="num"><xsl:value-of select="format-number(ThanhTien, '#,##0')"/> ₫</td>
                </tr>
              </xsl:for-each>
            </table>

            <div class="total-box">
              TỔNG CỘNG THANH TOÁN: <xsl:value-of select="format-number(DonHang/TongTien, '#,##0')"/> ₫
            </div>

            <div class="signs">
              <div>
                <strong>Khách mua hàng</strong>
                <div style="font-size:12px;color:#667085;">(Ký, ghi rõ họ tên)</div>
                <div style="margin-top:52px;font-weight:600;"><xsl:value-of select="DonHang/TenKhach"/></div>
              </div>
              <div>
                <strong>Đại diện Cửa hàng</strong>
                <div style="font-size:12px;color:#667085;">(Ký, đóng dấu xác nhận)</div>
                <div style="margin-top:52px;font-weight:600;">Phạm Hữu Nguyên • Huỳnh Công Vũ</div>
              </div>
            </div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
