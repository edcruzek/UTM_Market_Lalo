/*
 * Script: 02_seed_data_utm_market.sql
 * Autor: Gemini CLI (Senior Database Architect)
 * Fecha: 2026-02-19
 * Objetivo: Carga de 250 productos de alta rotación (Mercado Mexicano 2025)
 */

USE UTM_DeveloperCE;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;
BEGIN TRY
    -- Limpieza de datos previa (Idempotencia)
    -- Se usa DELETE por existir relaciones de FK en DetalleVenta
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Producto];
    
    -- Reiniciar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    SET IDENTITY_INSERT [dbo].[Producto] ON;

    PRINT 'Iniciando carga de productos...';

-- Lote 1: Refrescos (1-50)
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(1, N'Coca-Cola Original 600ml PET', '7501055300075', N'Coca-Cola', 20.00, 100),
(2, N'Coca-Cola Original 2.5L PET', '7501055304165', N'Coca-Cola', 42.00, 50),
(3, N'Coca-Cola Sin Az�car 600ml PET', '7501055355679', N'Coca-Cola', 19.00, 60),
(4, N'Pepsi Black 600ml PET', '7501031303120', N'Pepsi', 17.50, 80),
(5, N'Pepsi 600ml PET', '7501031302758', N'Pepsi', 18.00, 90),
(6, N'Sidral Mundet 600ml PET', '7501055310869', N'Mundet', 18.50, 70),
(7, N'Jarrito de Pi�a 600ml PET', '7501071110054', N'Jarritos', 15.00, 120),
(8, N'Jarrito de Tamarindo 600ml PET', '7501071110016', N'Jarritos', 15.00, 120),
(9, N'Jarrito de Mandarina 600ml PET', '7501071110030', N'Jarritos', 15.00, 120),
(10, N'Pe�afiel Agua Mineral 600ml PET', '7501045401348', N'Pe�afiel', 17.00, 100),
(11, N'Pe�afiel Twist Lim�n 600ml', '7501045402666', N'Pe�afiel', 18.00, 80),
(12, N'Sprite 600ml PET', '7501055305315', N'Sprite', 18.00, 70),
(13, N'Fanta Naranja 600ml PET', '7501055303748', N'Fanta', 18.00, 70),
(14, N'Fresca Toronja 600ml PET', '7501055305148', N'Fresca', 18.00, 70),
(15, N'Squirt Toronja 600ml PET', '7501045401218', N'Squirt', 18.50, 80),
(16, N'Mirinda 600ml PET', '7501031303106', N'Mirinda', 17.00, 80),
(17, N'7Up 600ml PET', '7501031302833', N'7Up', 17.00, 70),
(18, N'Agua Ciel 600ml PET', '7501055304721', N'Ciel', 12.00, 200),
(19, N'Agua Bonafont 600ml PET', '7501017004102', N'Bonafont', 13.00, 200),
(20, N'Agua Epura 600ml PET', '7501031301034', N'Epura', 11.50, 200),
(21, N'Jugo del Valle Manzana 413ml', '7501055315277', N'Del Valle', 18.50, 60),
(22, N'Jugo del Valle Durazno 413ml', '7501055315291', N'Del Valle', 18.50, 60),
(23, N'Jumex Mango 473ml Lata', '7501013111422', N'Jumex', 20.00, 50),
(24, N'Jumex Guayaba 473ml Lata', '7501013111415', N'Jumex', 20.00, 50),
(25, N'Gatorade Ponche 600ml', '7501031302529', N'Gatorade', 28.50, 40),
(26, N'Gatorade Naranja 600ml', '7501031302505', N'Gatorade', 28.50, 40),
(27, N'Powerade Moras 600ml', '7501055320530', N'Powerade', 27.50, 40),
(28, N'Fuze Tea Lim�n 600ml', '7501055311224', N'Fuze Tea', 22.00, 40),
(29, N'Arizona T� Verde 680ml Lata', '7501055314058', N'Arizona', 18.00, 60),
(30, N'Coca-Cola Original 3L PET', '7501055304851', N'Coca-Cola', 50.00, 30),
(31, N'Sprite 2L PET', '7501055305339', N'Sprite', 32.00, 30),
(32, N'Squirt 2L PET', '7501045401232', N'Squirt', 33.00, 30),
(33, N'Pe�afiel Fresa 600ml', '7501045401393', N'Pe�afiel', 18.50, 40),
(34, N'Topo Chico 355ml Vidrio', '7501055314560', N'Topo Chico', 22.00, 50),
(35, N'Sangr�a Casera 600ml PET', '7501045401560', N'Sangr�a Casera', 19.50, 40),
(36, N'Agua Ciel Gasificada 600ml', '7501055314546', N'Ciel', 16.00, 50),
(37, N'Agua Mineral Bonafont Levant� 600ml', '7501017005475', N'Bonafont', 17.00, 50),
(38, N'Pepsi 3L PET', '7501031302789', N'Pepsi', 45.00, 30),
(39, N'Mirinda 3L PET', '7501031302819', N'Mirinda', 42.00, 30),
(40, N'7Up 3L PET', '7501031302857', N'7Up', 42.00, 30),
(41, N'Jarrito de Lima-Lim�n 600ml', '7501071110047', N'Jarritos', 15.00, 80),
(42, N'Jarrito de Fruit Punch 600ml', '7501071110061', N'Jarritos', 15.00, 80),
(43, N'Manzanita Sol 600ml PET', '7501031302710', N'Manzanita Sol', 17.50, 60),
(44, N'Red Bull Energy Drink 250ml', '90024428', N'Red Bull', 65.00, 30),
(45, N'Monster Energy 473ml', '749940200000', N'Monster', 60.00, 30),
(46, N'Vive 100 Manzana 500ml', '7501049610012', N'Vive 100', 20.00, 100),
(47, N'Coca-Cola Original 235ml Vidrio', '7501055300013', N'Coca-Cola', 12.00, 100),
(48, N'Coca-Cola Light 600ml PET', '7501055300181', N'Coca-Cola', 19.00, 50),
(49, N'Del Valle Naranja 1L Tetra', '7501055302635', N'Del Valle', 28.00, 40),
(50, N'Jumex Pi�a 1L Tetra', '7501013111224', N'Jumex', 30.00, 40);

