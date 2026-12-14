<?xml version="1.0" encoding="UTF-8"?>
<!-- XSLT-преобразование экзаменационной ведомости в HTML (ЛР 8, часть 2).
     Диденко А. Д., группа 241-363 -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:output method="html" encoding="UTF-8" indent="yes"/>

  <xsl:template match="/">
    <html>
      <head>
        <meta charset="UTF-8"/>
        <title>Экзаменационная ведомость</title>
        <style>
          body { font-family: Arial, sans-serif; margin: 30px; }
          table { border-collapse: collapse; min-width: 380px; }
          th, td { border: 1px solid #888; padding: 6px 12px; text-align: left; }
          th { background-color: #a5abfa; }
          .excellent { background-color: #d8f5d0; }
          .bad { background-color: #f8d6d6; }
        </style>
      </head>
      <body>
        <xsl:apply-templates select="gradeReport"/>
      </body>
    </html>
  </xsl:template>

  <!-- Заголовок ведомости -->
  <xsl:template match="gradeReport">
    <h2>Экзаменационная ведомость № <xsl:value-of select="@id"/></h2>
    <p>
      <b>Дата: </b><xsl:value-of select="date"/><br/>
      <b>Дисциплина: </b><xsl:value-of select="subject"/><br/>
      <b>Экзаменатор: </b><xsl:value-of select="examiner"/>
    </p>

    <!-- Таблица оценок: номер, студент, оценка -->
    <table>
      <tr>
        <th>Номер</th>
        <th>Студент</th>
        <th>Оценка</th>
      </tr>
      <xsl:for-each select="gradeList/gradeRecord">
        <tr>
          <!-- подсветка: 5 — зелёным, 2 — красным -->
          <xsl:if test="grade = 5">
            <xsl:attribute name="class">excellent</xsl:attribute>
          </xsl:if>
          <xsl:if test="grade &lt; 3">
            <xsl:attribute name="class">bad</xsl:attribute>
          </xsl:if>
          <td><xsl:value-of select="@id"/></td>
          <td><xsl:value-of select="student"/></td>
          <td><xsl:value-of select="grade"/></td>
        </tr>
      </xsl:for-each>
    </table>

    <p>
      Всего студентов: <xsl:value-of select="count(gradeList/gradeRecord)"/>.
      Средний балл: <xsl:value-of select="format-number(sum(gradeList/gradeRecord/grade) div count(gradeList/gradeRecord), '0.00')"/>
    </p>
  </xsl:template>

</xsl:stylesheet>
