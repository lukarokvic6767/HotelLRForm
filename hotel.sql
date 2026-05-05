USE master
GO
IF DB_ID('lukar') IS NOT NULL
BEGIN
    ALTER DATABASE lukar SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE lukar;
END
GO

CREATE DATABASE lukar
GO

USE lukar
GO

CREATE TABLE korisnik (
    korisnik_id INT PRIMARY KEY IDENTITY(1,1),
    korisnik_ime NVARCHAR(50) NOT NULL,
    korisnik_pass NVARCHAR(50) NOT NULL,
    uloga NVARCHAR(20) NOT NULL
)
GO

CREATE TABLE soba (
    soba_id INT PRIMARY KEY IDENTITY(1,1),
    soba_klasa INT NOT NULL,
    soba_prima INT NOT NULL,
    broj_gostiju INT NOT NULL DEFAULT 0
)
GO

CREATE TABLE gost (
    gost_id INT PRIMARY KEY IDENTITY(1,1),
    soba_id INT NOT NULL,
    datum_od DATETIME NOT NULL,
    datum_do DATETIME NOT NULL
)
GO

CREATE TABLE dugovanje (
    dugovanje_id INT PRIMARY KEY IDENTITY(1,1),
    gost_id INT NOT NULL,
    soba_id INT NOT NULL,
    ukupno INT NOT NULL,
    otplaceno INT NOT NULL DEFAULT 0,
    status NVARCHAR(20) NOT NULL DEFAULT N'NIJE PLAĆENO'
)
GO

ALTER TABLE gost
ADD CONSTRAINT FK_Gost_Soba
FOREIGN KEY (soba_id) REFERENCES soba(soba_id)
GO

ALTER TABLE dugovanje
ADD CONSTRAINT FK_Dug_Gost
FOREIGN KEY (gost_id) REFERENCES gost(gost_id)
GO

ALTER TABLE dugovanje
ADD CONSTRAINT FK_Dug_Soba
FOREIGN KEY (soba_id) REFERENCES soba(soba_id)
GO


CREATE PROCEDURE provera_korisnika
@ime NVARCHAR(50),
@pass NVARCHAR(50)
AS
BEGIN
    SELECT uloga
    FROM korisnik
    WHERE korisnik_ime = @ime
      AND korisnik_pass = @pass
END
GO

CREATE PROCEDURE unos_korisnika
@ime NVARCHAR(50),
@pass NVARCHAR(50),
@uloga NVARCHAR(20)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM korisnik WHERE korisnik_ime = @ime)
        RETURN 1

    INSERT INTO korisnik(korisnik_ime, korisnik_pass, uloga)
    VALUES (@ime, @pass, @uloga)

    RETURN 0
END
GO

CREATE PROCEDURE prikaz_korisnika
AS
BEGIN
    SELECT korisnik_id, korisnik_ime, korisnik_pass, uloga
    FROM korisnik
    ORDER BY korisnik_id
END
GO

CREATE PROCEDURE brisanje_korisnika
@id INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM korisnik WHERE korisnik_id = @id)
        RETURN 1

    DELETE FROM korisnik
    WHERE korisnik_id = @id

    RETURN 0
END
GO

CREATE PROCEDURE izmena_lozinke_korisnika
@id INT,
@nov_pass NVARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM korisnik WHERE korisnik_id = @id)
        RETURN 1

    UPDATE korisnik
    SET korisnik_pass = @nov_pass
    WHERE korisnik_id = @id

    RETURN 0
END
GO

CREATE PROCEDURE izmena_korisnika
@id INT,
@novo_ime NVARCHAR(50),
@nov_pass NVARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM korisnik WHERE korisnik_id = @id)
        RETURN 1

    IF EXISTS (
        SELECT 1
        FROM korisnik
        WHERE korisnik_ime = @novo_ime
          AND korisnik_id <> @id
    )
        RETURN 2

    UPDATE korisnik
    SET korisnik_ime = @novo_ime,
        korisnik_pass = @nov_pass
    WHERE korisnik_id = @id

    RETURN 0
END
GO


CREATE PROCEDURE unos_sobe
@soba_klasa INT,
@soba_prima INT
AS
BEGIN
    IF @soba_prima <= 0
        RETURN 1

    INSERT INTO soba(soba_klasa, soba_prima)
    VALUES (@soba_klasa, @soba_prima)

    RETURN 0
END
GO

CREATE PROCEDURE prikaz_soba
AS
BEGIN
    SELECT
        s.soba_id,
        s.soba_klasa,
        s.soba_prima,
        COUNT(g.gost_id) AS ukupno_rezervacija
    FROM soba s
    LEFT JOIN gost g ON s.soba_id = g.soba_id
    GROUP BY s.soba_id, s.soba_klasa, s.soba_prima
    ORDER BY s.soba_id
