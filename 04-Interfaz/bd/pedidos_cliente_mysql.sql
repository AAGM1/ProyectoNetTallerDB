-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: localhost    Database: pedidos_cliente
-- ------------------------------------------------------
-- Server version	8.0.45

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `pedidos_cliente`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `pedidos_cliente` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `pedidos_cliente`;

--
-- Table structure for table `clientes`
--

DROP TABLE IF EXISTS `clientes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clientes` (
  `idCliente` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) NOT NULL,
  `telefono` varchar(20) DEFAULT NULL,
  `puntosTotales` int DEFAULT '0',
  PRIMARY KEY (`idCliente`),
  CONSTRAINT `chk_clientes_nombre` CHECK ((trim(`nombre`) <> _utf8mb4'')),
  CONSTRAINT `chk_clientes_nombre_sinnumeros` CHECK (regexp_like(`nombre`,_cp850'^[A-Za-z ]+$')),
  CONSTRAINT `chk_clientes_telefono` CHECK (regexp_like(`telefono`,_utf8mb4'^[0-9]{10}$'))
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clientes`
--

LOCK TABLES `clientes` WRITE;
/*!40000 ALTER TABLE `clientes` DISABLE KEYS */;
INSERT INTO `clientes` VALUES (1,'Jovanny','7341423605',15),(2,'Jose Miguel','7341423606',0),(3,'Annali','7341256359',0),(4,'AXEL GUZMAN','7331697956',5),(6,'JOSE PEREZ','1231231212',0),(7,'MARIO GOMEZ','1231122323',0),(8,'JOSE PEREZ','1231231212',20),(14,'JOSUE MORENO','1234567890',0);
/*!40000 ALTER TABLE `clientes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pedidos`
--

DROP TABLE IF EXISTS `pedidos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `pedidos` (
  `idPedido` int NOT NULL AUTO_INCREMENT,
  `idCliente` int DEFAULT NULL,
  `idProducto` int DEFAULT NULL,
  `unidades` int NOT NULL,
  `fecha` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `costoTotal` decimal(10,2) DEFAULT NULL,
  PRIMARY KEY (`idPedido`),
  KEY `idCliente` (`idCliente`),
  KEY `idProducto` (`idProducto`),
  CONSTRAINT `pedidos_ibfk_1` FOREIGN KEY (`idCliente`) REFERENCES `clientes` (`idCliente`) ON DELETE CASCADE,
  CONSTRAINT `pedidos_ibfk_2` FOREIGN KEY (`idProducto`) REFERENCES `productos` (`idProducto`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pedidos`
--

LOCK TABLES `pedidos` WRITE;
/*!40000 ALTER TABLE `pedidos` DISABLE KEYS */;
INSERT INTO `pedidos` VALUES (5,8,4,10,'2021-12-29 00:00:00',265.00),(6,4,3,2,'2026-11-29 13:20:04',8000.00),(7,1,2,4,'2026-11-29 13:23:56',2600.00),(8,8,3,10,'2026-11-30 18:38:47',40000.00),(9,4,3,3,'2026-11-30 18:55:14',11899.00),(10,4,4,15,'2026-11-30 19:02:27',395.50);
/*!40000 ALTER TABLE `pedidos` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_calcular_costo` BEFORE INSERT ON `pedidos` FOR EACH ROW BEGIN
    DECLARE precio DECIMAL(10,2);

    SELECT costo INTO precio
    FROM productos
    WHERE idProducto = NEW.idProducto;

    SET NEW.costoTotal = precio * NEW.unidades;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_descuento_puntos` BEFORE INSERT ON `pedidos` FOR EACH ROW BEGIN
    DECLARE v_puntos    INT;
    DECLARE v_descuento INT;

    SELECT puntosTotales INTO v_puntos
    FROM clientes
    WHERE idCliente = NEW.idCliente
    FOR UPDATE;

    
    SET v_descuento = LEAST(FLOOR(v_puntos / 10), FLOOR(NEW.costoTotal));

    IF v_descuento > 0 THEN
        SET NEW.costoTotal = NEW.costoTotal - v_descuento;

        UPDATE clientes
        SET puntosTotales = puntosTotales - (v_descuento * 10)
        WHERE idCliente = NEW.idCliente;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_actualizaciones` AFTER INSERT ON `pedidos` FOR EACH ROW BEGIN
    
    UPDATE productos
    SET existencias = existencias - NEW.unidades
    WHERE idProducto = NEW.idProducto;

    
    UPDATE clientes
    SET puntosTotales = puntosTotales +
        CASE
            WHEN NEW.costoTotal > 1500 THEN 15
            WHEN NEW.costoTotal >= 800 THEN 10
            ELSE 5
        END
    WHERE idCliente = NEW.idCliente;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_devolucion` AFTER DELETE ON `pedidos` FOR EACH ROW BEGIN
DECLARE puntos INT;
UPDATE productos
SET existencias = existencias + OLD.unidades
WHERE idProducto= OLD.idProducto;
SET puntos = CASE
WHEN OLD.costoTotal > 1500 THEN 15
WHEN OLD.costoTotal >= 800 THEN 10
ELSE 5
 END;
UPDATE clientes
SET puntosTotales = IF (puntosTotales >= puntos,puntosTotales - puntos,0)
WHERE idCliente = OLD.idCliente;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `productos`
--

DROP TABLE IF EXISTS `productos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `productos` (
  `idProducto` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) NOT NULL,
  `costo` decimal(10,2) NOT NULL,
  `existencias` int DEFAULT '0',
  PRIMARY KEY (`idProducto`),
  CONSTRAINT `chk_productos_existencias` CHECK ((`existencias` >= 0)),
  CONSTRAINT `chk_productos_nombre` CHECK ((trim(`nombre`) <> _utf8mb4''))
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `productos`
--

LOCK TABLES `productos` WRITE;
/*!40000 ALTER TABLE `productos` DISABLE KEYS */;
INSERT INTO `productos` VALUES (1,'Television',2500.00,70),(2,'Rasuradora',650.00,46),(3,'Robot Tesla',4000.00,5),(4,'LECHE ENTERA',26.50,75),(5,'CIGARROS',0.50,0);
/*!40000 ALTER TABLE `productos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary view structure for view `vw_objetos_bd`
--

DROP TABLE IF EXISTS `vw_objetos_bd`;
/*!50001 DROP VIEW IF EXISTS `vw_objetos_bd`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_objetos_bd` AS SELECT 
 1 AS `tipo`,
 1 AS `nombre`,
 1 AS `tabla`,
 1 AS `detalle`*/;
SET character_set_client = @saved_cs_client;

--
-- Dumping routines for database 'pedidos_cliente'
--
/*!50003 DROP FUNCTION IF EXISTS `fn_calcular_puntos` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` FUNCTION `fn_calcular_puntos`(p_total DECIMAL(10,2)) RETURNS int
    NO SQL
    DETERMINISTIC
BEGIN
    RETURN CASE
        WHEN p_total > 1500 THEN 15
        WHEN p_total >= 800 THEN 10
        ELSE 5
    END;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_devolver_pedido` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `sp_devolver_pedido`(IN p_idpedido INT)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pedidos WHERE idPedido = p_idpedido) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'EL PEDIDO NO EXISTE';
    END IF;

    DELETE FROM pedidos WHERE idPedido = p_idpedido;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_listar_pedidos` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `sp_listar_pedidos`()
BEGIN
    SELECT p.idPedido AS FOLIO, c.nombre AS CLIENTE, pr.nombre AS PRODUCTO,
           p.unidades AS UNIDADES, p.costoTotal AS TOTAL, p.fecha AS FECHA
    FROM pedidos p
    JOIN clientes c ON c.idCliente = p.idCliente
    JOIN productos pr ON pr.idProducto = p.idProducto
    ORDER BY p.idPedido DESC;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Current Database: `pedidos_cliente`
--

USE `pedidos_cliente`;

--
-- Final view structure for view `vw_objetos_bd`
--

/*!50001 DROP VIEW IF EXISTS `vw_objetos_bd`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = cp850 */;
/*!50001 SET character_set_results     = cp850 */;
/*!50001 SET collation_connection      = cp850_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_objetos_bd` AS select (case when (`information_schema`.`tables`.`TABLE_TYPE` = 'BASE TABLE') then 'TABLA' else 'VISTA' end) AS `tipo`,`information_schema`.`tables`.`TABLE_NAME` AS `nombre`,NULL AS `tabla`,NULL AS `detalle` from `information_schema`.`TABLES` where (`information_schema`.`tables`.`TABLE_SCHEMA` = 'pedidos_cliente') union all select (case when (`information_schema`.`routines`.`ROUTINE_TYPE` = 'FUNCTION') then 'FUNCION' else 'PROCEDIMIENTO' end) AS `Name_exp_5`,`information_schema`.`routines`.`ROUTINE_NAME` AS `ROUTINE_NAME`,NULL AS `NULL`,(case when (`information_schema`.`routines`.`ROUTINE_TYPE` = 'FUNCTION') then concat('REGRESA ',`information_schema`.`routines`.`DTD_IDENTIFIER`) end) AS `Name_exp_8` from `information_schema`.`ROUTINES` where (`information_schema`.`routines`.`ROUTINE_SCHEMA` = 'pedidos_cliente') union all select 'TRIGGER' AS `TRIGGER`,`information_schema`.`triggers`.`TRIGGER_NAME` AS `TRIGGER_NAME`,`information_schema`.`triggers`.`EVENT_OBJECT_TABLE` AS `EVENT_OBJECT_TABLE`,concat(`information_schema`.`triggers`.`ACTION_TIMING`,' ',`information_schema`.`triggers`.`EVENT_MANIPULATION`) AS `CONCAT(ACTION_TIMING, ' ', EVENT_MANIPULATION)` from `information_schema`.`TRIGGERS` where (`information_schema`.`triggers`.`TRIGGER_SCHEMA` = 'pedidos_cliente') */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-30 19:27:46
