PRAGMA foreign_keys = ON;
BEGIN TRANSACTION;
INSERT OR IGNORE INTO tb_kamar (id_kamar, no_kamar, tipe_kamar, harga_per_bulan, fasilitas, status_kamar) VALUES
(1, 'A01', 'Standar', 850000,  'Kasur, Lemari, Kipas', 'Terisi'),
(2, 'A02', 'Standar', 850000,  'Kasur, Lemari, Kipas', 'Terisi'),
(3, 'A03', 'Standar', 850000,  'Kasur, Lemari',        'Kosong'),
(4, 'B01', 'VIP',     1250000, 'AC, KM Dalam, WiFi',   'Terisi'),
(5, 'B02', 'VIP',     1250000, 'AC, KM Dalam, WiFi',   'Kosong');
INSERT OR IGNORE INTO tb_penghuni (id_penghuni, id_kamar, nama_penghuni, no_hp, nik, tgl_masuk, tgl_keluar, status_penghuni) VALUES
(1, 1,    'Raka Pratama',   '081234567001', '3404010101010001', '2026-07-01', NULL,         'Aktif'),
(2, 2,    'Nadia Putri',    '081234567002', '3404010101010002', '2026-08-10', NULL,         'Aktif'),
(3, 4,    'Dimas Saputra',  '081234567003', '3404010101010003', '2026-09-05', NULL,         'Aktif'),
(4, NULL, 'Salsa Maharani', '081234567004', '3404010101010004', '2026-06-01', '2026-08-31', 'Keluar');
INSERT OR IGNORE INTO tb_tagihan (id_tagihan, id_penghuni, bulan_tagihan, jumlah_tagihan, status_tagihan) VALUES
(1, 1, '2026-07', 850000,  'Lunas'),
(2, 4, '2026-08', 850000,  'Lunas'),
(3, 2, '2026-09', 850000,  'Lunas'),
(4, 3, '2026-10', 1250000, 'Lunas'),
(5, 1, '2026-11', 850000,  'Lunas'),
(6, 1, '2026-12', 850000,  'Lunas'),
(7, 2, '2026-12', 850000,  'Sebagian'),
(8, 3, '2026-12', 1250000, 'Belum Lunas');
INSERT OR IGNORE INTO tb_pembayaran (id_pembayaran, id_penghuni, id_tagihan, tgl_bayar, bulan_dibayar, nominal_bayar, status_pembayaran) VALUES
(1, 1, 1, '2026-07-05', '2026-07', 850000,  'Lunas'),
(2, 4, 2, '2026-08-05', '2026-08', 850000,  'Lunas'),
(3, 2, 3, '2026-09-07', '2026-09', 850000,  'Lunas'),
(4, 3, 4, '2026-10-06', '2026-10', 1250000, 'Lunas'),
(5, 1, 5, '2026-11-05', '2026-11', 850000,  'Lunas'),
(6, 1, 6, '2026-12-04', '2026-12', 850000,  'Lunas'),
(7, 2, 7, '2026-12-10', '2026-12', 400000,  'Sebagian');
COMMIT;
