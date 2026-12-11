USE `pharmacy_db`;
-- 1 Аптеки
CREATE TABLE `Pharmacies` (
  `pharmacy_id` int NOT NULL,
  `title` varchar(255),
  `address` varchar(255),
  `phone` varchar(32),
  `legal_entity` varchar(255),
  `license_number` varchar(64),
  PRIMARY KEY (`pharmacy_id`)
);


--2 Знижки
CREATE TABLE `Discounts` (
  `discount_id` int NOT NULL,
  `discount_percentage` decimal(5,2),
  `min_amount` int,
  PRIMARY KEY (`discount_id`)
);

--3 Покупці 
CREATE TABLE `Customers` (
  `customer_id` int NOT NULL,
  `Discount_id` int,
  `card_number` varchar(32),
  `phone` varchar(32),
  `accumulated_amount` decimal(12,2),
  PRIMARY KEY (`customer_id`),
  FOREIGN KEY (`Discount_id`) REFERENCES `Discounts`(`discount_id`)
);

--4 Виробники
CREATE TABLE `Manufacturers` (
  `manufacturer_id` int NOT NULL,
  `Name` varchar(255),
  `country` varchar(255),
  PRIMARY KEY (`manufacturer_id`)
);



--5 Медичні вироби
CREATE TABLE `Medical_Devices` (
  `Medical_Devices_id` int NOT NULL,
  `size_or_volume` varchar(100),
  `is_sterile` boolean,
  `material` varchar(100),
  PRIMARY KEY (`Medical_Devices_id`)
);

-- 6. Парафармацевтика
CREATE TABLE `Parapharmaceuticals` (
  `Parapharmaceuticals_id` int NOT NULL,
  `category` varchar(100),
  `volume_or_weight` varchar(100),
  `application_area` varchar(255),
  PRIMARY KEY (`Parapharmaceuticals_id`)
);

-- 7. Медична техніка
CREATE TABLE `Medical_Equipment` (
  `Medical_Equipment_id` int NOT NULL,
  `model` varchar(100),
  `purpose` varchar(255),
  `warranty_months` int,
  PRIMARY KEY (`Medical_Equipment_id`)
);

-- 8. Немедикаментозні товари
CREATE TABLE `Medical_Products` (
  `product_id` int NOT NULL,
  `product_name` varchar(255),
  `Medical_Devices_id` int,
  `Medical_Equipment_id` int,
  `Parapharmaceuticals_id` int,
  `price` decimal(12,2),
  `manufacturer_id` int,
  PRIMARY KEY (`product_id`),
  FOREIGN KEY (`manufacturer_id`) REFERENCES `Manufacturers`(`manufacturer_id`),
  FOREIGN KEY (`Medical_Devices_id`) REFERENCES `Medical_Devices`(`Medical_Devices_id`),
  FOREIGN KEY (`Parapharmaceuticals_id`) REFERENCES `Parapharmaceuticals`(`Parapharmaceuticals_id`),
  FOREIGN KEY (`Medical_Equipment_id`) REFERENCES `Medical_Equipment`(`Medical_Equipment_id`)
);

-- 9. Лікарські засоби
CREATE TABLE `Medications` (
  `medication_id` int NOT NULL,
  `drug_id` int UNIQUE,
  `trade_name` varchar(255),
  `is_prescription` boolean,
  `storage_type` varchar(64),
  `price` decimal(12,2),
  `manufacturer_id` int,
  PRIMARY KEY (`medication_id`),
  FOREIGN KEY (`manufacturer_id`) REFERENCES `Manufacturers`(`manufacturer_id`)
);

-- 10. Діючі речовини
CREATE TABLE `Active_Substances` (
  `substance_id` int NOT NULL,
  `substance_name` varchar(255),
  `pharmacological_group` varchar(255),
  PRIMARY KEY (`substance_id`)
);

-- 11. Склад препаратів
CREATE TABLE `Drug_Composition` (
  `substance_id` int NOT NULL,
  `drug_id` int NOT NULL,
  `dosage` decimal(10,2),
  `unit` varchar(64),
  PRIMARY KEY (`drug_id`, `substance_id`),
  FOREIGN KEY (`drug_id`) REFERENCES `Medications`(`drug_id`),
  FOREIGN KEY (`substance_id`) REFERENCES `Active_Substances`(`substance_id`)
);

-- 12. Залишки на складі аптек
CREATE TABLE `Pharmacy_Stock` (
  `stock_id` int NOT NULL,
  `pharmacy_id` int,
  `medication_id` int,
  `product_id` int,
  `quantity` int,
  PRIMARY KEY (`stock_id`),
  FOREIGN KEY (`pharmacy_id`) REFERENCES `Pharmacies`(`pharmacy_id`),
  FOREIGN KEY (`medication_id`) REFERENCES `Medications`(`medication_id`),
  FOREIGN KEY (`product_id`) REFERENCES `Medical_Products`(`product_id`)
);

-- 13. Статуси бронювання
CREATE TABLE `Status` (
  `status_id` int NOT NULL,
  `status_name` varchar(64),
  PRIMARY KEY (`status_id`)
);

