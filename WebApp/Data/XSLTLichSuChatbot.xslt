<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo XSLT - Lịch Sử Tư Vấn AI Chatbot</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f1f5f9; padding: 24px; }
          .wrap { max-width: 1120px; margin: 0 auto; background: #fff; border-radius: 12px; overflow: hidden; box-shadow: 0 8px 24px rgba(0,0,0,0.08); }
          .hdr { background: linear-gradient(135deg, #0f4c81, #7c3aed); color: #fff; padding: 22px 28px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e293b; color: #fff; padding: 11px 14px; text-align: left; font-size: 13px; }
          td { padding: 10px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13px; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr"><h2 style="margin:0">NHẬT KÝ TƯ VẤN KHÁCH HÀNG BẰNG TRỢ LÝ AI CHATBOT (LichSuChatbot.xml)</h2></div>
          <table>
            <tr><th>Mã phiên</th><th>Khách hàng</th><th>Câu hỏi của khách</th><th>Phản hồi tư vấn của AI</th><th>Mã ĐT gợi ý</th><th>Thời gian</th></tr>
            <xsl:for-each select="LichSuChatbot[$Data = '' or contains(CauHoi, $Data) or contains(GoiYSanPham, $Data)]">
              <tr>
                <td><strong><xsl:value-of select="MaChat"/></strong></td>
                <td><xsl:value-of select="KhachHang"/></td>
                <td><xsl:value-of select="CauHoi"/></td>
                <td><xsl:value-of select="PhanHoiAI"/></td>
                <td><strong><xsl:value-of select="GoiYSanPham"/></strong></td>
                <td><xsl:value-of select="ThoiGian"/></td>
              </tr>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