-- Lote 2: Refrescos (51-63) y Botanas (64-100)
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(51, N'Agua Bonafont 1.5L PET', '7501017004119', N'Bonafont', 22.00, 100),
(52, N'BeLight Jamaica 1L', '7501031303250', N'BeLight', 18.00, 50),
(53, N'Limonada Pe�afiel 2L', '7501045402680', N'Pe�afiel', 35.00, 30),
(54, N'Amper Energy Drink 473ml', '7503024843017', N'Amper', 25.00, 60),
(55, N'Volt Blue Energy 473ml', '7501049610166', N'Volt', 25.00, 60),
(56, N'Jumex Antiox 1L Tetra', '7501013111101', N'Jumex', 35.00, 30),
(57, N'Del Valle Frut C�tricos 2L', '7501055310623', N'Del Valle', 28.00, 40),
(58, N'Tampico Citrus Punch 1L', '7501071110023', N'Tampico', 16.00, 50),
(59, N'Coca-Cola Original 400ml PET', '7501055300068', N'Coca-Cola', 16.00, 80),
(60, N'Pepsi 1.5L PET', '7501031302772', N'Pepsi', 28.00, 50),
(61, N'Jarrito de Uva 600ml PET', '7501071110078', N'Jarritos', 15.00, 60),
(62, N'Agua Ciel 1L PET', '7501055304738', N'Ciel', 16.00, 100),
(63, N'Sidral Mundet 2L PET', '7501055310883', N'Mundet', 35.00, 30),
(64, N'Sabritas Sal 42g', '7501011115613', N'Sabritas', 20.00, 150),
(65, N'Sabritas Adobadas 42g', '7501011115620', N'Sabritas', 20.00, 120),
(66, N'Sabritas Crema y Especias 42g', '7501011115637', N'Sabritas', 20.00, 120),
(67, N'Doritos Nacho 58g', '7501011115651', N'Sabritas', 20.00, 150),
(68, N'Doritos Pizzerola 58g', '7501011115668', N'Sabritas', 20.00, 100),
(69, N'Cheetos Torciditos 52g', '7501011115682', N'Sabritas', 18.00, 180),
(70, N'Cheetos Puffs 42g', '7501011115699', N'Sabritas', 18.00, 150),
(71, N'Cheetos Flamin Hot 52g', '7501011115705', N'Sabritas', 18.50, 180),
(72, N'Ruffles Sal 50g', '7501011115712', N'Sabritas', 20.00, 120),
(73, N'Ruffles Queso 50g', '7501011115729', N'Sabritas', 20.00, 120),
(74, N'Tostitos Flamin Hot 65g', '7501011115736', N'Sabritas', 22.00, 100),
(75, N'Tostitos Salsa Verde 65g', '7501011115743', N'Sabritas', 22.00, 100),
(76, N'Fritos Sal y Lim�n 55g', '7501011115750', N'Sabritas', 18.00, 120),
(77, N'Fritos Chorizo y Queso 55g', '7501011115767', N'Sabritas', 18.00, 100),
(78, N'Pake-Tazo Mezcla 65g', '7501011115774', N'Sabritas', 25.00, 80),
(79, N'Pake-Tazo Queso 65g', '7501011115781', N'Sabritas', 25.00, 80),
(80, N'Barcel Takis Fuego 62g', '7501030467144', N'Barcel', 20.00, 150),
(81, N'Barcel Takis Original 62g', '7501030467151', N'Barcel', 20.00, 100),
(82, N'Barcel Chips Sal 42g', '7501030467168', N'Barcel', 22.00, 100),
(83, N'Barcel Chips Fuego 42g', '7501030467175', N'Barcel', 22.00, 100),
(84, N'Barcel Hot Nuts Original 50g', '7501030467182', N'Barcel', 18.00, 120),
(85, N'Barcel Hot Nuts Fuego 50g', '7501030467199', N'Barcel', 18.00, 120),
(86, N'Totis Donitas Sal y Lim�n 45g', '7501071110085', N'Totis', 12.00, 200),
(87, N'Totis Que Totis 50g', '7501071110092', N'Totis', 15.00, 150),
(88, N'Kranky Ricolino 40g', '7501030467205', N'Ricolino', 16.00, 100),
(89, N'Panditas Ricolino 45g', '7501030467212', N'Ricolino', 16.00, 150),
(90, N'Bubulubu Ricolino 35g', '7501030467229', N'Ricolino', 15.00, 120),
(91, N'Paleta Payaso 45g', '7501030467236', N'Ricolino', 22.00, 100),
(92, N'Sabritas Sal Familiar 160g', '7501011115798', N'Sabritas', 55.00, 40),
(93, N'Doritos Nacho Familiar 145g', '7501011115804', N'Sabritas', 55.00, 40),
(94, N'Ruffles Queso Familiar 150g', '7501011115811', N'Sabritas', 55.00, 40),
(95, N'Barcel Takis Fuego Familiar 150g', '7501030467243', N'Barcel', 52.00, 40),
(96, N'Cacahuates Mafer Saladito 65g', '7501011115828', N'Mafer', 25.00, 60),
(97, N'Cacahuates Mafer Enchilado 65g', '7501011115835', N'Mafer', 25.00, 60),
(98, N'Churrumais con Lim�n 50g', '7501011115842', N'Sabritas', 15.00, 150),
(99, N'Runners Barcel 60g', '7501030467250', N'Barcel', 18.00, 100),
(100, N'Barcel Papas Onduladas Sal 50g', '7501030467267', N'Barcel', 20.00, 100);

