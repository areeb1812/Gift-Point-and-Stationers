-- MySQL dump 10.13  Distrib 8.0.42, for Win64 (x86_64)
--
-- Host: localhost    Database: project
-- ------------------------------------------------------
-- Server version	9.3.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `cart`
--

DROP TABLE IF EXISTS `cart`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cart` (
  `CartID` int NOT NULL,
  `UserID` int DEFAULT NULL,
  PRIMARY KEY (`CartID`),
  KEY `UserID` (`UserID`),
  CONSTRAINT `cart_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `user` (`UserID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cart`
--

LOCK TABLES `cart` WRITE;
/*!40000 ALTER TABLE `cart` DISABLE KEYS */;
/*!40000 ALTER TABLE `cart` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cartitem`
--

DROP TABLE IF EXISTS `cartitem`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cartitem` (
  `CartItemID` int NOT NULL,
  `CartID` int DEFAULT NULL,
  `ProductID` int DEFAULT NULL,
  `Quantity` int DEFAULT NULL,
  PRIMARY KEY (`CartItemID`),
  KEY `CartID` (`CartID`),
  KEY `cartitem_ibfk_2` (`ProductID`),
  CONSTRAINT `cartitem_ibfk_1` FOREIGN KEY (`CartID`) REFERENCES `cart` (`CartID`),
  CONSTRAINT `cartitem_ibfk_2` FOREIGN KEY (`ProductID`) REFERENCES `product` (`ProductID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cartitem`
--

LOCK TABLES `cartitem` WRITE;
/*!40000 ALTER TABLE `cartitem` DISABLE KEYS */;
/*!40000 ALTER TABLE `cartitem` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `customerservice`
--

DROP TABLE IF EXISTS `customerservice`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customerservice` (
  `CustomerID` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) DEFAULT NULL,
  `UserID` int DEFAULT NULL,
  `PhoneNumber` varchar(45) DEFAULT NULL,
  `LoyaltyPoints` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`CustomerID`),
  UNIQUE KEY `UserID` (`UserID`),
  CONSTRAINT `customerservice_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `user` (`UserID`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customerservice`
--

LOCK TABLES `customerservice` WRITE;
/*!40000 ALTER TABLE `customerservice` DISABLE KEYS */;
INSERT INTO `customerservice` VALUES (2,'Mahad',NULL,'03215188723','100');
/*!40000 ALTER TABLE `customerservice` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orderitem`
--

DROP TABLE IF EXISTS `orderitem`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orderitem` (
  `OrderItemID` int NOT NULL AUTO_INCREMENT,
  `OrderID` int DEFAULT NULL,
  `ProductID` int DEFAULT NULL,
  `Quantity` int DEFAULT NULL,
  `UnitPrice` decimal(10,2) DEFAULT NULL,
  PRIMARY KEY (`OrderItemID`),
  KEY `orderitem_ibfk_2` (`ProductID`),
  KEY `orderitem_ibfk_1` (`OrderID`),
  CONSTRAINT `orderitem_ibfk_1` FOREIGN KEY (`OrderID`) REFERENCES `orders` (`OrderID`),
  CONSTRAINT `orderitem_ibfk_2` FOREIGN KEY (`ProductID`) REFERENCES `product` (`ProductID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orderitem`
--

LOCK TABLES `orderitem` WRITE;
/*!40000 ALTER TABLE `orderitem` DISABLE KEYS */;
INSERT INTO `orderitem` VALUES (7,1,7,2,1.95),(8,1,9,3,0.99),(10,3,5,2,2.10),(11,3,8,3,1.20),(12,3,9,8,0.99),(13,3,6,45,5.60),(14,4,1,2,2.50),(15,4,4,5,3.75),(16,5,1,2,2.50),(17,6,8,3,1.20),(18,6,13,6,1.99),(19,7,14,2,0.99),(20,7,21,1,1.30),(21,8,6,4,5.60),(22,8,12,1,5.99),(23,9,7,2,1.95);
/*!40000 ALTER TABLE `orderitem` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `OrderID` int NOT NULL AUTO_INCREMENT,
  `UserID` int DEFAULT NULL,
  `OrderDate` date DEFAULT NULL,
  `TotalAmount` decimal(10,2) DEFAULT NULL,
  PRIMARY KEY (`OrderID`),
  KEY `UserID` (`UserID`),
  CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `user` (`UserID`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,241462,'2025-05-24',6.87),(2,241462,'2025-05-27',4.20),(3,241462,'2025-05-27',267.72),(4,241462,'2025-05-27',23.75),(5,241462,'2025-05-29',5.00),(6,241462,'2025-05-30',15.54),(7,241462,'2025-05-30',3.28),(8,241462,'2025-05-30',28.39),(9,241462,'2025-06-10',3.90);
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `product`
--

DROP TABLE IF EXISTS `product`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `product` (
  `ProductID` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(45) DEFAULT NULL,
  `Description` varchar(255) DEFAULT NULL,
  `Price` decimal(10,2) DEFAULT NULL,
  `StockQty` int DEFAULT NULL,
  `UserID` int DEFAULT NULL,
  PRIMARY KEY (`ProductID`),
  KEY `UserID` (`UserID`),
  CONSTRAINT `product_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `user` (`UserID`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `product`
--

LOCK TABLES `product` WRITE;
/*!40000 ALTER TABLE `product` DISABLE KEYS */;
INSERT INTO `product` VALUES (1,'A4 Notebook','Stationery',2.50,118,NULL),(2,'Ball Pen','Stationery',0.80,300,NULL),(4,'Highlighter Set','Stationery',3.75,60,NULL),(5,'Marker Pack','Office Supplies',2.10,90,NULL),(6,'Sketchbook','Art Supplies',5.60,36,NULL),(7,'Graph Paper Pad','Stationery',1.95,108,NULL),(8,'Binder Clips (Box)','Office Supplies',1.20,47,NULL),(9,'Sticky Notes (Pack)','Office Supplies',0.99,130,NULL),(10,'Pencil Set','Stationery',1.50,200,NULL),(12,'Desk Organizer','Office Supplies',5.99,49,NULL),(13,'Mechanical Pencil','Stationery',1.99,94,NULL),(14,'Eraser Pack','Stationery',0.99,178,NULL),(15,'Gift Bag','Gifts',2.00,90,NULL),(16,'Greeting Card','Gifts',1.20,130,NULL),(17,'Water Bottle','Gifts',7.99,60,NULL),(18,'Marker Pen','Office Supplies',1.75,140,NULL),(19,'Scissors','Office Supplies',2.25,85,NULL),(20,'Sticky Flags','Stationery',1.80,110,NULL),(21,'Thank You Card','Gifts',1.30,104,NULL),(22,'Keychain','Gifts',3.00,70,NULL),(23,'Desk Calendar','Office Supplies',5.00,40,NULL),(24,'Mini Notebook','Stationery',1.99,160,NULL),(25,'Pencil Case','Stationery',4.75,60,NULL),(26,'Pen Holder','Office Supplies',6.25,45,NULL),(27,'Decorative Mug','Gifts',8.99,50,NULL),(28,'Mini Puzzle','Gifts',3.50,30,NULL),(29,'Color Pencils','Stationery',2.99,100,NULL),(30,'Crayons','Stationery',2.25,85,NULL),(31,'Craft Paper','Art Supplies',3.75,95,NULL),(32,'Diary 2025','Stationery',7.99,35,NULL),(33,'Washi Tape','Stationery',2.50,100,NULL),(34,'Pen Set','Gifts',12.50,25,NULL),(35,'Envelope Pack','Stationery',2.00,115,NULL),(36,'Gift Wrap Roll','Gifts',3.20,90,NULL),(37,'Bookmark','Stationery',1.25,130,NULL),(38,'Mini Lamp','Gifts',10.00,40,NULL),(39,'Sketch Pad','Art Supplies',5.50,55,NULL),(40,'Paper Punch','Office Supplies',4.25,60,NULL),(41,'Tote Bag','Gifts',6.75,70,NULL),(42,'Table Clock','Gifts',9.99,35,NULL),(43,'Art Set','Gifts',15.00,20,NULL),(44,'Pen Refills','Stationery',2.99,120,NULL),(45,'Mini Stapler Set','Office Supplies',3.25,85,NULL),(46,'Motivational Card','Gifts',1.75,90,NULL),(47,'Glue Stick','Stationery',1.20,150,NULL),(48,'Ruler 30cm','Stationery',0.99,140,NULL),(49,'Chocolates Box','Gifts',6.99,30,NULL),(50,'Photo Album','Gifts',9.50,25,NULL);
/*!40000 ALTER TABLE `product` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `user`
--

DROP TABLE IF EXISTS `user`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `UserID` int NOT NULL,
  `Name` varchar(45) DEFAULT NULL,
  `Password` varchar(45) DEFAULT NULL,
  `Role` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`UserID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES (241424,'Noor','Noor123','owner'),(241434,'Mahad','Mahad123','admin'),(241462,'Aruj','Aruj123','employee'),(241470,'Areeba','Areeba123','owner');
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-05-14 18:24:41
