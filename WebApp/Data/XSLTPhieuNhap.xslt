<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data"></xsl:param>
  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" /><meta http-equiv="X-UA-Compatible" content="IE=edge" />
        <title>Danh Sách Phiếu Nhập Kho - UTE Mobile</title>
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
          .num { text-align: right; font-weight: 700; color: #15803d; }
          .footer { padding: 14px 28px; text-align: right; font-size: 12.5px; color: #64748b; background: #f8fafc; }
        </style>
      </head>
      <body>
        <div class="card">
          <div class="header">
            <h1>DANH SÁCH PHIẾU NHẬP KHO ĐIỆN THOẠI</h1>
            <p>Hệ Thống Quản Lý Bán Điện Thoại Di Động Ứng Dụng XML</p>
          </div>
          <table>
            <tr>
              <th>STT</th>
              <th>Mã phiếu nhập</th>
              <th>Mã NCC</th>
              <th>Mã nhân viên</th>
              <th>Ngày nhập</th>
              <th style="text-align:right">Tổng tiền nhập (VNĐ)</th>
              <th>Ghi chú</th>
            </tr>
            <xsl:for-each select="PhieuNhap[$Data = '' or contains(MaPN, $Data) or contains(MaNCC, $Data) or contains(MaNV, $Data)]">
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><strong><xsl:value-of select="MaPN"/></strong></td>
                <td><xsl:value-of select="MaNCC"/></td>
                <td><xsl:value-of select="MaNV"/></td>
                <td><xsl:value-of select="NgayNhap"/></td>
                <td class="num"><xsl:value-of select="format-number(TongTien, '#,##0')"/> đ</td>
                <td><xsl:value-of select="GhiChu"/></td>
              </tr>
            </xsl:for-each>
          </table>
          <div class="footer">Nhóm thực hiện: Phạm Hữu Nguyên (23115053122327) - Huỳnh Công Vũ (2415053122151)</div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
