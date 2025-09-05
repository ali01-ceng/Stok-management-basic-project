using System;
using System.Data.SqlClient;

class Program
{
static void Main(string[] args)
{
string connectionString = "Server=DESKTOP-RV9KI3J;Database=StokTakip;Integrated Security=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
connection.Open();
Console.WriteLine("Veritabanına bağlanıldı!");
while (true)
{
Console.WriteLine("Yapmak istediğiniz işlemi seçin:");
Console.WriteLine("1 - Ürün Ekle");
Console.WriteLine("2 - Ürün Sil");
Console.WriteLine("3 - Ürün Güncelle");
Console.WriteLine("4 - Ürün Listele");
Console.WriteLine("5 - Çıkış");
Console.Write("Seçiminizi yapın (1/2/3/4/5): ");

string choice = Console.ReadLine();

switch (choice)
{
case "1":
UrunEkle(connection);
break;
case "2":
UrunSil(connection);
break;
case "3":
UrunGuncelle(connection);
break;
case "4":
UrunleriListele(connection);
break;
case "5":
Console.WriteLine("Programdan çıkılıyor...");
return;
default:
Console.WriteLine("Lütfen geçerli bir işlem seçiniz.");
break;
}
}
}
}

static void UrunEkle(SqlConnection connection)
{
Console.Write("Ürün ID'sini girin: ");
if (!int.TryParse(Console.ReadLine(), out int UrunID))
{
Console.WriteLine("Geçersiz ürün ID.");
return;
}

Console.Write("Ürün adını girin: ");
string UrunAd = Console.ReadLine();
Console.Write("Miktarı girin: ");
if (!int.TryParse(Console.ReadLine(), out int Miktar))
{
Console.WriteLine("Geçersiz miktar.");
return;
}

Console.Write("Fiyatı girin: ");
if (!double.TryParse(Console.ReadLine(), out double Fiyat))
{
Console.WriteLine("Geçersiz fiyat.");
return;
}

Console.Write("Kategoriyi girin : ");
string Kategori = Console.ReadLine();

string insertQuery = "INSERT INTO Urunler (UrunID, UrunAd, UrunMiktar, UrunFiyat, Kategori) VALUES (@UrunID, @UrunAd, @UrunMiktar, @UrunFiyat, @Kategori)";
using (SqlCommand command = new SqlCommand(insertQuery, connection))
{
command.Parameters.AddWithValue("@UrunID", UrunID);
command.Parameters.AddWithValue("@UrunAd", UrunAd);
command.Parameters.AddWithValue("@UrunMiktar", Miktar);
command.Parameters.AddWithValue("@UrunFiyat", Fiyat);
command.Parameters.AddWithValue("@Kategori", Kategori);

int rowsAffected = command.ExecuteNonQuery();
Console.WriteLine($"{rowsAffected} satır eklendi.");
}
}

static void UrunSil(SqlConnection connection)
{
Console.Write("Silmek istediğiniz ürünün ID'sini girin: ");
if (!int.TryParse(Console.ReadLine(), out int UrunID))
{
Console.WriteLine("Geçersiz ID.");
return;
}

string deleteQuery = "DELETE FROM Urunler WHERE UrunID = @UrunID";
using (SqlCommand command = new SqlCommand(deleteQuery, connection))
{
command.Parameters.AddWithValue("@UrunID", UrunID);

int rowsAffected = command.ExecuteNonQuery();
Console.WriteLine($"{rowsAffected} satır silindi.");
}
}

static void UrunGuncelle(SqlConnection connection)
{
Console.Write("Güncellemek istediğiniz ürünün ID'sini girin: ");
if (!int.TryParse(Console.ReadLine(), out int UrunID))
{
Console.WriteLine("Geçersiz ID.");
return;
}

Console.Write("Yeni ürün adını girin: ");
string newUrunAd = Console.ReadLine();

Console.Write("Yeni miktarı girin: ");
if (!int.TryParse(Console.ReadLine(), out int newMiktar))
{
Console.WriteLine("Geçersiz miktar.");
return;
}

Console.Write("Yeni fiyatı girin: ");
if (!double.TryParse(Console.ReadLine(), out double newFiyat))
{
Console.WriteLine("Geçersiz fiyat.");
return;
}

Console.Write("Yeni kategoriyi girin : ");
string newKategori = Console.ReadLine();

string updateQuery = "UPDATE Urunler SET UrunAd = @UrunAd, UrunMiktar = @UrunMiktar, UrunFiyat = @UrunFiyat, Kategori = @Kategori WHERE UrunID = @UrunID";
using (SqlCommand command = new SqlCommand(updateQuery, connection))
{
command.Parameters.AddWithValue("@UrunID", UrunID);
command.Parameters.AddWithValue("@UrunAd", newUrunAd);
command.Parameters.AddWithValue("@UrunMiktar", newMiktar);
command.Parameters.AddWithValue("@UrunFiyat", newFiyat);
command.Parameters.AddWithValue("@Kategori", newKategori);

int rowsAffected = command.ExecuteNonQuery();
Console.WriteLine($"{rowsAffected} satır güncellendi.");
}
}

static void UrunleriListele(SqlConnection connection)
{
string selectQuery = "SELECT * FROM Urunler";
using (SqlCommand command = new SqlCommand(selectQuery, connection))
{
using (SqlDataReader reader = command.ExecuteReader())
{
while (reader.Read())
{
int UrunID = reader.GetInt32(0);
string UrunAd = reader.GetString(1);
int Miktar = reader.GetInt32(2);
double Fiyat = reader.GetDouble(3);
string Kategori = reader.GetString(4);

Console.WriteLine($"ID: {UrunID}, Ad: {UrunAd}, Miktar: {Miktar}, Fiyat: {Fiyat}, Kategori: {Kategori}");
}
}
}
}
}