-- Lote 3: Botanas (101-113) y L�cteos (114-150)
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(101, N'Skwinkles Rellenos 26g', '7501011115859', N'Lucas', 14.00, 150),
(102, N'Pelon Pelo Rico 30g', '7501011115866', N'Lorena', 12.00, 200),
(103, N'Lucas Muecas Chamoy 24g', '7501011115873', N'Lucas', 15.00, 150),
(104, N'Mazap�n De La Rosa 28g', '7501021110003', N'De La Rosa', 8.00, 300),
(105, N'Pulparindo De La Rosa 14g', '7501021110010', N'De La Rosa', 6.00, 400),
(106, N'Paleta Vero Elote 16g', '7501030467274', N'Vero', 5.00, 500),
(107, N'Carlos V Chocolate 18g', '7501058610010', N'Nestle', 12.00, 200),
(108, N'Kinder Sorpresa 20g', '80052760', N'Ferrero', 35.00, 100),
(109, N'Snickers Chocolate 52g', '7501035041004', N'Mars', 25.00, 120),
(110, N'Milky Way 52g', '7501035041011', N'Mars', 25.00, 120),
(111, N'Barra de Chocolate Hershey Milk 40g', '7501021110027', N'Hershey', 22.00, 100),
(112, N'Chocolate Ferrero Rocher 3pzs', '80050278', N'Ferrero', 45.00, 50),
(113, N'M&Ms Chocolate con Cacahuate 49g', '7501035041028', N'Mars', 25.00, 100),
(114, N'Leche Lala Entera 1L Tetra', '7501020510019', N'Lala', 28.00, 100),
(115, N'Leche Lala Deslactosada 1L Tetra', '7501020510026', N'Lala', 30.00, 100),
(116, N'Leche Alpura Cl�sica 1L Tetra', '7501014101019', N'Alpura', 27.50, 100),
(117, N'Leche Alpura Deslactosada 1L Tetra', '7501014101026', N'Alpura', 29.50, 100),
(118, N'Leche Santa Clara Entera 1L Tetra', '7501055310012', N'Santa Clara', 32.00, 80),
(119, N'Leche Santa Clara Deslactosada 1L Tetra', '7501055310029', N'Santa Clara', 34.00, 80),
(120, N'Yoghurt Lala Fresa Bebible 220g', '7501020510033', N'Lala', 15.50, 150),
(121, N'Yoghurt Lala Durazno Bebible 220g', '7501020510040', N'Lala', 15.50, 150),
(122, N'Yoghurt Alpura Fresa Bebible 250g', '7501014101033', N'Alpura', 16.00, 150),
(123, N'Yoghurt Danone Fresa Bebible 220g', '7501032101015', N'Danone', 15.00, 150),
(124, N'Yoghurt DanUp Fresa 450g', '7501032101022', N'Danone', 25.00, 100),
(125, N'Yoghurt Yakult 80ml 5 Pack', '7501055310036', N'Yakult', 55.00, 60),
(126, N'Mantequilla Lala con Sal 90g', '7501020510057', N'Lala', 22.00, 80),
(127, N'Mantequilla Gloria con Sal 90g', '7501055310043', N'Gloria', 25.00, 80),
(128, N'Queso Panela Lala 200g', '7501020510064', N'Lala', 45.00, 50),
(129, N'Queso Oaxaca La Villita 200g', '7501014101040', N'La Villita', 55.00, 50),
(130, N'Queso Americano Nutrileche 140g', '7501020510071', N'Nutrileche', 22.00, 100),
(131, N'Crema Lala Acidificada 200ml', '7501020510088', N'Lala', 18.00, 100),
(132, N'Crema Alpura Acidificada 200ml', '7501014101057', N'Alpura', 18.00, 100),
(133, N'Leche Nutrileche 1L Tetra', '7501020510095', N'Nutrileche', 22.00, 150),
(134, N'Leche Nido Kinder 1+ 800g', '7501058610027', N'Nestle', 245.00, 30),
(135, N'Leche Carnation Clavel 360g Lata', '7501058610034', N'Nestle', 28.00, 100),
(136, N'Leche Condensada La Lechera 375g', '7501058610041', N'Nestle', 32.00, 100),
(137, N'Yoghurt Griego Oikos Natural 150g', '7501032101039', N'Danone', 22.00, 80),
(138, N'Yoghurt Chobani Fresa 150g', '81829001', N'Chobani', 35.00, 50),
(139, N'Media Crema Nestle 190g', '7501058610058', N'Nestle', 18.50, 120),
(140, N'Queso Philadelphia Original 190g', '7501020510101', N'Kraft', 48.00, 60),
(141, N'Choco Milk Bolsa 160g', '7501014101064', N'Choco Milk', 45.00, 80),
(142, N'Cal-C-Tose Bolsa 160g', '7501014101071', N'Cal-C-Tose', 45.00, 80),
(143, N'Leche Hershey Chocolate 200ml', '7501021110034', N'Hershey', 14.00, 150),
(144, N'Leche Santa Clara Helado Vainilla 200ml', '7501055310050', N'Santa Clara', 15.00, 150),
(145, N'Yoghurt Danonino Fresa 42g', '7501032101046', N'Danone', 8.50, 300),
(146, N'Queso Manchego Nochebuena 200g', '7501020510118', N'Nochebuena', 65.00, 40),
(147, N'Huevo Blanco San Juan 12pzs', '7501055310067', N'San Juan', 42.00, 50),
(148, N'Huevo Blanco El Calvario 12pzs', '7501055310074', N'El Calvario', 40.00, 50),
(149, N'Gelatina Dany Fresa 125g', '7501032101053', N'Danone', 12.00, 120),
(150, N'Flan Danette Vainilla 100g', '7501032101060', N'Danone', 14.00, 120);

