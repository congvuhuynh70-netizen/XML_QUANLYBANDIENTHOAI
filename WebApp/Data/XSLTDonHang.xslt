<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo XSLT - Đơn Đặt Hàng Trực Tuyến</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f1f5f9; padding: 24px; }
          .wrap { max-width: 1180px; margin: 0 auto; background: #fff; border-radius: 12px; overflow: hidden; box-shadow: 0 8px 24px rgba(0,0,0,0.08); }
          .hdr { background: linear-gradient(135deg, #0f4c81, #2563eb); color: #fff; padding: 22px 28px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e293b; color: #fff; padding: 11px 12px; text-align: left; font-size: 12.5px; }
          td { padding: 10px 12px; border-bottom: 1px solid #e2e8f0; font-size: 13px; }
          .num { text-align: right; font-weight: 700; color: #b91c1c; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr"><h2 style="margin:0">BÁO CÁO ĐƠN ĐẶT HÀNG &amp; TRẠNG THÁI HỦY ĐƠN TRỰC TUYẾN</h2></div>
          <table>
            <tr><th>STT</th><th>Mã ĐH</th><th>Khách hàng</th><th>SĐT</th><th>Địa chỉ giao</th><th>Ngày đặt</th><th style="text-align:right">Tổng tiền</th><th>Trạng thái</th><th>Lý do hủy</th></tr>
            <xsl:for-each select="DonHang[$Data = '' or contains(MaDH, $Data) or contains(TenKhach, $Data) or contains(TrangThai, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaDH"/></strong></td>
                <td><xsl:value-of select="TenKhach"/></td>
                <td><xsl:value-of select="SDTGiaoHang"/></td>
                <td><xsl:value-of select="DiaChiGiao"/></td>
                <td><xsl:value-of select="NgayDat"/></td>
                <td class="num"><xsl:value-of select="format-number(TongTien, '#,##0')"/> đ</td>
                <td><strong><xsl:value-of select="TrangThai"/></strong></td>
                <td><xsl:value-of select="LyDoHuy"/></td>
              </tr>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
