CREATE OR ALTER PROC [dbo].[CAT_CON_CatProveedores_SP](
	@prmRazonSocial varchar(200)='',
	@prmRFC varchar(20)='',	
	@prmRegimenFiscal varchar(150)='',
	@prmTipoPersona int=0,
	@prmNombreComercial varchar(200)=''
)

AS
-- EXEC CAT_CON_CatProveedores_SP  '','','',0,''

SELECT
prov.nProveedor,prov.cDescripcionComercial
, col.cNombreAsentamiento as DescripcionColonia
,mun.cNombreMunicipio
, prov.cDescripcionFiscal,  prov.cDescripcionFiscal as RazonSocial, prov.cRFC
, CC.nCatalogo as nTipoPersona, cc.cDescripcion as TipoPersona,prov.bActivo
into #Proveedores
FROM CAT_Proveedores prov (NOLOCK)
LEFT JOIN CAT_Colonias col (NOLOCK) ON prov.cColonia=col.cColonia and prov.cCodigoPostal=col.cCodigoPostal
LEFT JOIN CAT_CodigosPostales cp (NOLOCK) ON prov.cCodigoPostal=cp.cCodigoPostal
LEFT JOIN CAT_Municipios mun (NOLOCK) ON mun.cEstado=cp.cEstado and mun.cMunicipio=cp.cMunicipio
JOIN CAT_Catalogos CC (NOLOCK) ON CC.cNombre='Cat_TipoPersona'
	AND CC.nCatalogo=prov.nTipoPersona
WHERE 1=1

SELECT *
FROM #Proveedores
WHERE 1=1
	AND ISNULL(cDescripcionComercial,'') LIKE CASE
                            WHEN @prmNombreComercial = '' THEN '%'
                            ELSE '%' + @prmNombreComercial + '%'
                          END
	AND ISNULL(cRFC,'') LIKE CASE
                            WHEN @prmRFC = '' THEN '%'
                            ELSE '%' + @prmRFC + '%'
                          END
	AND ISNULL(cDescripcionFiscal,'') LIKE CASE
                            WHEN @prmRegimenFiscal = '' THEN '%'
                            ELSE '%' + @prmRegimenFiscal + '%'
                          END
	AND (
        @prmTipoPersona = 0
        OR nTipoPersona = @prmTipoPersona
    )
