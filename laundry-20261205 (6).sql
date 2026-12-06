-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 05, 2026 at 10:47 AM
-- Server version: 10.4.32-MariaDB-log
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `laundry`
--

-- --------------------------------------------------------

--
-- Table structure for table `customers`
--

CREATE TABLE `customers` (
  `id_cust` int(10) UNSIGNED NOT NULL,
  `nama` varchar(100) NOT NULL,
  `hp` varchar(20) NOT NULL,
  `alamat` text DEFAULT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `customers`
--

INSERT INTO `customers` (`id_cust`, `nama`, `hp`, `alamat`, `is_active`, `created_at`) VALUES
(1, 'Rina Kusuma', '085712340001', 'Jl. Ampel No. 12, Surabaya', 1, '2026-11-23 09:07:02'),
(2, 'Siti Rahma', '085712340002', 'Jl. Rungkut Madya No. 45, Surabaya', 1, '2026-11-24 11:22:53'),
(3, 'Budi Santoso', '085712340003', 'Jl. Mulyosari No. 88, Surabaya', 1, '2026-11-24 11:22:53'),
(4, 'Dewi Lestari', '085712340004', 'Jl. Ketintang Baru No. 14, Surabaya', 1, '2026-11-24 11:22:53'),
(5, 'Andi Pratama', '085648112202', 'Jl. Darmo Permai III No. 8, Surabaya', 1, '2026-10-03 01:30:00'),
(6, 'Nadia Permata', '085850223344', 'Jl. Gubeng Kertajaya V No. 27, Surabaya', 1, '2026-10-12 02:05:00'),
(7, 'Hendra Wijaya', '081231998877', 'Jl. Manyar Kertoarjo No. 31, Surabaya', 1, '2026-10-19 06:45:00'),
(8, 'Rido Maulana', '086465123750', 'Rungkut Asri Timur 14, No.83,Rungkut', 1, '2026-11-26 01:23:15'),
(9, 'Ayu Wulandari', '085731009901', 'Jl. Rungkut Kidul Industri No. 21, Surabaya', 1, '2026-11-01 01:10:00'),
(10, 'Dimas Saputra', '081234998802', 'Jl. Medokan Ayu Utara V No. 11, Surabaya', 1, '2026-11-02 02:20:00'),
(11, 'Fitri Handayani', '085851223303', 'Jl. Gunung Anyar Tambak No. 40, Surabaya', 1, '2026-11-03 03:15:00'),
(12, 'Galih Prakoso', '081330445504', 'Jl. Kutisari Indah Utara No. 7, Surabaya', 1, '2026-11-04 07:05:00'),
(13, 'Intan Permatasari', '085645667705', 'Jl. Tenggilis Mejoyo Blok G-12, Surabaya', 1, '2026-11-05 09:30:00'),
(14, 'Joko Susilo', '081216778806', 'Jl. Kendangsari Lebar No. 55, Surabaya', 1, '2026-11-07 01:45:00'),
(15, 'Kartika Sari', '085748889907', 'Jl. Penjaringan Sari YKP No. 19, Surabaya', 1, '2026-11-09 04:20:00'),
(16, 'Lukman Hakim', '081357990008', 'Jl. Wonorejo Permai Selatan No. 3, Surabaya', 1, '2026-11-11 06:10:00'),
(17, 'Maya Anggraini', '085812341109', 'Jl. Semolowaru Elok Blok D-9, Surabaya', 1, '2026-11-14 02:50:00'),
(18, 'Nugroho Adi', '081232102210', 'Jl. Nginden Intan Timur No. 28, Surabaya', 1, '2026-11-17 08:40:00'),
(19, 'Putri Melati', '085730213311', 'Jl. Klampis Jaya No. 64, Surabaya', 1, '2026-11-20 03:25:00'),
(20, 'Rizky Ramadhan', '081331324412', 'Jl. Keputih Tegal Timur No. 16, Surabaya', 1, '2026-11-23 10:00:00'),
(21, 'Cyril Iqbal', '081279032037', 'Jl. Rungkut Asri Barat No. 12, Surabaya', 1, '2026-12-03 02:00:00');

-- --------------------------------------------------------

--
-- Table structure for table `expense`
--

CREATE TABLE `expense` (
  `id_expense` int(10) UNSIGNED NOT NULL,
  `expense_date` date NOT NULL COMMENT 'tanggal beli stok',
  `total` decimal(14,2) NOT NULL DEFAULT 0.00 COMMENT 'jumlah subtotal semua detail',
  `catatan` varchar(255) DEFAULT NULL COMMENT 'mis. nama supplier / toko',
  `id_user` int(10) UNSIGNED NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `expense`
--

INSERT INTO `expense` (`id_expense`, `expense_date`, `total`, `catatan`, `id_user`, `created_at`) VALUES
(1, '2026-11-18', 360000.00, 'Toko Kimia Jaya', 1, '2026-11-23 09:07:02'),
(2, '2026-11-19', 240000.00, 'Toko Sabun Sejahtera', 1, '2026-11-24 11:22:53'),
(3, '2026-11-21', 185000.00, 'CV Plastik Jaya', 1, '2026-11-24 11:22:53'),
(4, '2026-11-23', 310000.00, 'Toko Kimia Jaya', 1, '2026-11-24 11:22:53'),
(5, '2026-10-02', 495000.00, 'Toko Kimia Jaya', 1, '2026-10-02 02:30:00'),
(6, '2026-10-16', 325000.00, 'CV Berkah Kemasan & Kimia', 1, '2026-10-16 03:00:00'),
(7, '2026-11-28', 10000.00, 'Warung Madura', 1, '2026-11-28 05:40:01'),
(8, '2026-11-28', 10000.00, 'Warung Madura', 1, '2026-11-28 06:25:25'),
(9, '2026-11-28', 10000.00, 'Warung Madura', 1, '2026-11-28 06:25:28'),
(10, '2026-11-28', 10000.00, 'Warung Madura', 1, '2026-11-28 06:25:32'),
(11, '2026-11-28', 60000.00, NULL, 1, '2026-11-28 06:33:04'),
(12, '2026-11-28', 60000.00, 'Indomart', 1, '2026-11-28 06:33:33'),
(13, '2026-11-28', 15000.00, 'indomart', 1, '2026-11-28 06:34:13'),
(14, '2026-11-28', 15000.00, 'alfamart', 1, '2026-11-28 07:29:00'),
(15, '2026-11-28', 15000.00, 'alfamidi', 1, '2026-11-28 07:29:31');

-- --------------------------------------------------------

--
-- Table structure for table `expense_detail`
--

CREATE TABLE `expense_detail` (
  `id_expense_detail` int(10) UNSIGNED NOT NULL,
  `id_expense` int(10) UNSIGNED NOT NULL,
  `id_stok` int(10) UNSIGNED NOT NULL,
  `qty` decimal(12,3) NOT NULL,
  `harga_satuan` decimal(12,2) NOT NULL,
  `subtotal` decimal(14,2) NOT NULL COMMENT 'qty * harga_satuan'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `expense_detail`
--

INSERT INTO `expense_detail` (`id_expense_detail`, `id_expense`, `id_stok`, `qty`, `harga_satuan`, `subtotal`) VALUES
(1, 1, 1, 20.000, 18000.00, 360000.00),
(2, 5, 1, 15.000, 18000.00, 270000.00),
(3, 5, 2, 15.000, 15000.00, 225000.00),
(4, 6, 3, 300.000, 500.00, 150000.00),
(5, 6, 4, 5.000, 20000.00, 100000.00),
(6, 6, 5, 3.000, 25000.00, 75000.00),
(7, 7, 3, 20.000, 500.00, 10000.00),
(8, 8, 3, 20.000, 500.00, 10000.00),
(9, 9, 3, 20.000, 500.00, 10000.00),
(10, 10, 3, 20.000, 500.00, 10000.00),
(11, 11, 4, 3.000, 20000.00, 60000.00),
(12, 12, 2, 4.000, 15000.00, 60000.00),
(13, 13, 2, 1.000, 15000.00, 15000.00),
(14, 14, 2, 1.000, 15000.00, 15000.00),
(15, 15, 2, 1.000, 15000.00, 15000.00),
(16, 2, 1, 10.000, 18000.00, 180000.00),
(17, 2, 2, 4.000, 15000.00, 60000.00),
(18, 3, 3, 170.000, 500.00, 85000.00),
(19, 3, 4, 3.000, 20000.00, 60000.00),
(20, 3, 5, 1.600, 25000.00, 40000.00),
(21, 4, 1, 10.000, 18000.00, 180000.00),
(22, 4, 2, 4.000, 15000.00, 60000.00),
(23, 4, 4, 2.000, 20000.00, 40000.00),
(24, 4, 5, 1.200, 25000.00, 30000.00);

-- --------------------------------------------------------

--
-- Table structure for table `layanan`
--

CREATE TABLE `layanan` (
  `id_layanan` int(10) UNSIGNED NOT NULL,
  `nama_layanan` varchar(100) NOT NULL,
  `unit` varchar(10) NOT NULL COMMENT 'satuan: kg, pcs, m2, dll',
  `harga` decimal(12,2) NOT NULL,
  `is_express` tinyint(1) NOT NULL DEFAULT 0 COMMENT '1 = layanan ini bisa express',
  `harga_express` decimal(12,2) DEFAULT NULL COMMENT 'NULL = sama dengan harga reguler',
  `estimasi_hari` tinyint(3) UNSIGNED NOT NULL DEFAULT 2,
  `estimasi_express_hari` tinyint(3) UNSIGNED DEFAULT NULL COMMENT 'estimasi selesai express (hari); 0 = hari ini; NULL = belum diisi',
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `layanan`
--

INSERT INTO `layanan` (`id_layanan`, `nama_layanan`, `unit`, `harga`, `is_express`, `harga_express`, `estimasi_hari`, `estimasi_express_hari`, `is_active`) VALUES
(1, 'Cuci selimut', 'kg', 2000.00, 1, 3000.00, 3, 2, 1),
(2, 'Cuci + Setrika', 'kg', 8000.00, 1, 12000.00, 2, 1, 1),
(3, 'Cuci Kering', 'kg', 6000.00, 1, 9000.00, 1, NULL, 1),
(4, 'Bedcover Besar', 'pcs', 35000.00, 1, 45000.00, 3, 2, 1),
(5, 'Cuci basah', 'kg', 5000.00, 1, 8000.00, 3, 1, 1);

-- --------------------------------------------------------

--
-- Table structure for table `layanan_stok`
--

CREATE TABLE `layanan_stok` (
  `id_layanan_stok` int(10) UNSIGNED NOT NULL,
  `id_layanan` int(10) UNSIGNED NOT NULL,
  `id_stok` int(10) UNSIGNED NOT NULL,
  `qty_per_unit` decimal(10,4) NOT NULL COMMENT 'pemakaian bahan per 1 unit layanan'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `layanan_stok`
--

INSERT INTO `layanan_stok` (`id_layanan_stok`, `id_layanan`, `id_stok`, `qty_per_unit`) VALUES
(1, 1, 1, 0.0500),
(2, 1, 2, 0.0300),
(3, 1, 3, 1.0000),
(4, 2, 1, 0.0500),
(5, 2, 2, 0.0400),
(6, 2, 3, 1.0000),
(7, 3, 1, 0.0400),
(8, 3, 3, 1.0000),
(9, 4, 1, 0.1500),
(10, 4, 4, 0.1000),
(11, 4, 5, 0.0500),
(14, 5, 1, 0.0200),
(15, 5, 2, 0.0100),
(16, 5, 3, 1.0000);

-- --------------------------------------------------------

--
-- Table structure for table `pembayaran`
--

CREATE TABLE `pembayaran` (
  `id_pembayaran` int(10) UNSIGNED NOT NULL,
  `id_transaksi` int(10) UNSIGNED NOT NULL,
  `tanggal_bayar` datetime NOT NULL DEFAULT current_timestamp(),
  `jumlah` decimal(14,2) NOT NULL COMMENT 'uang yang diterima',
  `metode` enum('tunai','transfer','qris') NOT NULL DEFAULT 'tunai',
  `status_pembayaran` enum('belum_lunas','cicilan','lunas') NOT NULL DEFAULT 'belum_lunas',
  `id_user` int(10) UNSIGNED NOT NULL COMMENT 'kasir yang menerima'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `pembayaran`
--

INSERT INTO `pembayaran` (`id_pembayaran`, `id_transaksi`, `tanggal_bayar`, `jumlah`, `metode`, `status_pembayaran`, `id_user`) VALUES
(1, 1, '2026-11-20 09:20:00', 35000.00, 'tunai', 'lunas', 1),
(2, 7, '2026-10-06 17:00:00', 42000.00, 'tunai', 'lunas', 2),
(3, 8, '2026-10-09 10:25:00', 55000.00, 'qris', 'lunas', 2),
(4, 9, '2026-10-15 14:15:00', 35000.00, 'transfer', 'cicilan', 2),
(5, 12, '2026-11-02 15:30:00', 30000.00, 'tunai', 'lunas', 2),
(6, 13, '2026-11-02 09:47:00', 60000.00, 'qris', 'lunas', 2),
(7, 14, '2026-11-04 10:15:00', 48000.00, 'tunai', 'lunas', 2),
(8, 15, '2026-11-03 18:07:00', 32000.00, 'transfer', 'lunas', 2),
(9, 16, '2026-11-04 21:36:00', 9000.00, 'qris', 'lunas', 4),
(10, 17, '2026-11-05 06:05:00', 40000.00, 'tunai', 'lunas', 2),
(11, 18, '2026-11-02 16:23:00', 80000.00, 'tunai', 'lunas', 2),
(12, 19, '2026-11-02 18:44:00', 4000.00, 'tunai', 'lunas', 2),
(13, 20, '2026-11-04 16:15:00', 24000.00, 'qris', 'lunas', 2),
(14, 21, '2026-11-04 21:16:00', 60000.00, 'qris', 'lunas', 2),
(15, 22, '2026-11-05 01:25:00', 18000.00, 'transfer', 'lunas', 2),
(16, 23, '2026-11-06 23:29:00', 20000.00, 'tunai', 'lunas', 2),
(17, 24, '2026-11-07 02:38:00', 80000.00, 'qris', 'lunas', 4),
(18, 25, '2026-11-07 04:31:00', 12000.00, 'transfer', 'lunas', 2),
(19, 26, '2026-11-08 03:49:00', 10000.00, 'tunai', 'lunas', 2),
(20, 27, '2026-11-04 17:03:00', 12000.00, 'transfer', 'lunas', 2),
(21, 28, '2026-11-06 10:10:00', 24000.00, 'qris', 'lunas', 4),
(22, 29, '2026-11-05 09:47:00', 90000.00, 'tunai', 'lunas', 2),
(23, 30, '2026-11-05 11:11:00', 27000.00, 'qris', 'lunas', 2),
(24, 31, '2026-11-06 19:22:00', 12000.00, 'transfer', 'lunas', 2),
(25, 33, '2026-11-08 05:12:00', 55000.00, 'tunai', 'lunas', 2),
(26, 34, '2026-11-06 16:47:00', 40000.00, 'qris', 'lunas', 2),
(27, 35, '2026-11-08 02:31:00', 24000.00, 'tunai', 'lunas', 4),
(28, 37, '2026-11-07 09:39:00', 35000.00, 'qris', 'lunas', 2),
(29, 38, '2026-11-07 11:37:00', 24000.00, 'qris', 'lunas', 2),
(30, 39, '2026-11-09 16:08:00', 40000.00, 'tunai', 'lunas', 2),
(31, 40, '2026-11-09 17:56:00', 45000.00, 'qris', 'lunas', 4),
(32, 41, '2026-11-10 07:06:00', 56000.00, 'tunai', 'lunas', 2),
(33, 42, '2026-11-08 09:02:00', 8000.00, 'qris', 'lunas', 2),
(34, 44, '2026-11-08 18:11:00', 48000.00, 'transfer', 'lunas', 2),
(35, 45, '2026-11-11 04:15:00', 32000.00, 'transfer', 'lunas', 4),
(36, 47, '2026-11-10 08:06:00', 24000.00, 'tunai', 'lunas', 2),
(37, 48, '2026-11-13 13:46:00', 25000.00, 'tunai', 'lunas', 4),
(38, 49, '2026-11-09 17:32:00', 24000.00, 'tunai', 'cicilan', 2),
(39, 50, '2026-11-12 02:20:00', 32000.00, 'tunai', 'lunas', 2),
(40, 51, '2026-11-10 09:23:00', 6000.00, 'qris', 'cicilan', 4),
(41, 52, '2026-11-10 10:47:00', 32000.00, 'qris', 'lunas', 2),
(42, 53, '2026-11-10 20:52:00', 18000.00, 'qris', 'lunas', 2),
(43, 54, '2026-11-12 23:57:00', 32000.00, 'qris', 'lunas', 4),
(44, 55, '2026-11-11 13:53:00', 32000.00, 'qris', 'lunas', 2),
(45, 56, '2026-11-15 14:39:00', 10000.00, 'tunai', 'lunas', 4),
(46, 57, '2026-11-12 18:38:00', 48000.00, 'tunai', 'lunas', 4),
(47, 58, '2026-11-15 04:57:00', 70000.00, 'tunai', 'lunas', 4),
(48, 59, '2026-11-14 07:34:00', 24000.00, 'qris', 'lunas', 2),
(49, 60, '2026-11-15 08:54:00', 16000.00, 'tunai', 'lunas', 4),
(50, 61, '2026-11-15 15:51:00', 32000.00, 'tunai', 'lunas', 4),
(51, 62, '2026-11-12 18:02:00', 6000.00, 'qris', 'cicilan', 4),
(52, 63, '2026-11-16 02:47:00', 6000.00, 'qris', 'lunas', 2),
(53, 64, '2026-11-16 12:38:00', 30000.00, 'qris', 'lunas', 4),
(54, 65, '2026-11-17 03:29:00', 25000.00, 'transfer', 'lunas', 4),
(55, 66, '2026-11-17 05:16:00', 10000.00, 'tunai', 'lunas', 4),
(56, 67, '2026-11-15 20:23:00', 135000.00, 'qris', 'lunas', 4),
(57, 68, '2026-11-14 14:57:00', 64000.00, 'tunai', 'lunas', 2),
(58, 69, '2026-11-14 15:34:00', 35000.00, 'tunai', 'lunas', 4),
(59, 70, '2026-11-14 16:54:00', 18000.00, 'qris', 'lunas', 2),
(60, 71, '2026-11-16 04:37:00', 36000.00, 'qris', 'lunas', 4),
(61, 72, '2026-11-15 13:27:00', 40000.00, 'tunai', 'lunas', 2),
(62, 73, '2026-11-17 20:27:00', 48000.00, 'tunai', 'lunas', 2),
(63, 74, '2026-11-18 15:29:00', 40000.00, 'qris', 'lunas', 2),
(64, 75, '2026-11-16 20:35:00', 48000.00, 'qris', 'lunas', 2),
(65, 76, '2026-11-19 10:09:00', 40000.00, 'tunai', 'lunas', 4),
(66, 77, '2026-11-19 08:05:00', 40000.00, 'tunai', 'lunas', 2),
(67, 78, '2026-11-18 01:03:00', 36000.00, 'qris', 'lunas', 4),
(68, 79, '2026-11-16 20:41:00', 24000.00, 'tunai', 'lunas', 2),
(69, 80, '2026-11-19 23:04:00', 40000.00, 'qris', 'lunas', 4),
(70, 81, '2026-11-19 09:52:00', 12000.00, 'tunai', 'lunas', 2),
(71, 82, '2026-11-17 16:19:00', 15000.00, 'transfer', 'lunas', 4),
(72, 85, '2026-11-20 11:42:00', 72000.00, 'tunai', 'lunas', 2),
(73, 86, '2026-11-18 14:26:00', 24000.00, 'tunai', 'lunas', 2),
(74, 87, '2026-11-21 00:22:00', 40000.00, 'tunai', 'lunas', 4),
(75, 89, '2026-11-20 09:41:00', 27000.00, 'tunai', 'lunas', 4),
(76, 90, '2026-11-20 21:31:00', 60000.00, 'tunai', 'lunas', 4),
(77, 91, '2026-11-20 14:00:00', 20000.00, 'qris', 'lunas', 4),
(78, 93, '2026-11-20 16:29:00', 64000.00, 'tunai', 'lunas', 2),
(79, 94, '2026-11-20 16:53:00', 24000.00, 'qris', 'lunas', 2),
(80, 95, '2026-11-23 19:40:00', 45000.00, 'qris', 'lunas', 2),
(81, 96, '2026-11-23 23:54:00', 51000.00, 'tunai', 'lunas', 2),
(82, 97, '2026-11-22 17:24:00', 84000.00, 'tunai', 'lunas', 4),
(83, 98, '2026-11-21 18:59:00', 35000.00, 'tunai', 'lunas', 4),
(84, 99, '2026-11-25 10:12:00', 24000.00, 'transfer', 'lunas', 2),
(85, 100, '2026-11-26 08:29:00', 70000.00, 'qris', 'lunas', 2),
(86, 101, '2026-11-22 14:49:00', 40000.00, 'tunai', 'lunas', 2),
(87, 102, '2026-11-22 14:59:00', 8000.00, 'transfer', 'lunas', 2),
(88, 104, '2026-11-26 19:48:00', 20000.00, 'qris', 'lunas', 4),
(89, 105, '2026-11-25 02:55:00', 48000.00, 'transfer', 'lunas', 4),
(90, 106, '2026-11-25 03:46:00', 24000.00, 'tunai', 'lunas', 2),
(91, 107, '2026-11-24 09:20:00', 15000.00, 'tunai', 'cicilan', 4),
(92, 109, '2026-11-24 16:13:00', 48000.00, 'qris', 'lunas', 2),
(93, 110, '2026-11-27 11:25:00', 80000.00, 'tunai', 'lunas', 2),
(94, 112, '2026-11-25 12:17:00', 18000.00, 'tunai', 'lunas', 4),
(95, 113, '2026-11-28 15:05:00', 24000.00, 'tunai', 'lunas', 4),
(96, 114, '2026-11-27 06:13:00', 30000.00, 'tunai', 'lunas', 2),
(97, 115, '2026-11-26 14:32:00', 55000.00, 'tunai', 'lunas', 2),
(98, 116, '2026-11-26 15:50:00', 30000.00, 'qris', 'lunas', 4),
(99, 117, '2026-11-29 02:54:00', 32000.00, 'tunai', 'lunas', 4),
(100, 118, '2026-11-26 18:11:00', 79000.00, 'tunai', 'lunas', 2),
(101, 119, '2026-11-27 08:42:00', 64000.00, 'tunai', 'lunas', 4),
(102, 120, '2026-11-28 22:35:00', 30000.00, 'qris', 'lunas', 4),
(103, 121, '2026-11-27 13:47:00', 70000.00, 'tunai', 'lunas', 2),
(104, 122, '2026-11-30 10:35:00', 56000.00, 'qris', 'lunas', 2),
(105, 124, '2026-11-30 20:24:00', 40000.00, 'tunai', 'lunas', 4),
(106, 125, '2026-12-01 04:29:00', 24000.00, 'tunai', 'lunas', 2),
(107, 127, '2026-11-30 07:24:00', 36000.00, 'transfer', 'lunas', 2),
(108, 128, '2026-12-01 12:11:00', 40000.00, 'qris', 'lunas', 4),
(109, 132, '2026-11-30 18:57:00', 15000.00, 'tunai', 'cicilan', 2),
(110, 133, '2026-12-02 12:52:00', 48000.00, 'tunai', 'lunas', 2),
(111, 134, '2026-12-03 10:20:00', 20000.00, 'qris', 'cicilan', 4);

-- --------------------------------------------------------

--
-- Table structure for table `stok`
--

CREATE TABLE `stok` (
  `id_stok` int(10) UNSIGNED NOT NULL,
  `nama_barang` varchar(100) NOT NULL,
  `satuan` varchar(15) NOT NULL COMMENT 'liter, kg, pcs, dll',
  `qty` decimal(12,3) NOT NULL DEFAULT 0.000 COMMENT 'saldo saat ini',
  `min_stok` decimal(12,3) NOT NULL DEFAULT 0.000 COMMENT 'batas peringatan stok menipis',
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `stok`
--

INSERT INTO `stok` (`id_stok`, `nama_barang`, `satuan`, `qty`, `min_stok`, `is_active`) VALUES
(1, 'Deterjen Cair', 'liter', 29.240, 5.000, 1),
(2, 'Pewangi Sakura', 'liter', 16.260, 5.000, 1),
(3, 'Plastik Kemasan', 'pcs', 40.000, 100.000, 1),
(4, 'Softener Cair', 'liter', 11.200, 5.000, 1),
(5, 'Penghilang Noda', 'liter', 4.900, 1.500, 1);

-- --------------------------------------------------------

--
-- Table structure for table `stok_log`
--

CREATE TABLE `stok_log` (
  `id_log` int(10) UNSIGNED NOT NULL,
  `id_stok` int(10) UNSIGNED NOT NULL,
  `tipe` enum('masuk','keluar','koreksi','batal') NOT NULL,
  `qty` decimal(12,3) NOT NULL COMMENT 'positif = tambah, negatif = kurang',
  `id_transaksi` int(10) UNSIGNED DEFAULT NULL COMMENT 'terisi jika tipe keluar / batal',
  `id_expense_detail` int(10) UNSIGNED DEFAULT NULL COMMENT 'terisi jika tipe masuk',
  `id_user` int(10) UNSIGNED NOT NULL,
  `tanggal` datetime NOT NULL DEFAULT current_timestamp(),
  `keterangan` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `stok_log`
--

INSERT INTO `stok_log` (`id_log`, `id_stok`, `tipe`, `qty`, `id_transaksi`, `id_expense_detail`, `id_user`, `tanggal`, `keterangan`) VALUES
(1, 1, 'koreksi', 0.000, NULL, NULL, 1, '2026-10-01 00:00:00', 'Saldo awal stok (0)'),
(2, 2, 'koreksi', 0.000, NULL, NULL, 1, '2026-10-01 00:00:00', 'Saldo awal stok (0)'),
(3, 3, 'koreksi', 0.000, NULL, NULL, 1, '2026-10-01 00:00:00', 'Saldo awal stok (0)'),
(4, 4, 'koreksi', 0.000, NULL, NULL, 1, '2026-10-01 00:00:00', 'Saldo awal stok (0)'),
(5, 5, 'koreksi', 0.000, NULL, NULL, 1, '2026-10-01 00:00:00', 'Saldo awal stok (0)'),
(6, 1, 'masuk', 15.000, NULL, 2, 1, '2026-10-02 09:35:00', 'Pembelian deterjen cair Oktober awal'),
(7, 2, 'masuk', 15.000, NULL, 3, 1, '2026-10-02 09:35:00', 'Pembelian pewangi sakura Oktober awal'),
(8, 3, 'masuk', 300.000, NULL, 4, 1, '2026-10-16 10:05:00', 'Pembelian plastik kemasan'),
(9, 4, 'masuk', 5.000, NULL, 5, 1, '2026-10-16 10:05:00', 'Pembelian softener cair'),
(10, 5, 'masuk', 3.000, NULL, 6, 1, '2026-10-16 10:05:00', 'Pembelian penghilang noda'),
(11, 1, 'masuk', 20.000, NULL, 1, 1, '2026-11-18 11:00:00', 'Pembelian deterjen'),
(12, 1, 'masuk', 10.000, NULL, 16, 1, '2026-11-19 11:22:53', 'Pembelian (Toko Sabun Sejahtera)'),
(13, 2, 'masuk', 4.000, NULL, 17, 1, '2026-11-19 11:22:53', 'Pembelian (Toko Sabun Sejahtera)'),
(14, 3, 'masuk', 170.000, NULL, 18, 1, '2026-11-21 11:22:53', 'Pembelian (CV Plastik Jaya)'),
(15, 4, 'masuk', 3.000, NULL, 19, 1, '2026-11-21 11:22:53', 'Pembelian (CV Plastik Jaya)'),
(16, 5, 'masuk', 1.600, NULL, 20, 1, '2026-11-21 11:22:53', 'Pembelian (CV Plastik Jaya)'),
(17, 1, 'masuk', 10.000, NULL, 21, 1, '2026-11-23 11:22:53', 'Pembelian (Toko Kimia Jaya)'),
(18, 2, 'masuk', 4.000, NULL, 22, 1, '2026-11-23 11:22:53', 'Pembelian (Toko Kimia Jaya)'),
(19, 4, 'masuk', 2.000, NULL, 23, 1, '2026-11-23 11:22:53', 'Pembelian (Toko Kimia Jaya)'),
(20, 5, 'masuk', 1.200, NULL, 24, 1, '2026-11-23 11:22:53', 'Pembelian (Toko Kimia Jaya)'),
(21, 3, 'masuk', 20.000, NULL, 7, 1, '2026-11-28 12:40:01', 'Pembelian (Warung Madura)'),
(22, 3, 'masuk', 20.000, NULL, 8, 1, '2026-11-28 13:25:25', 'Pembelian (Warung Madura)'),
(23, 3, 'masuk', 20.000, NULL, 9, 1, '2026-11-28 13:25:28', 'Pembelian (Warung Madura)'),
(24, 3, 'masuk', 20.000, NULL, 10, 1, '2026-11-28 13:25:32', 'Pembelian (Warung Madura)'),
(25, 4, 'masuk', 3.000, NULL, 11, 1, '2026-11-28 13:33:04', 'Pembelian Softener Cair'),
(26, 2, 'masuk', 4.000, NULL, 12, 1, '2026-11-28 13:33:33', 'Pembelian (Indomart)'),
(27, 2, 'masuk', 1.000, NULL, 13, 1, '2026-11-28 13:34:13', 'Pembelian (indomart)'),
(28, 2, 'masuk', 1.000, NULL, 14, 1, '2026-11-28 14:29:00', 'Pembelian (alfamart)'),
(29, 2, 'masuk', 1.000, NULL, 15, 1, '2026-11-28 14:29:31', 'Pembelian (alfamidi)'),
(30, 1, 'keluar', -0.300, 7, NULL, 2, '2026-10-04 09:15:00', 'Pemakaian nota INV-20261004-001'),
(31, 2, 'keluar', -0.180, 7, NULL, 2, '2026-10-04 09:15:00', 'Pemakaian nota INV-20261004-001'),
(32, 3, 'keluar', -6.000, 7, NULL, 2, '2026-10-06 11:30:00', 'Plastik kemasan nota INV-20261004-001'),
(33, 1, 'keluar', -0.250, 8, NULL, 2, '2026-10-09 10:30:00', 'Pemakaian nota INV-20261009-001'),
(34, 2, 'keluar', -0.200, 8, NULL, 2, '2026-10-09 10:30:00', 'Pemakaian nota INV-20261009-001'),
(35, 3, 'keluar', -5.000, 8, NULL, 2, '2026-10-10 16:00:00', 'Plastik kemasan nota INV-20261009-001'),
(36, 1, 'keluar', -0.300, 9, NULL, 2, '2026-10-15 14:20:00', 'Pemakaian nota INV-20261015-001'),
(37, 4, 'keluar', -0.200, 9, NULL, 2, '2026-10-15 14:20:00', 'Pemakaian nota INV-20261015-001'),
(38, 5, 'keluar', -0.100, 9, NULL, 2, '2026-10-15 14:20:00', 'Pemakaian nota INV-20261015-001'),
(39, 1, 'keluar', -0.160, 10, NULL, 2, '2026-10-22 11:15:00', 'Pemakaian nota INV-20261022-001'),
(40, 3, 'keluar', -4.000, 10, NULL, 2, '2026-10-22 11:15:00', 'Pemakaian nota INV-20261022-001'),
(41, 1, 'keluar', -0.250, 13, NULL, 4, '2026-11-01 08:57:00', 'Pemakaian nota INV-20261101-002'),
(42, 2, 'keluar', -0.200, 13, NULL, 4, '2026-11-01 08:57:00', 'Pemakaian nota INV-20261101-002'),
(43, 3, 'keluar', -5.000, 13, NULL, 4, '2026-11-01 08:57:00', 'Pemakaian nota INV-20261101-002'),
(44, 1, 'keluar', -0.200, 12, NULL, 2, '2026-11-01 09:40:00', 'Pemakaian deterjen nota INV-20261101-001'),
(45, 1, 'keluar', -0.300, 14, NULL, 4, '2026-11-01 12:25:00', 'Pemakaian nota INV-20261101-003'),
(46, 2, 'keluar', -0.240, 14, NULL, 4, '2026-11-01 12:25:00', 'Pemakaian nota INV-20261101-003'),
(47, 3, 'keluar', -6.000, 14, NULL, 4, '2026-11-01 12:25:00', 'Pemakaian nota INV-20261101-003'),
(48, 1, 'keluar', -0.200, 15, NULL, 4, '2026-11-01 18:17:00', 'Pemakaian nota INV-20261101-004'),
(49, 2, 'keluar', -0.160, 15, NULL, 4, '2026-11-01 18:17:00', 'Pemakaian nota INV-20261101-004'),
(50, 3, 'keluar', -4.000, 15, NULL, 4, '2026-11-01 18:17:00', 'Pemakaian nota INV-20261101-004'),
(51, 3, 'keluar', -5.000, 12, NULL, 2, '2026-11-02 11:00:00', 'Plastik kemasan nota INV-20261101-001'),
(52, 1, 'keluar', -0.150, 16, NULL, 4, '2026-11-02 13:46:00', 'Pemakaian nota INV-20261102-001'),
(53, 2, 'keluar', -0.090, 16, NULL, 4, '2026-11-02 13:46:00', 'Pemakaian nota INV-20261102-001'),
(54, 3, 'keluar', -3.000, 16, NULL, 4, '2026-11-02 13:46:00', 'Pemakaian nota INV-20261102-001'),
(55, 1, 'keluar', -0.250, 17, NULL, 2, '2026-11-02 14:15:00', 'Pemakaian nota INV-20261102-002'),
(56, 2, 'keluar', -0.200, 17, NULL, 2, '2026-11-02 14:15:00', 'Pemakaian nota INV-20261102-002'),
(57, 3, 'keluar', -5.000, 17, NULL, 2, '2026-11-02 14:15:00', 'Pemakaian nota INV-20261102-002'),
(58, 1, 'keluar', -0.500, 18, NULL, 2, '2026-11-02 16:28:00', 'Pemakaian nota INV-20261102-003'),
(59, 2, 'keluar', -0.400, 18, NULL, 2, '2026-11-02 16:28:00', 'Pemakaian nota INV-20261102-003'),
(60, 3, 'keluar', -10.000, 18, NULL, 2, '2026-11-02 16:28:00', 'Pemakaian nota INV-20261102-003'),
(61, 1, 'keluar', -0.100, 19, NULL, 2, '2026-11-02 18:49:00', 'Pemakaian nota INV-20261102-004'),
(62, 2, 'keluar', -0.060, 19, NULL, 2, '2026-11-02 18:49:00', 'Pemakaian nota INV-20261102-004'),
(63, 3, 'keluar', -2.000, 19, NULL, 2, '2026-11-02 18:49:00', 'Pemakaian nota INV-20261102-004'),
(64, 1, 'keluar', -0.160, 20, NULL, 4, '2026-11-03 10:25:00', 'Pemakaian nota INV-20261103-001'),
(65, 3, 'keluar', -4.000, 20, NULL, 4, '2026-11-03 10:25:00', 'Pemakaian nota INV-20261103-001'),
(66, 1, 'keluar', -0.250, 21, NULL, 4, '2026-11-03 10:26:00', 'Pemakaian nota INV-20261103-002'),
(67, 2, 'keluar', -0.200, 21, NULL, 4, '2026-11-03 10:26:00', 'Pemakaian nota INV-20261103-002'),
(68, 3, 'keluar', -5.000, 21, NULL, 4, '2026-11-03 10:26:00', 'Pemakaian nota INV-20261103-002'),
(69, 1, 'keluar', -0.120, 22, NULL, 2, '2026-11-03 15:35:00', 'Pemakaian nota INV-20261103-003'),
(70, 3, 'keluar', -3.000, 22, NULL, 2, '2026-11-03 15:35:00', 'Pemakaian nota INV-20261103-003'),
(71, 1, 'keluar', -0.080, 23, NULL, 4, '2026-11-03 18:39:00', 'Pemakaian nota INV-20261103-004'),
(72, 2, 'keluar', -0.040, 23, NULL, 4, '2026-11-03 18:39:00', 'Pemakaian nota INV-20261103-004'),
(73, 3, 'keluar', -4.000, 23, NULL, 4, '2026-11-03 18:39:00', 'Pemakaian nota INV-20261103-004'),
(74, 1, 'keluar', -0.500, 24, NULL, 2, '2026-11-04 08:48:00', 'Pemakaian nota INV-20261104-001'),
(75, 2, 'keluar', -0.400, 24, NULL, 2, '2026-11-04 08:48:00', 'Pemakaian nota INV-20261104-001'),
(76, 3, 'keluar', -10.000, 24, NULL, 2, '2026-11-04 08:48:00', 'Pemakaian nota INV-20261104-001'),
(77, 1, 'keluar', -0.200, 25, NULL, 4, '2026-11-04 13:41:00', 'Pemakaian nota INV-20261104-002'),
(78, 2, 'keluar', -0.120, 25, NULL, 4, '2026-11-04 13:41:00', 'Pemakaian nota INV-20261104-002'),
(79, 3, 'keluar', -4.000, 25, NULL, 4, '2026-11-04 13:41:00', 'Pemakaian nota INV-20261104-002'),
(80, 1, 'keluar', -0.250, 26, NULL, 2, '2026-11-04 16:59:00', 'Pemakaian nota INV-20261104-003'),
(81, 2, 'keluar', -0.150, 26, NULL, 2, '2026-11-04 16:59:00', 'Pemakaian nota INV-20261104-003'),
(82, 3, 'keluar', -5.000, 26, NULL, 2, '2026-11-04 16:59:00', 'Pemakaian nota INV-20261104-003'),
(83, 1, 'keluar', -0.080, 27, NULL, 2, '2026-11-04 17:08:00', 'Pemakaian nota INV-20261104-004'),
(84, 3, 'keluar', -2.000, 27, NULL, 2, '2026-11-04 17:08:00', 'Pemakaian nota INV-20261104-004'),
(85, 1, 'keluar', -0.160, 28, NULL, 2, '2026-11-04 20:20:00', 'Pemakaian nota INV-20261104-005'),
(86, 3, 'keluar', -4.000, 28, NULL, 2, '2026-11-04 20:20:00', 'Pemakaian nota INV-20261104-005'),
(87, 1, 'keluar', -0.300, 29, NULL, 2, '2026-11-05 09:52:00', 'Pemakaian nota INV-20261105-001'),
(88, 4, 'keluar', -0.200, 29, NULL, 2, '2026-11-05 09:52:00', 'Pemakaian nota INV-20261105-001'),
(89, 5, 'keluar', -0.100, 29, NULL, 2, '2026-11-05 09:52:00', 'Pemakaian nota INV-20261105-001'),
(90, 1, 'keluar', -0.120, 30, NULL, 2, '2026-11-05 11:16:00', 'Pemakaian nota INV-20261105-002'),
(91, 3, 'keluar', -3.000, 30, NULL, 2, '2026-11-05 11:16:00', 'Pemakaian nota INV-20261105-002'),
(92, 1, 'keluar', -0.080, 31, NULL, 4, '2026-11-05 14:32:00', 'Pemakaian nota INV-20261105-003'),
(93, 3, 'keluar', -2.000, 31, NULL, 4, '2026-11-05 14:32:00', 'Pemakaian nota INV-20261105-003'),
(94, 1, 'keluar', -0.200, 32, NULL, 4, '2026-11-05 14:36:00', 'Pemakaian nota INV-20261105-004'),
(95, 2, 'keluar', -0.160, 32, NULL, 4, '2026-11-05 14:36:00', 'Pemakaian nota INV-20261105-004'),
(96, 3, 'keluar', -4.000, 32, NULL, 4, '2026-11-05 14:36:00', 'Pemakaian nota INV-20261105-004'),
(97, 1, 'keluar', -0.250, 33, NULL, 2, '2026-11-06 10:22:00', 'Pemakaian nota INV-20261106-001'),
(98, 2, 'keluar', -0.200, 33, NULL, 2, '2026-11-06 10:22:00', 'Pemakaian nota INV-20261106-001'),
(99, 3, 'keluar', -5.000, 33, NULL, 2, '2026-11-06 10:22:00', 'Pemakaian nota INV-20261106-001'),
(100, 1, 'keluar', -0.250, 34, NULL, 2, '2026-11-06 16:52:00', 'Pemakaian nota INV-20261106-002'),
(101, 2, 'keluar', -0.200, 34, NULL, 2, '2026-11-06 16:52:00', 'Pemakaian nota INV-20261106-002'),
(102, 3, 'keluar', -5.000, 34, NULL, 2, '2026-11-06 16:52:00', 'Pemakaian nota INV-20261106-002'),
(103, 1, 'keluar', -0.160, 35, NULL, 4, '2026-11-06 19:41:00', 'Pemakaian nota INV-20261106-003'),
(104, 3, 'keluar', -4.000, 35, NULL, 4, '2026-11-06 19:41:00', 'Pemakaian nota INV-20261106-003'),
(105, 1, 'keluar', -0.200, 36, NULL, 4, '2026-11-06 20:00:00', 'Pemakaian nota INV-20261106-004'),
(106, 2, 'keluar', -0.160, 36, NULL, 4, '2026-11-06 20:00:00', 'Pemakaian nota INV-20261106-004'),
(107, 3, 'keluar', -4.000, 36, NULL, 4, '2026-11-06 20:00:00', 'Pemakaian nota INV-20261106-004'),
(108, 1, 'keluar', -0.150, 37, NULL, 2, '2026-11-07 09:44:00', 'Pemakaian nota INV-20261107-001'),
(109, 4, 'keluar', -0.100, 37, NULL, 2, '2026-11-07 09:44:00', 'Pemakaian nota INV-20261107-001'),
(110, 5, 'keluar', -0.050, 37, NULL, 2, '2026-11-07 09:44:00', 'Pemakaian nota INV-20261107-001'),
(111, 1, 'keluar', -0.150, 38, NULL, 2, '2026-11-07 11:42:00', 'Pemakaian nota INV-20261107-002'),
(112, 2, 'keluar', -0.120, 38, NULL, 2, '2026-11-07 11:42:00', 'Pemakaian nota INV-20261107-002'),
(113, 3, 'keluar', -3.000, 38, NULL, 2, '2026-11-07 11:42:00', 'Pemakaian nota INV-20261107-002'),
(114, 1, 'keluar', -0.250, 39, NULL, 4, '2026-11-07 12:18:00', 'Pemakaian nota INV-20261107-003'),
(115, 2, 'keluar', -0.200, 39, NULL, 4, '2026-11-07 12:18:00', 'Pemakaian nota INV-20261107-003'),
(116, 3, 'keluar', -5.000, 39, NULL, 4, '2026-11-07 12:18:00', 'Pemakaian nota INV-20261107-003'),
(117, 1, 'keluar', -0.150, 40, NULL, 2, '2026-11-07 14:06:00', 'Pemakaian nota INV-20261107-004'),
(118, 4, 'keluar', -0.100, 40, NULL, 2, '2026-11-07 14:06:00', 'Pemakaian nota INV-20261107-004'),
(119, 5, 'keluar', -0.050, 40, NULL, 2, '2026-11-07 14:06:00', 'Pemakaian nota INV-20261107-004'),
(120, 1, 'keluar', -0.350, 41, NULL, 2, '2026-11-07 17:16:00', 'Pemakaian nota INV-20261107-005'),
(121, 2, 'keluar', -0.280, 41, NULL, 2, '2026-11-07 17:16:00', 'Pemakaian nota INV-20261107-005'),
(122, 3, 'keluar', -7.000, 41, NULL, 2, '2026-11-07 17:16:00', 'Pemakaian nota INV-20261107-005'),
(123, 1, 'keluar', -0.200, 42, NULL, 2, '2026-11-08 09:07:00', 'Pemakaian nota INV-20261108-001'),
(124, 2, 'keluar', -0.120, 42, NULL, 2, '2026-11-08 09:07:00', 'Pemakaian nota INV-20261108-001'),
(125, 3, 'keluar', -4.000, 42, NULL, 2, '2026-11-08 09:07:00', 'Pemakaian nota INV-20261108-001'),
(126, 1, 'keluar', -0.200, 43, NULL, 4, '2026-11-08 13:23:00', 'Pemakaian nota INV-20261108-002'),
(127, 2, 'keluar', -0.160, 43, NULL, 4, '2026-11-08 13:23:00', 'Pemakaian nota INV-20261108-002'),
(128, 3, 'keluar', -4.000, 43, NULL, 4, '2026-11-08 13:23:00', 'Pemakaian nota INV-20261108-002'),
(129, 1, 'keluar', -0.300, 44, NULL, 2, '2026-11-08 18:16:00', 'Pemakaian nota INV-20261108-003'),
(130, 2, 'keluar', -0.240, 44, NULL, 2, '2026-11-08 18:16:00', 'Pemakaian nota INV-20261108-003'),
(131, 3, 'keluar', -6.000, 44, NULL, 2, '2026-11-08 18:16:00', 'Pemakaian nota INV-20261108-003'),
(132, 1, 'keluar', -0.200, 45, NULL, 2, '2026-11-08 18:25:00', 'Pemakaian nota INV-20261108-004'),
(133, 2, 'keluar', -0.160, 45, NULL, 2, '2026-11-08 18:25:00', 'Pemakaian nota INV-20261108-004'),
(134, 3, 'keluar', -4.000, 45, NULL, 2, '2026-11-08 18:25:00', 'Pemakaian nota INV-20261108-004'),
(135, 1, 'keluar', -0.160, 47, NULL, 4, '2026-11-09 08:16:00', 'Pemakaian nota INV-20261109-001'),
(136, 3, 'keluar', -4.000, 47, NULL, 4, '2026-11-09 08:16:00', 'Pemakaian nota INV-20261109-001'),
(137, 1, 'keluar', -0.100, 48, NULL, 2, '2026-11-09 13:56:00', 'Pemakaian nota INV-20261109-002'),
(138, 2, 'keluar', -0.050, 48, NULL, 2, '2026-11-09 13:56:00', 'Pemakaian nota INV-20261109-002'),
(139, 3, 'keluar', -5.000, 48, NULL, 2, '2026-11-09 13:56:00', 'Pemakaian nota INV-20261109-002'),
(140, 1, 'keluar', -0.200, 49, NULL, 2, '2026-11-09 17:37:00', 'Pemakaian nota INV-20261109-003'),
(141, 2, 'keluar', -0.160, 49, NULL, 2, '2026-11-09 17:37:00', 'Pemakaian nota INV-20261109-003'),
(142, 3, 'keluar', -4.000, 49, NULL, 2, '2026-11-09 17:37:00', 'Pemakaian nota INV-20261109-003'),
(143, 1, 'keluar', -0.200, 50, NULL, 4, '2026-11-09 20:30:00', 'Pemakaian nota INV-20261109-004'),
(144, 2, 'keluar', -0.160, 50, NULL, 4, '2026-11-09 20:30:00', 'Pemakaian nota INV-20261109-004'),
(145, 3, 'keluar', -4.000, 50, NULL, 4, '2026-11-09 20:30:00', 'Pemakaian nota INV-20261109-004'),
(146, 1, 'keluar', -0.080, 51, NULL, 4, '2026-11-10 09:28:00', 'Pemakaian nota INV-20261110-001'),
(147, 3, 'keluar', -2.000, 51, NULL, 4, '2026-11-10 09:28:00', 'Pemakaian nota INV-20261110-001'),
(148, 1, 'keluar', -0.200, 52, NULL, 2, '2026-11-10 10:52:00', 'Pemakaian nota INV-20261110-002'),
(149, 2, 'keluar', -0.160, 52, NULL, 2, '2026-11-10 10:52:00', 'Pemakaian nota INV-20261110-002'),
(150, 3, 'keluar', -4.000, 52, NULL, 2, '2026-11-10 10:52:00', 'Pemakaian nota INV-20261110-002'),
(151, 1, 'keluar', -0.120, 53, NULL, 2, '2026-11-10 20:57:00', 'Pemakaian nota INV-20261110-003'),
(152, 3, 'keluar', -3.000, 53, NULL, 2, '2026-11-10 20:57:00', 'Pemakaian nota INV-20261110-003'),
(153, 1, 'keluar', -0.200, 54, NULL, 2, '2026-11-10 21:07:00', 'Pemakaian nota INV-20261110-004'),
(154, 2, 'keluar', -0.160, 54, NULL, 2, '2026-11-10 21:07:00', 'Pemakaian nota INV-20261110-004'),
(155, 3, 'keluar', -4.000, 54, NULL, 2, '2026-11-10 21:07:00', 'Pemakaian nota INV-20261110-004'),
(156, 1, 'keluar', -0.200, 55, NULL, 2, '2026-11-11 13:58:00', 'Pemakaian nota INV-20261111-001'),
(157, 2, 'keluar', -0.160, 55, NULL, 2, '2026-11-11 13:58:00', 'Pemakaian nota INV-20261111-001'),
(158, 3, 'keluar', -4.000, 55, NULL, 2, '2026-11-11 13:58:00', 'Pemakaian nota INV-20261111-001'),
(159, 1, 'keluar', -0.250, 56, NULL, 2, '2026-11-11 15:49:00', 'Pemakaian nota INV-20261111-002'),
(160, 2, 'keluar', -0.150, 56, NULL, 2, '2026-11-11 15:49:00', 'Pemakaian nota INV-20261111-002'),
(161, 3, 'keluar', -5.000, 56, NULL, 2, '2026-11-11 15:49:00', 'Pemakaian nota INV-20261111-002'),
(162, 1, 'keluar', -0.200, 57, NULL, 4, '2026-11-11 16:48:00', 'Pemakaian nota INV-20261111-003'),
(163, 2, 'keluar', -0.160, 57, NULL, 4, '2026-11-11 16:48:00', 'Pemakaian nota INV-20261111-003'),
(164, 3, 'keluar', -4.000, 57, NULL, 4, '2026-11-11 16:48:00', 'Pemakaian nota INV-20261111-003'),
(165, 1, 'keluar', -0.300, 58, NULL, 2, '2026-11-11 20:07:00', 'Pemakaian nota INV-20261111-004'),
(166, 4, 'keluar', -0.200, 58, NULL, 2, '2026-11-11 20:07:00', 'Pemakaian nota INV-20261111-004'),
(167, 5, 'keluar', -0.100, 58, NULL, 2, '2026-11-11 20:07:00', 'Pemakaian nota INV-20261111-004'),
(168, 1, 'keluar', -0.160, 59, NULL, 2, '2026-11-12 14:44:00', 'Pemakaian nota INV-20261112-001'),
(169, 3, 'keluar', -4.000, 59, NULL, 2, '2026-11-12 14:44:00', 'Pemakaian nota INV-20261112-001'),
(170, 1, 'keluar', -0.100, 60, NULL, 2, '2026-11-12 15:04:00', 'Pemakaian nota INV-20261112-002'),
(171, 2, 'keluar', -0.080, 60, NULL, 2, '2026-11-12 15:04:00', 'Pemakaian nota INV-20261112-002'),
(172, 3, 'keluar', -2.000, 60, NULL, 2, '2026-11-12 15:04:00', 'Pemakaian nota INV-20261112-002'),
(173, 1, 'keluar', -0.200, 61, NULL, 2, '2026-11-12 17:01:00', 'Pemakaian nota INV-20261112-003'),
(174, 2, 'keluar', -0.160, 61, NULL, 2, '2026-11-12 17:01:00', 'Pemakaian nota INV-20261112-003'),
(175, 3, 'keluar', -4.000, 61, NULL, 2, '2026-11-12 17:01:00', 'Pemakaian nota INV-20261112-003'),
(176, 1, 'keluar', -0.080, 62, NULL, 4, '2026-11-12 18:07:00', 'Pemakaian nota INV-20261112-004'),
(177, 3, 'keluar', -2.000, 62, NULL, 4, '2026-11-12 18:07:00', 'Pemakaian nota INV-20261112-004'),
(178, 1, 'keluar', -0.150, 63, NULL, 4, '2026-11-12 19:57:00', 'Pemakaian nota INV-20261112-005'),
(179, 2, 'keluar', -0.090, 63, NULL, 4, '2026-11-12 19:57:00', 'Pemakaian nota INV-20261112-005'),
(180, 3, 'keluar', -3.000, 63, NULL, 4, '2026-11-12 19:57:00', 'Pemakaian nota INV-20261112-005'),
(181, 1, 'keluar', -0.120, 64, NULL, 4, '2026-11-13 10:48:00', 'Pemakaian nota INV-20261113-001'),
(182, 2, 'keluar', -0.060, 64, NULL, 4, '2026-11-13 10:48:00', 'Pemakaian nota INV-20261113-001'),
(183, 3, 'keluar', -6.000, 64, NULL, 4, '2026-11-13 10:48:00', 'Pemakaian nota INV-20261113-001'),
(184, 1, 'keluar', -0.100, 65, NULL, 2, '2026-11-13 11:39:00', 'Pemakaian nota INV-20261113-002'),
(185, 2, 'keluar', -0.050, 65, NULL, 2, '2026-11-13 11:39:00', 'Pemakaian nota INV-20261113-002'),
(186, 3, 'keluar', -5.000, 65, NULL, 2, '2026-11-13 11:39:00', 'Pemakaian nota INV-20261113-002'),
(187, 1, 'keluar', -0.250, 66, NULL, 2, '2026-11-13 19:26:00', 'Pemakaian nota INV-20261113-003'),
(188, 2, 'keluar', -0.150, 66, NULL, 2, '2026-11-13 19:26:00', 'Pemakaian nota INV-20261113-003'),
(189, 3, 'keluar', -5.000, 66, NULL, 2, '2026-11-13 19:26:00', 'Pemakaian nota INV-20261113-003'),
(190, 1, 'keluar', -0.450, 67, NULL, 4, '2026-11-13 20:33:00', 'Pemakaian nota INV-20261113-004'),
(191, 4, 'keluar', -0.300, 67, NULL, 4, '2026-11-13 20:33:00', 'Pemakaian nota INV-20261113-004'),
(192, 5, 'keluar', -0.150, 67, NULL, 4, '2026-11-13 20:33:00', 'Pemakaian nota INV-20261113-004'),
(193, 1, 'keluar', -0.400, 68, NULL, 2, '2026-11-14 15:02:00', 'Pemakaian nota INV-20261114-001'),
(194, 2, 'keluar', -0.320, 68, NULL, 2, '2026-11-14 15:02:00', 'Pemakaian nota INV-20261114-001'),
(195, 3, 'keluar', -8.000, 68, NULL, 2, '2026-11-14 15:02:00', 'Pemakaian nota INV-20261114-001'),
(196, 1, 'keluar', -0.150, 69, NULL, 4, '2026-11-14 15:39:00', 'Pemakaian nota INV-20261114-002'),
(197, 4, 'keluar', -0.100, 69, NULL, 4, '2026-11-14 15:39:00', 'Pemakaian nota INV-20261114-002'),
(198, 5, 'keluar', -0.050, 69, NULL, 4, '2026-11-14 15:39:00', 'Pemakaian nota INV-20261114-002'),
(199, 1, 'keluar', -0.120, 70, NULL, 2, '2026-11-14 16:59:00', 'Pemakaian nota INV-20261114-003'),
(200, 3, 'keluar', -3.000, 70, NULL, 2, '2026-11-14 16:59:00', 'Pemakaian nota INV-20261114-003'),
(201, 1, 'keluar', -0.150, 71, NULL, 4, '2026-11-14 19:47:00', 'Pemakaian nota INV-20261114-004'),
(202, 2, 'keluar', -0.120, 71, NULL, 4, '2026-11-14 19:47:00', 'Pemakaian nota INV-20261114-004'),
(203, 3, 'keluar', -3.000, 71, NULL, 4, '2026-11-14 19:47:00', 'Pemakaian nota INV-20261114-004'),
(204, 1, 'keluar', -0.250, 72, NULL, 2, '2026-11-15 13:32:00', 'Pemakaian nota INV-20261115-001'),
(205, 2, 'keluar', -0.200, 72, NULL, 2, '2026-11-15 13:32:00', 'Pemakaian nota INV-20261115-001'),
(206, 3, 'keluar', -5.000, 72, NULL, 2, '2026-11-15 13:32:00', 'Pemakaian nota INV-20261115-001'),
(207, 1, 'keluar', -0.300, 73, NULL, 2, '2026-11-15 13:37:00', 'Pemakaian nota INV-20261115-002'),
(208, 2, 'keluar', -0.240, 73, NULL, 2, '2026-11-15 13:37:00', 'Pemakaian nota INV-20261115-002'),
(209, 3, 'keluar', -6.000, 73, NULL, 2, '2026-11-15 13:37:00', 'Pemakaian nota INV-20261115-002'),
(210, 1, 'keluar', -0.250, 74, NULL, 2, '2026-11-15 19:39:00', 'Pemakaian nota INV-20261115-003'),
(211, 2, 'keluar', -0.200, 74, NULL, 2, '2026-11-15 19:39:00', 'Pemakaian nota INV-20261115-003'),
(212, 3, 'keluar', -5.000, 74, NULL, 2, '2026-11-15 19:39:00', 'Pemakaian nota INV-20261115-003'),
(213, 1, 'keluar', -0.320, 75, NULL, 2, '2026-11-15 19:45:00', 'Pemakaian nota INV-20261115-004'),
(214, 3, 'keluar', -8.000, 75, NULL, 2, '2026-11-15 19:45:00', 'Pemakaian nota INV-20261115-004'),
(215, 1, 'keluar', -0.250, 76, NULL, 2, '2026-11-16 10:19:00', 'Pemakaian nota INV-20261116-001'),
(216, 2, 'keluar', -0.200, 76, NULL, 2, '2026-11-16 10:19:00', 'Pemakaian nota INV-20261116-001'),
(217, 3, 'keluar', -5.000, 76, NULL, 2, '2026-11-16 10:19:00', 'Pemakaian nota INV-20261116-001'),
(218, 1, 'keluar', -0.250, 77, NULL, 2, '2026-11-16 12:15:00', 'Pemakaian nota INV-20261116-002'),
(219, 2, 'keluar', -0.200, 77, NULL, 2, '2026-11-16 12:15:00', 'Pemakaian nota INV-20261116-002'),
(220, 3, 'keluar', -5.000, 77, NULL, 2, '2026-11-16 12:15:00', 'Pemakaian nota INV-20261116-002'),
(221, 1, 'keluar', -0.160, 78, NULL, 2, '2026-11-16 18:13:00', 'Pemakaian nota INV-20261116-003'),
(222, 3, 'keluar', -4.000, 78, NULL, 2, '2026-11-16 18:13:00', 'Pemakaian nota INV-20261116-003'),
(223, 1, 'keluar', -0.150, 79, NULL, 2, '2026-11-16 20:46:00', 'Pemakaian nota INV-20261116-004'),
(224, 2, 'keluar', -0.120, 79, NULL, 2, '2026-11-16 20:46:00', 'Pemakaian nota INV-20261116-004'),
(225, 3, 'keluar', -3.000, 79, NULL, 2, '2026-11-16 20:46:00', 'Pemakaian nota INV-20261116-004'),
(226, 1, 'keluar', -0.250, 80, NULL, 4, '2026-11-17 10:14:00', 'Pemakaian nota INV-20261117-001'),
(227, 2, 'keluar', -0.200, 80, NULL, 4, '2026-11-17 10:14:00', 'Pemakaian nota INV-20261117-001'),
(228, 3, 'keluar', -5.000, 80, NULL, 4, '2026-11-17 10:14:00', 'Pemakaian nota INV-20261117-001'),
(229, 1, 'keluar', -0.080, 81, NULL, 4, '2026-11-17 13:02:00', 'Pemakaian nota INV-20261117-002'),
(230, 3, 'keluar', -2.000, 81, NULL, 4, '2026-11-17 13:02:00', 'Pemakaian nota INV-20261117-002'),
(231, 1, 'keluar', -0.060, 82, NULL, 4, '2026-11-17 16:24:00', 'Pemakaian nota INV-20261117-003'),
(232, 2, 'keluar', -0.030, 82, NULL, 4, '2026-11-17 16:24:00', 'Pemakaian nota INV-20261117-003'),
(233, 3, 'keluar', -3.000, 82, NULL, 4, '2026-11-17 16:24:00', 'Pemakaian nota INV-20261117-003'),
(234, 1, 'keluar', -0.150, 84, NULL, 4, '2026-11-18 10:04:00', 'Pemakaian nota INV-20261118-001'),
(235, 2, 'keluar', -0.120, 84, NULL, 4, '2026-11-18 10:04:00', 'Pemakaian nota INV-20261118-001'),
(236, 3, 'keluar', -3.000, 84, NULL, 4, '2026-11-18 10:04:00', 'Pemakaian nota INV-20261118-001'),
(237, 1, 'keluar', -0.300, 85, NULL, 4, '2026-11-18 13:52:00', 'Pemakaian nota INV-20261118-002'),
(238, 2, 'keluar', -0.240, 85, NULL, 4, '2026-11-18 13:52:00', 'Pemakaian nota INV-20261118-002'),
(239, 3, 'keluar', -6.000, 85, NULL, 4, '2026-11-18 13:52:00', 'Pemakaian nota INV-20261118-002'),
(240, 1, 'keluar', -0.160, 86, NULL, 2, '2026-11-18 14:31:00', 'Pemakaian nota INV-20261118-003'),
(241, 3, 'keluar', -4.000, 86, NULL, 2, '2026-11-18 14:31:00', 'Pemakaian nota INV-20261118-003'),
(242, 1, 'keluar', -0.250, 87, NULL, 4, '2026-11-18 15:32:00', 'Pemakaian nota INV-20261118-004'),
(243, 2, 'keluar', -0.200, 87, NULL, 4, '2026-11-18 15:32:00', 'Pemakaian nota INV-20261118-004'),
(244, 3, 'keluar', -5.000, 87, NULL, 4, '2026-11-18 15:32:00', 'Pemakaian nota INV-20261118-004'),
(245, 1, 'keluar', -0.120, 89, NULL, 2, '2026-11-19 09:51:00', 'Pemakaian nota INV-20261119-003'),
(246, 3, 'keluar', -3.000, 89, NULL, 2, '2026-11-19 09:51:00', 'Pemakaian nota INV-20261119-003'),
(247, 1, 'keluar', -0.250, 90, NULL, 4, '2026-11-19 10:41:00', 'Pemakaian nota INV-20261119-004'),
(248, 2, 'keluar', -0.200, 90, NULL, 4, '2026-11-19 10:41:00', 'Pemakaian nota INV-20261119-004'),
(249, 3, 'keluar', -5.000, 90, NULL, 4, '2026-11-19 10:41:00', 'Pemakaian nota INV-20261119-004'),
(250, 1, 'keluar', -0.080, 91, NULL, 4, '2026-11-20 14:05:00', 'Pemakaian nota INV-20261120-002'),
(251, 2, 'keluar', -0.040, 91, NULL, 4, '2026-11-20 14:05:00', 'Pemakaian nota INV-20261120-002'),
(252, 3, 'keluar', -4.000, 91, NULL, 4, '2026-11-20 14:05:00', 'Pemakaian nota INV-20261120-002'),
(253, 1, 'keluar', -0.160, 93, NULL, 2, '2026-11-20 16:34:00', 'Pemakaian nota INV-20261120-004'),
(254, 2, 'keluar', -0.080, 93, NULL, 2, '2026-11-20 16:34:00', 'Pemakaian nota INV-20261120-004'),
(255, 3, 'keluar', -8.000, 93, NULL, 2, '2026-11-20 16:34:00', 'Pemakaian nota INV-20261120-004'),
(256, 1, 'keluar', -0.150, 94, NULL, 2, '2026-11-20 16:58:00', 'Pemakaian nota INV-20261120-005'),
(257, 2, 'keluar', -0.120, 94, NULL, 2, '2026-11-20 16:58:00', 'Pemakaian nota INV-20261120-005'),
(258, 3, 'keluar', -3.000, 94, NULL, 2, '2026-11-20 16:58:00', 'Pemakaian nota INV-20261120-005'),
(259, 1, 'keluar', -0.150, 95, NULL, 2, '2026-11-21 13:50:00', 'Pemakaian nota INV-20261121-001'),
(260, 4, 'keluar', -0.100, 95, NULL, 2, '2026-11-21 13:50:00', 'Pemakaian nota INV-20261121-001'),
(261, 5, 'keluar', -0.050, 95, NULL, 2, '2026-11-21 13:50:00', 'Pemakaian nota INV-20261121-001'),
(262, 1, 'keluar', -0.350, 96, NULL, 2, '2026-11-21 14:04:00', 'Pemakaian nota INV-20261121-002'),
(263, 2, 'keluar', -0.280, 96, NULL, 2, '2026-11-21 14:04:00', 'Pemakaian nota INV-20261121-002'),
(264, 3, 'keluar', -7.000, 96, NULL, 2, '2026-11-21 14:04:00', 'Pemakaian nota INV-20261121-002'),
(265, 1, 'keluar', -0.350, 97, NULL, 4, '2026-11-21 16:34:00', 'Pemakaian nota INV-20261121-004'),
(266, 2, 'keluar', -0.280, 97, NULL, 4, '2026-11-21 16:34:00', 'Pemakaian nota INV-20261121-004'),
(267, 3, 'keluar', -7.000, 97, NULL, 4, '2026-11-21 16:34:00', 'Pemakaian nota INV-20261121-004'),
(268, 1, 'keluar', -0.150, 98, NULL, 4, '2026-11-21 19:04:00', 'Pemakaian nota INV-20261121-005'),
(269, 4, 'keluar', -0.100, 98, NULL, 4, '2026-11-21 19:04:00', 'Pemakaian nota INV-20261121-005'),
(270, 5, 'keluar', -0.050, 98, NULL, 4, '2026-11-21 19:04:00', 'Pemakaian nota INV-20261121-005'),
(271, 1, 'keluar', -0.150, 99, NULL, 2, '2026-11-22 12:22:00', 'Pemakaian nota INV-20261122-001'),
(272, 2, 'keluar', -0.120, 99, NULL, 2, '2026-11-22 12:22:00', 'Pemakaian nota INV-20261122-001'),
(273, 3, 'keluar', -3.000, 99, NULL, 2, '2026-11-22 12:22:00', 'Pemakaian nota INV-20261122-001'),
(274, 1, 'keluar', -0.300, 100, NULL, 2, '2026-11-22 12:39:00', 'Pemakaian nota INV-20261122-002'),
(275, 4, 'keluar', -0.200, 100, NULL, 2, '2026-11-22 12:39:00', 'Pemakaian nota INV-20261122-002'),
(276, 5, 'keluar', -0.100, 100, NULL, 2, '2026-11-22 12:39:00', 'Pemakaian nota INV-20261122-002'),
(277, 1, 'keluar', -0.250, 101, NULL, 2, '2026-11-22 14:54:00', 'Pemakaian nota INV-20261122-003'),
(278, 2, 'keluar', -0.200, 101, NULL, 2, '2026-11-22 14:54:00', 'Pemakaian nota INV-20261122-003'),
(279, 3, 'keluar', -5.000, 101, NULL, 2, '2026-11-22 14:54:00', 'Pemakaian nota INV-20261122-003'),
(280, 1, 'keluar', -0.200, 102, NULL, 2, '2026-11-22 15:04:00', 'Pemakaian nota INV-20261122-004'),
(281, 2, 'keluar', -0.120, 102, NULL, 2, '2026-11-22 15:04:00', 'Pemakaian nota INV-20261122-004'),
(282, 3, 'keluar', -4.000, 102, NULL, 2, '2026-11-22 15:04:00', 'Pemakaian nota INV-20261122-004'),
(283, 1, 'keluar', -0.080, 104, NULL, 4, '2026-11-23 10:58:00', 'Pemakaian nota INV-20261123-001'),
(284, 2, 'keluar', -0.040, 104, NULL, 4, '2026-11-23 10:58:00', 'Pemakaian nota INV-20261123-001'),
(285, 3, 'keluar', -4.000, 104, NULL, 4, '2026-11-23 10:58:00', 'Pemakaian nota INV-20261123-001'),
(286, 1, 'keluar', -0.320, 105, NULL, 2, '2026-11-23 12:05:00', 'Pemakaian nota INV-20261123-002'),
(287, 3, 'keluar', -8.000, 105, NULL, 2, '2026-11-23 12:05:00', 'Pemakaian nota INV-20261123-002'),
(288, 1, 'keluar', -0.160, 106, NULL, 4, '2026-11-23 18:56:00', 'Pemakaian nota INV-20261123-003'),
(289, 3, 'keluar', -4.000, 106, NULL, 4, '2026-11-23 18:56:00', 'Pemakaian nota INV-20261123-003'),
(290, 1, 'keluar', -0.200, 107, NULL, 4, '2026-11-24 09:25:00', 'Pemakaian nota INV-20261124-001'),
(291, 3, 'keluar', -5.000, 107, NULL, 4, '2026-11-24 09:25:00', 'Pemakaian nota INV-20261124-001'),
(292, 1, 'keluar', -0.200, 108, NULL, 4, '2026-11-24 15:17:00', 'Pemakaian nota INV-20261124-002'),
(293, 3, 'keluar', -5.000, 108, NULL, 4, '2026-11-24 15:17:00', 'Pemakaian nota INV-20261124-002'),
(294, 1, 'keluar', -0.300, 109, NULL, 2, '2026-11-24 16:18:00', 'Pemakaian nota INV-20261124-003'),
(295, 2, 'keluar', -0.240, 109, NULL, 2, '2026-11-24 16:18:00', 'Pemakaian nota INV-20261124-003'),
(296, 3, 'keluar', -6.000, 109, NULL, 2, '2026-11-24 16:18:00', 'Pemakaian nota INV-20261124-003'),
(297, 1, 'keluar', -0.500, 110, NULL, 4, '2026-11-25 08:35:00', 'Pemakaian nota INV-20261125-001'),
(298, 2, 'keluar', -0.400, 110, NULL, 4, '2026-11-25 08:35:00', 'Pemakaian nota INV-20261125-001'),
(299, 3, 'keluar', -10.000, 110, NULL, 4, '2026-11-25 08:35:00', 'Pemakaian nota INV-20261125-001'),
(300, 1, 'keluar', -0.120, 112, NULL, 4, '2026-11-25 12:22:00', 'Pemakaian nota INV-20261125-003'),
(301, 3, 'keluar', -3.000, 112, NULL, 4, '2026-11-25 12:22:00', 'Pemakaian nota INV-20261125-003'),
(302, 1, 'keluar', -0.150, 113, NULL, 2, '2026-11-25 15:15:00', 'Pemakaian nota INV-20261125-004'),
(303, 2, 'keluar', -0.120, 113, NULL, 2, '2026-11-25 15:15:00', 'Pemakaian nota INV-20261125-004'),
(304, 3, 'keluar', -3.000, 113, NULL, 2, '2026-11-25 15:15:00', 'Pemakaian nota INV-20261125-004'),
(305, 1, 'keluar', -0.200, 114, NULL, 4, '2026-11-25 18:23:00', 'Pemakaian nota INV-20261125-005'),
(306, 3, 'keluar', -5.000, 114, NULL, 4, '2026-11-25 18:23:00', 'Pemakaian nota INV-20261125-005'),
(307, 1, 'keluar', -0.250, 115, NULL, 2, '2026-11-26 14:37:00', 'Pemakaian nota INV-20261126-001'),
(308, 2, 'keluar', -0.200, 115, NULL, 2, '2026-11-26 14:37:00', 'Pemakaian nota INV-20261126-001'),
(309, 3, 'keluar', -5.000, 115, NULL, 2, '2026-11-26 14:37:00', 'Pemakaian nota INV-20261126-001'),
(310, 1, 'keluar', -0.200, 116, NULL, 4, '2026-11-26 15:55:00', 'Pemakaian nota INV-20261126-002'),
(311, 3, 'keluar', -5.000, 116, NULL, 4, '2026-11-26 15:55:00', 'Pemakaian nota INV-20261126-002'),
(312, 1, 'keluar', -0.200, 117, NULL, 4, '2026-11-26 16:04:00', 'Pemakaian nota INV-20261126-003'),
(313, 2, 'keluar', -0.160, 117, NULL, 4, '2026-11-26 16:04:00', 'Pemakaian nota INV-20261126-003'),
(314, 3, 'keluar', -4.000, 117, NULL, 4, '2026-11-26 16:04:00', 'Pemakaian nota INV-20261126-003'),
(315, 1, 'keluar', -0.350, 118, NULL, 2, '2026-11-26 18:16:00', 'Pemakaian nota INV-20261126-004'),
(316, 2, 'keluar', -0.280, 118, NULL, 2, '2026-11-26 18:16:00', 'Pemakaian nota INV-20261126-004'),
(317, 3, 'keluar', -7.000, 118, NULL, 2, '2026-11-26 18:16:00', 'Pemakaian nota INV-20261126-004'),
(318, 1, 'keluar', -0.400, 119, NULL, 4, '2026-11-27 08:47:00', 'Pemakaian nota INV-20261127-001'),
(319, 2, 'keluar', -0.320, 119, NULL, 4, '2026-11-27 08:47:00', 'Pemakaian nota INV-20261127-001'),
(320, 3, 'keluar', -8.000, 119, NULL, 4, '2026-11-27 08:47:00', 'Pemakaian nota INV-20261127-001'),
(321, 1, 'keluar', -0.200, 120, NULL, 4, '2026-11-27 10:45:00', 'Pemakaian nota INV-20261127-002'),
(322, 3, 'keluar', -5.000, 120, NULL, 4, '2026-11-27 10:45:00', 'Pemakaian nota INV-20261127-002'),
(323, 1, 'keluar', -0.300, 121, NULL, 2, '2026-11-27 13:52:00', 'Pemakaian nota INV-20261127-003'),
(324, 4, 'keluar', -0.200, 121, NULL, 2, '2026-11-27 13:52:00', 'Pemakaian nota INV-20261127-003'),
(325, 5, 'keluar', -0.100, 121, NULL, 2, '2026-11-27 13:52:00', 'Pemakaian nota INV-20261127-003'),
(326, 1, 'keluar', -0.350, 122, NULL, 4, '2026-11-27 16:45:00', 'Pemakaian nota INV-20261127-004'),
(327, 2, 'keluar', -0.280, 122, NULL, 4, '2026-11-27 16:45:00', 'Pemakaian nota INV-20261127-004'),
(328, 3, 'keluar', -7.000, 122, NULL, 4, '2026-11-27 16:45:00', 'Pemakaian nota INV-20261127-004'),
(329, 1, 'keluar', -0.200, 123, NULL, 2, '2026-11-28 08:15:00', 'Pemakaian nota INV-20261128-001'),
(330, 2, 'keluar', -0.160, 123, NULL, 2, '2026-11-28 08:15:00', 'Pemakaian nota INV-20261128-001'),
(331, 3, 'keluar', -4.000, 123, NULL, 2, '2026-11-28 08:15:00', 'Pemakaian nota INV-20261128-001'),
(332, 1, 'keluar', -0.250, 124, NULL, 4, '2026-11-28 11:34:00', 'Pemakaian nota INV-20261128-002'),
(333, 2, 'keluar', -0.200, 124, NULL, 4, '2026-11-28 11:34:00', 'Pemakaian nota INV-20261128-002'),
(334, 3, 'keluar', -5.000, 124, NULL, 4, '2026-11-28 11:34:00', 'Pemakaian nota INV-20261128-002'),
(335, 1, 'keluar', -0.150, 125, NULL, 2, '2026-11-28 14:39:00', 'Pemakaian nota INV-20261128-003'),
(336, 2, 'keluar', -0.120, 125, NULL, 2, '2026-11-28 14:39:00', 'Pemakaian nota INV-20261128-003'),
(337, 3, 'keluar', -3.000, 125, NULL, 2, '2026-11-28 14:39:00', 'Pemakaian nota INV-20261128-003'),
(338, 1, 'keluar', -0.400, 126, NULL, 4, '2026-11-28 19:43:00', 'Pemakaian nota INV-20261128-004'),
(339, 2, 'keluar', -0.320, 126, NULL, 4, '2026-11-28 19:43:00', 'Pemakaian nota INV-20261128-004'),
(340, 3, 'keluar', -8.000, 126, NULL, 4, '2026-11-28 19:43:00', 'Pemakaian nota INV-20261128-004'),
(341, 1, 'keluar', -0.240, 127, NULL, 4, '2026-11-29 10:34:00', 'Pemakaian nota INV-20261129-001'),
(342, 3, 'keluar', -6.000, 127, NULL, 4, '2026-11-29 10:34:00', 'Pemakaian nota INV-20261129-001'),
(343, 1, 'keluar', -0.250, 128, NULL, 4, '2026-11-29 14:21:00', 'Pemakaian nota INV-20261129-002'),
(344, 2, 'keluar', -0.200, 128, NULL, 4, '2026-11-29 14:21:00', 'Pemakaian nota INV-20261129-002'),
(345, 3, 'keluar', -5.000, 128, NULL, 4, '2026-11-29 14:21:00', 'Pemakaian nota INV-20261129-002'),
(346, 1, 'keluar', -0.150, 129, NULL, 2, '2026-11-29 15:57:00', 'Pemakaian nota INV-20261129-003'),
(347, 2, 'keluar', -0.120, 129, NULL, 2, '2026-11-29 15:57:00', 'Pemakaian nota INV-20261129-003'),
(348, 3, 'keluar', -3.000, 129, NULL, 2, '2026-11-29 15:57:00', 'Pemakaian nota INV-20261129-003'),
(349, 1, 'keluar', -0.100, 130, NULL, 4, '2026-11-29 16:55:00', 'Pemakaian nota INV-20261129-004'),
(350, 2, 'keluar', -0.080, 130, NULL, 4, '2026-11-29 16:55:00', 'Pemakaian nota INV-20261129-004'),
(351, 3, 'keluar', -2.000, 130, NULL, 4, '2026-11-29 16:55:00', 'Pemakaian nota INV-20261129-004'),
(352, 1, 'keluar', -0.150, 131, NULL, 4, '2026-11-30 13:32:00', 'Pemakaian nota INV-20261130-001'),
(353, 2, 'keluar', -0.120, 131, NULL, 4, '2026-11-30 13:32:00', 'Pemakaian nota INV-20261130-001'),
(354, 3, 'keluar', -3.000, 131, NULL, 4, '2026-11-30 13:32:00', 'Pemakaian nota INV-20261130-001'),
(355, 1, 'keluar', -0.200, 132, NULL, 2, '2026-11-30 19:02:00', 'Pemakaian nota INV-20261130-002'),
(356, 3, 'keluar', -5.000, 132, NULL, 2, '2026-11-30 19:02:00', 'Pemakaian nota INV-20261130-002'),
(357, 1, 'keluar', -0.200, 133, NULL, 4, '2026-11-30 20:02:00', 'Pemakaian nota INV-20261130-003'),
(358, 2, 'keluar', -0.160, 133, NULL, 4, '2026-11-30 20:02:00', 'Pemakaian nota INV-20261130-003'),
(359, 3, 'keluar', -4.000, 133, NULL, 4, '2026-11-30 20:02:00', 'Pemakaian nota INV-20261130-003'),
(360, 1, 'keluar', -0.240, 134, NULL, 4, '2026-12-03 10:25:00', 'Pemakaian nota INV-20261203-001'),
(361, 3, 'keluar', -6.000, 134, NULL, 4, '2026-12-03 10:25:00', 'Pemakaian nota INV-20261203-001');

-- --------------------------------------------------------

--
-- Table structure for table `transaksi`
--

CREATE TABLE `transaksi` (
  `id_transaksi` int(10) UNSIGNED NOT NULL,
  `no_nota` varchar(30) NOT NULL,
  `id_cust` int(10) UNSIGNED NOT NULL,
  `id_layanan` int(10) UNSIGNED NOT NULL,
  `id_user` int(10) UNSIGNED NOT NULL COMMENT 'kasir yang menginput',
  `qty` decimal(10,2) NOT NULL COMMENT 'jumlah kg / pcs',
  `harga_satuan` decimal(12,2) NOT NULL COMMENT 'disalin dari layanan saat transaksi',
  `is_express` tinyint(1) NOT NULL DEFAULT 0,
  `diskon` decimal(12,2) NOT NULL DEFAULT 0.00,
  `total_harga` decimal(14,2) NOT NULL COMMENT '(qty * harga_satuan) - diskon',
  `tanggal_trx` datetime NOT NULL DEFAULT current_timestamp(),
  `tanggal_estimasi_selesai` datetime DEFAULT NULL,
  `tanggal_selesai` datetime DEFAULT NULL,
  `tanggal_diambil` datetime DEFAULT NULL,
  `status` enum('proses','selesai','diambil','batal') NOT NULL DEFAULT 'proses',
  `catatan` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `transaksi`
--

INSERT INTO `transaksi` (`id_transaksi`, `no_nota`, `id_cust`, `id_layanan`, `id_user`, `qty`, `harga_satuan`, `is_express`, `diskon`, `total_harga`, `tanggal_trx`, `tanggal_estimasi_selesai`, `tanggal_selesai`, `tanggal_diambil`, `status`, `catatan`) VALUES
(1, 'INV-20261120-001', 1, 1, 1, 5.00, 7000.00, 0, 0.00, 35000.00, '2026-11-20 09:15:00', '2026-11-22 09:15:00', '2026-11-22 14:00:00', '2026-11-22 16:30:00', 'diambil', NULL),
(2, 'INV-20261119-002', 2, 2, 2, 6.00, 8000.00, 0, 0.00, 48000.00, '2026-11-19 10:00:00', '2026-11-21 10:00:00', NULL, NULL, 'diambil', NULL),
(3, 'INV-20261121-003', 3, 4, 2, 2.00, 35000.00, 0, 0.00, 70000.00, '2026-11-21 14:20:00', '2026-11-24 14:00:00', NULL, NULL, 'diambil', NULL),
(4, 'INV-20261123-004', 2, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-23 09:30:00', '2026-11-24 20:00:00', NULL, NULL, 'proses', NULL),
(5, 'INV-20261124-005', 3, 3, 2, 3.00, 6000.00, 0, 0.00, 18000.00, '2026-11-24 08:15:00', '2026-11-25 10:00:00', NULL, NULL, 'proses', NULL),
(6, 'INV-20261124-006', 4, 4, 2, 1.00, 45000.00, 1, 0.00, 45000.00, '2026-11-24 11:00:00', '2026-11-26 09:00:00', NULL, NULL, 'selesai', NULL),
(7, 'INV-20261004-001', 5, 1, 2, 6.00, 7000.00, 0, 0.00, 42000.00, '2026-10-04 09:00:00', '2026-10-06 09:00:00', '2026-10-06 11:30:00', '2026-10-06 17:00:00', 'diambil', 'Pisahkan baju putih'),
(8, 'INV-20261009-001', 2, 2, 2, 5.00, 12000.00, 1, 5000.00, 55000.00, '2026-10-09 10:20:00', '2026-10-11 10:20:00', '2026-10-10 16:00:00', '2026-10-11 08:45:00', 'diambil', 'Express cuci + setrika'),
(9, 'INV-20261015-001', 6, 4, 2, 2.00, 35000.00, 0, 0.00, 70000.00, '2026-10-15 14:10:00', '2026-10-18 14:10:00', '2026-10-17 15:20:00', NULL, 'selesai', 'DP 35rb, pelunasan saat ambil'),
(10, 'INV-20261022-001', 7, 3, 2, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-10-22 11:00:00', '2026-10-23 11:00:00', NULL, NULL, 'diambil', 'Bayar saat pengambilan'),
(11, 'INV-20261027-001', 3, 1, 2, 3.00, 7000.00, 0, 0.00, 21000.00, '2026-10-27 15:00:00', '2026-10-29 15:00:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan sebelum cuci'),
(12, 'INV-20261101-001', 1, 3, 2, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-01 09:30:00', '2026-11-02 09:30:00', '2026-11-02 11:00:00', '2026-11-02 15:30:00', 'diambil', 'Cuci kering 5 kg'),
(13, 'INV-20261101-002', 4, 2, 4, 5.00, 12000.00, 1, 0.00, 60000.00, '2026-11-01 08:47:00', '2026-11-02 08:47:00', '2026-11-02 07:47:00', '2026-11-02 09:47:00', 'diambil', NULL),
(14, 'INV-20261101-003', 7, 2, 4, 6.00, 8000.00, 0, 0.00, 48000.00, '2026-11-01 12:15:00', '2026-11-03 12:15:00', '2026-11-03 10:15:00', '2026-11-04 10:15:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(15, 'INV-20261101-004', 6, 2, 4, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-01 18:07:00', '2026-11-03 18:07:00', '2026-11-03 15:07:00', '2026-11-03 18:07:00', 'diambil', 'Ambil sore'),
(16, 'INV-20261102-001', 4, 1, 4, 3.00, 3000.00, 1, 0.00, 9000.00, '2026-11-02 13:36:00', '2026-11-04 13:36:00', '2026-11-04 12:36:00', '2026-11-04 21:36:00', 'diambil', NULL),
(17, 'INV-20261102-002', 6, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-02 14:05:00', '2026-11-04 14:05:00', '2026-11-04 08:05:00', '2026-11-05 06:05:00', 'diambil', NULL),
(18, 'INV-20261102-003', 4, 2, 2, 10.00, 8000.00, 0, 0.00, 80000.00, '2026-11-02 16:18:00', '2026-11-04 16:18:00', '2026-11-04 10:18:00', '2026-11-04 22:18:00', 'diambil', 'Titip tetangga kalau tutup'),
(19, 'INV-20261102-004', 1, 1, 2, 2.00, 2000.00, 0, 0.00, 4000.00, '2026-11-02 18:39:00', '2026-11-05 18:39:00', '2026-11-05 13:39:00', NULL, 'selesai', 'Pisahkan pakaian putih'),
(20, 'INV-20261103-001', 10, 3, 4, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-03 10:15:00', '2026-11-04 10:15:00', '2026-11-04 07:15:00', '2026-11-04 16:15:00', 'diambil', NULL),
(21, 'INV-20261103-002', 2, 2, 4, 5.00, 12000.00, 1, 0.00, 60000.00, '2026-11-03 10:16:00', '2026-11-04 10:16:00', '2026-11-04 05:16:00', '2026-11-04 21:16:00', 'diambil', 'Baju kerja'),
(22, 'INV-20261103-003', 2, 3, 2, 3.00, 6000.00, 0, 0.00, 18000.00, '2026-11-03 15:25:00', '2026-11-04 15:25:00', '2026-11-04 14:25:00', '2026-11-05 01:25:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(23, 'INV-20261103-004', 5, 5, 4, 4.00, 5000.00, 0, 0.00, 20000.00, '2026-11-03 18:29:00', '2026-11-06 18:29:00', '2026-11-06 12:29:00', '2026-11-06 23:29:00', 'diambil', 'Sprei dan sarung bantal'),
(24, 'INV-20261104-001', 1, 2, 2, 10.00, 8000.00, 0, 0.00, 80000.00, '2026-11-04 08:38:00', '2026-11-06 08:38:00', '2026-11-06 06:38:00', '2026-11-07 02:38:00', 'diambil', NULL),
(25, 'INV-20261104-002', 10, 1, 4, 4.00, 3000.00, 1, 0.00, 12000.00, '2026-11-04 13:31:00', '2026-11-06 13:31:00', '2026-11-06 10:31:00', '2026-11-07 04:31:00', 'diambil', 'Seragam sekolah'),
(26, 'INV-20261104-003', 4, 1, 2, 5.00, 2000.00, 0, 0.00, 10000.00, '2026-11-04 16:49:00', '2026-11-07 16:49:00', '2026-11-07 11:49:00', '2026-11-08 03:49:00', 'diambil', NULL),
(27, 'INV-20261104-004', 11, 3, 2, 2.00, 6000.00, 0, 0.00, 12000.00, '2026-11-04 16:58:00', '2026-11-05 16:58:00', '2026-11-05 15:58:00', '2026-11-06 00:58:00', 'diambil', NULL),
(28, 'INV-20261104-005', 2, 3, 2, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-04 20:10:00', '2026-11-05 20:10:00', '2026-11-05 14:10:00', '2026-11-06 10:10:00', 'diambil', 'Seragam sekolah'),
(29, 'INV-20261105-001', 9, 4, 2, 2.00, 45000.00, 1, 0.00, 90000.00, '2026-11-05 09:42:00', '2026-11-07 09:42:00', '2026-11-07 03:42:00', '2026-11-07 15:42:00', 'diambil', 'Titip tetangga kalau tutup'),
(30, 'INV-20261105-002', 4, 3, 2, 3.00, 9000.00, 1, 0.00, 27000.00, '2026-11-05 11:06:00', '2026-11-06 11:06:00', '2026-11-06 10:06:00', '2026-11-07 02:06:00', 'diambil', 'Titip tetangga kalau tutup'),
(31, 'INV-20261105-003', 1, 3, 4, 2.00, 6000.00, 0, 0.00, 12000.00, '2026-11-05 14:22:00', '2026-11-06 14:22:00', '2026-11-06 12:22:00', '2026-11-06 19:22:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(32, 'INV-20261105-004', 1, 2, 4, 4.00, 12000.00, 1, 0.00, 48000.00, '2026-11-05 14:26:00', '2026-11-06 14:26:00', '2026-11-06 10:26:00', NULL, 'selesai', 'Ambil sore'),
(33, 'INV-20261106-001', 5, 2, 2, 5.00, 12000.00, 1, 5000.00, 55000.00, '2026-11-06 10:12:00', '2026-11-07 10:12:00', '2026-11-07 09:12:00', '2026-11-08 05:12:00', 'diambil', 'Lipat rapi'),
(34, 'INV-20261106-002', 10, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-06 16:42:00', '2026-11-08 16:42:00', '2026-11-08 14:42:00', '2026-11-09 04:42:00', 'diambil', NULL),
(35, 'INV-20261106-003', 11, 3, 4, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-06 19:31:00', '2026-11-07 19:31:00', '2026-11-07 14:31:00', '2026-11-08 02:31:00', 'diambil', NULL),
(36, 'INV-20261106-004', 7, 2, 4, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-06 19:50:00', '2026-11-08 19:50:00', '2026-11-08 18:50:00', NULL, 'selesai', 'Seragam sekolah'),
(37, 'INV-20261107-001', 2, 4, 2, 1.00, 35000.00, 0, 0.00, 35000.00, '2026-11-07 09:34:00', '2026-11-10 09:34:00', '2026-11-10 03:34:00', '2026-11-10 14:34:00', 'diambil', 'Seragam sekolah'),
(38, 'INV-20261107-002', 10, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-07 11:32:00', '2026-11-09 11:32:00', '2026-11-09 09:32:00', '2026-11-09 19:32:00', 'diambil', NULL),
(39, 'INV-20261107-003', 3, 2, 4, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-07 12:08:00', '2026-11-09 12:08:00', '2026-11-09 06:08:00', '2026-11-09 16:08:00', 'diambil', 'Baju kerja'),
(40, 'INV-20261107-004', 7, 4, 2, 1.00, 45000.00, 1, 0.00, 45000.00, '2026-11-07 13:56:00', '2026-11-09 13:56:00', '2026-11-09 10:56:00', '2026-11-09 17:56:00', 'diambil', 'Ambil sore'),
(41, 'INV-20261107-005', 2, 2, 2, 7.00, 8000.00, 0, 0.00, 56000.00, '2026-11-07 17:06:00', '2026-11-09 17:06:00', '2026-11-09 12:06:00', '2026-11-10 07:06:00', 'diambil', NULL),
(42, 'INV-20261108-001', 6, 1, 2, 4.00, 2000.00, 0, 0.00, 8000.00, '2026-11-08 08:57:00', '2026-11-11 08:57:00', '2026-11-11 06:57:00', '2026-11-11 15:57:00', 'diambil', NULL),
(43, 'INV-20261108-002', 7, 2, 4, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-08 13:13:00', '2026-11-10 13:13:00', '2026-11-10 11:13:00', NULL, 'selesai', 'Titip tetangga kalau tutup'),
(44, 'INV-20261108-003', 13, 2, 2, 6.00, 8000.00, 0, 0.00, 48000.00, '2026-11-08 18:06:00', '2026-11-10 18:06:00', '2026-11-10 14:06:00', '2026-11-11 03:06:00', 'diambil', NULL),
(45, 'INV-20261108-004', 4, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-08 18:15:00', '2026-11-10 18:15:00', '2026-11-10 15:15:00', '2026-11-11 04:15:00', 'diambil', 'Sprei dan sarung bantal'),
(46, 'INV-20261108-005', 2, 4, 2, 1.00, 35000.00, 0, 0.00, 35000.00, '2026-11-08 20:55:00', '2026-11-11 20:55:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan'),
(47, 'INV-20261109-001', 7, 3, 4, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-09 08:06:00', '2026-11-10 08:06:00', '2026-11-10 05:06:00', '2026-11-10 08:06:00', 'diambil', 'Ambil sore'),
(48, 'INV-20261109-002', 2, 5, 2, 5.00, 5000.00, 0, 0.00, 25000.00, '2026-11-09 13:46:00', '2026-11-12 13:46:00', '2026-11-12 12:46:00', '2026-11-13 13:46:00', 'diambil', NULL),
(49, 'INV-20261109-003', 13, 2, 2, 4.00, 12000.00, 1, 0.00, 48000.00, '2026-11-09 17:27:00', '2026-11-10 17:27:00', '2026-11-10 15:27:00', NULL, 'selesai', NULL),
(50, 'INV-20261109-004', 15, 2, 4, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-09 20:20:00', '2026-11-11 20:20:00', '2026-11-11 14:20:00', '2026-11-12 02:20:00', 'diambil', 'Lipat rapi'),
(51, 'INV-20261110-001', 10, 3, 4, 2.00, 6000.00, 0, 0.00, 12000.00, '2026-11-10 09:18:00', '2026-11-11 09:18:00', '2026-11-11 07:18:00', NULL, 'selesai', NULL),
(52, 'INV-20261110-002', 3, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-10 10:42:00', '2026-11-12 10:42:00', '2026-11-12 09:42:00', '2026-11-13 01:42:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(53, 'INV-20261110-003', 13, 3, 2, 3.00, 6000.00, 0, 0.00, 18000.00, '2026-11-10 20:47:00', '2026-11-11 20:47:00', '2026-11-11 19:47:00', '2026-11-12 21:47:00', 'diambil', 'Titip tetangga kalau tutup'),
(54, 'INV-20261110-004', 4, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-10 20:57:00', '2026-11-12 20:57:00', '2026-11-12 18:57:00', '2026-11-12 23:57:00', 'diambil', 'Lipat rapi'),
(55, 'INV-20261111-001', 10, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-11 13:48:00', '2026-11-13 13:48:00', '2026-11-13 09:48:00', '2026-11-14 01:48:00', 'diambil', NULL),
(56, 'INV-20261111-002', 5, 1, 2, 5.00, 2000.00, 0, 0.00, 10000.00, '2026-11-11 15:39:00', '2026-11-14 15:39:00', '2026-11-14 14:39:00', '2026-11-15 14:39:00', 'diambil', NULL),
(57, 'INV-20261111-003', 10, 2, 4, 4.00, 12000.00, 1, 0.00, 48000.00, '2026-11-11 16:38:00', '2026-11-12 16:38:00', '2026-11-12 14:38:00', '2026-11-12 18:38:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(58, 'INV-20261111-004', 4, 4, 2, 2.00, 35000.00, 0, 0.00, 70000.00, '2026-11-11 19:57:00', '2026-11-14 19:57:00', '2026-11-14 14:57:00', '2026-11-15 04:57:00', 'diambil', 'Lipat rapi'),
(59, 'INV-20261112-001', 4, 3, 2, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-12 14:34:00', '2026-11-13 14:34:00', '2026-11-13 08:34:00', '2026-11-14 07:34:00', 'diambil', 'Titip tetangga kalau tutup'),
(60, 'INV-20261112-002', 16, 2, 2, 2.00, 8000.00, 0, 0.00, 16000.00, '2026-11-12 14:54:00', '2026-11-14 14:54:00', '2026-11-14 09:54:00', '2026-11-15 08:54:00', 'diambil', NULL),
(61, 'INV-20261112-003', 9, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-12 16:51:00', '2026-11-14 16:51:00', '2026-11-14 13:51:00', '2026-11-15 15:51:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(62, 'INV-20261112-004', 2, 3, 4, 2.00, 6000.00, 0, 0.00, 12000.00, '2026-11-12 17:57:00', '2026-11-13 17:57:00', '2026-11-13 15:57:00', NULL, 'selesai', 'Titip tetangga kalau tutup'),
(63, 'INV-20261112-005', 1, 1, 4, 3.00, 2000.00, 0, 0.00, 6000.00, '2026-11-12 19:47:00', '2026-11-15 19:47:00', '2026-11-15 17:47:00', '2026-11-16 02:47:00', 'diambil', NULL),
(64, 'INV-20261113-001', 11, 5, 4, 6.00, 5000.00, 0, 0.00, 30000.00, '2026-11-13 10:38:00', '2026-11-16 10:38:00', '2026-11-16 07:38:00', '2026-11-16 12:38:00', 'diambil', 'Seragam sekolah'),
(65, 'INV-20261113-002', 16, 5, 2, 5.00, 5000.00, 0, 0.00, 25000.00, '2026-11-13 11:29:00', '2026-11-16 11:29:00', '2026-11-16 05:29:00', '2026-11-17 03:29:00', 'diambil', NULL),
(66, 'INV-20261113-003', 11, 1, 2, 5.00, 2000.00, 0, 0.00, 10000.00, '2026-11-13 19:16:00', '2026-11-16 19:16:00', '2026-11-16 14:16:00', '2026-11-17 05:16:00', 'diambil', 'Sprei dan sarung bantal'),
(67, 'INV-20261113-004', 7, 4, 4, 3.00, 45000.00, 1, 0.00, 135000.00, '2026-11-13 20:23:00', '2026-11-15 20:23:00', '2026-11-15 14:23:00', '2026-11-15 20:23:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(68, 'INV-20261114-001', 10, 2, 2, 8.00, 8000.00, 0, 0.00, 64000.00, '2026-11-14 14:52:00', '2026-11-16 14:52:00', '2026-11-16 10:52:00', '2026-11-17 06:52:00', 'diambil', 'Seragam sekolah'),
(69, 'INV-20261114-002', 17, 4, 4, 1.00, 35000.00, 0, 0.00, 35000.00, '2026-11-14 15:29:00', '2026-11-17 15:29:00', '2026-11-17 12:29:00', '2026-11-17 22:29:00', 'diambil', 'Seragam sekolah'),
(70, 'INV-20261114-003', 1, 3, 2, 3.00, 6000.00, 0, 0.00, 18000.00, '2026-11-14 16:49:00', '2026-11-15 16:49:00', '2026-11-15 11:49:00', '2026-11-16 13:49:00', 'diambil', NULL),
(71, 'INV-20261114-004', 17, 2, 4, 3.00, 12000.00, 1, 0.00, 36000.00, '2026-11-14 19:37:00', '2026-11-15 19:37:00', '2026-11-15 17:37:00', '2026-11-16 04:37:00', 'diambil', 'Sprei dan sarung bantal'),
(72, 'INV-20261115-001', 10, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-15 13:22:00', '2026-11-17 13:22:00', '2026-11-17 07:22:00', '2026-11-18 02:22:00', 'diambil', 'Titip tetangga kalau tutup'),
(73, 'INV-20261115-002', 17, 2, 2, 6.00, 8000.00, 0, 0.00, 48000.00, '2026-11-15 13:27:00', '2026-11-17 13:27:00', '2026-11-17 12:27:00', '2026-11-17 20:27:00', 'diambil', NULL),
(74, 'INV-20261115-003', 5, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-15 19:29:00', '2026-11-17 19:29:00', '2026-11-17 17:29:00', '2026-11-18 15:29:00', 'diambil', 'Titip tetangga kalau tutup'),
(75, 'INV-20261115-004', 17, 3, 2, 8.00, 6000.00, 0, 0.00, 48000.00, '2026-11-15 19:35:00', '2026-11-16 19:35:00', '2026-11-16 15:35:00', '2026-11-16 20:35:00', 'diambil', NULL),
(76, 'INV-20261116-001', 9, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-16 10:09:00', '2026-11-18 10:09:00', '2026-11-18 08:09:00', '2026-11-19 10:09:00', 'diambil', 'Baju kerja'),
(77, 'INV-20261116-002', 15, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-16 12:05:00', '2026-11-18 12:05:00', '2026-11-18 10:05:00', '2026-11-19 08:05:00', 'diambil', NULL),
(78, 'INV-20261116-003', 6, 3, 2, 4.00, 9000.00, 1, 0.00, 36000.00, '2026-11-16 18:03:00', '2026-11-17 18:03:00', '2026-11-17 14:03:00', '2026-11-18 01:03:00', 'diambil', NULL),
(79, 'INV-20261116-004', 16, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-16 20:36:00', '2026-11-18 20:36:00', '2026-11-18 15:36:00', '2026-11-19 14:36:00', 'diambil', 'Titip tetangga kalau tutup'),
(80, 'INV-20261117-001', 2, 2, 4, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-17 10:04:00', '2026-11-19 10:04:00', '2026-11-19 07:04:00', '2026-11-19 23:04:00', 'diambil', NULL),
(81, 'INV-20261117-002', 10, 3, 4, 2.00, 6000.00, 0, 0.00, 12000.00, '2026-11-17 12:52:00', '2026-11-18 12:52:00', '2026-11-18 08:52:00', '2026-11-19 09:52:00', 'diambil', 'Pisahkan pakaian putih'),
(82, 'INV-20261117-003', 1, 5, 4, 3.00, 5000.00, 0, 0.00, 15000.00, '2026-11-17 16:14:00', '2026-11-20 16:14:00', '2026-11-20 14:14:00', '2026-11-21 07:14:00', 'diambil', 'Baju kerja'),
(83, 'INV-20261117-004', 6, 5, 4, 6.00, 5000.00, 0, 0.00, 30000.00, '2026-11-17 18:09:00', '2026-11-20 18:09:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan'),
(84, 'INV-20261118-001', 6, 2, 4, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-18 09:54:00', '2026-11-20 09:54:00', '2026-11-20 04:54:00', NULL, 'selesai', NULL),
(85, 'INV-20261118-002', 12, 2, 4, 6.00, 12000.00, 1, 0.00, 72000.00, '2026-11-18 13:42:00', '2026-11-19 13:42:00', '2026-11-19 12:42:00', '2026-11-20 11:42:00', 'diambil', 'Baju kerja'),
(86, 'INV-20261118-003', 13, 3, 2, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-18 14:21:00', '2026-11-19 14:21:00', '2026-11-19 11:21:00', '2026-11-20 06:21:00', 'diambil', NULL),
(87, 'INV-20261118-004', 17, 2, 4, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-18 15:22:00', '2026-11-20 15:22:00', '2026-11-20 13:22:00', '2026-11-21 00:22:00', 'diambil', 'Baju kerja'),
(88, 'INV-20261119-001', 11, 3, 2, 6.00, 6000.00, 0, 0.00, 36000.00, '2026-11-19 09:29:00', '2026-11-20 09:29:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan'),
(89, 'INV-20261119-003', 9, 3, 2, 3.00, 9000.00, 1, 0.00, 27000.00, '2026-11-19 09:41:00', '2026-11-20 09:41:00', '2026-11-20 03:41:00', '2026-11-20 09:41:00', 'diambil', NULL),
(90, 'INV-20261119-004', 18, 2, 4, 5.00, 12000.00, 1, 0.00, 60000.00, '2026-11-19 10:31:00', '2026-11-20 10:31:00', '2026-11-20 04:31:00', '2026-11-20 21:31:00', 'diambil', NULL),
(91, 'INV-20261120-002', 7, 5, 4, 4.00, 5000.00, 0, 0.00, 20000.00, '2026-11-20 13:55:00', '2026-11-23 13:55:00', '2026-11-23 09:55:00', '2026-11-23 12:55:00', 'diambil', 'Pisahkan pakaian putih'),
(92, 'INV-20261120-003', 14, 2, 4, 6.00, 8000.00, 0, 0.00, 48000.00, '2026-11-20 15:59:00', '2026-11-22 15:59:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan'),
(93, 'INV-20261120-004', 17, 5, 2, 8.00, 8000.00, 1, 0.00, 64000.00, '2026-11-20 16:24:00', '2026-11-21 16:24:00', '2026-11-21 12:24:00', '2026-11-21 17:24:00', 'diambil', 'Baju kerja'),
(94, 'INV-20261120-005', 5, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-20 16:48:00', '2026-11-22 16:48:00', '2026-11-22 13:48:00', '2026-11-23 01:48:00', 'diambil', 'Seragam sekolah'),
(95, 'INV-20261121-001', 17, 4, 2, 1.00, 45000.00, 1, 0.00, 45000.00, '2026-11-21 13:40:00', '2026-11-23 13:40:00', '2026-11-23 10:40:00', '2026-11-23 19:40:00', 'diambil', 'Ambil sore'),
(96, 'INV-20261121-002', 4, 2, 2, 7.00, 8000.00, 0, 5000.00, 51000.00, '2026-11-21 13:54:00', '2026-11-23 13:54:00', '2026-11-23 10:54:00', '2026-11-23 23:54:00', 'diambil', 'Pisahkan pakaian putih'),
(97, 'INV-20261121-004', 6, 2, 4, 7.00, 12000.00, 1, 0.00, 84000.00, '2026-11-21 16:24:00', '2026-11-22 16:24:00', '2026-11-22 11:24:00', '2026-11-22 17:24:00', 'diambil', NULL),
(98, 'INV-20261121-005', 1, 4, 4, 1.00, 35000.00, 0, 0.00, 35000.00, '2026-11-21 18:54:00', '2026-11-24 18:54:00', '2026-11-24 17:54:00', '2026-11-25 09:54:00', 'diambil', 'Pisahkan pakaian putih'),
(99, 'INV-20261122-001', 9, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-22 12:12:00', '2026-11-24 12:12:00', '2026-11-24 11:12:00', '2026-11-25 10:12:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(100, 'INV-20261122-002', 17, 4, 2, 2.00, 35000.00, 0, 0.00, 70000.00, '2026-11-22 12:29:00', '2026-11-25 12:29:00', '2026-11-25 10:29:00', '2026-11-26 08:29:00', 'diambil', NULL),
(101, 'INV-20261122-003', 2, 2, 2, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-22 14:44:00', '2026-11-24 14:44:00', '2026-11-24 13:44:00', '2026-11-25 00:44:00', 'diambil', 'Pisahkan pakaian putih'),
(102, 'INV-20261122-004', 5, 1, 2, 4.00, 2000.00, 0, 0.00, 8000.00, '2026-11-22 14:54:00', '2026-11-25 14:54:00', '2026-11-25 11:54:00', '2026-11-25 18:54:00', 'diambil', NULL),
(103, 'INV-20261122-005', 11, 1, 4, 3.00, 2000.00, 0, 0.00, 6000.00, '2026-11-22 15:06:00', '2026-11-25 15:06:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan'),
(104, 'INV-20261123-001', 14, 5, 4, 4.00, 5000.00, 0, 0.00, 20000.00, '2026-11-23 10:48:00', '2026-11-26 10:48:00', '2026-11-26 09:48:00', '2026-11-26 19:48:00', 'diambil', 'Baju kerja'),
(105, 'INV-20261123-002', 10, 3, 2, 8.00, 6000.00, 0, 0.00, 48000.00, '2026-11-23 11:55:00', '2026-11-24 11:55:00', '2026-11-24 09:55:00', '2026-11-25 02:55:00', 'diambil', NULL),
(106, 'INV-20261123-003', 9, 3, 4, 4.00, 6000.00, 0, 0.00, 24000.00, '2026-11-23 18:46:00', '2026-11-24 18:46:00', '2026-11-24 12:46:00', '2026-11-25 03:46:00', 'diambil', NULL),
(107, 'INV-20261124-001', 14, 3, 4, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-24 09:15:00', '2026-11-25 09:15:00', '2026-11-25 05:15:00', NULL, 'selesai', 'Ambil sore'),
(108, 'INV-20261124-002', 15, 3, 4, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-24 15:07:00', '2026-11-25 15:07:00', '2026-11-25 12:07:00', NULL, 'selesai', 'Pisahkan pakaian putih'),
(109, 'INV-20261124-003', 7, 2, 2, 6.00, 8000.00, 0, 0.00, 48000.00, '2026-11-24 16:08:00', '2026-11-26 16:08:00', '2026-11-26 10:08:00', '2026-11-26 23:08:00', 'diambil', 'Baju kerja'),
(110, 'INV-20261125-001', 1, 2, 4, 10.00, 8000.00, 0, 0.00, 80000.00, '2026-11-25 08:25:00', '2026-11-27 08:25:00', '2026-11-27 03:25:00', '2026-11-27 11:25:00', 'diambil', 'Seragam sekolah'),
(111, 'INV-20261125-002', 5, 1, 2, 3.00, 2000.00, 0, 0.00, 6000.00, '2026-11-25 09:54:00', '2026-11-28 09:54:00', NULL, NULL, 'batal', 'Dibatalkan pelanggan'),
(112, 'INV-20261125-003', 5, 3, 4, 3.00, 6000.00, 0, 0.00, 18000.00, '2026-11-25 12:12:00', '2026-11-26 12:12:00', '2026-11-26 10:12:00', '2026-11-26 12:12:00', 'diambil', 'Pisahkan pakaian putih'),
(113, 'INV-20261125-004', 12, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-25 15:05:00', '2026-11-27 15:05:00', '2026-11-27 14:05:00', '2026-11-28 15:05:00', 'diambil', NULL),
(114, 'INV-20261125-005', 4, 3, 4, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-25 18:13:00', '2026-11-26 18:13:00', '2026-11-26 12:13:00', '2026-11-27 06:13:00', 'diambil', NULL),
(115, 'INV-20261126-001', 15, 2, 2, 5.00, 12000.00, 1, 5000.00, 55000.00, '2026-11-26 14:27:00', '2026-11-27 14:27:00', '2026-11-27 08:27:00', '2026-11-28 04:27:00', 'diambil', 'Baju kerja'),
(116, 'INV-20261126-002', 20, 3, 4, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-26 15:45:00', '2026-11-27 15:45:00', '2026-11-27 09:45:00', '2026-11-27 14:45:00', 'diambil', 'Sprei dan sarung bantal'),
(117, 'INV-20261126-003', 7, 2, 4, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-26 15:54:00', '2026-11-28 15:54:00', '2026-11-28 11:54:00', '2026-11-29 02:54:00', 'diambil', 'Ambil sore'),
(118, 'INV-20261126-004', 9, 2, 2, 7.00, 12000.00, 1, 5000.00, 79000.00, '2026-11-26 18:06:00', '2026-11-27 18:06:00', '2026-11-27 17:06:00', '2026-11-28 08:06:00', 'diambil', NULL),
(119, 'INV-20261127-001', 4, 2, 4, 8.00, 8000.00, 0, 0.00, 64000.00, '2026-11-27 08:37:00', '2026-11-29 08:37:00', '2026-11-29 07:37:00', NULL, 'selesai', 'Seragam sekolah'),
(120, 'INV-20261127-002', 4, 3, 4, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-27 10:35:00', '2026-11-28 10:35:00', '2026-11-28 09:35:00', '2026-11-28 22:35:00', 'diambil', 'Baju kerja'),
(121, 'INV-20261127-003', 14, 4, 2, 2.00, 35000.00, 0, 0.00, 70000.00, '2026-11-27 13:42:00', '2026-11-30 13:42:00', '2026-11-30 12:42:00', '2026-12-01 09:42:00', 'diambil', 'Sprei dan sarung bantal'),
(122, 'INV-20261127-004', 6, 2, 4, 7.00, 8000.00, 0, 0.00, 56000.00, '2026-11-27 16:35:00', '2026-11-29 16:35:00', '2026-11-29 14:35:00', '2026-11-30 10:35:00', 'diambil', 'Sprei dan sarung bantal'),
(123, 'INV-20261128-001', 11, 2, 2, 4.00, 8000.00, 0, 0.00, 32000.00, '2026-11-28 08:05:00', '2026-11-30 08:05:00', '2026-11-30 03:05:00', NULL, 'selesai', NULL),
(124, 'INV-20261128-002', 5, 2, 4, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-28 11:24:00', '2026-11-30 11:24:00', '2026-11-30 05:24:00', '2026-11-30 20:24:00', 'diambil', 'Lipat rapi'),
(125, 'INV-20261128-003', 17, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-28 14:29:00', '2026-11-30 14:29:00', '2026-11-30 10:29:00', '2026-12-01 04:29:00', 'diambil', 'Sprei dan sarung bantal'),
(126, 'INV-20261128-004', 20, 2, 4, 8.00, 8000.00, 0, 0.00, 64000.00, '2026-11-28 19:33:00', '2026-11-30 19:33:00', '2026-11-30 16:33:00', NULL, 'selesai', NULL),
(127, 'INV-20261129-001', 8, 3, 4, 6.00, 6000.00, 0, 0.00, 36000.00, '2026-11-29 10:24:00', '2026-11-30 10:24:00', '2026-11-30 04:24:00', '2026-11-30 07:24:00', 'diambil', 'Jangan pakai pewangi terlalu banyak'),
(128, 'INV-20261129-002', 19, 2, 4, 5.00, 8000.00, 0, 0.00, 40000.00, '2026-11-29 14:11:00', '2026-12-01 14:11:00', '2026-12-01 10:11:00', '2026-12-01 12:11:00', 'diambil', 'Pisahkan pakaian putih'),
(129, 'INV-20261129-003', 12, 2, 2, 3.00, 8000.00, 0, 0.00, 24000.00, '2026-11-29 15:47:00', '2026-12-01 15:47:00', '2026-12-01 10:47:00', NULL, 'selesai', NULL),
(130, 'INV-20261129-004', 11, 2, 4, 2.00, 8000.00, 0, 0.00, 16000.00, '2026-11-29 16:45:00', '2026-12-01 16:45:00', '2026-12-01 11:45:00', NULL, 'selesai', 'Titip tetangga kalau tutup'),
(131, 'INV-20261130-001', 5, 2, 4, 3.00, 12000.00, 1, 0.00, 36000.00, '2026-11-30 13:22:00', '2026-12-01 13:22:00', '2026-12-01 12:22:00', NULL, 'selesai', 'Titip tetangga kalau tutup'),
(132, 'INV-20261130-002', 16, 3, 2, 5.00, 6000.00, 0, 0.00, 30000.00, '2026-11-30 18:52:00', '2026-12-01 18:52:00', '2026-12-01 13:52:00', NULL, 'selesai', 'Seragam sekolah'),
(133, 'INV-20261130-003', 11, 2, 4, 4.00, 12000.00, 1, 0.00, 48000.00, '2026-11-30 19:52:00', '2026-12-01 19:52:00', '2026-12-01 16:52:00', '2026-12-02 12:52:00', 'diambil', NULL),
(134, 'INV-20261203-001', 21, 3, 4, 6.00, 6000.00, 0, 0.00, 36000.00, '2026-12-03 10:15:00', '2026-12-04 10:15:00', '2026-12-04 08:30:00', NULL, 'selesai', 'DP 20rb, pelunasan saat ambil');

-- --------------------------------------------------------

--
-- Table structure for table `transaksi_wa`
--

CREATE TABLE `transaksi_wa` (
  `id_wa` int(10) UNSIGNED NOT NULL,
  `id_transaksi` int(10) UNSIGNED NOT NULL,
  `id_user` int(10) UNSIGNED DEFAULT NULL COMMENT 'user/kasir yang memicu atau mengirim WA',
  `no_tujuan` varchar(20) DEFAULT NULL COMMENT 'snapshot nomor HP tujuan saat dikirim',
  `jenis_pesan` enum('nota_masuk','selesai_diambil','pengingat_bayar','lainnya') NOT NULL DEFAULT 'nota_masuk',
  `status_wa_lama` enum('belum','terkirim','tanpa_wa') NOT NULL DEFAULT 'belum',
  `tanggal_kirim` datetime DEFAULT NULL COMMENT 'waktu terkirim / dibuka link wa.me',
  `pesan_ringkas` varchar(255) DEFAULT NULL COMMENT 'catatan atau cuplikan pesan',
  `catatan_error` varchar(255) DEFAULT NULL COMMENT 'keterangan gagal jika ada',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `transaksi_wa`
--

INSERT INTO `transaksi_wa` (`id_wa`, `id_transaksi`, `id_user`, `no_tujuan`, `jenis_pesan`, `status_wa_lama`, `tanggal_kirim`, `pesan_ringkas`, `catatan_error`, `created_at`, `updated_at`) VALUES
(1, 1, 1, '085712340001', 'nota_masuk', 'terkirim', '2026-11-20 09:18:00', 'Nota INV-20261120-001 (5 kg Cuci selimut) Rp35.000 diterima.', NULL, '2026-11-20 02:18:00', '2026-11-20 02:18:00'),
(2, 1, 1, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-22 14:05:00', 'Cucian INV-20261120-001 sudah selesai dan siap diambil.', NULL, '2026-11-22 07:05:00', '2026-11-22 07:05:00'),
(3, 2, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-19 10:03:00', 'Nota INV-20261119-002 (6 kg Cuci + Setrika) Rp48.000 diterima.', NULL, '2026-11-19 03:03:00', '2026-11-19 03:03:00'),
(4, 2, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-21 10:15:00', 'Info pengambilan untuk nota INV-20261119-002.', NULL, '2026-11-21 03:15:00', '2026-11-21 03:15:00'),
(5, 3, 2, '085712340003', 'nota_masuk', 'terkirim', '2026-11-21 14:23:00', 'Nota INV-20261121-003 (2 pcs Bedcover Besar) Rp70.000 diterima.', NULL, '2026-11-21 07:23:00', '2026-11-21 07:23:00'),
(6, 3, 2, '085712340003', 'selesai_diambil', 'terkirim', '2026-11-24 14:05:00', 'Pesanan INV-20261121-003 telah selesai diproses.', NULL, '2026-11-24 07:05:00', '2026-11-24 07:05:00'),
(7, 4, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-23 09:33:00', 'Nota INV-20261123-004 (4 kg Cuci + Setrika) Rp32.000 sedang diproses.', NULL, '2026-11-23 02:33:00', '2026-11-23 02:33:00'),
(8, 5, 2, '085712340003', 'nota_masuk', 'terkirim', '2026-11-24 08:18:00', 'Nota INV-20261124-005 (3 kg Cuci Kering) Rp18.000 sedang diproses.', NULL, '2026-11-24 01:18:00', '2026-11-24 01:18:00'),
(9, 6, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-24 11:03:00', 'Nota INV-20261124-006 Express (1 pcs Bedcover Besar) Rp45.000 diterima.', NULL, '2026-11-24 04:03:00', '2026-11-24 04:03:00'),
(10, 6, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-26 09:05:00', 'Cucian Express INV-20261124-006 sudah selesai.', NULL, '2026-11-26 02:05:00', '2026-11-26 02:05:00'),
(11, 7, 2, '085648112202', 'nota_masuk', 'terkirim', '2026-10-04 09:04:00', 'Nota INV-20261004-001 (6 kg Cuci selimut) Rp42.000 diterima.', NULL, '2026-10-04 02:04:00', '2026-10-04 02:04:00'),
(12, 7, 2, '085648112202', 'selesai_diambil', 'terkirim', '2026-10-06 11:35:00', 'Cucian INV-20261004-001 selesai, silakan diambil.', NULL, '2026-10-06 04:35:00', '2026-10-06 04:35:00'),
(13, 8, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-10-09 10:22:00', 'Nota INV-20261009-001 Express Rp55.000 (diskon Rp5.000) diterima.', NULL, '2026-10-09 03:22:00', '2026-10-09 03:22:00'),
(14, 8, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-10-10 16:05:00', 'Cucian INV-20261009-001 sudah selesai.', NULL, '2026-10-10 09:05:00', '2026-10-10 09:05:00'),
(15, 9, 2, '085850223344', 'nota_masuk', 'terkirim', '2026-10-15 14:13:00', 'Nota INV-20261015-001 Rp70.000 (DP Rp35.000) diterima.', NULL, '2026-10-15 07:13:00', '2026-10-15 07:13:00'),
(16, 9, 2, '085850223344', 'pengingat_bayar', 'terkirim', '2026-10-17 15:25:00', 'Cucian INV-20261015-001 selesai. Sisa pembayaran Rp35.000 saat ambil.', NULL, '2026-10-17 08:25:00', '2026-10-17 08:25:00'),
(17, 10, 2, '081231998877', 'nota_masuk', 'terkirim', '2026-10-22 11:03:00', 'Nota INV-20261022-001 Rp24.000 (bayar saat ambil) diterima.', NULL, '2026-10-22 04:03:00', '2026-10-22 04:03:00'),
(18, 10, 2, '081231998877', 'pengingat_bayar', 'terkirim', '2026-10-23 11:20:00', 'Pesanan INV-20261022-001 selesai, tagihan Rp24.000.', NULL, '2026-10-23 04:20:00', '2026-10-23 04:20:00'),
(19, 11, 2, '085712340003', 'lainnya', 'belum', NULL, 'Transaksi INV-20261027-001 dibatalkan pelanggan sebelum cuci.', NULL, '2026-10-27 08:05:00', '2026-10-27 08:05:00'),
(20, 12, 2, '085712340001', 'nota_masuk', 'terkirim', '2026-11-01 09:33:00', 'Nota INV-20261101-001 (5 kg Cuci Kering) Rp30.000 diterima.', NULL, '2026-11-01 02:33:00', '2026-11-01 02:33:00'),
(21, 12, 2, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-02 11:05:00', 'Cucian INV-20261101-001 sudah selesai.', NULL, '2026-11-02 04:05:00', '2026-11-02 04:05:00'),
(22, 13, 4, '085712340004', 'nota_masuk', 'terkirim', '2026-11-01 08:50:00', 'Nota INV-20261101-002 Express Rp60.000 diterima.', NULL, '2026-11-01 01:50:00', '2026-11-01 01:50:00'),
(23, 13, 4, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-02 07:50:00', 'Cucian INV-20261101-002 selesai.', NULL, '2026-11-02 00:50:00', '2026-11-02 00:50:00'),
(24, 14, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-01 12:18:00', 'Nota INV-20261101-003 Rp48.000 diterima.', NULL, '2026-11-01 05:18:00', '2026-11-01 05:18:00'),
(25, 14, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-03 10:20:00', 'Cucian INV-20261101-003 sudah selesai.', NULL, '2026-11-03 03:20:00', '2026-11-03 03:20:00'),
(26, 15, 4, '085850223344', 'nota_masuk', 'terkirim', '2026-11-01 18:10:00', 'Nota INV-20261101-004 Rp32.000 diterima.', NULL, '2026-11-01 11:10:00', '2026-11-01 11:10:00'),
(27, 15, 4, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-03 15:10:00', 'Cucian INV-20261101-004 selesai.', NULL, '2026-11-03 08:10:00', '2026-11-03 08:10:00'),
(28, 16, 4, '085712340004', 'nota_masuk', 'terkirim', '2026-11-02 13:39:00', 'Nota INV-20261102-001 Express Rp9.000 diterima.', NULL, '2026-11-02 06:39:00', '2026-11-02 06:39:00'),
(29, 16, 4, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-04 12:40:00', 'Cucian INV-20261102-001 selesai.', NULL, '2026-11-04 05:40:00', '2026-11-04 05:40:00'),
(30, 17, 2, '085850223344', 'nota_masuk', 'terkirim', '2026-11-02 14:08:00', 'Nota INV-20261102-002 Rp40.000 diterima.', NULL, '2026-11-02 07:08:00', '2026-11-02 07:08:00'),
(31, 17, 2, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-04 08:10:00', 'Cucian INV-20261102-002 selesai.', NULL, '2026-11-04 01:10:00', '2026-11-04 01:10:00'),
(32, 18, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-02 16:21:00', 'Nota INV-20261102-003 (10 kg) Rp80.000 diterima.', NULL, '2026-11-02 09:21:00', '2026-11-02 09:21:00'),
(33, 18, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-04 10:25:00', 'Cucian INV-20261102-003 selesai.', NULL, '2026-11-04 03:25:00', '2026-11-04 03:25:00'),
(34, 19, 2, '085712340001', 'nota_masuk', 'terkirim', '2026-11-02 18:42:00', 'Nota INV-20261102-004 Rp4.000 diterima.', NULL, '2026-11-02 11:42:00', '2026-11-02 11:42:00'),
(35, 19, 2, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-05 13:45:00', 'Cucian INV-20261102-004 selesai dan siap diambil.', NULL, '2026-11-05 06:45:00', '2026-11-05 06:45:00'),
(36, 20, 4, '081234998802', 'nota_masuk', 'terkirim', '2026-11-03 10:18:00', 'Nota INV-20261103-001 Rp24.000 diterima.', NULL, '2026-11-03 03:18:00', '2026-11-03 03:18:00'),
(37, 20, 4, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-04 07:20:00', 'Cucian INV-20261103-001 selesai.', NULL, '2026-11-04 00:20:00', '2026-11-04 00:20:00'),
(38, 21, 4, '085712340002', 'nota_masuk', 'terkirim', '2026-11-03 10:19:00', 'Nota INV-20261103-002 Express Rp60.000 diterima.', NULL, '2026-11-03 03:19:00', '2026-11-03 03:19:00'),
(39, 21, 4, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-04 05:20:00', 'Cucian INV-20261103-002 selesai.', NULL, '2026-11-03 22:20:00', '2026-11-03 22:20:00'),
(40, 22, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-03 15:28:00', 'Nota INV-20261103-003 Rp18.000 diterima.', NULL, '2026-11-03 08:28:00', '2026-11-03 08:28:00'),
(41, 22, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-04 14:30:00', 'Cucian INV-20261103-003 selesai.', NULL, '2026-11-04 07:30:00', '2026-11-04 07:30:00'),
(42, 23, 4, '085648112202', 'nota_masuk', 'terkirim', '2026-11-03 18:32:00', 'Nota INV-20261103-004 Rp20.000 diterima.', NULL, '2026-11-03 11:32:00', '2026-11-03 11:32:00'),
(43, 23, 4, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-06 12:35:00', 'Cucian INV-20261103-004 selesai.', NULL, '2026-11-06 05:35:00', '2026-11-06 05:35:00'),
(44, 24, 2, '085712340001', 'nota_masuk', 'terkirim', '2026-11-04 08:41:00', 'Nota INV-20261104-001 (10 kg) Rp80.000 diterima.', NULL, '2026-11-04 01:41:00', '2026-11-04 01:41:00'),
(45, 24, 2, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-06 06:45:00', 'Cucian INV-20261104-001 selesai.', NULL, '2026-11-05 23:45:00', '2026-11-05 23:45:00'),
(46, 25, 4, '081234998802', 'nota_masuk', 'terkirim', '2026-11-04 13:34:00', 'Nota INV-20261104-002 Express Rp12.000 diterima.', NULL, '2026-11-04 06:34:00', '2026-11-04 06:34:00'),
(47, 25, 4, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-06 10:35:00', 'Cucian INV-20261104-002 selesai.', NULL, '2026-11-06 03:35:00', '2026-11-06 03:35:00'),
(48, 26, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-04 16:52:00', 'Nota INV-20261104-003 Rp10.000 diterima.', NULL, '2026-11-04 09:52:00', '2026-11-04 09:52:00'),
(49, 26, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-07 11:55:00', 'Cucian INV-20261104-003 selesai.', NULL, '2026-11-07 04:55:00', '2026-11-07 04:55:00'),
(50, 27, 2, '085851223303', 'nota_masuk', 'terkirim', '2026-11-04 17:01:00', 'Nota INV-20261104-004 Rp12.000 diterima.', NULL, '2026-11-04 10:01:00', '2026-11-04 10:01:00'),
(51, 27, 2, '085851223303', 'selesai_diambil', 'terkirim', '2026-11-05 16:05:00', 'Cucian INV-20261104-004 selesai.', NULL, '2026-11-05 09:05:00', '2026-11-05 09:05:00'),
(52, 28, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-04 20:13:00', 'Nota INV-20261104-005 Rp24.000 diterima.', NULL, '2026-11-04 13:13:00', '2026-11-04 13:13:00'),
(53, 28, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-05 14:15:00', 'Cucian INV-20261104-005 selesai.', NULL, '2026-11-05 07:15:00', '2026-11-05 07:15:00'),
(54, 29, 2, '085731009901', 'nota_masuk', 'terkirim', '2026-11-05 09:45:00', 'Nota INV-20261105-001 Express Rp90.000 diterima.', NULL, '2026-11-05 02:45:00', '2026-11-05 02:45:00'),
(55, 29, 2, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-07 03:50:00', 'Cucian INV-20261105-001 selesai.', NULL, '2026-11-06 20:50:00', '2026-11-06 20:50:00'),
(56, 30, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-05 11:09:00', 'Nota INV-20261105-002 Express Rp27.000 diterima.', NULL, '2026-11-05 04:09:00', '2026-11-05 04:09:00'),
(57, 30, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-06 10:12:00', 'Cucian INV-20261105-002 selesai.', NULL, '2026-11-06 03:12:00', '2026-11-06 03:12:00'),
(58, 31, 4, '085712340001', 'nota_masuk', 'terkirim', '2026-11-05 14:25:00', 'Nota INV-20261105-003 Rp12.000 diterima.', NULL, '2026-11-05 07:25:00', '2026-11-05 07:25:00'),
(59, 31, 4, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-06 12:30:00', 'Cucian INV-20261105-003 selesai.', NULL, '2026-11-06 05:30:00', '2026-11-06 05:30:00'),
(60, 32, 4, '085712340001', 'nota_masuk', 'terkirim', '2026-11-05 14:29:00', 'Nota INV-20261105-004 Express Rp48.000 diterima.', NULL, '2026-11-05 07:29:00', '2026-11-05 07:29:00'),
(61, 32, 4, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-06 10:30:00', 'Cucian INV-20261105-004 selesai dan siap diambil.', NULL, '2026-11-06 03:30:00', '2026-11-06 03:30:00'),
(62, 33, 2, '085648112202', 'nota_masuk', 'terkirim', '2026-11-06 10:15:00', 'Nota INV-20261106-001 Express Rp55.000 diterima.', NULL, '2026-11-06 03:15:00', '2026-11-06 03:15:00'),
(63, 33, 2, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-07 09:20:00', 'Cucian INV-20261106-001 selesai.', NULL, '2026-11-07 02:20:00', '2026-11-07 02:20:00'),
(64, 34, 2, '081234998802', 'nota_masuk', 'terkirim', '2026-11-06 16:45:00', 'Nota INV-20261106-002 Rp40.000 diterima.', NULL, '2026-11-06 09:45:00', '2026-11-06 09:45:00'),
(65, 34, 2, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-08 14:50:00', 'Cucian INV-20261106-002 selesai.', NULL, '2026-11-08 07:50:00', '2026-11-08 07:50:00'),
(66, 35, 4, '085851223303', 'nota_masuk', 'terkirim', '2026-11-06 19:34:00', 'Nota INV-20261106-003 Rp24.000 diterima.', NULL, '2026-11-06 12:34:00', '2026-11-06 12:34:00'),
(67, 35, 4, '085851223303', 'selesai_diambil', 'terkirim', '2026-11-07 14:35:00', 'Cucian INV-20261106-003 selesai.', NULL, '2026-11-07 07:35:00', '2026-11-07 07:35:00'),
(68, 36, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-06 19:53:00', 'Nota INV-20261106-004 Rp32.000 diterima.', NULL, '2026-11-06 12:53:00', '2026-11-06 12:53:00'),
(69, 36, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-08 18:55:00', 'Cucian INV-20261106-004 selesai dan siap diambil.', NULL, '2026-11-08 11:55:00', '2026-11-08 11:55:00'),
(70, 37, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-07 09:37:00', 'Nota INV-20261107-001 Rp35.000 diterima.', NULL, '2026-11-07 02:37:00', '2026-11-07 02:37:00'),
(71, 37, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-10 03:40:00', 'Cucian INV-20261107-001 selesai.', NULL, '2026-11-09 20:40:00', '2026-11-09 20:40:00'),
(72, 38, 2, '081234998802', 'nota_masuk', 'terkirim', '2026-11-07 11:35:00', 'Nota INV-20261107-002 Rp24.000 diterima.', NULL, '2026-11-07 04:35:00', '2026-11-07 04:35:00'),
(73, 38, 2, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-09 09:35:00', 'Cucian INV-20261107-002 selesai.', NULL, '2026-11-09 02:35:00', '2026-11-09 02:35:00'),
(74, 39, 4, '085712340003', 'nota_masuk', 'terkirim', '2026-11-07 12:11:00', 'Nota INV-20261107-003 Rp40.000 diterima.', NULL, '2026-11-07 05:11:00', '2026-11-07 05:11:00'),
(75, 39, 4, '085712340003', 'selesai_diambil', 'terkirim', '2026-11-09 06:15:00', 'Cucian INV-20261107-003 selesai.', NULL, '2026-11-08 23:15:00', '2026-11-08 23:15:00'),
(76, 40, 2, '081231998877', 'nota_masuk', 'terkirim', '2026-11-07 13:59:00', 'Nota INV-20261107-004 Express Rp45.000 diterima.', NULL, '2026-11-07 06:59:00', '2026-11-07 06:59:00'),
(77, 40, 2, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-09 11:00:00', 'Cucian INV-20261107-004 selesai.', NULL, '2026-11-09 04:00:00', '2026-11-09 04:00:00'),
(78, 41, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-07 17:09:00', 'Nota INV-20261107-005 Rp56.000 diterima.', NULL, '2026-11-07 10:09:00', '2026-11-07 10:09:00'),
(79, 41, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-09 12:10:00', 'Cucian INV-20261107-005 selesai.', NULL, '2026-11-09 05:10:00', '2026-11-09 05:10:00'),
(80, 42, 2, '085850223344', 'nota_masuk', 'terkirim', '2026-11-08 09:00:00', 'Nota INV-20261108-001 Rp8.000 diterima.', NULL, '2026-11-08 02:00:00', '2026-11-08 02:00:00'),
(81, 42, 2, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-11 07:00:00', 'Cucian INV-20261108-001 selesai.', NULL, '2026-11-11 00:00:00', '2026-11-11 00:00:00'),
(82, 43, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-08 13:16:00', 'Nota INV-20261108-002 Rp32.000 diterima.', NULL, '2026-11-08 06:16:00', '2026-11-08 06:16:00'),
(83, 43, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-10 11:18:00', 'Cucian INV-20261108-002 selesai.', NULL, '2026-11-10 04:18:00', '2026-11-10 04:18:00'),
(84, 44, 2, '085645667705', 'nota_masuk', 'terkirim', '2026-11-08 18:09:00', 'Nota INV-20261108-003 Rp48.000 diterima.', NULL, '2026-11-08 11:09:00', '2026-11-08 11:09:00'),
(85, 44, 2, '085645667705', 'selesai_diambil', 'terkirim', '2026-11-10 14:10:00', 'Cucian INV-20261108-003 selesai.', NULL, '2026-11-10 07:10:00', '2026-11-10 07:10:00'),
(86, 45, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-08 18:18:00', 'Nota INV-20261108-004 Rp32.000 diterima.', NULL, '2026-11-08 11:18:00', '2026-11-08 11:18:00'),
(87, 45, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-10 15:20:00', 'Cucian INV-20261108-004 selesai.', NULL, '2026-11-10 08:20:00', '2026-11-10 08:20:00'),
(88, 46, 2, '085712340002', 'lainnya', 'belum', NULL, 'Transaksi INV-20261108-005 dibatalkan pelanggan.', NULL, '2026-11-08 14:00:00', '2026-11-08 14:00:00'),
(89, 47, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-09 08:09:00', 'Nota INV-20261109-001 Rp24.000 diterima.', NULL, '2026-11-09 01:09:00', '2026-11-09 01:09:00'),
(90, 47, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-10 05:10:00', 'Cucian INV-20261109-001 selesai.', NULL, '2026-11-09 22:10:00', '2026-11-09 22:10:00'),
(91, 48, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-09 13:49:00', 'Nota INV-20261109-002 Rp25.000 diterima.', NULL, '2026-11-09 06:49:00', '2026-11-09 06:49:00'),
(92, 48, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-12 12:50:00', 'Cucian INV-20261109-002 selesai.', NULL, '2026-11-12 05:50:00', '2026-11-12 05:50:00'),
(93, 49, 2, '085645667705', 'nota_masuk', 'terkirim', '2026-11-09 17:30:00', 'Nota INV-20261109-003 Express Rp48.000 (cicilan Rp24.000) diterima.', NULL, '2026-11-09 10:30:00', '2026-11-09 10:30:00'),
(94, 49, 2, '085645667705', 'pengingat_bayar', 'terkirim', '2026-11-10 15:35:00', 'Cucian INV-20261109-003 selesai. Sisa cicilan Rp24.000.', NULL, '2026-11-10 08:35:00', '2026-11-10 08:35:00'),
(95, 50, 4, '085748889907', 'nota_masuk', 'terkirim', '2026-11-09 20:23:00', 'Nota INV-20261109-004 Rp32.000 diterima.', NULL, '2026-11-09 13:23:00', '2026-11-09 13:23:00'),
(96, 50, 4, '085748889907', 'selesai_diambil', 'terkirim', '2026-11-11 14:25:00', 'Cucian INV-20261109-004 selesai.', NULL, '2026-11-11 07:25:00', '2026-11-11 07:25:00'),
(97, 51, 4, '081234998802', 'nota_masuk', 'terkirim', '2026-11-10 09:21:00', 'Nota INV-20261110-001 Rp12.000 (cicilan Rp6.000) diterima.', NULL, '2026-11-10 02:21:00', '2026-11-10 02:21:00'),
(98, 51, 4, '081234998802', 'pengingat_bayar', 'terkirim', '2026-11-11 07:25:00', 'Cucian INV-20261110-001 selesai. Sisa cicilan Rp6.000.', NULL, '2026-11-11 00:25:00', '2026-11-11 00:25:00'),
(99, 52, 2, '085712340003', 'nota_masuk', 'terkirim', '2026-11-10 10:45:00', 'Nota INV-20261110-002 Rp32.000 diterima.', NULL, '2026-11-10 03:45:00', '2026-11-10 03:45:00'),
(100, 52, 2, '085712340003', 'selesai_diambil', 'terkirim', '2026-11-12 09:45:00', 'Cucian INV-20261110-002 selesai.', NULL, '2026-11-12 02:45:00', '2026-11-12 02:45:00'),
(101, 53, 2, '085645667705', 'nota_masuk', 'terkirim', '2026-11-10 20:50:00', 'Nota INV-20261110-003 Rp18.000 diterima.', NULL, '2026-11-10 13:50:00', '2026-11-10 13:50:00'),
(102, 53, 2, '085645667705', 'selesai_diambil', 'terkirim', '2026-11-11 19:50:00', 'Cucian INV-20261110-003 selesai.', NULL, '2026-11-11 12:50:00', '2026-11-11 12:50:00'),
(103, 54, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-10 21:00:00', 'Nota INV-20261110-004 Rp32.000 diterima.', NULL, '2026-11-10 14:00:00', '2026-11-10 14:00:00'),
(104, 54, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-12 19:00:00', 'Cucian INV-20261110-004 selesai.', NULL, '2026-11-12 12:00:00', '2026-11-12 12:00:00'),
(105, 55, 2, '081234998802', 'nota_masuk', 'terkirim', '2026-11-11 13:51:00', 'Nota INV-20261111-001 Rp32.000 diterima.', NULL, '2026-11-11 06:51:00', '2026-11-11 06:51:00'),
(106, 55, 2, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-13 09:50:00', 'Cucian INV-20261111-001 selesai.', NULL, '2026-11-13 02:50:00', '2026-11-13 02:50:00'),
(107, 56, 2, '085648112202', 'nota_masuk', 'terkirim', '2026-11-11 15:42:00', 'Nota INV-20261111-002 Rp10.000 diterima.', NULL, '2026-11-11 08:42:00', '2026-11-11 08:42:00'),
(108, 56, 2, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-14 14:45:00', 'Cucian INV-20261111-002 selesai.', NULL, '2026-11-14 07:45:00', '2026-11-14 07:45:00'),
(109, 57, 4, '081234998802', 'nota_masuk', 'terkirim', '2026-11-11 16:41:00', 'Nota INV-20261111-003 Express Rp48.000 diterima.', NULL, '2026-11-11 09:41:00', '2026-11-11 09:41:00'),
(110, 57, 4, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-12 14:40:00', 'Cucian INV-20261111-003 selesai.', NULL, '2026-11-12 07:40:00', '2026-11-12 07:40:00'),
(111, 58, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-11 20:00:00', 'Nota INV-20261111-004 Rp70.000 diterima.', NULL, '2026-11-11 13:00:00', '2026-11-11 13:00:00'),
(112, 58, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-14 15:00:00', 'Cucian INV-20261111-004 selesai.', NULL, '2026-11-14 08:00:00', '2026-11-14 08:00:00'),
(113, 59, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-12 14:37:00', 'Nota INV-20261112-001 Rp24.000 diterima.', NULL, '2026-11-12 07:37:00', '2026-11-12 07:37:00'),
(114, 59, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-13 08:40:00', 'Cucian INV-20261112-001 selesai.', NULL, '2026-11-13 01:40:00', '2026-11-13 01:40:00'),
(115, 60, 2, '081357990008', 'nota_masuk', 'terkirim', '2026-11-12 14:57:00', 'Nota INV-20261112-002 Rp16.000 diterima.', NULL, '2026-11-12 07:57:00', '2026-11-12 07:57:00'),
(116, 60, 2, '081357990008', 'selesai_diambil', 'terkirim', '2026-11-14 10:00:00', 'Cucian INV-20261112-002 selesai.', NULL, '2026-11-14 03:00:00', '2026-11-14 03:00:00'),
(117, 61, 2, '085731009901', 'nota_masuk', 'terkirim', '2026-11-12 16:54:00', 'Nota INV-20261112-003 Rp32.000 diterima.', NULL, '2026-11-12 09:54:00', '2026-11-12 09:54:00'),
(118, 61, 2, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-14 13:55:00', 'Cucian INV-20261112-003 selesai.', NULL, '2026-11-14 06:55:00', '2026-11-14 06:55:00'),
(119, 62, 4, '085712340002', 'nota_masuk', 'terkirim', '2026-11-12 18:00:00', 'Nota INV-20261112-004 Rp12.000 (cicilan Rp6.000) diterima.', NULL, '2026-11-12 11:00:00', '2026-11-12 11:00:00'),
(120, 62, 4, '085712340002', 'pengingat_bayar', 'terkirim', '2026-11-13 16:05:00', 'Cucian INV-20261112-004 selesai. Sisa cicilan Rp6.000.', NULL, '2026-11-13 09:05:00', '2026-11-13 09:05:00'),
(121, 63, 4, '085712340001', 'nota_masuk', 'terkirim', '2026-11-12 19:50:00', 'Nota INV-20261112-005 Rp6.000 diterima.', NULL, '2026-11-12 12:50:00', '2026-11-12 12:50:00'),
(122, 63, 4, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-15 17:50:00', 'Cucian INV-20261112-005 selesai.', NULL, '2026-11-15 10:50:00', '2026-11-15 10:50:00'),
(123, 64, 4, '085851223303', 'nota_masuk', 'terkirim', '2026-11-13 10:41:00', 'Nota INV-20261113-001 Rp30.000 diterima.', NULL, '2026-11-13 03:41:00', '2026-11-13 03:41:00'),
(124, 64, 4, '085851223303', 'selesai_diambil', 'terkirim', '2026-11-16 07:45:00', 'Cucian INV-20261113-001 selesai.', NULL, '2026-11-16 00:45:00', '2026-11-16 00:45:00'),
(125, 65, 2, '081357990008', 'nota_masuk', 'terkirim', '2026-11-13 11:32:00', 'Nota INV-20261113-002 Rp25.000 diterima.', NULL, '2026-11-13 04:32:00', '2026-11-13 04:32:00'),
(126, 65, 2, '081357990008', 'selesai_diambil', 'terkirim', '2026-11-16 05:35:00', 'Cucian INV-20261113-002 selesai.', NULL, '2026-11-15 22:35:00', '2026-11-15 22:35:00'),
(127, 66, 2, '085851223303', 'nota_masuk', 'terkirim', '2026-11-13 19:19:00', 'Nota INV-20261113-003 Rp10.000 diterima.', NULL, '2026-11-13 12:19:00', '2026-11-13 12:19:00'),
(128, 66, 2, '085851223303', 'selesai_diambil', 'terkirim', '2026-11-16 14:20:00', 'Cucian INV-20261113-003 selesai.', NULL, '2026-11-16 07:20:00', '2026-11-16 07:20:00'),
(129, 67, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-13 20:26:00', 'Nota INV-20261113-004 Express Rp135.000 diterima.', NULL, '2026-11-13 13:26:00', '2026-11-13 13:26:00'),
(130, 67, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-15 14:30:00', 'Cucian INV-20261113-004 selesai.', NULL, '2026-11-15 07:30:00', '2026-11-15 07:30:00'),
(131, 68, 2, '081234998802', 'nota_masuk', 'terkirim', '2026-11-14 14:55:00', 'Nota INV-20261114-001 (8 kg) Rp64.000 diterima.', NULL, '2026-11-14 07:55:00', '2026-11-14 07:55:00'),
(132, 68, 2, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-16 10:55:00', 'Cucian INV-20261114-001 selesai.', NULL, '2026-11-16 03:55:00', '2026-11-16 03:55:00'),
(133, 69, 4, '085812341109', 'nota_masuk', 'terkirim', '2026-11-14 15:32:00', 'Nota INV-20261114-002 Rp35.000 diterima.', NULL, '2026-11-14 08:32:00', '2026-11-14 08:32:00'),
(134, 69, 4, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-17 12:35:00', 'Cucian INV-20261114-002 selesai.', NULL, '2026-11-17 05:35:00', '2026-11-17 05:35:00'),
(135, 70, 2, '085712340001', 'nota_masuk', 'terkirim', '2026-11-14 16:52:00', 'Nota INV-20261114-003 Rp18.000 diterima.', NULL, '2026-11-14 09:52:00', '2026-11-14 09:52:00'),
(136, 70, 2, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-15 11:55:00', 'Cucian INV-20261114-003 selesai.', NULL, '2026-11-15 04:55:00', '2026-11-15 04:55:00'),
(137, 71, 4, '085812341109', 'nota_masuk', 'terkirim', '2026-11-14 19:40:00', 'Nota INV-20261114-004 Express Rp36.000 diterima.', NULL, '2026-11-14 12:40:00', '2026-11-14 12:40:00'),
(138, 71, 4, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-15 17:40:00', 'Cucian INV-20261114-004 selesai.', NULL, '2026-11-15 10:40:00', '2026-11-15 10:40:00'),
(139, 72, 2, '081234998802', 'nota_masuk', 'terkirim', '2026-11-15 13:25:00', 'Nota INV-20261115-001 Rp40.000 diterima.', NULL, '2026-11-15 06:25:00', '2026-11-15 06:25:00'),
(140, 72, 2, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-17 07:25:00', 'Cucian INV-20261115-001 selesai.', NULL, '2026-11-17 00:25:00', '2026-11-17 00:25:00'),
(141, 73, 2, '085812341109', 'nota_masuk', 'terkirim', '2026-11-15 13:30:00', 'Nota INV-20261115-002 Rp48.000 diterima.', NULL, '2026-11-15 06:30:00', '2026-11-15 06:30:00'),
(142, 73, 2, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-17 12:30:00', 'Cucian INV-20261115-002 selesai.', NULL, '2026-11-17 05:30:00', '2026-11-17 05:30:00'),
(143, 74, 2, '085648112202', 'nota_masuk', 'terkirim', '2026-11-15 19:32:00', 'Nota INV-20261115-003 Rp40.000 diterima.', NULL, '2026-11-15 12:32:00', '2026-11-15 12:32:00'),
(144, 74, 2, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-17 17:35:00', 'Cucian INV-20261115-003 selesai.', NULL, '2026-11-17 10:35:00', '2026-11-17 10:35:00'),
(145, 75, 2, '085812341109', 'nota_masuk', 'terkirim', '2026-11-15 19:38:00', 'Nota INV-20261115-004 (8 kg) Rp48.000 diterima.', NULL, '2026-11-15 12:38:00', '2026-11-15 12:38:00'),
(146, 75, 2, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-16 15:40:00', 'Cucian INV-20261115-004 selesai.', NULL, '2026-11-16 08:40:00', '2026-11-16 08:40:00'),
(147, 76, 2, '085731009901', 'nota_masuk', 'terkirim', '2026-11-16 10:12:00', 'Nota INV-20261116-001 Rp40.000 diterima.', NULL, '2026-11-16 03:12:00', '2026-11-16 03:12:00'),
(148, 76, 2, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-18 08:15:00', 'Cucian INV-20261116-001 selesai.', NULL, '2026-11-18 01:15:00', '2026-11-18 01:15:00'),
(149, 77, 2, '085748889907', 'nota_masuk', 'terkirim', '2026-11-16 12:08:00', 'Nota INV-20261116-002 Rp40.000 diterima.', NULL, '2026-11-16 05:08:00', '2026-11-16 05:08:00'),
(150, 77, 2, '085748889907', 'selesai_diambil', 'terkirim', '2026-11-18 10:10:00', 'Cucian INV-20261116-002 selesai.', NULL, '2026-11-18 03:10:00', '2026-11-18 03:10:00'),
(151, 78, 2, '085850223344', 'nota_masuk', 'terkirim', '2026-11-16 18:06:00', 'Nota INV-20261116-003 Express Rp36.000 diterima.', NULL, '2026-11-16 11:06:00', '2026-11-16 11:06:00'),
(152, 78, 2, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-17 14:05:00', 'Cucian INV-20261116-003 selesai.', NULL, '2026-11-17 07:05:00', '2026-11-17 07:05:00'),
(153, 79, 2, '081357990008', 'nota_masuk', 'terkirim', '2026-11-16 20:39:00', 'Nota INV-20261116-004 Rp24.000 diterima.', NULL, '2026-11-16 13:39:00', '2026-11-16 13:39:00'),
(154, 79, 2, '081357990008', 'selesai_diambil', 'terkirim', '2026-11-18 15:40:00', 'Cucian INV-20261116-004 selesai.', NULL, '2026-11-18 08:40:00', '2026-11-18 08:40:00'),
(155, 80, 4, '085712340002', 'nota_masuk', 'terkirim', '2026-11-17 10:07:00', 'Nota INV-20261117-001 Rp40.000 diterima.', NULL, '2026-11-17 03:07:00', '2026-11-17 03:07:00'),
(156, 80, 4, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-19 07:10:00', 'Cucian INV-20261117-001 selesai.', NULL, '2026-11-19 00:10:00', '2026-11-19 00:10:00'),
(157, 81, 4, '081234998802', 'nota_masuk', 'terkirim', '2026-11-17 12:55:00', 'Nota INV-20261117-002 Rp12.000 diterima.', NULL, '2026-11-17 05:55:00', '2026-11-17 05:55:00'),
(158, 81, 4, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-18 08:55:00', 'Cucian INV-20261117-002 selesai.', NULL, '2026-11-18 01:55:00', '2026-11-18 01:55:00'),
(159, 82, 4, '085712340001', 'nota_masuk', 'terkirim', '2026-11-17 16:17:00', 'Nota INV-20261117-003 Rp15.000 diterima.', NULL, '2026-11-17 09:17:00', '2026-11-17 09:17:00'),
(160, 82, 4, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-20 14:20:00', 'Cucian INV-20261117-003 selesai.', NULL, '2026-11-20 07:20:00', '2026-11-20 07:20:00'),
(161, 83, 4, '085850223344', 'lainnya', 'belum', NULL, 'Transaksi INV-20261117-004 dibatalkan pelanggan.', NULL, '2026-11-17 11:15:00', '2026-11-17 11:15:00'),
(162, 84, 4, '085850223344', 'nota_masuk', 'terkirim', '2026-11-18 09:57:00', 'Nota INV-20261118-001 Rp24.000 diterima.', NULL, '2026-11-18 02:57:00', '2026-11-18 02:57:00'),
(163, 84, 4, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-20 05:00:00', 'Cucian INV-20261118-001 selesai dan siap diambil.', NULL, '2026-11-19 22:00:00', '2026-11-19 22:00:00'),
(164, 85, 4, '081330445504', 'nota_masuk', 'terkirim', '2026-11-18 13:45:00', 'Nota INV-20261118-002 Express Rp72.000 diterima.', NULL, '2026-11-18 06:45:00', '2026-11-18 06:45:00'),
(165, 85, 4, '081330445504', 'selesai_diambil', 'terkirim', '2026-11-19 12:45:00', 'Cucian INV-20261118-002 selesai.', NULL, '2026-11-19 05:45:00', '2026-11-19 05:45:00'),
(166, 86, 2, '085645667705', 'nota_masuk', 'terkirim', '2026-11-18 14:24:00', 'Nota INV-20261118-003 Rp24.000 diterima.', NULL, '2026-11-18 07:24:00', '2026-11-18 07:24:00'),
(167, 86, 2, '085645667705', 'selesai_diambil', 'terkirim', '2026-11-19 11:25:00', 'Cucian INV-20261118-003 selesai.', NULL, '2026-11-19 04:25:00', '2026-11-19 04:25:00'),
(168, 87, 4, '085812341109', 'nota_masuk', 'terkirim', '2026-11-18 15:25:00', 'Nota INV-20261118-004 Rp40.000 diterima.', NULL, '2026-11-18 08:25:00', '2026-11-18 08:25:00'),
(169, 87, 4, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-20 13:25:00', 'Cucian INV-20261118-004 selesai.', NULL, '2026-11-20 06:25:00', '2026-11-20 06:25:00'),
(170, 88, 2, '085851223303', 'lainnya', 'belum', NULL, 'Transaksi INV-20261119-001 dibatalkan pelanggan.', NULL, '2026-11-19 02:35:00', '2026-11-19 02:35:00'),
(171, 89, 2, '085731009901', 'nota_masuk', 'terkirim', '2026-11-19 09:44:00', 'Nota INV-20261119-003 Express Rp27.000 diterima.', NULL, '2026-11-19 02:44:00', '2026-11-19 02:44:00'),
(172, 89, 2, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-20 03:45:00', 'Cucian INV-20261119-003 selesai.', NULL, '2026-11-19 20:45:00', '2026-11-19 20:45:00'),
(173, 90, 4, '081232102210', 'nota_masuk', 'terkirim', '2026-11-19 10:34:00', 'Nota INV-20261119-004 Express Rp60.000 diterima.', NULL, '2026-11-19 03:34:00', '2026-11-19 03:34:00'),
(174, 90, 4, '081232102210', 'selesai_diambil', 'terkirim', '2026-11-20 04:35:00', 'Cucian INV-20261119-004 selesai.', NULL, '2026-11-19 21:35:00', '2026-11-19 21:35:00'),
(175, 91, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-20 13:58:00', 'Nota INV-20261120-002 Rp20.000 diterima.', NULL, '2026-11-20 06:58:00', '2026-11-20 06:58:00'),
(176, 91, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-23 10:00:00', 'Cucian INV-20261120-002 selesai.', NULL, '2026-11-23 03:00:00', '2026-11-23 03:00:00'),
(177, 92, 4, '081216778806', 'lainnya', 'belum', NULL, 'Transaksi INV-20261120-003 dibatalkan pelanggan.', NULL, '2026-11-20 09:05:00', '2026-11-20 09:05:00'),
(178, 93, 2, '085812341109', 'nota_masuk', 'terkirim', '2026-11-20 16:27:00', 'Nota INV-20261120-004 Express (8 kg) Rp64.000 diterima.', NULL, '2026-11-20 09:27:00', '2026-11-20 09:27:00'),
(179, 93, 2, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-21 12:30:00', 'Cucian INV-20261120-004 selesai.', NULL, '2026-11-21 05:30:00', '2026-11-21 05:30:00'),
(180, 94, 2, '085648112202', 'nota_masuk', 'terkirim', '2026-11-20 16:51:00', 'Nota INV-20261120-005 Rp24.000 diterima.', NULL, '2026-11-20 09:51:00', '2026-11-20 09:51:00'),
(181, 94, 2, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-22 13:50:00', 'Cucian INV-20261120-005 selesai.', NULL, '2026-11-22 06:50:00', '2026-11-22 06:50:00'),
(182, 95, 2, '085812341109', 'nota_masuk', 'terkirim', '2026-11-21 13:43:00', 'Nota INV-20261121-001 Express Rp45.000 diterima.', NULL, '2026-11-21 06:43:00', '2026-11-21 06:43:00'),
(183, 95, 2, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-23 10:45:00', 'Cucian INV-20261121-001 selesai.', NULL, '2026-11-23 03:45:00', '2026-11-23 03:45:00'),
(184, 96, 2, '085712340004', 'nota_masuk', 'terkirim', '2026-11-21 13:57:00', 'Nota INV-20261121-002 Rp51.000 (diskon Rp5.000) diterima.', NULL, '2026-11-21 06:57:00', '2026-11-21 06:57:00'),
(185, 96, 2, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-23 10:55:00', 'Cucian INV-20261121-002 selesai.', NULL, '2026-11-23 03:55:00', '2026-11-23 03:55:00'),
(186, 97, 4, '085850223344', 'nota_masuk', 'terkirim', '2026-11-21 16:27:00', 'Nota INV-20261121-004 Express Rp84.000 diterima.', NULL, '2026-11-21 09:27:00', '2026-11-21 09:27:00'),
(187, 97, 4, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-22 11:30:00', 'Cucian INV-20261121-004 selesai.', NULL, '2026-11-22 04:30:00', '2026-11-22 04:30:00'),
(188, 98, 4, '085712340001', 'nota_masuk', 'terkirim', '2026-11-21 18:57:00', 'Nota INV-20261121-005 Rp35.000 diterima.', NULL, '2026-11-21 11:57:00', '2026-11-21 11:57:00'),
(189, 98, 4, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-24 18:00:00', 'Cucian INV-20261121-005 selesai.', NULL, '2026-11-24 11:00:00', '2026-11-24 11:00:00'),
(190, 99, 2, '085731009901', 'nota_masuk', 'terkirim', '2026-11-22 12:15:00', 'Nota INV-20261122-001 Rp24.000 diterima.', NULL, '2026-11-22 05:15:00', '2026-11-22 05:15:00'),
(191, 99, 2, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-24 11:15:00', 'Cucian INV-20261122-001 selesai.', NULL, '2026-11-24 04:15:00', '2026-11-24 04:15:00'),
(192, 100, 2, '085812341109', 'nota_masuk', 'terkirim', '2026-11-22 12:32:00', 'Nota INV-20261122-002 Rp70.000 diterima.', NULL, '2026-11-22 05:32:00', '2026-11-22 05:32:00'),
(193, 100, 2, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-25 10:30:00', 'Cucian INV-20261122-002 selesai.', NULL, '2026-11-25 03:30:00', '2026-11-25 03:30:00'),
(194, 101, 2, '085712340002', 'nota_masuk', 'terkirim', '2026-11-22 14:47:00', 'Nota INV-20261122-003 Rp40.000 diterima.', NULL, '2026-11-22 07:47:00', '2026-11-22 07:47:00'),
(195, 101, 2, '085712340002', 'selesai_diambil', 'terkirim', '2026-11-24 13:45:00', 'Cucian INV-20261122-003 selesai.', NULL, '2026-11-24 06:45:00', '2026-11-24 06:45:00'),
(196, 102, 2, '085648112202', 'nota_masuk', 'terkirim', '2026-11-22 14:57:00', 'Nota INV-20261122-004 Rp8.000 diterima.', NULL, '2026-11-22 07:57:00', '2026-11-22 07:57:00'),
(197, 102, 2, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-25 11:55:00', 'Cucian INV-20261122-004 selesai.', NULL, '2026-11-25 04:55:00', '2026-11-25 04:55:00'),
(198, 103, 4, '085851223303', 'lainnya', 'belum', NULL, 'Transaksi INV-20261122-005 dibatalkan pelanggan.', NULL, '2026-11-22 08:10:00', '2026-11-22 08:10:00'),
(199, 104, 4, '081216778806', 'nota_masuk', 'terkirim', '2026-11-23 10:51:00', 'Nota INV-20261123-001 Rp20.000 diterima.', NULL, '2026-11-23 03:51:00', '2026-11-23 03:51:00'),
(200, 104, 4, '081216778806', 'selesai_diambil', 'terkirim', '2026-11-26 09:50:00', 'Cucian INV-20261123-001 selesai.', NULL, '2026-11-26 02:50:00', '2026-11-26 02:50:00'),
(201, 105, 2, '081234998802', 'nota_masuk', 'terkirim', '2026-11-23 11:58:00', 'Nota INV-20261123-002 (8 kg) Rp48.000 diterima.', NULL, '2026-11-23 04:58:00', '2026-11-23 04:58:00'),
(202, 105, 2, '081234998802', 'selesai_diambil', 'terkirim', '2026-11-24 10:00:00', 'Cucian INV-20261123-002 selesai.', NULL, '2026-11-24 03:00:00', '2026-11-24 03:00:00'),
(203, 106, 4, '085731009901', 'nota_masuk', 'terkirim', '2026-11-23 18:49:00', 'Nota INV-20261123-003 Rp24.000 diterima.', NULL, '2026-11-23 11:49:00', '2026-11-23 11:49:00'),
(204, 106, 4, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-24 12:50:00', 'Cucian INV-20261123-003 selesai.', NULL, '2026-11-24 05:50:00', '2026-11-24 05:50:00'),
(205, 107, 4, '081216778806', 'nota_masuk', 'terkirim', '2026-11-24 09:18:00', 'Nota INV-20261124-001 Rp30.000 (cicilan Rp15.000) diterima.', NULL, '2026-11-24 02:18:00', '2026-11-24 02:18:00'),
(206, 107, 4, '081216778806', 'pengingat_bayar', 'terkirim', '2026-11-25 05:20:00', 'Cucian INV-20261124-001 selesai. Sisa cicilan Rp15.000.', NULL, '2026-11-24 22:20:00', '2026-11-24 22:20:00'),
(207, 108, 4, '085748889907', 'nota_masuk', 'terkirim', '2026-11-24 15:10:00', 'Nota INV-20261124-002 Rp30.000 diterima.', NULL, '2026-11-24 08:10:00', '2026-11-24 08:10:00'),
(208, 108, 4, '085748889907', 'selesai_diambil', 'terkirim', '2026-11-25 12:10:00', 'Cucian INV-20261124-002 selesai dan siap diambil.', NULL, '2026-11-25 05:10:00', '2026-11-25 05:10:00'),
(209, 109, 2, '081231998877', 'nota_masuk', 'terkirim', '2026-11-24 16:11:00', 'Nota INV-20261124-003 Rp48.000 diterima.', NULL, '2026-11-24 09:11:00', '2026-11-24 09:11:00'),
(210, 109, 2, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-26 10:15:00', 'Cucian INV-20261124-003 selesai.', NULL, '2026-11-26 03:15:00', '2026-11-26 03:15:00'),
(211, 110, 4, '085712340001', 'nota_masuk', 'terkirim', '2026-11-25 08:28:00', 'Nota INV-20261125-001 (10 kg) Rp80.000 diterima.', NULL, '2026-11-25 01:28:00', '2026-11-25 01:28:00'),
(212, 110, 4, '085712340001', 'selesai_diambil', 'terkirim', '2026-11-27 03:30:00', 'Cucian INV-20261125-001 selesai.', NULL, '2026-11-26 20:30:00', '2026-11-26 20:30:00'),
(213, 111, 2, '085648112202', 'lainnya', 'belum', NULL, 'Transaksi INV-20261125-002 dibatalkan pelanggan.', NULL, '2026-11-25 03:00:00', '2026-11-25 03:00:00'),
(214, 112, 4, '085648112202', 'nota_masuk', 'terkirim', '2026-11-25 12:15:00', 'Nota INV-20261125-003 Rp18.000 diterima.', NULL, '2026-11-25 05:15:00', '2026-11-25 05:15:00'),
(215, 112, 4, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-26 10:15:00', 'Cucian INV-20261125-003 selesai.', NULL, '2026-11-26 03:15:00', '2026-11-26 03:15:00'),
(216, 113, 2, '081330445504', 'nota_masuk', 'terkirim', '2026-11-25 15:08:00', 'Nota INV-20261125-004 Rp24.000 diterima.', NULL, '2026-11-25 08:08:00', '2026-11-25 08:08:00'),
(217, 113, 2, '081330445504', 'selesai_diambil', 'terkirim', '2026-11-27 14:10:00', 'Cucian INV-20261125-004 selesai.', NULL, '2026-11-27 07:10:00', '2026-11-27 07:10:00'),
(218, 114, 4, '085712340004', 'nota_masuk', 'terkirim', '2026-11-25 18:16:00', 'Nota INV-20261125-005 Rp30.000 diterima.', NULL, '2026-11-25 11:16:00', '2026-11-25 11:16:00'),
(219, 114, 4, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-26 12:15:00', 'Cucian INV-20261125-005 selesai.', NULL, '2026-11-26 05:15:00', '2026-11-26 05:15:00'),
(220, 115, 2, '085748889907', 'nota_masuk', 'terkirim', '2026-11-26 14:30:00', 'Nota INV-20261126-001 Express Rp55.000 diterima.', NULL, '2026-11-26 07:30:00', '2026-11-26 07:30:00'),
(221, 115, 2, '085748889907', 'selesai_diambil', 'terkirim', '2026-11-27 08:30:00', 'Cucian INV-20261126-001 selesai.', NULL, '2026-11-27 01:30:00', '2026-11-27 01:30:00'),
(222, 116, 4, '081331324412', 'nota_masuk', 'terkirim', '2026-11-26 15:48:00', 'Nota INV-20261126-002 Rp30.000 diterima.', NULL, '2026-11-26 08:48:00', '2026-11-26 08:48:00'),
(223, 116, 4, '081331324412', 'selesai_diambil', 'terkirim', '2026-11-27 09:50:00', 'Cucian INV-20261126-002 selesai.', NULL, '2026-11-27 02:50:00', '2026-11-27 02:50:00'),
(224, 117, 4, '081231998877', 'nota_masuk', 'terkirim', '2026-11-26 15:57:00', 'Nota INV-20261126-003 Rp32.000 diterima.', NULL, '2026-11-26 08:57:00', '2026-11-26 08:57:00'),
(225, 117, 4, '081231998877', 'selesai_diambil', 'terkirim', '2026-11-28 11:55:00', 'Cucian INV-20261126-003 selesai.', NULL, '2026-11-28 04:55:00', '2026-11-28 04:55:00'),
(226, 118, 2, '085731009901', 'nota_masuk', 'terkirim', '2026-11-26 18:09:00', 'Nota INV-20261126-004 Express (7 kg) Rp79.000 diterima.', NULL, '2026-11-26 11:09:00', '2026-11-26 11:09:00'),
(227, 118, 2, '085731009901', 'selesai_diambil', 'terkirim', '2026-11-27 17:10:00', 'Cucian INV-20261126-004 selesai.', NULL, '2026-11-27 10:10:00', '2026-11-27 10:10:00'),
(228, 119, 4, '085712340004', 'nota_masuk', 'terkirim', '2026-11-27 08:40:00', 'Nota INV-20261127-001 (8 kg) Rp64.000 diterima.', NULL, '2026-11-27 01:40:00', '2026-11-27 01:40:00'),
(229, 119, 4, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-29 07:40:00', 'Cucian INV-20261127-001 selesai dan siap diambil.', NULL, '2026-11-29 00:40:00', '2026-11-29 00:40:00'),
(230, 120, 4, '085712340004', 'nota_masuk', 'terkirim', '2026-11-27 10:38:00', 'Nota INV-20261127-002 Rp30.000 diterima.', NULL, '2026-11-27 03:38:00', '2026-11-27 03:38:00'),
(231, 120, 4, '085712340004', 'selesai_diambil', 'terkirim', '2026-11-28 09:40:00', 'Cucian INV-20261127-002 selesai.', NULL, '2026-11-28 02:40:00', '2026-11-28 02:40:00'),
(232, 121, 2, '081216778806', 'nota_masuk', 'terkirim', '2026-11-27 13:45:00', 'Nota INV-20261127-003 Rp70.000 diterima.', NULL, '2026-11-27 06:45:00', '2026-11-27 06:45:00'),
(233, 121, 2, '081216778806', 'selesai_diambil', 'terkirim', '2026-11-30 12:45:00', 'Cucian INV-20261127-003 selesai.', NULL, '2026-11-30 05:45:00', '2026-11-30 05:45:00'),
(234, 122, 4, '085850223344', 'nota_masuk', 'terkirim', '2026-11-27 16:38:00', 'Nota INV-20261127-004 (7 kg) Rp56.000 diterima.', NULL, '2026-11-27 09:38:00', '2026-11-27 09:38:00'),
(235, 122, 4, '085850223344', 'selesai_diambil', 'terkirim', '2026-11-29 14:40:00', 'Cucian INV-20261127-004 selesai.', NULL, '2026-11-29 07:40:00', '2026-11-29 07:40:00'),
(236, 123, 2, '085851223303', 'nota_masuk', 'terkirim', '2026-11-28 08:08:00', 'Nota INV-20261128-001 Rp32.000 diterima.', NULL, '2026-11-28 01:08:00', '2026-11-28 01:08:00'),
(237, 123, 2, '085851223303', 'selesai_diambil', 'terkirim', '2026-11-30 03:10:00', 'Cucian INV-20261128-001 selesai dan siap diambil.', NULL, '2026-11-29 20:10:00', '2026-11-29 20:10:00'),
(238, 124, 4, '085648112202', 'nota_masuk', 'terkirim', '2026-11-28 11:27:00', 'Nota INV-20261128-002 Rp40.000 diterima.', NULL, '2026-11-28 04:27:00', '2026-11-28 04:27:00'),
(239, 124, 4, '085648112202', 'selesai_diambil', 'terkirim', '2026-11-30 05:30:00', 'Cucian INV-20261128-002 selesai.', NULL, '2026-11-29 22:30:00', '2026-11-29 22:30:00'),
(240, 125, 2, '085812341109', 'nota_masuk', 'terkirim', '2026-11-28 14:32:00', 'Nota INV-20261128-003 Rp24.000 diterima.', NULL, '2026-11-28 07:32:00', '2026-11-28 07:32:00'),
(241, 125, 2, '085812341109', 'selesai_diambil', 'terkirim', '2026-11-30 10:35:00', 'Cucian INV-20261128-003 selesai.', NULL, '2026-11-30 03:35:00', '2026-11-30 03:35:00'),
(242, 126, 4, '081331324412', 'nota_masuk', 'terkirim', '2026-11-28 19:36:00', 'Nota INV-20261128-004 (8 kg) Rp64.000 diterima.', NULL, '2026-11-28 12:36:00', '2026-11-28 12:36:00'),
(243, 126, 4, '081331324412', 'selesai_diambil', 'terkirim', '2026-11-30 16:35:00', 'Cucian INV-20261128-004 selesai dan siap diambil.', NULL, '2026-11-30 09:35:00', '2026-11-30 09:35:00'),
(244, 127, 4, '086465123750', 'nota_masuk', 'terkirim', '2026-11-29 10:27:00', 'Nota INV-20261129-001 Rp36.000 diterima.', NULL, '2026-11-29 03:27:00', '2026-11-29 03:27:00'),
(245, 127, 4, '086465123750', 'selesai_diambil', 'terkirim', '2026-11-30 04:30:00', 'Cucian INV-20261129-001 selesai.', NULL, '2026-11-29 21:30:00', '2026-11-29 21:30:00'),
(246, 128, 4, '085730213311', 'nota_masuk', 'terkirim', '2026-11-29 14:14:00', 'Nota INV-20261129-002 Rp40.000 diterima.', NULL, '2026-11-29 07:14:00', '2026-11-29 07:14:00'),
(247, 128, 4, '085730213311', 'selesai_diambil', 'terkirim', '2026-12-01 10:15:00', 'Cucian INV-20261129-002 selesai.', NULL, '2026-12-01 03:15:00', '2026-12-01 03:15:00'),
(248, 129, 2, '081330445504', 'nota_masuk', 'terkirim', '2026-11-29 15:50:00', 'Nota INV-20261129-003 Rp24.000 diterima.', NULL, '2026-11-29 08:50:00', '2026-11-29 08:50:00'),
(249, 129, 2, '081330445504', 'selesai_diambil', 'terkirim', '2026-12-01 10:50:00', 'Cucian INV-20261129-003 selesai dan siap diambil.', NULL, '2026-12-01 03:50:00', '2026-12-01 03:50:00'),
(250, 130, 4, '085851223303', 'nota_masuk', 'terkirim', '2026-11-29 16:48:00', 'Nota INV-20261129-004 Rp16.000 diterima.', NULL, '2026-11-29 09:48:00', '2026-11-29 09:48:00'),
(251, 130, 4, '085851223303', 'selesai_diambil', 'terkirim', '2026-12-01 11:50:00', 'Cucian INV-20261129-004 selesai dan siap diambil.', NULL, '2026-12-01 04:50:00', '2026-12-01 04:50:00'),
(252, 131, 4, '085648112202', 'nota_masuk', 'terkirim', '2026-11-30 13:25:00', 'Nota INV-20261130-001 Express Rp36.000 diterima.', NULL, '2026-11-30 06:25:00', '2026-11-30 06:25:00'),
(253, 131, 4, '085648112202', 'selesai_diambil', 'terkirim', '2026-12-01 12:25:00', 'Cucian INV-20261130-001 selesai dan siap diambil.', NULL, '2026-12-01 05:25:00', '2026-12-01 05:25:00'),
(254, 132, 2, '081357990008', 'nota_masuk', 'terkirim', '2026-11-30 18:55:00', 'Nota INV-20261130-002 Rp30.000 (cicilan Rp15.000) diterima.', NULL, '2026-11-30 11:55:00', '2026-11-30 11:55:00'),
(255, 132, 2, '081357990008', 'pengingat_bayar', 'terkirim', '2026-12-01 14:00:00', 'Cucian INV-20261130-002 selesai. Sisa cicilan Rp15.000.', NULL, '2026-12-01 07:00:00', '2026-12-01 07:00:00'),
(256, 133, 4, '085851223303', 'nota_masuk', 'terkirim', '2026-11-30 19:55:00', 'Nota INV-20261130-003 Express Rp48.000 diterima.', NULL, '2026-11-30 12:55:00', '2026-11-30 12:55:00'),
(257, 133, 4, '085851223303', 'selesai_diambil', 'terkirim', '2026-12-01 16:55:00', 'Cucian INV-20261130-003 selesai.', NULL, '2026-12-01 09:55:00', '2026-12-01 09:55:00'),
(258, 134, 4, '081279032037', 'nota_masuk', 'terkirim', '2026-12-03 10:18:00', 'Nota INV-20261203-001 Rp36.000 (DP Rp20.000) diterima.', NULL, '2026-12-03 03:18:00', '2026-12-03 03:18:00'),
(259, 134, 4, '081279032037', 'pengingat_bayar', 'terkirim', '2026-12-04 08:35:00', 'Cucian INV-20261203-001 selesai. Sisa pelunasan Rp16.000 saat ambil.', NULL, '2026-12-04 01:35:00', '2026-12-04 01:35:00');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id_user` int(10) UNSIGNED NOT NULL,
  `username` varchar(50) NOT NULL,
  `nama_lengkap` varchar(100) NOT NULL,
  `no_hp` varchar(20) DEFAULT NULL,
  `password` varchar(255) NOT NULL COMMENT 'hash bcrypt/argon2, bukan teks asli',
  `alamat` text DEFAULT NULL,
  `role` enum('admin','kasir') NOT NULL DEFAULT 'kasir',
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id_user`, `username`, `nama_lengkap`, `no_hp`, `password`, `alamat`, `role`, `is_active`, `created_at`) VALUES
(1, 'admin', 'Budi Santoso', '081234567801', '$2y$10$abcdefghijklmnopqrstuuABCDEFGHIJKLMNOPQRSTUVWXYZ0123', 'Jl. Kenjeran No. 10, Surabaya', 'admin', 0, '2026-11-23 09:07:02'),
(2, 'Elly', 'Elly Giovani', '08123456', '$2a$11$5ODEfqcB/8rM242gIdXNkujQYjBakjTO90ul59PKI8i0uBPGtwesW', 'Blitar', 'kasir', 1, '2026-11-23 09:14:19'),
(3, 'Rahmad', 'Rahmad Maulana', '08123456789', '$2a$11$oQk8zCAlmWbd2IjQtWBn7.Yxc9TJCMV0P19.9b.risMBx1xTm89s.', 'Kec.Candi,kab.Sidoarjo', 'admin', 1, '2026-12-04 08:23:14'),
(4, 'Ferdy', 'Ferdy Pratama', '081298765432', '$2a$11$5ODEfqcB/8rM242gIdXNkujQYjBakjTO90ul59PKI8i0uBPGtwesW', 'Jl. Rungkut Menanggal No. 15, Surabaya', 'kasir', 1, '2026-10-31 01:00:00'),
(5, 'Jullie', 'Jullie Sean', '08123456789', '$2a$11$oQgEJstJzFDE9s79ygzFf.gQAiuOItUtDQDM9RCQnZpWv.6anksv6', 'jl. Medokan No.15 Rungkut Asri,Rungkut, Surabaya', 'kasir', 1, '2026-12-04 13:13:24');

-- --------------------------------------------------------

--
-- Stand-in structure for view `v_transaksi_pembayaran`
-- (See below for the actual view)
--
CREATE TABLE `v_transaksi_pembayaran` (
`id_transaksi` int(10) unsigned
,`no_nota` varchar(30)
,`total_harga` decimal(14,2)
,`total_bayar` decimal(36,2)
,`sisa_bayar` decimal(37,2)
,`kembalian` decimal(37,2)
);

-- --------------------------------------------------------

--
-- Structure for view `v_transaksi_pembayaran`
--
DROP TABLE IF EXISTS `v_transaksi_pembayaran`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `v_transaksi_pembayaran`  AS SELECT `t`.`id_transaksi` AS `id_transaksi`, `t`.`no_nota` AS `no_nota`, `t`.`total_harga` AS `total_harga`, coalesce(sum(`p`.`jumlah`),0) AS `total_bayar`, greatest(`t`.`total_harga` - coalesce(sum(`p`.`jumlah`),0),0) AS `sisa_bayar`, greatest(coalesce(sum(`p`.`jumlah`),0) - `t`.`total_harga`,0) AS `kembalian` FROM (`transaksi` `t` left join `pembayaran` `p` on(`p`.`id_transaksi` = `t`.`id_transaksi`)) GROUP BY `t`.`id_transaksi`, `t`.`no_nota`, `t`.`total_harga` ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `customers`
--
ALTER TABLE `customers`
  ADD PRIMARY KEY (`id_cust`),
  ADD UNIQUE KEY `uq_customers_hp` (`hp`);

--
-- Indexes for table `expense`
--
ALTER TABLE `expense`
  ADD PRIMARY KEY (`id_expense`),
  ADD KEY `idx_expense_date` (`expense_date`),
  ADD KEY `fk_expense_user` (`id_user`);

--
-- Indexes for table `expense_detail`
--
ALTER TABLE `expense_detail`
  ADD PRIMARY KEY (`id_expense_detail`),
  ADD KEY `fk_ed_expense` (`id_expense`),
  ADD KEY `fk_ed_stok` (`id_stok`);

--
-- Indexes for table `layanan`
--
ALTER TABLE `layanan`
  ADD PRIMARY KEY (`id_layanan`),
  ADD UNIQUE KEY `uq_layanan_nama` (`nama_layanan`),
  ADD KEY `idx_layanan_aktif_unit` (`is_active`,`unit`);

--
-- Indexes for table `layanan_stok`
--
ALTER TABLE `layanan_stok`
  ADD PRIMARY KEY (`id_layanan_stok`),
  ADD UNIQUE KEY `uq_layanan_stok` (`id_layanan`,`id_stok`),
  ADD KEY `fk_ls_stok` (`id_stok`);

--
-- Indexes for table `pembayaran`
--
ALTER TABLE `pembayaran`
  ADD PRIMARY KEY (`id_pembayaran`),
  ADD KEY `idx_pembayaran_trx` (`id_transaksi`),
  ADD KEY `fk_bayar_user` (`id_user`),
  ADD KEY `idx_pembayaran_status` (`id_transaksi`,`status_pembayaran`);

--
-- Indexes for table `stok`
--
ALTER TABLE `stok`
  ADD PRIMARY KEY (`id_stok`);

--
-- Indexes for table `stok_log`
--
ALTER TABLE `stok_log`
  ADD PRIMARY KEY (`id_log`),
  ADD KEY `idx_log_stok_tanggal` (`id_stok`,`tanggal`),
  ADD KEY `fk_log_trx` (`id_transaksi`),
  ADD KEY `fk_log_ed` (`id_expense_detail`),
  ADD KEY `fk_log_user` (`id_user`);

--
-- Indexes for table `transaksi`
--
ALTER TABLE `transaksi`
  ADD PRIMARY KEY (`id_transaksi`),
  ADD UNIQUE KEY `uq_transaksi_nota` (`no_nota`),
  ADD KEY `idx_transaksi_tanggal` (`tanggal_trx`),
  ADD KEY `fk_trx_cust` (`id_cust`),
  ADD KEY `fk_trx_layanan` (`id_layanan`),
  ADD KEY `fk_trx_user` (`id_user`),
  ADD KEY `idx_transaksi_status` (`status`);

--
-- Indexes for table `transaksi_wa`
--
ALTER TABLE `transaksi_wa`
  ADD PRIMARY KEY (`id_wa`),
  ADD KEY `idx_wa_transaksi` (`id_transaksi`),
  ADD KEY `idx_wa_status` (`status_wa_lama`),
  ADD KEY `fk_wa_user` (`id_user`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id_user`),
  ADD UNIQUE KEY `uq_users_username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `customers`
--
ALTER TABLE `customers`
  MODIFY `id_cust` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `expense`
--
ALTER TABLE `expense`
  MODIFY `id_expense` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `expense_detail`
--
ALTER TABLE `expense_detail`
  MODIFY `id_expense_detail` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=25;

--
-- AUTO_INCREMENT for table `layanan`
--
ALTER TABLE `layanan`
  MODIFY `id_layanan` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `layanan_stok`
--
ALTER TABLE `layanan_stok`
  MODIFY `id_layanan_stok` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `pembayaran`
--
ALTER TABLE `pembayaran`
  MODIFY `id_pembayaran` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=113;

--
-- AUTO_INCREMENT for table `stok`
--
ALTER TABLE `stok`
  MODIFY `id_stok` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `stok_log`
--
ALTER TABLE `stok_log`
  MODIFY `id_log` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=362;

--
-- AUTO_INCREMENT for table `transaksi`
--
ALTER TABLE `transaksi`
  MODIFY `id_transaksi` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=135;

--
-- AUTO_INCREMENT for table `transaksi_wa`
--
ALTER TABLE `transaksi_wa`
  MODIFY `id_wa` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=260;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id_user` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `expense`
--
ALTER TABLE `expense`
  ADD CONSTRAINT `fk_expense_user` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`);

--
-- Constraints for table `expense_detail`
--
ALTER TABLE `expense_detail`
  ADD CONSTRAINT `fk_ed_expense` FOREIGN KEY (`id_expense`) REFERENCES `expense` (`id_expense`) ON DELETE CASCADE,
  ADD CONSTRAINT `fk_ed_stok` FOREIGN KEY (`id_stok`) REFERENCES `stok` (`id_stok`);

--
-- Constraints for table `layanan_stok`
--
ALTER TABLE `layanan_stok`
  ADD CONSTRAINT `fk_ls_layanan` FOREIGN KEY (`id_layanan`) REFERENCES `layanan` (`id_layanan`),
  ADD CONSTRAINT `fk_ls_stok` FOREIGN KEY (`id_stok`) REFERENCES `stok` (`id_stok`);

--
-- Constraints for table `pembayaran`
--
ALTER TABLE `pembayaran`
  ADD CONSTRAINT `fk_bayar_trx` FOREIGN KEY (`id_transaksi`) REFERENCES `transaksi` (`id_transaksi`),
  ADD CONSTRAINT `fk_bayar_user` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`);

--
-- Constraints for table `stok_log`
--
ALTER TABLE `stok_log`
  ADD CONSTRAINT `fk_log_ed` FOREIGN KEY (`id_expense_detail`) REFERENCES `expense_detail` (`id_expense_detail`),
  ADD CONSTRAINT `fk_log_stok` FOREIGN KEY (`id_stok`) REFERENCES `stok` (`id_stok`),
  ADD CONSTRAINT `fk_log_trx` FOREIGN KEY (`id_transaksi`) REFERENCES `transaksi` (`id_transaksi`),
  ADD CONSTRAINT `fk_log_user` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`);

--
-- Constraints for table `transaksi`
--
ALTER TABLE `transaksi`
  ADD CONSTRAINT `fk_trx_cust` FOREIGN KEY (`id_cust`) REFERENCES `customers` (`id_cust`),
  ADD CONSTRAINT `fk_trx_layanan` FOREIGN KEY (`id_layanan`) REFERENCES `layanan` (`id_layanan`),
  ADD CONSTRAINT `fk_trx_user` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`);

--
-- Constraints for table `transaksi_wa`
--
ALTER TABLE `transaksi_wa`
  ADD CONSTRAINT `fk_wa_transaksi` FOREIGN KEY (`id_transaksi`) REFERENCES `transaksi` (`id_transaksi`) ON DELETE CASCADE,
  ADD CONSTRAINT `fk_wa_user` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`) ON DELETE SET NULL;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