-- 14. Замовлення (продажі)
CREATE TABLE `Orders` (
  `order_id` int NOT NULL,
  `customer_id` int,
  `pharmacy_id` int,
  `medication_id` int,
  `product_id` int,
  `quantity` int,
  `actual_price` decimal(12,2),
  `total_sum` decimal(12,2),
  `order_datetime` timestamp,
  PRIMARY KEY (`order_id`),
  FOREIGN KEY (`pharmacy_id`) REFERENCES `Pharmacies`(`pharmacy_id`),
  FOREIGN KEY (`customer_id`) REFERENCES `Customers`(`customer_id`),
  FOREIGN KEY (`medication_id`) REFERENCES `Medications`(`medication_id`),
  FOREIGN KEY (`product_id`) REFERENCES `Medical_Products`(`product_id`)
);

-- 15. Бронювання
CREATE TABLE `Reservations` (
  `reservation_id` int NOT NULL,
  `pharmacy_id` int,
  `customer_id` int,
  `medication_id` int,
  `product_id` int,
  `status_id` int,
  `reservation_datetime` timestamp,
  `expiry_datetime` timestamp,
  PRIMARY KEY (`reservation_id`),
  FOREIGN KEY (`pharmacy_id`) REFERENCES `Pharmacies`(`pharmacy_id`),
  FOREIGN KEY (`customer_id`) REFERENCES `Customers`(`customer_id`),
  FOREIGN KEY (`medication_id`) REFERENCES `Medications`(`medication_id`),
  FOREIGN KEY (`product_id`) REFERENCES `Medical_Products`(`product_id`),
  FOREIGN KEY (`status_id`) REFERENCES `Status`(`status_id`)
);

-- 16. Фармацевти
CREATE TABLE `Pharmacists` (
  `pharmacist_id` int NOT NULL,
  `pharmacy_id` int,
  `qualification` varchar(255),
  `shift_count` int,
  `salary` decimal(12,2),
  PRIMARY KEY (`pharmacist_id`),
  FOREIGN KEY (`pharmacy_id`) REFERENCES `Pharmacies`(`pharmacy_id`)
);

-- 17. Постачальники
CREATE TABLE `Suppliers` (
  `supplier_id` int NOT NULL,
  `company_name` varchar(255),
  `edrpou` varchar(16),
  `phone` varchar(32),
  `license_number` varchar(64),
  PRIMARY KEY (`supplier_id`)
);

-- 18. Поставки
CREATE TABLE `Supplies` (
  `supply_id` int NOT NULL,
  `supplier_id` int,
  `pharmacist_id` int,
  `pharmacy_id` int,
  `medication_id` int,
  `product_id` int,
  `ttn_number` varchar(64),
  `supply_date` date,
  `quantity_received` int,
  `purchase_price` decimal(12,2),
  `retail_price` decimal(12,2),
  `total_amount` decimal(12,2),
  PRIMARY KEY (`supply_id`),
  FOREIGN KEY (`pharmacist_id`) REFERENCES `Pharmacists`(`pharmacist_id`),
  FOREIGN KEY (`pharmacy_id`) REFERENCES `Pharmacies`(`pharmacy_id`),
  FOREIGN KEY (`supplier_id`) REFERENCES `Suppliers`(`supplier_id`),
  FOREIGN KEY (`medication_id`) REFERENCES `Medications`(`medication_id`),
  FOREIGN KEY (`product_id`) REFERENCES `Medical_Products`(`product_id`)
);

ALTER TABLE Orders 
ADD COLUMN pharmacist_id INT NULL AFTER customer_id,
ADD CONSTRAINT fk_orders_pharmacist 
    FOREIGN KEY (pharmacist_id) REFERENCES Pharmacists(pharmacist_id);

    UPDATE Orders 
SET pharmacist_id = (
    SELECT pharmacist_id 
    FROM Pharmacists 
    ORDER BY RAND() 
    LIMIT 1
)
WHERE pharmacist_id IS NULL;


--- редагування 

DROP TRIGGER IF EXISTS trg_update_customer_discount; -- додаємо тригер для знижок на основі суми замовлень клієнта

DELIMITER $$

DROP TRIGGER IF EXISTS trg_update_customer_discount;

CREATE TRIGGER trg_update_customer_discount -- додаємо тригер для оновлення знижки клієнта після вставки нового замовлення
AFTER INSERT ON Orders
FOR EACH ROW
BEGIN
    DECLARE v_new_total DECIMAL(12,2);
    DECLARE v_best_discount_id INT;

    IF NEW.customer_id IS NOT NULL THEN
        UPDATE Customers
        SET accumulated_amount = COALESCE(accumulated_amount, 0) + NEW.total_sum
        WHERE customer_id = NEW.customer_id;

        SELECT accumulated_amount INTO v_new_total
        FROM Customers
        WHERE customer_id = NEW.customer_id;

        SELECT discount_id INTO v_best_discount_id
        FROM Discounts
        WHERE min_amount <= v_new_total
        ORDER BY min_amount DESC, discount_percentage DESC
        LIMIT 1;

        IF v_best_discount_id IS NOT NULL THEN
            UPDATE Customers
            SET Discount_id = v_best_discount_id
            WHERE customer_id = NEW.customer_id;
        END IF;
    END IF;
END;

SHOW TRIGGERS LIKE 'Orders';