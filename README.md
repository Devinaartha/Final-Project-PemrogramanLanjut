# 🏠 KosMate – Sistem Pengelolaan Kos

Aplikasi desktop untuk membantu pemilik atau pengelola kos dalam mengelola kamar, penghuni, tagihan, pembayaran, dan keuangan kos secara lebih mudah dan terorganisir.

## 📌 Deskripsi Project

**KosMate** merupakan aplikasi sistem pengelolaan kos berbasis desktop yang dikembangkan menggunakan bahasa pemrograman C# dengan teknologi Windows Forms.

Aplikasi ini dirancang untuk mempermudah proses administrasi kos, mulai dari pengelolaan data kamar, pencatatan informasi penghuni, pengelolaan tagihan, pencatatan pembayaran, hingga pemantauan keuangan kos.

Dengan adanya KosMate, pengelolaan operasional kos diharapkan menjadi lebih praktis, efektif, dan terstruktur.

## ✨ Fitur Utama

### 1. Manajemen Kamar
- Menambahkan data kamar kos.
- Mengelola informasi kamar.
- Memantau data kamar yang tersedia.

### 2. Manajemen Penghuni
- Menambahkan data penghuni kos.
- Mencatat detail informasi penghuni.
- Mengelola data penghuni.

### 3. Manajemen Keuangan
- Mencatat pemasukan kos.
- Mencatat pengeluaran kos.
- Memantau kondisi keuangan kos.

### 4. Manajemen Tagihan
- Mencatat tagihan kos.
- Mengelola informasi tagihan penghuni.
- Memantau tagihan yang harus dibayarkan.

### 5. Manajemen Pembayaran
- Mencatat pembayaran kos.
- Menyimpan riwayat pembayaran.
- Memantau status pembayaran penghuni.

## 🛠️ Teknologi yang Digunakan

- **Bahasa Pemrograman:** C#
- **Framework:** Windows Forms
- **IDE / Code Editor:** Visual Studio dan Visual Studio Code
- **Package Manager:** NuGet
- **Version Control:** Git & GitHub
- **Database:** Sesuaikan dengan database yang digunakan.

## 📂 Struktur Folder Project

```text
Final-Project-PemrogramanLanjut/
│
├── Database/
│   └── File database
│
├── KosMate_v2/
│   ├── Properties/
│   ├── Program.cs
│   ├── Login.cs
│   ├── Dashboard.cs
│   ├── KosMate_v2.csproj
│   └── KosMate_v2.sln
│
├── packages/
│
├── README.md
└── .gitignore
```

*Catatan: Struktur di atas merupakan gambaran umum dan dapat berubah sesuai perkembangan project.*

## 📥 Installation & Setup

Ikuti langkah-langkah berikut untuk mengunduh dan menjalankan project KosMate di laptop masing-masing.

### 1. Persiapan Aplikasi

Pastikan aplikasi berikut sudah tersedia di laptop:

- Git
- Visual Studio (disarankan untuk menjalankan dan mengedit desain Windows Forms).
- .NET SDK atau .NET Framework Developer Pack sesuai target project.
- Database yang digunakan oleh aplikasi.

### 2. Clone Repository

Buka terminal atau Command Prompt, kemudian jalankan perintah:

```bash
git clone https://github.com/Devinaartha/Final-Project-PemrogramanLanjut.git
```

### 3. Masuk ke Folder Repository

Setelah proses clone selesai, masuk ke folder repository:

```bash
cd Final-Project-PemrogramanLanjut
```

### 4. Buka Project

Buka folder `KosMate_v2`, kemudian buka file solution:

`KosMate_v2.sln`

File tersebut dapat dibuka menggunakan Visual Studio.

### 5. Restore Dependencies

Pastikan seluruh package atau dependencies yang dibutuhkan sudah tersedia.

Lakukan restore package NuGet melalui Visual Studio.

Jika project mendukung .NET CLI, restore juga dapat dilakukan menggunakan:

```bash
dotnet restore KosMate_v2/KosMate_v2.csproj
```

### 6. Konfigurasi Database

Sebelum menjalankan aplikasi:

1. Pastikan folder `Database` sudah tersedia.
2. Siapkan database sesuai kebutuhan aplikasi.
3. Pastikan struktur tabel sudah sesuai.
4. Sesuaikan connection string pada file konfigurasi aplikasi jika diperlukan.
5. Pastikan aplikasi dapat terhubung ke database.

### 7. Menjalankan Aplikasi

Setelah seluruh persiapan selesai:

1. Buka `KosMate_v2.sln` menggunakan Visual Studio.
2. Tunggu proses restore package selesai.
3. Pastikan konfigurasi database sudah benar.
4. Pilih project KosMate sebagai Startup Project jika diperlukan.
5. Tekan tombol **Start** atau `F5`.

Jika berhasil, aplikasi KosMate akan terbuka dan siap digunakan.

## 🔄 Panduan Kolaborasi GitHub

Setiap anggota kelompok dapat berkontribusi dalam pengembangan aplikasi melalui GitHub.

### 1. Mengambil Perubahan Terbaru

Sebelum mulai mengerjakan project, jalankan:

```bash
git pull origin main
```

### 2. Menambahkan Perubahan

Setelah selesai mengerjakan fitur atau memperbaiki kode:

```bash
git add .
```

### 3. Menyimpan Perubahan

```bash
git commit -m "Deskripsi perubahan"
```

Contoh:

```bash
git commit -m "Menambahkan fitur manajemen kamar"
```

### 4. Mengirim Perubahan ke GitHub

```bash
git push origin main
```

**Catatan:** Untuk menghindari konflik kode, setiap anggota disarankan mengerjakan bagian atau branch masing-masing dan menggabungkan perubahan melalui Pull Request.

## 👥 Anggota Kelompok

| No. | Nama Anggota | NIM |
| 1 | Mochammad Fredy Alfa Zakian | 25.11.6463 |
| 2 | Diah Ayu Kusuma Wijaya | 25.11.6471 |
| 3 | Nurilita Aivinaura | 25.11.6472 |
| 4 | Devina Artha Felisha | 25.11.6480 |

## 🎯 Tujuan Pengembangan

Project KosMate dikembangkan sebagai penerapan pemrograman berorientasi objek (OOP), pengelolaan database, dan pengembangan aplikasi desktop menggunakan C# Windows Forms.

Aplikasi ini diharapkan dapat membantu proses administrasi dan pengelolaan operasional kos secara lebih praktis, efektif, dan terorganisir.

## 📄 License

Project ini dikembangkan untuk keperluan akademik sebagai bagian dari tugas akhir mata kuliah Pemrograman Lanjut.