END
GO

CREATE PROCEDURE brisanje_sobe
@soba_id INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM soba WHERE soba_id = @soba_id)
        RETURN 2

    IF EXISTS (SELECT 1 FROM gost WHERE soba_id = @soba_id)
        RETURN 1

    DELETE FROM soba
    WHERE soba_id = @soba_id

    RETURN 0
END
GO

CREATE PROCEDURE izmena_sobe
@soba_id INT,
@soba_klasa INT,
@soba_prima INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM soba WHERE soba_id = @soba_id)
        RETURN 1

    IF @soba_prima <= 0
        RETURN 2

    UPDATE soba
    SET soba_klasa = @soba_klasa,
        soba_prima = @soba_prima
    WHERE soba_id = @soba_id

    RETURN 0
END
GO

CREATE PROCEDURE slobodne_sobe
@datum_od DATETIME,
@datum_do DATETIME
AS
BEGIN
    SELECT
        s.soba_id,
        s.soba_klasa,
        s.soba_prima,
        COUNT(g.gost_id) AS zauzeto,
        (s.soba_prima - COUNT(g.gost_id)) AS slobodno
    FROM soba s
    LEFT JOIN gost g
        ON s.soba_id = g.soba_id
       AND (@datum_od < g.datum_do AND @datum_do > g.datum_od)
    GROUP BY s.soba_id, s.soba_klasa, s.soba_prima
    HAVING (s.soba_prima - COUNT(g.gost_id)) > 0
    ORDER BY s.soba_id
END
GO


CREATE PROCEDURE unos_gosta
@soba_id INT,
@datum_od DATETIME,
@datum_do DATETIME
AS
BEGIN
    DECLARE @kapacitet INT
    DECLARE @trenutno INT

    IF @datum_od >= @datum_do
        RETURN 4

    SELECT @kapacitet = soba_prima
    FROM soba
    WHERE soba_id = @soba_id

    IF @kapacitet IS NULL
        RETURN 1

    SELECT @trenutno = COUNT(*)
    FROM gost
    WHERE soba_id = @soba_id
      AND (@datum_od < datum_do AND @datum_do > datum_od)

    IF @trenutno >= @kapacitet
        RETURN 2

    INSERT INTO gost(soba_id, datum_od, datum_do)
    VALUES (@soba_id, @datum_od, @datum_do)

    RETURN 0
END
GO

CREATE PROCEDURE prikaz_gost
AS
BEGIN
    SELECT
        g.gost_id,
        g.soba_id,
        s.soba_klasa,
        g.datum_od,
        g.datum_do,
        DATEDIFF(DAY, g.datum_od, g.datum_do) AS broj_dana
    FROM gost g
    INNER JOIN soba s ON g.soba_id = s.soba_id
    ORDER BY g.gost_id
END
GO

CREATE PROCEDURE brisanje_gosta
@gost_id INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM gost WHERE gost_id = @gost_id)
        RETURN 1

    DELETE FROM dugovanje
    WHERE gost_id = @gost_id

    DELETE FROM gost
    WHERE gost_id = @gost_id

    RETURN 0
END
GO

CREATE PROCEDURE izmena_gosta
@gost_id INT,
@soba_id INT,
@datum_od DATETIME,
@datum_do DATETIME
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM gost WHERE gost_id = @gost_id)
        RETURN 1

    IF @datum_od >= @datum_do
        RETURN 4

    DECLARE @kapacitet INT
    DECLARE @trenutno INT

    SELECT @kapacitet = soba_prima
    FROM soba
    WHERE soba_id = @soba_id

    IF @kapacitet IS NULL
        RETURN 3

    SELECT @trenutno = COUNT(*)
    FROM gost
    WHERE soba_id = @soba_id
      AND gost_id <> @gost_id
      AND (@datum_od < datum_do AND @datum_do > datum_od)

    IF @trenutno >= @kapacitet
        RETURN 2

    UPDATE gost
    SET soba_id = @soba_id,
        datum_od = @datum_od,
        datum_do = @datum_do
    WHERE gost_id = @gost_id

    UPDATE dugovanje
    SET soba_id = @soba_id
    WHERE gost_id = @gost_id

    RETURN 0
END
GO


