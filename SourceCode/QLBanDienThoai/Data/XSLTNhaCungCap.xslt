<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" /><meta http-equiv="X-UA-Compatible" content="IE=edge" />
        <title>Danh Sách Nhà Cung Cấp - UTE Mobile</title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, Arial, sans-serif; background: #f4f7fb; margin: 0; padding: 24px; color: #1e293b; }
          .card { max-width: 1080px; margin: 0 auto; background: #ffffff; border-radius: 12px; box-shadow: 0 8px 24px rgba(15,23,42,0.08); overflow: hidden; }
          .header { background-color: #0f4c81; background-image: linear-gradient(135deg, #0f4c81, #1d70b8); color: #fff; padding: 22px 28px; }
          .header h1 { margin: 0; font-size: 23px; }
          .header p { margin: 6px 0 0; opacity: 0.92; font-size: 13.5px; }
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
            <h1>DANH SÁCH NHÀ CUNG CẤP ĐIỆN THOẠI</h1>
            <p>Hệ Thống Quản Lý Bán Điện Thoại Di Động Ứng Dụng XML</p>
          </div>
          <table>
            <tr>
              <th>STT</th>
              <th>Mã NCC</th>
              <th>Tên nhà cung cấp</th>
              <th>Địa chỉ</th>
              <th>Số điện thoại</th>
              <th>Email</th>
              <th>Trạng thái</th>
            </tr>
            <xsl:for-each select="NhaCungCap[$Data = '' or contains(MaNCC, $Data) or contains(TenNCC, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaNCC"/></strong></td>
                <td><xsl:value-of select="TenNCC"/></td>
                <td><xsl:value-of select="DiaChi"/></td>
                <td><xsl:value-of select="SDT"/></td>
                <td><xsl:value-of select="Email"/></td>
                <td><xsl:value-of select="TrangThai"/></td>
              </tr>
            </xsl:for-each>
          </table>
          <div class="footer">Nhóm thực hiện: Phạm Hữu Nguyên (23115053122327) - Huỳnh Công Vũ (2415053122151)</div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
