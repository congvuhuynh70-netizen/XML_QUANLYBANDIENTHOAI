<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" /><meta http-equiv="X-UA-Compatible" content="IE=edge" />
        <title>Báo Cáo Danh Sách Điện Thoại Di Động - UTE Mobile</title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, Arial, sans-serif; background: #f4f7fb; margin: 0; padding: 28px; color: #1e293b; }
          .card { max-width: 1120px; margin: 0 auto; background: #ffffff; border-radius: 12px; box-shadow: 0 8px 24px rgba(15,23,42,0.08); overflow: hidden; }
          .header { background-color: #0f4c81; background-image: linear-gradient(135deg, #0f4c81, #1d70b8); color: #fff; padding: 24px 32px; }
          .header h1 { margin: 0; font-size: 24px; letter-spacing: 0.5px; }
          .header p { margin: 6px 0 0; opacity: 0.9; font-size: 14px; }
          .meta { display: flex; justify-content: space-between; padding: 14px 32px; background: #eef5fc; font-size: 13px; border-bottom: 1px solid #dbe7f3; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e3a5f; color: #ffffff; padding: 12px 14px; font-size: 13px; text-align: left; }
          td { padding: 11px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13.5px; }
          tr:nth-child(even) { background: #f8fafc; }
          tr:hover { background: #eff6ff; }
          .num { text-align: right; font-weight: 600; color: #0f4c81; }
          .badge { display: inline-block; padding: 3px 10px; border-radius: 12px; background: #dbeafe; color: #1e40af; font-weight: 600; font-size: 12px; }
          .footer { padding: 16px 32px; text-align: right; font-size: 13px; color: #64748b; background: #f8fafc; }
        </style>
      </head>
      <body>
        <div class="card">
          <div class="header">
            <h1>DANH SÁCH ĐIỆN THOẠI DI ĐỘNG</h1>
            <p>Hệ Thống Quản Lý Bán Điện Thoại Di Động Ứng Dụng XML - Trường ĐH Sư Phạm Kỹ Thuật (ĐHĐN)</p>
          </div>
          <div class="meta">
            <span>Bộ lọc tra cứu: <strong><xsl:choose><xsl:when test="$Data = ''">Tất cả sản phẩm</xsl:when><xsl:otherwise><xsl:value-of select="$Data"/></xsl:otherwise></xsl:choose></strong></span>
            <span>Đơn vị: Cửa hàng UTE Mobile Đà Nẵng</span>
          </div>
          <table>
            <tr>
              <th>STT</th>
              <th>Mã ĐT</th>
              <th>Tên điện thoại</th>
              <th>Hãng SX</th>
              <th>RAM / Bộ nhớ</th>
              <th>Màu sắc</th>
              <th style="text-align:right">Tồn kho</th>
              <th style="text-align:right">Đơn giá (VNĐ)</th>
              <th>Bảo hành</th>
            </tr>
            <xsl:for-each select="DienThoai[$Data = '' or contains(MaDT, $Data) or contains(TenDT, $Data) or contains(HangSX, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaDT"/></strong></td>
                <td><xsl:value-of select="TenDT"/></td>
                <td><span class="badge"><xsl:value-of select="HangSX"/></span></td>
                <td><xsl:value-of select="RAM"/> / <xsl:value-of select="BoNho"/></td>
                <td><xsl:value-of select="MauSac"/></td>
                <td class="num"><xsl:value-of select="SoLuong"/></td>
                <td class="num"><xsl:value-of select="format-number(DonGia, '#,##0')"/> đ</td>
                <td><xsl:value-of select="BaoHanh"/></td>
              </tr>
            </xsl:for-each>
          </table>
          <div class="footer">
            Nhóm thực hiện: Phạm Hữu Nguyên (23115053122327) - Huỳnh Công Vũ (2415053122151)
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
