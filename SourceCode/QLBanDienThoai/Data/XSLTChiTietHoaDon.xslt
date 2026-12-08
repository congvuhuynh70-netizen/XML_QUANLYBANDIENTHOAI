<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" /><meta http-equiv="X-UA-Compatible" content="IE=edge" />
        <title>Chi Tiết Hóa Đơn Bán Điện Thoại - UTE Mobile</title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, Arial, sans-serif; background: #f4f7fb; margin: 0; padding: 28px; color: #1e293b; }
          .card { max-width: 980px; margin: 0 auto; background: #ffffff; border-radius: 12px; box-shadow: 0 8px 24px rgba(15,23,42,0.08); overflow: hidden; }
          .header { background-color: #0f4c81; background-image: linear-gradient(135deg, #0f4c81, #1d70b8); color: #fff; padding: 24px 32px; }
          .header h1 { margin: 0; font-size: 24px; }
          .header p { margin: 6px 0 0; opacity: 0.9; font-size: 14px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e3a5f; color: #ffffff; padding: 12px 14px; font-size: 13px; text-align: left; }
          td { padding: 11px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13.5px; }
          tr:nth-child(even) { background: #f8fafc; }
          .num { text-align: right; font-weight: 600; color: #0f4c81; }
          .footer { padding: 16px 32px; text-align: right; font-size: 13px; color: #64748b; background: #f8fafc; }
        </style>
      </head>
      <body>
        <div class="card">
          <div class="header">
            <h1>DANH SÁCH CHI TIẾT HÓA ĐƠN BÁN ĐIỆN THOẠI</h1>
            <p>Cửa Hàng Điện Thoại Di Động UTE Mobile - Đà Nẵng</p>
          </div>
          <table>
            <tr>
              <th>STT</th>
              <th>Mã hóa đơn</th>
              <th>Mã điện thoại</th>
              <th style="text-align:right">Số lượng mua</th>
              <th style="text-align:right">Đơn giá bán (VNĐ)</th>
              <th style="text-align:right">Thành tiền (VNĐ)</th>
            </tr>
            <xsl:for-each select="ChiTietHoaDon[$Data = '' or MaHD = $Data or contains(MaDT, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaHD"/></strong></td>
                <td><xsl:value-of select="MaDT"/></td>
                <td class="num"><xsl:value-of select="SoLuongMua"/></td>
                <td class="num"><xsl:value-of select="format-number(DonGiaBan, '#,##0')"/> đ</td>
                <td class="num"><xsl:value-of select="format-number(ThanhTien, '#,##0')"/> đ</td>
              </tr>
            </xsl:for-each>
          </table>
          <div class="footer">Nhóm thực hiện: Phạm Hữu Nguyên - Huỳnh Công Vũ</div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
