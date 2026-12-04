CREATE OR ALTER PROCEDURE CAT_CON_GeneraClaveArticulo
AS
BEGIN
	-- CAT_CON_GeneraClaveArticulo
    SET NOCOUNT ON;

    DECLARE @max BIGINT = (
        SELECT ISNULL(MAX(CASE WHEN ISNUMERIC(LTRIM(RTRIM(cClave))) = 1
            THEN CAST(LTRIM(RTRIM(cClave)) AS BIGINT) ELSE 0 END), 0) + 1
        FROM CAT_Articulos (NOLOCK)
    )

    ;WITH Secuencia AS (
        SELECT 1 AS num
        UNION ALL
        SELECT num + 1 FROM Secuencia WHERE num < @max + 10000
    )
    SELECT TOP 1 CAST(num AS VARCHAR(20)) AS cClaveNueva
    FROM Secuencia
    WHERE CAST(num AS VARCHAR(20)) NOT IN (
        SELECT LTRIM(RTRIM(cClave)) FROM CAT_Articulos (NOLOCK)
    )
    ORDER BY num
    OPTION (MAXRECURSION 0)
END