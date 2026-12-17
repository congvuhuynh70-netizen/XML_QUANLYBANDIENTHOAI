<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" exclude-result-prefixes="xsl">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo XSLT - Sản Phẩm Điện Thoại Di Động</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f1f5f9; margin: 0; padding: 24px; color: #0f172a; }
          .wrap { max-width: 1220px; margin: 0 auto; background: #fff; border-radius: 14px; box-shadow: 0 10px 30px rgba(15,23,42,0.08); overflow: hidden; }
          .hdr { background: linear-gradient(135deg, #0f4c81, #2563eb); color: #fff; padding: 24px 30px; }
          .hdr h1 { margin: 0; font-size: 23px; }
          .hdr p { margin: 6px 0 0; opacity: 0.9; font-size: 13.5px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e293b; color: #fff; padding: 11px 12px; font-size: 12.5px; text-align: left; }
          td { padding: 10px 12px; border-bottom: 1px solid #e2e8f0; font-size: 13px; }
          tr:nth-child(even) { background: #f8fafc; }
          .num { text-align: right; font-weight: 700; color: #1d4ed8; }
          .hot { display: inline-block; padding: 2px 8px; border-radius: 99px; background: #fee2e2; color: #b91c1c; font-weight: 700; font-size: 11px; }
          .ftr { padding: 14px 30px; text-align: right; font-size: 12.5px; color: #64748b; background: #f8fafc; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr">
            <h1>BÁO CÁO XSLT: DANH MỤC &amp; SẢN PHẨM ĐIỆN THOẠI DI ĐỘNG</h1>
            <p>Website UTE Mobile AI - Ứng dụng Công nghệ XML, XSD, XPath, XSLT &amp; RSS 2.0</p>
          </div>
          <table>
            <tr>
              <th>STT</th><th>Mã ĐT</th><th>Tên sản phẩm</th><th>Hãng</th><th>Cấu hình (Chip / RAM / Bộ nhớ)</th>
              <th style="text-align:right">Đã bán</th><th style="text-align:right">Tồn kho</th><th style="text-align:right">Đơn giá (VNĐ)</th><th>Trạng thái</th>
            </tr>
            <xsl:for-each select="DienThoai[$Data = '' or contains(MaDT, $Data) or contains(TenDT, $Data) or contains(HangSX, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaDT"/></strong></td>
                <td>
                  <strong><xsl:value-of select="TenDT"/></strong>
                  <xsl:if test="BanChay = 'Có'"> <span class="hot">BÁN CHẠY</span></xsl:if>
                </td>
                <td><xsl:value-of select="HangSX"/></td>
                <td><xsl:value-of select="ChipXuLy"/> / <xsl:value-of select="RAM"/> / <xsl:value-of select="BoNho"/></td>
                <td class="num"><xsl:value-of select="DaBan"/></td>
                <td class="num"><xsl:value-of select="SoLuong"/></td>
                <td class="num"><xsl:value-of select="format-number(DonGia, '#,##0')"/> đ</td>
                <td><xsl:value-of select="TrangThai"/></td>
              </tr>
            </xsl:for-each>
          </table>
          <div class="ftr">Sinh viên thực hiện: Phạm Hữu Nguyên (23115053122327) - Huỳnh Công Vũ (2415053122151)</div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
