<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo XSLT - Chi Tiết Đơn Hàng</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f1f5f9; padding: 24px; }
          .wrap { max-width: 1020px; margin: 0 auto; background: #fff; border-radius: 12px; overflow: hidden; box-shadow: 0 8px 24px rgba(0,0,0,0.08); }
          .hdr { background: linear-gradient(135deg, #0f4c81, #2563eb); color: #fff; padding: 22px 28px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e293b; color: #fff; padding: 11px 14px; text-align: left; font-size: 13px; }
          td { padding: 10px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13.5px; }
          .num { text-align: right; font-weight: 700; color: #0f4c81; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr"><h2 style="margin:0">CHI TIẾT SẢN PHẨM TRONG ĐƠN HÀNG TRỰC TUYẾN</h2></div>
          <table>
            <tr><th>STT</th><th>Mã ĐH</th><th>Mã ĐT</th><th>Tên điện thoại</th><th style="text-align:right">Số lượng</th><th style="text-align:right">Đơn giá</th><th style="text-align:right">Thành tiền</th></tr>
            <xsl:for-each select="ChiTietDonHang[$Data = '' or contains(MaDH, $Data) or contains(TenDT, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaDH"/></strong></td>
                <td><xsl:value-of select="MaDT"/></td>
                <td><xsl:value-of select="TenDT"/></td>
                <td class="num"><xsl:value-of select="SoLuongMua"/></td>
                <td class="num"><xsl:value-of select="format-number(DonGiaBan, '#,##0')"/> đ</td>
                <td class="num"><xsl:value-of select="format-number(ThanhTien, '#,##0')"/> đ</td>
              </tr>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
