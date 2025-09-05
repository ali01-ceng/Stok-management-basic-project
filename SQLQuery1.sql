use StokTakip
CREATE TABLE Urunler(
    UrunID INT NOT NULL PRIMARY KEY,
    UrunAd NVARCHAR(30) NOT NULL,
    UrunMiktar INT NOT NULL,
    UrunFiyat FLOAT NOT NULL,
    Kategori CHAR (20) NOT NULL,
);