CREATE PROCEDURE unos_dugovanja
@gost_id INT,
@otplaceno INT
AS
BEGIN
    DECLARE @soba_id INT
    DECLARE @od DATETIME
    DECLARE @do DATETIME
    DECLARE @klasa INT
    DECLARE @dana INT
    DECLARE @cena INT
    DECLARE @ukupno INT
    DECLARE @trenutno INT

    IF @otplaceno < 0
        RETURN 4

    SELECT
        @soba_id = soba_id,
        @od = datum_od,
        @do = datum_do
    FROM gost
    WHERE gost_id = @gost_id

    IF @soba_id IS NULL
        RETURN 3

    SELECT @klasa = soba_klasa
    FROM soba
    WHERE soba_id = @soba_id

    SET @dana = DATEDIFF(DAY, @od, @do)
    IF @dana <= 0 SET @dana = 1

    SET @cena =
        CASE @klasa
            WHEN 1 THEN 1000
            WHEN 2 THEN 2000
            WHEN 3 THEN 3000
            ELSE 1000
        END

    SET @ukupno = @dana * @cena

    SELECT @trenutno = otplaceno
    FROM dugovanje
    WHERE gost_id = @gost_id

    IF @trenutno IS NULL SET @trenutno = 0

    IF (@trenutno + @otplaceno) > @ukupno
        RETURN 2

    IF EXISTS (SELECT 1 FROM dugovanje WHERE gost_id = @gost_id)
    BEGIN
        UPDATE dugovanje
        SET otplaceno = otplaceno + @otplaceno
        WHERE gost_id = @gost_id
    END
    ELSE
    BEGIN
        INSERT INTO dugovanje(gost_id, soba_id, ukupno, otplaceno)
        VALUES (@gost_id, @soba_id, @ukupno, @otplaceno)
    END

    UPDATE dugovanje
    SET status =
        CASE
            WHEN otplaceno >= ukupno THEN N'PLAĆENO'
            ELSE N'NIJE PLAĆENO'
        END
    WHERE gost_id = @gost_id

    RETURN 0
END
GO

CREATE PROCEDURE prikaz_dugovanje
AS
BEGIN
    SELECT
        dugovanje_id,
        gost_id,
        soba_id,
        ukupno,
        otplaceno,
        (ukupno - otplaceno) AS preostalo,
        status
    FROM dugovanje
    ORDER BY dugovanje_id
END
GO

CREATE PROCEDURE brisanje_dugovanja
@dugovanje_id INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dugovanje WHERE dugovanje_id = @dugovanje_id)
        RETURN 1

    DELETE FROM dugovanje
    WHERE dugovanje_id = @dugovanje_id

    RETURN 0
END
GO

CREATE PROCEDURE izmena_dugovanja
@dugovanje_id INT,
@gost_id INT,
@soba_id INT,
@ukupno INT,
@otplaceno INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dugovanje WHERE dugovanje_id = @dugovanje_id)
        RETURN 1

    IF NOT EXISTS (SELECT 1 FROM gost WHERE gost_id = @gost_id)
        RETURN 2

    IF NOT EXISTS (SELECT 1 FROM soba WHERE soba_id = @soba_id)
        RETURN 3

    IF @ukupno < 0 OR @otplaceno < 0 OR @otplaceno > @ukupno
        RETURN 4

    UPDATE dugovanje
    SET gost_id = @gost_id,
        soba_id = @soba_id,
        ukupno = @ukupno,
        otplaceno = @otplaceno,
        status =
            CASE
                WHEN @otplaceno >= @ukupno THEN N'PLAĆENO'
                ELSE N'NIJE PLAĆENO'
            END
    WHERE dugovanje_id = @dugovanje_id

    RETURN 0
END
GO

INSERT INTO korisnik(korisnik_ime, korisnik_pass, uloga)
VALUES
(N'admin', N'admin123', N'admin'),
(N'marko', N'1234', N'user'),
(N'ana', N'pass1', N'user')
GO

INSERT INTO soba(soba_klasa, soba_prima)
VALUES
(1, 2),
(2, 3),
(3, 4),
(2, 2),
(3, 5)
GO


EXEC unos_gosta 3, '2026-05-01', '2026-05-05'
GO
EXEC unos_gosta 3, '2026-05-01', '2026-05-05'
GO
EXEC unos_gosta 3, '2026-05-01', '2026-05-05'
GO
EXEC unos_gosta 3, '2026-05-01', '2026-05-05'
GO
EXEC unos_gosta 3, '2026-05-06', '2026-05-10'
GO
EXEC unos_gosta 3, '2026-05-06', '2026-05-10'
GO

EXEC unos_gosta 1, '2026-06-01', '2026-06-04'
GO
EXEC unos_gosta 2, '2026-06-10', '2026-06-15'
GO
EXEC unos_gosta 4, '2026-07-01', '2026-07-03'
GO

EXEC unos_dugovanja 1, 2000
GO
EXEC unos_dugovanja 2, 1000
GO
EXEC unos_dugovanja 5, 3000
GO
EXEC unos_dugovanja 7, 1000
GO


SELECT * FROM korisnik
GO

EXEC prikaz_soba
GO

EXEC prikaz_gost
GO

EXEC prikaz_dugovanje
GO

EXEC slobodne_sobe '2026-05-01', '2026-05-05'
GO

EXEC slobodne_sobe '2026-05-06', '2026-05-10'
GO
