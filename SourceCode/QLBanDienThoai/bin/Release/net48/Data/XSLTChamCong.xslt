<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" /><meta http-equiv="X-UA-Compatible" content="IE=edge" />
        <title>Bảng Chấm Công Nhân Viên - UTE Mobile</title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, Arial, sans-serif; background: #f4f7fb; margin: 0; padding: 24px; color: #1e293b; }
          .card { max-width: 1020px; margin: 0 auto; background: #ffffff; border-radius: 12px; box-shadow: 0 8px 24px rgba(15,23,42,0.08); overflow: hidden; }
          .header { background-color: #0f4c81; background-image: linear-gradient(135deg, #0f4c81, #1d70b8); color: #fff; padding: 22px 28px; }
          .header h1 { margin: 0; font-size: 23px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #1e3a5f; color: #ffffff; padding: 11px 14px; font-size: 13px; text-align: left; }
          td { padding: 10px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13.5px; }
          tr:nth-child(even) { background: #f8fafc; }
          .footer { padding: 14px 28px; text-align: right; font-size: 12.5px; color: #64748b; background: #f8fafc; }
        </style>
      </head>
      <body>
        <div class="card">
          <div class="header">
            <h1>BẢNG CHẤM CÔNG ĐI LÀM NHÂN VIÊN</h1>
          </div>
          <table>
            <tr>
              <th>STT</th>
              <th>Mã CC</th>
              <th>Mã nhân viên</th>
              <th>Ngày / Tháng / Năm</th>
              <th>Ca làm việc</th>
              <th>Ghi chú</th>
            </tr>
            <xsl:for-each select="ChamCong[$Data = '' or contains(MaNV, $Data) or contains(MaCC, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaCC"/></strong></td>
                <td><strong><xsl:value-of select="MaNV"/></strong></td>
                <td><xsl:value-of select="Ngay"/>/<xsl:value-of select="Thang"/>/<xsl:value-of select="Nam"/></td>
                <td><xsl:value-of select="CaLam"/></td>
                <td><xsl:value-of select="GhiChu"/></td>
              </tr>
            </xsl:for-each>
          </table>
          <div class="footer">Nhóm thực hiện: Phạm Hữu Nguyên - Huỳnh Công Vũ</div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
