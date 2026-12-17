<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo XSLT - Tin Tức Công Nghệ</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f1f5f9; padding: 24px; }
          .wrap { max-width: 1120px; margin: 0 auto; background: #fff; border-radius: 12px; overflow: hidden; box-shadow: 0 8px 24px rgba(0,0,0,0.08); }
          .hdr { background: linear-gradient(135deg, #0f4c81, #2563eb); color: #fff; padding: 22px 28px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e293b; color: #fff; padding: 11px 14px; text-align: left; font-size: 13px; }
          td { padding: 10px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13.5px; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr"><h2 style="margin:0">DANH SÁCH TIN TỨC CÔNG NGHỆ &amp; NGUỒN RSS FEED</h2></div>
          <table>
            <tr><th>STT</th><th>Mã Tin</th><th>Tiêu đề bài viết</th><th>Chuyên mục</th><th>Tác giả</th><th>Ngày đăng</th><th>Lượt xem</th></tr>
            <xsl:for-each select="TinTuc[$Data = '' or contains(TieuDe, $Data) or contains(DanhMuc, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaTin"/></strong></td>
                <td><strong><xsl:value-of select="TieuDe"/></strong></td>
                <td><xsl:value-of select="DanhMuc"/></td>
                <td><xsl:value-of select="TacGia"/></td>
                <td><xsl:value-of select="NgayDang"/></td>
                <td><xsl:value-of select="LuotXem"/></td>
              </tr>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
