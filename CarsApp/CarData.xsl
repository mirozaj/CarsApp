<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
				xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" encoding="utf-8" indent="yes" />

  <xsl:template match="/">
	<ValidationResult>
	  <Errors>
		<xsl:choose>
		  <xsl:when test="count(/*) != 1 or name(/*) != 'CarData'">
			<Error>Kořenový element musí být CarData.</Error>
		  </xsl:when>
		  <xsl:otherwise>
			<xsl:if test="not(/CarData/Car)">
			  <Error>Dokument musí obsahovat alespoň jeden element Car.</Error>
			</xsl:if>
			<xsl:for-each select="/CarData/*[not(self::Car)]">
			  <Error>Nepovolený element <xsl:value-of select="name()" /> v CarData.</Error>
			</xsl:for-each>
			<xsl:for-each select="/CarData/Car">
			  <xsl:variable name="carIndex" select="position()" />
			  <xsl:variable name="month" select="number(substring(@SaleDate, 6, 2))" />
			  <xsl:variable name="day" select="number(substring(@SaleDate, 9, 2))" />
			  <xsl:if test="not(normalize-space(@Name))">
				<Error>Záznam Car č. <xsl:value-of select="$carIndex" /> nemá vyplněný atribut Name.</Error>
			  </xsl:if>
			  <xsl:if test="string-length(@SaleDate) != 10
				or substring(@SaleDate, 5, 1) != '-'
				or substring(@SaleDate, 8, 1) != '-'
				or translate(@SaleDate, '0123456789-', '') != ''
				or $month &lt; 1 or $month &gt; 12
				or $day &lt; 1 or $day &gt; 31">
				<Error>Záznam Car č. <xsl:value-of select="$carIndex" /> musí mít datum ve formátu YYYY-MM-DD.</Error>
			  </xsl:if>
			  <xsl:if test="not(@Price) or number(@Price) != number(@Price) or number(@Price) &lt; 0">
				<Error>Záznam Car č. <xsl:value-of select="$carIndex" /> musí mít nezáporný číselný atribut Price.</Error>
			  </xsl:if>
			  <xsl:if test="not(@Vat) or number(@Vat) != number(@Vat) or number(@Vat) &lt; 0 or number(@Vat) &gt; 100">
				<Error>Záznam Car č. <xsl:value-of select="$carIndex" /> musí mít číselný atribut Vat v rozsahu 0 až 100.</Error>
			  </xsl:if>
			</xsl:for-each>
		  </xsl:otherwise>
		</xsl:choose>
	  </Errors>
	</ValidationResult>
  </xsl:template>
</xsl:stylesheet>