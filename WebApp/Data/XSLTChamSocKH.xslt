<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo XSLT - Chăm Sóc Khách Hàng</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f1f5f9; padding: 24px; }
          .wrap { max-width: 1120px; margin: 0 auto; background: #fff; border-radius: 12px; overflow: hidden; box-shadow: 0 8px 24px rgba(0,0,0,0.08); }
          .hdr { background: linear-gradient(135deg, #0f4c81, #2563eb); color: #fff; padding: 22px 28px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e293b; color: #fff; padding: 11px 14px; text-align: left; font-size: 13px; }
          td { padding: 10px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13px; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr"><h2 style="margin:0">PHIẾU YÊU CẦU CHĂM SÓC KHÁCH HÀNG TRỰC TUYẾN</h2></div>
          <table>
            <tr><th>Mã YC</th><th>Khách hàng</th><th>SĐT</th><th>Chủ đề</th><th>Nội dung</th><th>Trạng thái</th><th>Phản hồi CSKH</th></tr>
            <xsl:for-each select="ChamSocKH[$Data = '' or contains(HoTenKH, $Data) or contains(ChuDe, $Data)]">
              <tr>
                <td><strong><xsl:value-of select="MaYC"/></strong></td>
                <td><xsl:value-of select="HoTenKH"/></td>
                <td><xsl:value-of select="SDT"/></td>
                <td><xsl:value-of select="ChuDe"/></td>
                <td><xsl:value-of select="NoiDung"/></td>
                <td><strong><xsl:value-of select="TrangThai"/></strong></td>
                <td><xsl:value-of select="PhanHoi"/></td>
              </tr>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