-- Lote 4: Panader�a (151-188) y Abarrotes (189-200)
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(151, N'Yoghurt Licuado Lala Fresa 440g', '7501020510125', N'Lala', 28.00, 80),
(152, N'Pan Blanco Bimbo Grande 680g', '7501000111204', N'Bimbo', 55.00, 100),
(153, N'Pan Integral Bimbo Grande 620g', '7501000111211', N'Bimbo', 62.00, 80),
(154, N'Pan Blanco Bimbo Mediano 480g', '7501000111228', N'Bimbo', 45.00, 50),
(155, N'Donas Bimbo Espolvoreadas 4pzs', '7501000111235', N'Bimbo', 25.00, 120),
(156, N'Mantecadas Bimbo Vainilla 4pzs', '7501000111242', N'Bimbo', 28.00, 120),
(157, N'Bimbu�uelos Bimbo 6pzs', '7501000111259', N'Bimbo', 25.00, 100),
(158, N'Medias Noches Bimbo 8pzs', '7501000111266', N'Bimbo', 48.00, 100),
(159, N'Pan para Hot Dog Bimbo 8pzs', '7501000111273', N'Bimbo', 48.00, 80),
(160, N'Pan Tostado Bimbo Cl�sico 210g', '7501000111280', N'Bimbo', 38.00, 100),
(161, N'Barras de Fibra Bimbo 2pzs', '7501000111297', N'Bimbo', 18.00, 150),
(162, N'Gansito Marinela 50g', '7501000111303', N'Marinela', 23.00, 200),
(163, N'Ping�inos Marinela 2pzs 80g', '7501000111310', N'Marinela', 25.00, 180),
(164, N'Chocorroles Marinela 2pzs 80g', '7501000111327', N'Marinela', 25.00, 180),
(165, N'Submarinos Marinela Vainilla 3pzs', '7501000111334', N'Marinela', 22.00, 150),
(166, N'Barritas Marinela Fresa 67g', '7501000111341', N'Marinela', 20.00, 150),
(167, N'Napolitano Marinela 70g', '7501000111358', N'Marinela', 22.00, 120),
(168, N'Canelitas Marinela 120g', '7501000111365', N'Marinela', 25.00, 100),
(169, N'Triki Trakes Marinela 120g', '7501000111372', N'Marinela', 25.00, 100),
(170, N'Polvorones Marinela 113g', '7501000111389', N'Marinela', 25.00, 100),
(171, N'Galletas Marias Gamesa 170g', '7501000611117', N'Gamesa', 20.00, 200),
(172, N'Galletas Saladitas Gamesa 186g', '7501000611124', N'Gamesa', 22.00, 150),
(173, N'Galletas Chokis Gamesa 63g', '7501000611131', N'Gamesa', 18.00, 150),
(174, N'Galletas Emperador Chocolate 101g', '7501000611148', N'Gamesa', 22.00, 150),
(175, N'Galletas Arcoiris Gamesa 75g', '7501000611155', N'Gamesa', 20.00, 120),
(176, N'Galletas Mamut Gamesa 44g', '7501000611162', N'Gamesa', 12.00, 200),
(177, N'Pan Dulce Conchas Bimbo 2pzs', '7501000111396', N'Bimbo', 25.00, 80),
(178, N'Pan Dulce Orejas Bimbo 2pzs', '7501000111402', N'Bimbo', 25.00, 80),
(179, N'Tortillas de Harina T�a Rosa 10pzs', '7501000111419', N'T�a Rosa', 32.00, 150),
(180, N'Tortillinas T�a Rosa Ligeras 12pzs', '7501000111426', N'T�a Rosa', 35.00, 100),
(181, N'Pan Tostado Doble Fibra Bimbo', '7501000111433', N'Bimbo', 42.00, 80),
(182, N'Donas Marinela Glaseadas 4pzs', '7501000111440', N'Marinela', 25.00, 100),
(183, N'Galletas Ritz 89g', '7501000111457', N'Nabisco', 18.00, 150),
(184, N'Galletas Oreo Original 114g', '76222101', N'Nabisco', 22.00, 150),
(185, N'Galletas Chips Ahoy 114g', '76222102', N'Nabisco', 22.00, 120),
(186, N'Panqu� Bimbo Nuez 255g', '7501000111464', N'Bimbo', 55.00, 50),
(187, N'Pay de Pi�a Marinela 40g', '7501000111471', N'Marinela', 18.00, 120),
(188, N'Roles Bimbo Canela 3pzs', '7501000111488', N'Bimbo', 28.00, 100),
(189, N'Arroz SOS Blanco 900g', '7501000111495', N'SOS', 35.00, 100),
(190, N'Frijol Isadora Bayos Refritos 430g', '7501000111501', N'Isadora', 22.00, 150),
(191, N'Frijol La Sierra Bayos Refritos 440g', '7501000111518', N'La Sierra', 20.00, 150),
(192, N'Aceite Nutrioli Soya 850ml', '7501000111525', N'Nutrioli', 45.00, 100),
(193, N'Aceite 1-2-3 Mixto 1L', '7501000111532', N'1-2-3', 42.00, 100),
(194, N'At�n Herdez en Agua 130g', '7501001111111', N'Herdez', 22.00, 200),
(195, N'At�n Dolores en Agua 130g', '7501002222222', N'Dolores', 22.00, 200),
(196, N'Pasta Barilla Spaghetti 500g', '7501003333333', N'Barilla', 25.00, 150),
(197, N'Pasta La Moderna Codo No. 2 200g', '7501004444444', N'La Moderna', 12.00, 250),
(198, N'Pur� de Tomate Del Fuerte 210g', '7501005555555', N'Del Fuerte', 10.00, 200),
(199, N'Salsa Valentina Etiqueta Amarilla 370ml', '7501006666666', N'Valentina', 18.00, 150),
(200, N'Salsa Herdez Verde 210g', '7501007777777', N'Herdez', 18.00, 120);

