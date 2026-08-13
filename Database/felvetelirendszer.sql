-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Aug 08, 2026 at 06:25 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `felvetelirendszer`
--

-- --------------------------------------------------------

--
-- Table structure for table `felhasznalo`
--

CREATE TABLE `felhasznalo` (
  `id` bigint(20) UNSIGNED NOT NULL,
  `nev` varchar(30) NOT NULL,
  `email` varchar(30) NOT NULL,
  `jelszo_hash` varchar(255) NOT NULL,
  `telefonszam` varchar(20) NOT NULL,
  `etterem` varchar(20) NOT NULL COMMENT 'Étterem neve vagy száma',
  `jogkor` varchar(20) NOT NULL COMMENT 'Jogosultság ami szerint a felhasználó el tud járni. Pl: admin, étteremvezető, megbízott',
  `interjuztathat` tinyint(1) NOT NULL COMMENT 'Igaz/Hamis, megmutatja hogy az adott személy trathat-e interjút. Később könnyebbé teszi az interjúra szánt személy kijelölését'
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_hungarian_ci;

--
-- Dumping data for table `felhasznalo`
--

INSERT INTO `felhasznalo` (`id`, `nev`, `email`, `jelszo_hash`, `telefonszam`, `etterem`, `jogkor`, `interjuztathat`) VALUES
(1, 'bda', 'balazsdavid@gmail.com', '$2a$11$5NFjuelo.FXBss4G165O5.bskMSDJwCTz8lz6IA9dShgoiiSXEzAm', '06304803837', 'F2', 'etteremvezeto', 1);

-- --------------------------------------------------------

--
-- Table structure for table `interju`
--

CREATE TABLE `interju` (
  `id` bigint(20) UNSIGNED NOT NULL,
  `interjuztatoId` bigint(20) UNSIGNED NOT NULL COMMENT 'Interjút tartó személy neve, id-ből kinyerve',
  `jelentkezoId` bigint(20) UNSIGNED NOT NULL COMMENT 'Jelentkező neve, id-ból kinyerve',
  `helyszin` varchar(50) NOT NULL COMMENT 'A helyszín, ahol az interjú fog történni',
  `idopont` datetime NOT NULL COMMENT 'időpont, dátum és idő pontossággal'
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_hungarian_ci;

-- --------------------------------------------------------

--
-- Table structure for table `jelentkezo`
--

CREATE TABLE `jelentkezo` (
  `id` bigint(20) UNSIGNED NOT NULL,
  `nev` varchar(30) NOT NULL,
  `email` varchar(30) NOT NULL,
  `telefonszam` varchar(20) NOT NULL,
  `jelDatum` date NOT NULL COMMENT 'Jelentkezés dátuma',
  `etterem` varchar(20) NOT NULL COMMENT 'Név vagy szám',
  `statusz` varchar(20) NOT NULL COMMENT 'Legördülő listából választható, hogy egységes maradjon',
  `munkakor` varchar(20) NOT NULL COMMENT 'Állandós, részmunkaidős, diák. Szintén legördülő lista',
  `beoszthatosag` varchar(255) DEFAULT NULL COMMENT 'Interjún vagy már a jelentkezésnél kinyert információ. Azt jelöli, hogy a jelentkezőnek van-e speciális beoszthatósági kérleme',
  `interjuIdopont` datetime DEFAULT NULL,
  `orientacioIdopont` datetime DEFAULT NULL,
  `orientaloSzemely` varchar(30) DEFAULT NULL COMMENT 'A személy neve, aki az orientációt fogja tartani',
  `interjuztatoSzemely` varchar(30) DEFAULT NULL,
  `munkaruha` varchar(30) DEFAULT NULL COMMENT 'Munka ruha felvételének időpontja vagy hogy még nincs, akár alkalmas lehet méret tárolására is',
  `megfelelt` tinyint(1) DEFAULT NULL COMMENT 'Igaz/Hamis, autómatikus visszautasító levél küldhető ennek függvényében',
  `egyeb` varchar(255) DEFAULT NULL COMMENT 'Ha van bármi információ a jelentkezőről, amit jó lehet észben tartani'
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_hungarian_ci;

--
-- Dumping data for table `jelentkezo`
--

INSERT INTO `jelentkezo` (`id`, `nev`, `email`, `telefonszam`, `jelDatum`, `etterem`, `statusz`, `munkakor`, `beoszthatosag`, `interjuIdopont`, `orientacioIdopont`, `orientaloSzemely`, `interjuztatoSzemely`, `munkaruha`, `megfelelt`, `egyeb`) VALUES
(1, 'Kovács Dániel', 'kovacs.daniel@example.com', '+36301234567', '2026-07-02', 'F1', 'Orientációra vár', 'Állandós', 'Hétköznap 16:00 után, hétvégén egész nap beosztható.', '2026-07-05 00:00:00', '2026-07-10 00:00:00', NULL, NULL, 'M-es póló, 42-es cipő', NULL, 'Korábbi vendéglátási tapasztalattal rendelkezik.'),
(2, 'Tóth Annamária', 'toth.anna@example.com', '+36209874561', '2026-07-04', 'F2', '', 'Diák/Állandós', 'Iskolai időszakban pénteken és hétvégén ér rá.', '2026-08-09 00:00:00', '0000-00-00 00:00:00', '', 'Interjút Tartó Személy', 'XL polo, M nadrag', NULL, '18 év alatti, szülői hozzájárulás szükséges.'),
(3, 'Németh Bence', 'nemeth.bence@example.com', '+36705554433', '2026-07-05', 'Velence', 'Felvéve', 'Részmunkaidős', NULL, '2026-07-08 00:00:00', '2026-07-15 00:00:00', NULL, NULL, '2026-07-14', NULL, NULL),
(4, 'Varga Lilla', 'varga.lilla@example.com', '+36308887766', '2026-07-07', 'F1', 'Elutasítva', 'Állandós', 'Csak délelőtti műszakot tud vállalni.', '2026-07-11 00:00:00', NULL, NULL, NULL, NULL, NULL, 'A megadott beoszthatóság nem egyeztethető össze az étterem igényeivel.'),
(5, 'Balogh Márk', 'balogh.mark@example.com', '+36203332211', '2026-07-09', 'F1', 'Jelentkezett', 'Diák', 'Augusztus végéig bármikor beosztható.', NULL, NULL, NULL, NULL, NULL, NULL, 'Telefonon még nem sikerült elérni.'),
(6, 'Kiss Eszter', 'kiss.eszter@example.com', '+36701239876', '2026-07-10', 'F2', 'Munkaruhára vár', 'Részmunkaidős', 'Kedden és csütörtökön nem beosztható.', '2026-07-13 00:00:00', '2026-07-18 00:00:00', NULL, NULL, 'S-es póló, 38-as cipő', NULL, 'Az orientációt sikeresen teljesítette.'),
(7, 'Molnár Ádám', 'molnar.adam@example.com', '+36309991122', '2026-07-12', 'F3', 'Interjú megtörtént', 'Állandós', 'Teljesen rugalmas, éjszakai műszakot is vállal.', '2026-07-16 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Vezetői engedéllyel és saját autóval rendelkezik.'),
(8, 'Fekete Zsófia', 'fekete.zsofia@example.com', '+36207778899', '2026-07-14', 'Velence', 'Orientáció megtörtén', 'Diák', 'Hétköznap 15:00 után dolgozhat.', '2026-07-17 00:00:00', '2026-07-21 00:00:00', NULL, NULL, 'XS-es póló, 37-es cipő', NULL, 'Elsősorban kasszás munkakör érdekli.'),
(9, 'Lakatos Gergő', 'lakatos.gergo@example.com', '+36706665544', '2026-07-17', 'F3', 'Nem elérhető', 'Részmunkaidős', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Három telefonhívásra és egy e-mailre sem válaszolt.'),
(10, 'Papp Réka', 'papp.reka@example.com', '+36304445566', '2026-07-20', 'F2', 'Munkakezdésre vár', 'Állandós', 'Hétfőtől péntekig bármelyik műszakot vállalja.', '2026-07-23 00:00:00', '2026-07-27 00:00:00', NULL, NULL, 'M-es póló, 39-es cipő', NULL, 'Tervezett munkakezdés: 2026. augusztus 3.'),
(11, 'Kelemen Bálint', 'kelemen.balint@example.com', '+36301110001', '2026-07-21', 'F1', 'Jelentkezett', 'Diák', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Online jelentkezésből érkezett.'),
(12, 'Bíró Nóra', 'biro.nora@example.com', '+36301110002', '2026-07-21', 'F2', 'Interjúra vár', 'Részmunkaidős', 'Hétköznap 14:00 után ér rá.', '2026-07-25 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(13, 'Szalai Kristóf', 'szalai.kristof@example.com', '+36301110003', '2026-07-22', 'F3', 'Interjúra vár', 'Állandós', 'Hétvégi munkavégzést is vállal.', '2026-07-26 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Korábban dolgozott vendéglátásban.'),
(14, 'Jakab Emese', 'jakab.emese@example.com', '+36301110004', '2026-07-22', 'Velence', 'Jelentkezett', 'Diák', 'Nyári szünetben teljesen rugalmas.', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(15, 'Mészáros Levente', 'meszaros.levente@example.com', '+36301110005', '2026-07-23', 'Siófok', 'Interjú megtörtént', 'Állandós', NULL, '2026-07-27 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Munkakezdést rövid időn belül vállalna.'),
(16, 'Király Petra', 'kiraly.petra@example.com', '+36301110006', '2026-07-23', 'F1', 'Orientációra vár', 'Részmunkaidős', 'Hétfőn és szerdán nem ér rá.', '2026-07-27 00:00:00', '2026-08-03 00:00:00', NULL, NULL, NULL, NULL, NULL),
(17, 'Antal Zoltán', 'antal.zoltan@example.com', '+36301110007', '2026-07-24', 'F2', 'Jelentkezett', 'Állandós', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Telefonos egyeztetés szükséges.'),
(18, 'Simon Virág', 'simon.virag@example.com', '+36301110008', '2026-07-24', 'Velence', 'Interjúra vár', 'Diák', 'Csak délután és este beosztható.', '2026-07-29 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(19, 'Gulyás Tamás', 'gulyas.tamas@example.com', '+36301110009', '2026-07-25', 'F3', 'Interjú megtörtént', 'Részmunkaidős', 'Heti maximum 30 órát vállal.', '2026-07-29 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Pozitív benyomást tett az interjún.'),
(20, 'Lukács Dorina', 'lukacs.dorina@example.com', '+36301110010', '2026-07-25', 'Siófok', 'Jelentkezett', 'Diák', 'Augusztusban bármikor dolgozhat.', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(21, 'Bognár Roland', 'bognar.roland@example.com', '+36301110011', '2026-07-26', 'F1', 'Nem elérhető', 'Állandós', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Többszöri telefonhívásra sem válaszolt.'),
(22, 'Pálfi Laura', 'palfi.laura@example.com', '+36301110012', '2026-07-26', 'F2', 'Interjúra vár', 'Részmunkaidős', 'Hétvégén egész nap elérhető.', '2026-07-30 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(23, 'Fodor Márton', 'fodor.marton@example.com', '+36301110013', '2026-07-27', 'F3', 'Orientációra vár', 'Állandós', 'Éjszakai műszakot is vállal.', '2026-07-30 00:00:00', '2026-08-05 00:00:00', NULL, NULL, NULL, NULL, 'Az orientáció időpontja egyeztetve.'),
(24, 'Sipos Dóra', 'sipos.dora@example.com', '+36301110014', '2026-07-27', 'Velence', 'Jelentkezett', 'Diák', 'Péntek délutántól vasárnap estig ér rá.', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(25, 'Takács Áron', 'takacs.aron@example.com', '+36301110015', '2026-07-28', 'Siófok', 'Interjú megtörtént', 'Részmunkaidős', NULL, '2026-08-01 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Szeptembertől változhat a beoszthatósága.'),
(26, 'Oláh Vivien', 'olah.vivien@example.com', '+36301110016', '2026-07-28', 'F1', 'Munkaruhára vár', 'Állandós', 'Rugalmas beoszthatóság.', '2026-08-01 00:00:00', '2026-08-06 00:00:00', NULL, NULL, 'S-es póló, 38-as cipő', NULL, NULL),
(27, 'Kocsis Gábor', 'kocsis.gabor@example.com', '+36301110017', '2026-07-29', 'F2', 'Jelentkezett', 'Részmunkaidős', 'Délelőtti műszakokat részesíti előnyben.', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(28, 'Hegedűs Hanna', 'hegedus.hanna@example.com', '+36301110018', '2026-07-29', 'F3', 'Interjúra vár', 'Diák', 'Tanítási időben 16:00 után ér rá.', '2026-08-02 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Diákszövetkezeti ügyintézés folyamatban.'),
(29, 'Vincze Norbert', 'vincze.norbert@example.com', '+36301110019', '2026-07-30', 'Velence', 'Orientáció megtörtén', 'Állandós', NULL, '2026-08-02 00:00:00', '2026-08-07 00:00:00', NULL, NULL, 'L-es póló, 44-es cipő', NULL, NULL),
(30, 'Somogyi Luca', 'somogyi.luca@example.com', '+36301110020', '2026-07-30', 'Siófok', 'Interjúra vár', 'Diák', 'Hétköznap este és hétvégén vállal munkát.', '2026-08-03 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(31, 'Fehér Dániel', 'feher.daniel@example.com', '+36301110021', '2026-07-31', 'F1', 'Interjú megtörtént', 'Állandós', 'Teljes munkaidőben rugalmas.', '2026-08-04 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Akár azonnali kezdést is vállalna.'),
(32, 'Major Eszter', 'major.eszter@example.com', '+36301110022', '2026-07-31', 'F2', 'Jelentkezett', 'Részmunkaidős', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(33, 'Barta Richárd', 'barta.richard@example.com', '+36301110023', '2026-08-01', 'F3', 'Nem elérhető', 'Állandós', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'E-mailben is kerestük, egyelőre nincs válasz.'),
(34, 'Faragó Réka', 'farago.reka@example.com', '+36301110024', '2026-08-01', 'Velence', 'Orientációra vár', 'Diák', 'Hétfőtől csütörtökig délután dolgozhat.', '2026-08-04 00:00:00', '2026-08-10 00:00:00', NULL, NULL, NULL, NULL, NULL),
(35, 'Vörös András', 'voros.andras@example.com', '+36301110025', '2026-08-02', 'Siófok', 'Interjúra vár', 'Részmunkaidős', 'Maximum heti 25 órát szeretne dolgozni.', '2026-08-06 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(36, 'Kalmár Bianka', 'kalmar.bianka@example.com', '+36301110026', '2026-08-02', 'F1', 'Jelentkezett', 'Diák', 'Szeptemberig teljesen rugalmas.', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(37, 'Szűcs Balázs', 'szucs.balazs@example.com', '+36301110027', '2026-08-03', 'F2', 'Munkaruhára vár', 'Állandós', NULL, '2026-08-05 00:00:00', '2026-08-08 00:00:00', NULL, NULL, 'XL-es póló, 45-ös cipő', NULL, 'Adminisztrációja nagyrészt elkészült.'),
(38, 'Rácz Noémi', 'racz.noemi@example.com', '+36301110028', '2026-08-03', 'F3', 'Interjú megtörtént', 'Részmunkaidős', 'Csak hétköznap vállal munkát.', '2026-08-06 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(39, 'Benedek Milán', 'benedek.milan@example.com', '+36301110029', '2026-08-04', 'Velence', 'Interjúra vár', 'Diák', 'Pénteken és hétvégén rugalmas.', '2026-08-08 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Első munkahelye lenne.'),
(40, 'Katona Fanni', 'katona.fanni@example.com', '+36301110030', '2026-08-04', 'Siófok', 'Jelentkezett', 'Állandós', 'Délelőtt és délután is beosztható.', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(41, 'Péter Ákos', 'peter.akos@example.com', '+36301110031', '2026-08-05', 'F1', 'Orientációra vár', 'Részmunkaidős', 'Keddenként nem ér rá.', '2026-08-07 00:00:00', '2026-08-12 00:00:00', NULL, NULL, NULL, NULL, NULL),
(42, 'Cseh Alexandra', 'cseh.alexandra@example.com', '+36301110032', '2026-08-05', 'F2', 'Interjúra vár', 'Diák', 'Iskola mellett elsősorban hétvégén dolgozna.', '2026-08-09 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(43, 'Orbán Máté', 'orban.mate@example.com', '+36301110033', '2026-08-05', 'F3', 'Orientáció megtörtén', 'Állandós', 'Rugalmas, éjszakai műszak is megfelelő.', '2026-08-07 00:00:00', '2026-08-11 00:00:00', NULL, NULL, 'M-es póló, 43-as cipő', NULL, NULL),
(44, 'Török Enikő', 'torok.eniko@example.com', '+36301110034', '2026-08-06', 'Velence', 'Jelentkezett', 'Részmunkaidős', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Korábbi jelentkezésből már ismert.'),
(45, 'Dobos Patrik', 'dobos.patrik@example.com', '+36301110035', '2026-08-06', 'Siófok', 'Interjú megtörtént', 'Diák', 'Nyáron heti 30-35 órát is vállal.', '2026-08-08 00:00:00', NULL, NULL, NULL, NULL, NULL, NULL),
(46, 'Illés Viktória', 'illes.viktoria@example.com', '+36301110036', '2026-08-06', 'F1', 'Interjúra vár', 'Állandós', 'Hétfőtől péntekig rugalmas.', '2026-08-10 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Hétvégi munkát ritkábban vállalna.'),
(47, 'Nagy Olivér', 'nagy.oliver@example.com', '+36301110037', '2026-08-07', 'F2', 'Jelentkezett', 'Diák', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(48, 'Kerekes Adrienn', 'kerekes.adrienn@example.com', '+36301110038', '2026-08-07', 'F3', 'Munkaruhára vár', 'Részmunkaidős', 'Hétfő, szerda és péntek délután elérhető.', '2026-08-09 00:00:00', '2026-08-13 00:00:00', NULL, NULL, 'S-es póló, 39-es cipő', NULL, 'Munkaruha kiadása még nem történt meg.'),
(49, 'Barna Zsombor', 'barna.zsombor@example.com', '+36301110039', '2026-08-08', 'Velence', 'Jelentkezett', 'Állandós', 'Teljesen rugalmas.', NULL, NULL, NULL, NULL, NULL, NULL, 'Friss jelentkező, még nem történt kapcsolatfelvétel.'),
(50, 'Császár Jázmin', 'csaszar.jazmin@example.com', '+36301110040', '2026-08-08', 'Siófok', 'Interjúra vár', 'Diák', 'Hétköznap 17:00 után és hétvégén egész nap.', '2026-08-12 00:00:00', NULL, NULL, NULL, NULL, NULL, 'Szeptembertől egyetemi órarendhez kell igazítani a beosztást.');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `felhasznalo`
--
ALTER TABLE `felhasznalo`
  ADD PRIMARY KEY (`id`),
  ADD KEY `nev` (`nev`,`email`,`etterem`);

--
-- Indexes for table `interju`
--
ALTER TABLE `interju`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `interju_interjuztatoid_unique` (`interjuztatoId`),
  ADD UNIQUE KEY `interju_jelentkezoid_unique` (`jelentkezoId`);

--
-- Indexes for table `jelentkezo`
--
ALTER TABLE `jelentkezo`
  ADD PRIMARY KEY (`id`),
  ADD KEY `nev` (`nev`,`etterem`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `felhasznalo`
--
ALTER TABLE `felhasznalo`
  MODIFY `id` bigint(20) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `interju`
--
ALTER TABLE `interju`
  MODIFY `id` bigint(20) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `jelentkezo`
--
ALTER TABLE `jelentkezo`
  MODIFY `id` bigint(20) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=51;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `interju`
--
ALTER TABLE `interju`
  ADD CONSTRAINT `interju_interjuztatoid_foreign` FOREIGN KEY (`interjuztatoId`) REFERENCES `felhasznalo` (`id`),
  ADD CONSTRAINT `interju_jelentkezoid_foreign` FOREIGN KEY (`jelentkezoId`) REFERENCES `jelentkezo` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