-- Lote 5: Abarrotes (201-225) e Higiene (226-250)
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(201, N'Mayonesa McCormick con Lim�n 390g', '7501008888888', N'McCormick', 65.00, 80),
(202, N'Mostaza McCormick 210g', '7501009999999', N'McCormick', 22.00, 80),
(203, N'Ketchup Del Monte 320g', '7501010101010', N'Del Monte', 25.00, 80),
(204, N'Sopa Maruchan Pollo 64g vaso', '041789001211', N'Maruchan', 18.00, 300),
(205, N'Sopa Maruchan Camar�n 64g vaso', '041789001228', N'Maruchan', 18.00, 300),
(206, N'Az�car Standard 1kg Bolsa', '7501011111111', N'Gran Marca', 38.00, 100),
(207, N'Sal de Mesa La Fina 1kg', '7501012121212', N'La Fina', 18.00, 100),
(208, N'Caf� Nescaf� Cl�sico 120g', '7501013131313', N'Nestle', 85.00, 80),
(209, N'Caf� Soluble Legal 180g', '7501014141414', N'Legal', 65.00, 80),
(210, N'T� McCormick Manzanilla 25 sobres', '7501015151515', N'McCormick', 32.00, 100),
(211, N'Chocolate en Polvo Morelia 160g', '7501016161616', N'Morelia', 35.00, 100),
(212, N'Harina de Trigo San Antonio 1kg', '7501017171717', N'San Antonio', 25.00, 100),
(213, N'Harina de Ma�z Maseca 1kg', '7501018181818', N'Maseca', 24.00, 150),
(214, N'Mermelada McCormick Fresa 270g', '7501019191919', N'McCormick', 42.00, 80),
(215, N'Cereal Kellogg''s Corn Flakes 350g', '7501020202020', N'Kelloggs', 65.00, 60),
(216, N'Cereal Kellogg''s Zucaritas 300g', '7501021212121', N'Kelloggs', 68.00, 60),
(217, N'Avena Quaker Instant�nea 300g', '7501022222222', N'Quaker', 45.00, 100),
(218, N'Chiles Jalape�os La Coste�a 220g', '7501023232323', N'La Coste�a', 18.00, 150),
(219, N'Elote Dorado Herdez 220g', '7501024242424', N'Herdez', 18.00, 150),
(220, N'Consom� de Pollo Knorr 8 Cubos', '7501025252525', N'Knorr', 18.00, 200),
(221, N'Miel Carlota 300g', '7501026262626', N'Carlota', 75.00, 40),
(222, N'Galletas Salmas Sanissimo 144g', '7501000111549', N'Sanissimo', 38.00, 100),
(223, N'Barras Nature Valley Avena 42g', '016000413045', N'Nature Valley', 22.00, 100),
(224, N'Pan Molido Bimbo 210g', '7501000111556', N'Bimbo', 28.00, 100),
(225, N'Sustituto de Crema Coffe Mate 160g', '7501058610065', N'Nestle', 35.00, 100),
(226, N'Pasta Dental Colgate Triple Acci�n 75ml', '7501035252523', N'Colgate', 35.00, 150),
(227, N'Pasta Dental Crest Blancura 60ml', '7501001112223', N'Crest', 32.00, 120),
(228, N'Jab�n de Tocador Palmolive Natura 120g', '7501035252530', N'Palmolive', 22.00, 200),
(229, N'Jab�n de Tocador Zest Frescura 120g', '7501001112230', N'Zest', 20.00, 200),
(230, N'Shampoo Pantene Restauraci�n 200ml', '7501001112247', N'Pantene', 55.00, 100),
(231, N'Shampoo Head & Shoulders Limpieza 180ml', '7501001112254', N'H&S', 65.00, 100),
(232, N'Desodorante Rexona Clinical 48g', '7501001112261', N'Rexona', 85.00, 80),
(233, N'Desodorante Axe Black Aerosol 150ml', '7501001112278', N'Axe', 75.00, 80),
(234, N'Papel Higi�nico Regio Aires de Frescura 4 rollos', '7501001112285', N'Regio', 35.00, 150),
(235, N'Papel Higi�nico Cottonelle Elegance 4 rollos', '7501001112292', N'Cottonelle', 45.00, 120),
(236, N'Toallas Femeninas Kotex Nocturna 10pzs', '7501001112308', N'Kotex', 45.00, 150),
(237, N'Toallas Femeninas Always Suave 10pzs', '7501001112315', N'Always', 42.00, 150),
(238, N'Rastrillo Gillette Prestobarba 3 1pza', '7702018873760', N'Gillette', 35.00, 200),
(239, N'Crema Dental Sensodyne Original 75ml', '7501001112322', N'Sensodyne', 95.00, 50),
(240, N'Jab�n de Tocador Dove Original 100g', '7501001112339', N'Dove', 32.00, 150),
(241, N'Shampoo Savil� S�bila 180ml', '7501001112346', N'Savil�', 25.00, 150),
(242, N'Toallitas H�medas Huggies 80pzs', '7501001112353', N'Huggies', 55.00, 100),
(243, N'Detergente Ariel Power Liquid 1L', '7501001112360', N'Ariel', 65.00, 80),
(244, N'Detergente en Polvo Roma 1kg', '7501012752102', N'Roma', 42.00, 120),
(245, N'Jab�n de Lavander�a Zote Blanco 400g', '7501012752119', N'Zote', 28.00, 200),
(246, N'Suavizante Downy Libre Enjuague 800ml', '7501001112377', N'Downy', 55.00, 100),
(247, N'Cloro Cloralex Original 950ml', '7501012752126', N'Cloralex', 22.00, 150),
(248, N'Limpiador Fabuloso Lavanda 1L', '7501035252547', N'Fabuloso', 28.00, 120),
(249, N'Lavatrastes Salvo Lim�n 750ml', '7501001112384', N'Salvo', 45.00, 100),
(250, N'Esponja Scotch-Brite Multiusos 1pza', '7501023121212', N'Scotch-Brite', 18.00, 200);

    SET IDENTITY_INSERT [dbo].[Producto] OFF;

    -- Reseeding para sincronizar el contador con el �ltimo ID insertado (250)
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    PRINT 'Carga de 250 productos completada exitosamente.';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Error detectado: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO

