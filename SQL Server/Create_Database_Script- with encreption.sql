USE [master]
GO
/****** Object:  Database [BDMM]    Script Date: 10/30/2025 9:54:04 PM ******/
CREATE DATABASE [BDMM]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'BDMM', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\BDMM.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'BDMM_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\BDMM_log.ldf' , SIZE = 1056768KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [BDMM] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [BDMM].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [BDMM] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [BDMM] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [BDMM] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [BDMM] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [BDMM] SET ARITHABORT OFF 
GO
ALTER DATABASE [BDMM] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [BDMM] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [BDMM] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [BDMM] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [BDMM] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [BDMM] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [BDMM] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [BDMM] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [BDMM] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [BDMM] SET  DISABLE_BROKER 
GO
ALTER DATABASE [BDMM] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [BDMM] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [BDMM] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [BDMM] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [BDMM] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [BDMM] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [BDMM] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [BDMM] SET RECOVERY FULL 
GO
ALTER DATABASE [BDMM] SET  MULTI_USER 
GO
ALTER DATABASE [BDMM] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [BDMM] SET DB_CHAINING OFF 
GO
ALTER DATABASE [BDMM] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [BDMM] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [BDMM] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [BDMM] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'BDMM', N'ON'
GO
ALTER DATABASE [BDMM] SET QUERY_STORE = ON
GO
ALTER DATABASE [BDMM] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [BDMM]
GO
/****** Object:  UserDefinedFunction [dbo].[ConvertToDecimal12_2]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[ConvertToDecimal12_2] (@Input DECIMAL(12, 2))
RETURNS VARCHAR(15)
AS
BEGIN
    DECLARE @FormattedValue VARCHAR(15);
    
    -- Convert the decimal to a string, keeping two decimal places
    SET @FormattedValue = FORMAT(@Input, 'N2', 'de-DE');

    -- Return the formatted value
    RETURN @FormattedValue;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetAmountOfGoodsDamagedForProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetAmountOfGoodsDamagedForProduct]
(
    @ProductID INT,
	@InThisYear bit
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
    DECLARE @AmountOfGoods DECIMAL(11, 3);


Select @AmountOfGoods = Sum(PriceCost) From(

SELECT      Cast(  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(PurchaseInvoice.ProductID, MeasuringUnit.MeasuringUnit,
                             (SELECT        TOP (1) MU_Default.MeasuringUnit
                               FROM            Units AS U INNER JOIN
                                                         MeasuringUnit AS MU_Default ON U.MeasuringUnitID = MU_Default.MeasuringUnitID
                               WHERE        (U.ProductID = PurchaseInvoice.ProductID) AND (U.DefaultUnit = 1)), MovementDamagedGoods.Quantity) AS DECIMAL(11,2)) AS PriceCost
							   
FROM            MeasuringUnit INNER JOIN
                         MovementDamagedGoods ON MeasuringUnit.MeasuringUnitID = MovementDamagedGoods.MeasuringUnitID INNER JOIN
                         PurchaseInvoice ON MovementDamagedGoods.PurchaseInvoiceID = PurchaseInvoice.purchasesInvoiceID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID
						 Where  PurchaseInvoice.ProductID = @ProductID       AND (
          @InThisYear = 0 
          OR (YEAR(MovementDamagedGoods.DateOfDamage) = YEAR(GETDATE()) AND @InThisYear = 1)
      )
					 )R1




    RETURN @AmountOfGoods;


END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetAmountOfProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetAmountOfProduct]
(
    @ProductID INT,
    @MeasuringUnitName NVARCHAR(70),
    @Quantity DECIMAL(11, 3)
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 3);
    DECLARE @Size SMALLINT;
    DECLARE @RankSize TINYINT;
    DECLARE @RankDefaultUnit TINYINT;
	        DECLARE @DivisionOrMultiplication BIT = 0; -- new
    -- Get the RankSize for the given MeasuringUnitName
    SELECT @RankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @MeasuringUnitName 
    AND Products.ProductID = @ProductID;

    -- Set the initial amount based on the provided quantity
    SET @Amount = @Quantity;
	 
    SELECT TOP 1 @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID 	
		order by RankSize desc


		
if @RankDefaultUnit = @RankSize
    BEGIN
        RETURN @Amount;
    END

    -- Get the RankSize of the default unit
    SELECT @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE Units.DefaultUnit = 1 
    AND Products.ProductID = @ProductID;

    -- If RankDefaultUnit is less than RankSize (convert down)
    IF @RankDefaultUnit < @RankSize 
    BEGIN
        WHILE @RankSize > 1 
        BEGIN
            IF EXISTS(
                SELECT 1
                FROM Units 
                WHERE Units.ProductID = @ProductID 
                AND Units.DefaultUnit = 1
                AND Units.RankSize = @RankSize
            )
            BEGIN
                BREAK;
            END

            -- Get the size of the unit
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @RankSize;

            -- Adjust the amount
            SET @Amount = @Amount / @Size;

            -- Move to the next rank
            SET @RankSize = @RankSize - 1;
        END
    END
    ELSE
    BEGIN  
	
	   SET @DivisionOrMultiplication = 1;
        -- Convert up
        SET @RankSize = 1;
        WHILE @RankDefaultUnit != 0
        BEGIN
            -- Get the size of the unit
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @RankSize;

            -- Adjust the amount
            SET @Amount = @Amount * @Size;

            -- Move to the next rank and adjust the rank default unit
            SET @RankSize = @RankSize + 1;
            SET @RankDefaultUnit = @RankDefaultUnit - 1;
        ENd
    END
	 IF (@DivisionOrMultiplication = 1)
        BEGIN
           -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);
        END
    RETURN @Amount;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetAmountOfProductForChangeMeasuringUnit]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetAmountOfProductForChangeMeasuringUnit]
(
    @ProductID INT,
    @ToMeasuringUnitName NVARCHAR(70)
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);
    DECLARE @Size SMALLINT;
    DECLARE @RankSize TINYINT;
    DECLARE @RankDefaultUnit TINYINT;
    DECLARE @Quantity DECIMAL(11, 2);
	DECLARE @DivisionOrMultiplication bit = 0;

    -- Get the RankSize of the target measuring unit
    SELECT @RankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName 
    AND Products.ProductID = @ProductID;

    -- Get the quantity for the product
    SELECT @Quantity = Amount 
    FROM Products 
    WHERE ProductID = @ProductID;

    SET @Amount = @Quantity;

    -- Check if the default unit is the same as @ToMeasuringUnitName
  
   
    SELECT TOP 1 @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID 	
		order by RankSize desc

		if @RankDefaultUnit = @RankSize
    BEGIN
        RETURN @Amount;
    END

    -- Get the RankSize of the default unit
    SELECT @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE Units.DefaultUnit = 1 
    AND Products.ProductID = @ProductID;

    -- If the RankDefaultUnit is greater than RankSize (convert down)
    IF @RankDefaultUnit > @RankSize 
    BEGIN 
	SET @DivisionOrMultiplication = 0;
        WHILE @RankDefaultUnit > 1 
        BEGIN  
            IF @RankDefaultUnit = @RankSize 
            BEGIN
                BREAK;
            END

            -- Get the size for the current rank
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @RankDefaultUnit;

            SET @Amount = @Amount / @Size;
            SET @RankDefaultUnit = @RankDefaultUnit - 1;
        END
    END
    -- If the RankSize is greater than RankDefaultUnit (convert up)
    ELSE
    BEGIN
	SET @DivisionOrMultiplication = 1;
        WHILE @RankSize > @RankDefaultUnit
        BEGIN  
            -- Get the size for the current rank
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @RankSize;

            SET @Amount = @Amount * @Size;
            SET @RankSize = @RankSize - 1;
        END
    END
	if (@DivisionOrMultiplication = 1)
    begin

 -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);

    end 
    RETURN @Amount;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity]
(
    @ProductID INT,
    @FromMeasuringUnitName NVARCHAR(70),
    @ToMeasuringUnitName NVARCHAR(70),
    @Quantity DECIMAL(11, 2)
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 3) = @Quantity;
    DECLARE @Size SMALLINT;
    DECLARE @VFromRankSize TINYINT;
    DECLARE @VToRankSize TINYINT;
		DECLARE @DivisionOrMultiplication bit = 0;


    SELECT @VFromRankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @FromMeasuringUnitName 
    AND Products.ProductID = @ProductID;


    SELECT @VToRankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName 
    AND Products.ProductID = @ProductID;


    IF (@VFromRankSize = @VToRankSize)
    BEGIN
        RETURN @Amount;
    END

  
    IF @VFromRankSize > @VToRankSize 
    BEGIN
       
        WHILE @VFromRankSize > @VToRankSize 
        BEGIN  
       
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @VFromRankSize;

            
            SET @Amount = @Amount / @Size;

         
            SET @VFromRankSize = @VFromRankSize - 1;
        END
    END
    ELSE
    BEGIN
       
   SET @DivisionOrMultiplication = 1;
        WHILE @VFromRankSize < @VToRankSize 
        BEGIN  
         
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @VToRankSize;

          
            SET @Amount = @Amount * @Size;

            -- 
            SET @VToRankSize = @VToRankSize - 1;
        END
    END
	   if (@DivisionOrMultiplication = 1)
    begin

 -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);

    end

    RETURN @Amount;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetDamagedCostOfProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetDamagedCostOfProduct]
(
    @ProductID INT,
	@InThisYear bit
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
    DECLARE @PriceCost DECIMAL(11, 3);
  

  declare @MeasuringUnitSmallestUnit smallint;
  set @MeasuringUnitSmallestUnit =
(SELECT TOP 1    MeasuringUnit.MeasuringUnitID
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID
		order by RankSize desc
		)




SELECT   @PriceCost =
    sum (dbo.fn_GetPurchasePriceForProduct(
        @ProductID, 
        R1.UnitPriceInSmallerUnit, 
       @MeasuringUnitSmallestUnit, 
       @MeasuringUnitSmallestUnit, 
        R1.Quantity

    )) 
FROM (
SELECT        PurchaseInvoice.UnitPriceInSmallerUnit, 
        PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, 
        MovementDamagedGoods.MeasuringUnitID AS SoldMeasuringUnitID, 
        MovementDamagedGoods.Quantity
FROM            PurchaseInvoice INNER JOIN
                         MovementDamagedGoods ON PurchaseInvoice.purchasesInvoiceID = MovementDamagedGoods.PurchaseInvoiceID

						 Where  PurchaseInvoice.ProductID = @ProductID
						  AND (
           @InThisYear = 0 
           OR (YEAR(MovementDamagedGoods.DateOfDamage) = YEAR(GETDATE()) AND @InThisYear = 1)
      ))  R1;

 
	RETURN ROUND(COALESCE(@PriceCost, 0), 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetDefaultUnitOfMeasure]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetDefaultUnitOfMeasure] (@ProductID int)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @MeasuringUnit NVARCHAR(50);

 

		SELECT @MeasuringUnit = MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID Where ProductID = 
						@ProductID and Units.DefaultUnit = 1

    RETURN @MeasuringUnit;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetInventoryValueOfTheItem]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetInventoryValueOfTheItem]
(
    @ItemID smallint
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);

   SELECT      @Amount = sum(PurchaseInvoice.RemainingQuantity * PurchaseInvoice.UnitPriceInSmallerUnit)
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID
						 where Orders.ReceivingStatus = 1 and PurchaseInvoice.RemainingQuantity > 0 and Items.ItemID = @ItemID 
  RETURN ROUND(COALESCE(@Amount, 0), 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetInventoryValueOfTheProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetInventoryValueOfTheProduct]
(
    @ProductID INT
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);

   SELECT     @Amount =  Sum(   PurchaseInvoice.RemainingQuantity * PurchaseInvoice.UnitPriceInSmallerUnit)
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID
						 where Orders.ReceivingStatus = 1 and PurchaseInvoice.RemainingQuantity > 0 and PurchaseInvoice.ProductID = @ProductID 

  RETURN ROUND(COALESCE(@Amount, 0), 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetInventoryValueOfTheSection]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetInventoryValueOfTheSection]
(
    @SectionID tinyint
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);
SELECT   @Amount = SUM(PurchaseInvoice.RemainingQuantity * PurchaseInvoice.UnitPriceInSmallerUnit) 
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID
						 where Orders.ReceivingStatus = 1 and PurchaseInvoice.RemainingQuantity > 0 and  Sections.SectionID = @SectionID 

  RETURN ROUND(COALESCE(@Amount, 0), 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetInventoryValueOfTheWareHouse]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetInventoryValueOfTheWareHouse]
(
    @WareHouseID tinyint
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);
	
	SELECT      @Amount =  SUM(PurchaseInvoice.RemainingQuantity * PurchaseInvoice.UnitPriceInSmallerUnit) 
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
						 where Orders.ReceivingStatus = 1 and PurchaseInvoice.RemainingQuantity > 0 and  WareHouse.WareHouseID = @WareHouseID 

  RETURN ROUND(COALESCE(@Amount, 0), 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetItemSales]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create FUNCTION [dbo].[fn_GetItemSales]
(
    @ItemID smallINT,
    @InThisYear BIT
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);
SELECT     @Amount =   SUM(SalesInvoice.TotalPrice) 
FROM            SalesInvoice INNER JOIN
                         Sales ON SalesInvoice.SaleID = Sales.SaleID INNER JOIN
                         Products ON SalesInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID
WHERE        (SalesInvoice.IsActive = 1) AND (Sales.ReceivingStatus IS NULL OR
                         Sales.ReceivingStatus = 1)
      AND Items.ItemID = @ItemID
      AND (
          @InThisYear = 0 
          OR (YEAR(Sales.SaleDate) = YEAR(GETDATE()) AND @InThisYear = 1)
      );

    RETURN COALESCE(@Amount, 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPriceCostByIemID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetPriceCostByIemID]
(
    @ItemID smallint,
    @InThisYear BIT
)
RETURNS DECIMAL(12, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(12, 2);

    -- Calculate the total sales amount for the specified product
    SELECT 
        @Amount = SUM(PurchaseInvoice.TotalPrice)
FROM            PurchaseInvoice INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID
						 WHERE Items.ItemID = @ItemID and Orders.ReceivingStatus = 1 
        AND (@InThisYear = 0 OR YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE()));

    -- Return the calculated amount, defaulting to 0 if NULL
  RETURN ROUND(COALESCE(@Amount, 0), 0);
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPriceCostByItemID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetPriceCostByItemID]
(
    @ItemID smallint,
    @InThisYear BIT
)
RETURNS DECIMAL(12, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(12, 2);
	 
SELECT @Amount =
    sum (dbo.fn_GetPurchasePriceForProduct(
        R1.ProductID, 
        R1.UnitPrice, 
        R1.PurchaseMeasuringUnitID, 
        R1.SoldMeasuringUnitID, 
        R1.Quantity
    )) 
FROM (
SELECT   PurchaseInvoice.ProductID , PurchaseInvoice.UnitPrice, PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, MovementsOfGoodsSold.MeasuringUnitID AS SoldMeasuringUnitID, MovementsOfGoodsSold.Quantity
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         MovementsOfGoodsSold ON PurchaseInvoice.purchasesInvoiceID = MovementsOfGoodsSold.PurchaseInvoiceID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID
    WHERE 
        Items.ItemID = @ItemID 
        AND Orders.ReceivingStatus = 1
        -- Uncomment the next line if you need to filter by year
         AND (@InThisYear = 0 OR YEAR(MovementsOfGoodsSold.SaleDate) = YEAR(GETDATE()))
) AS R1;

    -- Return the calculated amount, defaulting to 0 if NULL
    RETURN COALESCE(@Amount, 0);
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPriceCostByProductID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetPriceCostByProductID]
(
    @ProductID int,
    @InThisYear BIT
)
RETURNS DECIMAL(12, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(12, 2);
	 
SELECT @Amount =
    sum (dbo.fn_GetPurchasePriceForProduct(
        @ProductID, 
        R1.UnitPrice, 
        R1.PurchaseMeasuringUnitID, 
        R1.SoldMeasuringUnitID, 
        R1.Quantity
    )) 
FROM (
    SELECT   
        PurchaseInvoice.UnitPrice, 
        PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, 
        MovementsOfGoodsSold.MeasuringUnitID AS SoldMeasuringUnitID, 
        MovementsOfGoodsSold.Quantity
    FROM 
        PurchaseInvoice
    INNER JOIN 
        Orders ON PurchaseInvoice.OrderID = Orders.OrderID
    INNER JOIN 
        MovementsOfGoodsSold ON PurchaseInvoice.PurchasesInvoiceID = MovementsOfGoodsSold.PurchaseInvoiceID
    WHERE 
        PurchaseInvoice.ProductID = @ProductID 
        AND Orders.ReceivingStatus = 1
        -- Uncomment the next line if you need to filter by year
         AND (@InThisYear = 0 OR YEAR(MovementsOfGoodsSold.SaleDate) = YEAR(GETDATE()))
) AS R1;

    -- Return the calculated amount, defaulting to 0 if NULL
  RETURN ROUND(COALESCE(@Amount, 0), 0);
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPriceCostBySectionID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetPriceCostBySectionID]
(
    @SectionID smallint,
    @InThisYear BIT
)
RETURNS DECIMAL(12, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(12, 2);
	 
SELECT @Amount =
    sum (dbo.fn_GetPurchasePriceForProduct(
        R1.ProductID, 
        R1.UnitPrice, 
        R1.PurchaseMeasuringUnitID, 
        R1.SoldMeasuringUnitID, 
        R1.Quantity
    )) 
FROM (
SELECT   
                         PurchaseInvoice.ProductID, PurchaseInvoice.UnitPrice, PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, MovementsOfGoodsSold.MeasuringUnitID AS SoldMeasuringUnitID, 
                         MovementsOfGoodsSold.Quantity
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         MovementsOfGoodsSold ON PurchaseInvoice.purchasesInvoiceID = MovementsOfGoodsSold.PurchaseInvoiceID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID
    WHERE 
        Sections.SectionID = @SectionID 
        AND Orders.ReceivingStatus = 1
        -- Uncomment the next line if you need to filter by year
         AND (@InThisYear = 0 OR YEAR(MovementsOfGoodsSold.SaleDate) = YEAR(GETDATE()))
) AS R1;

    -- Return the calculated amount, defaulting to 0 if NULL
  RETURN ROUND(COALESCE(@Amount, 0), 0);
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPriceCostForAllDepartment]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetPriceCostForAllDepartment]
( 
    @StartDate DATE,
    @EndDate DATE
)
RETURNS DECIMAL(12, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(12, 2);

    SELECT @Amount =
        SUM(
            dbo.fn_GetPurchasePriceForProduct(
                R1.ProductID, 
                R1.UnitPrice, 
                R1.PurchaseMeasuringUnitID, 
                R1.SoldMeasuringUnitID, 
                R1.Quantity
            )
        )
    FROM (
SELECT DISTINCT 
                         PurchaseInvoice.ProductID, PurchaseInvoice.UnitPrice, PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, MovementsOfGoodsSold.MeasuringUnitID AS SoldMeasuringUnitID, 
                         MovementsOfGoodsSold.Quantity
FROM            Sections CROSS JOIN
                         PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         MovementsOfGoodsSold ON PurchaseInvoice.purchasesInvoiceID = MovementsOfGoodsSold.PurchaseInvoiceID
        WHERE 
            Orders.ReceivingStatus = 1
            AND MovementsOfGoodsSold.SaleDate BETWEEN @StartDate AND @EndDate
    ) AS R1;
	  RETURN ROUND(COALESCE(@Amount, 0), 0);
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetProductPurchaseCosts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetProductPurchaseCosts]
(
    @ProductID INT,
    @InThisYear BIT
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);

SELECT     @Amount=   SUM(PurchaseInvoice.TotalPrice) 
FROM            Orders INNER JOIN
                         PurchaseInvoice ON Orders.OrderID = PurchaseInvoice.OrderID
    WHERE Orders.ReceivingStatus = 1 
      AND PurchaseInvoice.ProductID = @ProductID
      AND (
          @InThisYear = 0 
          OR (YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE()) AND @InThisYear = 1)
      );
	    RETURN ROUND(COALESCE(@Amount, 0), 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetProductSales]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetProductSales]
(
    @ProductID INT,
    @InThisYear BIT
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);

SELECT   @Amount =  sum(   SalesInvoice.TotalPrice )
FROM            SalesInvoice INNER JOIN
                         Sales ON SalesInvoice.SaleID = Sales.SaleID
    WHERE SalesInvoice.IsActive = 1  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  
      AND SalesInvoice.ProductID = @ProductID
      AND (
          @InThisYear = 0 
          OR (YEAR(Sales.SaleDate) = YEAR(GETDATE()) AND @InThisYear = 1)
      );

    RETURN COALESCE(@Amount, 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPurchasePriceForProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetPurchasePriceForProduct]
(
    @ProductID INT,
	@MainPurchasePricePerUnit DECIMAL(11, 2), -- MainPurchasePrice
	@MainMeasuringUnitID smallint, -- MainPurchaseMeasuringUnite
    @MeasuringUnitSaleID smallint, -- MeasuringUnitSales
    @Quantity DECIMAL(7, 3) -- QuantitySales
) 
RETURNS DECIMAL(11, 2)
AS
BEGIN


 
     IF @MainMeasuringUnitID = @MeasuringUnitSaleID  
     BEGIN
         RETURN  @Quantity * @MainPurchasePricePerUnit;
     END
	  
    DECLARE @Price DECIMAL(11, 2);
    DECLARE @Size SMALLINT;
    DECLARE @RankSize TINYINT;
    DECLARE @RankDefaultUnit TINYINT;

    -- Get RankSize
    SELECT @RankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnitID =  @MainMeasuringUnitID
    AND Products.ProductID = @ProductID;

    -- Get RankDefaultUnit
    SELECT @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnitID =  @MeasuringUnitSaleID
    AND Products.ProductID = @ProductID;
	 
    SET @Price = @MainPurchasePricePerUnit;

    IF @RankDefaultUnit > @RankSize 
    BEGIN
        SET @RankSize = 1;
        WHILE @RankDefaultUnit != 0 
        BEGIN
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @RankSize;

            SET @Price = @Price / @Size;
            SET @RankDefaultUnit = @RankDefaultUnit - 1;
            SET @RankSize = @RankSize + 1;
        END
    END
    ELSE
    BEGIN
        SET @RankDefaultUnit = @RankSize;
        SET @RankSize = 1;
        WHILE @RankDefaultUnit != 0
        BEGIN
            SELECT @Size = Units.Size
            FROM Units 
            WHERE Units.ProductID = @ProductID 
            AND Units.RankSize = @RankSize;

            SET @Price = @Price * @Size;
            SET @RankSize = @RankSize + 1;
            SET @RankDefaultUnit = @RankDefaultUnit - 1;
        END
    END
 	Set @Price = @Quantity * @Price;
    RETURN @Price;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetSalesAmountForProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetSalesAmountForProduct]
(
    @ProductID INT,
    @InThisYear BIT
)
RETURNS DECIMAL(11, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(11, 2);

    -- Calculate the total sales amount for the specified product
    SELECT 
        @Amount = SUM(ISNULL(
            dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
                @ProductID, -- Product ID
                MeasuringUnit.MeasuringUnit, -- From Measuring Unit Name
			    dbo.fn_GetDefaultUnitOfMeasure(@ProductID), -- To Measuring Unit Name
                CAST(SalesInvoice.Amount AS DECIMAL(11, 3)) -- Quantity
            ), 
            0 -- Default value if NULL
        ))
    FROM Sales
    INNER JOIN SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID
    INNER JOIN MeasuringUnit ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
    WHERE 
        SalesInvoice.ProductID = @ProductID 
        AND SalesInvoice.IsActive = 1
        AND (@InThisYear = 0 OR YEAR(Sales.SaleDate) = YEAR(GETDATE()));


	  
    -- Return the calculated amount, defaulting to 0 if NULL
    RETURN COALESCE(@Amount, 0);
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetSmallestUnitForProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create FUNCTION [dbo].[fn_GetSmallestUnitForProduct]
(
    @ProductID  INT 
)
RETURNS nvarchar(70)
AS
BEGIN
    DECLARE @Unit nvarchar(70)

	set @Unit =
(SELECT TOP 1   MeasuringUnit.MeasuringUnit
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID 	
		order by RankSize desc
)
    RETURN @Unit;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTheCostOfTheDamagedInAllDepartments]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetTheCostOfTheDamagedInAllDepartments]
(
    @StartDate DATE,
    @EndDate DATE
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
    DECLARE @PriceCost DECIMAL(11, 3);
  
    SELECT @PriceCost =
        SUM(
            dbo.fn_GetPurchasePriceForProduct(
                R1.ProductID, 
                R1.UnitPrice, 
                R1.PurchaseMeasuringUnitID, 
                R1.SoldMeasuringUnitID, 
                R1.Quantity
            )
        )
    FROM (
        SELECT
            PurchaseInvoice.ProductID, 
            PurchaseInvoice.UnitPrice, 
            PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, 
            MovementDamagedGoods.MeasuringUnitID AS SoldMeasuringUnitID, 
            MovementDamagedGoods.Quantity
        FROM 
            PurchaseInvoice 
        INNER JOIN
            MovementDamagedGoods ON PurchaseInvoice.purchasesInvoiceID = MovementDamagedGoods.PurchaseInvoiceID
        WHERE 
            (MovementDamagedGoods.DateOfDamage BETWEEN @StartDate AND @EndDate)
    ) R1;

    RETURN @PriceCost;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTheCostOfTheDamagedInTheItem]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetTheCostOfTheDamagedInTheItem]
(
    @ItemID smallint,
	@InThisYear bit
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
     DECLARE @PriceCost DECIMAL(11, 3);
  
SELECT    @PriceCost =
    sum (dbo.fn_GetPurchasePriceForProduct(
        R1.ProductID, 
        R1.UnitPrice, 
        R1.PurchaseMeasuringUnitID, 
        R1.SoldMeasuringUnitID, 
        R1.Quantity
    )) 
FROM (
SELECT   PurchaseInvoice.ProductID ,     PurchaseInvoice.UnitPrice, PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, MovementDamagedGoods.MeasuringUnitID AS SoldMeasuringUnitID, MovementDamagedGoods.Quantity
FROM            PurchaseInvoice INNER JOIN
                         MovementDamagedGoods ON PurchaseInvoice.purchasesInvoiceID = MovementDamagedGoods.PurchaseInvoiceID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID
						 Where  Items.ItemID = @ItemID
						  AND (
           @InThisYear = 0 
           OR (YEAR(MovementDamagedGoods.DateOfDamage) = YEAR(GETDATE()) AND @InThisYear = 1)
      ))  R1;

    RETURN @PriceCost;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTheCostOfTheDamagedInTheSection]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[fn_GetTheCostOfTheDamagedInTheSection]
(
    @SectionID tinyint,
	@InThisYear bit
)
RETURNS DECIMAL(11, 3)
AS
BEGIN
    DECLARE @PriceCost DECIMAL(11, 3);
  
SELECT    @PriceCost =
    sum (dbo.fn_GetPurchasePriceForProduct(
        R1.ProductID, 
        R1.UnitPrice, 
        R1.PurchaseMeasuringUnitID, 
        R1.SoldMeasuringUnitID, 
        R1.Quantity
    )) 
FROM (
SELECT        PurchaseInvoice.ProductID, PurchaseInvoice.UnitPrice, PurchaseInvoice.MeasuringUnitID AS PurchaseMeasuringUnitID, MovementDamagedGoods.MeasuringUnitID AS SoldMeasuringUnitID, 
                         MovementDamagedGoods.Quantity
FROM            PurchaseInvoice INNER JOIN
                         MovementDamagedGoods ON PurchaseInvoice.purchasesInvoiceID = MovementDamagedGoods.PurchaseInvoiceID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID
						 Where  Sections.SectionID = @SectionID
						  AND (
           @InThisYear = 0 
           OR (YEAR(MovementDamagedGoods.DateOfDamage) = YEAR(GETDATE()) AND @InThisYear = 1)
      ))  R1;

    RETURN @PriceCost;
END
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTotalProductImports]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetTotalProductImports]
(
    @ProductID INT,
    @ToMeasuringUnitName NVARCHAR(70),
    @InThisYear BIT
)
RETURNS DECIMAL(8, 2)
AS
BEGIN
    DECLARE @Amount DECIMAL(8, 2);

    SELECT @Amount = SUM(
        dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
            @ProductID,
           dbo.fn_GetSmallestUnitForProduct(@ProductID),
            @ToMeasuringUnitName,
            PurchaseInvoice.QuantityInSmallerUnit
        )
    )
    FROM Orders 
    INNER JOIN PurchaseInvoice ON Orders.OrderID = PurchaseInvoice.OrderID 
    INNER JOIN Products ON PurchaseInvoice.ProductID = Products.ProductID 
    INNER JOIN MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
    WHERE Orders.ReceivingStatus = 1 
      AND Products.ProductID = @ProductID
      AND (
          @InThisYear = 0 
          OR (YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE()) AND @InThisYear = 1)
      );

    RETURN COALESCE(@Amount, 0);
END
GO
/****** Object:  UserDefinedFunction [dbo].[FormatNumberWithCommas]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[FormatNumberWithCommas] (@Number DECIMAL(14, 3)) 
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @FormattedNumber NVARCHAR(50);

    -- Format the number with commas and include decimals
    SET @FormattedNumber = FORMAT(@Number, 'N', 'en-US');

    -- Remove trailing zeros after the decimal point
    IF CHARINDEX('.', @FormattedNumber) > 0
    BEGIN
        -- Remove trailing zeros
        SET @FormattedNumber = REVERSE(SUBSTRING(REVERSE(@FormattedNumber), PATINDEX('%[^0]%', REVERSE(@FormattedNumber)), LEN(@FormattedNumber)));

        -- If the last character is a decimal point, remove it
        IF RIGHT(@FormattedNumber, 1) = '.'
        BEGIN
            SET @FormattedNumber = LEFT(@FormattedNumber, LEN(@FormattedNumber) - 1);
        END
    END

    RETURN @FormattedNumber;
END
GO
/****** Object:  UserDefinedFunction [dbo].[FormatNumberWithCommasChar]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE FUNCTION [dbo].[FormatNumberWithCommasChar] (@Number NVARCHAR(40)) 
RETURNS NVARCHAR(50)
AS
BEGIN

 
     DECLARE @DecimalNumber DECIMAL(14,3) = TRY_CAST(REPLACE(@Number, ',', '') AS DECIMAL(12,3));
 
 DECLARE @FormattedNumber NVARCHAR(50);

    -- Format the number with commas and include decimals
    SET @FormattedNumber = FORMAT(@DecimalNumber, 'N', 'en-US');

    -- Remove trailing zeros after the decimal point
    IF CHARINDEX('.', @FormattedNumber) > 0
    BEGIN
        -- Remove trailing zeros
        SET @FormattedNumber = REVERSE(SUBSTRING(REVERSE(@FormattedNumber), PATINDEX('%[^0]%', REVERSE(@FormattedNumber)), LEN(@FormattedNumber)));

        -- If the last character is a decimal point, remove it
        IF RIGHT(@FormattedNumber, 1) = '.'
        BEGIN
            SET @FormattedNumber = LEFT(@FormattedNumber, LEN(@FormattedNumber) - 1);
        END
    END

    RETURN @FormattedNumber;
END
GO
/****** Object:  UserDefinedFunction [dbo].[FormatTime12Hour]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[FormatTime12Hour] (@Time TIME)
RETURNS VARCHAR(8)
AS
BEGIN
    DECLARE @FormattedTime VARCHAR(8);

    SET @FormattedTime = 
        RIGHT('0' + CAST(CASE 
                            WHEN DATEPART(HOUR, @Time) = 0 THEN 12
                            WHEN DATEPART(HOUR, @Time) > 12 THEN DATEPART(HOUR, @Time) - 12
                            ELSE DATEPART(HOUR, @Time)
                        END AS VARCHAR), 2) 
        + ':' +
        RIGHT('0' + CAST(DATEPART(MINUTE, @Time) AS VARCHAR), 2) 
        + ' ' +
        CASE 
            WHEN DATEPART(HOUR, @Time) >= 12 THEN 'PM'
            ELSE 'AM'
        END;

    RETURN @FormattedTime;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[GetArabicDate]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[GetArabicDate] (@Date DATETIME)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @FormattedDate NVARCHAR(50);

    -- Format the date to 'dd - yyyy - MMMM' in English
    SET @FormattedDate = FORMAT(@Date, N'dd - yyyy - MMMM', 'en-US');

    -- Replace English month names with Arabic month names
    SET @FormattedDate = REPLACE(@FormattedDate, 'January', 'يناير');
    SET @FormattedDate = REPLACE(@FormattedDate, 'February', 'فبراير');
    SET @FormattedDate = REPLACE(@FormattedDate, 'March', 'مارس');
    SET @FormattedDate = REPLACE(@FormattedDate, 'April', 'أبريل');
    SET @FormattedDate = REPLACE(@FormattedDate, 'May', 'مايو');
    SET @FormattedDate = REPLACE(@FormattedDate, 'June', 'يونيو');
    SET @FormattedDate = REPLACE(@FormattedDate, 'July', 'يوليو');
    SET @FormattedDate = REPLACE(@FormattedDate, 'August', 'أغسطس');
    SET @FormattedDate = REPLACE(@FormattedDate, 'September', 'سبتمبر');
    SET @FormattedDate = REPLACE(@FormattedDate, 'October', 'أكتوبر');
    SET @FormattedDate = REPLACE(@FormattedDate, 'November', 'نوفمبر');
    SET @FormattedDate = REPLACE(@FormattedDate, 'December', 'ديسمبر');

    RETURN @FormattedDate;
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetArabicDateWithHour]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE FUNCTION [dbo].[GetArabicDateWithHour] (@Date DATETIME)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @FormattedDate NVARCHAR(50);

    -- Format the date to 'dd - yyyy - MMMM HH:mm' (with hour and minutes)
    SET @FormattedDate = FORMAT(@Date, N'dd - yyyy - MMMM HH:mm', 'en-US');

    -- Replace English month names with Arabic month names
    SET @FormattedDate = REPLACE(@FormattedDate, 'January', 'يناير');
    SET @FormattedDate = REPLACE(@FormattedDate, 'February', 'فبراير');
    SET @FormattedDate = REPLACE(@FormattedDate, 'March', 'مارس');
    SET @FormattedDate = REPLACE(@FormattedDate, 'April', 'أبريل');
    SET @FormattedDate = REPLACE(@FormattedDate, 'May', 'مايو');
    SET @FormattedDate = REPLACE(@FormattedDate, 'June', 'يونيو');
    SET @FormattedDate = REPLACE(@FormattedDate, 'July', 'يوليو');
    SET @FormattedDate = REPLACE(@FormattedDate, 'August', 'أغسطس');
    SET @FormattedDate = REPLACE(@FormattedDate, 'September', 'سبتمبر');
    SET @FormattedDate = REPLACE(@FormattedDate, 'October', 'أكتوبر');
    SET @FormattedDate = REPLACE(@FormattedDate, 'November', 'نوفمبر');
    SET @FormattedDate = REPLACE(@FormattedDate, 'December', 'ديسمبر');

    RETURN @FormattedDate;
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetDateDifference]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


						 CREATE FUNCTION [dbo].[GetDateDifference]
(
    @StartDate DATE,
    @EndDate DATE
)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @DifferenceInDays INT;
    DECLARE @Result NVARCHAR(50);

    -- Calculate the difference in days
    SET @DifferenceInDays = DATEDIFF(DAY, @StartDate, @EndDate);

    -- Check if the difference is less than 30 days
    IF @DifferenceInDays < 30
    BEGIN
        SET @Result = CAST(@DifferenceInDays AS NVARCHAR(50)) + ' يوم';
    END
    -- Check if the difference is between 30 days and less than 365 days (months)
    ELSE IF @DifferenceInDays >= 30 AND @DifferenceInDays < 365
    BEGIN
        SET @Result = CAST(DATEDIFF(MONTH, @StartDate, @EndDate) AS NVARCHAR(50)) + ' أشهر';
    END
    -- Check if the difference is greater than or equal to 365 days (years)
    ELSE IF @DifferenceInDays >= 365
    BEGIN
        SET @Result = CAST(DATEDIFF(YEAR, @StartDate, @EndDate) AS NVARCHAR(50)) + ' عام';
    END

    RETURN @Result;
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetPriceOfProductID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create FUNCTION [dbo].[GetPriceOfProductID](@ProductID int, @MeasuringUnit nvarchar(70))
RETURNS INT
AS
BEGIN
    DECLARE @PriceOfProductID INT;

    SET @PriceOfProductID = (SELECT      PriceOfProducts.PriceID
FROM            PriceOfProducts INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 Where  IsActive = 1 and PriceOfProducts.ProductID = @ProductID and MeasuringUnit.MeasuringUnit = @MeasuringUnit)

    RETURN @PriceOfProductID;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[GetPriceOfProductIDByUnitID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create FUNCTION [dbo].[GetPriceOfProductIDByUnitID](@UnitID int)
RETURNS INT
AS
BEGIN
    DECLARE @PriceOfProductID INT;

    SET @PriceOfProductID = ( SELECT Top 1  PriceOfProducts.PriceID
FROM           Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID
						 Where PriceOfProducts.UnitID = @UnitID
        ) 
   

    RETURN @PriceOfProductID;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[GetUnitIDByRankSizeAndProductID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[GetUnitIDByRankSizeAndProductID](@ProductID int, @RankSize tinyint)
RETURNS INT
AS
BEGIN
    DECLARE @UnitID INT;

    SET @UnitID = (
        SELECT UnitID
        FROM (
            SELECT Units.UnitID, ROW_NUMBER() OVER (ORDER BY Units.RankSize) AS RowNum
            FROM Products
            INNER JOIN PriceOfProducts ON Products.ProductID = PriceOfProducts.ProductID
            INNER JOIN Units ON PriceOfProducts.UnitID = Units.UnitID
            WHERE Products.ProductID = @ProductID
        ) AS OrderedUnits
        WHERE RowNum = @RankSize
    );

    RETURN @UnitID;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[RemoveTrailingZeros]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[RemoveTrailingZeros] (@InputNumber DECIMAL(12, 3))
RETURNS VARCHAR(50)
AS
BEGIN
    RETURN RTRIM(CAST(@InputNumber AS FLOAT))
END
GO
/****** Object:  Table [dbo].[Clients]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Clients](
	[ClientID] [int] NOT NULL,
	[PersonID] [int] NOT NULL,
	[Limit] [decimal](12, 2) NOT NULL,
	[DeservedAmount] [decimal](12, 2) NOT NULL,
	[ClientTypeID] [smallint] NOT NULL,
	[Note] [nvarchar](300) NULL,
	[IsActive] [bit] NOT NULL,
	[ClientClassificationID] [tinyint] NOT NULL,
 CONSTRAINT [PK_Clients] PRIMARY KEY CLUSTERED 
(
	[ClientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Clients__AA2FFB847CF5F0BF] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Persons]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Persons](
	[PersonID] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[PhoneNumber] [nvarchar](20) NULL,
	[DateAdded] [date] NOT NULL,
	[Address] [nvarchar](200) NULL,
 CONSTRAINT [PK_Persons] PRIMARY KEY CLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Persons__737584F625E16C00] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ClientTypes]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClientTypes](
	[ClientTypeID] [smallint] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_ClientTypes] PRIMARY KEY CLUSTERED 
(
	[ClientTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__ClientTy__737584F6AFEC3EE4] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ClientClassification]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClientClassification](
	[ClientsClassificationID] [tinyint] NOT NULL,
	[Type] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_CustomerClassification] PRIMARY KEY CLUSTERED 
(
	[ClientsClassificationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[GetAllClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[GetAllClient]
AS
SELECT        dbo.Clients.ClientID, dbo.Persons.Name, dbo.Clients.DeservedAmount, dbo.ClientTypes.Name AS Type, dbo.Persons.PhoneNumber, dbo.Clients.Limit, dbo.ClientClassification.Type AS ClientClassification
FROM            dbo.Clients INNER JOIN
                         dbo.ClientTypes ON dbo.Clients.ClientTypeID = dbo.ClientTypes.ClientTypeID INNER JOIN
                         dbo.Persons ON dbo.Clients.PersonID = dbo.Persons.PersonID INNER JOIN
                         dbo.ClientClassification ON dbo.Clients.ClientClassificationID = dbo.ClientClassification.ClientsClassificationID
WHERE        (dbo.Clients.IsActive = 1)
GO
/****** Object:  Table [dbo].[SupplierType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SupplierType](
	[SuppliersTypeID] [smallint] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_SupplierType] PRIMARY KEY CLUSTERED 
(
	[SuppliersTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Supplier__737584F6E5407020] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Suppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Suppliers](
	[SupplierID] [smallint] NOT NULL,
	[PersonID] [int] NOT NULL,
	[TotalDebt] [decimal](12, 2) NOT NULL,
	[SupplierTypeID] [smallint] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Note] [nvarchar](300) NULL,
	[TransportationExpenses] [decimal](12, 2) NULL,
 CONSTRAINT [PK_Suppliers] PRIMARY KEY CLUSTERED 
(
	[SupplierID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Supplier__AA2FFB84ADE4058D] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[GetAllSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create view  [dbo].[GetAllSuppliers] as
SELECT        Suppliers.SupplierID, Persons.Name, Suppliers.TotalDebt, SupplierType.Name AS SupplierType, Persons.PhoneNumber
FROM            Persons INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID
						 Where Suppliers.IsActive =  1
GO
/****** Object:  Table [dbo].[Activation]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Activation](
	[ActivationID] [tinyint] NOT NULL,
	[MacAddress] [nvarchar](200) NOT NULL,
	[ActivationCode] [nvarchar](max) NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ActivationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AttendanceAndDepartureDaily]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AttendanceAndDepartureDaily](
	[AttendanceAndDepartureDailyID] [int] NOT NULL,
	[MainAttendanceID] [int] NOT NULL,
	[EmployeeID] [smallint] NOT NULL,
	[AttendanceDate] [date] NOT NULL,
	[TimeIn] [time](0) NOT NULL,
	[TimeOut] [time](0) NULL,
	[UserIDForEntry] [smallint] NOT NULL,
	[EntryDate] [time](0) NOT NULL,
	[ExitDate] [time](0) NOT NULL,
	[UserIDForExit] [smallint] NULL,
 CONSTRAINT [PK__Attendan__4EEC25680E9A3CAD] PRIMARY KEY CLUSTERED 
(
	[AttendanceAndDepartureDailyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BankBranches]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BankBranches](
	[BankBranchesID] [smallint] NOT NULL,
	[BranchName] [nvarchar](200) NOT NULL,
	[BankID] [tinyint] NOT NULL,
	[Location] [nvarchar](300) NULL,
 CONSTRAINT [PK_BankBranches] PRIMARY KEY CLUSTERED 
(
	[BankBranchesID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Banks]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Banks](
	[BankID] [tinyint] NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
 CONSTRAINT [PK_Banks] PRIMARY KEY CLUSTERED 
(
	[BankID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BanksAccounts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BanksAccounts](
	[AccountID] [smallint] NOT NULL,
	[BankID] [tinyint] NOT NULL,
	[AccountNumber] [nvarchar](34) NOT NULL,
	[IBAN] [nvarchar](34) NOT NULL,
	[Balance] [decimal](13, 2) NULL,
	[PersonID] [int] NOT NULL,
	[IsPersonalAccount] [bit] NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_BanksAccounts] PRIMARY KEY CLUSTERED 
(
	[AccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__BanksAcc__8235CCBCD64FFB5A] UNIQUE NONCLUSTERED 
(
	[IBAN] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BankTransfer]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BankTransfer](
	[BankTransferID] [int] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[TransferDate] [datetime] NOT NULL,
	[FromBankAccountID] [smallint] NULL,
	[ToBankAccountID] [smallint] NULL,
	[Status] [bit] NOT NULL,
 CONSTRAINT [PK_BankTransfer] PRIMARY KEY CLUSTERED 
(
	[BankTransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BankTransferFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BankTransferFromClient](
	[TransferID] [int] NOT NULL,
	[ClientID] [int] NULL,
	[BankTransferID] [int] NOT NULL,
	[SaleID] [int] NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_BankTransferToClient] PRIMARY KEY CLUSTERED 
(
	[TransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__BankTran__2E82725AC780690E] UNIQUE NONCLUSTERED 
(
	[BankTransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BankTransferToSpecified]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BankTransferToSpecified](
	[BankTransferToSpecifiedID] [int] NOT NULL,
	[BankTransferID] [int] NOT NULL,
	[TreasuryID] [smallint] NULL,
	[ExpensesID] [smallint] NULL,
	[SupplierID] [smallint] NULL,
	[EmployeeIDForCustody] [smallint] NULL,
	[EmployeeID] [smallint] NULL,
	[ToBankAccountID] [smallint] NULL,
	[UserID] [smallint] NOT NULL,
	[Note] [nvarchar](200) NULL,
 CONSTRAINT [PK_BankTransferTo] PRIMARY KEY CLUSTERED 
(
	[BankTransferToSpecifiedID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BankTransferToSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BankTransferToSupplier](
	[TransferID] [int] NOT NULL,
	[SupplierID] [smallint] NOT NULL,
	[BankTransferID] [int] NOT NULL,
	[OrderID] [int] NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_BankTransferToSupplierID] PRIMARY KEY CLUSTERED 
(
	[TransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__BankTran__2E82725A16101A60] UNIQUE NONCLUSTERED 
(
	[BankTransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookSale]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookSale](
	[BookSaleID] [int] NOT NULL,
	[SaleID] [int] NOT NULL,
	[Amount] [decimal](9, 2) NOT NULL,
	[ReminingAmount] [decimal](9, 2) NOT NULL,
	[purchaseDate] [datetime] NOT NULL,
	[UserID] [smallint] NOT NULL,
 CONSTRAINT [PK_BookSale] PRIMARY KEY CLUSTERED 
(
	[BookSaleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BookSalesPaymentHistory]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookSalesPaymentHistory](
	[BookSalesPHID] [int] NOT NULL,
	[BookSaleID] [int] NOT NULL,
	[Amount] [decimal](9, 2) NOT NULL,
	[PaymentDate] [datetime] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_BookSalesPaymentHistory] PRIMARY KEY CLUSTERED 
(
	[BookSalesPHID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Cars]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cars](
	[CarID] [smallint] NOT NULL,
	[EmployeeID] [smallint] NOT NULL,
	[Brand] [nvarchar](100) NOT NULL,
	[ReleaseDate] [nvarchar](4) NOT NULL,
	[Note] [nvarchar](200) NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Cars] PRIMARY KEY CLUSTERED 
(
	[CarID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Cashing]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cashing](
	[CashingID] [int] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[PaymentDate] [datetime] NOT NULL,
	[TreasuryID] [smallint] NOT NULL,
	[Status] [bit] NOT NULL,
 CONSTRAINT [PK_Cashing] PRIMARY KEY CLUSTERED 
(
	[CashingID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CashingChecksATransferringTMBankAcc]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CashingChecksATransferringTMBankAcc](
	[CashingChecksATransferringTMBankAccID] [int] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[CheckID] [int] NOT NULL,
	[BankTransferID] [int] NOT NULL,
	[ToBankAccountID] [smallint] NOT NULL,
	[TransferringData] [datetime] NOT NULL,
	[UserID] [smallint] NOT NULL,
 CONSTRAINT [PK_CashingChecksATransferringTMBankAcc] PRIMARY KEY CLUSTERED 
(
	[CashingChecksATransferringTMBankAccID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CashingChecksATransferringTTreasury]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CashingChecksATransferringTTreasury](
	[CashingChecksATransferringTTreasuryID] [int] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[CheckID] [int] NOT NULL,
	[TreasuryID] [smallint] NOT NULL,
	[TransferringData] [datetime] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[CashingID] [int] NOT NULL,
 CONSTRAINT [PK_CashingChecksATransferringTTreasury] PRIMARY KEY CLUSTERED 
(
	[CashingChecksATransferringTTreasuryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CashingFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CashingFromClient](
	[CashFromClientID] [int] NOT NULL,
	[SaleID] [int] NULL,
	[CashingID] [int] NOT NULL,
	[ClientID] [int] NULL,
	[Note] [nvarchar](150) NULL,
	[UserID] [smallint] NULL,
	[CustodyID] [int] NULL,
	[SupplierID] [smallint] NULL,
 CONSTRAINT [PK_CashingFromClient] PRIMARY KEY CLUSTERED 
(
	[CashFromClientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CashingToSpecified]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CashingToSpecified](
	[CashingToSpecifiedID] [int] NOT NULL,
	[CashingID] [int] NOT NULL,
	[SupplierID] [smallint] NULL,
	[BankAccID] [smallint] NULL,
	[TreasuryID] [smallint] NULL,
	[EmployeeID] [smallint] NULL,
	[ExpensesID] [smallint] NULL,
	[UserID] [smallint] NOT NULL,
	[Note] [nvarchar](200) NULL,
 CONSTRAINT [PK_CashingToSpecified] PRIMARY KEY CLUSTERED 
(
	[CashingToSpecifiedID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CashingToSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CashingToSuppliers](
	[CashingOrderID] [int] NOT NULL,
	[OrderID] [int] NULL,
	[CashingID] [int] NOT NULL,
	[SupplierID] [smallint] NOT NULL,
 CONSTRAINT [PK_CashingOrder] PRIMARY KEY CLUSTERED 
(
	[CashingOrderID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__CashingO__F41205E9E5377391] UNIQUE NONCLUSTERED 
(
	[CashingID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CashToExpenes]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CashToExpenes](
	[CashToExpenesID] [int] NOT NULL,
	[ExpenseID] [smallint] NOT NULL,
	[CashingID] [int] NOT NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_CashToExpenes] PRIMARY KEY CLUSTERED 
(
	[CashToExpenesID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Checks]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Checks](
	[CheckID] [int] NOT NULL,
	[CheckNumber] [nvarchar](20) NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[CheckDate] [datetime] NOT NULL,
	[DateOfCashingTheCheck] [datetime] NULL,
	[Status] [bit] NOT NULL,
	[CheckStatus] [bit] NULL,
	[UserID] [smallint] NOT NULL,
	[CheckCashingDate] [date] NULL,
 CONSTRAINT [PK_Checks] PRIMARY KEY CLUSTERED 
(
	[CheckID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChecksFromClients]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChecksFromClients](
	[CheckFromClientID] [int] NOT NULL,
	[CheckID] [int] NOT NULL,
	[ClientID] [int] NOT NULL,
	[BankAccountID] [tinyint] NULL,
	[SaleID] [int] NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_ChecksFromClients] PRIMARY KEY CLUSTERED 
(
	[CheckFromClientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__ChecksFr__868157079760CC0C] UNIQUE NONCLUSTERED 
(
	[CheckID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChecksToSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChecksToSuppliers](
	[CheckToSupplierID] [int] NOT NULL,
	[CheckID] [int] NOT NULL,
	[SupplierID] [smallint] NOT NULL,
	[BankAccountID] [smallint] NOT NULL,
	[OrderID] [int] NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_ChecksToSuppliers] PRIMARY KEY CLUSTERED 
(
	[CheckToSupplierID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__ChecksTo__8681570778E6E870] UNIQUE NONCLUSTERED 
(
	[CheckID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerAccountStatement]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerAccountStatement](
	[ID] [int] NOT NULL,
	[ClientID] [int] NOT NULL,
	[SaleID] [int] NULL,
	[TransactionDate] [date] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[UserID] [smallint] NULL,
	[Balance] [decimal](12, 2) NOT NULL,
	[SettingID] [tinyint] NOT NULL,
	[Status] [bit] NULL,
	[CheckID] [int] NULL,
 CONSTRAINT [PK_CustomerAccountStatement] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DamagedGoods]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DamagedGoods](
	[DamagedID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Quantity] [decimal](10, 3) NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[DamagedTypeID] [tinyint] NOT NULL,
	[DateOfDamage] [date] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_DamagedGoods] PRIMARY KEY CLUSTERED 
(
	[DamagedID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DamagedType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DamagedType](
	[DamagedTypeID] [tinyint] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_DamagedType] PRIMARY KEY CLUSTERED 
(
	[DamagedTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Employees]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Employees](
	[EmployeeID] [smallint] NOT NULL,
	[PersonID] [int] NOT NULL,
	[PositionID] [smallint] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsYouInVacation] [bit] NOT NULL,
	[WorkStartTime] [time](4) NULL,
	[WorkEndTime] [time](4) NULL,
	[NumberOfWorkingHours] [decimal](4, 2) NULL,
 CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED 
(
	[EmployeeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Employee__AA2FFB842B36BC42] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ErrorLog]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ErrorLog](
	[ErrorLogID] [int] IDENTITY(1,1) NOT NULL,
	[ErrorNumber] [int] NULL,
	[ErrorSeverity] [int] NULL,
	[ErrorState] [int] NULL,
	[ErrorProcedure] [nvarchar](200) NULL,
	[ErrorLine] [int] NULL,
	[ErrorMessage] [nvarchar](max) NULL,
	[ErrorDate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[ErrorLogID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Expenses]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Expenses](
	[ExpenseID] [smallint] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[SectionID] [tinyint] NULL,
 CONSTRAINT [PK_Expenses] PRIMARY KEY CLUSTERED 
(
	[ExpenseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ExpensesCustody]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ExpensesCustody](
	[ExpensesCustodyID] [int] NOT NULL,
	[CustodyID] [int] NULL,
	[Amount] [decimal](9, 2) NOT NULL,
	[ExpenseID] [smallint] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Notes] [nvarchar](150) NULL,
	[DateOfOperation] [datetime] NULL,
 CONSTRAINT [PK__Expenses__FD402B2C9AE7F735] PRIMARY KEY CLUSTERED 
(
	[ExpensesCustodyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FinancialCustody]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FinancialCustody](
	[CustodyID] [int] NOT NULL,
	[Amount] [decimal](9, 2) NOT NULL,
	[CashingID] [int] NULL,
	[BankTransferID] [int] NULL,
	[CustodyDate] [datetime] NOT NULL,
	[EmployeeID] [smallint] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Notes] [nvarchar](200) NULL,
	[RemainingAmount] [decimal](9, 2) NOT NULL,
 CONSTRAINT [PK__Financia__BB1695D35E20A6B4] PRIMARY KEY CLUSTERED 
(
	[CustodyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsReturnedFromSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsReturnedFromSuppliers](
	[GoodsReturnedID] [int] NOT NULL,
	[SupplierID] [smallint] NOT NULL,
	[ReturnPrice] [decimal](12, 2) NOT NULL,
	[UserID] [smallint] NOT NULL,
	[ReturnTime] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[GoodsReturnedID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsReturnedinvoice]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsReturnedinvoice](
	[ReturnedinvoiceID] [int] NOT NULL,
	[GoodsReturnedID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[purchasesInvoiceID] [int] NOT NULL,
	[Quantity] [decimal](9, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ReturnedinvoiceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsTransferBetweenWareHouses]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsTransferBetweenWareHouses](
	[GoodsTransferID] [int] NOT NULL,
	[TransferDate] [datetime] NOT NULL,
	[SourceWarehouseID] [smallint] NOT NULL,
	[ToWarehouseID] [smallint] NOT NULL,
	[UserID] [smallint] NOT NULL,
 CONSTRAINT [PK_GoodsTransferBetweenWareHouses] PRIMARY KEY CLUSTERED 
(
	[GoodsTransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsTransferBetweenWareHousesInvoice]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice](
	[GoodsTransferInvoiceID] [int] NOT NULL,
	[GoodsTransferID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[ToProductID] [int] NOT NULL,
	[Quantity] [decimal](9, 3) NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[Note] [nvarchar](100) NULL,
 CONSTRAINT [PK_GoodsTransferBetweenWareHousesInvoice] PRIMARY KEY CLUSTERED 
(
	[GoodsTransferInvoiceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Items]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Items](
	[ItemID] [smallint] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[SectionID] [tinyint] NOT NULL,
	[Note] [nvarchar](200) NULL,
 CONSTRAINT [PK_Items] PRIMARY KEY CLUSTERED 
(
	[ItemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MainAttendanceAndDeparture]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MainAttendanceAndDeparture](
	[MainAttendanceID] [int] NOT NULL,
	[TodaysDate] [date] NOT NULL,
	[IsItAWorkingDay] [bit] NOT NULL,
 CONSTRAINT [PK__MainAtte__AF7E66AAEFE811DE] PRIMARY KEY CLUSTERED 
(
	[MainAttendanceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MeasuringUnit]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MeasuringUnit](
	[MeasuringUnitID] [smallint] NOT NULL,
	[MeasuringUnit] [nvarchar](70) NOT NULL,
 CONSTRAINT [PK_MeasuringUnit] PRIMARY KEY CLUSTERED 
(
	[MeasuringUnitID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MovementDamagedGoods]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MovementDamagedGoods](
	[MovementDamagedGoodID] [int] NOT NULL,
	[PurchaseInvoiceID] [int] NOT NULL,
	[Quantity] [decimal](9, 2) NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[DateOfDamage] [date] NOT NULL,
 CONSTRAINT [PK_MovementDamagedGoods] PRIMARY KEY CLUSTERED 
(
	[MovementDamagedGoodID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MovementsOfGoodsSold]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MovementsOfGoodsSold](
	[MovementOfGoodsSoldID] [int] NOT NULL,
	[SaleID] [int] NOT NULL,
	[PurchaseInvoiceID] [int] NOT NULL,
	[Quantity] [decimal](8, 3) NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[SaleDate] [datetime] NOT NULL,
 CONSTRAINT [PK_MovementsOfGoodsSold] PRIMARY KEY CLUSTERED 
(
	[MovementOfGoodsSoldID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Orders]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Orders](
	[OrderID] [int] NOT NULL,
	[ProcessName] [nvarchar](200) NULL,
	[SupplierID] [smallint] NOT NULL,
	[TotalPrice] [decimal](11, 2) NULL,
	[Delivery] [bit] NULL,
	[DateOfOrder] [datetime] NOT NULL,
	[ExpectedDeliveryDate] [datetime] NOT NULL,
	[ActualReceiptDate] [datetime] NULL,
	[ReceivingStatus] [bit] NULL,
	[PaymentMethodID] [tinyint] NULL,
	[Note] [nvarchar](300) NULL,
	[WareHouseID] [smallint] NOT NULL,
	[Discount] [tinyint] NOT NULL,
	[UserID] [smallint] NOT NULL,
 CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED 
(
	[OrderID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PaymentMethods]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PaymentMethods](
	[PaymentMethodID] [tinyint] NOT NULL,
	[MethodName] [nvarchar](100) NOT NULL,
	[Note] [nvarchar](300) NOT NULL,
 CONSTRAINT [PK__PaymentM__DC31C1F30576E934] PRIMARY KEY CLUSTERED 
(
	[PaymentMethodID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PaymentReminders]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PaymentReminders](
	[ReminderID] [int] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[SupplierID] [smallint] NULL,
	[ClientID] [int] NULL,
	[EmployeeID] [smallint] NULL,
	[ExpenseID] [smallint] NULL,
	[ConcernedParty] [tinyint] NOT NULL,
	[Status] [bit] NOT NULL,
	[PaymentDeadline] [date] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Note] [nvarchar](200) NULL,
 CONSTRAINT [PK_PaymentReminders] PRIMARY KEY CLUSTERED 
(
	[ReminderID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Positions]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Positions](
	[PositionID] [smallint] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[SectionsID] [tinyint] NOT NULL,
	[Salary] [money] NULL,
	[NumberOfWorkingDays] [tinyint] NULL,
	[NumberOfVacationsDays] [tinyint] NULL,
	[NumberOfWorkingHours] [tinyint] NOT NULL,
 CONSTRAINT [PK_Positions] PRIMARY KEY CLUSTERED 
(
	[PositionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Position__737584F6C79A29C2] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PostPaid]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PostPaid](
	[PostpaidID] [int] NOT NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[PaymentDate] [datetime] NOT NULL,
	[Status] [bit] NOT NULL,
 CONSTRAINT [PK_PostPaid] PRIMARY KEY CLUSTERED 
(
	[PostpaidID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PostpaidFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PostpaidFromClient](
	[PostpaidFromClientID] [int] NOT NULL,
	[ClientID] [int] NULL,
	[PostpaidID] [int] NOT NULL,
	[SaleID] [int] NOT NULL,
	[NextPaymentDate] [date] NULL,
	[Note] [nvarchar](150) NULL,
 CONSTRAINT [PK_PostpaidFromClient] PRIMARY KEY CLUSTERED 
(
	[PostpaidFromClientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Postpaid__4DC28030ADAFF648] UNIQUE NONCLUSTERED 
(
	[PostpaidID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PostpaidToSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PostpaidToSupplier](
	[PostpaidToSupplierID] [int] NOT NULL,
	[SupplierID] [smallint] NOT NULL,
	[PostpaidID] [int] NOT NULL,
	[OrderID] [int] NULL,
	[Note] [nvarchar](150) NULL,
	[NextPaymentDate] [datetime] NULL,
 CONSTRAINT [PK_PostpaidToSupplier] PRIMARY KEY CLUSTERED 
(
	[PostpaidToSupplierID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Postpaid__4DC28030957988AD] UNIQUE NONCLUSTERED 
(
	[PostpaidID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PriceOfProducts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PriceOfProducts](
	[PriceID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[UnitID] [int] NOT NULL,
	[Price] [money] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[FromDate] [date] NOT NULL,
	[EndDate] [date] NULL,
	[UserID] [smallint] NOT NULL,
	[LowestPrice] [money] NOT NULL,
 CONSTRAINT [PK_PriceOfProducts] PRIMARY KEY CLUSTERED 
(
	[PriceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Products]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[ProductID] [int] NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[ItemID] [smallint] NOT NULL,
	[Amount] [decimal](11, 3) NOT NULL,
	[Barcode] [nvarchar](25) NULL,
	[PurchasingPrice] [decimal](11, 2) NOT NULL,
	[MinimumAmount] [int] NOT NULL,
	[Note] [nvarchar](200) NULL,
	[WareHouseID] [smallint] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[ExipryDate] [smallint] NULL,
	[ShelfLifeUnit] [tinyint] NULL,
 CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED 
(
	[ProductID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PurchaseInvoice]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PurchaseInvoice](
	[purchasesInvoiceID] [int] NOT NULL,
	[OrderID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Amount] [decimal](10, 2) NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[UnitPrice] [decimal](10, 2) NOT NULL,
	[TotalPrice] [decimal](11, 2) NOT NULL,
	[ProductionDate] [date] NULL,
	[EndDate] [date] NULL,
	[RemainingQuantity] [decimal](10, 2) NULL,
	[QuantityInSmallerUnit] [decimal](12, 3) NOT NULL,
	[UnitPriceInSmallerUnit] [decimal](10, 2) NOT NULL,
 CONSTRAINT [PK_PurchaseInvoice] PRIMARY KEY CLUSTERED 
(
	[purchasesInvoiceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReceivingBankTransfers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReceivingBankTransfers](
	[ReceivingBankTransferID] [int] NOT NULL,
	[BankTransferID] [int] NOT NULL,
	[ClientID] [int] NULL,
	[FromBankID] [tinyint] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Note] [nvarchar](200) NULL,
	[CustodyID] [int] NULL,
	[SupplierID] [smallint] NULL,
 CONSTRAINT [PK_ReceivingBankTransfers] PRIMARY KEY CLUSTERED 
(
	[ReceivingBankTransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Sales]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sales](
	[SaleID] [int] NOT NULL,
	[SaleType] [tinyint] NOT NULL,
	[ProcessName] [nvarchar](150) NULL,
	[ClientID] [int] NULL,
	[TotalPrice] [decimal](13, 2) NOT NULL,
	[Delivery] [bit] NOT NULL,
	[SaleDate] [datetime] NOT NULL,
	[WareHouseID] [smallint] NOT NULL,
	[UserID] [smallint] NOT NULL,
	[Discount] [decimal](9, 2) NOT NULL,
	[Note] [nvarchar](150) NULL,
	[Tax] [decimal](9, 2) NOT NULL,
	[ReceivingStatus] [bit] NULL,
	[CancleDate] [datetime] NULL,
	[UserIDCancled] [smallint] NULL,
 CONSTRAINT [PK_Sales] PRIMARY KEY CLUSTERED 
(
	[SaleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SalesInvoice]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SalesInvoice](
	[SalesInvoiceID] [int] NOT NULL,
	[SaleID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Amount] [decimal](10, 2) NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[UnitPrice] [decimal](10, 2) NOT NULL,
	[TotalPrice] [decimal](11, 2) NULL,
	[IsActive] [bit] NULL,
	[InvoiceNumber] [tinyint] NULL,
	[DateOflastModification] [date] NULL,
 CONSTRAINT [PK_PurchaseInvoiceForSales] PRIMARY KEY CLUSTERED 
(
	[SalesInvoiceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Sections]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sections](
	[SectionID] [tinyint] NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Sections] PRIMARY KEY CLUSTERED 
(
	[SectionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Settings]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Settings](
	[SettingID] [tinyint] NOT NULL,
	[ProcessDefinition] [nvarchar](150) NOT NULL,
	[DefaultValue] [smallint] NULL,
	[DefaultValueAsString] [nvarchar](150) NULL,
 CONSTRAINT [PK_Settings] PRIMARY KEY CLUSTERED 
(
	[SettingID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SupplierAccountStatement]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SupplierAccountStatement](
	[ID] [int] NOT NULL,
	[SupplierID] [smallint] NOT NULL,
	[OrderID] [int] NULL,
	[TransactionDate] [date] NULL,
	[Amount] [decimal](12, 2) NOT NULL,
	[UserID] [smallint] NULL,
	[Balance] [decimal](12, 2) NOT NULL,
	[SettingID] [tinyint] NOT NULL,
	[Status] [bit] NULL,
	[CheckID] [int] NULL,
 CONSTRAINT [PK_SupplierAccountStatement] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TransportationExpensesForSales]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TransportationExpensesForSales](
	[TransportationExpensesForSales] [int] NOT NULL,
	[SaleID] [int] NOT NULL,
	[CarID] [smallint] NOT NULL,
	[Price] [decimal](7, 2) NOT NULL,
	[DeliveryDate] [datetime] NOT NULL,
 CONSTRAINT [PK_TransportationExpensesForSales] PRIMARY KEY CLUSTERED 
(
	[TransportationExpensesForSales] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TransportationsExpenses]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TransportationsExpenses](
	[TransportationExpensesID] [int] NOT NULL,
	[OrderID] [int] NOT NULL,
	[CarID] [smallint] NOT NULL,
	[Price] [decimal](7, 2) NOT NULL,
	[DeliveryDate] [datetime] NOT NULL,
	[ItWasReceived] [bit] NOT NULL,
 CONSTRAINT [PK_TransportationsExpenses] PRIMARY KEY CLUSTERED 
(
	[TransportationExpensesID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Treasurys]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Treasurys](
	[TreasuryID] [smallint] NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[Balance] [decimal](14, 2) NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_treasurys] PRIMARY KEY CLUSTERED 
(
	[TreasuryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TrialChain]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TrialChain](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[RunDate] [date] NOT NULL,
	[Signature] [nvarchar](256) NOT NULL,
	[CreatedAt] [date] NOT NULL,
 CONSTRAINT [PK__TrialCha__3214EC27D600CECD] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__TrialCha__60CD2038EFE394AC] UNIQUE NONCLUSTERED 
(
	[RunDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Units]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Units](
	[UnitID] [int] NOT NULL,
	[MeasuringUnitID] [smallint] NOT NULL,
	[ItemID] [smallint] NOT NULL,
	[Size] [int] NOT NULL,
	[RankSize] [tinyint] NOT NULL,
	[DefaultUnit] [bit] NOT NULL,
	[ProductID] [int] NOT NULL,
 CONSTRAINT [PK_Units] PRIMARY KEY CLUSTERED 
(
	[UnitID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [smallint] NOT NULL,
	[EmployeeID] [smallint] NOT NULL,
	[UserName] [nvarchar](20) NOT NULL,
	[Password] [nvarchar](40) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Permission] [bigint] NOT NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Users__7AD04FF00CA32D53] UNIQUE NONCLUSTERED 
(
	[EmployeeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ__Users__C9F28456242BD92B] UNIQUE NONCLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_EmployeeID] UNIQUE NONCLUSTERED 
(
	[EmployeeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VacationsRecords]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VacationsRecords](
	[VacationsRecordID] [int] NOT NULL,
	[EmployeeID] [smallint] NOT NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NOT NULL,
	[ActualReturnDate] [date] NULL,
 CONSTRAINT [PK_VacationsRecords] PRIMARY KEY CLUSTERED 
(
	[VacationsRecordID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WareHouse]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WareHouse](
	[WareHouseID] [smallint] NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[EmployeeID] [smallint] NOT NULL,
	[PhoneNumber] [nvarchar](20) NOT NULL,
	[Address] [nvarchar](200) NOT NULL,
 CONSTRAINT [PK_WareHouse] PRIMARY KEY CLUSTERED 
(
	[WareHouseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO



GO
INSERT [dbo].[Persons] ([PersonID], [Name], [PhoneNumber], [DateAdded], [Address]) VALUES (1, N'المسؤول', N'01000000000', CAST(N'2025-1-01' AS Date), NULL)
GO
INSERT [dbo].[Positions] ([PositionID], [Name], [SectionsID], [Salary], [NumberOfWorkingDays], [NumberOfVacationsDays], [NumberOfWorkingHours]) VALUES (1, N'المدير التنفيذي', 1, 10000.0000, 23, 7, 8)

GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (1, N'DefaultSaleReturnDuration', 3, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (2, N'Tax', 13, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (3, N'Company Name', NULL, N'المتحدة للنقل والبناء')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (4, N'Company phone number', NULL, N'01066767676')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (5, N'Email', NULL, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (6, N'Main title', NULL, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (7, N'Fax', NULL, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (8, N'Commercial registration number', NULL, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (9, N'Tax number', NULL, NULL)
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (10, N'LogoImagePath', NULL, N'C:\Users\Abdulrahman\Pictures\Screenshots\Screenshot 2025-04-20 131953.png')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (11, N'backupPath', NULL, N'D:\Visual Studio\backup\ddd.bak')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (12, N'LogoTextPath', NULL, N'C:\Users\Abdulrahman\Pictures\Screenshots\Screenshot 2025-04-20 131953.png')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (13, N'ReportViewInvoiceSales', NULL, N'D:\Visual Studio\Durri erp\BDMM System\BDMM System\Printer\ReportViewInvoiceSales.rdlc')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (14, N'ReportViewInvoiceOrder', NULL, N'D:\Visual Studio\Durri erp\BDMM System\BDMM System\Printer\ReportViewInvoiceOrder.rdlc')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (15, N'Main invoice for customer account statement', NULL, N'الفاتورة الرئيسية')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (16, N'Cash payment with invoice for customer account statement', NULL, N'دفع نقدي مع الفاتورة')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (17, N'Independent cash payment of account statements to customers', NULL, N'دفع نقدي مستقل')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (18, N'Bank transfer with invoice for account statement for customers', NULL, N'تحويل بنكي مع الفاتورة')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (19, N'Independent bank transfer of account statements for clients', NULL, N'تحويل بنكي مستقل')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (20, N'A check with the invoice that has not yet been cashed for the customers account statement', NULL, N'شيك مع الفاتورة ولم يصرف ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (21, N'A check with the invoice and it was cashed for the customers account statement', NULL, N'شيك  مع الفاتورة وتم صرفه')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (22, N'An independent check that has not yet been cashed for the customers account statement', NULL, N'شيك مستقل ولم يصرف ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (23, N'Separate and cashed check - for customer account statement', NULL, N'شيك مستقل وتم صرفه')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (24, N'Previous balance of customer account statement', NULL, N'الرصيد الافتتاحي')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (25, N'A separate check has been cancelled', NULL, N'شيك مستقل تم الغاءه')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (26, N'Main invoice for customer account statement (Cancelled)', NULL, N'الفاتورة الرئيسية (ملغاه)')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (27, N'Cancled Cash', NULL, N'إلغاء الدفع النقدي	')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (28, N'Canclled Bank Transfer', NULL, N'إلغاء التحويل البنكي	')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (29, N'Cancled Check', NULL, N' ارجاع الشيك الذي لم يصرف')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (30, N'Another Cash payment with invoice for customer account statement', NULL, N'دفع نقدي اخر')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (31, N'Partial cash refund', NULL, N'استرداد جزء نقدي ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (32, N'Full cash refund', NULL, N'استرداد المبلغ النقدي بالكامل')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (33, N'Increase the order amount', NULL, N'تعديل داخلي (زيادة في الاجل – لا يؤثر على الرصيد)
')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (34, N'Deduction from the amount due on the invoice', NULL, N'تعديل داخلي (خصم من الاجل – لا يؤثر على الرصيد)
')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (35, N'Adding a deadline to the invoice', NULL, N'تعديل داخلي (تم اضافة اجل – لا يؤثر على الرصيد)
')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (36, N'Deduct the due date from the invoice', NULL, N' تعديل داخلي (تم خصم الاجل – لا يؤثر على الرصيد)
')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (37, N'Another bank transfer', NULL, N'تحويل بنكي اخر')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (38, N'Partial refund by bank transfer', NULL, N'استرداد جزء بتحويل بنكي ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (39, N'Full bank transfer refund', NULL, N'استرداد التحويل البنكي بالكامل')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (40, N'The previous check was cancelled.', NULL, N'تم إلغاء الشيك السابق ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (41, N'The previous check was cancelled.', NULL, N'شيك جديد مع الفاتورة ولم يصرف')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (42, N'The previous check was cancelled.', NULL, N'تعديل داخلي (تم اضافة اجل – يؤثر على الرصيد) ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (43, N'The previous check was cancelled.', NULL, N'تعديل داخلي (تم خصم اجل – يؤثر على الرصيد) ')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (44, N'The previous check was cancelled.', NULL, N' رسالة توضيحية (تم إرجاع الفاتورة بالكامل – لا يؤثر على الرصيد)')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (45, N'Check cleared - amount returned as credit', NULL, N'الشيك مصروف – المبلغ أُعيد كرصيد')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (46, N'Master Invoice (pending receipt)', NULL, N'الفاتورة الرئيسية (بانتظار الاستلام)')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (47, N'Master Invoice (pending receipt)', NULL, N'تم إلغاء الشيك السابق وتم ترحيل المبلغ إلى الأجل')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (48, N'The check has been cashed ', NULL, N'تم صرف الشيك')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (49, N'The check has been cashed ', NULL, N'تم إلغاء صرف الشيك')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (50, N'The check has been cashed ', NULL, N'شيك جديد مع الفاتورة وتم صرفه')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (51, N'The check has been cashed ', NULL, N'تخفيض في الفاتورة')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (52, N'The check has been cashed ', NULL, N'زيادة في الفاتورة')
GO
INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (53, N'The check has been cashed ', NULL, N'مرتجعات')
 GO
 INSERT [dbo].[Settings] ([SettingID], [ProcessDefinition], [DefaultValue], [DefaultValueAsString]) VALUES (54, N'Language', NULL, N'ar-eg')
 GO
INSERT [dbo].[Users] ([UserID], [EmployeeID], [UserName], [Password], [IsActive], [Permission]) VALUES (1, 1, N'@admin', N'vu2pO6QROgKNkgE75rr7xQ==', 1, -1)
GO
INSERT [dbo].[Banks] ([BankID], [Name]) VALUES (1, N'البنك الاهلي')
GO
INSERT [dbo].[BanksAccounts] ([AccountID], [BankID], [AccountNumber], [IBAN], [Balance], [PersonID], [IsPersonalAccount], [IsActive]) VALUES (1, 1, N'60402200112111', N'EG1233424214524524525244', 0, 1, 1, 1)
GO
INSERT [dbo].[ClientClassification] ([ClientsClassificationID], [Type]) VALUES (1, N'عادي')
GO
INSERT [dbo].[ClientClassification] ([ClientsClassificationID], [Type]) VALUES (2, N'ضريبي')
 GO
INSERT [dbo].[ClientTypes] ([ClientTypeID], [Name]) VALUES (1, N'متجر')
 GO
INSERT [dbo].[Sections] ([SectionID], [Name]) VALUES (1, N'القسم الافتراضي')

-- وحدات الوزن
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (1, N'طن')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (2, N'شيكارة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (3, N'كجم')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (4, N'جم')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (5, N'مجم')

-- وحدات الطول
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (6, N'متر')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (7, N'سنتيمتر')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (8, N'مليمتر')

-- وحدات الحجم
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (9, N'لتر')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (10, N'مليلتر')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (11, N'متر مكعب')

-- وحدات عامة
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (12, N'عدد')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (13, N'حبة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (14, N'علبة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (15, N'كرتونة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (16, N'دستة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (17, N'شوال')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (18, N'عبوة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (19, N'طرد')

-- وحدات مواد البناء
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (20, N'متر مربع')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (21, N'متر طولي')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (22, N'طوبة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (23, N'بلوك')

-- وحدات الوقت (اختياري)
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (24, N'ساعة')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (25, N'يوم')
GO
INSERT [dbo].[MeasuringUnit] ([MeasuringUnitID], [MeasuringUnit]) VALUES (26, N'شهر')
GO
INSERT [dbo].[Employees] ([EmployeeID], [PersonID], [PositionID], [IsActive], [IsYouInVacation], [WorkStartTime], [WorkEndTime], [NumberOfWorkingHours]) VALUES (1, 1, 1, 1, 0, CAST(N'08:00:00' AS Time), CAST(N'16:00:00' AS Time), CAST(8.00 AS Decimal(4, 2)))
GO
INSERT [dbo].[WareHouse] ([WareHouseID], [Name], [EmployeeID], [PhoneNumber], [Address]) VALUES (1, N'المخزن الرئيسي', 1, N'01000000000', N'المركز')
GO
INSERT [dbo].[Treasurys] ([TreasuryID], [Name], [Balance], [IsActive]) VALUES (1, N'الرئيسية',0, 1)













/****** Object:  Index [UName]    Script Date: 10/30/2025 9:54:04 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UName] ON [dbo].[Items]
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[BanksAccounts] ADD  CONSTRAINT [DF_BanksAccounts_IsPersonalAccount]  DEFAULT ((0)) FOR [IsPersonalAccount]
GO
ALTER TABLE [dbo].[BanksAccounts] ADD  CONSTRAINT [DF_BanksAccounts_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Cars] ADD  CONSTRAINT [DF_Cars_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Clients] ADD  CONSTRAINT [DF_Clients_DeservedAmount]  DEFAULT ((0)) FOR [DeservedAmount]
GO
ALTER TABLE [dbo].[Clients] ADD  CONSTRAINT [DF_Clients_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Clients] ADD  CONSTRAINT [DF_Clients_ClientClassificationID]  DEFAULT ((1)) FOR [ClientClassificationID]
GO
ALTER TABLE [dbo].[CustomerAccountStatement] ADD  CONSTRAINT [DF_CustomerAccountStatement_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[Employees] ADD  CONSTRAINT [DF_Employees_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Employees] ADD  CONSTRAINT [DF_Employees_IsYouInVacation]  DEFAULT ((0)) FOR [IsYouInVacation]
GO
ALTER TABLE [dbo].[ErrorLog] ADD  DEFAULT (getdate()) FOR [ErrorDate]
GO
ALTER TABLE [dbo].[Orders] ADD  CONSTRAINT [DF_Orders_Discount]  DEFAULT ((0)) FOR [Discount]
GO
ALTER TABLE [dbo].[PaymentReminders] ADD  CONSTRAINT [DF_PaymentReminders_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Positions] ADD  CONSTRAINT [DF_Positions_NumberOfWorkingHours]  DEFAULT ((8)) FOR [NumberOfWorkingHours]
GO
ALTER TABLE [dbo].[PriceOfProducts] ADD  CONSTRAINT [DF_PriceOfProducts_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[PriceOfProducts] ADD  CONSTRAINT [DF_PriceOfProducts_LowestPrice]  DEFAULT ((0)) FOR [LowestPrice]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_Amount]  DEFAULT ((0)) FOR [Amount]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_Barcode]  DEFAULT ((0)) FOR [Barcode]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_CostPrice]  DEFAULT ((0)) FOR [PurchasingPrice]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_Minimum]  DEFAULT ((0)) FOR [MinimumAmount]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_WareHouseID]  DEFAULT ((-1)) FOR [WareHouseID]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[PurchaseInvoice] ADD  CONSTRAINT [DF_PurchaseInvoice_QuantityInSmallerUnit]  DEFAULT ((0)) FOR [QuantityInSmallerUnit]
GO
ALTER TABLE [dbo].[PurchaseInvoice] ADD  CONSTRAINT [DF_PurchaseInvoice_UnitPriceInSmallerUnit]  DEFAULT ((0)) FOR [UnitPriceInSmallerUnit]
GO
ALTER TABLE [dbo].[Sales] ADD  CONSTRAINT [DF_Sales_Tax]  DEFAULT ((0)) FOR [Tax]
GO
ALTER TABLE [dbo].[Sales] ADD  CONSTRAINT [DF_Sales_ReceivingStatus]  DEFAULT ((1)) FOR [ReceivingStatus]
GO
ALTER TABLE [dbo].[SalesInvoice] ADD  CONSTRAINT [DF_SalesInvoice_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[SalesInvoice] ADD  CONSTRAINT [DF_SalesInvoice_InvoiceNumber]  DEFAULT ((1)) FOR [InvoiceNumber]
GO
ALTER TABLE [dbo].[SupplierAccountStatement] ADD  CONSTRAINT [DF_SupplierAccountStatement_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[Suppliers] ADD  CONSTRAINT [DF_Suppliers_TotalDebt]  DEFAULT ((0)) FOR [TotalDebt]
GO
ALTER TABLE [dbo].[Suppliers] ADD  CONSTRAINT [DF_Suppliers_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Suppliers] ADD  CONSTRAINT [DF_Suppliers_TransportationExpenses]  DEFAULT ((0)) FOR [TransportationExpenses]
GO
ALTER TABLE [dbo].[TransportationsExpenses] ADD  CONSTRAINT [DF_TransportationsExpenses_ItWasReceived]  DEFAULT ((0)) FOR [ItWasReceived]
GO
ALTER TABLE [dbo].[Treasurys] ADD  CONSTRAINT [DF_Treasurys_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Units] ADD  CONSTRAINT [DF_Units_Size]  DEFAULT ((1)) FOR [Size]
GO
ALTER TABLE [dbo].[Units] ADD  CONSTRAINT [DF_Units_RankSize]  DEFAULT ((1)) FOR [RankSize]
GO
ALTER TABLE [dbo].[Units] ADD  CONSTRAINT [DF_Units_DefaultUnit]  DEFAULT ((0)) FOR [DefaultUnit]
GO
ALTER TABLE [dbo].[Units] ADD  CONSTRAINT [DF_Units_ProductID]  DEFAULT ((1)) FOR [ProductID]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_Permission]  DEFAULT ((-1)) FOR [Permission]
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily]  WITH CHECK ADD  CONSTRAINT [FK_AttendanceAndDepartureDaily_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily] CHECK CONSTRAINT [FK_AttendanceAndDepartureDaily_Employees]
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily]  WITH CHECK ADD  CONSTRAINT [FK_AttendanceAndDepartureDaily_MainAttendanceAndDeparture] FOREIGN KEY([MainAttendanceID])
REFERENCES [dbo].[MainAttendanceAndDeparture] ([MainAttendanceID])
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily] CHECK CONSTRAINT [FK_AttendanceAndDepartureDaily_MainAttendanceAndDeparture]
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily]  WITH CHECK ADD  CONSTRAINT [FK_AttendanceAndDepartureDaily_Users] FOREIGN KEY([UserIDForEntry])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily] CHECK CONSTRAINT [FK_AttendanceAndDepartureDaily_Users]
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily]  WITH CHECK ADD  CONSTRAINT [FK_AttendanceAndDepartureDaily_Users1] FOREIGN KEY([UserIDForExit])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[AttendanceAndDepartureDaily] CHECK CONSTRAINT [FK_AttendanceAndDepartureDaily_Users1]
GO
ALTER TABLE [dbo].[BankBranches]  WITH CHECK ADD  CONSTRAINT [FK_BankBranches_Banks] FOREIGN KEY([BankID])
REFERENCES [dbo].[Banks] ([BankID])
GO
ALTER TABLE [dbo].[BankBranches] CHECK CONSTRAINT [FK_BankBranches_Banks]
GO
ALTER TABLE [dbo].[BanksAccounts]  WITH CHECK ADD  CONSTRAINT [FK_BanksAccounts_Banks] FOREIGN KEY([BankID])
REFERENCES [dbo].[Banks] ([BankID])
GO
ALTER TABLE [dbo].[BanksAccounts] CHECK CONSTRAINT [FK_BanksAccounts_Banks]
GO
ALTER TABLE [dbo].[BanksAccounts]  WITH CHECK ADD  CONSTRAINT [FK_BanksAccounts_Persons] FOREIGN KEY([PersonID])
REFERENCES [dbo].[Persons] ([PersonID])
GO
ALTER TABLE [dbo].[BanksAccounts] CHECK CONSTRAINT [FK_BanksAccounts_Persons]
GO
ALTER TABLE [dbo].[BankTransfer]  WITH CHECK ADD  CONSTRAINT [FK_BankTransfer_BanksAccounts] FOREIGN KEY([FromBankAccountID])
REFERENCES [dbo].[BanksAccounts] ([AccountID])
GO
ALTER TABLE [dbo].[BankTransfer] CHECK CONSTRAINT [FK_BankTransfer_BanksAccounts]
GO
ALTER TABLE [dbo].[BankTransfer]  WITH CHECK ADD  CONSTRAINT [FK_BankTransfer_BanksAccounts1] FOREIGN KEY([ToBankAccountID])
REFERENCES [dbo].[BanksAccounts] ([AccountID])
GO
ALTER TABLE [dbo].[BankTransfer] CHECK CONSTRAINT [FK_BankTransfer_BanksAccounts1]
GO
ALTER TABLE [dbo].[BankTransferFromClient]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferFromClient_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[BankTransferFromClient] CHECK CONSTRAINT [FK_BankTransferFromClient_Sales]
GO
ALTER TABLE [dbo].[BankTransferFromClient]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToClient_BankTransfer] FOREIGN KEY([BankTransferID])
REFERENCES [dbo].[BankTransfer] ([BankTransferID])
GO
ALTER TABLE [dbo].[BankTransferFromClient] CHECK CONSTRAINT [FK_BankTransferToClient_BankTransfer]
GO
ALTER TABLE [dbo].[BankTransferFromClient]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToClient_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[BankTransferFromClient] CHECK CONSTRAINT [FK_BankTransferToClient_Clients]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSpecified_BanksAccounts] FOREIGN KEY([ToBankAccountID])
REFERENCES [dbo].[BanksAccounts] ([AccountID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSpecified_BanksAccounts]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSpecified_Employees] FOREIGN KEY([EmployeeIDForCustody])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSpecified_Employees]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSpecified_Employees1] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSpecified_Employees1]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSSpecified_BankTransfer] FOREIGN KEY([BankTransferID])
REFERENCES [dbo].[BankTransfer] ([BankTransferID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSSpecified_BankTransfer]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSSpecified_Expenses] FOREIGN KEY([ExpensesID])
REFERENCES [dbo].[Expenses] ([ExpenseID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSSpecified_Expenses]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSSpecified_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSSpecified_Suppliers]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSSpecified_Treasurys] FOREIGN KEY([TreasuryID])
REFERENCES [dbo].[Treasurys] ([TreasuryID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSSpecified_Treasurys]
GO
ALTER TABLE [dbo].[BankTransferToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSSpecified_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BankTransferToSpecified] CHECK CONSTRAINT [FK_BankTransferToSSpecified_Users]
GO
ALTER TABLE [dbo].[BankTransferToSupplier]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSupplier_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[BankTransferToSupplier] CHECK CONSTRAINT [FK_BankTransferToSupplier_Orders]
GO
ALTER TABLE [dbo].[BankTransferToSupplier]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSupplierID_BankTransfer] FOREIGN KEY([BankTransferID])
REFERENCES [dbo].[BankTransfer] ([BankTransferID])
GO
ALTER TABLE [dbo].[BankTransferToSupplier] CHECK CONSTRAINT [FK_BankTransferToSupplierID_BankTransfer]
GO
ALTER TABLE [dbo].[BankTransferToSupplier]  WITH CHECK ADD  CONSTRAINT [FK_BankTransferToSupplierID_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[BankTransferToSupplier] CHECK CONSTRAINT [FK_BankTransferToSupplierID_Suppliers]
GO
ALTER TABLE [dbo].[BookSale]  WITH CHECK ADD  CONSTRAINT [FK_BookSale_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[BookSale] CHECK CONSTRAINT [FK_BookSale_Sales]
GO
ALTER TABLE [dbo].[BookSale]  WITH CHECK ADD  CONSTRAINT [FK_BookSale_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BookSale] CHECK CONSTRAINT [FK_BookSale_Users]
GO
ALTER TABLE [dbo].[BookSalesPaymentHistory]  WITH CHECK ADD  CONSTRAINT [FK_BookSalesPaymentHistory_BookSale] FOREIGN KEY([BookSaleID])
REFERENCES [dbo].[BookSale] ([BookSaleID])
GO
ALTER TABLE [dbo].[BookSalesPaymentHistory] CHECK CONSTRAINT [FK_BookSalesPaymentHistory_BookSale]
GO
ALTER TABLE [dbo].[BookSalesPaymentHistory]  WITH CHECK ADD  CONSTRAINT [FK_BookSalesPaymentHistory_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BookSalesPaymentHistory] CHECK CONSTRAINT [FK_BookSalesPaymentHistory_Users]
GO
ALTER TABLE [dbo].[Cars]  WITH CHECK ADD  CONSTRAINT [FK_Cars_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[Cars] CHECK CONSTRAINT [FK_Cars_Employees]
GO
ALTER TABLE [dbo].[Cashing]  WITH CHECK ADD  CONSTRAINT [FK_Cashing_Treasurys] FOREIGN KEY([TreasuryID])
REFERENCES [dbo].[Treasurys] ([TreasuryID])
GO
ALTER TABLE [dbo].[Cashing] CHECK CONSTRAINT [FK_Cashing_Treasurys]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_BankTransfer] FOREIGN KEY([BankTransferID])
REFERENCES [dbo].[BankTransfer] ([BankTransferID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc] CHECK CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_BankTransfer]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_CashingChecksATransferringTMBankAcc] FOREIGN KEY([ToBankAccountID])
REFERENCES [dbo].[BanksAccounts] ([AccountID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc] CHECK CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_CashingChecksATransferringTMBankAcc]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_Checks] FOREIGN KEY([CheckID])
REFERENCES [dbo].[Checks] ([CheckID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc] CHECK CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_Checks]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTMBankAcc] CHECK CONSTRAINT [FK_CashingChecksATransferringTMBankAcc_Users]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTTreasury_Cashing] FOREIGN KEY([CashingID])
REFERENCES [dbo].[Cashing] ([CashingID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury] CHECK CONSTRAINT [FK_CashingChecksATransferringTTreasury_Cashing]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTTreasury_Checks] FOREIGN KEY([CheckID])
REFERENCES [dbo].[Checks] ([CheckID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury] CHECK CONSTRAINT [FK_CashingChecksATransferringTTreasury_Checks]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTTreasury_Treasurys] FOREIGN KEY([TreasuryID])
REFERENCES [dbo].[Treasurys] ([TreasuryID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury] CHECK CONSTRAINT [FK_CashingChecksATransferringTTreasury_Treasurys]
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury]  WITH CHECK ADD  CONSTRAINT [FK_CashingChecksATransferringTTreasury_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[CashingChecksATransferringTTreasury] CHECK CONSTRAINT [FK_CashingChecksATransferringTTreasury_Users]
GO
ALTER TABLE [dbo].[CashingFromClient]  WITH CHECK ADD  CONSTRAINT [FK_CashingFromClient_Cashing] FOREIGN KEY([CashingID])
REFERENCES [dbo].[Cashing] ([CashingID])
GO
ALTER TABLE [dbo].[CashingFromClient] CHECK CONSTRAINT [FK_CashingFromClient_Cashing]
GO
ALTER TABLE [dbo].[CashingFromClient]  WITH CHECK ADD  CONSTRAINT [FK_CashingFromClient_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[CashingFromClient] CHECK CONSTRAINT [FK_CashingFromClient_Clients]
GO
ALTER TABLE [dbo].[CashingFromClient]  WITH CHECK ADD  CONSTRAINT [FK_CashingFromClient_FinancialCustody] FOREIGN KEY([CustodyID])
REFERENCES [dbo].[FinancialCustody] ([CustodyID])
GO
ALTER TABLE [dbo].[CashingFromClient] CHECK CONSTRAINT [FK_CashingFromClient_FinancialCustody]
GO
ALTER TABLE [dbo].[CashingFromClient]  WITH CHECK ADD  CONSTRAINT [FK_CashingFromClient_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[CashingFromClient] CHECK CONSTRAINT [FK_CashingFromClient_Sales]
GO
ALTER TABLE [dbo].[CashingFromClient]  WITH CHECK ADD  CONSTRAINT [FK_CashingFromClient_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[CashingFromClient] CHECK CONSTRAINT [FK_CashingFromClient_Suppliers]
GO
ALTER TABLE [dbo].[CashingFromClient]  WITH CHECK ADD  CONSTRAINT [FK_CashingFromClient_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[CashingFromClient] CHECK CONSTRAINT [FK_CashingFromClient_Users]
GO
ALTER TABLE [dbo].[CashingToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSpecified_BanksAccounts] FOREIGN KEY([BankAccID])
REFERENCES [dbo].[BanksAccounts] ([AccountID])
GO
ALTER TABLE [dbo].[CashingToSpecified] CHECK CONSTRAINT [FK_CashingToSpecified_BanksAccounts]
GO
ALTER TABLE [dbo].[CashingToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSpecified_Cashing] FOREIGN KEY([CashingID])
REFERENCES [dbo].[Cashing] ([CashingID])
GO
ALTER TABLE [dbo].[CashingToSpecified] CHECK CONSTRAINT [FK_CashingToSpecified_Cashing]
GO
ALTER TABLE [dbo].[CashingToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSpecified_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[CashingToSpecified] CHECK CONSTRAINT [FK_CashingToSpecified_Employees]
GO
ALTER TABLE [dbo].[CashingToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSpecified_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[CashingToSpecified] CHECK CONSTRAINT [FK_CashingToSpecified_Suppliers]
GO
ALTER TABLE [dbo].[CashingToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSpecified_Treasurys] FOREIGN KEY([TreasuryID])
REFERENCES [dbo].[Treasurys] ([TreasuryID])
GO
ALTER TABLE [dbo].[CashingToSpecified] CHECK CONSTRAINT [FK_CashingToSpecified_Treasurys]
GO
ALTER TABLE [dbo].[CashingToSpecified]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSpecified_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[CashingToSpecified] CHECK CONSTRAINT [FK_CashingToSpecified_Users]
GO
ALTER TABLE [dbo].[CashingToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_CashingOrder_Cashing] FOREIGN KEY([CashingID])
REFERENCES [dbo].[Cashing] ([CashingID])
GO
ALTER TABLE [dbo].[CashingToSuppliers] CHECK CONSTRAINT [FK_CashingOrder_Cashing]
GO
ALTER TABLE [dbo].[CashingToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_CashingOrder_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[CashingToSuppliers] CHECK CONSTRAINT [FK_CashingOrder_Orders]
GO
ALTER TABLE [dbo].[CashingToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_CashingToSuppliers_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[CashingToSuppliers] CHECK CONSTRAINT [FK_CashingToSuppliers_Suppliers]
GO
ALTER TABLE [dbo].[CashToExpenes]  WITH CHECK ADD  CONSTRAINT [FK_CashToExpenes_Cashing] FOREIGN KEY([CashingID])
REFERENCES [dbo].[Cashing] ([CashingID])
GO
ALTER TABLE [dbo].[CashToExpenes] CHECK CONSTRAINT [FK_CashToExpenes_Cashing]
GO
ALTER TABLE [dbo].[CashToExpenes]  WITH CHECK ADD  CONSTRAINT [FK_CashToExpenes_Expenses] FOREIGN KEY([ExpenseID])
REFERENCES [dbo].[Expenses] ([ExpenseID])
GO
ALTER TABLE [dbo].[CashToExpenes] CHECK CONSTRAINT [FK_CashToExpenes_Expenses]
GO
ALTER TABLE [dbo].[Checks]  WITH CHECK ADD  CONSTRAINT [FK_Checks_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Checks] CHECK CONSTRAINT [FK_Checks_Users]
GO
ALTER TABLE [dbo].[ChecksFromClients]  WITH CHECK ADD  CONSTRAINT [FK_ChecksFromClients_BanksAccounts] FOREIGN KEY([BankAccountID])
REFERENCES [dbo].[Banks] ([BankID])
GO
ALTER TABLE [dbo].[ChecksFromClients] CHECK CONSTRAINT [FK_ChecksFromClients_BanksAccounts]
GO
ALTER TABLE [dbo].[ChecksFromClients]  WITH CHECK ADD  CONSTRAINT [FK_ChecksFromClients_Checks] FOREIGN KEY([CheckID])
REFERENCES [dbo].[Checks] ([CheckID])
GO
ALTER TABLE [dbo].[ChecksFromClients] CHECK CONSTRAINT [FK_ChecksFromClients_Checks]
GO
ALTER TABLE [dbo].[ChecksFromClients]  WITH CHECK ADD  CONSTRAINT [FK_ChecksFromClients_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[ChecksFromClients] CHECK CONSTRAINT [FK_ChecksFromClients_Clients]
GO
ALTER TABLE [dbo].[ChecksFromClients]  WITH CHECK ADD  CONSTRAINT [FK_ChecksFromClients_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[ChecksFromClients] CHECK CONSTRAINT [FK_ChecksFromClients_Sales]
GO
ALTER TABLE [dbo].[ChecksToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_ChecksToSuppliers_BanksAccounts] FOREIGN KEY([BankAccountID])
REFERENCES [dbo].[BanksAccounts] ([AccountID])
GO
ALTER TABLE [dbo].[ChecksToSuppliers] CHECK CONSTRAINT [FK_ChecksToSuppliers_BanksAccounts]
GO
ALTER TABLE [dbo].[ChecksToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_ChecksToSuppliers_Checks] FOREIGN KEY([CheckID])
REFERENCES [dbo].[Checks] ([CheckID])
GO
ALTER TABLE [dbo].[ChecksToSuppliers] CHECK CONSTRAINT [FK_ChecksToSuppliers_Checks]
GO
ALTER TABLE [dbo].[ChecksToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_ChecksToSuppliers_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[ChecksToSuppliers] CHECK CONSTRAINT [FK_ChecksToSuppliers_Orders]
GO
ALTER TABLE [dbo].[ChecksToSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_ChecksToSuppliers_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[ChecksToSuppliers] CHECK CONSTRAINT [FK_ChecksToSuppliers_Suppliers]
GO
ALTER TABLE [dbo].[Clients]  WITH CHECK ADD  CONSTRAINT [FK_Clients_ClientClassification] FOREIGN KEY([ClientClassificationID])
REFERENCES [dbo].[ClientClassification] ([ClientsClassificationID])
GO
ALTER TABLE [dbo].[Clients] CHECK CONSTRAINT [FK_Clients_ClientClassification]
GO
ALTER TABLE [dbo].[Clients]  WITH CHECK ADD  CONSTRAINT [FK_Clients_ClientTypes] FOREIGN KEY([ClientTypeID])
REFERENCES [dbo].[ClientTypes] ([ClientTypeID])
GO
ALTER TABLE [dbo].[Clients] CHECK CONSTRAINT [FK_Clients_ClientTypes]
GO
ALTER TABLE [dbo].[CustomerAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_CustomerAccountStatement_Checks] FOREIGN KEY([CheckID])
REFERENCES [dbo].[Checks] ([CheckID])
GO
ALTER TABLE [dbo].[CustomerAccountStatement] CHECK CONSTRAINT [FK_CustomerAccountStatement_Checks]
GO
ALTER TABLE [dbo].[CustomerAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_CustomerAccountStatement_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[CustomerAccountStatement] CHECK CONSTRAINT [FK_CustomerAccountStatement_Clients]
GO
ALTER TABLE [dbo].[CustomerAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_CustomerAccountStatement_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[CustomerAccountStatement] CHECK CONSTRAINT [FK_CustomerAccountStatement_Sales]
GO
ALTER TABLE [dbo].[CustomerAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_CustomerAccountStatement_Settings] FOREIGN KEY([SettingID])
REFERENCES [dbo].[Settings] ([SettingID])
GO
ALTER TABLE [dbo].[CustomerAccountStatement] CHECK CONSTRAINT [FK_CustomerAccountStatement_Settings]
GO
ALTER TABLE [dbo].[CustomerAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_CustomerAccountStatement_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[CustomerAccountStatement] CHECK CONSTRAINT [FK_CustomerAccountStatement_Users]
GO
ALTER TABLE [dbo].[DamagedGoods]  WITH CHECK ADD  CONSTRAINT [FK_DamagedGoods_DamagedType] FOREIGN KEY([DamagedTypeID])
REFERENCES [dbo].[DamagedType] ([DamagedTypeID])
GO
ALTER TABLE [dbo].[DamagedGoods] CHECK CONSTRAINT [FK_DamagedGoods_DamagedType]
GO
ALTER TABLE [dbo].[DamagedGoods]  WITH CHECK ADD  CONSTRAINT [FK_DamagedGoods_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[DamagedGoods] CHECK CONSTRAINT [FK_DamagedGoods_MeasuringUnit]
GO
ALTER TABLE [dbo].[DamagedGoods]  WITH CHECK ADD  CONSTRAINT [FK_DamagedGoods_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[DamagedGoods] CHECK CONSTRAINT [FK_DamagedGoods_Products]
GO
ALTER TABLE [dbo].[DamagedGoods]  WITH CHECK ADD  CONSTRAINT [FK_DamagedGoods_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DamagedGoods] CHECK CONSTRAINT [FK_DamagedGoods_Users]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Persons] FOREIGN KEY([PersonID])
REFERENCES [dbo].[Persons] ([PersonID])
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Persons]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Positions] FOREIGN KEY([PositionID])
REFERENCES [dbo].[Positions] ([PositionID])
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Positions]
GO
ALTER TABLE [dbo].[Expenses]  WITH CHECK ADD  CONSTRAINT [FK_Expenses_Sections] FOREIGN KEY([SectionID])
REFERENCES [dbo].[Sections] ([SectionID])
GO
ALTER TABLE [dbo].[Expenses] CHECK CONSTRAINT [FK_Expenses_Sections]
GO
ALTER TABLE [dbo].[ExpensesCustody]  WITH CHECK ADD  CONSTRAINT [FK_ExpensesCustody_Expenses] FOREIGN KEY([ExpenseID])
REFERENCES [dbo].[Expenses] ([ExpenseID])
GO
ALTER TABLE [dbo].[ExpensesCustody] CHECK CONSTRAINT [FK_ExpensesCustody_Expenses]
GO
ALTER TABLE [dbo].[ExpensesCustody]  WITH CHECK ADD  CONSTRAINT [FK_ExpensesCustody_FinancialCustody] FOREIGN KEY([CustodyID])
REFERENCES [dbo].[FinancialCustody] ([CustodyID])
GO
ALTER TABLE [dbo].[ExpensesCustody] CHECK CONSTRAINT [FK_ExpensesCustody_FinancialCustody]
GO
ALTER TABLE [dbo].[ExpensesCustody]  WITH CHECK ADD  CONSTRAINT [FK_ExpensesCustody_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[ExpensesCustody] CHECK CONSTRAINT [FK_ExpensesCustody_Users]
GO
ALTER TABLE [dbo].[FinancialCustody]  WITH CHECK ADD  CONSTRAINT [FK_FinancialCustody_BankTransfer] FOREIGN KEY([BankTransferID])
REFERENCES [dbo].[BankTransfer] ([BankTransferID])
GO
ALTER TABLE [dbo].[FinancialCustody] CHECK CONSTRAINT [FK_FinancialCustody_BankTransfer]
GO
ALTER TABLE [dbo].[FinancialCustody]  WITH CHECK ADD  CONSTRAINT [FK_FinancialCustody_Cashing] FOREIGN KEY([CashingID])
REFERENCES [dbo].[Cashing] ([CashingID])
GO
ALTER TABLE [dbo].[FinancialCustody] CHECK CONSTRAINT [FK_FinancialCustody_Cashing]
GO
ALTER TABLE [dbo].[FinancialCustody]  WITH CHECK ADD  CONSTRAINT [FK_FinancialCustody_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[FinancialCustody] CHECK CONSTRAINT [FK_FinancialCustody_Employees]
GO
ALTER TABLE [dbo].[FinancialCustody]  WITH CHECK ADD  CONSTRAINT [FK_FinancialCustody_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[FinancialCustody] CHECK CONSTRAINT [FK_FinancialCustody_Users]
GO
ALTER TABLE [dbo].[GoodsReturnedFromSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReturnedFromSuppliers_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[GoodsReturnedFromSuppliers] CHECK CONSTRAINT [FK_GoodsReturnedFromSuppliers_Suppliers]
GO
ALTER TABLE [dbo].[GoodsReturnedFromSuppliers]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReturnedFromSuppliers_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[GoodsReturnedFromSuppliers] CHECK CONSTRAINT [FK_GoodsReturnedFromSuppliers_Users]
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReturnedinvoice_GoodsReturnedFromSuppliers] FOREIGN KEY([GoodsReturnedID])
REFERENCES [dbo].[GoodsReturnedFromSuppliers] ([GoodsReturnedID])
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice] CHECK CONSTRAINT [FK_GoodsReturnedinvoice_GoodsReturnedFromSuppliers]
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReturnedinvoice_GoodsReturnedinvoice] FOREIGN KEY([purchasesInvoiceID])
REFERENCES [dbo].[PurchaseInvoice] ([purchasesInvoiceID])
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice] CHECK CONSTRAINT [FK_GoodsReturnedinvoice_GoodsReturnedinvoice]
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReturnedinvoice_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice] CHECK CONSTRAINT [FK_GoodsReturnedinvoice_MeasuringUnit]
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReturnedinvoice_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[GoodsReturnedinvoice] CHECK CONSTRAINT [FK_GoodsReturnedinvoice_Products]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHouses]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHouses_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHouses] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHouses_Users]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHouses]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHouses_WareHouse] FOREIGN KEY([SourceWarehouseID])
REFERENCES [dbo].[WareHouse] ([WareHouseID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHouses] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHouses_WareHouse]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHouses]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHouses_WareHouse1] FOREIGN KEY([ToWarehouseID])
REFERENCES [dbo].[WareHouse] ([WareHouseID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHouses] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHouses_WareHouse1]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_GoodsTransferBetweenWareHouses] FOREIGN KEY([GoodsTransferID])
REFERENCES [dbo].[GoodsTransferBetweenWareHouses] ([GoodsTransferID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_GoodsTransferBetweenWareHouses]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_MeasuringUnit]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_Products]
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_Products1] FOREIGN KEY([ToProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[GoodsTransferBetweenWareHousesInvoice] CHECK CONSTRAINT [FK_GoodsTransferBetweenWareHousesInvoice_Products1]
GO
ALTER TABLE [dbo].[Items]  WITH CHECK ADD  CONSTRAINT [FK_Items_Sections] FOREIGN KEY([SectionID])
REFERENCES [dbo].[Sections] ([SectionID])
GO
ALTER TABLE [dbo].[Items] CHECK CONSTRAINT [FK_Items_Sections]
GO
ALTER TABLE [dbo].[MovementDamagedGoods]  WITH CHECK ADD  CONSTRAINT [FK_MovementDamagedGoods_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[MovementDamagedGoods] CHECK CONSTRAINT [FK_MovementDamagedGoods_MeasuringUnit]
GO
ALTER TABLE [dbo].[MovementDamagedGoods]  WITH CHECK ADD  CONSTRAINT [FK_MovementDamagedGoods_PurchaseInvoice] FOREIGN KEY([PurchaseInvoiceID])
REFERENCES [dbo].[PurchaseInvoice] ([purchasesInvoiceID])
GO
ALTER TABLE [dbo].[MovementDamagedGoods] CHECK CONSTRAINT [FK_MovementDamagedGoods_PurchaseInvoice]
GO
ALTER TABLE [dbo].[MovementsOfGoodsSold]  WITH CHECK ADD  CONSTRAINT [FK_MovementsOfGoodsSold_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[MovementsOfGoodsSold] CHECK CONSTRAINT [FK_MovementsOfGoodsSold_MeasuringUnit]
GO
ALTER TABLE [dbo].[MovementsOfGoodsSold]  WITH CHECK ADD  CONSTRAINT [FK_MovementsOfGoodsSold_PurchaseInvoice] FOREIGN KEY([PurchaseInvoiceID])
REFERENCES [dbo].[PurchaseInvoice] ([purchasesInvoiceID])
GO
ALTER TABLE [dbo].[MovementsOfGoodsSold] CHECK CONSTRAINT [FK_MovementsOfGoodsSold_PurchaseInvoice]
GO
ALTER TABLE [dbo].[MovementsOfGoodsSold]  WITH CHECK ADD  CONSTRAINT [FK_MovementsOfGoodsSold_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[MovementsOfGoodsSold] CHECK CONSTRAINT [FK_MovementsOfGoodsSold_Sales]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Suppliers]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Users]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_WareHouse] FOREIGN KEY([WareHouseID])
REFERENCES [dbo].[WareHouse] ([WareHouseID])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_WareHouse]
GO
ALTER TABLE [dbo].[PaymentReminders]  WITH CHECK ADD  CONSTRAINT [FK_PaymentReminders_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[PaymentReminders] CHECK CONSTRAINT [FK_PaymentReminders_Clients]
GO
ALTER TABLE [dbo].[PaymentReminders]  WITH CHECK ADD  CONSTRAINT [FK_PaymentReminders_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[PaymentReminders] CHECK CONSTRAINT [FK_PaymentReminders_Employees]
GO
ALTER TABLE [dbo].[PaymentReminders]  WITH CHECK ADD  CONSTRAINT [FK_PaymentReminders_Expenses] FOREIGN KEY([ExpenseID])
REFERENCES [dbo].[Expenses] ([ExpenseID])
GO
ALTER TABLE [dbo].[PaymentReminders] CHECK CONSTRAINT [FK_PaymentReminders_Expenses]
GO
ALTER TABLE [dbo].[PaymentReminders]  WITH CHECK ADD  CONSTRAINT [FK_PaymentReminders_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[PaymentReminders] CHECK CONSTRAINT [FK_PaymentReminders_Suppliers]
GO
ALTER TABLE [dbo].[PaymentReminders]  WITH CHECK ADD  CONSTRAINT [FK_PaymentReminders_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[PaymentReminders] CHECK CONSTRAINT [FK_PaymentReminders_Users]
GO
ALTER TABLE [dbo].[Positions]  WITH CHECK ADD  CONSTRAINT [FK_Positions_Sections] FOREIGN KEY([SectionsID])
REFERENCES [dbo].[Sections] ([SectionID])
GO
ALTER TABLE [dbo].[Positions] CHECK CONSTRAINT [FK_Positions_Sections]
GO
ALTER TABLE [dbo].[PostpaidFromClient]  WITH CHECK ADD  CONSTRAINT [FK_PostpaidFromClient_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[PostpaidFromClient] CHECK CONSTRAINT [FK_PostpaidFromClient_Clients]
GO
ALTER TABLE [dbo].[PostpaidFromClient]  WITH CHECK ADD  CONSTRAINT [FK_PostpaidFromClient_PostPaid] FOREIGN KEY([PostpaidID])
REFERENCES [dbo].[PostPaid] ([PostpaidID])
GO
ALTER TABLE [dbo].[PostpaidFromClient] CHECK CONSTRAINT [FK_PostpaidFromClient_PostPaid]
GO
ALTER TABLE [dbo].[PostpaidFromClient]  WITH CHECK ADD  CONSTRAINT [FK_PostpaidFromClient_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[PostpaidFromClient] CHECK CONSTRAINT [FK_PostpaidFromClient_Sales]
GO
ALTER TABLE [dbo].[PostpaidToSupplier]  WITH CHECK ADD  CONSTRAINT [FK_PostpaidToSupplier_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[PostpaidToSupplier] CHECK CONSTRAINT [FK_PostpaidToSupplier_Orders]
GO
ALTER TABLE [dbo].[PostpaidToSupplier]  WITH CHECK ADD  CONSTRAINT [FK_PostpaidToSupplier_PostPaid] FOREIGN KEY([PostpaidID])
REFERENCES [dbo].[PostPaid] ([PostpaidID])
GO
ALTER TABLE [dbo].[PostpaidToSupplier] CHECK CONSTRAINT [FK_PostpaidToSupplier_PostPaid]
GO
ALTER TABLE [dbo].[PostpaidToSupplier]  WITH CHECK ADD  CONSTRAINT [FK_PostpaidToSupplier_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[PostpaidToSupplier] CHECK CONSTRAINT [FK_PostpaidToSupplier_Suppliers]
GO
ALTER TABLE [dbo].[PriceOfProducts]  WITH CHECK ADD  CONSTRAINT [FK_PriceOfProducts_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[PriceOfProducts] CHECK CONSTRAINT [FK_PriceOfProducts_Products]
GO
ALTER TABLE [dbo].[PriceOfProducts]  WITH CHECK ADD  CONSTRAINT [FK_PriceOfProducts_Units] FOREIGN KEY([UnitID])
REFERENCES [dbo].[Units] ([UnitID])
GO
ALTER TABLE [dbo].[PriceOfProducts] CHECK CONSTRAINT [FK_PriceOfProducts_Units]
GO
ALTER TABLE [dbo].[PriceOfProducts]  WITH CHECK ADD  CONSTRAINT [FK_PriceOfProducts_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[PriceOfProducts] CHECK CONSTRAINT [FK_PriceOfProducts_Users]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_Items] FOREIGN KEY([ItemID])
REFERENCES [dbo].[Items] ([ItemID])
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_Items]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_WareHouse] FOREIGN KEY([WareHouseID])
REFERENCES [dbo].[WareHouse] ([WareHouseID])
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_WareHouse]
GO
ALTER TABLE [dbo].[PurchaseInvoice]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseInvoice_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[PurchaseInvoice] CHECK CONSTRAINT [FK_PurchaseInvoice_MeasuringUnit]
GO
ALTER TABLE [dbo].[PurchaseInvoice]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseInvoice_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[PurchaseInvoice] CHECK CONSTRAINT [FK_PurchaseInvoice_Orders]
GO
ALTER TABLE [dbo].[PurchaseInvoice]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseInvoice_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[PurchaseInvoice] CHECK CONSTRAINT [FK_PurchaseInvoice_Products]
GO
ALTER TABLE [dbo].[ReceivingBankTransfers]  WITH CHECK ADD  CONSTRAINT [FK_ReceivingBankTransfers_Banks] FOREIGN KEY([FromBankID])
REFERENCES [dbo].[Banks] ([BankID])
GO
ALTER TABLE [dbo].[ReceivingBankTransfers] CHECK CONSTRAINT [FK_ReceivingBankTransfers_Banks]
GO
ALTER TABLE [dbo].[ReceivingBankTransfers]  WITH CHECK ADD  CONSTRAINT [FK_ReceivingBankTransfers_BankTransfer] FOREIGN KEY([BankTransferID])
REFERENCES [dbo].[BankTransfer] ([BankTransferID])
GO
ALTER TABLE [dbo].[ReceivingBankTransfers] CHECK CONSTRAINT [FK_ReceivingBankTransfers_BankTransfer]
GO
ALTER TABLE [dbo].[ReceivingBankTransfers]  WITH CHECK ADD  CONSTRAINT [FK_ReceivingBankTransfers_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[ReceivingBankTransfers] CHECK CONSTRAINT [FK_ReceivingBankTransfers_Clients]
GO
ALTER TABLE [dbo].[ReceivingBankTransfers]  WITH CHECK ADD  CONSTRAINT [FK_ReceivingBankTransfers_FinancialCustody] FOREIGN KEY([CustodyID])
REFERENCES [dbo].[FinancialCustody] ([CustodyID])
GO
ALTER TABLE [dbo].[ReceivingBankTransfers] CHECK CONSTRAINT [FK_ReceivingBankTransfers_FinancialCustody]
GO
ALTER TABLE [dbo].[ReceivingBankTransfers]  WITH CHECK ADD  CONSTRAINT [FK_ReceivingBankTransfers_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[ReceivingBankTransfers] CHECK CONSTRAINT [FK_ReceivingBankTransfers_Suppliers]
GO
ALTER TABLE [dbo].[ReceivingBankTransfers]  WITH CHECK ADD  CONSTRAINT [FK_ReceivingBankTransfers_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[ReceivingBankTransfers] CHECK CONSTRAINT [FK_ReceivingBankTransfers_Users]
GO
ALTER TABLE [dbo].[Sales]  WITH CHECK ADD  CONSTRAINT [FK_Sales_Clients] FOREIGN KEY([ClientID])
REFERENCES [dbo].[Clients] ([ClientID])
GO
ALTER TABLE [dbo].[Sales] CHECK CONSTRAINT [FK_Sales_Clients]
GO
ALTER TABLE [dbo].[Sales]  WITH CHECK ADD  CONSTRAINT [FK_Sales_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Sales] CHECK CONSTRAINT [FK_Sales_Users]
GO
ALTER TABLE [dbo].[Sales]  WITH CHECK ADD  CONSTRAINT [FK_Sales_Users1] FOREIGN KEY([UserIDCancled])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Sales] CHECK CONSTRAINT [FK_Sales_Users1]
GO
ALTER TABLE [dbo].[Sales]  WITH CHECK ADD  CONSTRAINT [FK_Sales_WareHouse] FOREIGN KEY([WareHouseID])
REFERENCES [dbo].[WareHouse] ([WareHouseID])
GO
ALTER TABLE [dbo].[Sales] CHECK CONSTRAINT [FK_Sales_WareHouse]
GO
ALTER TABLE [dbo].[SalesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseInvoiceForSales_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[SalesInvoice] CHECK CONSTRAINT [FK_PurchaseInvoiceForSales_MeasuringUnit]
GO
ALTER TABLE [dbo].[SalesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseInvoiceForSales_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[SalesInvoice] CHECK CONSTRAINT [FK_PurchaseInvoiceForSales_Products]
GO
ALTER TABLE [dbo].[SalesInvoice]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseInvoiceForSales_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[SalesInvoice] CHECK CONSTRAINT [FK_PurchaseInvoiceForSales_Sales]
GO
ALTER TABLE [dbo].[SupplierAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_SupplierAccountStatement_Checks] FOREIGN KEY([CheckID])
REFERENCES [dbo].[Checks] ([CheckID])
GO
ALTER TABLE [dbo].[SupplierAccountStatement] CHECK CONSTRAINT [FK_SupplierAccountStatement_Checks]
GO
ALTER TABLE [dbo].[SupplierAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_SupplierAccountStatement_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[SupplierAccountStatement] CHECK CONSTRAINT [FK_SupplierAccountStatement_Orders]
GO
ALTER TABLE [dbo].[SupplierAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_SupplierAccountStatement_SupplierAccountStatement] FOREIGN KEY([SettingID])
REFERENCES [dbo].[Settings] ([SettingID])
GO
ALTER TABLE [dbo].[SupplierAccountStatement] CHECK CONSTRAINT [FK_SupplierAccountStatement_SupplierAccountStatement]
GO
ALTER TABLE [dbo].[SupplierAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_SupplierAccountStatement_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[SupplierAccountStatement] CHECK CONSTRAINT [FK_SupplierAccountStatement_Suppliers]
GO
ALTER TABLE [dbo].[SupplierAccountStatement]  WITH CHECK ADD  CONSTRAINT [FK_SupplierAccountStatement_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[SupplierAccountStatement] CHECK CONSTRAINT [FK_SupplierAccountStatement_Users]
GO
ALTER TABLE [dbo].[Suppliers]  WITH CHECK ADD  CONSTRAINT [FK_Suppliers_Persons] FOREIGN KEY([PersonID])
REFERENCES [dbo].[Persons] ([PersonID])
GO
ALTER TABLE [dbo].[Suppliers] CHECK CONSTRAINT [FK_Suppliers_Persons]
GO
ALTER TABLE [dbo].[Suppliers]  WITH CHECK ADD  CONSTRAINT [FK_Suppliers_SupplierType] FOREIGN KEY([SupplierTypeID])
REFERENCES [dbo].[SupplierType] ([SuppliersTypeID])
GO
ALTER TABLE [dbo].[Suppliers] CHECK CONSTRAINT [FK_Suppliers_SupplierType]
GO
ALTER TABLE [dbo].[TransportationExpensesForSales]  WITH CHECK ADD  CONSTRAINT [FK_TransportationExpensesForSales_Cars] FOREIGN KEY([CarID])
REFERENCES [dbo].[Cars] ([CarID])
GO
ALTER TABLE [dbo].[TransportationExpensesForSales] CHECK CONSTRAINT [FK_TransportationExpensesForSales_Cars]
GO
ALTER TABLE [dbo].[TransportationExpensesForSales]  WITH CHECK ADD  CONSTRAINT [FK_TransportationExpensesForSales_Sales] FOREIGN KEY([SaleID])
REFERENCES [dbo].[Sales] ([SaleID])
GO
ALTER TABLE [dbo].[TransportationExpensesForSales] CHECK CONSTRAINT [FK_TransportationExpensesForSales_Sales]
GO
ALTER TABLE [dbo].[TransportationsExpenses]  WITH CHECK ADD  CONSTRAINT [FK_TransportationsExpenses_Cars] FOREIGN KEY([CarID])
REFERENCES [dbo].[Cars] ([CarID])
GO
ALTER TABLE [dbo].[TransportationsExpenses] CHECK CONSTRAINT [FK_TransportationsExpenses_Cars]
GO
ALTER TABLE [dbo].[TransportationsExpenses]  WITH CHECK ADD  CONSTRAINT [FK_TransportationsExpenses_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
GO
ALTER TABLE [dbo].[TransportationsExpenses] CHECK CONSTRAINT [FK_TransportationsExpenses_Orders]
GO
ALTER TABLE [dbo].[Units]  WITH CHECK ADD  CONSTRAINT [FK_Units_Items] FOREIGN KEY([ItemID])
REFERENCES [dbo].[Items] ([ItemID])
GO
ALTER TABLE [dbo].[Units] CHECK CONSTRAINT [FK_Units_Items]
GO
ALTER TABLE [dbo].[Units]  WITH CHECK ADD  CONSTRAINT [FK_Units_MeasuringUnit] FOREIGN KEY([MeasuringUnitID])
REFERENCES [dbo].[MeasuringUnit] ([MeasuringUnitID])
GO
ALTER TABLE [dbo].[Units] CHECK CONSTRAINT [FK_Units_MeasuringUnit]
GO
ALTER TABLE [dbo].[Units]  WITH CHECK ADD  CONSTRAINT [FK_Units_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[Units] CHECK CONSTRAINT [FK_Units_Products]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Employees]
GO
ALTER TABLE [dbo].[VacationsRecords]  WITH CHECK ADD  CONSTRAINT [FK_VacationsRecords_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[VacationsRecords] CHECK CONSTRAINT [FK_VacationsRecords_Employees]
GO
ALTER TABLE [dbo].[WareHouse]  WITH CHECK ADD  CONSTRAINT [FK_WareHouse_Employees] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[Employees] ([EmployeeID])
GO
ALTER TABLE [dbo].[WareHouse] CHECK CONSTRAINT [FK_WareHouse_Employees]
GO
ALTER TABLE [dbo].[BanksAccounts]  WITH CHECK ADD  CONSTRAINT [CK__BanksAcco__Balan__1960B67E] CHECK  (([Balance]>=(0)))
GO
ALTER TABLE [dbo].[BanksAccounts] CHECK CONSTRAINT [CK__BanksAcco__Balan__1960B67E]
GO
ALTER TABLE [dbo].[PurchaseInvoice]  WITH CHECK ADD  CONSTRAINT [CHK_Amount_NonNegative] CHECK  (([Amount]>=(0)))
GO
ALTER TABLE [dbo].[PurchaseInvoice] CHECK CONSTRAINT [CHK_Amount_NonNegative]
GO
ALTER TABLE [dbo].[PurchaseInvoice]  WITH CHECK ADD  CONSTRAINT [CHK_Quantity_NonNegative] CHECK  (([RemainingQuantity]>=(0)))
GO
ALTER TABLE [dbo].[PurchaseInvoice] CHECK CONSTRAINT [CHK_Quantity_NonNegative]
GO
/****** Object:  StoredProcedure [dbo].[SP_AddAnExistingProductInSpecifiedWareHouse]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddAnExistingProductInSpecifiedWareHouse]
    @Name NVARCHAR(150),
    @ItemName NVARCHAR(20),
    @WareHouse NVARCHAR(150),
	@Barcode nvarchar(25),
	@PurchasingPrice Money,
	@MeasuringUnit1 nvarchar(70),
	@MeasuringUnit2 nvarchar(70),
	@MeasuringUnit3 nvarchar(70),
	@MeasuringUnit4 nvarchar(70),
	@DefaultUnit nvarchar(70),
	@Size2 int,
	@Size3 int,
	@Size4 int,
	@MeasuringUnitPrice1 Money,
	@MeasuringUnitPrice2 Money,
	@MeasuringUnitPrice3 Money,
	@MeasuringUnitPrice4 Money,
	@MinimumSale1 Money,
	@MinimumSale2 Money,
	@MinimumSale3 Money,
	@MinimumSale4 Money,
	@MinimumAmount smallint,
	@Note nvarchar(200),
	@UserID smallint,
	@ExipryDate smallint,
	@ShelfLifeUnit tinyint,
    @NewProductID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   
DECLARE @WareHouseID SMALLINT;

    SELECT @WareHouseID = WareHouseID FROM WareHouse WHERE Name = @WareHouse;


-- Product
 INSERT INTO Products(ProductID, Name, ItemID,Amount,Barcode,PurchasingPrice,MinimumAmount,Note,WareHouseID,IsActive,ExipryDate,ShelfLifeUnit) 
VALUES 
( (SELECT ISNULL((SELECT MAX(ProductID) + 1 FROM Products), 1)),@Name,(Select ItemID From Items Where Name = @ItemName) ,0,@Barcode,@PurchasingPrice,@MinimumAmount,@Note,@WareHouseID , 1,@ExipryDate,@ShelfLifeUnit)
        SET @NewProductID = (SELECT MAX(ProductID)  FROM Products);

		-- Units
		Declare @vUnit1 int;	declare @vUnit2 int;	declare @vUnit3 int;	declare @vUnit4 int;
		                       -- 1
EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit1,@Item = @ItemName,@Size = 1, @RankSize = 1, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit1 OUTPUT ;
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit1,@Price = @MeasuringUnitPrice1, @UserID = @UserID , @LowestPrice = @MinimumSale1 ;

IF @MeasuringUnit2 is not NULL -- 2
begin

EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit2,@Item = @ItemName,@Size = @Size2, @RankSize = 2, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit2 OUTPUT ;
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit2,@Price = @MeasuringUnitPrice2, @UserID = @UserID, @LowestPrice = @MinimumSale2 ;
 
end;
 
IF @MeasuringUnit3 is not NULL -- 3
begin
 
EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit3,@Item = @ItemName,@Size = @Size3, @RankSize = 3, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit3 OUTPUT ;
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit3,@Price = @MeasuringUnitPrice3, @UserID = @UserID , @LowestPrice = @MinimumSale3 ;

end;

IF @MeasuringUnit4 is not NULL -- 4
begin

EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit4,@Item = @ItemName,@Size = @Size4, @RankSize = 4, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit4 OUTPUT ; 
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit4,@Price = @MeasuringUnitPrice4, @UserID = @UserID , @LowestPrice = @MinimumSale4;
end;


COMMIT;
END TRY
BEGIN CATCH

    ROLLBACK;
		 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

END CATCH;
End

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewActivation]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_AddNewActivation]
    @MacAddress NVARCHAR(200) ,
    @ActivationCode NVARCHAR(MAX) ,
    @NewActivationID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        INSERT INTO Activation (ActivationID,	MacAddress,	ActivationCode,	CreatedAt) 
        VALUES (1, @MacAddress,@ActivationCode,getdate());

        SET @NewActivationID = (SELECT MAX(ActivationID) FROM Activation);
    END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBank]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewBank]
    @BankName NVARCHAR(150),
    @NewBankID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        INSERT INTO Banks (BankID, Name) 
        VALUES ((SELECT ISNULL(MAX(BankID) + 1, 1) FROM Banks), @BankName);

        SET @NewBankID = (SELECT MAX(BankID) FROM Banks);
    END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankAccount]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankAccount]
    @BankName nvarchar(150),
    @PersonName NVARCHAR(200),
    @AccountNumber NVARCHAR(34),
    @IBAN NVARCHAR(34),
	@Balance money,
	@IsAccountPersonal bit,
    @NewAccountID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	BEGIN TRY

    INSERT INTO BanksAccounts (AccountID, BankID, AccountNumber, IBAN, Balance,PersonID,IsPersonalAccount,IsActive) 
        VALUES ((SELECT ISNULL((SELECT MAX(AccountID) + 1 FROM BanksAccounts), 1)), (Select BankID From Banks Where Name = @BankName) , @AccountNumber,@IBAN, @Balance,(Select PersonID From Persons Where Name = @PersonName) , @IsAccountPersonal ,1);
           SET @NewAccountID = (SELECT MAX(AccountID)  FROM BanksAccounts);
    END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankBranches]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankBranches]
    @BranchesName nvarchar(200),
    @BankName nvarchar(150),
	@BankLocation nvarchar(300),
    @NewBankBranchesID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	BEGIN TRY

    INSERT INTO BankBranches(BankBranchesID, BranchName,BankID,Location) 
        VALUES ((SELECT ISNULL((SELECT MAX(BankBranchesID) + 1 FROM BankBranches), 1))
		, @BranchesName ,(SELECT BankID  FROM Banks Where Name =  @BankName ), @BankLocation);
           SET @NewBankBranchesID = (SELECT MAX(BankBranchesID)  FROM BankBranches);

 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankCheck]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewBankCheck]
	@CheckNumber  nvarchar(20), 
	@Amount decimal(12, 2), 
	@Status bit,
	@CheckStatus bit,
	@UserID smallint,
	@CheckCashingDate datetime,
	@NewCheckID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

		BEGIN TRY

 INSERT INTO Checks(CheckID	,CheckNumber,	Amount	,CheckDate	,DateOfCashingTheCheck,	Status,	CheckStatus	,UserID,CheckCashingDate)
VALUES 
(ISNULL((SELECT MAX(CheckID) + 1 FROM Checks), 1) , @CheckNumber ,@Amount,GetDate(),null,@Status,@CheckStatus,@UserID,@CheckCashingDate)

        SET @NewCheckID = (SELECT MAX(CheckID)  FROM Checks);


 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankCheckFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankCheckFromClient]
	@CheckID  int, 
	@ClientID smallint, 
	@FromAccountID smallint,
	@SaleID int,
	@Note nvarchar(150),
	@NewCheckFromClientID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY


 INSERT INTO ChecksFromClients(CheckFromClientID,	CheckID,	ClientID,	BankAccountID,	SaleID,	Note)
VALUES 
(ISNULL((SELECT MAX(CheckFromClientID) + 1 FROM ChecksFromClients), 1) , @CheckID ,@ClientID,@FromAccountID,@SaleID,@Note)

        SET @NewCheckFromClientID = (SELECT MAX(CheckFromClientID)  FROM ChecksFromClients);

 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankCheckSpecified]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankCheckSpecified]
	@CheckNumber  nvarchar(20), 
	@SupplierID int,
	@AmountCheck decimal(12, 2), 
	@CheckStatus bit,
	@UserID smallint,
	@CheckCashingDate datetime,
	@FromBankAccountIDForCheck int,
	@NoteCheck nvarchar(150),
	@NewCheckID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

   
BEGIN TRANSACTION;

BEGIN TRY

     

      DECLARE @VNewCheckToSupplierID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 0, -- Supplier Or Clients داين
	@CheckStatus = @CheckStatus,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @NewCheckID OUTPUT;

	--------------------
	  EXEC SP_AddNewBankCheckToSupplier 
    @CheckID = @NewCheckID, 
    @SupplierID = @SupplierID, 
	@FromAccountID = @FromBankAccountIDForCheck,
	@OrderID = null,
	@Note = @NoteCheck,
    @NewCheckToSupplierID = @VNewCheckToSupplierID OUTPUT;

	---------------------
	if @CheckStatus = 1
	BEGIN

	EXEC SP_ExecutePaymentOfTheCheckToTheSupplier
	@CheckToSupplierID = @VNewCheckToSupplierID;
	
	    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @AmountCheck
            WHERE [SupplierID]   = @SupplierID;

    END

    
	
    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END


GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankCheckSpecifiedIncoming]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankCheckSpecifiedIncoming]
	@CheckNumber  nvarchar(20), 
	@ClientID int,
	@AmountCheck decimal(12, 2), 
	@CheckStatus bit,
	@UserID smallint,
	@CheckCashingDate datetime,
	@FromBankIDForCheck tinyint,
	@NoteCheck nvarchar(150),
	@ToBankAccountID smallint,
	@AmountTransferBank decimal(12, 2),
    @TreasuryID smallint,
	@AmountTransferCash decimal(12, 2),
	@NewCheckID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

   
BEGIN TRANSACTION;

BEGIN TRY

     

      DECLARE @VNewCheckToSupplierID INT;


	     BEGIN

      DECLARE @VNewCheckFromClientID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 1, -- Supplier Or Clients داين
	@CheckStatus = null,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @NewCheckID OUTPUT;

	--------------------

    EXEC SP_AddNewBankCheckFromClient 
    @CheckID = @NewCheckID, 
    @ClientID = @ClientID, 
	@FromAccountID = @FromBankIDForCheck,
	@SaleID = null,
	@Note = @NoteCheck,
    @NewCheckFromClientID = @VNewCheckFromClientID OUTPUT;

	---------------------
	End

	---------------------
	if @CheckStatus = 1
	BEGIN

	Declare @VTotalPrice decimal(12,2) = 0;  
	 begin

	  if @AmountTransferCash is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountTransferCash;      end
	
	 if  @AmountTransferBank is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountTransferBank;      end


	 if @VTotalPrice != @AmountCheck
	 begin
	 return -1;
	 end

	 end

	
	 if @AmountTransferCash is not null
	 begin
  
    DECLARE @VNewCashingID INT;
	EXEC SP_AddNewCashing 
    @Amount = @AmountTransferCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @VNewCashingID OUTPUT;



	 INSERT INTO CashingChecksATransferringTTreasury(CashingChecksATransferringTTreasuryID,	Amount,	CheckID,	TreasuryID,	TransferringData,	UserID,CashingID) 
            VALUES (ISNULL((SELECT MAX(CashingChecksATransferringTTreasuryID) + 1 FROM CashingChecksATransferringTTreasury), 1)  ,@AmountTransferCash ,@NewCheckID,@TreasuryID,GETDATE(),@UserID,@VNewCashingID);
	
	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @AmountTransferCash
    WHERE [TreasuryID] = @TreasuryID;

	end


     if @AmountTransferBank is not null
	 begin
  
      DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferFromClientID INT;


	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountTransferBank, 
    @FromAccountID = null, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	 INSERT INTO CashingChecksATransferringTMBankAcc(CashingChecksATransferringTMBankAccID	,Amount	,CheckID,	BankTransferID,	ToBankAccountID,	TransferringData	,UserID) 
            VALUES (ISNULL((SELECT MAX(CashingChecksATransferringTMBankAccID) + 1 FROM CashingChecksATransferringTMBankAcc), 1)  ,@AmountTransferBank ,@NewCheckID,@VNewBankTransferID,@ToBankAccountID , GETDATE(),@UserID);

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @AmountTransferBank
    WHERE [AccountID] = @ToBankAccountID;


	end

	 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount - @AmountCheck
    WHERE [ClientID] = @ClientID;
 

  UPDATE [dbo].[Checks]
    SET [DateOfCashingTheCheck] = GetDate(),
	[CheckStatus] = 1
    WHERE [CheckID] = @NewCheckID;

	    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,NULL ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @AmountCheck),(Select SettingID from Settings where SettingID = 23),1,@NewCheckID)


    END
	else
	BEGIN

		    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,NULL ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 22),NULL,@NewCheckID)

	END



	
    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
  INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END


GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankCheckToSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankCheckToSupplier]
	@CheckID  int, 
	@SupplierID smallint, 
	@FromAccountID smallint,
	@OrderID int,
	@Note nvarchar(150),
	@NewCheckToSupplierID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

	BEGIN TRY

 INSERT INTO ChecksToSuppliers(CheckToSupplierID,	CheckID,	SupplierID,	BankAccountID,OrderID,	Note)
VALUES 
(ISNULL((SELECT MAX(CheckToSupplierID) + 1 FROM ChecksToSuppliers), 1) , @CheckID ,@SupplierID,@FromAccountID,@OrderID,@Note)

        SET @NewCheckToSupplierID = (SELECT MAX(CheckToSupplierID)  FROM ChecksToSuppliers);


 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankTransfer]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewBankTransfer]
    @Amount decimal(12, 2),
	@FromAccountID smallint,
	@ToAccountID smallint,
	@Status bit,
	@NewBankTransferID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

 INSERT INTO BankTransfer(BankTransferID,	Amount,	TransferDate,	FromBankAccountID,	ToBankAccountID,	Status) 
VALUES 
(ISNULL((SELECT MAX(BankTransferID) + 1 FROM BankTransfer), 1),@Amount,GetDate(),@FromAccountID,@ToAccountID,@Status)

        SET @NewBankTransferID = (SELECT MAX(BankTransferID)  FROM BankTransfer);




	COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
  INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankTransferFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankTransferFromClient]
    @ClientID int,
	@BankTransferID int,
	@SaleID int,
	@Note nvarchar(150),
	@NewTransferID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY
 INSERT INTO BankTransferFromClient(TransferID,	ClientID,	BankTransferID,SaleID, Note) 
VALUES 
(ISNULL((SELECT MAX(TransferID) + 1 FROM BankTransferFromClient), 1),@ClientID,@BankTransferID,@SaleID,@Note)

        SET @NewTransferID = (SELECT MAX(TransferID)  FROM BankTransferFromClient);

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankTransferToSpecified]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankTransferToSpecified]
    @TreasuryID Smallint, -- probability is null
	@ExpensesID Smallint, -- probability is null
	@SupplierID Smallint, -- probability is null
	@EmployeeIDForCustodyID Smallint,    -- probability is null
	@EmployeeID Smallint,    -- probability is null
	@ToBankAccountID Smallint,    -- probability is null
	@Amount decimal(12,2),
	@UserID smallint,
	@FromBankAccountID smallint,
	@Note nvarchar(200),
    @NewTransferID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	    BEGIN TRANSACTION;
    
    BEGIN TRY
    

	  DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferFromClientID INT;


    EXEC SP_AddNewBankTransfer 
    @Amount = @Amount, 
    @FromAccountID = @FromBankAccountID , 
    @ToAccountID = NULL,
    @Status = 0,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------
	
 INSERT INTO BankTransferToSpecified(BankTransferToSpecifiedID,	BankTransferID,	TreasuryID	,ExpensesID,	SupplierID,EmployeeIDForCustody,EmployeeID,ToBankAccountID	,UserID 	,Note)
VALUES 
(ISNULL((SELECT MAX(BankTransferToSpecifiedID) + 1 FROM BankTransferToSpecified), 1) ,@VNewBankTransferID ,@TreasuryID  , @ExpensesID ,@SupplierID,@EmployeeIDForCustodyID,@EmployeeID,
      @ToBankAccountID ,
      @UserID,@Note)

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance - @Amount
    WHERE [AccountID] = @FromBankAccountID;


	if @SupplierID is not null
	begin

	 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt - @Amount
    WHERE [SupplierID] = @SupplierID;

	  				    -- CustomerAccountStatement
 
				begin
			    INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID,	Status	 )
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,null ,getdate() ,@Amount ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) - @Amount),(Select SettingID from Settings where SettingID = 16),0)
                end


	end

	IF @ToBankAccountID IS NOT NULL
	begin

	 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @Amount
    WHERE [AccountID] = @ToBankAccountID;

    end

	if @TreasuryID is not null
	begin

	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @Amount
    WHERE [TreasuryID] = @TreasuryID;

	end

		if @EmployeeIDForCustodyID is not null
	begin



	
INSERT INTO [dbo].[FinancialCustody]
           (CustodyID,	Amount,	CashingID	,BankTransferID	,CustodyDate,	EmployeeID	,UserID,	Notes,	RemainingAmount)
            VALUES (ISNULL((SELECT MAX(CustodyID) + 1 FROM FinancialCustody), 1)  , @Amount , null ,@VNewBankTransferID, GetDate() , @EmployeeIDForCustodyID , @UserID,@Note,@Amount);

	end

	if @ExpensesID is not null
	begin


INSERT INTO [dbo].[ExpensesCustody]
           (ExpensesCustodyID,	CustodyID,	Amount,	ExpenseID	,UserID,	Notes,DateOfOperation)
            VALUES (ISNULL((SELECT MAX(ExpensesCustodyID) + 1 FROM ExpensesCustody), 1)  ,null, @Amount , @ExpensesID	 , @UserID,@Note, GetDate());


	end



    SET @NewTransferID = (SELECT MAX(BankTransferToSpecifiedID)  FROM BankTransferToSpecified);


    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBankTransferToSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewBankTransferToSupplier]
    @SupplierID smallint,
	@BankTransferID int,
	@OrderID int,
	@Note nvarchar(150),
	@NewTransferID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

		BEGIN TRY
 INSERT INTO BankTransferToSupplier(TransferID,	SupplierID,	BankTransferID,OrderID, Note) 
VALUES 
(ISNULL((SELECT MAX(TransferID) + 1 FROM BankTransferToSupplier), 1),@SupplierID,@BankTransferID,@OrderID,@Note)

        SET @NewTransferID = (SELECT MAX(TransferID)  FROM BankTransferToSupplier);


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewCar]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewCar]
    @EmployeeID SMALLINT,
    @Brand NVARCHAR(100),
	@ReleaseDate NVARCHAR(4),
    @Note NVARCHAR(200),
    @NewCarID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

   
		BEGIN TRY

        INSERT INTO cars (CarID, EmployeeID, Brand, ReleaseDate, Note,IsActive) 
        VALUES ((SELECT ISNULL((SELECT MAX(CarID) + 1 FROM Cars), 1)), @EmployeeID, @Brand,@ReleaseDate, @Note,1);

        SET @NewCarID = (SELECT MAX(CarID) FROM Cars)



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper handling
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewCashing]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewCashing]
    @Amount decimal(12, 2),
	@TreasuryIDAcc smallint,
	@Status bit,
	@NewCashingID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
	BEGIN TRY
 INSERT INTO Cashing(CashingID, Amount,PaymentDate,TreasuryID,Status) 
VALUES 
((SELECT ISNULL((SELECT MAX(CashingID) + 1 FROM Cashing), 1)),@Amount,GetDate(),@TreasuryIDAcc,@Status)

        SET @NewCashingID = (SELECT MAX(CashingID)  FROM Cashing);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewCashingFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewCashingFromClient]
    @SaleID INT,
	@CashingID int,
	@ClientID int,
	@UserID smallint,
	@SupplierID smallint,
    @CashingSaleID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
			BEGIN TRY
    INSERT INTO CashingFromClient(CashFromClientID, SaleID,CashingID,ClientID,UserID,SupplierID) 
        VALUES (ISNULL((SELECT MAX(CashFromClientID) + 1 FROM CashingFromClient), 1), @SaleID,@CashingID,@ClientID,@UserID,@SupplierID);
           SET @CashingSaleID = (SELECT MAX(CashFromClientID)  FROM CashingFromClient);


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewCashingToSpecified]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewCashingToSpecified]
    @TreasuryID Smallint,
	@Note nvarchar(200),
	@Amount decimal(12,2),
	@UserID smallint,

	@SupplierID Smallint,    -- probability is null
	@ToBankAccID smallint ,  -- probability is null
	@ToTreasuryID Smallint,  -- probability is null
	@ToEmployeeID Smallint,  -- probability is null
	@ExpensesID Smallint,    -- probability is null
	@EmployeeIDForCustodyID Smallint,    -- probability is null
    @NewCashingID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	    BEGIN TRANSACTION;
    
    BEGIN TRY
    
	       
    EXEC SP_AddNewCashing 
    @Amount = @Amount, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 0,
    @NewCashingID = @NewCashingID OUTPUT;


	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance - @Amount
    WHERE [TreasuryID] = @TreasuryID;
  


INSERT INTO [dbo].[CashingToSpecified]
           ([CashingToSpecifiedID]
           ,[CashingID]
           ,[SupplierID]
           ,[BankAccID]
           ,[TreasuryID] -- To Another Treasury
           ,[EmployeeID]
           ,[ExpensesID]
           ,[UserID]
           ,[Note])
            VALUES (ISNULL((SELECT MAX(CashingToSpecifiedID) + 1 FROM CashingToSpecified), 1)  ,@NewCashingID ,@SupplierID,@ToBankAccID ,@ToTreasuryID,@ToEmployeeID,@ExpensesID, @UserID,@Note);

    IF @SupplierID IS NOT NULL
	begin

	 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt - @Amount
    WHERE [SupplierID] = @SupplierID;


	   -- CustomerAccountStatement
				begin
			    INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID,	Status	 )
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,NULL ,getdate() ,@Amount ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) - @Amount),(Select SettingID from Settings where SettingID = 17),0)
                end


    end

	IF @ToBankAccID IS NOT NULL
	begin

	 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @Amount
    WHERE [AccountID] = @ToBankAccID;

    end

    IF @ToTreasuryID IS NOT NULL
	begin

	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @Amount
    WHERE [TreasuryID] = @ToTreasuryID;

    end
	
	if @EmployeeIDForCustodyID is not null
	begin

	
INSERT INTO [dbo].[FinancialCustody]
           (CustodyID,	Amount,	CashingID	,BankTransferID	,CustodyDate,	EmployeeID	,UserID,	Notes,	RemainingAmount)
            VALUES (ISNULL((SELECT MAX(CustodyID) + 1 FROM FinancialCustody), 1)  , @Amount , @NewCashingID ,null, GetDate() , @EmployeeIDForCustodyID , @UserID,@Note,@Amount);

	end

	if @ExpensesID is not null
	begin


INSERT INTO [dbo].[ExpensesCustody]
           (ExpensesCustodyID,	CustodyID,	Amount,	ExpenseID	,UserID,	Notes,DateOfOperation)
            VALUES (ISNULL((SELECT MAX(ExpensesCustodyID) + 1 FROM ExpensesCustody), 1)  ,null, @Amount , @ExpensesID	 , @UserID,@Note,GetDate() );


	end




    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewCashingToSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_AddNewCashingToSupplier]
    @OrderID INT,
	@CashingID int,
	@SupplierID smallint,
    @CashingOrderID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
			BEGIN TRY

    INSERT INTO CashingToSuppliers(CashingOrderID, OrderID,CashingID,SupplierID) 
        VALUES ((SELECT ISNULL((SELECT MAX(CashingOrderID) + 1 FROM CashingToSuppliers), 1))
		, @OrderID,@CashingID,@SupplierID);
           SET @CashingOrderID = (SELECT MAX(CashingOrderID)  FROM CashingToSuppliers);


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewClient]
    @Name nvarchar(200),
    @PhoneNumber NVARCHAR(20),
	@Address NVARCHAR(100),
	@ClientTypeID SmallInt,
	@Limit Money,
	@Note nvarchar(300),
	@ClientClassification nvarchar(100),
	@OutstandingDebtsAddNew decimal(12,2),	
	@NewClientID Int OUTPUT

 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   
    
DECLARE @PersonID INT;
EXEC SP_AddNewPerson 
    @Name = @Name, 
    @PhoneNumber = @PhoneNumber, 
    @Address = @Address,
 @NewPersonID = @PersonID OUTPUT;


 INSERT INTO Clients(ClientID, PersonID, Limit,DeservedAmount,ClientTypeID,Note,IsActive,ClientClassificationID) 
VALUES 
((SELECT ISNULL((SELECT MAX(ClientID) + 1 FROM Clients), 1))
,@PersonID,@Limit,@OutstandingDebtsAddNew,@ClientTypeID,@Note, 1,(Select ClientsClassificationID From ClientClassification Where ClientClassification.Type = @ClientClassification))

        SET @NewClientID = (SELECT MAX(ClientID)  FROM Clients);


 INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID)
 VALUES 
((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@NewClientID,null,getdate(),@OutstandingDebtsAddNew,null, @OutstandingDebtsAddNew,(Select SettingID from Settings where SettingID = 24))

    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
      INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewClientType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewClientType]
    @Name nvarchar(100),
	@NewClientTypeID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY
 INSERT INTO ClientTypes(ClientTypeID, Name) 
VALUES 
((SELECT ISNULL((SELECT MAX(ClientTypeID) + 1 FROM ClientTypes), 1))
,@Name)

        SET @NewClientTypeID = (SELECT MAX(ClientTypeID)  FROM ClientTypes);




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewDamagedGoods]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewDamagedGoods]
    @InvoiceString NVARCHAR(MAX),
    @SourceOfTheGoodsString NVARCHAR(MAX), --probability ia null
    @RowsCount SMALLINT,
    @RowsCountOfSourceOfTheGoods smallint,  --probability ia null
	@WareHouse  nvarchar(150),
    @UserID SMALLINT,
    @NewDamagedID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

	    -- DamagedID	ProductID	PurchaseInvoiceID	Quantity	MeasuringUnitID	DamagedTypeID	DateOfDamage	UserID	Note

        -- Temporary table structure
        DECLARE @InvoiceTable TABLE (
            DamagedID INT,
		    ProductID INT,
            Quantity DECIMAL(9, 2),
	        MeasuringUnitID SMALLINT,
            DamagedTypeID tinyint,
			DateOfDamage  datetime,
			UserID smallint,
			Note nvarchar(100)
        );


        DECLARE @RowData NVARCHAR(MAX);
        DECLARE @VDamagedGoodsID INT;
        DECLARE @VProduct NVARCHAR(70);
        DECLARE @VQuantity DECIMAL(9, 2);
        DECLARE @VCauseOfDamage NVARCHAR(100)
	    DECLARE @VCauseOfDamageID tinyint;
        DECLARE @VMeasuringUnit NVARCHAR(70);
        DECLARE @VNote NVARCHAR(70);
        DECLARE @VMeasuringUnitID SMALLINT;
        DECLARE @VProductID INT;

		Declare @IfSelectedOrDefault bit; -- 

        SET @VDamagedGoodsID = (SELECT ISNULL((SELECT MAX(DamagedID) + 1 FROM DamagedGoods), 1));

		Declare @ItsFinished bit;
		Set @ItsFinished = 0

WHILE @RowsCount > 0 
BEGIN
    -- Extract the first row from @InvoiceString
    SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);
    -- Update @InvoiceString to remove the processed row
    SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));

    -- Extract the Product
    SET @VProduct = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Measuring Unit
    SET @VMeasuringUnit = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Quantity
    SET @VQuantity = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(9, 2));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    SET @VCauseOfDamage =  LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the IfSelectedOrDefault (1 or 0)
    SET @IfSelectedOrDefault = CASE 
        WHEN LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) = '0' THEN 0 
        ELSE 1 
    END
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));


    SET @VNote = LTRIM(RTRIM(@RowData));

	 

    -- Get MeasuringUnitID based on the MeasuringUnit
    SELECT @VMeasuringUnitID = MeasuringUnitID
    FROM MeasuringUnit
    WHERE MeasuringUnit = @VMeasuringUnit;



    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @VProduct,
        @MeasuringUnitName = @VMeasuringUnit,
        @WareHouse = @WareHouse,
        @ProductID = @VProductID OUTPUT;


		SELECT  @VCauseOfDamageID = DamagedTypeID
		From DamagedType
		where Name = @VCauseOfDamage


    -- Update Products table if ReceivingStatus = 1



    -- Insert the processed row into the InvoiceTable
    INSERT INTO @InvoiceTable (DamagedID	,ProductID	,Quantity	,MeasuringUnitID	,DamagedTypeID	,DateOfDamage	,UserID	,Note)
    VALUES (
        @VDamagedGoodsID,
        @VProductID,
        @VQuantity,
        @VMeasuringUnitID,
        @VCauseOfDamageID,
		getdate(),
        @UserID,
		@VNote
    );

	-- Movements Of Goods Sold

	if @IfSelectedOrDefault = 0
	begin
	 EXEC dbo.SP_UpdateDoingFirstInFirstOutDefaultForDamagedGoods
    @ProductID = @VProductID,
    @Quantity = @VQuantity,
	@WareHouse  = @WareHouse,
    @MeasuringUnit = @VMeasuringUnit
	end;
	else
	begin
	      if @ItsFinished = 0
		  begin
    
			      DECLARE @RowDataForSource NVARCHAR(MAX);
                  DECLARE @purchasesInvoiceID INT;
                  DECLARE @MeasuringUnitInInvoice NVARCHAR(70);
                  DECLARE @DiffrenceQuantityInString DECIMAL(12, 2);
				  DECLARE @DiffrenceQuantitySmallestUnit DECIMAL(11, 3); 
				  
                  SET @RowsCountOfSourceOfTheGoods = (SELECT LEN(@SourceOfTheGoodsString) - LEN(REPLACE(@SourceOfTheGoodsString, '@@', ''))) / 2;
                  
                  WHILE @RowsCountOfSourceOfTheGoods > 0 
                  BEGIN
                  -- Extract the first row from @SourceOfTheGoodsString
                  SET @RowDataForSource = LEFT(@SourceOfTheGoodsString, CHARINDEX('@@', @SourceOfTheGoodsString) - 1);
                  -- Update @SourceOfTheGoodsString to remove the processed row
                  SET @SourceOfTheGoodsString = SUBSTRING(@SourceOfTheGoodsString, CHARINDEX('@@', @SourceOfTheGoodsString) + 2, LEN(@SourceOfTheGoodsString));
                
                  -- Extract the purchasesInvoiceID (as int)
                  SET @purchasesInvoiceID = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowDataForSource, 1, CHARINDEX('//', @RowDataForSource) - 1))) AS INT);
                  SET @RowDataForSource = SUBSTRING(@RowDataForSource, CHARINDEX('//', @RowDataForSource) + 2, LEN(@RowDataForSource));
                
                  -- Extract the MeasuringUnitInInvoice (as nvarchar(70))
                  SET @MeasuringUnitInInvoice = LTRIM(RTRIM(SUBSTRING(@RowDataForSource, 1, CHARINDEX('//', @RowDataForSource) - 1)));
                  SET @RowDataForSource = SUBSTRING(@RowDataForSource, CHARINDEX('//', @RowDataForSource) + 2, LEN(@RowDataForSource));
                
                
                  SET @DiffrenceQuantityInString = TRY_CAST(LTRIM(RTRIM(@RowDataForSource)) AS DECIMAL(12, 2));
                
                

                  DECLARE  @MeasuringUnitAsSmallestUnit NVARCHAR(70); 
	                 
                 SET @MeasuringUnitAsSmallestUnit = (
                     SELECT TOP 1 MeasuringUnit.MeasuringUnit
                     FROM MeasuringUnit 
                     INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
                     INNER JOIN Products ON Units.ProductID = Products.ProductID 
                     WHERE Products.ProductID = @VProductID 	
                     ORDER BY RankSize DESC
                 );
                 

              EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @VProductID,
                @FromMeasuringUnitName = @MeasuringUnitInInvoice ,
                @ToMeasuringUnitName = @MeasuringUnitAsSmallestUnit,
	            @Quantity = @DiffrenceQuantityInString,
                @Amount = @DiffrenceQuantitySmallestUnit OUTPUT


				  UPDATE [dbo].[PurchaseInvoice]
                SET [RemainingQuantity] = RemainingQuantity - @DiffrenceQuantitySmallestUnit
                WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
				
				  INSERT INTO MovementDamagedGoods(MovementDamagedGoodID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID,DateOfDamage) 
            VALUES (ISNULL((SELECT MAX(MovementDamagedGoodID) + 1 FROM MovementDamagedGoods), 1) ,@purchasesInvoiceID,@DiffrenceQuantitySmallestUnit,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @MeasuringUnitAsSmallestUnit ), GETDATE())


			set @ItsFinished = 1;
			set @RowsCountOfSourceOfTheGoods = @RowsCountOfSourceOfTheGoods - 1 ;
            end

	
	      end
     end
	
        DECLARE @Amount DECIMAL(11, 3);
		DECLARE  @MeasuringUnitAsSmallestUnitMain NVARCHAR(70); 
	                 
                 SET @MeasuringUnitAsSmallestUnitMain = (
                     SELECT TOP 1 MeasuringUnit.MeasuringUnit
                     FROM MeasuringUnit 
                     INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
                     INNER JOIN Products ON Units.ProductID = Products.ProductID 
                     WHERE Products.ProductID = @VProductID 	
                     ORDER BY RankSize DESC
                 );

		     EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @VProductID,
                @FromMeasuringUnitName = @VMeasuringUnit,
                @ToMeasuringUnitName = @MeasuringUnitAsSmallestUnitMain,
	            @Quantity = @VQuantity,
                @Amount = @Amount OUTPUT

        UPDATE Products
        SET Amount = Products.Amount - @Amount
        WHERE ProductID = @VProductID;

	    -- Increment purchasesInvoiceID
    SET @VDamagedGoodsID = @VDamagedGoodsID + 1;

    -- Decrement the RowsCount
    SET @RowsCount = @RowsCount - 1;
END;

        -- Insert data into PurchaseInvoice table
        INSERT INTO [DamagedGoods] (DamagedID,	ProductID	,Quantity,	MeasuringUnitID,	DamagedTypeID,	DateOfDamage,	UserID	,Note)
        SELECT
            DamagedID,
            ProductID,
            Quantity,
            MeasuringUnitID,
			DamagedTypeID,
            DateOfDamage,
			UserID,
			Note
        FROM @InvoiceTable;


		    
               SET @NewDamagedID = (SELECT MAX(DamagedID) FROM DamagedGoods);

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
		 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewDamagedType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewDamagedType]
    @DamagedTypeName nvarchar(100),
    @NewDamagedTypeID tinyint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

			BEGIN TRY
    INSERT INTO DamagedType(DamagedTypeID, Name) 
        VALUES (ISNULL((SELECT MAX(DamagedTypeID) + 1 FROM DamagedType), 1) , @DamagedTypeName );
           SET @NewDamagedTypeID = (SELECT MAX(DamagedTypeID)  FROM DamagedType);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewEmployee]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewEmployee]
    @Name nvarchar(200),
    @PhoneNumber NVARCHAR(20),
	@Address NVARCHAR(100),
	@PositionID Smallint,
    @WorkStartTime time(0), 
	@WorkEndTime time(0),
	@NumberOfWorkingHours decimal(4,2),
	@NewEmployeeID SmallINT OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   
    
DECLARE @PersonID INT;
EXEC SP_AddNewPerson 
    @Name = @Name, 
    @PhoneNumber = @PhoneNumber, 
    @Address = @Address,
 @NewPersonID = @PersonID OUTPUT;


 INSERT INTO Employees(EmployeeID, PersonID, PositionID,IsActive,WorkStartTime,	WorkEndTime	,NumberOfWorkingHours) 
VALUES 
((SELECT ISNULL((SELECT MAX(EmployeeID) + 1 FROM Employees), 1))
,@PersonID,@PositionID,1,@WorkStartTime	,@WorkEndTime	,@NumberOfWorkingHours)

        SET @NewEmployeeID = (SELECT MAX(EmployeeID)  FROM Employees);

    COMMIT;
END TRY
BEGIN CATCH

    -- Rollback in case of error

    ROLLBACK;
  INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewExpense]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewExpense]
    @ExpenseName nvarchar(100),
	@Section nvarchar(50),
	@NewExpenseID smallInt OUTPUT
 WITH ENCRYPTION AS
BEGIN

	BEGIN TRY

 INSERT INTO Expenses(ExpenseID,	Name,	SectionID)
VALUES 
(ISNULL((SELECT MAX(ExpenseID) + 1 FROM Expenses), 1) , @ExpenseName , (Select Sections.SectionID from Sections Where Sections.Name = @Section ))

        SET @NewExpenseID = (SELECT MAX(ExpenseID)  FROM Expenses);




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewExpensesCustody]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewExpensesCustody]
    @InvoiceString nvarchar(Max),
	@RowsCount smallint,
	@CustodyID int,
	@UserID smallint,
	@ReminingAmount  decimal(9,2),
	@AmountCash decimal(9,2), -- probability is null
	@TreasuryID tinyint,-- probability is null
	@AmountBank decimal(9,2), -- probability is null
	@ToBankAccountID smallint, -- probability is null
	@FromBankID tinyint, -- probability is null
	@NewID tinyint output

 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   
   DECLARE @RowData NVARCHAR(MAX);
DECLARE @ExpenseID SMALLINT;
DECLARE @Amount DECIMAL(9,2);
DECLARE @Note NVARCHAR(150);

-- Update calculation for RowsCount to correctly count the number of rows
SET @RowsCount = (LEN(@InvoiceString) - LEN(REPLACE(@InvoiceString, '@@', ''))) / 2;

WHILE @RowsCount > 0
BEGIN
    -- Ensure that @@ exists in the string
    IF CHARINDEX('@@', @InvoiceString) > 0
    BEGIN
        -- Extract the first row from @InvoiceString
        SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);

        -- Update @InvoiceString to remove the processed row
        SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));

        -- Ensure that // exists for extracting ExpenseID
        IF CHARINDEX('//', @RowData) > 0
        BEGIN
            -- Extract the ExpenseID
            SET @ExpenseID = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS SMALLINT);
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));
        END
        ELSE
        BEGIN
            SET @ExpenseID = NULL; -- Handle missing ExpenseID gracefully
        END

        -- Ensure that // exists for extracting Amount
        IF CHARINDEX('//', @RowData) > 0
        BEGIN
            -- Extract the Amount
            SET @Amount = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(9,2));
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));
        END
        ELSE
        BEGIN
            SET @Amount = NULL; -- Handle missing Amount gracefully
        END

        -- The rest of the string should be the Note
        SET @Note = LTRIM(RTRIM(@RowData));

        -- Decrease the row count
        SET @RowsCount = @RowsCount - 1;
    END
    ELSE
    BEGIN
        -- Break out of the loop if no more @@ are found
        BREAK;
    END
    

	

	
 INSERT INTO ExpensesCustody(ExpensesCustodyID,	CustodyID,	Amount,	ExpenseID,	UserID	,Notes,DateOfOperation) 
VALUES 
(ISNULL((SELECT MAX(ExpensesCustodyID) + 1 FROM ExpensesCustody), 1),@CustodyID,@Amount,@ExpenseID,@UserID,@Note, GetDate())


    -- Decrease the row count
    SET @RowsCount = @RowsCount - 1;

	END;


	 UPDATE [dbo].[FinancialCustody]
    SET [RemainingAmount] =  @ReminingAmount
    WHERE [CustodyID] = @CustodyID;

	if	@AmountCash is not null 
	begin

	declare @NewCashingID int = 0;
	    EXEC SP_AddNewCashing 
    @Amount = @AmountCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @NewCashingID OUTPUT;



    INSERT INTO CashingFromClient(CashFromClientID, SaleID,CashingID,ClientID,UserID,CustodyID) 
        VALUES (ISNULL((SELECT MAX(CashFromClientID) + 1 FROM CashingFromClient), 1), null,@NewCashingID,null,null,@CustodyID);

			 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @AmountCash
    WHERE [TreasuryID] = @TreasuryID;


	end

	if	@AmountBank is not null 
	begin

	 DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferFromClientID INT;


    EXEC SP_AddNewBankTransfer 
    @Amount = @AmountBank, 
    @FromAccountID = NULL, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;


	
 INSERT INTO ReceivingBankTransfers( ReceivingBankTransferID,BankTransferID,	ClientID,	FromBankID,	UserID,	Note,CustodyID)
VALUES 
(ISNULL((SELECT MAX(ReceivingBankTransferID) + 1 FROM ReceivingBankTransfers), 1) ,@VNewBankTransferID ,null  , @FromBankID , @UserID,@Note,@CustodyID)

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @AmountBank
    WHERE [AccountID] = @ToBankAccountID;


	end

	set @NewID= 1;




    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
    
		 -- Log the error details into the ErrorLog table
    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
    VALUES 
    (
        ERROR_NUMBER(),      -- Returns the error number
        ERROR_SEVERITY(),    -- Returns the severity of the error
        ERROR_STATE(),       -- Returns the error state number
        ERROR_PROCEDURE(),   -- Returns the name of the stored procedure or trigger where the error occurred
        ERROR_LINE(),        -- Returns the line number where the error occurred
        ERROR_MESSAGE()      -- Returns the complete error message
    );
END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewGoodsTransferBetweenWareHouse]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewGoodsTransferBetweenWareHouse]
    @InvoiceString NVARCHAR(MAX),
    @SourceOfTheGoodsString NVARCHAR(MAX), --probability ia null
    @RowsCount SMALLINT,
    @RowsCountOfSourceOfTheGoods smallint,  --probability ia null
	@SourceWarehouseName nvarchar(150),
	@ToWarehouseName  nvarchar(150),
    @UserID SMALLINT,
    @NewpurchasesInvoiceID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

       --   GoodsTransferInvoiceID	GoodsTransferID	ProductID	Quantity	MeasuringUnitID	Note

        -- Temporary table structure
        DECLARE @InvoiceTable TABLE (
            GoodsTransferInvoiceID INT,
			GoodsTransferID INT,
		    ProductID INT,
			ToProductID int,
            Quantity DECIMAL(9, 2),
	        MeasuringUnitID SMALLINT,
			Note nvarchar(100)
        );


        DECLARE @RowData NVARCHAR(MAX);
        DECLARE @VGoodsTransferID INT;   
		DECLARE @VGoodsTransferInvoiceID INT;
        DECLARE @VProduct NVARCHAR(70);
        DECLARE @VQuantity DECIMAL(9, 2);
        DECLARE @VMeasuringUnit NVARCHAR(70);
        DECLARE @VNote NVARCHAR(70);
        DECLARE @VMeasuringUnitID SMALLINT;
        DECLARE @VProductID INT;
		Declare @IfSelectedOrDefault bit; 


		Declare @ItsFinished bit;
		Set @ItsFinished = 0


				-- Insert the processed row into the InvoiceTable
    INSERT INTO GoodsTransferBetweenWareHouses(GoodsTransferID	,TransferDate,	SourceWarehouseID,	ToWarehouseID	,UserID)
    VALUES(
        ISNULL((SELECT MAX(GoodsTransferID) + 1 FROM GoodsTransferBetweenWareHouses), 1),
        GetDate(),
      ( SELECT        WareHouseID
FROM            WareHouse Where  WareHouse.Name = @SourceWarehouseName ),
        ( SELECT        WareHouseID
FROM            WareHouse Where  WareHouse.Name = @ToWarehouseName ),
        @UserID );

 SELECT @VGoodsTransferID = MAX(GoodsTransferID) FROM GoodsTransferBetweenWareHouses;
	
 SET @VGoodsTransferInvoiceID = (SELECT ISNULL((SELECT MAX(GoodsTransferInvoiceID) + 1 FROM GoodsTransferBetweenWareHousesInvoice), 1));


WHILE @RowsCount > 0 
BEGIN
    -- Extract the first row from @InvoiceString
    SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);
    -- Update @InvoiceString to remove the processed row
    SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));

    -- Extract the Product
    SET @VProduct = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Measuring Unit
    SET @VMeasuringUnit = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Quantity
    SET @VQuantity = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(9, 2));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the IfSelectedOrDefault (1 or 0)
    SET @IfSelectedOrDefault = CASE 
        WHEN LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) = '0' THEN 0 
        ELSE 1 
    END
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    SET @VNote = LTRIM(RTRIM(@RowData));

	 

    -- Get MeasuringUnitID based on the MeasuringUnit
    SELECT @VMeasuringUnitID = MeasuringUnitID
    FROM MeasuringUnit
    WHERE MeasuringUnit = @VMeasuringUnit;



    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @VProduct,
        @MeasuringUnitName = @VMeasuringUnit,
        @WareHouse = @SourceWarehouseName,
        @ProductID = @VProductID OUTPUT;


					        DECLARE @VNewProductID INT;
    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @VProduct,
        @MeasuringUnitName = @VMeasuringUnit,
        @WareHouse = @ToWarehouseName,
        @ProductID = @VNewProductID OUTPUT;

    -- Insert the processed row into the InvoiceTable
    INSERT INTO @InvoiceTable (GoodsTransferInvoiceID ,GoodsTransferID ,ProductID,ToProductID ,Quantity ,MeasuringUnitID ,Note )
    VALUES (
        @VGoodsTransferInvoiceID,
		@VGoodsTransferID,
        @VProductID,
		@VNewProductID,
        @VQuantity,
        @VMeasuringUnitID,
		@VNote
    );

	-- Movements Of Goods Sold


	if @IfSelectedOrDefault = 0
	begin
	 EXEC dbo.SP_UpdateDoingFirstInFirstOutDefaultForTransferBetweenWareHouse
    @ProductID = @VProductID,
	@ToProductID = @VNewProductID,
    @Quantity = @VQuantity,
	@WareHouse  = @SourceWarehouseName,
    @MeasuringUnit = @VMeasuringUnit
	end;
	else
	begin
	      if @ItsFinished = 0
		  begin
    
			      DECLARE @RowDataForSource NVARCHAR(MAX);
                  DECLARE @purchasesInvoiceID INT;
                  DECLARE @MeasuringUnitInInvoice NVARCHAR(70);
                  DECLARE @DiffrenceQuantityInString DECIMAL(12, 2);
				  DECLARE @DiffrenceQuantity DECIMAL(11, 2); 


                  SET @RowsCountOfSourceOfTheGoods = (SELECT LEN(@SourceOfTheGoodsString) - LEN(REPLACE(@SourceOfTheGoodsString, '@@', ''))) / 2;
                  
                  WHILE @RowsCountOfSourceOfTheGoods > 0
                  BEGIN
                  -- Extract the first row from @SourceOfTheGoodsString
                  SET @RowDataForSource = LEFT(@SourceOfTheGoodsString, CHARINDEX('@@', @SourceOfTheGoodsString) - 1);
                  -- Update @SourceOfTheGoodsString to remove the processed row
                  SET @SourceOfTheGoodsString = SUBSTRING(@SourceOfTheGoodsString, CHARINDEX('@@', @SourceOfTheGoodsString) + 2, LEN(@SourceOfTheGoodsString));
                
                  -- Extract the purchasesInvoiceID (as int)
                  SET @purchasesInvoiceID = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowDataForSource, 1, CHARINDEX('//', @RowDataForSource) - 1))) AS INT);
                  SET @RowDataForSource = SUBSTRING(@RowDataForSource, CHARINDEX('//', @RowDataForSource) + 2, LEN(@RowDataForSource));
                
                  -- Extract the MeasuringUnitInInvoice (as nvarchar(70))
                  SET @MeasuringUnitInInvoice = LTRIM(RTRIM(SUBSTRING(@RowDataForSource, 1, CHARINDEX('//', @RowDataForSource) - 1)));
                  SET @RowDataForSource = SUBSTRING(@RowDataForSource, CHARINDEX('//', @RowDataForSource) + 2, LEN(@RowDataForSource));
                
                
                  SET @DiffrenceQuantityInString = TRY_CAST(LTRIM(RTRIM(@RowDataForSource)) AS DECIMAL(12, 2));
                
                



                       DECLARE  @SmallerUnit NVARCHAR(70); 
						 					set @SmallerUnit = (
                SELECT TOP 1   MeasuringUnit.MeasuringUnit
                   FROM MeasuringUnit 
                   INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
                   INNER JOIN Products ON Units.ProductID = Products.ProductID 
                   WHERE 
                       Products.ProductID = @VProductID 
					   order by RankSize desc
                		)
                
              EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @VProductID,
                @FromMeasuringUnitName = @MeasuringUnitInInvoice ,
                @ToMeasuringUnitName = @SmallerUnit,
	            @Quantity = @DiffrenceQuantityInString,
                @Amount = @DiffrenceQuantity OUTPUT


				  UPDATE [dbo].[PurchaseInvoice]
                SET 
				[RemainingQuantity] = RemainingQuantity - @DiffrenceQuantity
                WHERE [purchasesInvoiceID] = @purchasesInvoiceID;


							  --UPDATE [dbo].[PurchaseInvoice]
         --       SET [TotalPrice] = Amount * UnitPrice
         --       WHERE [purchasesInvoiceID] = @purchasesInvoiceID;


			--	  INSERT INTO MovementGoodsTransferBetweenWareHouse(MovementGoodsID	,PurchaseInvoiceID,	Quantity,	MeasuringUnitID) 
   --         VALUES (ISNULL((SELECT MAX(MovementGoodsID) + 1 FROM MovementGoodsTransferBetweenWareHouse), 1) ,@purchasesInvoiceID,@DiffrenceQuantityInString,
			--(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @MeasuringUnitInInvoice ))







			INSERT INTO [dbo].[PurchaseInvoice]
           ([purchasesInvoiceID]
           ,[OrderID]
           ,[ProductID]
           ,[Amount]
           ,[MeasuringUnitID]
           ,[UnitPrice]
           ,[TotalPrice]
           ,[ProductionDate]
           ,[EndDate]
           ,[RemainingQuantity]
		   ,[QuantityInSmallerUnit]
		   ,[UnitPriceInSmallerUnit])
SELECT 
           (Select Max(purchasesInvoiceID) + 1 From PurchaseInvoice )-- Keep the same or generate a new ID if it's an identity column
           ,[OrderID]
           ,@VNewProductID -- Replace this with the new ProductID value
           ,0
           ,[MeasuringUnitID]
           ,0
           ,0
           ,[ProductionDate]
           ,[EndDate]
           ,@DiffrenceQuantity
		   ,@DiffrenceQuantity
		   ,[UnitPriceInSmallerUnit]
FROM [dbo].[PurchaseInvoice]
WHERE purchasesInvoiceID = @purchasesInvoiceID;




			set @ItsFinished = 1;
			set @RowsCountOfSourceOfTheGoods = @RowsCountOfSourceOfTheGoods - 1 ;
            end

	      end
     end
	
        DECLARE @Amount DECIMAL(11, 3);

					set @SmallerUnit = (
                SELECT TOP 1   MeasuringUnit.MeasuringUnit
                   FROM MeasuringUnit 
                   INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
                   INNER JOIN Products ON Units.ProductID = Products.ProductID 
                   WHERE 
                       Products.ProductID = @VProductID 
					   order by RankSize desc
                		)

			 EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @VProductID,
                @FromMeasuringUnitName = @VMeasuringUnit,
                @ToMeasuringUnitName = @SmallerUnit,
	            @Quantity = @VQuantity,
                @Amount = @Amount OUTPUT


        UPDATE Products
        SET Amount = Products.Amount - @Amount
        WHERE ProductID = @VProductID;

		        UPDATE Products
        SET Amount = Products.Amount + @Amount
        WHERE ProductID = @VNewProductID;



	    -- Increment purchasesInvoiceID
    SET @VGoodsTransferInvoiceID = @VGoodsTransferInvoiceID + 1;

    -- Decrement the RowsCount
    SET @RowsCount = @RowsCount - 1;
END;

        -- Insert data into PurchaseInvoice table
        INSERT INTO [GoodsTransferBetweenWareHousesInvoice] (GoodsTransferInvoiceID,	GoodsTransferID,	ProductID,ToProductID,	Quantity,	MeasuringUnitID,	Note)
        SELECT
            GoodsTransferInvoiceID,
			GoodsTransferID,
            ProductID,
			ToProductID,
            Quantity,
            MeasuringUnitID,
			Note
        FROM @InvoiceTable;


		    
               SET @NewpurchasesInvoiceID = (SELECT MAX(GoodsTransferInvoiceID) FROM GoodsTransferBetweenWareHousesInvoice);

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
		 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewItem]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewItem]
    @Name nvarchar(100),
	   @SectionID tinyint,
	      @Note nvarchar(200),
	@NewItemID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
	BEGIN TRY
 INSERT INTO Items(ItemID, Name,SectionID,Note) 
VALUES 
((SELECT ISNULL((SELECT MAX(ItemID) + 1 FROM Items), 1))
,@Name,@SectionID,@Note)

        SET @NewItemID = (SELECT MAX(ItemID)  FROM Items);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewMeasuringUnit]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewMeasuringUnit]
    @MeasuringUnit nvarchar(70),
	@NewMeasuringUnitID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
	BEGIN TRY

 INSERT INTO MeasuringUnit(MeasuringUnitID, MeasuringUnit) 
VALUES 
((SELECT ISNULL((SELECT MAX(MeasuringUnitID) + 1 FROM MeasuringUnit), 1))
,@MeasuringUnit)

        SET @NewMeasuringUnitID = (SELECT MAX(MeasuringUnitID)  FROM MeasuringUnit);




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END


GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewMergeCustody]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewMergeCustody]
    @InvoiceString nvarchar(Max),
	@RowsCount tinyint,
	@MainCustodyID int,
	@UserID smallint,
	@NewID tinyint output

 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY



DECLARE @RowData NVARCHAR(200);
DECLARE @ID INT;



-- Calculate the number of rows based on the delimiter '@@'
SET @RowsCount = (LEN(@InvoiceString) - LEN(REPLACE(@InvoiceString, '@@', ''))) / 2;

WHILE @RowsCount > 0
BEGIN
    -- Ensure that '@@' exists in the string
    IF CHARINDEX('@@', @InvoiceString) > 0
    BEGIN
        -- Extract the first ID from the @InvoiceString
        SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);

        -- Update @InvoiceString to remove the processed ID
        SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));

        -- Convert @RowData to an INT and store it in @ID
        SET @ID = TRY_CAST(@RowData AS INT);


		update FinancialCustody
		set Amount = Amount + (select FinancialCustody.Amount from FinancialCustody Where FinancialCustody.CustodyID = @ID),
		RemainingAmount = RemainingAmount + (select FinancialCustody.RemainingAmount from FinancialCustody Where FinancialCustody.CustodyID = @ID),
		UserID = @UserID
		where FinancialCustody.CustodyID = @MainCustodyID


		update FinancialCustody
		set
		RemainingAmount =  0
		where FinancialCustody.CustodyID = @ID

        SET @RowsCount = @RowsCount - 1;
    END
    ELSE
    BEGIN

        BREAK;
    END
END



	set @NewID = 1;



    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
    
		 -- Log the error details into the ErrorLog table
    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
    VALUES 
    (
        ERROR_NUMBER(),      -- Returns the error number
        ERROR_SEVERITY(),    -- Returns the severity of the error
        ERROR_STATE(),       -- Returns the error state number
        ERROR_PROCEDURE(),   -- Returns the name of the stored procedure or trigger where the error occurred
        ERROR_LINE(),        -- Returns the line number where the error occurred
        ERROR_MESSAGE()      -- Returns the complete error message
    );
END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewOrder]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
       CREATE PROCEDURE [dbo].[SP_AddNewOrder]
     @AllInvoiceString NVARCHAR(MAX),
     @RowsCount smallint,
     @ProccesName nvarchar(200), 
     @SupplierName nvarchar(200),
     @TotalPrice decimal(11, 2),
     @Delivery bit,
	 @TransportationExpensesPrice decimal(11,2),
	 @CarID smallint,
     @ExpectedDeliveryDate datetime,
     @ActualReceiptDate datetime,
     @ReceivingStatus bit,
     @PaymentMethod nvarchar(100),
     @Note nvarchar(300),
     @WareHouse  nvarchar(150),
     @Discount tinyint,
	 @UserID smallint,

        	 -- Payments

	 -- Cash
	 @AmountCash decimal(12, 2),
	 @TreasuryID smallint,
	 --
	 -- Postpaid
	 @AmountPostpaid decimal(12, 2),
	 @Notepostpaid nvarchar(150),
	 @NextPaymentDateForPostPaid Datetime,
	 --
	 
	 -- Bank Transfer
	 @FromBankAccountID smallint,	
	 @ToBankAccountID smallint,
	 @AmountBankTransfer decimal(12, 2),
	 @NoteBankTransfer nvarchar(150),
	 --
	 
	 -- Checks
	 @CheckNumber  nvarchar(20),
	 @AmountCheck decimal(12, 2),
	 @FromBankAccountIDForCheck smallint,	
	 @CheckStatus bit,
	 @NoteCheck nvarchar(150),
	 @CheckCashingDate date,
	 --

     @NewOrderID INT OUTPUT
     WITH ENCRYPTION AS
    BEGIN
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
    
	---------------
	 
  if @PaymentMethod  is not null
  BEGIN

	Declare @VTotalPrice decimal(12,2); set	@VTotalPrice = 0;

	 if @AmountPostpaid is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountPostpaid;      end

	  if @AmountCash is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCash;      end
	
	 if  @AmountBankTransfer is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountBankTransfer;      end

	  if  @AmountCheck is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCheck;      end

	 if @VTotalPrice != @TotalPrice
	 begin
	 return -1;
	 end

  END
	---------------

		 DECLARE @SupplierID smallINT;
		 set @SupplierID = ( SELECT  Suppliers.SupplierID
    FROM            Suppliers INNER JOIN
                             Persons ON Suppliers.PersonID = Persons.PersonID Where Persons.Name = @SupplierName);

        INSERT INTO Orders(OrderID,ProcessName,SupplierID,TotalPrice,Delivery,DateOfOrder,ExpectedDeliveryDate,ActualReceiptDate,ReceivingStatus,PaymentMethodID,Note,WareHouseID,Discount,UserID) 
            VALUES ((SELECT ISNULL((SELECT MAX(OrderID) + 1 FROM Orders), 1))
			, @ProccesName,@SupplierID,@TotalPrice,@Delivery, GETDATE(), @ExpectedDeliveryDate,@ActualReceiptDate,@ReceivingStatus,(select PaymentMethodID From PaymentMethods Where MethodName = @PaymentMethod), @Note ,
							 (select WareHouse.WareHouseID From WareHouse Where WareHouse.Name = @WareHouse ), @Discount ,@UserID);
    
               SET @NewOrderID = (SELECT MAX(OrderID) FROM Orders);
    
    
    EXEC SP_AddNewPurchaseInvoice
    @InvoiceString = @AllInvoiceString, @OrderID = @NewOrderID , @RowsCount = @RowsCount,	@WareHouse  = @WareHouse , @ReceivingStatus = @ReceivingStatus
     
	
			    -- Supplier Account Statement
				if @ReceivingStatus is not null
				begin
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID,@NewOrderID,getdate(), @TotalPrice ,@UserID,
 (Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) + @TotalPrice,(Select SettingID from Settings where SettingID = 15),0)
                end
				else
				begin
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID,@NewOrderID,getdate(), @TotalPrice ,@UserID,
 (Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) + @TotalPrice,(Select SettingID from Settings where SettingID = 46),0)
                end

 
	--  Delivery
	if @CarID is not null And  @Delivery  = 1 
    BEGIN
	    DECLARE @NewTransportationExpensesID INT;

		DECLARE  @ItWasReceived BIT = 0;
		IF @ReceivingStatus is null
		begin
		set @ItWasReceived = 0;
		end
		else if @ReceivingStatus = 1
		begin
		set @ItWasReceived = 1;
		end

    EXEC SP_AddNewTransportationExpenses 
    @OrderID = @NewOrderID, 
    @VehicleID = @CarID, 
    @TransportationPrice = @TransportationExpensesPrice,
	@SupplierID = @SupplierID,
	@ItWasReceived = @ItWasReceived,
    @NewTransportationExpensesID = @NewTransportationExpensesID OUTPUT;
    END
	---------------------------


    
  if  @PaymentMethod  is not null
  BEGIN

   if @AmountPostpaid is not null
         BEGIN
		 
	 DECLARE @VNewPostpaidID INT;
     DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @AmountPostpaid, 
    @Status = 1,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidToSupplier
	@SupplierID  = @SupplierID ,
	@PostpaidID = @VNewPostpaidID,
	@OrderID = @NewOrderID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @NextPaymentDateForPostPaid,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;


 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt + @AmountPostpaid
    WHERE [SupplierID] = @SupplierID;



	          -- NEW 
	        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
             ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1), 
            @AmountPostpaid, 
            @SupplierID  , -- SupplierID
            NULL, -- ClientID
            NULl, -- EmployeeID
            NULL, -- ExpenseID
            2, 
            0, 
            @NextPaymentDateForPostPaid, 
            1, 
            @UserID, 
            @Note
        );





		 END

    
   if @AmountCash is not null
          BEGIN
		  
	 DECLARE @VNewCashingID INT;
     DECLARE @VCashingOrderID INT;

    EXEC SP_AddNewCashing 
    @Amount = @AmountCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 0,
    @NewCashingID = @VNewCashingID OUTPUT;


	 EXEC SP_AddNewCashingToSupplier 
    @OrderID = @NewOrderID, 
    @CashingID = @VNewCashingID, 
	@SupplierID = @SupplierID,
    @CashingOrderID = @VCashingOrderID OUTPUT;


	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance - @AmountCash
    WHERE [TreasuryID] = @TreasuryID;
  


  				    -- CustomerAccountStatement
 
				begin
			    INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID,	Status	 )
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@NewOrderID ,getdate() ,@AmountCash ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountCash),(Select SettingID from Settings where SettingID = 16),0)
                end



          END


   if @AmountBankTransfer is not null
     BEGIN
	  DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferToSupplierID INT;


	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountBankTransfer, 
    @FromAccountID = @FromBankAccountID, 
	@ToAccountID = @ToBankAccountID,
	@Status = 0,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	  EXEC SP_AddNewBankTransferToSupplier 
    @SupplierID = @SupplierID, 
    @BankTransferID = @VNewBankTransferID, 
	@OrderID = @NewOrderID,
	@Note = @NoteBankTransfer,
    @NewTransferID = @VTransferToSupplierID OUTPUT;


	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance - @AmountBankTransfer
    WHERE [AccountID] = @FromBankAccountID;


						    -- CustomerAccountStatement
				begin
			    INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID,	Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@NewOrderID ,getdate() ,@AmountBankTransfer ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountBankTransfer),(Select SettingID from Settings where SettingID = 18),0)
                end

     END


   if @AmountCheck is not null
     BEGIN
	  DECLARE @VNewCheckID INT;
      DECLARE @VNewCheckToSupplierID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 0, -- Supplier Or Clients داين
	@CheckStatus = @CheckStatus,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @VNewCheckID OUTPUT;

	--------------------
	  EXEC SP_AddNewBankCheckToSupplier 
    @CheckID = @VNewCheckID, 
    @SupplierID = @SupplierID, 
	@FromAccountID = @FromBankAccountIDForCheck,
	@OrderID = @NewOrderID,
	@Note = @NoteCheck,
    @NewCheckToSupplierID = @VNewCheckToSupplierID OUTPUT;

	---------------------
	if @CheckStatus = 1
	BEGIN

	EXEC SP_ExecutePaymentOfTheCheckToTheSupplier
	@CheckToSupplierID = @VNewCheckToSupplierID;

							    -- CustomerAccountStatement
				begin
			     INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@NewOrderID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountCheck),(Select SettingID from Settings where SettingID = 21),null , @VNewCheckID)
                end


    END
	else
	BEGIN
    UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt + @AmountCheck
    WHERE [SupplierID] = @SupplierID;

		 -- CustomerAccountStatement
				begin
			     INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@NewOrderID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 20),0 , @VNewCheckID)
                end




	End 
     END

  END
    
    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;

		 -- Log the error details into the ErrorLog table
    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
    VALUES 
    (
        ERROR_NUMBER(),      -- Returns the error number
        ERROR_SEVERITY(),    -- Returns the severity of the error
        ERROR_STATE(),       -- Returns the error state number
        ERROR_PROCEDURE(),   -- Returns the name of the stored procedure or trigger where the error occurred
        ERROR_LINE(),        -- Returns the line number where the error occurred
        ERROR_MESSAGE()      -- Returns the complete error message
    );
    END CATCH;
    End


GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPaymentReminders]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewPaymentReminders]
    @Amount DECIMAL(12, 2),
    @PaymentDeadlineType TINYINT,
    @PaymentDeadlineID INT,
    @PaymentDeadline DATE,
    @PaymentOrReceipt BIT,
    @UserID SMALLINT,
    @Note NVARCHAR(200),
    @NewReminderID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    BEGIN TRY
        -- Calculate the new ReminderID only once
        DECLARE @NextReminderID INT = ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1);

        -- Insert the new record based on PaymentDeadlineType
        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
            @NextReminderID, 
            @Amount, 
            CASE WHEN @PaymentDeadlineType = 2 THEN @PaymentDeadlineID ELSE NULL END, -- SupplierID
            CASE WHEN @PaymentDeadlineType = 1 THEN @PaymentDeadlineID ELSE NULL END, -- ClientID
            CASE WHEN @PaymentDeadlineType = 4 THEN @PaymentDeadlineID ELSE NULL END, -- EmployeeID
            CASE WHEN @PaymentDeadlineType = 3 THEN @PaymentDeadlineID ELSE NULL END, -- ExpenseID
            @PaymentDeadlineType, 
            @PaymentOrReceipt, 
            @PaymentDeadline, 
            1, 
            @UserID, 
            @Note
        );

        -- Set the output parameter
        SET @NewReminderID = @NextReminderID;

        COMMIT;
    END TRY
    BEGIN CATCH
        -- Rollback on error
        ROLLBACK;

        -- Log the error for debugging
        INSERT INTO ErrorLog (
            ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage
        )
        VALUES (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Optionally, rethrow the error if needed
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPerson]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_AddNewPerson]
    @Name NVARCHAR(200),
    @PhoneNumber NVARCHAR(20),
    @Address NVARCHAR(100),
    @NewPersonID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Persons WHERE Name = @Name)
    BEGIN
        DECLARE @ExistingPersonID INT;

        SELECT @ExistingPersonID = PersonID FROM Persons WHERE Name = @Name;

        EXEC SP_UpdatePerson 
            @PersonID = @ExistingPersonID,
            @Name = @Name,
            @PhoneNumber = @PhoneNumber,
            @Address = @Address;

        SET @NewPersonID = @ExistingPersonID;
    END
    ELSE
    BEGIN

        INSERT INTO Persons (PersonID, Name, PhoneNumber, DateAdded, Address) 
        VALUES ((SELECT ISNULL((SELECT MAX(PersonID) + 1 FROM Persons), 1))
		, @Name, @PhoneNumber, GETDATE(), @Address);

 
        SET @NewPersonID = (SELECT MAX(PersonID) FROM Persons)
    END
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPosition]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewPosition]
    @Name nvarchar(100),
	@SectionID Tinyint,
	@Salary money,
	@NumberOfWorkingDays tinyint,
    @NumberOfVacationsDays tinyint,
	@NumberOfWorkingHours tinyint,
	@NewPositionID Int OUTPUT

 WITH ENCRYPTION AS
BEGIN

BEGIN TRY
 INSERT INTO Positions(PositionID, Name,SectionsID,Salary,NumberOfWorkingDays,NumberOfVacationsDays,NumberOfWorkingHours) 
VALUES 
((SELECT ISNULL((SELECT MAX(PositionID) + 1 FROM Positions), 1))
,@Name,@SectionID,@Salary,@NumberOfWorkingDays,@NumberOfVacationsDays,@NumberOfWorkingHours)
        SET @NewPositionID = (SELECT MAX(SectionID)  FROM Sections);




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPostpaid]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewPostpaid]
    @Amount decimal(12, 2),
	@Status bit,
	@NewPostpaidID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
 INSERT INTO Postpaid(PostpaidID,	Amount,	PaymentDate,Status) 
VALUES 
((SELECT ISNULL((SELECT MAX(PostpaidID) + 1 FROM Postpaid), 1))
,@Amount,GetDate(),@Status)

        SET @NewPostpaidID = (SELECT MAX(PostpaidID)  FROM Postpaid);


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPostpaidFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewPostpaidFromClient]
    @ClientID int,
	@PostpaidID int,
	@SaleID int,
	@Note nvarchar(150),
	@NextPaymentDate Date,
	@NewPostPaidID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRY

	 INSERT INTO PostpaidFromClient (PostpaidFromClientID,ClientID,PostpaidID,SaleID,NextPaymentDate,Note) 
VALUES 
(ISNULL((SELECT MAX(PostpaidFromClientID) + 1 FROM PostpaidFromClient), 1), @ClientID,@PostpaidID,@SaleID,@NextPaymentDate,@Note);

        SET @NewPostPaidID = (SELECT MAX(PostpaidFromClientID)  FROM PostpaidFromClient);

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPostpaidToSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewPostpaidToSupplier]
    @SupplierID smallint,
	@PostpaidID int,
	@OrderID int,
	@Note nvarchar(150),
	@NextPaymentDate Datetime,
	@NewPostPaidID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
	 INSERT INTO PostpaidToSupplier (PostpaidToSupplierID,SupplierID,PostpaidID,OrderID,Note,NextPaymentDate) 
VALUES 
(ISNULL((SELECT MAX(PostpaidToSupplierID) + 1 FROM PostpaidToSupplier), 1), @SupplierID,@PostpaidID,@OrderID, @Note,@NextPaymentDate);

        SET @NewPostPaidID = (SELECT MAX(PostpaidToSupplierID)  FROM PostpaidToSupplier);


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END





GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPriceOfProducts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewPriceOfProducts]
    
	@ProductID int,
	@UnitID int,
	@Price money,
	@UserID smallint,
	@LowestPrice  money
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY

 INSERT INTO PriceOfProducts(PriceID, ProductID, UnitID,Price,IsActive,FromDate,EndDate,UserID,LowestPrice) 
VALUES                                                                                                                                                      
((SELECT ISNULL((SELECT MAX(PriceID) + 1 FROM PriceOfProducts), 1))
,@ProductID,@UnitID,@Price,1,GETDATE(),null,@UserID,@LowestPrice)

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewProduct]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewProduct]
    @Name NVARCHAR(150),
    @ItemName NVARCHAR(20),
    @WareHouse NVARCHAR(150),
	@Barcode nvarchar(25),
	@PurchasingPrice Money,
	@MeasuringUnit1 nvarchar(70),
	@MeasuringUnit2 nvarchar(70),
	@MeasuringUnit3 nvarchar(70),
	@MeasuringUnit4 nvarchar(70),
	@DefaultUnit nvarchar(70),
	@Size2 int,
	@Size3 int,
	@Size4 int,
	@MeasuringUnitPrice1 Money,
	@MeasuringUnitPrice2 Money,
	@MeasuringUnitPrice3 Money,
	@MeasuringUnitPrice4 Money,
	@MinimumSale1 Money,
	@MinimumSale2 Money,
	@MinimumSale3 Money,
	@MinimumSale4 Money,
	@MinimumAmount smallint,
	@Note nvarchar(200),
	@UserID smallint,
	@ExipryDate smallint,
	@ShelfLifeUnit tinyint,
    @NewProductID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   


DECLARE @TotalCountOfWareHouse SMALLINT;
DECLARE @Counter SMALLINT;
DECLARE @WareHouseID SMALLINT;

SET @Counter = 0;


  IF @WareHouse = 'جميع المخازن'
BEGIN
    SELECT @TotalCountOfWareHouse = COUNT(WareHouseID) FROM WareHouse;
    SELECT TOP 1 @WareHouseID = WareHouseID From WareHouse; -- Adjust as per your actual logic
END
ELSE
BEGIN
    SELECT @TotalCountOfWareHouse = 1;
    SELECT @WareHouseID = WareHouseID FROM WareHouse WHERE Name = @WareHouse;
END

while @Counter < @TotalCountOfWareHouse 
begin  
-- Product
 INSERT INTO Products(ProductID, Name, ItemID,Amount,Barcode,PurchasingPrice,MinimumAmount,Note,WareHouseID,IsActive,ExipryDate,ShelfLifeUnit) 
VALUES 

((SELECT ISNULL((SELECT MAX(ProductID) + 1 FROM Products), 1)),@Name,(Select ItemID From Items Where Name = @ItemName) ,0,@Barcode,@PurchasingPrice,@MinimumAmount,@Note,@WareHouseID , 1,@ExipryDate, @ShelfLifeUnit)
        SET @NewProductID = (SELECT MAX(ProductID)  FROM Products);

		-- Units
		Declare @vUnit1 int;	declare @vUnit2 int;	declare @vUnit3 int;	declare @vUnit4 int;
		                       -- 1
EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit1,@Item = @ItemName,@Size = 1, @RankSize = 1, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit1 OUTPUT ;
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit1,@Price = @MeasuringUnitPrice1, @UserID = @UserID , @LowestPrice = @MinimumSale1 ;

IF @MeasuringUnit2 is not NULL -- 2
begin

EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit2,@Item = @ItemName,@Size = @Size2, @RankSize = 2, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit2 OUTPUT ;
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit2,@Price = @MeasuringUnitPrice2, @UserID = @UserID, @LowestPrice = @MinimumSale2 ;
 
end;
 
IF @MeasuringUnit3 is not NULL -- 3
begin
 
EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit3,@Item = @ItemName,@Size = @Size3, @RankSize = 3, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit3 OUTPUT ;
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit3,@Price = @MeasuringUnitPrice3, @UserID = @UserID , @LowestPrice = @MinimumSale3 ;

end;

IF @MeasuringUnit4 is not NULL -- 4
begin

EXEC SP_AddNewUnits  @MeasuringUnit = @MeasuringUnit4,@Item = @ItemName,@Size = @Size4, @RankSize = 4, @DefaultUnit = @DefaultUnit,@ProductID = @NewProductID, @NewUnitID = @vUnit4 OUTPUT ; 
EXEC SP_AddNewPriceOfProducts @ProductID = @NewProductID,@UnitID = @vUnit4,@Price = @MeasuringUnitPrice4, @UserID = @UserID , @LowestPrice = @MinimumSale4;
end;

SET @Counter = @Counter + 1;
SET @WareHouseID  = (select top 1 WareHouseID from WareHouse Where WareHouseID > @WareHouseID);
end

COMMIT;
END TRY
BEGIN CATCH

    ROLLBACK; 
	
	INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;
End

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPurchaseInvoice]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewPurchaseInvoice]
    @InvoiceString NVARCHAR(MAX),
    @OrderID INT,
    @RowsCount SMALLINT,
	@WareHouse  nvarchar(150),
	@ReceivingStatus bit
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

        -- Temporary table structure
 DECLARE @InvoiceTable TABLE (
            purchasesInvoiceID INT,
            OrderID INT,
            ProductID INT,
            Quantity DECIMAL(11, 2),
            UnitPrice DECIMAL(10, 2),
            MeasuringUnitID SMALLINT,
            TotalPrice DECIMAL(11, 2),
            ProductionDate DATE,
            EndDate DATE,
			QuantityInSmallerUnit decimal(12, 3),
			UnitPriceInSmallerUnit decimal(10, 2)
        );


         DECLARE @RowData NVARCHAR(MAX);
        DECLARE @purchasesInvoiceID INT;
        DECLARE @Product NVARCHAR(70);
        DECLARE @Quantity DECIMAL(11, 2);
        DECLARE @UnitPrice DECIMAL(10, 2);
        DECLARE @MeasuringUnit NVARCHAR(70);
        DECLARE @TotalPrice DECIMAL(11, 2);
        DECLARE @MeasuringUnitID SMALLINT;
        DECLARE @ProductID INT;
        DECLARE @ProductionDate DATE;
        DECLARE @EndDate DATE;
		
        SET @purchasesInvoiceID = (SELECT ISNULL((SELECT MAX(purchasesInvoiceID)  FROM PurchaseInvoice), 1));


 WHILE @RowsCount > 0
        BEGIN
            -- Extract the first row from @InvoiceString
            SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);
            -- Update @InvoiceString to remove the processed row
            SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));

            -- Extract the Product
            SET @Product = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

            -- Extract the Measuring Unit
            SET @MeasuringUnit = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

            -- Extract the Quantity
            SET @Quantity = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(11, 2));
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

            -- Extract the Unit Price
            SET @UnitPrice = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(10, 2));
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

            -- Extract the Total Price
            SET @TotalPrice = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(11, 2));
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

            -- Extract the Production Date
            SET @ProductionDate = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DATE);
            SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

            -- Extract the End Date
            SET @EndDate = TRY_CAST(LTRIM(RTRIM(@RowData)) AS DATE);




    -- Increment purchasesInvoiceID
    SET @purchasesInvoiceID = @purchasesInvoiceID + 1;

    -- Get MeasuringUnitID based on the MeasuringUnit
    SELECT @MeasuringUnitID = MeasuringUnitID
    FROM MeasuringUnit
    WHERE MeasuringUnit = @MeasuringUnit;

    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @Product,
        @MeasuringUnitName = @MeasuringUnit,
        @WareHouse = @WareHouse,
        @ProductID = @ProductID OUTPUT;

    -- Update Products table if ReceivingStatus = 1
    IF @ReceivingStatus = 1
    BEGIN
  
			 DECLARE @NewPrice DECIMAL(11, 3);
        EXEC dbo.SP_GetLastPurchasePriceForProduct
            @ProductID = @ProductID,
            @MeasuringUnitName = @MeasuringUnit,
            @NewPrice = @UnitPrice,
            @Price = @NewPrice OUTPUT;



        UPDATE Products
        SET Amount = Products.Amount + 	dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(@ProductID,@MeasuringUnit,(SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = @ProductID						 order by RankSize desc        ) , @Quantity ) ,
		PurchasingPrice = @NewPrice
        WHERE ProductID = @ProductID;


 


    END
	

    -- Insert the processed row into the InvoiceTable
    INSERT INTO @InvoiceTable (purchasesInvoiceID, OrderID, ProductID, Quantity, UnitPrice, MeasuringUnitID, TotalPrice,ProductionDate,EndDate , QuantityInSmallerUnit , UnitPriceInSmallerUnit)
    VALUES (
        @purchasesInvoiceID,
        @OrderID,
        @ProductID,
        @Quantity,
        @UnitPrice,
        @MeasuringUnitID,
        @TotalPrice,
		@ProductionDate,
		@EndDate,
		dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(@ProductID,@MeasuringUnit,(SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = @ProductID						 order by RankSize desc        ) , @Quantity ) , 

		dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(@ProductID,(SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = @ProductID						 order by RankSize desc        ) , @MeasuringUnit, @UnitPrice )

    );

    -- Decrement the RowsCount
    SET @RowsCount = @RowsCount - 1;
ENd;


        -- Insert data into PurchaseInvoice table
        INSERT INTO [PurchaseInvoice] (purchasesInvoiceID, OrderID, ProductID, Amount, MeasuringUnitID, UnitPrice, TotalPrice,ProductionDate,EndDate,RemainingQuantity , QuantityInSmallerUnit , UnitPriceInSmallerUnit)
        SELECT
            purchasesInvoiceID,
            OrderID,
            ProductID,
            Quantity,
            MeasuringUnitID,
            UnitPrice,
            TotalPrice,
			ProductionDate,
			EndDate,
			QuantityInSmallerUnit,
			QuantityInSmallerUnit ,
			UnitPriceInSmallerUnit
        FROM @InvoiceTable;

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
		 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewReceivingBankTransfers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewReceivingBankTransfers]
    @ClientID int,
    @BankID tinyint,
	@Amount decimal(12,2),
	@ToBankAccountID smallint,
	@UserID smallint,
	@Note nvarchar(200),
	@SupplierID smallint,
    @NewTransferID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	    BEGIN TRANSACTION;
    
    BEGIN TRY
    

	  DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferFromClientID INT;


	  EXEC SP_AddNewBankTransfer 
    @Amount = @Amount, 
    @FromAccountID = NULL, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------
	
 INSERT INTO ReceivingBankTransfers( ReceivingBankTransferID,BankTransferID,	ClientID,	FromBankID,	UserID,	Note,SupplierID)
VALUES 
(ISNULL((SELECT MAX(ReceivingBankTransferID) + 1 FROM ReceivingBankTransfers), 1) ,@VNewBankTransferID ,@ClientID  , @BankID , @UserID,@Note,@SupplierID)

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @Amount
    WHERE [AccountID] = @ToBankAccountID;


	if  @ClientID is not null
	begin

	 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount - @Amount
    WHERE [ClientID] = @ClientID;


	    -- CustomerAccountStatement
				begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,NULL ,getdate() ,@Amount ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @Amount),(Select SettingID from Settings where SettingID = 19),1)
                end

	end
	if @SupplierID is not null
	begin

	UPDATE [dbo].[Suppliers]
    SET [TransportationExpenses] = Suppliers.TransportationExpenses - @Amount
    WHERE [SupplierID] = @SupplierID;

	end

           SET @NewTransferID = (SELECT MAX(ReceivingBankTransferID)  FROM ReceivingBankTransfers);


    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewReceivingCashingSpecified]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewReceivingCashingSpecified]
    @TreasuryID Smallint,
	@Note nvarchar(200),
	@Amount decimal(12,2),
	@UserID smallint,


	@ClientID int,  -- probability is null
	@SupplierID smallint, -- probability is null
    @NewCashingID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	    BEGIN TRANSACTION;
    
    BEGIN TRY
    
	          


    EXEC SP_AddNewCashing 
    @Amount = @Amount, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @NewCashingID OUTPUT;


	 EXEC SP_AddNewCashingFromClient 
    @SaleID = null, 
    @CashingID = @NewCashingID, 
	@ClientID = @ClientID,
	@UserID = @UserID,
	@SupplierID = @SupplierID,
    @CashingSaleID = @NewCashingID OUTPUT; -- 


	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @Amount
    WHERE [TreasuryID] = @TreasuryID;


	if @ClientID is not null
	begin

		 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount - @Amount
    WHERE [ClientID] = @ClientID;


					    -- CustomerAccountStatement
				begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,NULL ,getdate() ,@Amount ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @Amount),(Select SettingID from Settings where SettingID = 17),1)
                end




	end
	
	if @SupplierID is not null
	begin

	UPDATE [dbo].[Suppliers]
    SET [TransportationExpenses] = Suppliers.TransportationExpenses - @Amount
    WHERE [SupplierID] = @SupplierID;

	end

    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSale]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
     CREATE PROCEDURE [dbo].[SP_AddNewSale]
     @AllInvoiceString NVARCHAR(MAX),
	 @SourceOfTheGoodsString NVARCHAR(MAX),
     @RowsCount smallint,
	 @RowsCountOfSourceOfTheGoods smallint,
     @ProccesName nvarchar(200), 
     @ClientName nvarchar(200),
     @TotalPrice decimal(11, 2),
	 @Tax decimal(9, 2),

     @Delivery bit,
	 @TransportationExpensesPrice decimal(11,2),
	 @CarID smallint,

     @SaleType tinyint,

     @Note nvarchar(300),
     @WareHouse  nvarchar(150),
     @Discount decimal(9, 2),
	 @UserID smallint,

        	 -- Payments

	 -- Cash
	 @AmountCash decimal(12, 2),
	 @TreasuryID smallint,
	 --
	 -- Postpaid
	 @AmountPostpaid decimal(12, 2),
	 @Notepostpaid nvarchar(150),
	 @NextPaymentDateForPostPaid Datetime,
	 --
	 
	 -- Bank Transfer
	 @FromBankAccountID smallint,	
	 @ToBankAccountID smallint,
	 @AmountBankTransfer decimal(12, 2),
	 @NoteBankTransfer nvarchar(150),
	 --
	 
	 -- Checks
	 @CheckNumber  nvarchar(20),
	 @AmountCheck decimal(12, 2),
	 @FromBankAccountIDForCheck smallint,
	 @NoteCheck nvarchar(150),
	 @CheckCashingDate date,
	 --

     @NewSaleID INT OUTPUT
     WITH ENCRYPTION AS
    BEGIN
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
    
	---------------
	 --

	Declare @VTotalPrice decimal(12,2); set	@VTotalPrice = 0;
    
     if @SaleType  != 2
	 begin
	 if @AmountPostpaid is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountPostpaid;      end

	  if @AmountCash is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCash;      end
	
	 if  @AmountBankTransfer is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountBankTransfer;      end

	  if  @AmountCheck is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCheck;      end

	 if @VTotalPrice != @TotalPrice
	 begin
	 return -1;
	 end

	 end

	---------------

			 DECLARE @ClientID smallINT;
			 set @ClientID = null;
	if @ClientName is not null
	begin

		 set @ClientID = ( SELECT  Clients.ClientID
    FROM            Clients INNER JOIN
                             Persons ON Clients.PersonID = Persons.PersonID Where Persons.Name = @ClientName);
    end

        INSERT INTO Sales(SaleID , SaleType, ProcessName , ClientID , TotalPrice , Delivery , SaleDate ,WareHouseID,UserID,Discount,Note,Tax) 
            VALUES (ISNULL((SELECT MAX(SaleID) + 1 FROM Sales), 1)  ,@SaleType ,@ProccesName,@ClientID,@TotalPrice,@Delivery, GETDATE(),
			(select WareHouse.WareHouseID From WareHouse Where WareHouse.Name = @WareHouse ),@UserID,@Discount, @Note,@Tax);
    
               SET @NewSaleID = (SELECT MAX(SaleID) FROM Sales);

			    -- CustomerAccountStatement
				if @ClientID is not Null
				begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID,@NewSaleID,getdate(), @TotalPrice ,@UserID,
 (Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) + @TotalPrice,(Select SettingID from Settings where SettingID = 15),0)
                end
    
    
    EXEC SP_AddNewSalesInvoice
    @InvoiceString = @AllInvoiceString, @SourceOfTheGoodsString = @SourceOfTheGoodsString ,  @SaleID = @NewSaleID , @RowsCount = @RowsCount, @RowsCountOfSourceOfTheGoods = @RowsCountOfSourceOfTheGoods , @WareHouse  = @WareHouse
    

	--  Delivery
	if @CarID is not null And  @Delivery  = 1 
    BEGIN
	    DECLARE @NewTransportationExpensesID INT;

    EXEC SP_AddNewTransportationExpensesForSales 
    @SaleID = @NewSaleID, 
    @VehicleID = @CarID, 
    @TransportationPrice = @TransportationExpensesPrice,
    @NewTransportationExpensesID = @NewTransportationExpensesID OUTPUT;
    END
	---------------------------


            --  !=  Book sale (البيع الدفتري)  
  if @SaleType  != 2
  BEGIN

   if @AmountPostpaid is not null
         BEGIN
		 
	  DECLARE @VNewPostpaidID INT;
      DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @AmountPostpaid, 
    @Status = 0,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidFromClient
	@ClientID  = @ClientID ,
	@PostpaidID = @VNewPostpaidID,
	@SaleID = @NewSaleID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @NextPaymentDateForPostPaid,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;

 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @AmountPostpaid
    WHERE [ClientID] = @ClientID;




	        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
             ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1), 
            @AmountPostpaid, 
            NULL  , -- SupplierID
            @ClientID, -- ClientID
            NULl, -- EmployeeID
            NULL, -- ExpenseID
            1, 
            1, 
            @NextPaymentDateForPostPaid, 
            1, 
            @UserID, 
            @Note
        );



		END

    
   if   @AmountCash is not null
          BEGIN
		  
	 DECLARE @VNewCashingID INT;
     DECLARE @VCashingSaleID INT;

    EXEC SP_AddNewCashing 
    @Amount = @AmountCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @VNewCashingID OUTPUT;


	 EXEC SP_AddNewCashingFromClient 
    @SaleID = @NewSaleID, 
    @CashingID = @VNewCashingID, 
	@ClientID = @ClientID,
	@UserID = @UserID,
	@SupplierID = null,
    @CashingSaleID = @VCashingSaleID OUTPUT;


	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @AmountCash
    WHERE [TreasuryID] = @TreasuryID;


				    -- CustomerAccountStatement
				if @ClientID is not Null
				begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@NewSaleID ,getdate() ,@AmountCash ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @AmountCash),(Select SettingID from Settings where SettingID = 16),1)
                end
  

          END


   if  @AmountBankTransfer is not null
     BEGIN
	  DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferFromClientID INT;


	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountBankTransfer, 
    @FromAccountID = @FromBankAccountID, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	  EXEC SP_AddNewBankTransferFromClient 
    @ClientID = @ClientID,
    @BankTransferID = @VNewBankTransferID, 
	@SaleID = @NewSaleID,
	@Note = @NoteBankTransfer,
    @NewTransferID = @VTransferFromClientID OUTPUT;

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @AmountBankTransfer
    WHERE [AccountID] = @ToBankAccountID;

					    -- CustomerAccountStatement
			 if @ClientID is not Null
				begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@NewSaleID ,getdate() ,@AmountBankTransfer ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @AmountBankTransfer),(Select SettingID from Settings where SettingID = 18),1)
                end


     END


     if  @AmountCheck is not null
     BEGIN
	  DECLARE @VNewCheckID INT;
      DECLARE @VNewCheckFromClientID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 1, -- Supplier Or Clients داين
	@CheckStatus = null,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @VNewCheckID OUTPUT;

	--------------------

    EXEC SP_AddNewBankCheckFromClient 
    @CheckID = @VNewCheckID, 
    @ClientID = @ClientID, 
	@FromAccountID = @FromBankAccountIDForCheck,
	@SaleID = @NewSaleID,
	@Note = @NoteCheck,
    @NewCheckFromClientID = @VNewCheckFromClientID OUTPUT;


		 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @AmountCheck
    WHERE [ClientID] = @ClientID;


						    -- CustomerAccountStatement
	 	if @ClientID is not Null
				begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@NewSaleID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 20),null , @VNewCheckID)
                end


	---------------------
	End

  ENd
  else -- =  Book sale (البيع الدفتري) 
  BEGIN

  

    DECLARE @NewPostpaidIDForBookSale INT;
    DECLARE @VPostpaidClientIDForBookSale INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @TotalPrice, 
    @Status = 0,
    @NewPostpaidID = @NewPostpaidIDForBookSale OUTPUT;

	set @NextPaymentDateForPostPaid =  GETDATE();
	EXEC SP_AddNewPostpaidFromClient
	@ClientID  = @ClientID ,
	@PostpaidID = @NewPostpaidIDForBookSale,
	@SaleID = @NewSaleID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @NextPaymentDateForPostPaid,
	@NewPostPaidID = @VPostpaidClientIDForBookSale OUTPUT;

 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @TotalPrice
    WHERE [ClientID] = @ClientID;




	        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
             ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1), 
            @TotalPrice, 
            NULL  , -- SupplierID
            @ClientID, -- ClientID
            NULl, -- EmployeeID
            NULL, -- ExpenseID
            1, 
            1, 
            @NextPaymentDateForPostPaid, 
            1, 
            @UserID, 
            @Note
        );
		  
 INSERT INTO BookSale(BookSaleID,	SaleID,	Amount,	ReminingAmount,	purchaseDate,UserID)
VALUES 
(ISNULL((SELECT MAX(BookSaleID) + 1 FROM BookSale), 1) , @NewSaleID ,@TotalPrice,@TotalPrice,GETDATE(),@UserID)

 

  END
   
    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSalesInvoice]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewSalesInvoice]
    @InvoiceString NVARCHAR(MAX),
    @SourceOfTheGoodsString NVARCHAR(MAX),
    @SaleID INT,
    @RowsCount SMALLINT,
    @RowsCountOfSourceOfTheGoods smallint,
	@WareHouse  nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

        -- Temporary table structure
        DECLARE @InvoiceTable TABLE (
            SalesInvoiceID INT,
            SaleID INT,
            ProductID INT,
            Quantity DECIMAL(11, 2),
            UnitPrice DECIMAL(10, 2),
            MeasuringUnitID SMALLINT,
            TotalPrice DECIMAL(11, 2)
        );


        DECLARE @RowData NVARCHAR(MAX);
        DECLARE @VSalesInvoiceID INT;
        DECLARE @VProduct NVARCHAR(70);
        DECLARE @VQuantity DECIMAL(11, 2);
        DECLARE @VUnitPrice DECIMAL(10, 2);
        DECLARE @VMeasuringUnit NVARCHAR(70);
        DECLARE @VTotalPrice DECIMAL(11, 2);
        DECLARE @VMeasuringUnitID SMALLINT;
        DECLARE @VProductID INT;
        DECLARE @VProductionDate DATE;
        DECLARE @VEndDate DATE;

		Declare @IfSelectedOrDefault bit; -- 

        SET @VSalesInvoiceID = (SELECT ISNULL((SELECT MAX(SalesInvoiceID) + 1 FROM SalesInvoice), 1));

		Declare @ItsFinished bit;
		Set @ItsFinished = 0

WHILE @RowsCount > 0 
BEGIN
    -- Extract the first row from @InvoiceString
    SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);
    -- Update @InvoiceString to remove the processed row
    SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));

    -- Extract the Product
    SET @VProduct = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Measuring Unit
    SET @VMeasuringUnit = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Quantity
    SET @VQuantity = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(11, 2));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

      SET @VUnitPrice = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(10, 2));
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the IfSelectedOrDefault (1 or 0)
    SET @IfSelectedOrDefault = CASE 
        WHEN LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) = '0' THEN 0 
        ELSE 1 
    END;
    SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));

    -- Extract the Total Price
    SET @VTotalPrice = TRY_CAST(LTRIM(RTRIM(@RowData)) AS DECIMAL(11, 2));



    -- Get MeasuringUnitID based on the MeasuringUnit
    SELECT @VMeasuringUnitID = MeasuringUnitID
    FROM MeasuringUnit
    WHERE MeasuringUnit = @VMeasuringUnit;

    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @VProduct,
        @MeasuringUnitName = @VMeasuringUnit,
        @WareHouse = @WareHouse,
        @ProductID = @VProductID OUTPUT;

    -- Update Products table if ReceivingStatus = 1

    

    -- Insert the processed row into the InvoiceTable
    INSERT INTO @InvoiceTable (SalesInvoiceID, SaleID, ProductID, Quantity, UnitPrice, MeasuringUnitID, TotalPrice)
    VALUES (
        @VSalesInvoiceID,
        @SaleID,
        @VProductID,
        @VQuantity,
        @VUnitPrice,
        @VMeasuringUnitID,
        @VTotalPrice
    );

	-- Movements Of Goods Sold

	if @IfSelectedOrDefault = 0
	begin
	 EXEC dbo.SP_UpdateDoingFirstInFirstOutDefault
     @SaleID  = @SaleID,  
    @ProductID = @VProductID,
    @Quantity = @VQuantity,
	@WareHouse  = @WareHouse,
    @MeasuringUnit = @VMeasuringUnit

	end;
	else
	begin
	      if @ItsFinished = 0
		  begin

    
			      DECLARE @RowDataForSource NVARCHAR(MAX);
                  DECLARE @purchasesInvoiceID INT;
                  DECLARE @MeasuringUnitInInvoice NVARCHAR(70);
                  DECLARE @DiffrenceQuantityInString DECIMAL(12, 2);
				  DECLARE @DiffrenceQuantity DECIMAL(11, 2); 



                  SET @RowsCountOfSourceOfTheGoods = (SELECT LEN(@SourceOfTheGoodsString) - LEN(REPLACE(@SourceOfTheGoodsString, '@@', ''))) / 2;
                  
                  WHILE @RowsCountOfSourceOfTheGoods > 0 
                  BEGIN
                  -- Extract the first row from @SourceOfTheGoodsString
                  SET @RowDataForSource = LEFT(@SourceOfTheGoodsString, CHARINDEX('@@', @SourceOfTheGoodsString) - 1);
                  -- Update @SourceOfTheGoodsString to remove the processed row
                  SET @SourceOfTheGoodsString = SUBSTRING(@SourceOfTheGoodsString, CHARINDEX('@@', @SourceOfTheGoodsString) + 2, LEN(@SourceOfTheGoodsString));
                
                  -- Extract the purchasesInvoiceID (as int)
                  SET @purchasesInvoiceID = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowDataForSource, 1, CHARINDEX('//', @RowDataForSource) - 1))) AS INT);
                  SET @RowDataForSource = SUBSTRING(@RowDataForSource, CHARINDEX('//', @RowDataForSource) + 2, LEN(@RowDataForSource));
                
                  -- Extract the MeasuringUnitInInvoice (as nvarchar(70))
                  SET @MeasuringUnitInInvoice = LTRIM(RTRIM(SUBSTRING(@RowDataForSource, 1, CHARINDEX('//', @RowDataForSource) - 1)));
                  SET @RowDataForSource = SUBSTRING(@RowDataForSource, CHARINDEX('//', @RowDataForSource) + 2, LEN(@RowDataForSource));
                
                
                  SET @DiffrenceQuantityInString = TRY_CAST(LTRIM(RTRIM(@RowDataForSource)) AS DECIMAL(12, 2));
                
                

                       DECLARE  @SmallerUnit NVARCHAR(70); 
	                 SELECT   Top 1   @SmallerUnit = MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = (Select PurchaseInvoice.ProductID From PurchaseInvoice Where PurchaseInvoice.purchasesInvoiceID = @purchasesInvoiceID)
						 order by RankSize desc     

              EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @VProductID,
                @FromMeasuringUnitName = @MeasuringUnitInInvoice ,
                @ToMeasuringUnitName = @SmallerUnit,
	            @Quantity = @DiffrenceQuantityInString,
                @Amount = @DiffrenceQuantity OUTPUT


				  UPDATE [dbo].[PurchaseInvoice]
                SET [RemainingQuantity] = RemainingQuantity - @DiffrenceQuantity
                WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
				
				  INSERT INTO MovementsOfGoodsSold(MovementOfGoodsSoldID	,SaleID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID	,SaleDate) 
            VALUES (ISNULL((SELECT MAX(MovementOfGoodsSoldID) + 1 FROM MovementsOfGoodsSold), 1)  ,@SaleID ,@purchasesInvoiceID,@DiffrenceQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @SmallerUnit ), GETDATE())


			set @ItsFinished = 1;
			set @RowsCountOfSourceOfTheGoods = @RowsCountOfSourceOfTheGoods - 1 ;
            end

	
	      enD
     end
	
       DECLARE @Amount DECIMAL(11, 3);
	   DECLARE @ToMeasuringUnitName NVARCHAR(70);

SET @ToMeasuringUnitName = (
    SELECT TOP 1 MeasuringUnit.MeasuringUnit
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE Products.ProductID = @VProductID 	
    ORDER BY RankSize DESC
);

 
		   EXEC dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity
			 @ProductID = @VProductID,
			 @FromMeasuringUnitName = @VMeasuringUnit,
             @ToMeasuringUnitName  = @ToMeasuringUnitName,
	         @Quantity = @VQuantity,
             @Amount = @Amount OUTPUT;


        UPDATE Products
        SET Amount = Products.Amount - @Amount
        WHERE ProductID = @VProductID;

	    -- Increment purchasesInvoiceID
    SET @VSalesInvoiceID = @VSalesInvoiceID + 1;

    -- Decrement the RowsCount
    SET @RowsCount = @RowsCount - 1;
END;

           DECLARE @InvoiceNumber tinyint;     
		set @InvoiceNumber = (SELECT ISNULL(MAX(InvoiceNumber) + 1, 1) FROM SalesInvoice);

        -- Insert data into PurchaseInvoice table
        INSERT INTO [SalesInvoice] (SalesInvoiceID, SaleID, ProductID, Amount, MeasuringUnitID, UnitPrice, TotalPrice,InvoiceNumber)
        SELECT
            SalesInvoiceID,
            SaleID,
            ProductID,
            Quantity,
            MeasuringUnitID,
            UnitPrice,
            TotalPrice,
			@InvoiceNumber
        FROM @InvoiceTable;

UPDATE SalesInvoice
SET DateOflastModification = GETDATE()
WHERE SalesInvoiceID = (
    SELECT TOP 1 SalesInvoiceID
    FROM SalesInvoice
    WHERE SaleID = @SaleID
    ORDER BY SalesInvoiceID DESC
);

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
		 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
        THROW;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSection]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_AddNewSection]
    @Name nvarchar(50),
	@NewSectionID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY
 INSERT INTO Sections(SectionID, Name) 
VALUES 
((SELECT ISNULL((SELECT MAX(SectionID) + 1 FROM Sections), 1))
,@Name)

        SET @NewSectionID = (SELECT MAX(SectionID)  FROM Sections);




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewSupplier]
    @Name nvarchar(200),
    @PhoneNumber NVARCHAR(20),
	@Address NVARCHAR(100),
	@SupplierTypeID smallint,
	@Note nvarchar(300),
	@Payable decimal(12,2),
	@NewSupplierID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
    
   
 DECLARE @PersonID INT;
 EXEC SP_AddNewPerson 
    @Name = @Name, 
    @PhoneNumber = @PhoneNumber, 
    @Address = @Address,
 @NewPersonID = @PersonID OUTPUT;
 
 INSERT INTO Suppliers(SupplierID, PersonID, TotalDebt,SupplierTypeID,IsActive,Note) 
VALUES 
((SELECT ISNULL((SELECT MAX(SupplierID) + 1 FROM Suppliers), 1))
,@PersonID,@Payable,@SupplierTypeID,1,@Note)

        SET @NewSupplierID = (SELECT MAX(SupplierID)  FROM Suppliers);


		INSERT INTO SupplierAccountStatement(ID,SupplierID,OrderID,TransactionDate,Amount,UserID,Balance,SettingID)
 VALUES 
((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@NewSupplierID,null,getdate(),@Payable,null, @Payable,(Select SettingID from Settings where SettingID = 24))



    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSupplierType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewSupplierType]
    @Name nvarchar(100),
	@NewSupplierTypeID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY
 INSERT INTO SupplierType(SuppliersTypeID, Name)
VALUES
((SELECT ISNULL((SELECT MAX(SuppliersTypeID) + 1 FROM SupplierType), 1)),@Name)

        SET @NewSupplierTypeID = (SELECT MAX(SuppliersTypeID)  FROM SupplierType);




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewTransportationExpenses]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewTransportationExpenses]
    @OrderID int,
	@VehicleID smallint,
	@TransportationPrice  decimal(11,2),
	@SupplierID  smallint,
	@ItWasReceived bit,
	@NewTransportationExpensesID Int OUTPUT
  WITH ENCRYPTION AS
    BEGIN
    
    BEGIN TRANSACTION;
    
    BEGIN TRY



 INSERT INTO TransportationsExpenses(TransportationExpensesID, OrderID,CarID,Price,DeliveryDate,ItWasReceived) 
VALUES 
(ISNULL((SELECT MAX(TransportationExpensesID) + 1 FROM TransportationsExpenses), 1),@OrderID,@VehicleID,@TransportationPrice, GETDATE(),@ItWasReceived)

        SET @NewTransportationExpensesID = (SELECT MAX(TransportationExpensesID) FROM TransportationsExpenses);

		update Suppliers 
		set Suppliers.TransportationExpenses = TransportationExpenses + @TransportationPrice
		where SupplierID = @SupplierID



   COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewTransportationExpensesForSales]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddNewTransportationExpensesForSales]
    @SaleID int,
	@VehicleID smallint,
	@TransportationPrice  decimal(11,2),
	@NewTransportationExpensesID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
	BEGIN TRY
 INSERT INTO TransportationExpensesForSales(TransportationExpensesForSales, SaleID,CarID,Price,DeliveryDate) 
VALUES 
(ISNULL((SELECT MAX(TransportationExpensesForSales) + 1 FROM TransportationExpensesForSales), 1),@SaleID,@VehicleID,@TransportationPrice, GETDATE())

        SET @NewTransportationExpensesID = (SELECT MAX(TransportationExpensesForSales) FROM TransportationExpensesForSales);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewTreasury]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE PROCEDURE [dbo].[SP_AddNewTreasury]
    @Name nvarchar(150),
	@Balance decimal(18, 2),
	@NewTreasuryID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
	BEGIN TRY
 INSERT INTO Treasurys(TreasuryID, Name,Balance,IsActive) 
VALUES 
((SELECT ISNULL((SELECT MAX(TreasuryID) + 1 FROM Treasurys), 1))
,@Name,@Balance,1)

        SET @NewTreasuryID = (SELECT MAX(TreasuryID)  FROM Treasurys);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewUnits]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewUnits]
	@MeasuringUnit nvarchar(70),
	@Item nvarchar(100),
	@Size int,
	@RankSize tinyint,
	@DefaultUnit nvarchar(70),
	@ProductID int,
	@NewUnitID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   
 INSERT INTO Units(UnitID, MeasuringUnitID, ItemID,Size,RankSize,ProductID) 
VALUES                                                                                                                                                      
((SELECT ISNULL((SELECT MAX(UnitID) + 1 FROM Units), 1))
,(Select MeasuringUnitID From MeasuringUnit Where MeasuringUnit = @MeasuringUnit),(Select ItemID From Items Where Name = @Item),@Size,@RankSize,@ProductID)
        SET @NewUnitID = (SELECT MAX(UnitID)  FROM Units);

		if @MeasuringUnit = @DefaultUnit
		begin 
		 UPDATE [Units]
    SET [DefaultUnit] = 1
   where UnitID = @NewUnitID
  END
COMMIT;
END TRY
BEGIN CATCH

    ROLLBACK;
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

END CATCH;
End
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewUser]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewUser]
	@EmployeeID smallint,
	@UserName nvarchar(20),
	@Password nvarchar(40),
	@IsActive bit,
	@Permission bigint,
	@NewUserID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY
 INSERT INTO Users(UserID, EmployeeID ,UserName , Password ,IsActive,Permission) 
VALUES 
((SELECT ISNULL((SELECT MAX(UserID) + 1 FROM Users), 1)) , @EmployeeID , @UserName,@Password,@IsActive,@Permission)

        SET @NewUserID = (SELECT MAX(UserID)  FROM Users);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewVacationRecord]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 CREATE PROCEDURE [dbo].[SP_AddNewVacationRecord]

    @EmployeeID smallint,
	@StartDate Date,
	@EndDate Date,
	@VacationsRecordID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
   	BEGIN TRY

 INSERT INTO VacationsRecords(VacationsRecordID, EmployeeID, StartDate,EndDate,ActualReturnDate) 
VALUES 
((SELECT ISNULL((SELECT MAX(VacationsRecordID) + 1 FROM VacationsRecords), 1))
,@EmployeeID,@StartDate,@EndDate,NULL)

        SET @VacationsRecordID = (SELECT MAX(VacationsRecordID)  FROM VacationsRecords);



		Update Employees	
		set   [IsYouInVacation] = 1
		where  Employees.EmployeeID = @EmployeeID

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewWareHouse]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE PROCEDURE [dbo].[SP_AddNewWareHouse]
    @Name nvarchar(150),
	@EmployeeID smallint,
	@PhoneNumber nvarchar(20),
	@Address nvarchar(200),
	@NewWareHouseID Int OUTPUT
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
 INSERT INTO WareHouse(WareHouseID, Name,EmployeeID,PhoneNumber,Address) 
VALUES 
((SELECT ISNULL((SELECT MAX(WareHouseID) + 1 FROM WareHouse), 1))

,@Name,@EmployeeID,@PhoneNumber,@Address)

        SET @NewWareHouseID = (SELECT MAX(WareHouseID)  FROM WareHouse);



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddTrialDay]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_AddTrialDay]
    @RunDate DATE,
    @Signature NVARCHAR(256),
    @CreatedAt DATE
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

           INSERT INTO TrialChain (RunDate, Signature, CreatedAt)
    VALUES (@RunDate, @Signature, @CreatedAt);
	 
    END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_BackupDatabase]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_BackupDatabase] 
    @BackupPath NVARCHAR(MAX)
 WITH ENCRYPTION AS
BEGIN

	BEGIN TRY

 
            BACKUP DATABASE [BDMM]
            TO DISK = @BackupPath
            WITH DIFFERENTIAL;
 


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_CancelOrderByID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_CancelOrderByID]
    @OrderID INT,
	@ReturnTheGoods bit,
	@UserID smallint
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

     --   IF EXISTS (SELECT top 1 OrderID   FROM Orders WHERE OrderID = @OrderID AND ReceivingStatus != 0)
     --   BEGIN
           
             DECLARE @SupplierID smallINT; Declare @TotalPrice decimal(12,3);
		 (SELECT    TOP 1  @SupplierID =  Suppliers.SupplierID , @TotalPrice = Orders.TotalPrice
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID Where Orders.OrderID = @OrderID);
  
     if @ReturnTheGoods = 1
	 begin
	 EXEC  SP_ReturnTheGoodsToTheirPlaceForOrder @OrderID = @OrderID;
	 end
       
	 delete PurchaseInvoice Where PurchaseInvoice.OrderID = @OrderID;

	 if @ReturnTheGoods != 1
	 begin

	 	update Suppliers 
		set Suppliers.TransportationExpenses = TransportationExpenses - (SELECT        Price
        FROM            TransportationsExpenses where OrderID = @OrderID and ItWasReceived = 0 )
		where SupplierID = @SupplierID


	delete TransportationsExpenses  Where TransportationsExpenses.OrderID = @OrderID;
	 end


	 	--CustomerAccountStatement
		 begin
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() , @TotalPrice ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 44),0)
                 
			 end



			DECLARE @VOldCashingID INT;
			DECLARE @VOldTreasuryID tinyint;
			DECLARE @VOldAmountCash decimal(12,2);
			DECLARE @VOldSupplierIDForCash smallINT; --


            SELECT    @VOldCashingID =    Cashing.CashingID,@VOldAmountCash = Cashing.Amount,@VOldTreasuryID = Cashing.TreasuryID, @VOldSupplierIDForCash = CashingToSuppliers.SupplierID
FROM            Cashing INNER JOIN
                         CashingToSuppliers ON Cashing.CashingID = CashingToSuppliers.CashingID
						 Where CashingToSuppliers.OrderID = @OrderID;

			IF @VOldCashingID is not null
		begin
		     
				 delete CashingToSuppliers Where CashingToSuppliers.CashingID = @VOldCashingID;
				 delete Cashing Where CashingID = @VOldCashingID;
				 UPDATE [dbo].[Treasurys]
                 SET [Balance] = Treasurys.Balance + @VOldAmountCash ,IsActive = 1
                 WHERE [TreasuryID] = @VOldTreasuryID;

                 -- CustomerAccountStatement
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCash ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 32),0)
		end
   ---
   --- PostPaid

           DECLARE @VOldPostpaidID INT;
           DECLARE @VOldAmounPostpaid decimal(12,2);
		   Declare @VOldNoteForPospaid nvarchar(150);





            SELECT      @VOldPostpaidID =  PostPaid.PostpaidID,@VOldAmounPostpaid = PostPaid.Amount , @VOldNoteForPospaid = PostpaidToSupplier.Note
            FROM            PostPaid INNER JOIN
                         PostpaidToSupplier ON PostPaid.PostpaidID = PostpaidToSupplier.PostpaidID
						 Where PostpaidToSupplier.OrderID = @OrderID

	
			IF @VOldPostpaidID is not null
			begin

	        delete PostpaidToSupplier Where PostpaidToSupplier.OrderID = @OrderID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


	    	 UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @VOldAmounPostpaid
            WHERE [SupplierID]   = @SupplierID;


			 		     -- CustomerAccountStatement
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() ,@VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC)  - @VOldAmounPostpaid),(Select SettingID from Settings where SettingID = 43),1)
	     	
		   end

		 -- Bank Transfer


		    DECLARE @VOldBankTransferID INT;
			DECLARE @VFromBankAccountID smallint;
			DECLARE @VToBankAccountID smallint;
			DECLARE @VOldAmountBankTransfer decimal(12,2);
			Declare @VOldNoteForBankTransfer nvarchar(150);



SELECT    @VOldBankTransferID =    BankTransfer.BankTransferID, @VFromBankAccountID = BankTransfer.FromBankAccountID, @VToBankAccountID = BankTransfer.ToBankAccountID, @VOldAmountBankTransfer = BankTransfer.Amount,@VOldNoteForBankTransfer = BankTransferToSupplier.Note
FROM            BankTransfer INNER JOIN
                         BankTransferToSupplier ON BankTransfer.BankTransferID = BankTransferToSupplier.BankTransferID
						 Where BankTransferToSupplier.OrderID = @OrderID;


			IF @VOldBankTransferID is not null
			begin
			 
	        delete BankTransferToSupplier Where BankTransferToSupplier.OrderID = @OrderID;
			 
		    delete BankTransfer Where BankTransferID = @VOldBankTransferID;
			  

	  	   UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance + @VOldAmountBankTransfer,
		   IsActive = 1
           WHERE [AccountID]  = @VFromBankAccountID;
		   


-- CustomerAccountStatement
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() ,@VOldAmountBankTransfer ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 39),0)

	
	      end


			 -------------------

			  -- Cheaks
			  

	   	    DECLARE @VOldCheckID INT;
		    DECLARE @VOldCheckToSupplierID INT;
		    DECLARE @VFromBankAccountIDCheck smallint;
			declare @VOldStatusOfCheck bit;
			DECLARE @VOldAmountCheaks decimal(12,2);
			Declare @VCheckNumber nvarchar(20);

			


			 SELECT    Top 1 @VOldCheckID =   Checks.CheckID,@VFromBankAccountIDCheck = ChecksToSuppliers.BankAccountID, @VCheckNumber = Checks.CheckNumber,@VOldAmountCheaks= Checks.Amount, @VOldStatusOfCheck = Checks.CheckStatus , @VOldCheckToSupplierID = ChecksToSuppliers.CheckToSupplierID 
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID 
						  Where ChecksToSuppliers.OrderID = @OrderID and  (Checks.CheckStatus IS NULL OR Checks.CheckStatus != 0 )
						  				  order by ChecksToSuppliers.CheckToSupplierID desc
		
		    
		IF @VOldCheckID is not null 
	begin

	    IF @VOldStatusOfCheck IS NULL
	    begin
		 
			 
			 				UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;

			   -- CustomerAccountStatement
                 --  Cancled Check
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC)  - @VOldAmountCheaks),(Select SettingID from Settings where SettingID = 29),1,@VOldCheckID)

		END
	
	    IF @VOldStatusOfCheck = 1
		begin

		   -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC)  - @VOldAmountCheaks),(Select SettingID from Settings where SettingID = 45),1,@VOldCheckID)

		END
			    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @VOldAmountCheaks
            WHERE [SupplierID]   = @SupplierID;
	 END
	          UPDATE Orders Set
		[ReceivingStatus] = 0
     Where Orders.OrderID = @OrderID;


	-- END

    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
     INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_CancelSaleByID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_CancelSaleByID]
    @SaleID INT,
	@UserID smallint

 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

  

  Declare @VTotalPrice decimal(12,2);  



	  DECLARE @OldClientID INT = null;
	begin
		   ( SELECT  @OldClientID = Sales.ClientID  ,@VTotalPrice = Sales.TotalPrice  From Sales Where Sales.SaleID = @SaleID);
    end

	
			 DECLARE @ClientID INT = null;


		 set @ClientID = (SELECT        ClientID
FROM            Sales Where SaleID = @SaleID);
    

        UPDATE Sales Set 
		ReceivingStatus = 0,
		CancleDate = GETDATE(),
		[UserIDCancled] = @UserID
		Where Sales.SaleID = @SaleID


		EXEC SP_ReturnTheGoodsToTheirPlace
		@SaleID = @SaleID

		delete SalesInvoice Where SalesInvoice.SaleID = @SaleID;


		--CustomerAccountStatement
		 begin
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() , @VTotalPrice ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 44),0)
                 
			 end




	---------------------------------------------
	begin
-- Deleted Old Payments

	--- Cash



			DECLARE @VOldCashingID INT;
			DECLARE @VOldTreasuryID tinyint;
			DECLARE @VOldAmountCash decimal(12,2);
			Declare @IsChangeCash bit;

			SET @IsChangeCash = 1;

            SELECT    @VOldCashingID = Cashing.CashingID,@VOldAmountCash = Cashing.Amount,@VOldTreasuryID = Cashing.TreasuryID, @OldClientID = CashingFromClient.ClientID
FROM            Cashing INNER JOIN
                         CashingFromClient ON Cashing.CashingID = CashingFromClient.CashingID
						 Where CashingFromClient.SaleID = @SaleID;

			IF @VOldCashingID is not null
		begin
		   
			-- if Delete or + -
			
				 delete CashingFromClient Where CashingFromClient.CashingID = @VOldCashingID;
				 delete Cashing Where CashingID = @VOldCashingID;
				 UPDATE [dbo].[Treasurys]
                 SET [Balance] = Treasurys.Balance - @VOldAmountCash ,IsActive = 1
                 WHERE [TreasuryID] = @VOldTreasuryID;
            

			-- CustomerAccountStatement
			 begin    
INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@VOldAmountCash ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 32),0)
			 end



		end
   ---
   --- PostPaid

            DECLARE @VOldPostpaidID INT;
            DECLARE @VOldAmounPostpaid decimal(12,2);
        	Declare @IsChangePostPaid bit;
			Declare @VOldNoteForPospaid nvarchar(150);
	     	Declare @VOldNextPaymentDate datetime;

			SET @IsChangePostPaid = 1;

            SELECT      @VOldPostpaidID =  PostPaid.PostpaidID,@VOldAmounPostpaid = PostPaid.Amount , @VOldNoteForPospaid = PostpaidFromClient.Note , @VOldNextPaymentDate = PostpaidFromClient.NextPaymentDate , @OldClientID = PostpaidFromClient.ClientID
            FROM            PostPaid INNER JOIN
                         PostpaidFromClient ON PostPaid.PostpaidID = PostpaidFromClient.PostpaidID
						 Where PostpaidFromClient.SaleID = @SaleID

	
			IF @VOldPostpaidID is not null
			begin



		   	   -- deleted or + -
		
	        delete PostpaidFromClient Where PostpaidFromClient.SaleID = @SaleID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


	    	 UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmounPostpaid
            WHERE [ClientID]   = @OldClientID;


			 		     -- CustomerAccountStatement
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC)  - @VOldAmounPostpaid),(Select SettingID from Settings where SettingID = 43),1)
                 

			end
    ---

		 -- Bank Transfer


		    DECLARE @VOldBankTransferID INT;
			DECLARE @VFromBankAccountID smallint;
			DECLARE @VToBankAccountID smallint;
			DECLARE @VOldAmountBankTransfer decimal(12,2);
			Declare @VOldNoteForBankTransfer nvarchar(150);
			Declare @IsChangeBankTransfer bit;
			SET @IsChangeBankTransfer = 1;


SELECT    @VOldBankTransferID =    BankTransfer.BankTransferID, @VFromBankAccountID = BankTransfer.FromBankAccountID, @VToBankAccountID = BankTransfer.ToBankAccountID, @VOldAmountBankTransfer = BankTransfer.Amount,@OldClientID = BankTransferFromClient.ClientID, @VOldNoteForBankTransfer = BankTransferFromClient.Note
FROM            BankTransfer INNER JOIN
                         BankTransferFromClient ON BankTransfer.BankTransferID = BankTransferFromClient.BankTransferID
						 Where BankTransferFromClient.SaleID = @SaleID;


			IF @VOldBankTransferID is not null
			begin


			-- Deleted or + - 



	        delete BankTransferFromClient Where BankTransferFromClient.SaleID = @SaleID;

			
		    delete BankTransfer Where BankTransferID = @VOldBankTransferID;

			


	  	   UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance - @VOldAmountBankTransfer,
		   IsActive = 1
           WHERE [AccountID]  = @VToBankAccountID;

-- CustomerAccountStatement
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@VOldAmountBankTransfer ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 39),0)



		   end

			 

			 -------------------

			  -- Cheaks
			  

	   	    DECLARE @VOldCheckID INT;
		    DECLARE @CheckStatus bit = null;
			DECLARE @VOldAmountCheaks decimal(12,2);
			 

			Declare @IsChange bit = 1;
			 
			

			 SELECT    @VOldCheckID =   Checks.CheckID,    @VOldAmountCheaks= Checks.Amount , @CheckStatus = Checks.CheckStatus	
FROM            Checks INNER JOIN 
                         ChecksFromClients ON Checks.CheckID = ChecksFromClients.CheckID 
						  Where ChecksFromClients.SaleID = @SaleID and  (Checks.CheckStatus IS NULL OR Checks.CheckStatus != 0 )
						  				  order by ChecksFromClients.CheckFromClientID desc
		
		    
		IF @VOldCheckID is not null 
		begin


	        -- Delete Check

	
	  if @CheckStatus is null 
	  begin
	    UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
            WHERE [ClientID]   = @OldClientID;


		 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID



			    -- CustomerAccountStatement
                 --  Cancled Check
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)  - @VOldAmountCheaks),(Select SettingID from Settings where SettingID = 29),1,@VOldCheckID)

		end
		else
		begin
	    UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
            WHERE [ClientID]   = @OldClientID;
 
			    -- CustomerAccountStatement
 
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)  - @VOldAmountCheaks),(Select SettingID from Settings where SettingID = 45),1,@VOldCheckID)

		end
		 




	 END

end

    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
     INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_CancleVacationByID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_CancleVacationByID]
    @VacationRecordID INT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

 delete from VacationsRecords
 where VacationsRecords.VacationsRecordID = @VacationRecordID




 update Employees
 set IsYouInVacation = 0
 where EmployeeID = (SELECT        EmployeeID
FROM            VacationsRecords where VacationsRecordID = @VacationRecordID)

    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
     INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteBank]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteBank]
    @BankID smallint
 WITH ENCRYPTION AS
BEGIN

BEGIN TRY
    IF EXISTS(SELECT  1  FROM Banks WHERE BankID = @BankID)
       BEGIN
        DELETE FROM Banks WHERE BankID =  @BankID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteBankAccount]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteBankAccount]
    @AccountID smallint
 WITH ENCRYPTION AS
BEGIN

BEGIN TRY
    IF EXISTS(SELECT AccountID FROM BanksAccounts WHERE AccountID = @AccountID)
       BEGIN
        DELETE FROM BanksAccounts WHERE AccountID =  @AccountID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteBankBranchesByID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteBankBranchesByID]
    @BankBranchesID smallint
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY

    IF EXISTS(SELECT  1  FROM BankBranches WHERE BankBranchesID = @BankBranchesID)
       BEGIN
        DELETE FROM BankBranches WHERE BankBranchesID =  @BankBranchesID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END



GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteCar]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteCar]
    @CarID smallint
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY

    IF EXISTS(SELECT CarID FROM Cars WHERE CarID = @CarID)
       BEGIN
        DELETE FROM Cars WHERE CarID =  @CarID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteClient]
    @ClientID int
 WITH ENCRYPTION AS
BEGIN

BEGIN TRY
    IF EXISTS(SELECT ClientID FROM Clients WHERE ClientID = @ClientID)
       BEGIN
        DELETE FROM Clients WHERE ClientID =  @ClientID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteClientType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteClientType]
    @ClientTypeID int
 WITH ENCRYPTION AS
BEGIN

BEGIN TRY
    IF EXISTS(SELECT  1  FROM ClientTypes WHERE ClientTypeID = @ClientTypeID)
       BEGIN
        DELETE FROM ClientTypes WHERE ClientTypeID =  @ClientTypeID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteEmployee]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteEmployee]
    @EmployeeID int
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY
    IF EXISTS(SELECT EmployeeID FROM Employees WHERE EmployeeID = @EmployeeID)
       BEGIN
        DELETE FROM Employees WHERE EmployeeID = @EmployeeID;

		  IF EXISTS(Select 1 UserID From Users WHERE EmployeeID = @EmployeeID)
		  BEGIN
			      DELETE FROM Users WHERE EmployeeID = @EmployeeID;
		  END  

        RETURN 1; -- Person deleted successfully
    END
    ELSE
    BEGIN
        RETURN 0; -- Person does not exist
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteItem]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteItem]
    @ItemID int
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY
    IF EXISTS(SELECT  1  FROM Items WHERE ItemID = @ItemID)
       BEGIN
        DELETE FROM Items WHERE ItemID =  @ItemID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteMeasuringUnit]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteMeasuringUnit]
    @MeasuringUnit nvarchar(70)
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY
    IF EXISTS(SELECT  1  FROM MeasuringUnit WHERE MeasuringUnit = @MeasuringUnit)
       BEGIN
        DELETE FROM MeasuringUnit WHERE MeasuringUnit =  @MeasuringUnit;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeletePaymentReminder]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


create PROCEDURE [dbo].[SP_DeletePaymentReminder]
    @PaymentReminderID int
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
    IF EXISTS(SELECT PaymentReminders.ReminderID FROM PaymentReminders WHERE PaymentReminders.ReminderID = @PaymentReminderID)
       BEGIN
        DELETE FROM PaymentReminders WHERE ReminderID =  @PaymentReminderID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeletePosition]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeletePosition]
    @PositionID int
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY
    IF EXISTS(SELECT  1  FROM Positions WHERE PositionID = @PositionID)
       BEGIN
        DELETE FROM Positions WHERE PositionID =  @PositionID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteProductID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteProductID]
    @ProductID int
 WITH ENCRYPTION AS
BEGIN 
BEGIN TRY
    IF EXISTS(SELECT ProductID FROM Products WHERE ProductID = @ProductID)
       BEGIN
        DELETE FROM Products WHERE ProductID =  @ProductID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSection]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteSection]
    @SectionID int
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
    IF EXISTS(SELECT  1  FROM Sections WHERE SectionID = @SectionID)
       BEGIN
        DELETE FROM Sections WHERE SectionID =  @SectionID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 CREATE PROCEDURE [dbo].[SP_DeleteSupplier]
    @SupplierID int
 WITH ENCRYPTION AS
BEGIN 
BEGIN TRY
    IF EXISTS(SELECT  1  FROM Suppliers WHERE SupplierID = @SupplierID)
       BEGIN
        DELETE FROM Suppliers WHERE SupplierID =  @SupplierID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSupplierType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteSupplierType]
    @SupplierTypeID int
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY
    IF EXISTS(SELECT  1  FROM SupplierType WHERE SuppliersTypeID = @SupplierTypeID)
       BEGIN
        DELETE FROM SupplierType WHERE SuppliersTypeID =  @SupplierTypeID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    
END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteTreasury]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_DeleteTreasury]
    @TreasuryID tinyint
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
    IF EXISTS(SELECT TreasuryID FROM Treasurys WHERE TreasuryID = @TreasuryID)
       BEGIN
        DELETE FROM Treasurys WHERE TreasuryID =  @TreasuryID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteWareHouse]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteWareHouse]
    @WareHouseID int
 WITH ENCRYPTION AS
BEGIN
BEGIN TRY
    IF EXISTS(SELECT  1  FROM WareHouse WHERE WareHouseID = @WareHouseID)
       BEGIN
        DELETE FROM WareHouse WHERE WareHouseID =  @WareHouseID;
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ExecutePaymentOfTheCheckFromTheClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ExecutePaymentOfTheCheckFromTheClient]
    @CheckFromClientID int
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY




declare @CheckID int; declare @BankAccountID smallint;  declare @VClientID int; declare @VAmount decimal(12,2);
SELECT @CheckID = CheckID , @VClientID = ChecksFromClients.ClientID, @BankAccountID = BankAccountID FROM ChecksFromClients 
WHERE ChecksFromClients.CheckFromClientID = @CheckFromClientID;
-----------------------------------------------
 UPDATE [dbo].[Checks]
    SET [DateOfCashingTheCheck] = GetDate(),
	[CheckStatus] = 1
    WHERE [CheckID] = @CheckID;
  
----------------------------------------------

SELECT @VAmount = Amount  FROM Checks Where CheckID=  @CheckID 


 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @VAmount
    WHERE [AccountID] = @BankAccountID;





    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_ExecutePaymentOfTheCheckToTheSupplier]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ExecutePaymentOfTheCheckToTheSupplier]
    @CheckToSupplierID int
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY


declare @CheckID int; declare @BankAccountID smallint;  declare @VSupplierID smallint;declare @VAmount decimal(12,2);
SELECT @CheckID = CheckID , @VSupplierID = ChecksToSuppliers.SupplierID, @BankAccountID = BankAccountID FROM ChecksToSuppliers 
WHERE CheckToSupplierID = @CheckToSupplierID;
-----------------------------------------------
 UPDATE [dbo].[Checks]
    SET [DateOfCashingTheCheck] = GetDate(),
	[CheckStatus] = 1
    WHERE [CheckID] = @CheckID;
  
----------------------------------------------

SELECT @VAmount = Amount  FROM Checks Where CheckID=  @CheckID 


 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance - @VAmount
    WHERE [AccountID] = @BankAccountID;





    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_ExecuteRecordingEmployeeAttendance]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ExecuteRecordingEmployeeAttendance]
 @InvoiceString NVARCHAR(MAX),
 @RowsCount SMALLINT,
 @UserID SMALLINT,
 @EmployeeID SMALLINT output
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY


  DECLARE @RowData NVARCHAR(20);
 -- DECLARE @EmployeeID SMALLINT;
  DECLARE @MainAttendanceID int;
  DECLARE @EntryDate time;
  DECLARE @ExitDate time;

  		set @MainAttendanceID = (select Max(MainAttendanceID) From MainAttendanceAndDeparture)




    WHILE @RowsCount > 0
    BEGIN

        SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString + '@@') - 1);


        SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString + '@@') + 2, LEN(@InvoiceString));

        SET @EmployeeID = TRY_CAST(LTRIM(RTRIM(@RowData)) AS SMALLINT);

		  IF @EmployeeID IS NOT NULL
        BEGIN

		SELECT      @EntryDate =  WorkStartTime, @ExitDate = WorkEndTime
        FROM            Employees Where EmployeeID = @EmployeeID

		
INSERT INTO [dbo].[AttendanceAndDepartureDaily]
           ([AttendanceAndDepartureDailyID]
           ,[MainAttendanceID]
           ,[EmployeeID]
           ,[AttendanceDate]
           ,[TimeIn]
           ,[TimeOut]
           ,[UserIDForEntry]
           ,[EntryDate]
           ,[ExitDate]
           ,[UserIDForExit])
        VALUES ((SELECT ISNULL((SELECT MAX(AttendanceAndDepartureDailyID) + 1 FROM AttendanceAndDepartureDaily), 1)),
		@MainAttendanceID,@EmployeeID, GetDate(),GetDate(),null,@UserID,@EntryDate,@ExitDate,null);
		END

        -- Decrement the RowsCount
        SET @RowsCount = @RowsCount - 1;
    END


    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_ExecuteRegisteringEmployeesDeparture]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ExecuteRegisteringEmployeesDeparture]
 @InvoiceString NVARCHAR(MAX),
 @RowsCount SMALLINT,
 @UserID SMALLINT,
 @EmployeeID SMALLINT output
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY



  DECLARE @RowData NVARCHAR(20);



    WHILE @RowsCount > 0
    BEGIN

        SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString + '@@') - 1);


        SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString + '@@') + 2, LEN(@InvoiceString));

        SET @EmployeeID = TRY_CAST(LTRIM(RTRIM(@RowData)) AS SMALLINT);

		  IF @EmployeeID IS NOT NULL
        BEGIN

		
UPDATE [dbo].[AttendanceAndDepartureDaily]
   SET [TimeOut] = GETDATE()
      ,[UserIDForExit] = @UserID
     -- WHERE CAST(AttendanceDate AS DATE) = CAST(GETDATE() AS DATE) AND EmployeeID = @EmployeeID
	 WHERE [TimeOut] IS NULL  AND EmployeeID = @EmployeeID
        -- Decrement the RowsCount
        SET @RowsCount = @RowsCount - 1;
    END
	
	END

    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindBankAccountByAccountID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindBankAccountByAccountID]
    @AccountID smallint ,
    @BankName nvarchar(150) OUTPUT,
	@PersonName NVARCHAR(200) OUTPUT,
    @AccountNumber NVARCHAR(34) OUTPUT,
    @IBAN NVARCHAR(34) OUTPUT,
	@Balance money OUTPUT,
	@IsAccountPersonal bit OUTPUT

 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY
    Select  @BankName = (SELECT        Banks.Name
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID Where BanksAccounts.AccountID = @AccountID ) ,@PersonName = (SELECT        Persons.Name
FROM            BanksAccounts INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID Where BanksAccounts.AccountID = @AccountID ) , @AccountNumber = [AccountNumber] , @IBAN = [IBAN] ,
						 @Balance = [Balance], @IsAccountPersonal = [IsPersonalAccount] From BanksAccounts
      Where [AccountID] = @AccountID
   



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByCarID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByCarID]

	@CarID smallint , 
    @EmployeeID SMALLINT OUTPUT,
    @Brand NVARCHAR(100) OUTPUT,
	@ReleaseDate NVARCHAR(4) OUTPUT,
    @Note NVARCHAR(200) OUTPUT
 WITH ENCRYPTION AS
BEGIN 	

BEGIN TRY
        SELECT @EmployeeID = [EmployeeID] , @Brand = [Brand],@ReleaseDate = [ReleaseDate],@Note = [Note]
        FROM Cars
        WHERE CarID = @CarID;

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByClientID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByClientID]
    @ClientID INT,
    @PersonID INT OUTPUT,
    @Limit MONEY OUTPUT,
    @DeservedAmount MONEY OUTPUT,
    @ClientTypeID smallint OUTPUT,
    @Note NVARCHAR(200) OUTPUT,
    @IsActive BIT OUTPUT,
	@ClientClassification nvarchar(100) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        DECLARE @FoundPersonID INT;
        DECLARE @FoundLimit MONEY;
        DECLARE @FoundDeservedAmount MONEY;
        DECLARE @FoundClientTypeID smallint;
        DECLARE @FoundNote NVARCHAR(200);
        DECLARE @FoundIsActive BIT;
		DECLARE	@FoundClientClassification nvarchar(100);
        -- Your query to fetch data from the Clients table based on @ClientID
        SELECT @FoundPersonID = PersonID,
               @FoundLimit = [Limit],
               @FoundDeservedAmount = DeservedAmount,
               @FoundClientTypeID = ClientTypeID,
               @FoundNote = Note,
               @FoundIsActive = IsActive
        FROM Clients
        WHERE ClientID = @ClientID;


 SELECT     @FoundClientClassification =   ClientClassification.Type
FROM            ClientClassification INNER JOIN
                         Clients ON ClientClassification.ClientsClassificationID = Clients.ClientClassificationID Where Clients.ClientID = @ClientID

        -- Assign the fetched values to output parameters
        SET @PersonID = @FoundPersonID;
        SET @Limit = @FoundLimit;
        SET @DeservedAmount = @FoundDeservedAmount;
        SET @ClientTypeID = @FoundClientTypeID;
        SET @Note = @FoundNote;
        SET @IsActive = @FoundIsActive;
		SET @ClientClassification = @FoundClientClassification;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByClientTypeID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByClientTypeID]
    @ClientTypeID smallint,
    @Name NVARCHAR(100) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        DECLARE @FoundName NVARCHAR(100);

        SELECT @FoundName = [Name]
        FROM ClientTypes
        WHERE ClientTypeID = @ClientTypeID;

        SET @Name = @FoundName;


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByEmployeeID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByEmployeeID]
    @EmployeeID SMALLINT,
    @PersonID INT OUTPUT,
    @PositionID smallint OUTPUT,
    @IsActive BIT OUTPUT,
    @WorkStartTime time(0) OUTPUT, 
	@WorkEndTime time(0) OUTPUT,
	@NumberOfWorkingHours decimal(4,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN 

BEGIN TRY
    SELECT @PersonID = [PersonID],
           @PositionID = [PositionID],
           @IsActive = [IsActive],
		   @WorkStartTime = [WorkStartTime],
		   @WorkEndTime = [WorkEndTime],
		   @NumberOfWorkingHours = [NumberOfWorkingHours]
    FROM [dbo].[Employees]
    WHERE [EmployeeID] = @EmployeeID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByErrorLogID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByErrorLogID]
    @ErrorLogID INT,
    @ErrorDate DATETIME OUTPUT,
    @ErrorSeverity INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        SELECT 
            @ErrorDate = ErrorDate,
            @ErrorSeverity = ErrorSeverity
        FROM ErrorLog 
        WHERE ErrorLogID = @ErrorLogID;
    END TRY
    BEGIN CATCH
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByExpenseID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByExpenseID]

	@ExpenseID smallint, 
    @ExpenseName NVARCHAR(100) OUTPUT,
	@Section NVARCHAR(50) OUTPUT
 WITH ENCRYPTION AS
BEGIN 

		BEGIN TRY
SELECT     @ExpenseName =   Expenses.Name, @Section = Sections.Name 
FROM            Sections RIGHT OUTER JOIN
                         Expenses ON Sections.SectionID = Expenses.SectionID
WHERE        (Expenses.ExpenseID = @ExpenseID)

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByItemID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByItemID]
    @ItemID smallint,
    @Name NVARCHAR(100) OUTPUT,
	@SectionID tinyint OUTPUT,
	@Note NVARCHAR(200) OUTPUT

 WITH ENCRYPTION AS
BEGIN 		
BEGIN TRY
    SELECT 
        @Name = [Name],
        @SectionID = [SectionID],
		@Note= [Note]

    FROM [dbo].[Items]
    WHERE [ItemID] = @ItemID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByItemName]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByItemName]
    @Name NVARCHAR(100),
    @ItemID smallint OUTPUT,
	@SectionID tinyint OUTPUT,
	@Note NVARCHAR(200) OUTPUT
 WITH ENCRYPTION AS
BEGIN 	
BEGIN TRY
    SELECT 
        @ItemID = [ItemID],
        @SectionID = [SectionID],
		@Note= [Note]

    FROM [dbo].[Items]
    WHERE [Name] = @Name;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByOrderID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByOrderID]
    @OrderID Int,
    @ExpectedDeliveryDate datetime OUTPUT,
    @ActualReceiptDate datetime OUTPUT,
    @DateOfOrder datetime OUTPUT,
    @ProccesName nvarchar(200) OUTPUT, 
    @SupplierName nvarchar(200) OUTPUT,
    @Note nvarchar(300) OUTPUT,
    @WareHouse nvarchar(150) OUTPUT,
    @ReceivingStatus bit OUTPUT,
    @Delivery bit OUTPUT,
    @CarID smallint OUTPUT,
    @TransportationExpensesPrice decimal(11,2) OUTPUT,
    @PaymentMethod nvarchar(100) OUTPUT,
    -- Cash
    @AmountCash decimal(12, 2) OUTPUT,
    @TreasuryID smallint OUTPUT,
    -- Postpaid
    @AmountPostpaid decimal(12, 2) OUTPUT,
    @Notepostpaid nvarchar(150) OUTPUT,
    @NextPaymentDateForPostPaid Datetime OUTPUT,
    -- Bank Transfer
    @FromBankAccountID smallint OUTPUT,	
    @ToBankAccountID smallint OUTPUT,
    @AmountBankTransfer decimal(12, 2) OUTPUT,
    @NoteBankTransfer nvarchar(150) OUTPUT,
    -- Checks
    @CheckNumber nvarchar(20) OUTPUT,
    @AmountCheck decimal(12, 2) OUTPUT,
    @FromBankAccountIDForCheck smallint OUTPUT,	
    @CheckStatus bit OUTPUT,	
	@CheckCashingDate date OUTPUT,
    @NoteCheck nvarchar(150) OUTPUT,
	@ItWasReceived bit OUTPUT,
    @TotalPriceAll decimal(12, 2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	
		BEGIN TRY
    SELECT Top 1
        @ExpectedDeliveryDate = Orders.ExpectedDeliveryDate,
        @ActualReceiptDate = Orders.ActualReceiptDate,
        @DateOfOrder = Orders.DateOfOrder,
        @ProccesName = Orders.ProcessName,
        @SupplierName = Persons.Name,
		@TotalPriceAll = Orders.TotalPrice,
        @Note = Orders.Note,
        @WareHouse = WareHouse.Name,
        @ReceivingStatus = Orders.ReceivingStatus,
        @Delivery = Orders.Delivery,
        @CarID = TransportationsExpenses.CarID,
        @TransportationExpensesPrice = TransportationsExpenses.Price,
						@ItWasReceived = TransportationsExpenses.ItWasReceived,
        @PaymentMethod = PaymentMethods.MethodName,
        @AmountCash = Cashing.Amount,
        @TreasuryID = Treasurys.TreasuryID,
        @AmountPostpaid = PostPaid.Amount,
        @Notepostpaid = PostpaidToSupplier.Note,
		@NextPaymentDateForPostPaid = PostpaidToSupplier.NextPaymentDate,
        @FromBankAccountID = BankTransfer.FromBankAccountID,
        @ToBankAccountID = BankTransfer.ToBankAccountID,
        @AmountBankTransfer = BankTransfer.Amount,
        @NoteBankTransfer = BankTransferToSupplier.Note,
		        @CheckStatus = Checks.CheckStatus,

		 @CheckNumber = CASE 
                     WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN Checks.CheckNumber 
                     ELSE NULL 
                   END,
    @FromBankAccountIDForCheck = CASE 
                                   WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN ChecksToSuppliers.BankAccountID 
                                   ELSE NULL 
                                 END,
    @AmountCheck = CASE 
                     WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN Checks.Amount 
                     ELSE NULL 
                   END,
    @NoteCheck = CASE 
                   WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN ChecksToSuppliers.Note 
                   ELSE NULL 
                 END,
    @CheckCashingDate = CASE 
                          WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN Checks.CheckCashingDate 
                          ELSE NULL 
                        END






    FROM 
        Orders
    LEFT JOIN Suppliers ON Orders.SupplierID = Suppliers.SupplierID
    LEFT JOIN Persons ON Suppliers.PersonID = Persons.PersonID
    LEFT JOIN WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID
    LEFT JOIN TransportationsExpenses ON Orders.OrderID = TransportationsExpenses.OrderID
    LEFT JOIN PaymentMethods ON Orders.PaymentMethodID = PaymentMethods.PaymentMethodID
    LEFT JOIN CashingToSuppliers ON Orders.OrderID = CashingToSuppliers.OrderID AND Suppliers.SupplierID = CashingToSuppliers.SupplierID
    LEFT JOIN Cashing ON CashingToSuppliers.CashingID = Cashing.CashingID
    LEFT JOIN Treasurys ON Cashing.TreasuryID = Treasurys.TreasuryID
    LEFT JOIN PostpaidToSupplier ON Orders.OrderID = PostpaidToSupplier.OrderID AND Suppliers.SupplierID = PostpaidToSupplier.SupplierID
    LEFT JOIN PostPaid ON PostpaidToSupplier.PostpaidID = PostPaid.PostpaidID
    LEFT JOIN BankTransferToSupplier ON Orders.OrderID = BankTransferToSupplier.OrderID AND Suppliers.SupplierID = BankTransferToSupplier.SupplierID
    LEFT JOIN BankTransfer ON BankTransferToSupplier.BankTransferID = BankTransfer.BankTransferID
    LEFT JOIN ChecksToSuppliers ON Orders.OrderID = ChecksToSuppliers.OrderID AND Suppliers.SupplierID = ChecksToSuppliers.SupplierID
    LEFT JOIN Checks ON ChecksToSuppliers.CheckID = Checks.CheckID
    WHERE
        Orders.OrderID = @OrderID
		ORDER BY
    CASE 
        WHEN Checks.CheckStatus = 1 THEN 1  -- Highest priority (CheckStatus = 1)
        WHEN Checks.CheckStatus IS NULL THEN 1  -- Second priority (NULL CheckStatus)
        ELSE 0  -- Lowest priority (CheckStatus != 1)
    END desc


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END


GO
/****** Object:  StoredProcedure [dbo].[SP_FindByPersonID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByPersonID]
    @PersonID INT,
    @Name NVARCHAR(200) OUTPUT,
    @PhoneNumber NVARCHAR(20) OUTPUT,
	@DateAdded Date OUTPUT,
    @Address NVARCHAR(200) OUTPUT

 WITH ENCRYPTION AS
BEGIN 
BEGIN TRY
    SELECT 
        @Name = [Name],
        @PhoneNumber = [PhoneNumber],
		@DateAdded = [DateAdded],
        @Address = [Address]

    FROM [dbo].[Persons]
    WHERE [PersonID] = @PersonID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByPositionID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByPositionID]
    @PositionID Smallint,
    @Name nvarchar(100) OUTPUT,
    @SectionsID TINYINT OUTPUT,
    @Salary decimal(7,0) OUTPUT,
	@NumberOfWorkingDays TINYINT OUTPUT,
	@NumberOfVacationsDays TINYINT OUTPUT,
	@NumberOfWorkingHours TINYINT OUTPUT
 WITH ENCRYPTION AS
BEGIN 	

BEGIN TRY

    SELECT @PositionID = [PositionID],
           @Name = [Name],
           @SectionsID = [SectionsID],
		     @Salary = [Salary],
			   @NumberOfWorkingDays = [NumberOfWorkingDays],
			     @NumberOfVacationsDays = [NumberOfVacationsDays],
				 @NumberOfWorkingHours = [NumberOfWorkingHours]
    FROM [dbo].[Positions]
    WHERE [PositionID] = @PositionID;


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByProductID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByProductID]
    @ProductID int,
    @Name NVARCHAR(150) OUTPUT,
    @ItemName NVARCHAR(20) OUTPUT,
    @WareHouse NVARCHAR(150) OUTPUT,
	@Barcode nvarchar(25) OUTPUT,
	@PurchasingPrice Money OUTPUT,
	@MeasuringUnit1 nvarchar(70) OUTPUT,
	@MeasuringUnit2 nvarchar(70) OUTPUT,
	@MeasuringUnit3 nvarchar(70) OUTPUT,
	@MeasuringUnit4 nvarchar(70) OUTPUT,
	@DefaultUnit nvarchar(70) OUTPUT,
	@Size2 int OUTPUT,
	@Size3 int OUTPUT,
	@Size4 int OUTPUT,
	@MeasuringUnitPrice1 Money OUTPUT,
	@MeasuringUnitPrice2 Money OUTPUT,
	@MeasuringUnitPrice3 Money OUTPUT,
	@MeasuringUnitPrice4 Money OUTPUT,
	@MinimumSale1 Money OUTPUT,
	@MinimumSale2 Money OUTPUT,
	@MinimumSale3 Money OUTPUT,
	@MinimumSale4 Money OUTPUT,
	@MinimumAmount int OUTPUT,
	@Note nvarchar(200) OUTPUT,
	@UserID smallint OUTPUT,
	@ExipryDate smallint OUTPUT,
	@ShelfLifeUnit tinyint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
			BEGIN TRY
    SELECT  
        @Name = Products.Name,
        @ItemName = Items.Name,
        @WareHouse = WareHouse.Name,
        @Barcode = Products.Barcode,
        @PurchasingPrice = Products.PurchasingPrice,
		@ExipryDate = Products.ExipryDate,
		@ShelfLifeUnit = Products.ShelfLifeUnit,
        @MeasuringUnit1 = (
                         SELECT        TOP 1 MeasuringUnit.MeasuringUnit
                         FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE Units.RankSize = 1 AND Products.ProductID = @ProductID ),
    
	   @MeasuringUnit2 = (
                         SELECT        TOP 1 MeasuringUnit.MeasuringUnit
                         FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE Units.RankSize = 2 AND Products.ProductID = @ProductID ),

        @MeasuringUnit3 = (
                         SELECT        TOP 1 MeasuringUnit.MeasuringUnit
                         FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE Units.RankSize = 3 AND Products.ProductID = @ProductID ),

        @MeasuringUnit4 = (
                         SELECT        TOP 1 MeasuringUnit.MeasuringUnit
                         FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE Units.RankSize = 4 AND Products.ProductID = @ProductID ),


        @DefaultUnit = ( SELECT        TOP 1 MeasuringUnit.MeasuringUnit
                         FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE Units.DefaultUnit = 1 AND Products.ProductID = @ProductID),
        @Size2 = (SELECT   Top 1     Units.Size
                          FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID 
						 WHERE Units.RankSize = 2 AND Products.ProductID = @ProductID ),

        @Size3 = (SELECT   Top 1     Units.Size
                          FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID 
						 WHERE Units.RankSize = 3 AND Products.ProductID = @ProductID),

        @Size4 = (SELECT   Top 1     Units.Size
                          FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID 
						 WHERE Units.RankSize = 4 AND Products.ProductID = @ProductID),

        @MeasuringUnitPrice1 = (
                         SELECT  Top 1  PriceOfProducts.Price
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And Units.RankSize = 1 and  Products.ProductID = @ProductID),

        @MeasuringUnitPrice2 = (
                         SELECT  Top 1  PriceOfProducts.Price
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And Units.RankSize = 2 AND Products.ProductID = @ProductID),

        @MeasuringUnitPrice3 = (
                         SELECT  Top 1  PriceOfProducts.Price
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And Units.RankSize = 3 AND Products.ProductID = @ProductID),

        @MeasuringUnitPrice4 = (
                         SELECT  Top 1  PriceOfProducts.Price
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And Units.RankSize = 4 AND Products.ProductID = @ProductID),


        @MinimumSale1 = (
                         SELECT  Top 1  PriceOfProducts.LowestPrice
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And  Units.RankSize = 1 AND Products.ProductID = @ProductID),

        @MinimumSale2 = (
                         SELECT  Top 1  PriceOfProducts.LowestPrice
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And  Units.RankSize = 2 AND Products.ProductID = @ProductID),


        @MinimumSale3 = (
                         SELECT  Top 1  PriceOfProducts.LowestPrice
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And Units.RankSize = 3 AND Products.ProductID = @ProductID),


        @MinimumSale4 = (
                         SELECT  Top 1  PriceOfProducts.LowestPrice
                         FROM            PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 	 WHERE  PriceOfProducts.IsActive = 1 And Units.RankSize = 4 AND Products.ProductID = @ProductID),

        @MinimumAmount = Products.MinimumAmount,
		@UserID = (SELECT TOP 1 PriceOfProducts.UserID FROM PriceOfProducts 
                            INNER JOIN Units ON PriceOfProducts.UnitID = Units.UnitID
                            WHERE Products.ProductID = @ProductID),
        @Note = Products.Note
        
    FROM Products
    INNER JOIN Items ON Products.ItemID = Items.ItemID
    INNER JOIN WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
    WHERE Products.ProductID = @ProductID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindBySaleID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
   CREATE PROCEDURE [dbo].[SP_FindBySaleID]
	 @SaleID Int,
	 @SaleType smallint OUTPUT,
     @ProcessName nvarchar(200) OUTPUT, 
     @ClientName nvarchar(200) OUTPUT,
     @TotalPrice decimal(11, 2) OUTPUT,
	 @Tax decimal(9, 2) OUTPUT,
	 @SaleDate  DateTime OUTPUT, 
     @Note nvarchar(300) OUTPUT,
     @Delivery bit OUTPUT,
	 @TransportationExpensesPrice decimal(11,2) OUTPUT,
	 @CarID smallint OUTPUT,

     @Discount decimal(9, 2) OUTPUT,
     @WareHouse  nvarchar(150) OUTPUT,
     
        	 -- Payments

	 -- Cash
	 @AmountCash decimal(12, 2) OUTPUT,
	 @TreasuryID smallint OUTPUT,
	 --
	 -- Postpaid
	 @AmountPostpaid decimal(12, 2) OUTPUT,
	 @Notepostpaid nvarchar(150) OUTPUT,
	 @NextPaymentDateForPostPaid Datetime OUTPUT,
	 --
	 
	 -- Bank Transfer
	 @FromBankAccountID smallint OUTPUT,	
	 @ToBankAccountID smallint OUTPUT,
	 @AmountBankTransfer decimal(12, 2) OUTPUT,
	 @NoteBankTransfer nvarchar(150) OUTPUT,
	 --
	 
	 -- Checks
	 @CheckNumber  nvarchar(20) OUTPUT,
	 @FromBankAccountIDForCheck smallint OUTPUT,
	 @AmountCheck decimal(12, 2) OUTPUT,
	 @NoteCheck nvarchar(150) OUTPUT,
	 @CheckCashingDate date OUTPUT,
	 @CheckStatus bit OUTPUT
	 --

     WITH ENCRYPTION AS
    BEGIN
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
    
	
SELECT  Top 1   @SaleType = Sales.SaleType, @ProcessName = Sales.ProcessName,@TotalPrice = Sales.TotalPrice,@Tax = Sales.Tax, @SaleDate = Sales.SaleDate,@Note = Sales.Note,@Delivery = Sales.Delivery,@Discount= Sales.Discount, @ClientName = Persons.Name,@TransportationExpensesPrice = TransportationExpensesForSales.Price, 
                     @CarID =   TransportationExpensesForSales.CarID,@WareHouse = WareHouse.Name , @AmountCash = Cashing.Amount, @TreasuryID = Cashing.TreasuryID,@AmountPostpaid = PostPaid.Amount, @Notepostpaid = PostpaidFromClient.Note , @NextPaymentDateForPostPaid = PostpaidFromClient.NextPaymentDate, 
                        @FromBankAccountID = BankTransfer.FromBankAccountID, @ToBankAccountID = BankTransfer.ToBankAccountID, @AmountBankTransfer = BankTransfer.Amount ,@NoteBankTransfer =  BankTransferFromClient.Note ,
						@CheckStatus  = Checks.CheckStatus,
					 @CheckNumber = CASE 
                     WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN Checks.CheckNumber 
                     ELSE NULL 
                   END,
    @FromBankAccountIDForCheck = CASE 
                                   WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN ChecksFromClients.BankAccountID 
                                   ELSE NULL 
                                 END,
    @AmountCheck = CASE 
                     WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN Checks.Amount 
                     ELSE NULL 
                   END,
    @NoteCheck = CASE 
                   WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN ChecksFromClients.Note 
                   ELSE NULL 
                 END,
    @CheckCashingDate = CASE 
                          WHEN Checks.CheckStatus = 1 OR Checks.CheckStatus IS NULL THEN Checks.CheckCashingDate 
                          ELSE NULL 
                        END
         

FROM            ChecksFromClients INNER JOIN
                         Checks ON ChecksFromClients.CheckID = Checks.CheckID RIGHT OUTER JOIN
                         WareHouse INNER JOIN
                         Sales ON WareHouse.WareHouseID = Sales.WareHouseID ON ChecksFromClients.SaleID = Sales.SaleID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Clients ON Persons.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID LEFT OUTER JOIN
                         BankTransferFromClient INNER JOIN
                         BankTransfer ON BankTransferFromClient.BankTransferID = BankTransfer.BankTransferID ON Sales.SaleID = BankTransferFromClient.SaleID LEFT OUTER JOIN
                         PostpaidFromClient INNER JOIN
                         PostPaid ON PostpaidFromClient.PostpaidID = PostPaid.PostpaidID ON Sales.SaleID = PostpaidFromClient.SaleID LEFT OUTER JOIN
                         Cashing INNER JOIN
                         CashingFromClient ON Cashing.CashingID = CashingFromClient.CashingID ON Sales.SaleID = CashingFromClient.SaleID LEFT OUTER JOIN
                         TransportationExpensesForSales ON Sales.SaleID = TransportationExpensesForSales.SaleID
						 Where Sales.SaleID = @SaleID
		ORDER BY 
    CASE 
        WHEN Checks.CheckStatus = 1 THEN 1  
        WHEN Checks.CheckStatus IS NULL THEN 1 
        ELSE 0  
    END desc




    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End

GO
/****** Object:  StoredProcedure [dbo].[SP_FindBySectionID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindBySectionID]
    @SectionID TINYINT,
    @Name NVARCHAR(50) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
			BEGIN TRY
    SELECT @Name = Name
    FROM Sections -- Replace YourTableName with the actual table name where SectionID is stored
    WHERE SectionID = @SectionID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindBySupplierID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_FindBySupplierID]
    @SupplierID smallint,
    @PersonID INT OUTPUT,
    @TotalDebt MONEY OUTPUT,
    @SupplierTypeID smallint OUTPUT,
    @Note NVARCHAR(300) OUTPUT,
    @IsActive BIT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        DECLARE @FoundPersonID INT,
                @FoundTotalDebt MONEY,
                @FoundSupplierTypeID smallint,
                @FoundNote NVARCHAR(300),
                @FoundIsActive BIT;

        SELECT @FoundPersonID = PersonID,
               @FoundTotalDebt = TotalDebt,
               @FoundSupplierTypeID = SupplierTypeID,
               @FoundNote = Note,
               @FoundIsActive = IsActive
        FROM Suppliers
        WHERE SupplierID = @SupplierID;

        SET @PersonID = @FoundPersonID;
        SET @TotalDebt = @FoundTotalDebt;
        SET @SupplierTypeID = @FoundSupplierTypeID;
        SET @Note = @FoundNote;
        SET @IsActive = @FoundIsActive;

	

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindBySupplierTypeID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 CREATE PROCEDURE [dbo].[SP_FindBySupplierTypeID]
    @SuppliersTypeID smallint,
    @Name NVARCHAR(100) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        DECLARE @FoundName NVARCHAR(100);

         SELECT @FoundName = [Name]
        FROM SupplierType
        WHERE SuppliersTypeID = @SuppliersTypeID;
      SET @Name = @FoundName;

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByTreasuryID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByTreasuryID]
    @TreasuryID tinyint,
    @Name NVARCHAR(150) OUTPUT

 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY

    SELECT 
        @Name = [Name]
    FROM [dbo].[Treasurys]
    WHERE [TreasuryID] = @TreasuryID;

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByUserName]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByUserName]
    @UserName NVARCHAR(20),
	@UserID smallint OUTPUT,
	@EmployeeID smallint OUTPUT,
    @Password NVARCHAR(40) OUTPUT,
	@IsActive bit OUTPUT,
	@Permission bigint OUTPUT
 WITH ENCRYPTION AS
BEGIN 		
BEGIN TRY
    SELECT 
        @UserID = [UserID],
        @EmployeeID = [EmployeeID],
		@Password = [Password],
		@IsActive = [IsActive],
		@Permission = [Permission]
    FROM [dbo].[Users]
    WHERE [UserName] = @UserName;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByVacationRecordID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindByVacationRecordID]
    @VacationsRecordID INT,
    @EmployeeID SMALLINT OUTPUT,
    @StartDate Date OUTPUT,
	 @EndDate Date OUTPUT,
    @ActualReturnDate Date OUTPUT
 WITH ENCRYPTION AS
BEGIN 	
BEGIN TRY
    SELECT @EmployeeID = [EmployeeID],
           @StartDate = [StartDate],
           @EndDate = [EndDate],
		   @ActualReturnDate = [ActualReturnDate]
    FROM [dbo].VacationsRecords
    WHERE VacationsRecordID = @VacationsRecordID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindByWareHouseID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindByWareHouseID]
    @WareHouseID smallint,
    @Name NVARCHAR(150) OUTPUT,
	@EmployeeID smallint OUTPUT,
	@PhoneNumber nvarchar(20)OUTPUT,
	@Address nvarchar(200) OUTPUT
 WITH ENCRYPTION AS
BEGIN 
		BEGIN TRY
    SELECT 
        @Name = [Name],
		@EmployeeID = [EmployeeID],
        @PhoneNumber = [PhoneNumber],
        @Address = [Address]

    FROM [dbo].[WareHouse]
    WHERE [WareHouseID] = @WareHouseID;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindCheckByID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindCheckByID]
    @CheckID int,
    @CheckNumber  nvarchar(20) OUTPUT, 
	@SupplierID smallint OUTPUT,
	@AmountCheck decimal(12, 2) OUTPUT, 
	@CheckStatus bit OUTPUT,
	@UserID smallint OUTPUT,
	@CheckCashingDate datetime OUTPUT,
	@DateOfCashingTheCheck datetime OUTPUT,
	@CheckDate datetime OUTPUT,
	@FromBankAccountIDForCheck int OUTPUT,
	@NoteCheck nvarchar(150) OUTPUT,
    @NameUser  nvarchar(200) OUTPUT,
    @SupplierName  nvarchar(200) OUTPUT,
	@OrderID int OUTPUT
 WITH ENCRYPTION AS
BEGIN
   
   		BEGIN TRY


SELECT       @CheckNumber = Checks.CheckNumber, @SupplierID = ChecksToSuppliers.SupplierID, @AmountCheck = Checks.Amount, @CheckStatus = Checks.CheckStatus,
  @UserID = Checks.UserID, @CheckCashingDate = Checks.CheckCashingDate,@DateOfCashingTheCheck =  Checks.DateOfCashingTheCheck, @CheckDate = Checks.CheckDate,@FromBankAccountIDForCheck = ChecksToSuppliers.BankAccountID, 
                  @NoteCheck =       ChecksToSuppliers.Note, @OrderID =  ChecksToSuppliers.OrderID,
						@NameUser =  Persons.Name,
						 @SupplierName = Persons_1.Name 
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons AS Persons_1 ON Suppliers.PersonID = Persons_1.PersonID
						 where Checks.CheckID = @CheckID


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindCheckIncomingByID]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindCheckIncomingByID]
    @CheckID int,
    @CheckNumber  nvarchar(20) OUTPUT, 
	@ClientID int OUTPUT, 
	@AmountCheck decimal(12, 2) OUTPUT, 
	@CheckStatus bit OUTPUT, -- probability is null
	@UserID smallint OUTPUT,
	@CheckCashingDate datetime OUTPUT,
	@DateOfCashingTheCheck datetime OUTPUT,
	@CheckDate datetime OUTPUT,
	@FromBankIDForCheck smallint OUTPUT,
	@NoteCheck nvarchar(150) OUTPUT,
    @NameUser  nvarchar(200) OUTPUT,
    @ClientName  nvarchar(200) OUTPUT, 

	@ToBankAccountID smallint OUTPUT, -- probability is null
	@AmountTransferBank decimal(12, 2) OUTPUT,  -- probability is null
    @TreasuryID smallint OUTPUT,  -- probability is null
	@AmountTransferCash decimal(12, 2) OUTPUT,  -- probability is null

	@SaleID int OUTPUT  -- probability is null
 WITH ENCRYPTION AS
BEGIN


		BEGIN TRY


SELECT     @CheckNumber =  Checks.CheckNumber, @SaleID = ChecksFromClients.SaleID , @ClientID = ChecksFromClients.ClientID , @AmountCheck = Checks.Amount, @CheckStatus = Checks.CheckStatus,@UserID = Checks.UserID, @CheckCashingDate = Checks.CheckCashingDate,@DateOfCashingTheCheck = Checks.DateOfCashingTheCheck
           ,    @FromBankIDForCheck = ChecksFromClients.BankAccountID,@NoteCheck =  ChecksFromClients.Note, @CheckDate = Checks.CheckDate, 
             @ToBankAccountID =      CashingChecksATransferringTMBankAcc.ToBankAccountID ,   @AmountTransferBank =  CashingChecksATransferringTMBankAcc.Amount ,  @TreasuryID = CashingChecksATransferringTTreasury.TreasuryID ,@AmountTransferCash =  CashingChecksATransferringTTreasury.Amount,
			 @ClientName = Persons.Name , @NameUser = Persons_1.Name 
FROM            Employees INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID RIGHT OUTER JOIN
                         CashingChecksATransferringTMBankAcc RIGHT OUTER JOIN
                         Clients INNER JOIN
                         ChecksFromClients ON Clients.ClientID = ChecksFromClients.ClientID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID RIGHT OUTER JOIN
                         Checks ON ChecksFromClients.CheckID = Checks.CheckID ON CashingChecksATransferringTMBankAcc.CheckID = Checks.CheckID LEFT OUTER JOIN
                         CashingChecksATransferringTTreasury ON Checks.CheckID = CashingChecksATransferringTTreasury.CheckID ON Users.UserID = Checks.UserID
						 where Checks.CheckID = @CheckID


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindComprehensiveFinancialStatistics]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_FindComprehensiveFinancialStatistics]
    @Mounth TINYINT,
    @Year smallINT,
    @TotalRevenues NVARCHAR(14) OUTPUT,
    @TotalExpenses NVARCHAR(14) OUTPUT,
	@NetProfit NVARCHAR(14) OUTPUT, 
	@ProfitRatio NVARCHAR(14) OUTPUT, 
	@PurchasingCosts NVARCHAR(14) OUTPUT,
	@TotalDiscounts NVARCHAR(14) OUTPUT,
	@TotalDamagedCost NVARCHAR(14) OUTPUT,
	@InventoryCost NVARCHAR(14) OUTPUT,
	@TotalTaxes NVARCHAR(14) OUTPUT, 
	@SalariesOfEmployees NVARCHAR(14) OUTPUT, 
	@TransportationRevenuesForSales NVARCHAR(14) OUTPUT ,
	@TransportationRevenuesForOrders  NVARCHAR(14) OUTPUT,
	@CostOfSales  NVARCHAR(14) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
			BEGIN TRY

			
 DECLARE @StartDate DATE;
        DECLARE @EndDate DATE;

        IF @Mounth IS NULL
        BEGIN

            SET @StartDate = DATEFROMPARTS(@Year, 1, 1);
            SET @EndDate = DATEFROMPARTS(@Year, 12, 31);
        END
        ELSE
        BEGIN

            SET @StartDate = DATEFROMPARTS(@Year, @Mounth, 1);
            SET @EndDate = EOMONTH(@StartDate);
        END


   

   Select @TotalRevenues = (SELECT    Sum (Sales.TotalPrice )    
FROM            Sales
         WHERE  ( Sales.ReceivingStatus = 1) and Sales.SaleDate  BETWEEN @StartDate AND @EndDate
        )

		, @TotalExpenses = (SELECT SUM(ExpensesCustody.Amount)
         FROM Expenses 
         INNER JOIN ExpensesCustody ON Expenses.ExpenseID = ExpensesCustody.ExpenseID 
         INNER JOIN Sections ON Expenses.SectionID = Sections.SectionID
		 Where ExpensesCustody.DateOfOperation  BETWEEN @StartDate AND @EndDate
        )
		
		, @PurchasingCosts = (SELECT        SUM(TotalPrice)
FROM            Orders
         WHERE Orders.ReceivingStatus = 1 
           AND   Orders.ActualReceiptDate  BETWEEN @StartDate AND @EndDate
        ) , @InventoryCost =  ( SELECT    SUM(PurchaseInvoice.RemainingQuantity * PurchaseInvoice.UnitPriceInSmallerUnit) 
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID
						 where Orders.ReceivingStatus = 1 and PurchaseInvoice.RemainingQuantity > 0 )
      ,@TotalDamagedCost  = dbo.fn_GetTheCostOfTheDamagedInAllDepartments(@StartDate , @EndDate)



 
		   select @TotalDiscounts = (SELECT        SUM(Discount) AS Expr1
FROM            Sales
         WHERE (Sales.ReceivingStatus = 1) and Sales.SaleDate  BETWEEN @StartDate AND @EndDate
        )

		, @TotalTaxes = (SELECT        SUM(Tax)
FROM            Sales
         WHERE (  Sales.ReceivingStatus = 1) and Sales.SaleDate  BETWEEN @StartDate AND @EndDate
        )

		select @SalariesOfEmployees = (  ISNULL((SELECT    Sum(    BankTransfer.Amount)
FROM            BankTransfer INNER JOIN
                         BankTransferToSpecified ON BankTransfer.BankTransferID = BankTransferToSpecified.BankTransferID
						 Where BankTransferToSpecified.EmployeeID is not null and BankTransfer.TransferDate  BETWEEN @StartDate AND @EndDate ), 0) +
                       ISNULL(( SELECT      sum(Cashing.Amount)
                        FROM            Cashing INNER JOIN
                         CashingToSpecified ON Cashing.CashingID = CashingToSpecified.CashingID
							Where CashingToSpecified.EmployeeID is not null and Cashing.PaymentDate  BETWEEN @StartDate AND @EndDate ), 0))

 
  Select @CostOfSales =  dbo.fn_GetPriceCostForAllDepartment(@StartDate, @EndDate) 


-- Assign Transportation Revenues for Sales
SELECT 
    @TransportationRevenuesForSales = 
        ISNULL(
            (SELECT SUM(Price) 
             FROM TransportationExpensesForSales
             WHERE DeliveryDate BETWEEN @StartDate AND @EndDate), 
        0)
   

-- Assign Transportation Revenues for Orders
SELECT 
    @TransportationRevenuesForOrders =
        ISNULL(
            (SELECT SUM(Price) 
             FROM TransportationsExpenses
             WHERE DeliveryDate BETWEEN @StartDate AND @EndDate), 
        0)
 

				SELECT 
    @NetProfit =
        (
              ISNULL(CAST(@TotalRevenues AS DECIMAL(12, 2)), 0)
            - ISNULL(CAST(@TotalExpenses AS DECIMAL(12, 2)), 0)
			- ISNULL(CAST(@SalariesOfEmployees AS DECIMAL(12, 2)), 0)
            - ISNULL(CAST(@CostOfSales AS DECIMAL(12, 2)), 0)
			- ISNULL(CAST(@TotalDamagedCost AS DECIMAL(12, 2)), 0)
		    - ISNULL(CAST(@TotalDiscounts AS DECIMAL(12, 2)), 0)
			- ISNULL(CAST(@TotalTaxes AS DECIMAL(12, 2)), 0)
			- ISNULL(CAST(@TransportationRevenuesForSales AS DECIMAL(12, 2)), 0)
        )
        
                       ;
	
SELECT
    @ProfitRatio = CONCAT(
    CAST(
        ISNULL(
            (
                (CAST(@NetProfit AS DECIMAL(12, 2)))
                / NULLIF(CAST(@CostOfSales AS DECIMAL(12, 2)), 0) * 100
            ), 0
        ) AS DECIMAL(12, 2)
    ), '%'
);


SELECT @TotalRevenues = FORMAT(CAST(ISNULL(@TotalRevenues, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @TotalExpenses = FORMAT(CAST(ISNULL(@TotalExpenses, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @PurchasingCosts = FORMAT(CAST(ISNULL(@PurchasingCosts, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @TotalDiscounts = FORMAT(CAST(ISNULL(@TotalDiscounts, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @TotalDamagedCost = FORMAT(CAST(ISNULL(@TotalDamagedCost, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @InventoryCost = FORMAT(CAST(ISNULL(@InventoryCost, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @TotalTaxes = FORMAT(CAST(ISNULL(@TotalTaxes, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @SalariesOfEmployees = FORMAT(CAST(ISNULL(@SalariesOfEmployees, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @CostOfSales = FORMAT(CAST(ISNULL(@CostOfSales, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @NetProfit = FORMAT(CAST(ISNULL(@NetProfit, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @TransportationRevenuesForSales = FORMAT(CAST(ISNULL(@TransportationRevenuesForSales, '0') AS DECIMAL(12, 2)), 'N2');
SELECT @TransportationRevenuesForOrders = FORMAT(CAST(ISNULL(@TransportationRevenuesForOrders, '0') AS DECIMAL(12, 2)), 'N2');
 


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindHomeScreenData]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindHomeScreenData]
    @TotalEmployee NVARCHAR(5) OUTPUT,
    @TotalSupplier NVARCHAR(5) OUTPUT,
    @TotalClient NVARCHAR(6) OUTPUT,
    @PaymentReminders NVARCHAR(6) OUTPUT,
    @RevenueReminder NVARCHAR(6) OUTPUT,
    @TotalSales NVARCHAR(12) OUTPUT,
    @TotalOrders NVARCHAR(12) OUTPUT,
    @TotalIncomingActiveCheck NVARCHAR(5) OUTPUT,
    @TotalIncomingActiveCheckNow NVARCHAR(5) OUTPUT,
    @TotalActiveChecksSent NVARCHAR(5) OUTPUT,
    @TotalActivechecksSentNow NVARCHAR(5) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Calculate Total Employees
        SELECT @TotalEmployee = ISNULL((SELECT COUNT(EmployeeID) FROM Employees WHERE Employees.IsActive = 1), 0);

        -- Calculate Total Suppliers
        SELECT @TotalSupplier = ISNULL((SELECT COUNT(SupplierID) FROM Suppliers WHERE Suppliers.IsActive = 1), 0);

        -- Calculate Total Clients
        SELECT @TotalClient = ISNULL((SELECT COUNT(ClientID) FROM Clients WHERE Clients.IsActive = 1), 0);

        -- Calculate Payment Reminders
        SELECT @PaymentReminders = ISNULL((SELECT COUNT(ReminderID) FROM PaymentReminders 
                                           WHERE CAST(PaymentDeadline AS DATE) <= CAST(GETDATE() AS DATE) 
                                             AND Status = 0), 0);

        -- Calculate Revenue Reminders
        SELECT @RevenueReminder = ISNULL((SELECT COUNT(ReminderID) FROM PaymentReminders 
                                          WHERE CAST(PaymentDeadline AS DATE) <= CAST(GETDATE() AS DATE) 
                                            AND Status = 1), 0);

        -- Calculate Total Sales for Today
        SELECT @TotalSales = ISNULL((SELECT SUM(TotalPrice) FROM Sales 
                                     WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE) 
                                       AND ReceivingStatus = 1), 0);

        -- Calculate Total Orders for Today
        SELECT @TotalOrders = ISNULL((SELECT SUM(TotalPrice) FROM Orders 
                                      WHERE CAST(DateOfOrder AS DATE) = CAST(GETDATE() AS DATE) 
                                        AND ReceivingStatus != 0), 0);

        -- Calculate Total Incoming Active Checks
        SELECT @TotalIncomingActiveCheck = ISNULL((SELECT COUNT(CheckID) FROM Checks 
                                                   WHERE Status = 1 AND CheckStatus IS NULL), 0);

        -- Calculate Total Incoming Active Checks for Today
        SELECT @TotalIncomingActiveCheckNow = ISNULL((SELECT COUNT(CheckID) FROM Checks 
                                                      WHERE Status = 1 AND CheckStatus IS NULL 
                                                        AND CAST(CheckCashingDate AS DATE) <= CAST(GETDATE() AS DATE)), 0);

        -- Calculate Total Active Checks Sent
        SELECT @TotalActiveChecksSent = ISNULL((SELECT COUNT(CheckID) FROM Checks 
                                                WHERE Status = 0 AND CheckStatus IS NULL), 0);

        -- Calculate Total Active Checks Sent for Today
        SELECT @TotalActivechecksSentNow = ISNULL((SELECT COUNT(CheckID) FROM Checks 
                                                   WHERE Status = 0 AND CheckStatus IS NULL 
                                                     AND CAST(CheckCashingDate AS DATE) <= CAST(GETDATE() AS DATE)), 0);

        -- Format Output Parameters
        SELECT @TotalEmployee = (CAST(@TotalEmployee AS DECIMAL(5, 0)));
        SELECT @TotalSupplier =  (CAST(@TotalSupplier AS DECIMAL(5, 0)));
        SELECT @TotalClient = (CAST(@TotalClient AS DECIMAL(6, 0)));
        SELECT @PaymentReminders = (CAST(@PaymentReminders AS DECIMAL(6, 0)));
        SELECT @RevenueReminder = (CAST(@RevenueReminder AS DECIMAL(6, 0)));
        SELECT @TotalSales = FORMAT(CAST(@TotalSales AS DECIMAL(12, 2)), 'N2');
        SELECT @TotalOrders = FORMAT(CAST(@TotalOrders AS DECIMAL(12, 2)), 'N2');
        SELECT @TotalIncomingActiveCheck = (CAST(@TotalIncomingActiveCheck AS DECIMAL(5, 0)));
        SELECT @TotalIncomingActiveCheckNow = (CAST(@TotalIncomingActiveCheckNow AS DECIMAL(5, 0)));
        SELECT @TotalActiveChecksSent = (CAST(@TotalActiveChecksSent AS DECIMAL(5, 0)));
        SELECT @TotalActivechecksSentNow = (CAST(@TotalActivechecksSentNow AS DECIMAL(5, 0)));
    END TRY
    BEGIN CATCH
 
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Rethrow the exception
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMainSettings]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindMainSettings]

	@DefaultSaleReturnDuration smallint  OUTPUT,
	@Tax SMALLINT OUTPUT,
    @CompanyName NVARCHAR(150) OUTPUT,
	@CompanyPhoneNumber NVARCHAR(150) OUTPUT,
	@Email NVARCHAR(150) OUTPUT,
	@MainTitle NVARCHAR(150) OUTPUT,
    @Fax NVARCHAR(150) OUTPUT,
    @CommercialRegistrationNumber NVARCHAR(150) OUTPUT,
    @TaxNumber NVARCHAR(150) OUTPUT,
	@LogoImagePath NVARCHAR(150) OUTPUT,
	@backupPath NVARCHAR(150) OUTPUT ,
	@LogoTextPath NVARCHAR(150) OUTPUT,
	@language NVARCHAR(150) OUTPUT
 WITH ENCRYPTION AS
BEGIN 	

BEGIN TRY

        SELECT  @DefaultSaleReturnDuration = [DefaultValue] FROM Settings WHERE SettingID = 1;
	    SELECT  @Tax = [DefaultValue] FROM Settings WHERE SettingID = 2;
        SELECT  @CompanyName = [DefaultValueAsString] FROM Settings WHERE SettingID = 3;
	    SELECT  @CompanyPhoneNumber = [DefaultValueAsString] FROM Settings WHERE SettingID = 4;
	    SELECT  @Email = [DefaultValueAsString] FROM Settings WHERE SettingID = 5;
	    SELECT  @MainTitle = [DefaultValueAsString] FROM Settings WHERE SettingID = 6;
	    SELECT  @Fax = [DefaultValueAsString] FROM Settings WHERE SettingID = 7;
	    SELECT  @CommercialRegistrationNumber = [DefaultValueAsString] FROM Settings WHERE SettingID = 8;
	    SELECT  @TaxNumber = [DefaultValueAsString] FROM Settings WHERE SettingID = 9;
	    SELECT  @LogoImagePath = [DefaultValueAsString] FROM Settings WHERE SettingID = 10;
	    SELECT  @backupPath = [DefaultValueAsString] FROM Settings WHERE SettingID = 11;
	    SELECT  @LogoTextPath = [DefaultValueAsString] FROM Settings WHERE SettingID = 12;
        SELECT  @language = [DefaultValueAsString] FROM Settings WHERE SettingID = 54;
	 END TRY
    BEGIN CATCH
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetActivationCode]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetActivationCode]
    @ActivationCode nvarchar(max)OUTPUT
 WITH ENCRYPTION AS
BEGIN
        SET @ActivationCode = (SELECT     Top 1   Activation.ActivationCode
FROM        Activation   );

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAddressByName]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAddressByName]
   @Name NVARCHAR(200) ,
    @Address NVARCHAR(200) OUTPUT

 WITH ENCRYPTION AS
BEGIN
		BEGIN TRY

    SELECT 
        @Address = [Address]
    FROM [dbo].[Persons]
    WHERE [Name] = @Name;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllActiveChecksForSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllActiveChecksForSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
			BEGIN TRY
SELECT        Checks.CheckID, Checks.CheckNumber,  dbo.FormatNumberWithCommas(Checks.Amount) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate, 
 Banks.Name AS BankName  ,Persons.Name, 
                         Persons_1.Name AS EmployeeName
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         BanksAccounts ON ChecksToSuppliers.BankAccountID = BanksAccounts.AccountID INNER JOIN
                         Banks ON BanksAccounts.BankID = Banks.BankID
						 Where Checks.Status = 0 and Checks.CheckStatus is null 
						 Order by Checks.CheckCashingDate asc




	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllActiveChecksForSuppliersByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllActiveChecksForSuppliersByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    		BEGIN TRY

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;

SELECT        Checks.CheckID, Checks.CheckNumber, dbo.FormatNumberWithCommas(Checks.Amount) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate, Banks.Name AS BankName , Persons.Name , Persons_1.Name as EmployeeName
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         BanksAccounts ON ChecksToSuppliers.BankAccountID = BanksAccounts.AccountID INNER JOIN
                         Banks ON BanksAccounts.BankID = Banks.BankID
						 Where Checks.Status = 0 and Checks.CheckStatus is null 
						 Order by Checks.CheckCashingDate asc

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;





	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllActiveChecksFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllActiveChecksFromClient]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
		BEGIN TRY
SELECT        Checks.CheckID, Checks.CheckNumber,dbo.FormatNumberWithCommas(Checks.Amount) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate,
 Banks.Name AS BankName ,Persons.Name, 
                         Persons_1.Name AS EmployeeName
FROM            ChecksFromClients INNER JOIN
                         Checks ON ChecksFromClients.CheckID = Checks.CheckID INNER JOIN
                         Clients ON ChecksFromClients.ClientID = Clients.ClientID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         Banks ON ChecksFromClients.BankAccountID = Banks.BankID
WHERE        (Checks.Status = 1) AND (Checks.CheckStatus IS NULL)
ORDER BY CheckCashingDate



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllActiveChecksFromClientByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllActiveChecksFromClientByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
			BEGIN TRY

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;


SELECT        Checks.CheckID, Checks.CheckNumber,  dbo.FormatNumberWithCommas( Checks.Amount ) as Amount , dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate,
 Banks.Name AS BankName ,Persons.Name, 
                         Persons_1.Name AS EmployeeName
FROM            ChecksFromClients INNER JOIN
                         Checks ON ChecksFromClients.CheckID = Checks.CheckID INNER JOIN
                         Clients ON ChecksFromClients.ClientID = Clients.ClientID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         Banks ON ChecksFromClients.BankAccountID = Banks.BankID
WHERE        (Checks.Status = 1) AND (Checks.CheckStatus IS NULL)
ORDER BY CheckCashingDate


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;






	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllBankBranches]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllBankBranches]
   @BankName NVARCHAR(150)
 WITH ENCRYPTION AS
BEGIN 		

BEGIN TRY
    SET NOCOUNT ON;
SELECT   ID =  BankBranches.BankBranchesID,    BankBranches.BranchName, Lo =  (BankBranches.Location), Banks.Name
FROM            Banks INNER JOIN
                         BankBranches ON Banks.BankID = BankBranches.BankID
						 Where Banks.Name = @BankName



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllBanks]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllBanks]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;	
	BEGIN TRY
SELECT        Banks.BankID, Banks.Name, COUNT(DISTINCT BanksAccounts.AccountID) AS BankAccountCount, COUNT(DISTINCT BankBranches.BankBranchesID) AS TotalBankBranches, 'Later' AS 'Transaction volume this month'
FROM            Banks LEFT OUTER JOIN
                         BankBranches ON Banks.BankID = BankBranches.BankID LEFT OUTER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID
GROUP BY Banks.BankID, Banks.Name

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCancledChecksForSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllCancledChecksForSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
		BEGIN TRY


SELECT        Checks.CheckID, Checks.CheckNumber, Checks.Amount,  dbo.GetArabicDateWithHour(Checks.CheckDate) as CheckDate, Banks.Name as BankName, Persons.Name AS PersonName, Persons_1.Name AS EmployeeName
FROM            Users INNER JOIN
                         Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         BanksAccounts ON ChecksToSuppliers.BankAccountID = BanksAccounts.AccountID INNER JOIN
                         Banks ON BanksAccounts.BankID = Banks.BankID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON Users.UserID = Checks.UserID INNER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Employees ON Persons_1.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where Checks.Status = 0 and Checks.CheckStatus = 0
						 Order by Checks.CheckID desc


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCancledChecksForSuppliersByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllCancledChecksForSuppliersByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    		BEGIN TRY
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;
SELECT        Checks.CheckID, Checks.CheckNumber, Checks.Amount,  dbo.GetArabicDateWithHour(Checks.CheckDate) as CheckDate, Banks.Name as BankName, Persons.Name AS PersonName, Persons_1.Name AS EmployeeName
FROM            Users INNER JOIN
                         Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         BanksAccounts ON ChecksToSuppliers.BankAccountID = BanksAccounts.AccountID INNER JOIN
                         Banks ON BanksAccounts.BankID = Banks.BankID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON Users.UserID = Checks.UserID INNER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Employees ON Persons_1.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where Checks.Status = 0 and Checks.CheckStatus = 0
						 Order by Checks.CheckID desc

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCancledChecksFromClient]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllCancledChecksFromClient]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

			BEGIN TRY


SELECT        Checks.CheckID, Checks.CheckNumber, Checks.Amount, dbo.GetArabicDateWithHour(Checks.CheckDate) as CheckDate, Banks.Name as BankName, Persons_1.Name AS PersonName , Persons.Name AS EmployeeName
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         Checks INNER JOIN
                         ChecksFromClients ON Checks.CheckID = ChecksFromClients.CheckID INNER JOIN
                         Banks ON ChecksFromClients.BankAccountID = Banks.BankID ON Users.UserID = Checks.UserID INNER JOIN
                         Clients ON ChecksFromClients.ClientID = Clients.ClientID INNER JOIN
                         Persons AS Persons_1 ON Clients.PersonID = Persons_1.PersonID
						 Where Checks.Status = 1 and Checks.CheckStatus = 0
						 Order by Checks.CheckID desc



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCancledChecksFromClientByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllCancledChecksFromClientByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    	BEGIN TRY

	

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;

SELECT        Checks.CheckID, Checks.CheckNumber, Checks.Amount, dbo.GetArabicDateWithHour(Checks.CheckDate) as CheckDate, Banks.Name as BankName, Persons_1.Name AS PersonName , Persons.Name AS EmployeeName
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         Checks INNER JOIN
                         ChecksFromClients ON Checks.CheckID = ChecksFromClients.CheckID INNER JOIN
                         Banks ON ChecksFromClients.BankAccountID = Banks.BankID ON Users.UserID = Checks.UserID INNER JOIN
                         Clients ON ChecksFromClients.ClientID = Clients.ClientID INNER JOIN
                         Persons AS Persons_1 ON Clients.PersonID = Persons_1.PersonID
						 Where Checks.Status = 1 and Checks.CheckStatus = 0
						 Order by Checks.CheckID desc

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCars]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

	CREATE PROCEDURE [dbo].[SP_GetAllCars]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
	BEGIN TRY

    SELECT        Cars.CarID, Cars.Brand, Persons.Name, Persons.PhoneNumber, Cars.ReleaseDate, Cars.Note
FROM            Cars INNER JOIN
                         Employees ON Cars.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Cars.IsActive = 1;

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientAccountStatement]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllClientAccountStatement]
 @ClientID int
 WITH ENCRYPTION AS
BEGIN
SET NOCOUNT ON;

SELECT  
    Settings.DefaultValueAsString, 
    dbo.GetArabicDate(CustomerAccountStatement.TransactionDate) as TransactionDate, 
    CustomerAccountStatement.SaleID, 
    Persons.Name, 
    dbo.FormatNumberWithCommas(CustomerAccountStatement.Amount) as Amount, 
    dbo.FormatNumberWithCommas(CustomerAccountStatement.Balance) as Balance, 
    CustomerAccountStatement.CheckID,
    CustomerAccountStatement.ID 
FROM Employees 
INNER JOIN Users ON Employees.EmployeeID = Users.EmployeeID 
INNER JOIN Persons ON Employees.PersonID = Persons.PersonID 
RIGHT OUTER JOIN CustomerAccountStatement 
LEFT OUTER JOIN Settings ON CustomerAccountStatement.SettingID = Settings.SettingID 
ON Users.UserID = CustomerAccountStatement.UserID
WHERE CustomerAccountStatement.ClientID = @ClientID

UNION ALL

SELECT  
    'رصيد اخر المدة'  AS DefaultValueAsString,  
     dbo.GetArabicDate(GETDATE()) AS TransactionDate, 
    NULL AS SaleID, 
    NULL AS Name, 
    NULL AS Amount, 
     dbo.FormatNumberWithCommas((SELECT TOP 1 Balance FROM CustomerAccountStatement WHERE ClientID = @ClientID ORDER BY ID DESC)) AS Balance, 
    NULL AS CheckID,
    (SELECT TOP 1 ID + 1 FROM CustomerAccountStatement WHERE ClientID = @ClientID  ORDER BY ID DESC) 

ORDER BY ID DESC;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientAccountStatementByDate]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllClientAccountStatementByDate]
 @ClientID  int,
 @StartDate date,
 @EndDate date
 WITH ENCRYPTION AS
BEGIN
SET NOCOUNT ON;
 SELECT  
    Settings.DefaultValueAsString, 
    dbo.GetArabicDate(CustomerAccountStatement.TransactionDate) as TransactionDate, 
    CustomerAccountStatement.SaleID, 
    Persons.Name, 
    dbo.FormatNumberWithCommas(CustomerAccountStatement.Amount) as Amount, 
    dbo.FormatNumberWithCommas(CustomerAccountStatement.Balance) as Balance, 
    CustomerAccountStatement.CheckID,
    CustomerAccountStatement.ID 
FROM Employees 
INNER JOIN Users ON Employees.EmployeeID = Users.EmployeeID 
INNER JOIN Persons ON Employees.PersonID = Persons.PersonID 
RIGHT OUTER JOIN CustomerAccountStatement 
LEFT OUTER JOIN Settings ON CustomerAccountStatement.SettingID = Settings.SettingID 
ON Users.UserID = CustomerAccountStatement.UserID
WHERE CustomerAccountStatement.ClientID = @ClientID  AND TransactionDate BETWEEN @StartDate AND @EndDate 

UNION ALL

SELECT  
    'رصيد اخر المدة'  AS DefaultValueAsString,  
     dbo.GetArabicDate(GETDATE()) AS TransactionDate, 
    NULL AS SaleID, 
    NULL AS Name, 
    NULL AS Amount, 
     dbo.FormatNumberWithCommas((SELECT TOP 1 Balance FROM CustomerAccountStatement WHERE ClientID = @ClientID  AND TransactionDate BETWEEN @StartDate AND @EndDate  ORDER BY ID DESC)) AS Balance, 
    NULL AS CheckID,
    (SELECT TOP 1 ID + 1 FROM CustomerAccountStatement WHERE ClientID = @ClientID   AND TransactionDate BETWEEN @StartDate AND @EndDate  ORDER BY ID DESC) 

ORDER BY ID DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientBankAccounts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllClientBankAccounts]
 WITH ENCRYPTION AS
BEGIN
    	BEGIN TRY
SELECT        BanksAccounts.AccountID, Persons.Name,  BanksAccounts.AccountNumber, Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID INNER JOIN
                         Clients ON Persons.PersonID = Clients.PersonID
WHERE      BanksAccounts.IsActive = 1 AND   BanksAccounts.IsPersonalAccount = 0


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientBankAccountsDeleted]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllClientBankAccountsDeleted]
 WITH ENCRYPTION AS
BEGIN
    	BEGIN TRY
SELECT        BanksAccounts.AccountID, Persons.Name,  BanksAccounts.AccountNumber, Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID INNER JOIN
                         Clients ON Persons.PersonID = Clients.PersonID
WHERE      BanksAccounts.IsActive = 0 AND   BanksAccounts.IsPersonalAccount = 0


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClients]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllClients]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    	BEGIN TRY
SELECT        dbo.Clients.ClientID, dbo.Persons.Name, dbo.FormatNumberWithCommas( Clients.DeservedAmount) as DeservedAmount , dbo.ClientTypes.Name AS Type, dbo.Persons.PhoneNumber,dbo.FormatNumberWithCommas( dbo.Clients.Limit) as Limit, dbo.ClientClassification.Type AS ClientClassification
FROM            dbo.Clients INNER JOIN
                         dbo.ClientTypes ON dbo.Clients.ClientTypeID = dbo.ClientTypes.ClientTypeID INNER JOIN
                         dbo.Persons ON dbo.Clients.PersonID = dbo.Persons.PersonID INNER JOIN
                         dbo.ClientClassification ON dbo.Clients.ClientClassificationID = dbo.ClientClassification.ClientsClassificationID
WHERE        (dbo.Clients.IsActive = 1)


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientsByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllClientsByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    	BEGIN TRY
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

SELECT        Clients.ClientID, Persons.Name,  dbo.FormatNumberWithCommas(Clients.DeservedAmount) as DeservedAmount, ClientTypes.Name AS Type, Persons.PhoneNumber, dbo.FormatNumberWithCommas( Clients.Limit ) as Limit, ClientClassification.Type AS ClientClassification
FROM            Clients INNER JOIN
                         ClientTypes ON Clients.ClientTypeID = ClientTypes.ClientTypeID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         ClientClassification ON Clients.ClientClassificationID = ClientClassification.ClientsClassificationID
    WHERE dbo.Clients.IsActive = 1
    ORDER BY dbo.Clients.ClientID ASC 

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientsPurchasesProducts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllClientsPurchasesProducts]
@ClientID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	
	BEGIN TRY

 SELECT 
    Name, 
    ProductName, 
    DefaultUnit, 
   dbo.FormatNumberWithCommas(  SUM(
        dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
            ProductID,
            SmallestUnit,
            DefaultUnit,
            ProductAmount
        )
    ) )AS ProductAmount, 
    Item
FROM (
    SELECT 
        SalesInvoice.ProductID, 
        Persons.Name, 
        Products.Name AS ProductName,
        dbo.fn_GetSmallestUnitForProduct(SalesInvoice.ProductID) AS SmallestUnit,
        dbo.fn_GetDefaultUnitOfMeasure(SalesInvoice.ProductID) AS DefaultUnit,
        SUM(
            dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
                SalesInvoice.ProductID,  
                MeasuringUnit.MeasuringUnit, 
                dbo.fn_GetSmallestUnitForProduct(SalesInvoice.ProductID),
                SalesInvoice.Amount
            )
        ) AS ProductAmount, 
        Items.Name AS Item
    FROM Clients 
    INNER JOIN Persons ON Clients.PersonID = Persons.PersonID 
    INNER JOIN Sales ON Clients.ClientID = Sales.ClientID 
    INNER JOIN SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID 
    INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID 
    INNER JOIN Items ON Products.ItemID = Items.ItemID 
    INNER JOIN Units ON Products.ProductID = Units.ProductID 
    INNER JOIN MeasuringUnit ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID 
    WHERE 
        Clients.ClientID = @ClientID
        AND SalesInvoice.IsActive = 1 
        AND Sales.ReceivingStatus != 0 
        AND Units.DefaultUnit = 1  
    GROUP BY
        SalesInvoice.ProductID,
        Persons.Name, 
        Products.Name, 
        MeasuringUnit.MeasuringUnit, 
        Items.Name
) AS R1
GROUP BY 
    Name, 
    ProductName, 
    DefaultUnit, 
    Item
ORDER BY 
    ProductName


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientsPurchasesProductsinThisYear]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllClientsPurchasesProductsinThisYear]
@ClientID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;  -- To prevent the "n rows affected" message	
	
	BEGIN TRY
	 
 SELECT 
    Name, 
    ProductName, 
    DefaultUnit, 
    dbo.FormatNumberWithCommas( SUM(
            dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
            ProductID,
            SmallestUnit,
            DefaultUnit,
            ProductAmount
        )
    ) )AS ProductAmount, 
    Item
FROM (
    SELECT 
        SalesInvoice.ProductID, 
        Persons.Name, 
        Products.Name AS ProductName,
        dbo.fn_GetSmallestUnitForProduct(SalesInvoice.ProductID) AS SmallestUnit,
        dbo.fn_GetDefaultUnitOfMeasure(SalesInvoice.ProductID) AS DefaultUnit,
        SUM(
            dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
                SalesInvoice.ProductID,  
                MeasuringUnit.MeasuringUnit, 
                dbo.fn_GetSmallestUnitForProduct(SalesInvoice.ProductID),
                SalesInvoice.Amount
            )
        ) AS ProductAmount, 
        Items.Name AS Item
    FROM Clients 
    INNER JOIN Persons ON Clients.PersonID = Persons.PersonID 
    INNER JOIN Sales ON Clients.ClientID = Sales.ClientID 
    INNER JOIN SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID 
    INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID 
    INNER JOIN Items ON Products.ItemID = Items.ItemID 
    INNER JOIN Units ON Products.ProductID = Units.ProductID 
    INNER JOIN MeasuringUnit ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID 
    WHERE 
        Clients.ClientID = @ClientID
        AND SalesInvoice.IsActive = 1 
        AND Sales.ReceivingStatus != 0 
        AND Units.DefaultUnit = 1 
        AND YEAR(Sales.SaleDate) = YEAR(GETDATE())
    GROUP BY
        SalesInvoice.ProductID,
        Persons.Name, 
        Products.Name, 
        MeasuringUnit.MeasuringUnit, 
        Items.Name
) AS R1
GROUP BY 
    Name, 
    ProductName, 
    DefaultUnit, 
    Item
ORDER BY 
    ProductName



	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllClientTypes]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllClientTypes]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
	BEGIN TRY
SELECT 
    ClientTypes.ClientTypeID, 
    ClientTypes.Name, 
    FORMAT(SUM(Sales.TotalPrice), 'N2') AS TotalPrice, 
    COUNT(Sales.TotalPrice) AS CountOfOrders
FROM 
    Sales 
INNER JOIN Clients ON Sales.ClientID = Clients.ClientID
RIGHT OUTER JOIN ClientTypes ON Clients.ClientTypeID = ClientTypes.ClientTypeID
GROUP BY 
    ClientTypes.ClientTypeID, ClientTypes.Name;





	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllComoletedChecksForSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllComoletedChecksForSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        Checks.CheckID, Checks.CheckNumber,  dbo.FormatNumberWithCommas( Checks.Amount ) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate, Banks.Name AS BankName, Persons.Name , Persons_1.Name AS EmployeeName
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         BanksAccounts ON ChecksToSuppliers.BankAccountID = BanksAccounts.AccountID INNER JOIN
                         Banks ON BanksAccounts.BankID = Banks.BankID
						 Where Checks.Status = 0 and Checks.CheckStatus = 1
						 Order by Checks.DateOfCashingTheCheck desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllComoletedChecksForSuppliersByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllComoletedChecksForSuppliersByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;

SELECT        Checks.CheckID, Checks.CheckNumber,  dbo.FormatNumberWithCommas( Checks.Amount ) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate, Banks.Name AS BankName, Persons.Name , Persons_1.Name AS EmployeeName
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID INNER JOIN
                         Suppliers ON ChecksToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         BanksAccounts ON ChecksToSuppliers.BankAccountID = BanksAccounts.AccountID INNER JOIN
                         Banks ON BanksAccounts.BankID = Banks.BankID
						 Where Checks.Status = 0 and Checks.CheckStatus = 1
						 Order by Checks.DateOfCashingTheCheck desc


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;



end;

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllComoletedChecksFromClients]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllComoletedChecksFromClients]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    


SELECT        Checks.CheckID, Checks.CheckNumber,dbo.FormatNumberWithCommas(Checks.Amount) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate,
 Banks.Name AS BankName ,Persons.Name, 
                         Persons_1.Name AS EmployeeName
FROM            ChecksFromClients INNER JOIN
                         Checks ON ChecksFromClients.CheckID = Checks.CheckID INNER JOIN
                         Clients ON ChecksFromClients.ClientID = Clients.ClientID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         Banks ON ChecksFromClients.BankAccountID = Banks.BankID
WHERE        (Checks.Status = 1) AND (Checks.CheckStatus = 1)
ORDER BY Checks.DateOfCashingTheCheck desc





end;

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllComoletedChecksFromClientssByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllComoletedChecksFromClientssByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;


SELECT        Checks.CheckID, Checks.CheckNumber,dbo.FormatNumberWithCommas(Checks.Amount) as Amount, dbo.GetArabicDate(Checks.CheckDate) AS CheckDate, dbo.GetArabicDate(Checks.CheckCashingDate) AS CheckCashingDate,
 Banks.Name AS BankName ,Persons.Name, 
                         Persons_1.Name AS EmployeeName
FROM            ChecksFromClients INNER JOIN
                         Checks ON ChecksFromClients.CheckID = Checks.CheckID INNER JOIN
                         Clients ON ChecksFromClients.ClientID = Clients.ClientID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         Users ON Checks.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         Banks ON ChecksFromClients.BankAccountID = Banks.BankID
WHERE        (Checks.Status = 1) AND (Checks.CheckStatus = 1)
ORDER BY Checks.DateOfCashingTheCheck desc


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;



end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCurrentEmployeesInVacations]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllCurrentEmployeesInVacations]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT      Employees.EmployeeID ,  Persons.Name, dbo.GetArabicDate( VacationsRecords.StartDate)as StartDate ,dbo.GetArabicDate(  VacationsRecords.EndDate) as EndDate, dbo.GetArabicDate( VacationsRecords.ActualReturnDate ) as ActualReturnDate,

TotalDays = Case 
 WHEN CAST(VacationsRecords.StartDate AS DATE) = CAST(VacationsRecords.EndDate AS DATE) THEN 1
Else DATEDIFF(day, VacationsRecords.StartDate, VacationsRecords.EndDate) + 2 End
 
,Positions.Name AS Position ,  VacationsRecords.StartDate , VacationsRecords.VacationsRecordID
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID INNER JOIN
                         VacationsRecords ON Employees.EmployeeID = VacationsRecords.EmployeeID
Where ActualReturnDate is null
						 order by EndDate asc
						 
						 end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCurrentEmployeesInVacationsByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllCurrentEmployeesInVacationsByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;


SELECT      Employees.EmployeeID ,  Persons.Name, dbo.GetArabicDate( VacationsRecords.StartDate)as StartDate ,dbo.GetArabicDate(  VacationsRecords.EndDate) as EndDate, dbo.GetArabicDate( VacationsRecords.ActualReturnDate ) as ActualReturnDate,

TotalDays = Case 
 WHEN CAST(VacationsRecords.StartDate AS DATE) = CAST(VacationsRecords.EndDate AS DATE) THEN 1
Else DATEDIFF(day, VacationsRecords.StartDate, VacationsRecords.EndDate) + 2 End
 
,Positions.Name AS Position ,  VacationsRecords.StartDate , VacationsRecords.VacationsRecordID
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID INNER JOIN
                         VacationsRecords ON Employees.EmployeeID = VacationsRecords.EmployeeID
Where ActualReturnDate is null
						 order by EndDate asc

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;



end;

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCustodyFromEmployyee]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllCustodyFromEmployyee]
   @EmployeeID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

SELECT        CustodyID, Amount, RemainingAmount,  dbo.GetArabicDate(CustodyDate ) , CAST(0 AS bit) AS 'Select'
FROM            FinancialCustody
Where FinancialCustody.EmployeeID = @EmployeeID and RemainingAmount > 0
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDailyAttendanceScheduleForEmployees]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllDailyAttendanceScheduleForEmployees]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT * 
FROM (
    SELECT        
        Employees.EmployeeID, 
        Persons.Name, 
        Positions.Name AS Position, 
        Sections.Name AS Section, 
        dbo.FormatTime12Hour(Employees.WorkStartTime) AS WorkStartTime, 
        dbo.FormatTime12Hour(Employees.WorkEndTime) AS WorkEndTime, 
        CAST(CASE 
            WHEN AttendanceAndDepartureDaily.AttendanceAndDepartureDailyID IS NULL THEN 0 
            ELSE 1 
        END AS BIT) AS StatusE
    FROM 
        Persons 
    INNER JOIN Employees 
        ON Persons.PersonID = Employees.PersonID 
    INNER JOIN Positions 
        ON Employees.PositionID = Positions.PositionID 
    INNER JOIN Sections 
        ON Positions.SectionsID = Sections.SectionID 
    LEFT OUTER JOIN AttendanceAndDepartureDaily 
        ON Employees.EmployeeID = AttendanceAndDepartureDaily.EmployeeID 
        AND CAST(AttendanceAndDepartureDaily.AttendanceDate AS DATE) = CAST(GETDATE() AS DATE)
    WHERE 
        EXISTS (
            SELECT 1 
            FROM MainAttendanceAndDeparture
            WHERE CAST(TodaysDate AS DATE) = CAST(GETDATE() AS DATE)
        )  
        AND Employees.IsActive = 1 
        AND Employees.IsYouInVacation = 0
) R1
WHERE 
    StatusE = 0
ORDER BY  
    WorkStartTime, 
    Section, 
    Position, 
    Name, 
    WorkEndTime;

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDailyAttendanceScheduleOfAbsentEmployees]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllDailyAttendanceScheduleOfAbsentEmployees]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

Select EmployeeID,Name,Position,Section,WorkStartTime,WorkEndTime
From (
SELECT 
        Employees.EmployeeID,
        Persons.Name,
        Positions.Name AS Position,
        Sections.Name AS Section,
        dbo.FormatTime12Hour(Employees.WorkStartTime) AS WorkStartTime,
        dbo.FormatTime12Hour(Employees.WorkEndTime) AS WorkEndTime,
        CAST(CASE WHEN AttendanceAndDepartureDaily.AttendanceAndDepartureDailyID IS NULL THEN 0 ELSE 1 END AS BIT) AS StatusE
    FROM 
        Persons
        INNER JOIN Employees ON Persons.PersonID = Employees.PersonID
        INNER JOIN Positions ON Employees.PositionID = Positions.PositionID
        INNER JOIN Sections ON Positions.SectionsID = Sections.SectionID
        LEFT OUTER JOIN AttendanceAndDepartureDaily ON Employees.EmployeeID = AttendanceAndDepartureDaily.EmployeeID
    WHERE 
        EXISTS (
            SELECT 1 
            FROM MainAttendanceAndDeparture
            WHERE 
                CAST(TodaysDate AS DATE) = CAST(GETDATE() AS DATE)
        )
        AND Employees.IsActive = 1 
        AND Employees.IsYouInVacation = 0
        AND CAST(Employees.WorkStartTime AS TIME(0)) < CAST(GETDATE() AS TIME(0))
		)R1
		Where StatusE = 0
    ORDER BY 
        WorkStartTime, Section, Position, Name, WorkEndTime;
   
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDamagedType]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
	create PROCEDURE [dbo].[SP_GetAllDamagedType]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    

	select DamagedTypeID	,Name from DamagedType
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedClientByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllDeletedClientByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 10;

SELECT        Clients.ClientID, Persons.Name, ClientTypes.Name AS ClientType , CAST(0 AS bit) AS 'Select'
FROM            Clients INNER JOIN
                         ClientTypes ON Clients.ClientTypeID = ClientTypes.ClientTypeID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID
WHERE        (Clients.IsActive = 0)
						 Order by name asc

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedClients]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllDeletedClients]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
SELECT        Clients.ClientID, Persons.Name, ClientTypes.Name AS ClientType , CAST(0 AS bit) AS 'Select'
FROM            Clients INNER JOIN
                         ClientTypes ON Clients.ClientTypeID = ClientTypes.ClientTypeID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID
WHERE        (Clients.IsActive = 0)
						 Order by name asc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedEmployees]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllDeletedEmployees]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
SELECT        Employees.EmployeeID, Persons.Name, Positions.Name AS Position , CAST(0 AS bit) AS 'Select'
FROM            Employees INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 WHERE        (Employees.IsActive = 0)
						 Order by name asc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedProducts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


	CREATE PROCEDURE [dbo].[SP_GetAllDeletedProducts]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        Products.ProductID, Products.Name, Items.Name  AS Item, WareHouse.Name AS WareHous ,   CAST(0 AS bit) AS 'Select'
FROM            MeasuringUnit INNER JOIN
                         Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 0) AND (Units.DefaultUnit = 1)
						 Order by name asc
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedProductsByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllDeletedProductsByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 10;
SELECT        Products.ProductID, Products.Name, Items.Name  AS Item, WareHouse.Name AS WareHous ,   CAST(0 AS bit) AS 'Select'
FROM            MeasuringUnit INNER JOIN
                         Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 0) AND (Units.DefaultUnit = 1)
						 Order by name asc

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedSupplierByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllDeletedSupplierByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 10;

SELECT        Suppliers.SupplierID, Persons.Name, SupplierType.Name AS SupplierType ,  CAST(0 AS bit) AS 'Select'
FROM            Persons INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID

WHERE        (Suppliers.IsActive = 0) 
						 Order by name asc

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDeletedSuppliers]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllDeletedSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT        Suppliers.SupplierID, Persons.Name, SupplierType.Name AS SupplierType ,  CAST(0 AS bit) AS 'Select'
FROM            Persons INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID

WHERE        (Suppliers.IsActive = 0)
						 Order by name asc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllDetailsOldMovementsOfGoods]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllDetailsOldMovementsOfGoods]
@SaleID int,
@ProductName nvarchar(70)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        MovementsOfGoodsSold.PurchaseInvoiceID, MeasuringUnit.MeasuringUnit, MovementsOfGoodsSold.Quantity
FROM            Products INNER JOIN
                         PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID INNER JOIN
                         MovementsOfGoodsSold INNER JOIN
                         MeasuringUnit ON MovementsOfGoodsSold.MeasuringUnitID = MeasuringUnit.MeasuringUnitID ON PurchaseInvoice.purchasesInvoiceID = MovementsOfGoodsSold.PurchaseInvoiceID
 Where MovementsOfGoodsSold.SaleID = @SaleID and Products.Name =@ProductName

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeeAttendanceRecord]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllEmployeeAttendanceRecord]
@EmployeeID smallint,
@Mounth TINYINT,
@Year smallINT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
	BEGIN TRY

	
DECLARE @StartDate DATE;
DECLARE @EndDate DATE;

SET @StartDate = DATEFROMPARTS(@Year, @Mounth, 1);
SET @EndDate = EOMONTH(@StartDate);


SELECT        dbo.GetArabicDate(AttendanceAndDepartureDaily.AttendanceDate) AS AttendanceDate, dbo.FormatTime12Hour(AttendanceAndDepartureDaily.EntryDate) AS EntryDate, 
                         dbo.FormatTime12Hour(AttendanceAndDepartureDaily.TimeIn) AS TimeIn, Persons.Name AS UserNameForEntry, dbo.FormatTime12Hour(AttendanceAndDepartureDaily.ExitDate) AS ExitDate, 
                         dbo.FormatTime12Hour(AttendanceAndDepartureDaily.TimeOut) AS TimeOut, Persons_1.Name AS UserNameForExit
FROM            Users AS Users_1 INNER JOIN
                         Employees AS Employees_1 INNER JOIN
                         Persons AS Persons_1 ON Employees_1.PersonID = Persons_1.PersonID ON Users_1.EmployeeID = Employees_1.EmployeeID RIGHT OUTER JOIN
                         Employees INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID LEFT OUTER JOIN
                         AttendanceAndDepartureDaily ON Users.UserID = AttendanceAndDepartureDaily.UserIDForEntry ON Users_1.UserID = AttendanceAndDepartureDaily.UserIDForExit
WHERE        (AttendanceAndDepartureDaily.EmployeeID = @EmployeeID )and
						 AttendanceAndDepartureDaily.AttendanceDate BETWEEN @StartDate AND @EndDate

	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeeAttendanceScheduleNow]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllEmployeeAttendanceScheduleNow]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

Select EmployeeID,Name,Position,Section,WorkStartTime,TimeIn ,WorkEndTime ,  CAST( 0 AS BIT) AS StatusE
From (
SELECT 
        Employees.EmployeeID,
        Persons.Name,
        Positions.Name AS Position,
        Sections.Name AS Section,
        dbo.FormatTime12Hour(Employees.WorkStartTime) AS WorkStartTime,
		 dbo.FormatTime12Hour(AttendanceAndDepartureDaily.TimeIn) AS TimeIn, 
        dbo.FormatTime12Hour(Employees.WorkEndTime) AS WorkEndTime,
        CAST(CASE WHEN AttendanceAndDepartureDaily.AttendanceAndDepartureDailyID IS NULL THEN 0 ELSE 1 END AS BIT) AS StatusE
    FROM 
        Persons
        INNER JOIN Employees ON Persons.PersonID = Employees.PersonID
        INNER JOIN Positions ON Employees.PositionID = Positions.PositionID
        INNER JOIN Sections ON Positions.SectionsID = Sections.SectionID
        LEFT OUTER JOIN AttendanceAndDepartureDaily ON Employees.EmployeeID = AttendanceAndDepartureDaily.EmployeeID
    WHERE 
        EXISTS (
            SELECT 1 
            FROM MainAttendanceAndDeparture
            WHERE 
                CAST(TodaysDate AS DATE) = CAST(GETDATE() AS DATE)
        )
		AND AttendanceAndDepartureDaily.TimeOut IS NULL
        AND Employees.IsActive = 1   
     --   AND Employees.IsYouInVacation = 0 -- because if employee get a Vacations
      --  AND CAST(Employees.WorkStartTime AS TIME(0)) < CAST(GETDATE() AS TIME(0))
		)R1
		Where StatusE = 1
    ORDER BY 
        WorkStartTime, Section, Position, Name, WorkEndTime;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeeBankAccounts]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


Create PROCEDURE [dbo].[SP_GetAllEmployeeBankAccounts]
 WITH ENCRYPTION AS
BEGIN
SELECT        BanksAccounts.AccountID, Persons.Name, BanksAccounts.AccountNumber, Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID
WHERE  BanksAccounts.IsActive = 1 AND       BanksAccounts.IsPersonalAccount = 0
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeeBankAccountsDeleted]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_GetAllEmployeeBankAccountsDeleted]
 WITH ENCRYPTION AS
BEGIN
SELECT        BanksAccounts.AccountID, Persons.Name, BanksAccounts.AccountNumber, Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID
WHERE  BanksAccounts.IsActive = 0 AND       BanksAccounts.IsPersonalAccount = 0
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployees]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllEmployees]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    
    
SELECT        Employees.EmployeeID, Persons.Name, Positions.Name AS Position, dbo.FormatNumberWithCommas(Positions.Salary) as Salary ,  Persons.PhoneNumber, Sections.Name AS Section
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID
						 where Employees.IsActive = 1
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeesByPage]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllEmployeesByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

    
SELECT        Employees.EmployeeID, Persons.Name, Positions.Name AS Position, dbo.FormatNumberWithCommas(Positions.Salary) as Salary,  Persons.PhoneNumber, Sections.Name AS Section
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID
						 where Employees.IsActive = 1
   ORDER BY dbo.Employees.EmployeeID ASC 

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeesByPosition]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllEmployeesByPosition]
   @PositionName NVARCHAR(50)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
    
SELECT       Persons.Name
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID
						 where Employees.IsActive = 1 and  Positions.Name = @PositionName;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeesBySection]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllEmployeesBySection]
   @SectionName NVARCHAR(50)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
    
SELECT       Persons.Name
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID
						 where Employees.IsActive = 1 and  Sections.Name = @SectionName;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeesInPosition]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllEmployeesInPosition]
   @PositionName NVARCHAR(50)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
   

SELECT        Persons.Name
FROM            Employees INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Positions.Name = @PositionName and Employees.IsActive = 1

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllEmployeesInWorkByPosition]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllEmployeesInWorkByPosition]
   @PositionName NVARCHAR(50)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
   
  Select Distinct Name From (
  SELECT *, 
    CASE 
	    	 WHEN EXISTS (SELECT 1 FROM VacationsRecords WHERE EmployeeID = R1.EmployeeID and ActualReturnDate is not null) THEN 1
        WHEN EXISTS (SELECT 1 FROM VacationsRecords WHERE EmployeeID = R1.EmployeeID) THEN 0

		ELSE 2
		END AS Result
FROM (
    SELECT        
        Persons.Name, 
     
        Employees.EmployeeID
    FROM            
        Employees 
    INNER JOIN 
        Persons ON Employees.PersonID = Persons.PersonID 
    LEFT OUTER JOIN 
        VacationsRecords ON Employees.EmployeeID = VacationsRecords.EmployeeID 
    LEFT OUTER JOIN 
        Positions ON Employees.PositionID = Positions.PositionID
    WHERE 
        Employees.IsActive = 1  And Employees.IsYouInVacation = 0
        AND Positions.Name = @PositionName
)R1
)R2
Where Result != 0

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllExpense]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllExpense]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
SELECT        Expenses.ExpenseID, Expenses.Name, dbo.FormatNumberWithCommas(SUM(ExpensesCustody.Amount)) AS Amount, Sections.Name AS Section, CAST(0 AS bit) AS 'Select'
FROM            Sections RIGHT OUTER JOIN
                         Expenses ON Sections.SectionID = Expenses.SectionID LEFT OUTER JOIN
                         ExpensesCustody ON Expenses.ExpenseID = ExpensesCustody.ExpenseID
--WHERE        (YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE()))
GROUP BY Expenses.ExpenseID, Expenses.Name, Sections.Name
ORDER BY Amount

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllExpenseInThisYear]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllExpenseInThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
SELECT        Expenses.ExpenseID, Expenses.Name, dbo.FormatNumberWithCommas(SUM(ExpensesCustody.Amount)) AS Amount, Sections.Name AS Section, CAST(0 AS bit) AS 'Select'
FROM            Sections RIGHT OUTER JOIN
                         Expenses ON Sections.SectionID = Expenses.SectionID LEFT OUTER JOIN
                         ExpensesCustody ON Expenses.ExpenseID = ExpensesCustody.ExpenseID
WHERE        (YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE()))
GROUP BY Expenses.ExpenseID, Expenses.Name, Sections.Name
ORDER BY Amount

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllExpensesCustodyBySection]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllExpensesCustodyBySection]
  @SectionID tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        ExpensesCustody.ExpensesCustodyID, Expenses.Name as ExpensesName, dbo.FormatNumberWithCommas(ExpensesCustody.Amount) as Amount ,
 dbo.GetArabicDate(ExpensesCustody.DateOfOperation) as DateOfOperation,Persons.Name AS UserName, ExpensesCustody.Notes
FROM            Users INNER JOIN
                         ExpensesCustody INNER JOIN
                         Expenses ON ExpensesCustody.ExpenseID = Expenses.ExpenseID ON Users.UserID = ExpensesCustody.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Expenses.SectionID = @SectionID
						 order by  ExpensesCustody.DateOfOperation desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllExpensesCustodyBySectionInThisYear]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllExpensesCustodyBySectionInThisYear]
  @SectionID tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        ExpensesCustody.ExpensesCustodyID, Expenses.Name as ExpensesName, dbo.FormatNumberWithCommas(ExpensesCustody.Amount) as Amount ,
 dbo.GetArabicDate(ExpensesCustody.DateOfOperation) as DateOfOperation,Persons.Name AS UserName, ExpensesCustody.Notes
FROM            Users INNER JOIN
                         ExpensesCustody INNER JOIN
                         Expenses ON ExpensesCustody.ExpenseID = Expenses.ExpenseID ON Users.UserID = ExpensesCustody.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Expenses.SectionID = @SectionID and  YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE())
						 order by  ExpensesCustody.DateOfOperation desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllExpiredGoods]    Script Date: 10/30/2025 9:54:04 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllExpiredGoods]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        Products.ProductID, Products.Name AS ProductName, MeasuringUnit.MeasuringUnit, PurchaseInvoice.RemainingQuantity,
TerminalValue = dbo.FormatNumberWithCommas( PurchaseInvoice.UnitPrice *  PurchaseInvoice.RemainingQuantity), dbo.GetArabicDate( PurchaseInvoice.EndDate) as EndDate,

Items.Name as  Item , Sections.Name	as Section, WareHouse.Name AS WareHouse, 
                         PurchaseInvoice.OrderID ,PurchaseInvoice.purchasesInvoiceID
FROM            Sections INNER JOIN
                         Items ON Sections.SectionID = Items.SectionID INNER JOIN
                         PurchaseInvoice INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID ON Items.ItemID = Products.ItemID
WHERE        (PurchaseInvoice.RemainingQuantity <> 0) AND (PurchaseInvoice.EndDate < GETDATE())
ORDER BY PurchaseInvoice.EndDate, ProductName


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllFinancialCustody]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllFinancialCustody]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        FinancialCustody.CustodyID, FinancialCustody.Amount, FinancialCustody.RemainingAmount, Persons.Name,  Positions.Name AS Position , dbo.GetArabicDate(FinancialCustody.CustodyDate) AS Expr2, Persons_1.Name AS Expr1, FinancialCustody.Notes
                       
FROM            FinancialCustody INNER JOIN
                         Users ON FinancialCustody.UserID = Users.UserID INNER JOIN
                         Employees ON FinancialCustody.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Employees AS Employees_1 ON Users.EmployeeID = Employees_1.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees_1.PersonID = Persons_1.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID
WHERE        (FinancialCustody.RemainingAmount <> 0)
ORDER BY FinancialCustody.CustodyDate DESC
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllGoodsAreAvailableForReturn]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllGoodsAreAvailableForReturn]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 


SELECT        PurchaseInvoice.OrderID, Persons.Name AS SupplierName, Products.Name AS ProductName, dbo.FormatNumberWithCommas(PurchaseInvoice.Amount) as Amount,
MeasuringUnit.MeasuringUnit,
										                      

dbo.FormatNumberWithCommas((Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(PurchaseInvoice.ProductID, (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = Products.ProductID order by RankSize desc        ) , (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit	Where MeasuringUnit.MeasuringUnitID = PurchaseInvoice.MeasuringUnitID) 
						  , PurchaseInvoice.RemainingQuantity ))) as RemainingQuantity

,

                         dbo.GetArabicDate(Orders.ActualReceiptDate) AS ActualReceiptDate,
						 dbo.GetArabicDate(PurchaseInvoice.ProductionDate) AS ProductionDate,
						 dbo.GetArabicDate(PurchaseInvoice.EndDate) AS EndDate, WareHouse.Name as WareHouse
,dbo.FormatNumberWithCommas(PurchaseInvoice.UnitPrice) as UnitPrice
FROM            PurchaseInvoice INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID
WHERE   (PurchaseInvoice.RemainingQuantity > 0) and Orders.ReceivingStatus = 1
ORDER BY Orders.ActualReceiptDate DESC, SupplierName, PurchaseInvoice.OrderID DESC, ProductName

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllGoodsAreAvailableForReturnForSuupplier]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllGoodsAreAvailableForReturnForSuupplier]
@SupplierID  smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        PurchaseInvoice.OrderID, Persons.Name AS SupplierName, Products.Name AS ProductName, dbo.FormatNumberWithCommas(PurchaseInvoice.Amount) AS Amount, MeasuringUnit.MeasuringUnit,

dbo.FormatNumberWithCommas((Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(PurchaseInvoice.ProductID, (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = Products.ProductID order by RankSize desc        ) , (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit	Where MeasuringUnit.MeasuringUnitID = PurchaseInvoice.MeasuringUnitID) 
						  , PurchaseInvoice.RemainingQuantity ))) as RemainingQuantity


, null ,
                         dbo.GetArabicDate(Orders.ActualReceiptDate) AS ActualReceiptDate, dbo.GetArabicDate(PurchaseInvoice.ProductionDate) AS ProductionDate, dbo.GetArabicDate(PurchaseInvoice.EndDate) AS EndDate, WareHouse.Name as WareHouse
,PurchaseInvoice.purchasesInvoiceID,dbo.FormatNumberWithCommas(PurchaseInvoice.UnitPrice) as UnitPrice
FROM            PurchaseInvoice INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID
WHERE Suppliers.SupplierID = @SupplierID
and   (PurchaseInvoice.RemainingQuantity > 0)and Orders.ReceivingStatus = 1
ORDER BY Orders.ActualReceiptDate DESC, SupplierName, PurchaseInvoice.OrderID DESC, ProductName


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryDamagedGoodsForProducts]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistoryDamagedGoodsForProducts]
@ProductID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
SELECT        DamagedGoods.Quantity,  MeasuringUnit.MeasuringUnit,  DamagedType.Name ,dbo.GetArabicDate(DamagedGoods.DateOfDamage) AS DateOfDamage, Persons.Name AS UserName, DamagedGoods.Note
FROM            DamagedGoods INNER JOIN
                         DamagedType ON DamagedGoods.DamagedTypeID = DamagedType.DamagedTypeID INNER JOIN
                         Products ON DamagedGoods.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON DamagedGoods.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         Users ON DamagedGoods.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where DamagedGoods.ProductID = @ProductID
						 order by DamagedGoods.DateOfDamage desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryDamagedGoodsForProductsInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllHistoryDamagedGoodsForProductsInThisYear]
@ProductID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
SELECT        DamagedGoods.Quantity,  MeasuringUnit.MeasuringUnit,  DamagedType.Name ,dbo.GetArabicDate(DamagedGoods.DateOfDamage) AS DateOfDamage, Persons.Name AS UserName, DamagedGoods.Note
FROM            DamagedGoods INNER JOIN
                         DamagedType ON DamagedGoods.DamagedTypeID = DamagedType.DamagedTypeID INNER JOIN
                         Products ON DamagedGoods.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON DamagedGoods.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         Users ON DamagedGoods.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where DamagedGoods.ProductID = @ProductID and  YEAR(DamagedGoods.DateOfDamage) = YEAR(GETDATE()) 
						 order by DamagedGoods.DateOfDamage desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryExpenseByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistoryExpenseByID]
@ExpenseID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT        ExpensesCustody.ExpensesCustodyID, Expenses.Name, dbo.FormatNumberWithCommas(ExpensesCustody.Amount) as Amount , dbo.GetArabicDate(ExpensesCustody.DateOfOperation) as DateOfOperation , Persons.Name AS EmployyeeName ,ExpensesCustody.Notes
FROM            ExpensesCustody INNER JOIN
                         Expenses ON ExpensesCustody.ExpenseID = Expenses.ExpenseID INNER JOIN
                         Users ON ExpensesCustody.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Expenses.ExpenseID = @ExpenseID
						 order by ExpensesCustody.DateOfOperation desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryExpenseByIDInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetAllHistoryExpenseByIDInThisYear]
@ExpenseID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT        ExpensesCustody.ExpensesCustodyID, Expenses.Name, dbo.FormatNumberWithCommas(ExpensesCustody.Amount) as Amount , dbo.GetArabicDate(ExpensesCustody.DateOfOperation) as DateOfOperation , Persons.Name AS EmployyeeName ,ExpensesCustody.Notes
FROM            ExpensesCustody INNER JOIN
                         Expenses ON ExpensesCustody.ExpenseID = Expenses.ExpenseID INNER JOIN
                         Users ON ExpensesCustody.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Expenses.ExpenseID = @ExpenseID and YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE()) 
						 order by ExpensesCustody.DateOfOperation desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryGoodsTransferBetweenWareHouses]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistoryGoodsTransferBetweenWareHouses]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

 SELECT   GoodsTransferBetweenWareHouses.GoodsTransferID, WareHouse_1.Name as SourceWarehouse, 
 WareHouse.Name AS  ToWarehouse, dbo.GetArabicDateWithHour(GoodsTransferBetweenWareHouses.TransferDate) as TransferDate, Persons.Name AS EmployeeName
FROM            GoodsTransferBetweenWareHouses INNER JOIN
                         WareHouse ON GoodsTransferBetweenWareHouses.ToWarehouseID = WareHouse.WareHouseID INNER JOIN
                         WareHouse AS WareHouse_1 ON GoodsTransferBetweenWareHouses.SourceWarehouseID = WareHouse_1.WareHouseID INNER JOIN
                         Users ON GoodsTransferBetweenWareHouses.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 order by GoodsTransferBetweenWareHouses.TransferDate desc
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryGoodsTransferBetweenWareHousesByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistoryGoodsTransferBetweenWareHousesByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;


 SELECT   GoodsTransferBetweenWareHouses.GoodsTransferID,  WareHouse_1.Name as SourceWarehouse, 
 WareHouse.Name AS  ToWarehouse,dbo.GetArabicDateWithHour(GoodsTransferBetweenWareHouses.TransferDate) as TransferDate, Persons.Name AS EmployeeName
FROM            GoodsTransferBetweenWareHouses INNER JOIN
                         WareHouse ON GoodsTransferBetweenWareHouses.ToWarehouseID = WareHouse.WareHouseID INNER JOIN
                         WareHouse AS WareHouse_1 ON GoodsTransferBetweenWareHouses.SourceWarehouseID = WareHouse_1.WareHouseID INNER JOIN
                         Users ON GoodsTransferBetweenWareHouses.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 order by GoodsTransferBetweenWareHouses.TransferDate desc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryOrdersBySupplierID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistoryOrdersBySupplierID]
 @SupplierID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    
SELECT        Orders.OrderID, Orders.ProcessName, Orders.TotalPrice, dbo.GetArabicDate(Orders.ActualReceiptDate) AS Expr2, WareHouse.Name as WareHouse, Persons.Name AS Expr1, Persons_1.Name AS UserName
FROM            Orders INNER JOIN
                         Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Orders.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID
						 Where Orders.SupplierID  = @SupplierID  and Orders.ReceivingStatus = 1 -- Supplier
						 Order By Orders.ActualReceiptDate desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistoryOrdersBySupplierIDInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistoryOrdersBySupplierIDInThisYear]
 @SupplierID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    

SELECT        Orders.OrderID, Orders.ProcessName, Orders.TotalPrice, dbo.GetArabicDate(Orders.ActualReceiptDate) AS Expr2, WareHouse.Name as WareHouse, Persons.Name AS Expr1, Persons_1.Name AS UserName
FROM            Orders INNER JOIN
                         Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Orders.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID
						 Where Orders.SupplierID  = @SupplierID  and Orders.ReceivingStatus = 1  and  YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())-- Supplier
						 Order By Orders.ActualReceiptDate desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesBetwwenDate]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesBetwwenDate]
    @SaleType tinyint,
	@FromDate Date,
	@ToDate Date
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                        Persons.Name 
FROM            Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID RIGHT OUTER JOIN
                         SalesInvoice INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID ON SalesInvoice.SaleID = Sales.SaleID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Employees.EmployeeID = Users.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SaleType = @SaleType  AND (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)   and CAST(Sales.SaleDate AS DATE) BETWEEN @FromDate AND @ToDate
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesBetwwenDateForReturnGoods]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesBetwwenDateForReturnGoods]
    @SaleType tinyint,
	@FromDate Date,
	@ToDate Date
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                        Persons.Name 
FROM            Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID RIGHT OUTER JOIN
                         SalesInvoice INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID ON SalesInvoice.SaleID = Sales.SaleID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Employees.EmployeeID = Users.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SaleType = @SaleType  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and  Sales.SaleDate   >= DATEADD(DAY, - (select DefaultValue From Settings Where SettingID = 1), GETDATE())  AND CAST(Sales.SaleDate AS DATE) BETWEEN @FromDate AND @ToDate
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesBetwwenDateForReturnSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesBetwwenDateForReturnSales]
    @SaleType tinyint,
	@FromDate Date,
	@ToDate Date
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message



SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, dbo.GetArabicDate(Sales.CancleDate) AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, Persons_2.Name, 
                         Persons.Name AS Expr1
FROM            Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID INNER JOIN
                         Users AS Users_1 ON Sales.UserIDCancled = Users_1.UserID INNER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users_1.EmployeeID = Employees.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_2 INNER JOIN
                         Employees AS Employees_1 ON Persons_2.PersonID = Employees_1.PersonID ON Users.EmployeeID = Employees_1.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SaleType = @SaleType  and (Sales.ReceivingStatus = 0) and  CAST(Sales.CancleDate AS DATE) BETWEEN @FromDate AND @ToDate
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesByClientID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesByClientID]
 @ClientID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    
SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where Clients.ClientID  = @ClientID and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  -- Clients
						 Order By Sales.SaleDate desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesByClientIDInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesByClientIDInThisYear]
 @ClientID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    
SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where Clients.ClientID  = @ClientID and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  and  YEAR(Sales.SaleDate) = YEAR(GETDATE())  -- Clients
						 Order By Sales.SaleDate desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesForBookSale]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesForBookSale]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
WHERE        (Sales.SaleType = 2) and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) 
ORDER BY SaleDate DESC

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesForBookSaleByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesForBookSaleByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;
	SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = 2  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) -- BookSale
						 Order By Sales.SaleDate desc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesForClients]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesForClients]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    
SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = 1  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) -- Clients
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesForClientsByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesForClientsByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;
SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = 1  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) -- BookSale
						 Order By Sales.SaleDate desc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesForQuickSale]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesForQuickSale]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID RIGHT OUTER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = 3 and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) -- - Sell ​​now 
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesForQuickSaleByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesForQuickSaleByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

	SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID RIGHT OUTER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = 3 and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) -- - Sell ​​now 
						 Order By Sales.SaleDate desc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesWithForReturnGoods]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesWithForReturnGoods]
 @SaleType tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID RIGHT OUTER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = @SaleType  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and   Sales.SaleDate   >= DATEADD(DAY, - (select DefaultValue From Settings Where SettingID = 1), GETDATE())
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesWithForReturnGoodsByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesWithForReturnGoodsByPage]
    @SaleType tinyint,
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

	SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, FORMAT(Sales.SaleDate, 'HH:mm') AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, 
                         Persons.Name
FROM            Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID RIGHT OUTER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID ON Clients.ClientID = Sales.ClientID LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users.EmployeeID = Employees.EmployeeID
						 Where SaleType = @SaleType and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and Sales.SaleDate   >= DATEADD(DAY, - (select DefaultValue From Settings Where SettingID = 1), GETDATE())
						 Order By Sales.SaleDate desc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesWithForReturnSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesWithForReturnSales]
 @SaleType tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate,  dbo.GetArabicDate(Sales.CancleDate) AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, Persons_2.Name, 
                         Persons.Name AS Expr1
FROM            Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID INNER JOIN
                         Users AS Users_1 ON Sales.UserIDCancled = Users_1.UserID INNER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users_1.EmployeeID = Employees.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_2 INNER JOIN
                         Employees AS Employees_1 ON Persons_2.PersonID = Employees_1.PersonID ON Users.EmployeeID = Employees_1.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SaleType = @SaleType  and (Sales.ReceivingStatus = 0) and   Sales.SaleDate   >= DATEADD(DAY, - (select DefaultValue From Settings Where SettingID = 1), GETDATE())
						 Order By Sales.SaleDate desc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllHistorySalesWithForReturnSalesByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllHistorySalesWithForReturnSalesByPage]
    @SaleType tinyint,
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

SELECT        Sales.SaleID, Sales.ProcessName, Sales.TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, dbo.GetArabicDate(Sales.CancleDate) AS SaleTime, WareHouse.Name AS WareHouse, Persons_1.Name AS ClientName, Persons_2.Name, 
                         Persons.Name AS Expr1
FROM            Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Sales.UserID = Users.UserID INNER JOIN
                         Users AS Users_1 ON Sales.UserIDCancled = Users_1.UserID INNER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID ON Users_1.EmployeeID = Employees.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_2 INNER JOIN
                         Employees AS Employees_1 ON Persons_2.PersonID = Employees_1.PersonID ON Users.EmployeeID = Employees_1.EmployeeID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SaleType = @SaleType  and (Sales.ReceivingStatus = 0) and   Sales.SaleDate   >= DATEADD(DAY, - (select DefaultValue From Settings Where SettingID = 1), GETDATE())
						 Order By Sales.SaleDate desc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllInsufficientProducts]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllInsufficientProducts]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        Products.ProductID, Products.Name, Products.Amount, Products.MinimumAmount, Insufficient = Products.MinimumAmount - Products.Amount , MeasuringUnit.MeasuringUnit, Items.Name AS Item, WareHouse.Name AS WareHouse
FROM            MeasuringUnit INNER JOIN
                         Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 1) AND (Units.DefaultUnit = 1) and Products.Amount < Products.MinimumAmount 
						 Order by name asc
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllInvoiceSaleByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllInvoiceSaleByID]
    @SaleID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message




SELECT        Products.Name, MeasuringUnit.MeasuringUnit, SalesInvoice.Amount, SalesInvoice.UnitPrice, SalesInvoice.TotalPrice
FROM            SalesInvoice INNER JOIN
                         Products ON SalesInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 Where SaleID  = @SaleID and SalesInvoice.IsActive = 1

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllInvoiceSaleByIDAndNumberInvoiceSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetAllInvoiceSaleByIDAndNumberInvoiceSales]
@SaleID int,
@NumberInvoiceSales tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        Products.Name, MeasuringUnit.MeasuringUnit, SalesInvoice.Amount, SalesInvoice.UnitPrice, SalesInvoice.TotalPrice
FROM            SalesInvoice INNER JOIN
                         Products ON SalesInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 Where SaleID  = @SaleID and InvoiceNumber = @NumberInvoiceSales

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllInvoiceTransferBetweenWareHousesByTransferID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllInvoiceTransferBetweenWareHousesByTransferID]

      @GoodsTransferID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
SELECT        Products.Name, GoodsTransferBetweenWareHousesInvoice.Quantity, MeasuringUnit.MeasuringUnit,dbo.GetArabicDate(PurchaseInvoice.ProductionDate) as ProductionDate ,dbo.GetArabicDate( PurchaseInvoice.EndDate) as EndDate, GoodsTransferBetweenWareHousesInvoice.Note
FROM            GoodsTransferBetweenWareHousesInvoice INNER JOIN
                         Products ON GoodsTransferBetweenWareHousesInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON GoodsTransferBetweenWareHousesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID AND MeasuringUnit.MeasuringUnitID = PurchaseInvoice.MeasuringUnitID
						 Where GoodsTransferBetweenWareHousesInvoice.GoodsTransferID = @GoodsTransferID

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemNameBySections]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_GetAllItemNameBySections]

   @SectionName NVARCHAR(50) 
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    SELECT        Items.Name
FROM            Items INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID

Where Sections.Name = @SectionName

GROUP BY Items.Name

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemOrders]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllItemOrders]
  @ItemID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT        Orders.OrderID, Orders.ProcessName, Persons_1.Name AS SupplierName, dbo.FormatNumberWithCommas(Orders.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Orders.ActualReceiptDate) AS ActualReceiptDate, 
                         WareHouse.Name AS WareHouse, Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Orders ON Users.UserID = Orders.UserID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID ON Items.ItemID = Products.ItemID ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID AND Orders.OrderID = PurchaseInvoice.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons AS Persons_1 ON Suppliers.PersonID = Persons_1.PersonID
						 Where    Orders.ReceivingStatus = 1  and Items.ItemID =  @ItemID
						 order by ActualReceiptDate desc


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemOrdersInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllItemOrdersInThisYear]
  @ItemID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT        Orders.OrderID, Orders.ProcessName, Persons_1.Name AS SupplierName, dbo.FormatNumberWithCommas(Orders.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Orders.ActualReceiptDate) AS ActualReceiptDate, 
                         WareHouse.Name AS WareHouse, Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Orders ON Users.UserID = Orders.UserID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID ON Items.ItemID = Products.ItemID ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID AND Orders.OrderID = PurchaseInvoice.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons AS Persons_1 ON Suppliers.PersonID = Persons_1.PersonID
						 Where   YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())  and Orders.ReceivingStatus = 1  and Items.ItemID =  @ItemID
						 order by ActualReceiptDate desc


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItems]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
	CREATE PROCEDURE [dbo].[SP_GetAllItems]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    


SELECT        Items.ItemID, Items.Name, COUNT(Products.Name) AS Total, Sections.Name AS SectionName, Items.Note
FROM            Items INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID LEFT OUTER JOIN
                         Products ON Items.ItemID = Products.ItemID
GROUP BY Items.ItemID, Items.Name, Sections.Name, Items.Note

	Order by count(*) DESC
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllItemSales]
  @ItemID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	select * from (
SELECT DISTINCT 
                         Sales.SaleID, Sales.ProcessName, Persons_1.Name AS ClientName, dbo.FormatNumberWithCommas(Sales.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, WareHouse.Name AS WareHouse, 
                         Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         SalesInvoice ON Products.ProductID = SalesInvoice.ProductID ON Items.ItemID = Products.ItemID INNER JOIN
                         Sales ON WareHouse.WareHouseID = Sales.WareHouseID AND SalesInvoice.SaleID = Sales.SaleID ON Users.UserID = Sales.UserID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SalesInvoice.IsActive = 1  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and  Items.ItemID =  @ItemID
						 )R1
						 order by SaleDate desc


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemSalesInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllItemSalesInThisYear]
  @ItemID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	select * from (
SELECT DISTINCT 
                         Sales.SaleID, Sales.ProcessName, Persons_1.Name AS ClientName, dbo.FormatNumberWithCommas(Sales.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, WareHouse.Name AS WareHouse, 
                         Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         SalesInvoice ON Products.ProductID = SalesInvoice.ProductID ON Items.ItemID = Products.ItemID INNER JOIN
                         Sales ON WareHouse.WareHouseID = Sales.WareHouseID AND SalesInvoice.SaleID = Sales.SaleID ON Users.UserID = Sales.UserID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where   YEAR(Sales.SaleDate) = YEAR(GETDATE()) and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and  SalesInvoice.IsActive = 1  and Items.ItemID =  @ItemID 
						 )R1
						 order by SaleDate desc


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemsByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllItemsByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

   
SELECT        Items.ItemID, Items.Name, COUNT(Products.Name) AS Total, Sections.Name AS SectionName, Items.Note
FROM            Items INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID LEFT OUTER JOIN
                         Products ON Items.ItemID = Products.ItemID
GROUP BY Items.ItemID, Items.Name, Sections.Name, Items.Note

	Order by count(*) DESC

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemsStatistics]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllItemsStatistics]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

	SELECT 
    ItemID,
    Name,
    FORMAT(PurchaseCosts, 'N2') AS PurchaseCosts,
    FORMAT(ISNULL(InventoryCost, 0), 'N2') AS InventoryCost,
    FORMAT(ISNULL(CostOfTheDamaged, 0), 'N2') AS CostOfTheDamaged,		
		    dbo.FormatNumberWithCommas(dbo.fn_GetPriceCostByItemID(ItemID,0) ) AS CostOfSales,
    FORMAT(ISNULL(TotalRevenues, 0), 'N2') AS TotalRevenues,
   NetProfit = FORMAT(
        (
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostByItemID(ItemID,0) )  AS DECIMAL(12, 2)) - CostOfTheDamaged
        ), 'N0'
    ),
     ProfitRatio = CONCAT(
        ISNULL(
            CAST(
                (
                    ((
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostByItemID(ItemID,0) )  AS DECIMAL(12, 2)) - CostOfTheDamaged
        ))
                    / NULLIF(CAST( (dbo.fn_GetPriceCostByItemID( ItemID,0) ) AS DECIMAL(12, 2)), 0) * 100
                ) AS DECIMAL(5, 0)
            ), 0
        ), '%'
    )
FROM (
SELECT    
    Item_1.ItemID, 
    Item_1.Name,
    ISNULL(
        (SELECT SUM(PurchaseInvoice.TotalPrice)
         FROM Items 
         INNER JOIN Products ON Items.ItemID = Products.ItemID 
         INNER JOIN PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID 
         INNER JOIN Orders ON PurchaseInvoice.OrderID = Orders.OrderID
         WHERE Orders.ReceivingStatus = 1 
           AND Items.ItemID = Item_1.ItemID
        ), 0) AS PurchaseCosts,
    ISNULL(dbo.fn_GetInventoryValueOfTheItem(Item_1.ItemID), 0) AS InventoryCost,
    ISNULL(dbo.fn_GetTheCostOfTheDamagedInTheItem(Item_1.ItemID, 0), 0) AS CostOfTheDamaged,
    ISNULL(dbo.fn_GetItemSales(Item_1.ItemID, 0), 0) AS TotalRevenues
FROM 
    Items AS Item_1

) R1 
ORDER BY 
    CAST(REPLACE(R1.TotalRevenues, ',', '') AS DECIMAL(12, 2)) DESC,   Name asc

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllItemsStatisticsInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllItemsStatisticsInThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

	SELECT 
    ItemID,
    Name,
    FORMAT(PurchaseCosts, 'N2') AS PurchaseCosts,
    FORMAT(ISNULL(InventoryCost, 0), 'N2') AS InventoryCost,
	    FORMAT(ISNULL(CostOfTheDamaged, 0), 'N2') AS CostOfTheDamaged,
		    dbo.FormatNumberWithCommas(dbo.fn_GetPriceCostByItemID(ItemID,1) ) AS CostOfSales,
    FORMAT(ISNULL(TotalRevenues, 0), 'N2') AS TotalRevenues,
  NetProfit = FORMAT(
        (
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostByItemID(ItemID,1) )  AS DECIMAL(12, 2)) - CostOfTheDamaged
        ), 'N0'
    ),
   ProfitRatio = CONCAT(
        ISNULL(
            CAST(
                (
                    ((
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostByItemID(ItemID,1) )  AS DECIMAL(12, 2)) - CostOfTheDamaged
        ))
                    / NULLIF(CAST( (dbo.fn_GetPriceCostByItemID( ItemID,1) ) AS DECIMAL(12, 2)), 0) * 100
                ) AS DECIMAL(5, 0)
            ), 0
        ), '%'
    )
FROM (
  SELECT    
    Item_1.ItemID,
    Item_1.Name,
    ISNULL(
        (SELECT SUM(PurchaseInvoice.TotalPrice)
         FROM Items 
         INNER JOIN Products ON Items.ItemID = Products.ItemID 
         INNER JOIN PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID 
         INNER JOIN Orders ON PurchaseInvoice.OrderID = Orders.OrderID
         WHERE Orders.ReceivingStatus = 1 
           AND Items.ItemID = Item_1.ItemID 
           AND YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())
        ), 0) AS PurchaseCosts,
    ISNULL(dbo.fn_GetInventoryValueOfTheItem(Item_1.ItemID), 0) AS InventoryCost,
    ISNULL(dbo.fn_GetTheCostOfTheDamagedInTheItem(Item_1.ItemID, 1), 0) AS CostOfTheDamaged,
    ISNULL(dbo.fn_GetItemSales(Item_1.ItemID, 1), 0) AS TotalRevenues
FROM 
    Items AS Item_1

) R1 
ORDER BY 
    CAST(REPLACE(R1.TotalRevenues, ',', '') AS DECIMAL(12, 2)) DESC,   Name asc


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllListOfProductDetailsExpiryDate]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllListOfProductDetailsExpiryDate]
     @ProductName nvarchar(150), 
     @WareHouse  nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        PurchaseInvoice.purchasesInvoiceID, Products.Name,

dbo.FormatNumberWithCommasChar( (Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products.ProductID,  (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID =Products.ProductID order by RankSize desc        ),  (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit Where  MeasuringUnit.MeasuringUnitID = PurchaseInvoice.MeasuringUnitID) 
  , PurchaseInvoice.RemainingQuantity)))
  AS RemainingQuantity



, MeasuringUnit.MeasuringUnit, dbo.GetArabicDate(Orders.ActualReceiptDate) AS ActualReceiptDate, 
                         dbo.GetArabicDate(PurchaseInvoice.ProductionDate) AS ProductionDate, dbo.GetArabicDate(PurchaseInvoice.EndDate) AS EndDate, dbo.GetDateDifference(GETDATE(), PurchaseInvoice.EndDate) AS ReminangDate
FROM            PurchaseInvoice INNER JOIN
                         Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
						 Where  WareHouse.Name = @WareHouse and Products.Name = @ProductName and  Orders.ReceivingStatus = 1 and PurchaseInvoice.RemainingQuantity > 0
					ORDER BY  
    DATEDIFF(DAY,GETDATE(), PurchaseInvoice.EndDate );

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllMeasuringUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllMeasuringUnit]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	
Select  MeasuringUnit From MeasuringUnit

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllMeasuringUnitForProductbyProductName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllMeasuringUnitForProductbyProductName]
   @ProductName NVARCHAR(150)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
	select MeasuringUnit From(SELECT DISTINCT MeasuringUnit.MeasuringUnit, Units.RankSize
FROM            Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
Where Products.Name = @ProductName 

)R1
order by RankSize asc


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllMeasuringUnitForProductByProductNameANDWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllMeasuringUnitForProductByProductNameANDWareHouse]
   @ProductName NVARCHAR(150),
   	@WareHouse  nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
	select MeasuringUnit From(SELECT DISTINCT MeasuringUnit.MeasuringUnit, Units.RankSize
FROM            Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
Where Products.Name = @ProductName and WareHouse.Name = @WareHouse

)R1
order by RankSize asc


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllMovementsOfGoodsSoldBySaleID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllMovementsOfGoodsSoldBySaleID]
@SaleID int ,
@ProductName nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT        PurchaseInvoice.purchasesInvoiceID, Products.Name,
dbo.FormatNumberWithCommas(
(Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products.ProductID,  (SELECT    MeasuringUnit.MeasuringUnit FROM  MeasuringUnit as MUnit Where MUnit.MeasuringUnitID =MeasuringUnit.MeasuringUnitID ),
(SELECT    MeasuringUnit.MeasuringUnit FROM  MeasuringUnit Where MeasuringUnit.MeasuringUnitID = SalesInvoice.MeasuringUnitID ) 
  , MovementsOfGoodsSold.Quantity))) as Quantity ,

MeasuringUnit_1.MeasuringUnit, dbo.GetArabicDate(Sales.SaleDate) AS Expr1, 
                         dbo.GetArabicDate(PurchaseInvoice.ProductionDate) AS Expr2, dbo.GetArabicDate(PurchaseInvoice.EndDate) AS Expr3
						 ,
dbo.FormatNumberWithCommas(
(Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products.ProductID,  (SELECT    MeasuringUnit.MeasuringUnit FROM  MeasuringUnit as MUnit Where MUnit.MeasuringUnitID =MeasuringUnit.MeasuringUnitID ),
(SELECT    MeasuringUnit.MeasuringUnit FROM  MeasuringUnit Where MeasuringUnit.MeasuringUnitID = SalesInvoice.MeasuringUnitID ) 
  , MovementsOfGoodsSold.Quantity))) as ex 
FROM            MeasuringUnit AS MeasuringUnit_1 INNER JOIN
                         SalesInvoice ON MeasuringUnit_1.MeasuringUnitID = SalesInvoice.MeasuringUnitID INNER JOIN
                         MovementsOfGoodsSold INNER JOIN
                         MeasuringUnit ON MovementsOfGoodsSold.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         PurchaseInvoice ON MovementsOfGoodsSold.PurchaseInvoiceID = PurchaseInvoice.purchasesInvoiceID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         Sales ON MovementsOfGoodsSold.SaleID = Sales.SaleID ON SalesInvoice.ProductID = Products.ProductID AND SalesInvoice.SaleID = Sales.SaleID
					Where MovementsOfGoodsSold.SaleID =	 @SaleID and MovementsOfGoodsSold.Quantity > 0 and  (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and  SalesInvoice.IsActive= 1 and   Products.Name = @ProductName

END

 
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllMyPersonalBankAccounts]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllMyPersonalBankAccounts]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        BanksAccounts.AccountID, Persons.Name, dbo.FormatNumberWithCommas	( BanksAccounts.Balance) as Balance, BanksAccounts.AccountNumber,Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID
					 Where BanksAccounts.IsActive = 1 AND BanksAccounts.IsPersonalAccount = 1 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllMyPersonalBankAccountsDeleted]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllMyPersonalBankAccountsDeleted]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        BanksAccounts.AccountID, Persons.Name,  dbo.FormatNumberWithCommas	( BanksAccounts.Balance) as Balance, BanksAccounts.AccountNumber,Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID
					 Where BanksAccounts.IsActive = 0 AND BanksAccounts.IsPersonalAccount = 1 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllNameBanks]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_GetAllNameBanks]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
SELECT        Name
FROM            Banks
						 order by Banks.Name
						 
						 end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllNameBanksWithID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetAllNameBanksWithID]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
	
SELECT    Banks.BankID ,    Name
FROM            Banks
						 order by Banks.Name
						 
						 end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllNameClients]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllNameClients]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    SELECT        Clients.ClientID, Persons.Name
FROM            Persons INNER JOIN
                         Clients ON Persons.PersonID = Clients.PersonID
						 Where Clients.IsActive = 1
ORDER BY Persons.Name
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllNameEmpployees]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_GetAllNameEmpployees]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    

SELECT    Employees.EmployeeID,    Persons.Name
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID
						 Where Employees.IsActive = 1
         Order BY  Persons.Name
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllNameSuppliers]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_GetAllNameSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	
	SELECT        Suppliers.SupplierID, Persons.Name
FROM            Persons INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID
						 Where Suppliers.IsActive = 1
ORDER BY Persons.Name
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllOrderCancledByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllOrderCancledByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

SELECT        Orders.OrderID, Orders.ProcessName, dbo.FormatNumberWithCommas(Orders.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Orders.DateOfOrder) AS DateOfOrder, dbo.GetArabicDate(Orders.ExpectedDeliveryDate) 
                         AS ExpectedDeliveryDate, Persons.Name, WareHouse.Name AS WareHouse, 
                         Persons_1.Name AS UserName
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Orders.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID
	 Where Orders.ReceivingStatus = 0
	 Order By   Orders.OrderID DESC

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllOrderExecutedByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllOrderExecutedByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

SELECT        Orders.OrderID, Orders.ProcessName, dbo.FormatNumberWithCommas(Orders.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Orders.DateOfOrder) AS DateOfOrder, dbo.GetArabicDate(Orders.ExpectedDeliveryDate) 
                         AS ExpectedDeliveryDate, Persons.Name, WareHouse.Name AS WareHouse, 
                         Persons_1.Name AS UserName
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Orders.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID
	 Where Orders.ReceivingStatus = 1 and Orders.ActualReceiptDate is not null
	 Order By   Orders.OrderID DESC

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllOrderRequested]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllOrderRequested]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
SELECT        Orders.OrderID, Orders.ProcessName, dbo.FormatNumberWithCommas(Orders.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Orders.DateOfOrder) AS DateOfOrder, dbo.GetArabicDate(Orders.ExpectedDeliveryDate) 
                         AS ExpectedDeliveryDate, Persons.Name, WareHouse.Name AS WareHouse, CASE WHEN Orders.PaymentMethodID IS NOT NULL THEN 'تم التسوية' ELSE 'قيد الانتظار' END AS PaymentMethodNullCheck, 
                         Persons_1.Name AS UserName
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Users ON Orders.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID
WHERE        (Orders.ReceivingStatus IS NULL) AND (Orders.ActualReceiptDate IS NULL)
ORDER BY Orders.ExpectedDeliveryDate desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllOrdersByUserIDInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllOrdersByUserIDInThisYear]
@UserID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	

SELECT        Orders.OrderID, Orders.ProcessName, Persons.Name as SupplierName, FORMAT(Orders.TotalPrice, 'N2') AS Amount, dbo.GetArabicDate(Orders.ActualReceiptDate),  WareHouse.Name AS WareHouse, SupplierType.Name AS SupplierType
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID
						 WHERE        (Orders.UserID = @UserID) AND (Orders.ReceivingStatus = 1) and YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())  -- Filter to only include sales from the current year
ORDER BY ActualReceiptDate DESC
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPaymentReminders]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllPaymentReminders]
   @PaymentsOrRevenues bit
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
    
SELECT 
    PaymentReminders.ReminderID,
    PaymentReminders.Amount,
   dbo.GetArabicDate(PaymentReminders.PaymentDeadline) as PaymentDeadline,


	 -- Dynamically selecting ID based on PaymentDeadlineType
    CASE 
        WHEN PaymentReminders.ConcernedParty = 1 THEN 'عميل'
        WHEN PaymentReminders.ConcernedParty = 2 THEN 'مورد'
        WHEN PaymentReminders.ConcernedParty = 3 THEN 'مصروف'
        WHEN PaymentReminders.ConcernedParty = 4 THEN 'موظف'
        ELSE 'اخر'
    END AS Type,
	 
    -- Dynamically selecting ID based on PaymentDeadlineType
    CASE 
        WHEN PaymentReminders.ConcernedParty = 1 THEN PaymentReminders.ClientID
        WHEN PaymentReminders.ConcernedParty = 2 THEN PaymentReminders.SupplierID
        WHEN PaymentReminders.ConcernedParty = 3 THEN PaymentReminders.ExpenseID
        WHEN PaymentReminders.ConcernedParty = 4 THEN PaymentReminders.EmployeeID
        ELSE NULL
    END AS ID,
    -- Dynamically selecting Name based on PaymentDeadlineType
    CASE 
        WHEN PaymentReminders.ConcernedParty = 1 THEN Persons_2.Name
        WHEN PaymentReminders.ConcernedParty = 2 THEN Persons.Name
        WHEN PaymentReminders.ConcernedParty = 3 THEN Expenses.Name
        WHEN PaymentReminders.ConcernedParty = 4 THEN Persons_3.Name 
        ELSE NULL
    END AS Name ,
	    PaymentReminders.Note,
	    Persons_1.Name AS UserName

FROM 
    Expenses 
    RIGHT OUTER JOIN Users 
        INNER JOIN PaymentReminders 
            ON Users.UserID = PaymentReminders.UserID 
        INNER JOIN Employees 
            ON Users.EmployeeID = Employees.EmployeeID 
        INNER JOIN Persons AS Persons_1 
            ON Employees.PersonID = Persons_1.PersonID 
        ON Expenses.ExpenseID = PaymentReminders.ExpenseID 
    LEFT OUTER JOIN Employees AS Employees_1 
        INNER JOIN Persons AS Persons_3 
            ON Employees_1.PersonID = Persons_3.PersonID 
        ON PaymentReminders.EmployeeID = Employees_1.EmployeeID 
    LEFT OUTER JOIN Persons AS Persons_2 
        INNER JOIN Clients 
            ON Persons_2.PersonID = Clients.PersonID 
        ON PaymentReminders.ClientID = Clients.ClientID 
    LEFT OUTER JOIN Persons 
        INNER JOIN Suppliers 
            ON Persons.PersonID = Suppliers.PersonID 
        ON PaymentReminders.SupplierID = Suppliers.SupplierID
						 Where PaymentReminders.IsActive = 1 and PaymentReminders.Status = @PaymentsOrRevenues

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPositionBySectionName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllPositionBySectionName]
    @SectionName NVARCHAR(50)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT         Positions.Name
FROM            Positions INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID
						 Where Sections.Name = @SectionName;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPositions]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPositions]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

	Select *, (select Count(Employees.EmployeeID) From Employees Where Employees.PositionID = R1.PositionID) AS Total From(
    SELECT        Positions.PositionID, Positions.Name, dbo.FormatNumberWithCommas( Positions.Salary) as Salary, Positions.NumberOfWorkingDays, Positions.NumberOfVacationsDays, Sections.Name AS Section
FROM            Positions INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID LEFT OUTER JOIN
                         Employees ON Positions.PositionID = Employees.PositionID
GROUP BY Positions.PositionID, Positions.Name, Positions.Salary, Positions.NumberOfWorkingDays, Positions.NumberOfVacationsDays, Sections.Name
)R1

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPrecoiceCashingWithSupplier]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetAllPrecoiceCashingWithSupplier]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        Cashing.CashingID, Cashing.Amount, dbo.GetArabicDateWithHour(Cashing.PaymentDate) AS PaymentDate , Treasurys.Name, Persons.Name AS SupplierName
FROM            Treasurys INNER JOIN
                         Cashing ON Treasurys.TreasuryID = Cashing.TreasuryID INNER JOIN
                         CashingToSuppliers ON Cashing.CashingID = CashingToSuppliers.CashingID INNER JOIN
                         Suppliers ON CashingToSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID
						 order by Cashing.PaymentDate desc
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousBankTransferFromMe]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousBankTransferFromMe]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
		SELECT 
    BankTransferID, 
   dbo.FormatNumberWithCommas( Amount) as Amount, 
    dbo.GetArabicDateWithHour(TransferDate) AS PaymentDate,
	AccountNumber,
	NameBank,
    CASE 
	    WHEN SupplierIDSpecified IS NOT NULL THEN  ( SELECT        Persons.Name
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID Where Suppliers.SupplierID = SupplierIDSpecified)
        WHEN TreasuryID IS NOT NULL THEN 'تحويل للخزينة'
        WHEN ExpensesID IS NOT NULL THEN 'مصاريف'
		WHEN EmployeeIDForCustody IS NOT NULL THEN 'عهدة'
		WHEN EmployeeID IS NOT NULL THEN 'راتب موظفين'
		WHEN ToBankAccountID IS NOT NULL THEN 'لحسابي الاخر'
        ELSE 'اخرى' -- Optional: This handles cases where all columns are NULL
    END AS TheSide
FROM (SELECT        BankTransfer.BankTransferID, BankTransfer.Amount, BankTransfer.TransferDate, Persons.Name as SupplierName, BankTransferToSpecified.TreasuryID, BankTransferToSpecified.ExpensesID, BankTransferToSpecified.SupplierID as SupplierIDSpecified, 
                         BankTransferToSpecified.EmployeeIDForCustody, BankTransferToSpecified.EmployeeID, BankTransferToSpecified.ToBankAccountID, BankTransfer.FromBankAccountID, BanksAccounts.AccountNumber, 
                         Banks.Name AS NameBank
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID RIGHT OUTER JOIN
                         BankTransfer ON BanksAccounts.AccountID = BankTransfer.FromBankAccountID LEFT OUTER JOIN
                         BankTransferToSpecified ON BankTransfer.BankTransferID = BankTransferToSpecified.BankTransferID LEFT OUTER JOIN
                         BankTransferToSupplier INNER JOIN
                         Suppliers ON BankTransferToSupplier.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON BankTransfer.BankTransferID = BankTransferToSupplier.BankTransferID
WHERE        (BankTransfer.Status = 0)
)R1
ORDER BY BankTransferID DESC

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousBankTransferFromMeByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousBankTransferFromMeByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

	
	SELECT 
    BankTransferID, 
   dbo.FormatNumberWithCommas( Amount) as Amount, 
    dbo.GetArabicDateWithHour(TransferDate) AS PaymentDate,
	AccountNumber,
	NameBank,
    CASE 
	    WHEN SupplierIDSpecified IS NOT NULL THEN  ( SELECT        Persons.Name
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID Where Suppliers.SupplierID = SupplierIDSpecified)
        WHEN TreasuryID IS NOT NULL THEN 'تحويل للخزينة'
        WHEN ExpensesID IS NOT NULL THEN 'مصاريف'
		WHEN EmployeeIDForCustody IS NOT NULL THEN 'عهدة'
		WHEN EmployeeID IS NOT NULL THEN 'راتب موظفين'
		WHEN ToBankAccountID IS NOT NULL THEN 'لحسابي الاخر'
        ELSE 'اخرى' -- Optional: This handles cases where all columns are NULL
    END AS TheSide
FROM (SELECT        BankTransfer.BankTransferID, BankTransfer.Amount, BankTransfer.TransferDate, Persons.Name as SupplierName, BankTransferToSpecified.TreasuryID, BankTransferToSpecified.ExpensesID, BankTransferToSpecified.SupplierID as SupplierIDSpecified, 
                         BankTransferToSpecified.EmployeeIDForCustody, BankTransferToSpecified.EmployeeID, BankTransferToSpecified.ToBankAccountID, BankTransfer.FromBankAccountID, BanksAccounts.AccountNumber, 
                         Banks.Name AS NameBank
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID RIGHT OUTER JOIN
                         BankTransfer ON BanksAccounts.AccountID = BankTransfer.FromBankAccountID LEFT OUTER JOIN
                         BankTransferToSpecified ON BankTransfer.BankTransferID = BankTransferToSpecified.BankTransferID LEFT OUTER JOIN
                         BankTransferToSupplier INNER JOIN
                         Suppliers ON BankTransferToSupplier.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON BankTransfer.BankTransferID = BankTransferToSupplier.BankTransferID
WHERE        (BankTransfer.Status = 0)
)R1
ORDER BY BankTransferID DESC


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousBankTransferIncoming]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllPreviousBankTransferIncoming]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
		

SELECT 
    BankTransferID, 
    dbo.FormatNumberWithCommas(Amount) AS Amount, 
    dbo.GetArabicDateWithHour(TransferDate) AS PaymentDate,
    AccountNumber,
    NameBank,
    CASE 
        WHEN ClientReceiving IS NOT NULL THEN  
            (SELECT Persons.Name
             FROM Persons 
             INNER JOIN Clients ON Persons.PersonID = Clients.PersonID 
             WHERE Clients.ClientID = ClientReceiving)
        WHEN SupplierIDMa IS NOT NULL THEN CAST(( SELECT        Persons.Name
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID Where Suppliers.SupplierID = SupplierIDMa) AS VARCHAR)
        WHEN SaleID IS NOT NULL THEN 
            (SELECT Persons.Name
             FROM Persons 
             INNER JOIN Clients ON Persons.PersonID = Clients.PersonID 
             WHERE Clients.ClientID = ClientIDOfSales)
			
			--WHEN  (SaleID IS NOT NULL and ClientIDOfSales is null) THEN 'بيع سريع'

        WHEN CustodyID IS NOT NULL THEN 'باقي عهدة'
        ELSE 'تحويل شخصي' -- Handles cases where all columns are NULL
    END AS TheSide
FROM (
    SELECT 
        BankTransfer.BankTransferID, 
        BankTransfer.Amount, 
        BankTransfer.TransferDate, 
        BanksAccounts.AccountNumber, 
        Banks.Name AS NameBank, 
        ReceivingBankTransfers.ClientID AS ClientReceiving, 
        ReceivingBankTransfers.CustodyID, 
        ReceivingBankTransfers.SupplierID as SupplierIDMa, 
        BankTransferFromClient.SaleID, 
        BankTransferFromClient.ClientID AS ClientIDOfSales
    FROM 
        Banks 
        INNER JOIN BanksAccounts ON Banks.BankID = BanksAccounts.BankID 
        INNER JOIN BankTransfer ON BanksAccounts.AccountID = BankTransfer.ToBankAccountID 
        LEFT OUTER JOIN BankTransferFromClient ON BankTransfer.BankTransferID = BankTransferFromClient.BankTransferID 
        LEFT OUTER JOIN ReceivingBankTransfers ON BankTransfer.BankTransferID = ReceivingBankTransfers.BankTransferID
    WHERE 
        BankTransfer.Status = 1
) AS R1
ORDER BY BankTransferID DESC;

END



 
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousBankTransferIncomingByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousBankTransferIncomingByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

	
SELECT 
    BankTransferID, 
    dbo.FormatNumberWithCommas(Amount) AS Amount, 
    dbo.GetArabicDateWithHour(TransferDate) AS PaymentDate,
    AccountNumber,
    NameBank,
    CASE 
        WHEN ClientReceiving IS NOT NULL THEN  
            (SELECT Persons.Name
             FROM Persons 
             INNER JOIN Clients ON Persons.PersonID = Clients.PersonID 
             WHERE Clients.ClientID = ClientReceiving)
        WHEN SupplierIDMa IS NOT NULL THEN CAST(( SELECT        Persons.Name
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID Where Suppliers.SupplierID = SupplierIDMa) AS VARCHAR)
        WHEN SaleID IS NOT NULL THEN 
            (SELECT Persons.Name
             FROM Persons 
             INNER JOIN Clients ON Persons.PersonID = Clients.PersonID 
             WHERE Clients.ClientID = ClientIDOfSales)
			
			--WHEN  (SaleID IS NOT NULL and ClientIDOfSales is null) THEN 'بيع سريع'

        WHEN CustodyID IS NOT NULL THEN 'باقي عهدة'
        ELSE 'تحويل شخصي' -- Handles cases where all columns are NULL
    END AS TheSide
FROM (
    SELECT 
        BankTransfer.BankTransferID, 
        BankTransfer.Amount, 
        BankTransfer.TransferDate, 
        BanksAccounts.AccountNumber, 
        Banks.Name AS NameBank, 
        ReceivingBankTransfers.ClientID AS ClientReceiving, 
        ReceivingBankTransfers.CustodyID, 
        ReceivingBankTransfers.SupplierID as SupplierIDMa, 
        BankTransferFromClient.SaleID, 
        BankTransferFromClient.ClientID AS ClientIDOfSales
    FROM 
        Banks 
        INNER JOIN BanksAccounts ON Banks.BankID = BanksAccounts.BankID 
        INNER JOIN BankTransfer ON BanksAccounts.AccountID = BankTransfer.ToBankAccountID 
        LEFT OUTER JOIN BankTransferFromClient ON BankTransfer.BankTransferID = BankTransferFromClient.BankTransferID 
        LEFT OUTER JOIN ReceivingBankTransfers ON BankTransfer.BankTransferID = ReceivingBankTransfers.BankTransferID
    WHERE 
        BankTransfer.Status = 1
) AS R1
ORDER BY BankTransferID DESC



OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousCashingFromMe]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousCashingFromMe]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

	SELECT 
    CashingID, 
   dbo.FormatNumberWithCommas( Amount) as Amount, 
    dbo.GetArabicDateWithHour(PaymentDate) AS PaymentDate, 
    Treasury,
    CASE 
        WHEN SupplierName IS NOT NULL THEN SupplierName
        WHEN CashingChecksATransferringTTreasuryID IS NOT NULL THEN 'تحصيل شيك'
        WHEN CashingToSpecifiedID IS NOT NULL THEN 'مدفوع نقدي'
        WHEN CashingOrderID IS NOT NULL THEN 'توريد بضاعة'
        ELSE 'اخرى' -- Optional: This handles cases where all columns are NULL
    END AS TheSide
FROM (
   SELECT DISTINCT 
                         Cashing.CashingID, Cashing.Amount, Cashing.PaymentDate, Treasurys.Name AS Treasury, Persons.Name AS SupplierName, CashingChecksATransferringTTreasury.CashingChecksATransferringTTreasuryID, 
                         CashingToSpecified.CashingToSpecifiedID, CashingToSuppliers.CashingOrderID
FROM            CashingToSuppliers RIGHT OUTER JOIN
                         Cashing ON CashingToSuppliers.CashingID = Cashing.CashingID LEFT OUTER JOIN
                         CashingToSpecified ON Cashing.CashingID = CashingToSpecified.CashingID LEFT OUTER JOIN
                         CashingChecksATransferringTTreasury ON Cashing.CashingID = CashingChecksATransferringTTreasury.CashingID LEFT OUTER JOIN
                         Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON CashingToSuppliers.SupplierID = Suppliers.SupplierID LEFT OUTER JOIN
                         Treasurys ON Cashing.TreasuryID = Treasurys.TreasuryID
						 wHERE Cashing.Status = 0
) AS R1
ORDER BY CashingID DESC;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousCashingFromMeByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousCashingFromMeByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

	SELECT 
    CashingID, 
   dbo.FormatNumberWithCommas( Amount) as Amount, 
    dbo.GetArabicDateWithHour(PaymentDate) AS PaymentDate, 
    Treasury,
    CASE 
        WHEN SupplierName IS NOT NULL THEN SupplierName
        WHEN CashingChecksATransferringTTreasuryID IS NOT NULL THEN 'تحصيل شيك'
        WHEN CashingToSpecifiedID IS NOT NULL THEN 'مدفوع نقدي'
        WHEN CashingOrderID IS NOT NULL THEN 'توريد بضاعة'
        ELSE 'اخرى' -- Optional: This handles cases where all columns are NULL
    END AS TheSide
FROM (
   SELECT DISTINCT 
                         Cashing.CashingID, Cashing.Amount, Cashing.PaymentDate, Treasurys.Name AS Treasury, Persons.Name AS SupplierName, CashingChecksATransferringTTreasury.CashingChecksATransferringTTreasuryID, 
                         CashingToSpecified.CashingToSpecifiedID, CashingToSuppliers.CashingOrderID
FROM            CashingToSuppliers RIGHT OUTER JOIN
                         Cashing ON CashingToSuppliers.CashingID = Cashing.CashingID LEFT OUTER JOIN
                         CashingToSpecified ON Cashing.CashingID = CashingToSpecified.CashingID LEFT OUTER JOIN
                         CashingChecksATransferringTTreasury ON Cashing.CashingID = CashingChecksATransferringTTreasury.CashingID LEFT OUTER JOIN
                         Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID ON CashingToSuppliers.SupplierID = Suppliers.SupplierID LEFT OUTER JOIN
                         Treasurys ON Cashing.TreasuryID = Treasurys.TreasuryID	
						 wHERE Cashing.Status = 0
) AS R1
ORDER BY CashingID DESC


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousCashingIncoming]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllPreviousCashingIncoming]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

	SELECT 
    CashingID, 
   dbo.FormatNumberWithCommas( Amount) as Amount, 
    dbo.GetArabicDateWithHour(PaymentDate) AS PaymentDate, 
    Treasury,
    CASE 
        WHEN SaleID IS NOT NULL THEN 'مبيعات'
        WHEN ClientID IS NOT NULL THEN 'من عميل'
        WHEN SupplierID IS NOT NULL THEN 'مصاريف نقل من مورد'
     --   WHEN SaleID IS  NULL  and ClientID IS  NULL and SupplierID IS  NULL THEN 'اخرى'
	         WHEN CustodyID IS NOT NULL THEN 'باقي عهدة'
        ELSE 'اخرى' -- Optional: This handles cases where all columns are NULL
    END AS TheSide
FROM (
SELECT DISTINCT Cashing.CashingID, Cashing.Amount, Cashing.PaymentDate, Treasurys.Name AS Treasury, CashingFromClient.SaleID, CashingFromClient.ClientID, CashingFromClient.SupplierID, CashingFromClient.CustodyID
FROM            Cashing INNER JOIN
                         CashingFromClient ON Cashing.CashingID = CashingFromClient.CashingID INNER JOIN
                         Treasurys ON Cashing.TreasuryID = Treasurys.TreasuryID
							 wHERE Cashing.Status = 1
) AS R1
ORDER BY CashingID DESC;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousCashingIncomingByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousCashingIncomingByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

	
SELECT 
    CashingID, 
   dbo.FormatNumberWithCommas( Amount) as Amount, 
    dbo.GetArabicDateWithHour(PaymentDate) AS PaymentDate, 
    Treasury,
    CASE 
        WHEN SaleID IS NOT NULL THEN 'مبيعات'
        WHEN ClientID IS NOT NULL THEN 'من عميل'
        WHEN SupplierID IS NOT NULL THEN 'مصاريف نقل من مورد'
     --   WHEN SaleID IS  NULL  and ClientID IS  NULL and SupplierID IS  NULL THEN 'اخرى'
	         WHEN CustodyID IS NOT NULL THEN 'باقي عهدة'
        ELSE 'اخرى' -- Optional: This handles cases where all columns are NULL
    END AS TheSide
FROM (
SELECT DISTINCT Cashing.CashingID, Cashing.Amount, Cashing.PaymentDate, Treasurys.Name AS Treasury, CashingFromClient.SaleID, CashingFromClient.ClientID, CashingFromClient.SupplierID, CashingFromClient.CustodyID
FROM            Cashing INNER JOIN
                         CashingFromClient ON Cashing.CashingID = CashingFromClient.CashingID INNER JOIN
                         Treasurys ON Cashing.TreasuryID = Treasurys.TreasuryID
							 wHERE Cashing.Status = 1
) AS R1
ORDER BY CashingID DESC


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousEmployeesInVacations]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllPreviousEmployeesInVacations]

 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
	SELECT        Employees.EmployeeID, Persons.Name, dbo.GetArabicDate( VacationsRecords.StartDate) as StartDate, dbo.GetArabicDate(VacationsRecords.EndDate) as EndDate, dbo.GetArabicDate(VacationsRecords.ActualReturnDate) as ActualReturnDate, TotalDays = DATEDIFF(day, VacationsRecords.StartDate, VacationsRecords.EndDate) +1,
Positions.Name AS Position
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID INNER JOIN
                         VacationsRecords ON Employees.EmployeeID = VacationsRecords.EmployeeID
Where ActualReturnDate is not null
						 order by ActualReturnDate ASC , EndDate asc

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousEmployeesInVacationsByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousEmployeesInVacationsByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;


	SELECT        Employees.EmployeeID, Persons.Name, dbo.GetArabicDate( VacationsRecords.StartDate) as StartDate, dbo.GetArabicDate(VacationsRecords.EndDate) as EndDate, dbo.GetArabicDate(VacationsRecords.ActualReturnDate) as ActualReturnDate, TotalDays = DATEDIFF(day, VacationsRecords.StartDate, VacationsRecords.EndDate) +1,
Positions.Name AS Position
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID INNER JOIN
                         VacationsRecords ON Employees.EmployeeID = VacationsRecords.EmployeeID
Where ActualReturnDate is not null
						 order by ActualReturnDate ASC , EndDate asc

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousTransportationsForOrder]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllPreviousTransportationsForOrder]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        TransportationsExpenses.TransportationExpensesID, dbo.FormatNumberWithCommas(TransportationsExpenses.Price) as Price, dbo.GetArabicDate(TransportationsExpenses.DeliveryDate) as DeliveryDate, Persons.Name as PersonName , Cars.Brand, Persons_1.Name AS Driver, Orders.OrderID as ID
FROM            TransportationsExpenses INNER JOIN
                         Orders ON TransportationsExpenses.OrderID = Orders.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Cars ON TransportationsExpenses.CarID = Cars.CarID INNER JOIN
                         Employees ON Cars.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID

						 order by TransportationsExpenses.DeliveryDate desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousTransportationsForOrderByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousTransportationsForOrderByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;

SELECT        TransportationsExpenses.TransportationExpensesID, dbo.FormatNumberWithCommas(TransportationsExpenses.Price) as Price,
dbo.GetArabicDate(TransportationsExpenses.DeliveryDate) as DeliveryDate, Persons.Name as PersonName , Cars.Brand, Persons_1.Name AS Driver, Orders.OrderID as ID
FROM            TransportationsExpenses INNER JOIN
                         Orders ON TransportationsExpenses.OrderID = Orders.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Cars ON TransportationsExpenses.CarID = Cars.CarID INNER JOIN
                         Employees ON Cars.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID

						 order by TransportationsExpenses.DeliveryDate desc


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;



end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousTransportationsForSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllPreviousTransportationsForSales]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	
	SELECT        TransportationExpensesForSales.TransportationExpensesForSales as TransportationExpensesID, dbo.FormatNumberWithCommas(TransportationExpensesForSales.Price) AS Price, dbo.GetArabicDate(TransportationExpensesForSales.DeliveryDate) 
                         AS DeliveryDate, Persons.Name as PersonName , Cars.Brand, Persons_1.Name  AS Driver, TransportationExpensesForSales.SaleID as ID
FROM            Cars INNER JOIN
                         Employees ON Cars.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         TransportationExpensesForSales ON Cars.CarID = TransportationExpensesForSales.CarID INNER JOIN
                         Sales ON TransportationExpensesForSales.SaleID = Sales.SaleID LEFT OUTER JOIN
                         Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID ON Sales.ClientID = Clients.ClientID
ORDER BY TransportationExpensesForSales.DeliveryDate desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPreviousTransportationsForSalesByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllPreviousTransportationsForSalesByPage]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 15;

	SELECT        TransportationExpensesForSales.TransportationExpensesForSales as TransportationExpensesID, dbo.FormatNumberWithCommas(TransportationExpensesForSales.Price) AS Price, dbo.GetArabicDate(TransportationExpensesForSales.DeliveryDate) 
                         AS DeliveryDate, Persons.Name as PersonName , Cars.Brand, Persons_1.Name  AS Driver, TransportationExpensesForSales.SaleID as ID
FROM            Cars INNER JOIN
                         Employees ON Cars.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID INNER JOIN
                         TransportationExpensesForSales ON Cars.CarID = TransportationExpensesForSales.CarID INNER JOIN
                         Sales ON TransportationExpensesForSales.SaleID = Sales.SaleID LEFT OUTER JOIN
                         Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID ON Sales.ClientID = Clients.ClientID
ORDER BY TransportationExpensesForSales.DeliveryDate desc


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;



end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductPrices]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllProductPrices]
@ProductID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    SELECT        Products.Name, MeasuringUnit.MeasuringUnit, DBO.FormatNumberWithCommas	( PriceOfProducts.Price)as Price, Persons.Name AS PersonName
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         PriceOfProducts INNER JOIN
                         Products ON PriceOfProducts.ProductID = Products.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID ON Users.UserID = PriceOfProducts.UserID
WHERE        (Products.ProductID = @ProductID) AND (PriceOfProducts.IsActive = 1)
ORDER BY Units.RankSize

						 END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProducts]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


	CREATE PROCEDURE [dbo].[SP_GetAllProducts]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        Products.ProductID, Products.Name, 

dbo.FormatNumberWithCommasChar((Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products.ProductID,  (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID =Products.ProductID order by RankSize desc        ),  (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID Where ProductID = Products.ProductID and Units.DefaultUnit = 1) 
  , Products.Amount)))
  AS Amount
  , MeasuringUnit.MeasuringUnit AS MeasuringUnit, Items.Name  AS Item, WareHouse.Name AS WareHouse
FROM            MeasuringUnit INNER JOIN
                         Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 1) AND (Units.DefaultUnit = 1)
						 Order by name asc
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductsByItem]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllProductsByItem]
@ItemID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT        Products.ProductID, Products.Name,
(Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products.ProductID,  (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID =Products.ProductID order by RankSize desc        ),  (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID Where ProductID = Products.ProductID and Units.DefaultUnit = 1) 
  , Products.Amount))
  AS Amount, MeasuringUnit.MeasuringUnit AS MeasuringUnit, Items.Name  AS Item, WareHouse.Name AS WareHouse
FROM            MeasuringUnit INNER JOIN
                         Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 1) AND (Units.DefaultUnit = 1) and Items.ItemID = @ItemID
						 Order by name asc
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductsByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllProductsByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;
SELECT        Products.ProductID, Products.Name,

dbo.FormatNumberWithCommasChar((Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products.ProductID,  (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID =Products.ProductID order by RankSize desc        ),  (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID Where ProductID = Products.ProductID and Units.DefaultUnit = 1) 
  , Products.Amount)))
  AS Amount 

, MeasuringUnit.MeasuringUnit AS MeasuringUnit, Items.Name  AS Item, WareHouse.Name AS WareHouse
FROM            MeasuringUnit INNER JOIN
                         Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 1) AND (Units.DefaultUnit = 1)
						 Order by name asc


    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductsName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


	CREATE PROCEDURE [dbo].[SP_GetAllProductsName]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
SELECT DISTINCT Products.Name, Items.Name AS item, CAST(0 AS bit) AS 'Select'
FROM            Products INNER JOIN
                         Items ON Products.ItemID = Items.ItemID
WHERE      Products.IsActive = 1
ORDER BY Products.Name



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductsNameInWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
	CREATE PROCEDURE [dbo].[SP_GetAllProductsNameInWareHouse]

    @WareHouse nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
SELECT DISTINCT Products.Name, Items.Name AS item, CAST(0 AS bit) AS 'Select'
FROM            Products INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
WHERE        (Products.IsActive = 1) and WareHouse.Name = @WareHouse
ORDER BY Products.Name



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductStatistics]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllProductStatistics]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

	Select 
MainProductID as ProductID,	ProductName,	MeasuringUnit,	dbo.FormatNumberWithCommas(ProductImports) as ProductImports,
dbo.FormatNumberWithCommas(SalesAmount) as SalesAmount,
dbo.FormatNumberWithCommas(Remining) as Remining,
dbo.FormatNumberWithCommas(PurchaseCosts) as PurchaseCosts,
dbo.FormatNumberWithCommas(dbo.fn_GetPriceCostByProductID( MainProductID,0) ) AS CostOfSales,
dbo.FormatNumberWithCommas(SalesAmountPrice) as SalesAmountPrice,
dbo.FormatNumberWithCommas(AmountOfGoodsDamaged) AS AmountOfGoodsDamaged ,
dbo.FormatNumberWithCommas(TotalDamaged) AS TotalDamaged,
dbo.FormatNumberWithCommas(InventoryCost)as InventoryCost,
WareHouse	
  ,
NetProfit = FORMAT(
        (
      SalesAmountPrice 
            - CAST((dbo.fn_GetPriceCostByProductID( MainProductID,0) )  AS DECIMAL(12, 2)) - TotalDamaged
        ), 'N0'
    ),
	
    ProfitRatio = CONCAT(
        ISNULL(
            CAST(
                (
                    (
                       (
      SalesAmountPrice 
            - CAST((dbo.fn_GetPriceCostByProductID( MainProductID,0) )  AS DECIMAL(12, 2))  - TotalDamaged
        )
                    )
                    / NULLIF(CAST( (dbo.fn_GetPriceCostByProductID( MainProductID,0) ) AS DECIMAL(12, 2)), 0) * 100
                ) AS DECIMAL(5, 0)
            ), 0
        ), '%'
    )
	from (
	SELECT 
    Products_1.ProductID AS MainProductID, 
    Products_1.Name AS ProductName, 
    MeasuringUnit_1.MeasuringUnit AS MeasuringUnit,
    ISNULL(dbo.FormatNumberWithCommas(dbo.fn_GetTotalProductImports(Products_1.ProductID, MeasuringUnit_1.MeasuringUnit, 0)), 0) AS ProductImports,
    ISNULL(dbo.FormatNumberWithCommas(dbo.fn_GetSalesAmountForProduct(Products_1.ProductID, 0)), 0) AS SalesAmount,
    ISNULL(dbo.FormatNumberWithCommas(
	(Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products_1.ProductID,  (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = Products_1.ProductID order by RankSize desc        ),  (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID Where ProductID = Products_1.ProductID and Units.DefaultUnit = 1) 
  , Products_1.Amount)
	)), 0) AS Remining,
    ISNULL(dbo.fn_GetProductPurchaseCosts(Products_1.ProductID, 0), 0) AS PurchaseCosts,
    ISNULL(dbo.fn_GetProductSales(Products_1.ProductID, 0), 0) AS SalesAmountPrice,
    ISNULL(dbo.fn_GetAmountOfGoodsDamagedForProduct(Products_1.ProductID, 0), 0) AS AmountOfGoodsDamaged,
    ISNULL(dbo.fn_GetDamagedCostOfProduct(Products_1.ProductID, 0), 0) AS TotalDamaged,
    ISNULL(dbo.fn_GetInventoryValueOfTheProduct(Products_1.ProductID), 0) AS InventoryCost,
    WareHouse.Name AS WareHouse
FROM 
    MeasuringUnit AS MeasuringUnit_1 
    INNER JOIN Products AS Products_1 
        INNER JOIN Units 
        ON Products_1.ProductID = Units.ProductID 
    ON MeasuringUnit_1.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Items 
    ON Products_1.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID 
    INNER JOIN WareHouse 
    ON Products_1.WareHouseID = WareHouse.WareHouseID
WHERE 
    (Products_1.IsActive = 1) AND (Units.DefaultUnit = 1)

)R1
ORDER BY 
    CAST(REPLACE(R1.SalesAmountPrice, ',', '') AS DECIMAL(12, 2)) DESC,   ProductName asc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProductStatisticsInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllProductStatisticsInThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	SELECT  
    MainProductID as ProductID,
    ProductName,
    MeasuringUnit,
   dbo.FormatNumberWithCommas( ProductImports) as ProductImports,
    dbo.FormatNumberWithCommas(SalesAmount) as SalesAmount,
   dbo.FormatNumberWithCommas(Remining) as Remining,
    dbo.FormatNumberWithCommas(PurchaseCosts) AS PurchaseCosts,
    dbo.FormatNumberWithCommas(dbo.fn_GetPriceCostByProductID( MainProductID,1) ) AS CostOfSales,
    dbo.FormatNumberWithCommas(SalesAmountPrice) AS SalesAmountPrice,
    dbo.FormatNumberWithCommas(AmountOfGoodsDamaged) AS AmountOfGoodsDamaged,
    dbo.FormatNumberWithCommas(TotalDamaged) AS TotalDamaged,
    dbo.FormatNumberWithCommas(InventoryCost) AS InventoryCost,
    WareHouse,
    
    NetProfit = FORMAT(
        (
      SalesAmountPrice 
            - CAST((dbo.fn_GetPriceCostByProductID( MainProductID,1) )  AS DECIMAL(12, 2)) - TotalDamaged
        ), 'N0'
    ),
    
    ProfitRatio = CONCAT(
        ISNULL(
            CAST(
                (
                    ((
      SalesAmountPrice 
            - CAST((dbo.fn_GetPriceCostByProductID( MainProductID,1) )  AS DECIMAL(12, 2)) - TotalDamaged
        ))
                    / NULLIF(CAST( (dbo.fn_GetPriceCostByProductID( MainProductID,1) ) AS DECIMAL(12, 2)), 0) * 100
                ) AS DECIMAL(5, 0)
            ), 0
        ), '%'
    )
	from (
SELECT 
    Products_1.ProductID AS MainProductID, 
    Products_1.Name AS ProductName, 
    MeasuringUnit_1.MeasuringUnit AS MeasuringUnit,
    ISNULL(dbo.FormatNumberWithCommas(dbo.fn_GetTotalProductImports(Products_1.ProductID, MeasuringUnit_1.MeasuringUnit, 1)), 0) AS ProductImports,
    ISNULL(dbo.FormatNumberWithCommas(dbo.fn_GetSalesAmountForProduct(Products_1.ProductID, 1)), 0) AS SalesAmount,
    ISNULL(dbo.FormatNumberWithCommas(
	(Select  dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(Products_1.ProductID,  (SELECT Top 1      MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = Products_1.ProductID order by RankSize desc        ),  (SELECT MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID Where ProductID = Products_1.ProductID and Units.DefaultUnit = 1) 
  , Products_1.Amount)
	)), 0) AS Remining,
    ISNULL(dbo.fn_GetProductPurchaseCosts(Products_1.ProductID, 1), 0) AS PurchaseCosts,
    ISNULL(dbo.fn_GetProductSales(Products_1.ProductID, 1), 0) AS SalesAmountPrice,
    ISNULL(dbo.fn_GetAmountOfGoodsDamagedForProduct(Products_1.ProductID, 1), 0) AS AmountOfGoodsDamaged,
    ISNULL(dbo.fn_GetDamagedCostOfProduct(Products_1.ProductID, 1), 0) AS TotalDamaged,
    ISNULL(dbo.fn_GetInventoryValueOfTheProduct(Products_1.ProductID), 0) AS InventoryCost,
    WareHouse.Name AS WareHouse
FROM 
    MeasuringUnit AS MeasuringUnit_1 
    INNER JOIN Products AS Products_1 
        INNER JOIN Units 
        ON Products_1.ProductID = Units.ProductID 
    ON MeasuringUnit_1.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Items 
    ON Products_1.ItemID = Items.ItemID AND Units.ItemID = Items.ItemID 
    INNER JOIN WareHouse 
    ON Products_1.WareHouseID = WareHouse.WareHouseID
WHERE 
    (Products_1.IsActive = 1) AND (Units.DefaultUnit = 1)

)R1
ORDER BY 
    CAST(REPLACE(R1.SalesAmountPrice, ',', '') AS DECIMAL(12, 2)) DESC,   ProductName asc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPurchaseInvoiceByOrderID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllPurchaseInvoiceByOrderID]
    @OrderID INT,
    @AllQuantityOrRemainingQuantity BIT -- if All = 1 else = 0
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        Products.Name AS ProductName,
        MeasuringUnit.MeasuringUnit AS Unit,
        CASE 
            WHEN @AllQuantityOrRemainingQuantity = 1  THEN  dbo.FormatNumberWithCommas((dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(PurchaseInvoice.ProductID,dbo.fn_GetSmallestUnitForProduct(PurchaseInvoice.ProductID),( Select MeasuringUnit.MeasuringUnit From MeasuringUnit Where MeasuringUnitID =PurchaseInvoice.MeasuringUnitID ),PurchaseInvoice.QuantityInSmallerUnit)) )
            WHEN @AllQuantityOrRemainingQuantity = 0 THEN  dbo.FormatNumberWithCommas(dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(PurchaseInvoice.ProductID,dbo.fn_GetSmallestUnitForProduct(PurchaseInvoice.ProductID),( Select MeasuringUnit.MeasuringUnit From MeasuringUnit Where MeasuringUnitID =PurchaseInvoice.MeasuringUnitID ),PurchaseInvoice.RemainingQuantity)) 
        END AS Quantity,
        dbo.FormatNumberWithCommas(PurchaseInvoice.UnitPrice) as UnitPrice ,
        PurchaseInvoice.ProductionDate,
        PurchaseInvoice.EndDate
    FROM 
        MeasuringUnit
        INNER JOIN PurchaseInvoice ON MeasuringUnit.MeasuringUnitID = PurchaseInvoice.MeasuringUnitID
        INNER JOIN Orders ON PurchaseInvoice.OrderID = Orders.OrderID
        INNER JOIN Products ON PurchaseInvoice.ProductID = Products.ProductID
    WHERE 
        Orders.OrderID = @OrderID AND PurchaseInvoice.Amount <> 0;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllRecordReturnsOfGoodsByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

	CREATE PROCEDURE [dbo].[SP_GetAllRecordReturnsOfGoodsByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    	BEGIN TRY
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;


SELECT        GoodsReturnedFromSuppliers.GoodsReturnedID, Persons.Name, dbo.FormatNumberWithCommas( GoodsReturnedFromSuppliers.ReturnPrice) as ReturnPrice, 
dbo.GetArabicDate(GoodsReturnedFromSuppliers.ReturnTime) as ReturnTime, Persons_1.Name AS UserName
FROM            GoodsReturnedFromSuppliers INNER JOIN
                         Suppliers ON GoodsReturnedFromSuppliers.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Users ON GoodsReturnedFromSuppliers.UserID = Users.UserID INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons AS Persons_1 ON Employees.PersonID = Persons_1.PersonID
						 oRDER BY GoodsReturnedFromSuppliers.ReturnTime desc

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSalaryHistoryBankTransferForEmployeeByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllSalaryHistoryBankTransferForEmployeeByID]
@EmployeeID smallint,
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

SELECT        dbo.FormatNumberWithCommas( BankTransfer.Amount) as Amount , dbo.GetArabicDateWithHour ( BankTransfer.TransferDate) as TransferDate, BanksAccounts.AccountNumber, Persons.Name as UserName
FROM            Employees AS Employees_1 INNER JOIN
                         Persons ON Employees_1.PersonID = Persons.PersonID INNER JOIN
                         Users ON Employees_1.EmployeeID = Users.EmployeeID INNER JOIN
                         BankTransferToSpecified ON Users.UserID = BankTransferToSpecified.UserID INNER JOIN
                         Employees ON BankTransferToSpecified.EmployeeID = Employees.EmployeeID INNER JOIN
                         BankTransfer ON BankTransferToSpecified.BankTransferID = BankTransfer.BankTransferID INNER JOIN
                         BanksAccounts ON BankTransfer.FromBankAccountID = BanksAccounts.AccountID
						 where Employees.EmployeeID = @EmployeeID
						 order by BankTransfer.TransferDate desc

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSalaryHistoryCashingForEmployeeByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllSalaryHistoryCashingForEmployeeByID]
@EmployeeID smallint,
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
DECLARE @RowsPerPage AS tinyint;

SET @RowsPerPage = 15;

 
SELECT       dbo.FormatNumberWithCommas( Cashing.Amount ) as Amount,dbo.GetArabicDateWithHour ( Cashing.PaymentDate) as PaymentDate, Treasurys.Name as Treasury, Persons.Name AS UserName
FROM            Employees AS Employees_1 INNER JOIN
                         Persons ON Employees_1.PersonID = Persons.PersonID INNER JOIN
                         Users ON Employees_1.EmployeeID = Users.EmployeeID INNER JOIN
                         Employees INNER JOIN
                         Cashing INNER JOIN
                         CashingToSpecified ON Cashing.CashingID = CashingToSpecified.CashingID ON Employees.EmployeeID = CashingToSpecified.EmployeeID INNER JOIN
                         Treasurys ON Cashing.TreasuryID = Treasurys.TreasuryID ON Users.UserID = CashingToSpecified.UserID
						 where Employees.EmployeeID = @EmployeeID
						 order by Cashing.PaymentDate desc

OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;

end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSaleInvoiceBySaleID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSaleInvoiceBySaleID]
@SaleID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
  
SELECT 
    R1.Name, 
    R1.MeasuringUnit, 
    R1.Amount, 
    R1.UnitPrice, 
    R1.TotalPrice
FROM
(
    SELECT 
	    SalesInvoice.SalesInvoiceID,
        Products.Name, 
        MeasuringUnit.MeasuringUnit, 
        SalesInvoice.Amount, 
        SalesInvoice.UnitPrice, 
        SalesInvoice.TotalPrice
    FROM SalesInvoice
    INNER JOIN Products 
        ON SalesInvoice.ProductID = Products.ProductID
    INNER JOIN MeasuringUnit 
        ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
    WHERE 
        SalesInvoice.SaleID = @SaleID 
        AND SalesInvoice.IsActive = 1
) AS R1;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSectionOrders]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllSectionOrders]
  @SectionID tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT  Orders.OrderID, Orders.ProcessName, Persons_1.Name as SupplierName, dbo.FormatNumberWithCommas(Orders.TotalPrice)as TotalPrice, dbo.GetArabicDate(Orders.ActualReceiptDate) as ActualReceiptDate
, WareHouse.Name AS WareHouse, Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Orders ON Users.UserID = Orders.UserID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID ON Items.ItemID = Products.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID AND Orders.OrderID = PurchaseInvoice.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons AS Persons_1 ON Suppliers.PersonID = Persons_1.PersonID
						 Where Orders.ReceivingStatus = 1  and Sections.SectionID =  @SectionID
						 order by ActualReceiptDate desc


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSectionOrdersInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSectionOrdersInThisYear]
  @SectionID tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT  Orders.OrderID, Orders.ProcessName, Persons_1.Name as SupplierName, dbo.FormatNumberWithCommas(Orders.TotalPrice)as TotalPrice, dbo.GetArabicDate(Orders.ActualReceiptDate) as ActualReceiptDate
, WareHouse.Name AS WareHouse, Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Orders ON Users.UserID = Orders.UserID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID ON Items.ItemID = Products.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID AND Orders.OrderID = PurchaseInvoice.OrderID INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons AS Persons_1 ON Suppliers.PersonID = Persons_1.PersonID
						 Where   YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())  and Orders.ReceivingStatus = 1  and Sections.SectionID =  @SectionID
						 order by ActualReceiptDate desc


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSections]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSections]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

	SELECT 
    SectionID,
    Name
    FROM Sections

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSectionSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSectionSales]
  @SectionID tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	select * from (
SELECT DISTINCT 
                         Sales.SaleID, Sales.ProcessName, Persons_1.Name AS ClientName, dbo.FormatNumberWithCommas(Sales.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, WareHouse.Name AS WareHouse, 
                         Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         SalesInvoice ON Products.ProductID = SalesInvoice.ProductID ON Items.ItemID = Products.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID INNER JOIN
                         Sales ON WareHouse.WareHouseID = Sales.WareHouseID AND SalesInvoice.SaleID = Sales.SaleID ON Users.UserID = Sales.UserID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SalesInvoice.IsActive = 1  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and  Sections.SectionID =  @SectionID
						 )R1
						 order by SaleDate desc


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSectionSalesInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSectionSalesInThisYear]
  @SectionID tinyint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	select * from (
SELECT DISTINCT 
                         Sales.SaleID, Sales.ProcessName, Persons_1.Name AS ClientName, dbo.FormatNumberWithCommas(Sales.TotalPrice) AS TotalPrice, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, WareHouse.Name AS WareHouse, 
                         Persons.Name AS UserName
FROM            Users INNER JOIN
                         Employees ON Users.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Items INNER JOIN
                         Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         SalesInvoice ON Products.ProductID = SalesInvoice.ProductID ON Items.ItemID = Products.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID INNER JOIN
                         Sales ON WareHouse.WareHouseID = Sales.WareHouseID AND SalesInvoice.SaleID = Sales.SaleID ON Users.UserID = Sales.UserID LEFT OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Clients ON Persons_1.PersonID = Clients.PersonID ON Sales.ClientID = Clients.ClientID
						 Where SalesInvoice.IsActive = 1 and(Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) and   YEAR(Sales.SaleDate) = YEAR(GETDATE()) and Sections.SectionID =  @SectionID
						 )R1
						 order by SaleDate desc


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSectionsWithStatisticsInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSectionsWithStatisticsInThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

	SELECT 
    SectionID,
    Name,
    FORMAT(PurchaseCosts, 'N2') AS PurchaseCosts,
    FORMAT(ISNULL(InventoryCost, 0), 'N2') AS InventoryCost,
    FORMAT(ISNULL(TotalExpenses, 0), 'N2') AS TotalExpenses, 
	FORMAT(ISNULL(TotalDamagedCost, 0), 'N2') AS TotalDamagedCost,
			    dbo.FormatNumberWithCommas(dbo.fn_GetPriceCostBySectionID(SectionID,1) ) AS CostOfSales,
    FORMAT(ISNULL(TotalRevenues, 0), 'N2') AS TotalRevenues,
  NetProfit = FORMAT(
        (
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostBySectionID(SectionID,1) )  AS DECIMAL(12, 2)) - TotalDamagedCost
        ), 'N0'
    ),
     ProfitRatio = CONCAT(
        ISNULL(
            CAST(
                (
                    ((
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostBySectionID(SectionID,1) )  AS DECIMAL(12, 2)) - TotalDamagedCost
        ))
                    / NULLIF(CAST( (dbo.fn_GetPriceCostBySectionID( SectionID,1) ) AS DECIMAL(12, 2)), 0) * 100
                ) AS DECIMAL(5, 0)
            ), 0
        ), '%'
    )
FROM (
SELECT    
    Sections_1.SectionID, 
    Sections_1.Name,
    ISNULL(
        (SELECT SUM(PurchaseInvoice.TotalPrice)
         FROM Items 
         INNER JOIN Products ON Items.ItemID = Products.ItemID 
         INNER JOIN PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID 
         INNER JOIN Orders ON PurchaseInvoice.OrderID = Orders.OrderID 
         INNER JOIN Sections ON Items.SectionID = Sections.SectionID
         WHERE Orders.ReceivingStatus = 1 
           AND Sections.SectionID = Sections_1.SectionID 
           AND YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())
        ), 0) AS PurchaseCosts,
    ISNULL(dbo.fn_GetInventoryValueOfTheSection(Sections_1.SectionID), 0) AS InventoryCost,
    ISNULL(
        (SELECT SUM(ExpensesCustody.Amount)
         FROM Expenses 
         INNER JOIN ExpensesCustody ON Expenses.ExpenseID = ExpensesCustody.ExpenseID 
         INNER JOIN Sections ON Expenses.SectionID = Sections.SectionID
         WHERE Expenses.SectionID = Sections_1.SectionID 
           AND YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE())
        ), 0) AS TotalExpenses,
    ISNULL(dbo.fn_GetTheCostOfTheDamagedInTheSection(Sections_1.SectionID, 1), 0) AS TotalDamagedCost,
    ISNULL(
        (SELECT (SUM(SalesInvoice.TotalPrice) + SUM(Sales.Tax))
         FROM SalesInvoice 
         INNER JOIN Sales ON SalesInvoice.SaleID = Sales.SaleID 
         INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID 
         INNER JOIN Items ON Products.ItemID = Items.ItemID 
         RIGHT OUTER JOIN Sections ON Items.SectionID = Sections.SectionID
         WHERE SalesInvoice.IsActive = 1 
           AND (Sales.ReceivingStatus IS NULL OR Sales.ReceivingStatus = 1)  
           AND Sections.Name = Sections_1.Name 
           AND YEAR(Sales.SaleDate) = YEAR(GETDATE())
        ), 0) AS TotalRevenues
FROM 
    Sections AS Sections_1

) R1;


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSectionWithStatistics]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllSectionWithStatistics]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

	SELECT 
    SectionID,
    Name,
    FORMAT(PurchaseCosts, 'N2') AS PurchaseCosts,
    FORMAT(ISNULL(InventoryCost, 0), 'N2') AS InventoryCost,
    FORMAT(ISNULL(TotalExpenses, 0), 'N2') AS TotalExpenses,
    FORMAT(ISNULL(TotalDamagedCost, 0), 'N2') AS TotalDamagedCost,
				    dbo.FormatNumberWithCommas(dbo.fn_GetPriceCostBySectionID(SectionID,0) ) AS CostOfSales,
    FORMAT(ISNULL(TotalRevenues, 0), 'N2') AS TotalRevenues,
   NetProfit = FORMAT(
        (
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostBySectionID(SectionID,0) )  AS DECIMAL(12, 2)) - TotalDamagedCost
        ), 'N0'
    ),   ProfitRatio = CONCAT(
        ISNULL(
            CAST(
                (
                    ((
      TotalRevenues 
            - CAST((dbo.fn_GetPriceCostBySectionID(SectionID,0) )  AS DECIMAL(12, 2)) - TotalDamagedCost
        ))
                    / NULLIF(CAST( (dbo.fn_GetPriceCostBySectionID( SectionID,0) ) AS DECIMAL(12, 2)), 0) * 100
                ) AS DECIMAL(5, 0)
            ), 0
        ), '%'
    )
FROM (
    SELECT    
    Sections_1.SectionID, 
    Sections_1.Name,
    ISNULL(
        (SELECT SUM(PurchaseInvoice.TotalPrice)
         FROM Items 
         INNER JOIN Products ON Items.ItemID = Products.ItemID 
         INNER JOIN PurchaseInvoice ON Products.ProductID = PurchaseInvoice.ProductID 
         INNER JOIN Orders ON PurchaseInvoice.OrderID = Orders.OrderID 
         INNER JOIN Sections ON Items.SectionID = Sections.SectionID
         WHERE Orders.ReceivingStatus = 1 
           AND Sections.SectionID = Sections_1.SectionID 
           
        ), 0) AS PurchaseCosts,
    ISNULL(dbo.fn_GetInventoryValueOfTheSection(Sections_1.SectionID), 0) AS InventoryCost,
    ISNULL(
        (SELECT SUM(ExpensesCustody.Amount)
         FROM Expenses 
         INNER JOIN ExpensesCustody ON Expenses.ExpenseID = ExpensesCustody.ExpenseID 
         INNER JOIN Sections ON Expenses.SectionID = Sections.SectionID
         WHERE Expenses.SectionID = Sections_1.SectionID 
           AND YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE())
        ), 0) AS TotalExpenses,
    ISNULL(dbo.fn_GetTheCostOfTheDamagedInTheSection(Sections_1.SectionID, 1), 0) AS TotalDamagedCost,
    ISNULL(
        (SELECT (SUM(SalesInvoice.TotalPrice) + SUM(Sales.Tax))
         FROM SalesInvoice 
         INNER JOIN Sales ON SalesInvoice.SaleID = Sales.SaleID 
         INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID 
         INNER JOIN Items ON Products.ItemID = Items.ItemID 
         RIGHT OUTER JOIN Sections ON Items.SectionID = Sections.SectionID
         WHERE SalesInvoice.IsActive = 1 
           AND (Sales.ReceivingStatus IS NULL OR Sales.ReceivingStatus = 1)  
           AND Sections.Name = Sections_1.Name  
        ), 0) AS TotalRevenues
FROM 
    Sections AS Sections_1

) R1;


END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllStatisticsPerDamagedGoods]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllStatisticsPerDamagedGoods]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message 
 
 Select    MainProductID as  ProductID,   Name,  MeasuringUnit, dbo.FormatNumberWithCommas(
					    ISNULL(dbo.fn_GetAmountOfGoodsDamagedForProduct(MainProductID, 0), 0)) AS Quantity,	 
						     dbo.FormatNumberWithCommas( ISNULL(dbo.fn_GetDamagedCostOfProduct(MainProductID, 0), 0)) AS TotalDamaged,
							 	CONCAT(CAST((SUM( ISNULL(dbo.fn_GetAmountOfGoodsDamagedForProduct(MainProductID, 0), 0)) / NULLIF(dbo.fn_GetTotalProductImports(MainProductID, MeasuringUnit, 0), 1)) * 100 AS DECIMAL(6, 2)), '%') AS PercentageOfDamaged,
							     ISNULL(dbo.FormatNumberWithCommas(dbo.fn_GetTotalProductImports(MainProductID,  MeasuringUnit, 0)), 0) AS ProductImports,
						 Item,    Section 
From(
SELECT DISTINCT Products.ProductID as MainProductID, Products.Name, (SELECT        MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID Where Units.ProductID = Products.ProductID and Units.DefaultUnit = 1 ) as MeasuringUnit , Items.Name AS Item, Sections.Name AS Section
FROM            Products INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID INNER JOIN
                         DamagedGoods ON Products.ProductID = DamagedGoods.ProductID INNER JOIN
                         MeasuringUnit ON DamagedGoods.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 
	)R1					 
	GROUP BY
    MainProductID,
    Name,
    MeasuringUnit,
    Item,
    Section;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllStatisticsPerDamagedGoodsInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllStatisticsPerDamagedGoodsInThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	 
 Select    MainProductID as  ProductID,   Name,  MeasuringUnit, dbo.FormatNumberWithCommas(
					   ISNULL(dbo.fn_GetAmountOfGoodsDamagedForProduct(MainProductID, 1), 0)) AS Quantity,	 
						      dbo.FormatNumberWithCommas(ISNULL(dbo.fn_GetDamagedCostOfProduct(MainProductID, 1), 0)) AS TotalDamaged,
							 	CONCAT(CAST((SUM( ISNULL(dbo.fn_GetAmountOfGoodsDamagedForProduct(MainProductID, 1), 0)) / NULLIF(dbo.fn_GetTotalProductImports(MainProductID, MeasuringUnit, 1), 1)) * 100 AS DECIMAL(6, 2)), '%') AS PercentageOfDamaged,
							     ISNULL(dbo.FormatNumberWithCommas(dbo.fn_GetTotalProductImports(MainProductID,  MeasuringUnit, 0)), 0) AS ProductImports,
						 Item,    Section 
From(
SELECT DISTINCT Products.ProductID as MainProductID, Products.Name, (SELECT        MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID Where Units.ProductID = Products.ProductID and Units.DefaultUnit = 1 ) as MeasuringUnit , Items.Name AS Item, Sections.Name AS Section
FROM            Products INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Sections ON Items.SectionID = Sections.SectionID INNER JOIN
                         DamagedGoods ON Products.ProductID = DamagedGoods.ProductID INNER JOIN
                         MeasuringUnit ON DamagedGoods.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 Where  YEAR(DamagedGoods.DateOfDamage) = YEAR(GETDATE())
	)R1					 
	GROUP BY
    MainProductID,
    Name,
    MeasuringUnit,
    Item,
    Section;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierAccountStatement]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllSupplierAccountStatement]
 @SupplierID  smallint
 WITH ENCRYPTION AS
BEGIN
SET NOCOUNT ON;
 SELECT  
    Settings.DefaultValueAsString, 
    dbo.GetArabicDate(SupplierAccountStatement.TransactionDate) as TransactionDate, 
    SupplierAccountStatement.OrderID, 
    Persons.Name, 
    dbo.FormatNumberWithCommas(SupplierAccountStatement.Amount) as Amount, 
    dbo.FormatNumberWithCommas(SupplierAccountStatement.Balance) as Balance, 
    SupplierAccountStatement.CheckID,
    SupplierAccountStatement.ID 
FROM     Employees INNER JOIN
                  Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                  Users ON Employees.EmployeeID = Users.EmployeeID RIGHT OUTER JOIN
                  Settings INNER JOIN
                  SupplierAccountStatement ON Settings.SettingID = SupplierAccountStatement.SettingID ON Users.UserID = SupplierAccountStatement.UserID
WHERE SupplierAccountStatement.SupplierID = @SupplierID 

UNION ALL

SELECT  
    'رصيد اخر المدة'  AS DefaultValueAsString,  
     dbo.GetArabicDate(GETDATE()) AS TransactionDate, 
    NULL AS SaleID, 
    NULL AS Name, 
    NULL AS Amount, 
     dbo.FormatNumberWithCommas((SELECT TOP 1 Balance FROM SupplierAccountStatement WHERE SupplierID = @SupplierID     ORDER BY ID DESC)) AS Balance, 
    NULL AS CheckID,
    (SELECT TOP 1 ID + 1 FROM SupplierAccountStatement WHERE SupplierID = @SupplierID  ORDER BY ID DESC) 

ORDER BY ID DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierAccountStatementByDate]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllSupplierAccountStatementByDate]
 @SupplierID  smallint,
 @StartDate date,
 @EndDate date
 WITH ENCRYPTION AS
BEGIN
SET NOCOUNT ON;
 SELECT  
    Settings.DefaultValueAsString, 
    dbo.GetArabicDate(SupplierAccountStatement.TransactionDate) as TransactionDate, 
    SupplierAccountStatement.OrderID, 
    Persons.Name, 
    dbo.FormatNumberWithCommas(SupplierAccountStatement.Amount) as Amount, 
    dbo.FormatNumberWithCommas(SupplierAccountStatement.Balance) as Balance, 
    SupplierAccountStatement.CheckID,
    SupplierAccountStatement.ID 
FROM     Employees INNER JOIN
                  Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                  Users ON Employees.EmployeeID = Users.EmployeeID RIGHT OUTER JOIN
                  Settings INNER JOIN
                  SupplierAccountStatement ON Settings.SettingID = SupplierAccountStatement.SettingID ON Users.UserID = SupplierAccountStatement.UserID
WHERE SupplierAccountStatement.SupplierID = @SupplierID 

UNION ALL

SELECT  
    'رصيد اخر المدة'  AS DefaultValueAsString,  
     dbo.GetArabicDate(GETDATE()) AS TransactionDate, 
    NULL AS SaleID, 
    NULL AS Name, 
    NULL AS Amount, 
     dbo.FormatNumberWithCommas((SELECT TOP 1 Balance FROM SupplierAccountStatement WHERE SupplierID = @SupplierID  AND TransactionDate BETWEEN @StartDate AND @EndDate  ORDER BY ID DESC)) AS Balance, 
    NULL AS CheckID,
    (SELECT TOP 1 ID + 1 FROM SupplierAccountStatement WHERE SupplierID = @SupplierID   AND SupplierAccountStatement.TransactionDate BETWEEN @StartDate AND @EndDate  ORDER BY ID DESC) 

ORDER BY ID DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierBankAccounts]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllSupplierBankAccounts]
 WITH ENCRYPTION AS
BEGIN
    SELECT        BanksAccounts.AccountID, Persons.Name, BanksAccounts.AccountNumber, Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID
WHERE  BanksAccounts.IsActive = 1 AND       BanksAccounts.IsPersonalAccount = 0
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierBankAccountsDeleted]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_GetAllSupplierBankAccountsDeleted]
 WITH ENCRYPTION AS
BEGIN
    SELECT        BanksAccounts.AccountID, Persons.Name, BanksAccounts.AccountNumber, Banks.Name AS BankName
FROM            Banks INNER JOIN
                         BanksAccounts ON Banks.BankID = BanksAccounts.BankID INNER JOIN
                         Persons ON BanksAccounts.PersonID = Persons.PersonID INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID
WHERE  BanksAccounts.IsActive = 0 AND       BanksAccounts.IsPersonalAccount = 0
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierOrdersProducts]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAllSupplierOrdersProducts]
@SupplierID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        Persons.Name, Products.Name AS ProductName, MeasuringUnit.MeasuringUnit,
sum( dbo.fn_GetAmountOfProduct(PurchaseInvoice.ProductID,  MeasuringUnit_1.MeasuringUnit, PurchaseInvoice.Amount)) AS ProductAmount,
Items.Name AS Item
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Orders ON Suppliers.SupplierID = Orders.SupplierID INNER JOIN
                         PurchaseInvoice ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Units ON Products.ProductID = Units.ProductID INNER JOIN
                         MeasuringUnit AS MeasuringUnit_1 ON MeasuringUnit_1.MeasuringUnitID = Units.MeasuringUnitID
						 WHERE     (Suppliers.SupplierID = @SupplierID) AND Orders.ReceivingStatus = 1 and (Units.DefaultUnit = 1)
						 group by
Suppliers.SupplierID, 
    Persons.Name, 
    Products.Name, 
    MeasuringUnit.MeasuringUnit, 
    Items.Name
	Order by   Products.Name
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierOrdersProductsInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetAllSupplierOrdersProductsInThisYear]
@SupplierID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        Persons.Name, Products.Name AS ProductName, MeasuringUnit.MeasuringUnit,
sum( dbo.fn_GetAmountOfProduct(PurchaseInvoice.ProductID,  MeasuringUnit_1.MeasuringUnit, PurchaseInvoice.Amount)) AS ProductAmount,
Items.Name AS Item
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         Orders ON Suppliers.SupplierID = Orders.SupplierID INNER JOIN
                         PurchaseInvoice ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                         Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID INNER JOIN
                         Units ON Products.ProductID = Units.ProductID INNER JOIN
                         MeasuringUnit AS MeasuringUnit_1 ON MeasuringUnit_1.MeasuringUnitID = Units.MeasuringUnitID
						 WHERE     (Suppliers.SupplierID = @SupplierID) AND Orders.ReceivingStatus = 1 and (Units.DefaultUnit = 1)  and  YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())
						 group by
Suppliers.SupplierID, 
    Persons.Name, 
    Products.Name, 
    MeasuringUnit.MeasuringUnit, 
    Items.Name
	Order by   Products.Name
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSuppliers]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


	CREATE PROCEDURE [dbo].[SP_GetAllSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    SELECT        dbo.Suppliers.SupplierID, dbo.Persons.Name,  dbo.FormatNumberWithCommas( dbo.Suppliers.TotalDebt) as TotalDebt , dbo.SupplierType.Name AS SupplierType, dbo.Persons.PhoneNumber
FROM            dbo.Persons INNER JOIN
                         dbo.Suppliers ON dbo.Persons.PersonID = dbo.Suppliers.PersonID INNER JOIN
                         dbo.SupplierType ON dbo.Suppliers.SupplierTypeID = dbo.SupplierType.SuppliersTypeID
WHERE        (dbo.Suppliers.IsActive = 1)
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSuppliersByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
------------------------------------------------------------------------------------
CREATE PROCEDURE [dbo].[SP_GetAllSuppliersByPage]
    @PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 15;

    
SELECT        dbo.Suppliers.SupplierID, dbo.Persons.Name, dbo.FormatNumberWithCommas( dbo.Suppliers.TotalDebt) as TotalDebt, dbo.SupplierType.Name AS SupplierType, dbo.Persons.PhoneNumber
FROM            dbo.Persons INNER JOIN
                         dbo.Suppliers ON dbo.Persons.PersonID = dbo.Suppliers.PersonID INNER JOIN
                         dbo.SupplierType ON dbo.Suppliers.SupplierTypeID = dbo.SupplierType.SuppliersTypeID
WHERE        (dbo.Suppliers.IsActive = 1)
   ORDER BY dbo.Suppliers.SupplierID ASC 

    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSupplierTypes]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllSupplierTypes]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT        SupplierType.SuppliersTypeID, SupplierType.Name, FORMAT(SUM(Orders.TotalPrice), 'N2')   AS TotalPrice, COUNT(Orders.TotalPrice) AS CountOfOrders
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID RIGHT OUTER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID
						 
						  group by  SupplierType.SuppliersTypeID , SupplierType.Name
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllTransportationExpensesDueFromSuppliers]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

	CREATE PROCEDURE [dbo].[SP_GetAllTransportationExpensesDueFromSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    
SELECT   Suppliers.SupplierID,     Persons.Name, SupplierType.Name AS SupplierType, Suppliers.TransportationExpenses
FROM            Persons INNER JOIN
                         Suppliers ON Persons.PersonID = Suppliers.PersonID INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID
						 where TransportationExpenses != 0
	order by TransportationExpenses desc ,   Persons.Name

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllTreasurys]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

	CREATE PROCEDURE [dbo].[SP_GetAllTreasurys]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
SELECT 
    TreasuryID, 
    Name, 
    FORMAT(Balance, 'N2') AS FormattedBalance
FROM 
    Treasurys
WHERE 
    IsActive = 1
ORDER BY 
    Name ASC;

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllUsers]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllUsers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT        Users.UserID, Persons.Name,  Positions.Name AS Position ,Users.IsActive --case Users.IsActive = 1 when  = 'نشط'  else  = 'معلق' 
FROM            Employees INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID
						 order by Users.IsActive desc , Users.UserID
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllVacationsRecord]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllVacationsRecord]
@PageNumber smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    

DECLARE @RowsPerPage AS tinyint;


SET @RowsPerPage = 5;

SELECT        Employees.EmployeeID, Persons.Name, VacationsRecords.StartDate, VacationsRecords.EndDate, VacationsRecords.ActualReturnDate, Positions.Name AS Position
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID INNER JOIN
                         VacationsRecords ON Employees.EmployeeID = VacationsRecords.EmployeeID

						 order by StartDate ASC


OFFSET (@PageNumber - 1) * @RowsPerPage ROWS

FETCH NEXT @RowsPerPage ROWS ONLY;



end;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllValuesOfOrdersPerSuppliers]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllValuesOfOrdersPerSuppliers]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT        Orders.SupplierID , Persons.Name , FORMAT(SUM(Orders.TotalPrice), 'N2') AS Amount, COUNT(Orders.SupplierID) AS NumberOfSales, 
 CAST(CAST(SUM(Orders.TotalPrice )  /
                             (SELECT        SUM(TotalPrice) AS Expr1
                               FROM            Orders where Orders.ReceivingStatus = 1) * 100 AS TINYINT) AS NVARCHAR(4)) + ' %' AS PercentSales , SupplierType.Name as SupplierType
FROM            Suppliers INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID INNER JOIN
                         Orders ON Suppliers.SupplierID = Orders.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID
						 Where Orders.ReceivingStatus = 1 
						 GROUP BY Orders.SupplierID , Persons.Name, SupplierType.Name 
						 ORDER BY SUM(Orders.TotalPrice) desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllValuesOfOrdersPerSuppliersInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllValuesOfOrdersPerSuppliersInThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT        Orders.SupplierID , Persons.Name , FORMAT(SUM(Orders.TotalPrice), 'N2') AS Amount, COUNT(Orders.SupplierID) AS NumberOfSales, 
 CAST(CAST(SUM(Orders.TotalPrice)/
                             (SELECT        SUM(TotalPrice) AS Expr1
                               FROM            Orders where Orders.ReceivingStatus = 1 and YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE()) )  * 100  AS TINYINT) AS NVARCHAR(4)) + ' %' AS PercentSales , SupplierType.Name as SupplierType
FROM            Suppliers INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID INNER JOIN
                         Orders ON Suppliers.SupplierID = Orders.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID
						 Where Orders.ReceivingStatus = 1  and YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())
						 GROUP BY Orders.SupplierID , Persons.Name, SupplierType.Name 
						 ORDER BY SUM(Orders.TotalPrice) desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllValuesOfPurchasesPerClients]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllValuesOfPurchasesPerClients]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


Select ClientIDID , Name, FORMAT(SUM(TotalPrice), 'N2') AS Amount , COUNT(ClientIDID) AS NumberOfSales,
CAST(CAST(SUM(TotalPrice) * 100 /
                             (
							 
							( (SELECT SUM(SalesInvoice.TotalPrice)
         FROM SalesInvoice 
         INNER JOIN Sales ON SalesInvoice.SaleID = Sales.SaleID 
         INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID 
         INNER JOIN Items ON Products.ItemID = Items.ItemID 
         RIGHT OUTER JOIN Sections ON Items.SectionID = Sections.SectionID
         WHERE SalesInvoice.IsActive = 1 and  (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) 
        )
		-
		(select SUM(Discount) from Sales Where Sales.ClientID = ClientIDID)
		
		
		)
		) AS TINYINT) AS NVARCHAR(4)) + ' %' AS PercentSales,
ClientTypes
From (
SELECT   Distinct     Clients.ClientID as ClientIDID, Persons.Name, Sales.TotalPrice, ClientTypes.Name AS ClientTypes
FROM            Sales INNER JOIN
                         Clients ON Sales.ClientID = Clients.ClientID INNER JOIN
                         ClientTypes ON Clients.ClientTypeID = ClientTypes.ClientTypeID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID  
						 Where SalesInvoice.IsActive = 1 and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1) 
)R1
						 GROUP BY  ClientIDID,Name,ClientTypes
						 ORDER BY SUM(TotalPrice) desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllValuesOfPurchasesPerClientsOnThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllValuesOfPurchasesPerClientsOnThisYear]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

						 
Select ClientIDID , Name, FORMAT(SUM(TotalPrice), 'N2') AS Amount , COUNT(ClientIDID) AS NumberOfSales,
CAST(CAST(SUM(TotalPrice) * 100 /
                             (
							 
							( (SELECT SUM(SalesInvoice.TotalPrice)
         FROM SalesInvoice 
         INNER JOIN Sales ON SalesInvoice.SaleID = Sales.SaleID 
         INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID 
         INNER JOIN Items ON Products.ItemID = Items.ItemID 
         RIGHT OUTER JOIN Sections ON Items.SectionID = Sections.SectionID
         WHERE SalesInvoice.IsActive = 1 and  (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)   and  YEAR(Sales.SaleDate) = YEAR(GETDATE()) 
        )
		-
		(select SUM(Discount) from Sales Where Sales.ClientID = ClientIDID  and  YEAR(Sales.SaleDate) = YEAR(GETDATE()) )
		
		
		)
		) AS TINYINT) AS NVARCHAR(4)) + ' %' AS PercentSales,
ClientTypes
From (
SELECT   Distinct     Clients.ClientID as ClientIDID, Persons.Name, Sales.TotalPrice, ClientTypes.Name AS ClientTypes
FROM            Sales INNER JOIN
                         Clients ON Sales.ClientID = Clients.ClientID INNER JOIN
                         ClientTypes ON Clients.ClientTypeID = ClientTypes.ClientTypeID INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID INNER JOIN
                         SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID  
						 Where SalesInvoice.IsActive = 1 and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  and  YEAR(Sales.SaleDate) = YEAR(GETDATE()) 
)R1
						 GROUP BY  ClientIDID,Name,ClientTypes
						 ORDER BY SUM(TotalPrice) desc

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllWareHouse]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT        _WareHouse.WareHouseID, _WareHouse.Name, Persons.Name AS EmployeeName, _WareHouse.PhoneNumber, _WareHouse.Address  
 


FROM            WareHouse as _WareHouse INNER JOIN
                         Employees ON _WareHouse.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllWareHousesNonExistentInProductByProductID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetAllWareHousesNonExistentInProductByProductID]
    @ProductName nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
	
SELECT WareHouse.WareHouseID, WareHouse.Name ,   CAST(0 AS bit) AS 'Select'
FROM WareHouse
WHERE WareHouse.WareHouseID NOT IN (
    SELECT WareHouseID
    FROM Products
    WHERE Products.Name = @ProductName);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllWareHouseWithinventoryCost]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


create PROCEDURE [dbo].[SP_GetAllWareHouseWithinventoryCost]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT        _WareHouse.WareHouseID, _WareHouse.Name, Persons.Name AS EmployeeName, _WareHouse.PhoneNumber, _WareHouse.Address ,
dbo.FormatNumberWithCommas(dbo.fn_GetInventoryValueOfTheWareHouse(_WareHouse.WareHouseID) ) AS InventoryCost


FROM            WareHouse as _WareHouse INNER JOIN
                         Employees ON _WareHouse.EmployeeID = Employees.EmployeeID INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllYourFurloughedEmployeesToday]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllYourFurloughedEmployeesToday]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

Select EmployeeID,Name,Position,Section,WorkStartTime,TimeIn ,WorkEndTime , TimeOut , UserNameForEntry,UserNameForExit 
From (
SELECT AttendanceAndDepartureDaily.AttendanceDate ,       Employees_1.EmployeeID, Persons_1.Name, Positions.Name AS Position, Sections.Name AS Section, dbo.FormatTime12Hour(Employees_1.WorkStartTime) AS WorkStartTime, 
                         dbo.FormatTime12Hour(AttendanceAndDepartureDaily.TimeIn) AS TimeIn, dbo.FormatTime12Hour(Employees_1.WorkEndTime) AS WorkEndTime, dbo.FormatTime12Hour(AttendanceAndDepartureDaily.TimeOut) AS TimeOut, 
                         CAST(CASE WHEN AttendanceAndDepartureDaily.AttendanceAndDepartureDailyID IS NULL THEN 0 ELSE 1 END AS BIT) AS StatusE, Persons.Name AS UserNameForEntry, Persons_2.Name AS UserNameForExit
FROM            Users AS Users_1 INNER JOIN
                         Employees AS Employees_2 ON Users_1.EmployeeID = Employees_2.EmployeeID INNER JOIN
                         Persons AS Persons_2 ON Employees_2.PersonID = Persons_2.PersonID FULL OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID FULL OUTER JOIN
                         Users INNER JOIN
                         AttendanceAndDepartureDaily ON Users.UserID = AttendanceAndDepartureDaily.UserIDForEntry ON Employees.EmployeeID = Users.EmployeeID ON 
                         Users_1.UserID = AttendanceAndDepartureDaily.UserIDForExit FULL OUTER JOIN
                         Persons AS Persons_1 INNER JOIN
                         Employees AS Employees_1 ON Persons_1.PersonID = Employees_1.PersonID INNER JOIN
                         Positions ON Employees_1.PositionID = Positions.PositionID INNER JOIN
                         Sections ON Positions.SectionsID = Sections.SectionID ON AttendanceAndDepartureDaily.EmployeeID = Employees_1.EmployeeID
WHERE        EXISTS
                             (SELECT        1 AS Expr1
                               FROM            MainAttendanceAndDeparture
                               WHERE        (CAST(TodaysDate AS DATE) = CAST(GETDATE() AS DATE))) AND (Employees_1.IsActive = 1) --AND (Employees_1.IsYouInVacation = 0)  -- AND (CAST(Employees_1.WorkStartTime AS TIME(0)) < CAST(GETDATE() AS TIME(0)))
		)R1
		Where StatusE = 1 and TimeOut is not null and R1.AttendanceDate =  CAST(GETDATE() AS DATE)
    ORDER BY 
      TimeOut,  WorkStartTime, Section, Position, Name, WorkEndTime;

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAmountExpensesForAllDepartments]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAmountExpensesForAllDepartments]
    @InThisyear BIT,
    @Amount DECIMAL(8,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Amount = SUM(ExpensesCustody.Amount)
    FROM Expenses 
    INNER JOIN ExpensesCustody ON Expenses.ExpenseID = ExpensesCustody.ExpenseID 
    LEFT OUTER JOIN Sections ON Expenses.SectionID = Sections.SectionID
    WHERE Expenses.SectionID IS NULL 
      AND (@InThisyear = 0 OR (@InThisyear = 1 AND YEAR(ExpensesCustody.DateOfOperation) = YEAR(GETDATE())))
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAmountOfProduct]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAmountOfProduct]
    @ProductID INT,
    @MeasuringUnitName NVARCHAR(70),
    @Quantity DECIMAL(11,3),
    @Amount DECIMAL(11,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Size SMALLINT;
        DECLARE @DivisionOrMultiplication BIT = 0;
        DECLARE @RankSize TINYINT;

        -- Determine the rank size of the specified measuring unit
        SELECT @RankSize = Units.RankSize
        FROM MeasuringUnit 
        INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
        INNER JOIN Products ON Units.ProductID = Products.ProductID 
        WHERE MeasuringUnit.MeasuringUnit = @MeasuringUnitName 
        AND Products.ProductID = @ProductID;

        -- Initialize @Amount
        SET @Amount = @Quantity;

         Declare 	@RankDefaultUnit  TINYINT;
    SELECT TOP 1 @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID 	
		order by RankSize desc


		if @RankDefaultUnit = @RankSize
        BEGIN
            -- No further calculations required; Commit and exit
            COMMIT;
            RETURN;
        END 

        -- Determine the rank size of the default unit
        SELECT @RankDefaultUnit = Units.RankSize
        FROM MeasuringUnit 
        INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
        INNER JOIN Products ON Units.ProductID = Products.ProductID 
        WHERE Units.DefaultUnit = 1 
        AND Products.ProductID = @ProductID;

        -- Adjust the quantity based on rank sizes
        IF @RankDefaultUnit < @RankSize 
        BEGIN
            WHILE @RankSize > 1 
            BEGIN  
                IF EXISTS (
                    SELECT 1
                    FROM Units 
                    WHERE Units.ProductID = @ProductID 
                    AND Units.DefaultUnit = 1
                    AND Units.RankSize = @RankSize
                )
                BEGIN
                    BREAK;
                END

                SELECT @Size = Units.Size
                FROM Units 
                WHERE Units.ProductID = @ProductID 
                AND Units.RankSize = @RankSize;

                SET @Amount = @Amount / @Size;
                SET @RankSize = @RankSize - 1;
            END
        END
        ELSE
        BEGIN
            SET @DivisionOrMultiplication = 1;
            SET @RankSize = 1;

            WHILE @RankDefaultUnit != 0
            BEGIN  
                SELECT @Size = Units.Size
                FROM Units 
                WHERE Units.ProductID = @ProductID 
                AND Units.RankSize = @RankSize;

                SET @Amount = @Amount * @Size;
                SET @RankSize = @RankSize + 1;
                SET @RankDefaultUnit = @RankDefaultUnit - 1;
            END
        END

        IF (@DivisionOrMultiplication = 1)
        BEGIN
           -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        -- Rollback only if an active transaction exists
        IF XACT_STATE() <> 0
        BEGIN
            ROLLBACK;
        END

        -- Log the error
        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        -- Re-throw the error to ensure proper error propagation
        THROW;
    END CATCH;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAmountOfProductByProduuctNameAndWareHouuseAndMeasuringUnitName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 CREATE PROCEDURE [dbo].[SP_GetAmountOfProductByProduuctNameAndWareHouuseAndMeasuringUnitName]
    @ProductName nvarchar(150),
    @MeasuringUnitName NVARCHAR(70),
	@WareHouseName NVARCHAR(150),
	@Amount DECIMAL(11,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN

     DECLARE @ProductID INT;

    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @ProductName,
        @MeasuringUnitName = @MeasuringUnitName,
        @WareHouse = @WareHouseName,
        @ProductID = @ProductID OUTPUT;



    EXEC dbo.SP_GetAmountOfProductForChangeMeasuringUnit
    @ProductID = @ProductID,
    @ToMeasuringUnitName = @MeasuringUnitName,
    @Amount = @Amount OUTPUT;



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAmountOfProductForChangeMeasuringUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAmountOfProductForChangeMeasuringUnit]
    @ProductID INT,
    @ToMeasuringUnitName NVARCHAR(70),
    @Amount DECIMAL(11,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @Size SMALLINT;
	DECLARE @DivisionOrMultiplication bit = 0;

	--    New  
	     DECLARE @RankSize TINYINT;
    SELECT @RankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName 
    AND Products.ProductID = @ProductID;

		 DECLARE   @Quantity DECIMAL(11, 2);
		 select @Quantity =  Amount From Products Where ProductID = @ProductID;

    SET @Amount = @Quantity;


    Declare 	@RankDefaultUnit  TINYINT;
    SELECT TOP 1 @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID 	
		order by RankSize desc


		 -- if DefaultUnit same @MeasuringUnitName
-- IF EXISTS(
--            SELECT Top 1 Units.DefaultUnit
--FROM Products
--INNER JOIN Units ON Products.ProductID = Units.ProductID
--INNER JOIN MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
--WHERE Units.DefaultUnit = 1 AND MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName 
--AND Products.ProductID = @ProductID)

if @RankDefaultUnit = @RankSize
        BEGIN
            return;
        END
	-----------------------------------------

	                -- Current

 
    --SELECT @RankDefaultUnit = Units.RankSize
    --FROM MeasuringUnit 
    --INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    --INNER JOIN Products ON Units.ProductID = Products.ProductID 
    --WHERE Units	.DefaultUnit = 1 
    --AND Products.ProductID = @ProductID;



	-- if <
	if  @RankDefaultUnit > @RankSize 
  BEGIN
 SET @DivisionOrMultiplication = 0;

	WHILE @RankDefaultUnit > 1 
    BEGIN  
	
        IF(
           @RankDefaultUnit = @RankSize 
        )
        BEGIN
            BREAK;
        END


        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankDefaultUnit;


        SET @Amount = @Amount / @Size;


        SET @RankDefaultUnit = @RankDefaultUnit - 1;
    END
  END
   else
  BEGIN
 SET @DivisionOrMultiplication = 1;
  WHILE @RankSize > @RankDefaultUnit
  BEGIN  

        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankSize;

      SET @Amount = @Amount * @Size;
	  
        SET @RankSize = @RankSize - 1;

    END

  END

  if (@DivisionOrMultiplication = 1)
    begin

 -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);

    end

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAmountOfProductForChangeMeasuringUnitWithQuantity]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAmountOfProductForChangeMeasuringUnitWithQuantity]
    @ProductID INT,
    @ToMeasuringUnitName NVARCHAR(70),
	@Quantity DECIMAL(11, 2),
    @Amount DECIMAL(11,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @Size SMALLINT;
		DECLARE @DivisionOrMultiplication bit = 0;
	--    New  
	     DECLARE @RankSize TINYINT;
    SELECT @RankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName 
    AND Products.ProductID = @ProductID;


    SET @Amount = @Quantity;

	
    Declare 	@RankDefaultUnit  TINYINT;
    SELECT TOP 1 @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE 
        Products.ProductID = @ProductID 	
		order by RankSize desc

		if @RankDefaultUnit = @RankSize
        BEGIN
            return;
        END
	-----------------------------------------

	                -- Current 
 
    SELECT @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE Units	.DefaultUnit = 1 
    AND Products.ProductID = @ProductID;



	-- if <
	if  @RankDefaultUnit > @RankSize 
  BEGIN
	WHILE @RankDefaultUnit > 1 
    BEGIN  
	
        IF(
           @RankDefaultUnit = @RankSize 
        )
        BEGIN
            BREAK;
        END


        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankDefaultUnit;


        SET @Amount = @Amount / @Size;


        SET @RankDefaultUnit = @RankDefaultUnit - 1;
    END
  END
   else
  BEGIN
   SET @DivisionOrMultiplication = 1;
  WHILE @RankSize > @RankDefaultUnit
  BEGIN  

        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankSize;

      SET @Amount = @Amount * @Size;
	  
        SET @RankSize = @RankSize - 1;

    END

  END
   if (@DivisionOrMultiplication = 1)
    begin

 -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);

    end
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity]
    @ProductID INT,
    @FromMeasuringUnitName NVARCHAR(70),
    @ToMeasuringUnitName NVARCHAR(70),
	@Quantity DECIMAL(11, 3),
    @Amount DECIMAL(11,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @Size SMALLINT;
		DECLARE @DivisionOrMultiplication bit = 0;

	--    From  
	     DECLARE @VFromRankSize TINYINT;
    SELECT @VFromRankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @FromMeasuringUnitName 
    AND Products.ProductID = @ProductID;

		--    To  
	     DECLARE @VToRankSize TINYINT;
    SELECT @VToRankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName 
    AND Products.ProductID = @ProductID;




    SET @Amount = @Quantity;

	-- if DefaultUnit same @MeasuringUnitName
 IF ( @VFromRankSize = @VToRankSize  )
        BEGIN
            return;
        END
	-----------------------------------------


  
  IF @VFromRankSize > @VToRankSize 
  BEGIN
	WHILE  @VFromRankSize > @VToRankSize 
    BEGIN  
	
        IF(
           @VFromRankSize = @VToRankSize 
        )
        BEGIN
            BREAK;
        END


        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @VFromRankSize;

        SET @Amount = @Amount / @Size;

        SET @VFromRankSize = @VFromRankSize - 1;
    END
  END
   else
  BEGIN
   SET @DivisionOrMultiplication = 1;
  WHILE @VFromRankSize < @VToRankSize 

  BEGIN  

        IF(
           @VFromRankSize = @VToRankSize 
        )
        BEGIN
            BREAK;
        END
    
	   SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @VToRankSize;

      SET @Amount = @Amount * @Size;
	  
        SET @VToRankSize = @VToRankSize - 1;

    END

  END

    if (@DivisionOrMultiplication = 1)
    begin

 -- SET @Amount = CEILING(@Amount); if result = 50.1 = 51 !!
		    SET @Amount = ROUND(@Amount,0);

    end

END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAnyProductIDByProductNameOnly]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetAnyProductIDByProductNameOnly]
    @Name NVARCHAR(150),
    @ProductID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT Top 1
        @ProductID = Products.ProductID
    FROM 
        WareHouse
    INNER JOIN 
        Products 
    ON 
        WareHouse.WareHouseID = Products.WareHouseID
    WHERE 
        Products.Name = @Name  
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetBalanceInAccountByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetBalanceInAccountByID]
    @AccountID smallint,
    @Balance decimal(13,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Balance = BanksAccounts.Balance
    FROM BanksAccounts
    WHERE AccountID = @AccountID;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetBalanceInTreasuryByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetBalanceInTreasuryByID]
    @TreasuryID smallint,
    @Balance decimal(14,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Balance = Treasurys.Balance
    FROM Treasurys
    WHERE Treasurys.TreasuryID = @TreasuryID;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetBankIDByNam]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 CREATE PROCEDURE [dbo].[SP_GetBankIDByNam]

    @BankName nvarchar(150),
	@BankID tinyint OUTPUT
 WITH ENCRYPTION AS
BEGIN

   



        SET @BankID = (SELECT        BankID
FROM            Banks where Name =@BankName );



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetBankNamByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 create PROCEDURE [dbo].[SP_GetBankNamByID]

    @BankID tinyint,
	@BankName nvarchar(150) OUTPUT
 WITH ENCRYPTION AS
BEGIN

   



        SET @BankName = (SELECT Banks.Name
FROM        Banks    Where Banks.BankID = @BankID);



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetClientIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetClientIDByName]
    @ClientName NVARCHAR(200),
    @ClientID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT    @ClientID =    Clients.ClientID
FROM            Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID
						 Where Persons.Name = @ClientName;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetClientTypeIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetClientTypeIDByName]
    @ClientTypeName NVARCHAR(100),
    @ClientTypeID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    SELECT @ClientTypeID = ClientTypeID
    FROM ClientTypes
    WHERE Name = @ClientTypeName;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetDefaultLanguage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 create PROCEDURE [dbo].[SP_GetDefaultLanguage]
 
    @Value nvarchar(150)OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SELECT  @Value = [DefaultValueAsString] FROM Settings WHERE Settings.SettingID = 54;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetDefaultPathForBackup]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 create PROCEDURE [dbo].[SP_GetDefaultPathForBackup]
    @backupPath nvarchar(150)OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SELECT  @backupPath = [DefaultValueAsString] FROM Settings WHERE SettingID = 11;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetDeptAmountForSupllierByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetDeptAmountForSupllierByID]
    @SupplierID smallint,
    @DeptAmount decimal(12,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT    @DeptAmount =    Suppliers.TotalDebt
FROM            Suppliers 
						 Where Suppliers.SupplierID = @SupplierID;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetDeservedAmountForClientByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetDeservedAmountForClientByID]
    @ClientID int,
    @DeservedAmount decimal(12,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT    @DeservedAmount =    Clients.DeservedAmount
FROM            Clients 
						 Where Clients.ClientID = @ClientID;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetDurationOfDaysToReturnGoods]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetDurationOfDaysToReturnGoods]
   @Days smallint  OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Days = DefaultValue From  Settings
    WHERE SettingID = 1;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetEmployeeIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 CREATE PROCEDURE [dbo].[SP_GetEmployeeIDByName]

    @Name nvarchar(200),
	@EmployeeID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN

   



        SET @EmployeeID = (SELECT     Top 1   Employees.EmployeeID
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID Where Persons.Name = @Name);



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetExpiryDateByProductName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetExpiryDateByProductName]
    @ProductName nvarchar(150),
	@ExipryDate smallint OUTPUT,
	@ShelfLifeUnit tinyint OUTPUT

 WITH ENCRYPTION AS
BEGIN

        (select Top 1  @ExipryDate = ExipryDate  , @ShelfLifeUnit = ShelfLifeUnit from Products Where Products.Name = @ProductName);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetHistoryPricesByProductID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetHistoryPricesByProductID]
	@ProductID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
  
	
	SELECT
    MeasuringUnit.MeasuringUnit AS UnitName,
    PriceOfProducts.Price As 'From',
    (
        SELECT TOP 1
            InnerPriceOfProducts.Price
        FROM.
            PriceOfProducts AS InnerPriceOfProducts
        INNER JOIN
            Units AS InnerUnits ON InnerPriceOfProducts.UnitID = InnerUnits.UnitID
        INNER JOIN
            MeasuringUnit AS InnerMeasuringUnit ON InnerUnits.MeasuringUnitID = InnerMeasuringUnit.MeasuringUnitID

        WHERE InnerPriceOfProducts.ProductID = Products.ProductID
            AND InnerMeasuringUnit.MeasuringUnit = MeasuringUnit.MeasuringUnit
            AND InnerPriceOfProducts.PriceID > PriceOfProducts.PriceID
    ) AS 'To',
    dbo.GetArabicDate(PriceOfProducts.FromDate) FromDate,
    dbo.GetArabicDate(PriceOfProducts.EndDate) EndDate
FROM
    MeasuringUnit
INNER JOIN
    Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID
INNER JOIN
    Products ON Units.ProductID = Products.ProductID
INNER JOIN
    PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID AND Products.ProductID = PriceOfProducts.ProductID
WHERE														  
   PriceOfProducts.EndDate is not null and  Products.ProductID = @ProductID
	Order By PriceOfProducts.PriceID DESC

END;

GO
/****** Object:  StoredProcedure [dbo].[SP_GetHistoryPricesByProductIDByPage]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetHistoryPricesByProductIDByPage]
    @PageNumber smallint,
	@ProductID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 
    
    DECLARE @RowsPerPage AS tinyint;

    SET @RowsPerPage = 10;
	
	SELECT
    MeasuringUnit.MeasuringUnit AS UnitName,
    PriceOfProducts.Price As 'From',
    (
        SELECT TOP 1
            InnerPriceOfProducts.Price
        FROM.
            PriceOfProducts AS InnerPriceOfProducts
        INNER JOIN
            Units AS InnerUnits ON InnerPriceOfProducts.UnitID = InnerUnits.UnitID
        INNER JOIN
            MeasuringUnit AS InnerMeasuringUnit ON InnerUnits.MeasuringUnitID = InnerMeasuringUnit.MeasuringUnitID

        WHERE InnerPriceOfProducts.ProductID = Products.ProductID
            AND InnerMeasuringUnit.MeasuringUnit = MeasuringUnit.MeasuringUnit
            AND InnerPriceOfProducts.PriceID > PriceOfProducts.PriceID
    ) AS 'To',
    dbo.GetArabicDate(PriceOfProducts.FromDate) FromDate,
    dbo.GetArabicDate(PriceOfProducts.EndDate) EndDate
FROM
    MeasuringUnit
INNER JOIN
    Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID
INNER JOIN
    Products ON Units.ProductID = Products.ProductID
INNER JOIN
    PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID AND Products.ProductID = PriceOfProducts.ProductID
WHERE														  
    PriceOfProducts.EndDate is not null and  Products.ProductID = @ProductID
	Order By PriceOfProducts.PriceID DESC



    OFFSET (@PageNumber - 1) * @RowsPerPage ROWS
    FETCH NEXT @RowsPerPage ROWS ONLY;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetIBANNumberByAccountID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 Create PROCEDURE [dbo].[SP_GetIBANNumberByAccountID]

    @AccountID smallint,
	@IBAN nvarchar(34) OUTPUT
 WITH ENCRYPTION AS
BEGIN

        SET @IBAN = (Select IBAN From BanksAccounts Where AccountID = @AccountID);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetInvoiceForTheReturnOfGoods]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetInvoiceForTheReturnOfGoods]
    @GoodsReturnedID int
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; 

SELECT        Products.ProductID, Products.Name, Items.Name AS Item, GoodsReturnedinvoice.Quantity, MeasuringUnit.MeasuringUnit,
WareHouse.Name AS WareHouse
FROM            GoodsReturnedinvoice INNER JOIN
                         Products ON GoodsReturnedinvoice.ProductID = Products.ProductID INNER JOIN
                         MeasuringUnit ON GoodsReturnedinvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Items ON Products.ItemID = Items.ItemID
						 Where GoodsReturnedinvoice.GoodsReturnedID = @GoodsReturnedID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetItemIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 Create PROCEDURE [dbo].[SP_GetItemIDByName]

    @Name nvarchar(100),
	@ItemID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN

   



        SET @ItemID = (SELECT     Top 1   Items.ItemID
FROM        Items    Where Items.Name = @Name);



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetLastPurchasePriceForProduct]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetLastPurchasePriceForProduct]
    @ProductID INT,
    @MeasuringUnitName NVARCHAR(70),
    @NewPrice DECIMAL(11,2),
    @Price DECIMAL(11,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @Size SMALLINT;


	     DECLARE @RankSize TINYINT;
    SELECT @RankSize = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE MeasuringUnit.MeasuringUnit = @MeasuringUnitName 
    AND Products.ProductID = @ProductID;

	     Declare 	@RankDefaultUnit  TINYINT;
 
    SELECT @RankDefaultUnit = Units.RankSize
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE Units	.DefaultUnit = 1 
    AND Products.ProductID = @ProductID;


	if  @RankDefaultUnit = @RankSize and @NewPrice is not null 
	begin
	
  set @Price = @NewPrice;
  	return;
	end	


   if @NewPrice is null 
   begin

SELECT   @NewPrice = PurchasingPrice
FROM            Products
						 Where Products.ProductID = @ProductID


  set @Price = @NewPrice;

      if  @RankDefaultUnit = @RankSize
	begin
  	return;
	end	

	  	if  @RankDefaultUnit < @RankSize 
  BEGIN
	WHILE @RankSize != 0 
    BEGIN

        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankSize;


        SET @Price = @Price / @Size;

        SET @RankSize = @RankSize - 1;
    END
  END
   else
  BEGIN
  WHILE @RankDefaultUnit != 0
    BEGIN

	
        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankDefaultUnit;


      SET @Price = @Price * @Size;

		SET @RankDefaultUnit = @RankDefaultUnit - 1;


    END

  END

  return;

   end


  set @Price = @NewPrice;


	if  @RankDefaultUnit > @RankSize 
  BEGIN
  Set @RankSize = 1 ;
	WHILE @RankDefaultUnit != 0 
    BEGIN

        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankSize;


        SET @Price = @Price / @Size;

		Set @RankDefaultUnit = @RankDefaultUnit - 1;
        SET @RankSize = @RankSize + 1;
    END
  END
   else
  BEGIN  

    Set	@RankDefaultUnit = @RankSize;
    SET @RankSize = 1
  WHILE @RankDefaultUnit != 0
    BEGIN  
	 
	
        SELECT @Size = Units.Size
        FROM Units 
        WHERE Units.ProductID = @ProductID 
        AND Units.RankSize = @RankSize;


      SET @Price = @Price * @Size;


        SET @RankSize = @RankSize + 1;
		SET @RankDefaultUnit = @RankDefaultUnit - 1;


    END

  END
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetLastPurchasePriceForProductByProductName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetLastPurchasePriceForProductByProductName]
    @ProductName  NVARCHAR(70),  
	@MeasuringUnitName NVARCHAR(70),
	@WareHouse NVARCHAR(150),

    @NewPrice DECIMAL(11,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

	        DECLARE @ProductID INT;
	EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @ProductName,
        @MeasuringUnitName = @MeasuringUnitName,
        @WareHouse = @WareHouse,
        @ProductID = @ProductID OUTPUT;


        EXEC dbo.SP_GetLastPurchasePriceForProduct
            @ProductID = @ProductID,
            @MeasuringUnitName = @MeasuringUnitName,
            @NewPrice = null,
            @Price = @NewPrice OUTPUT;

  
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetMainMeasuringUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetMainMeasuringUnit]
   @ProductID int,
    @MeasuringUnit int OUTPUT

 WITH ENCRYPTION AS
BEGIN

	SELECT     @MeasuringUnit =  Units.MeasuringUnitID
FROM            Units INNER JOIN
                         PriceOfProducts ON Units.UnitID = PriceOfProducts.UnitID
Where PriceOfProducts.ProductID = @ProductID and DefaultUnit = 1 

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetMeasuringUnitByProductName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


 Create PROCEDURE [dbo].[SP_GetMeasuringUnitByProductName]
    @ProductName nvarchar(150),
	@MeasuringUnit nvarchar(70) OUTPUT
 WITH ENCRYPTION AS
BEGIN

        SET @MeasuringUnit = (SELECT  top 1       MeasuringUnit.MeasuringUnit
FROM            Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 Where Products.Name = @ProductName and Units.DefaultUnit = 1);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetMeasuringUnitIDByUnitName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


Create PROCEDURE [dbo].[SP_GetMeasuringUnitIDByUnitName]
    @MeasuringUnit NVARCHAR(70),
    @MeasuringUnitID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    SELECT @MeasuringUnitID = MeasuringUnitID
    FROM MeasuringUnit
    WHERE MeasuringUnit = @MeasuringUnit;
END

  
GO
/****** Object:  StoredProcedure [dbo].[SP_GetMinimumPriceForProductForSale]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetMinimumPriceForProductForSale]
    @ProductName NVARCHAR(150),
    @MeasuringUnit NVARCHAR(70),
    @WareHouse  nvarchar(150),
    @Price decimal(8,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT  top 1 @Price  =     PriceOfProducts.LowestPrice
FROM            Products INNER JOIN
                         PriceOfProducts ON Products.ProductID = PriceOfProducts.ProductID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         Units ON Products.ProductID = Units.ProductID AND PriceOfProducts.UnitID = Units.UnitID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 Where Products.Name = @ProductName and PriceOfProducts.IsActive = 1 and MeasuringUnit.MeasuringUnit = @MeasuringUnit And WareHouse.Name = @WareHouse


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetPhoneNumberByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_GetPhoneNumberByName]
    @Name NVARCHAR(200) ,
    @PhoneNumber NVARCHAR(20) OUTPUT

 WITH ENCRYPTION AS
BEGIN
    SELECT 
        @PhoneNumber = [PhoneNumber]
    FROM [dbo].[Persons]
    WHERE [Name] = @Name;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetPositionIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetPositionIDByName]
    @PositionName NVARCHAR(200),
    @PositionID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT @PositionID = PositionID
    FROM Positions
    WHERE Name = @PositionName;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetPriceOfProductByProductNameAndMeasuringUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetPriceOfProductByProductNameAndMeasuringUnit]
    @ProductName NVARCHAR(150),
    @MeasuringUnit NVARCHAR(70),
	@WareHouse NVARCHAR(150),
    @Price decimal(8,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT   Top 1 @Price =   PriceOfProducts.Price
FROM            Products INNER JOIN
                         PriceOfProducts ON Products.ProductID = PriceOfProducts.ProductID INNER JOIN
                         Units ON Products.ProductID = Units.ProductID AND PriceOfProducts.UnitID = Units.UnitID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
						 Where Products.Name = @ProductName and PriceOfProducts.IsActive = 1 and MeasuringUnit.MeasuringUnit = @MeasuringUnit And  WareHouse.Name = @WareHouse


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetProductIDByNameAndMeasuringUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetProductIDByNameAndMeasuringUnit]
    @ProductName NVARCHAR(150),
    @MeasuringUnitName NVARCHAR(70),
	@WareHouse  nvarchar(150),
    @ProductID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

       SELECT TOP 1 @ProductID = Products.ProductID
       FROM            Products INNER JOIN
                         Units ON Products.ProductID = Units.ProductID INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
    WHERE Products.IsActive = 1 
      AND Products.Name = @ProductName
      AND MeasuringUnit.MeasuringUnit = @MeasuringUnitName
	  And WareHouse.Name = @WareHouse

END


GO
/****** Object:  StoredProcedure [dbo].[SP_GetProductIDByProductNameAndWareHouuseName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetProductIDByProductNameAndWareHouuseName]
    @Name NVARCHAR(150),
    @WareHouse NVARCHAR(150),
    @ProductID INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        @ProductID = Products.ProductID
    FROM 
        WareHouse
    INNER JOIN 
        Products 
    ON 
        WareHouse.WareHouseID = Products.WareHouseID
    WHERE 
        Products.Name = @Name  -- Use @Name parameter here
        AND WareHouse.Name = @WareHouse 
        AND Products.IsActive = 1;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetQuantityPreviouslySold]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetQuantityPreviouslySold] 
    @SaleID INT,
    @ProductName NVARCHAR(150),
    @MeasuringUnit NVARCHAR(70),
    @Quantity DECIMAL(11, 3) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @VProductID INT;

    SELECT TOP 1 @VProductID = Products.ProductID
    FROM SalesInvoice 
    INNER JOIN Products ON SalesInvoice.ProductID = Products.ProductID
    WHERE SalesInvoice.SaleID = @SaleID AND Products.Name = @ProductName;

    


    IF @Quantity IS NULL
    BEGIN
        SET @Quantity = 0;
    END

    -- Calculate the quantity using the provided function
    SELECT @Quantity = @Quantity + ISNULL(
        dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
            @VProductID, -- @ProductID
            MeasuringUnit.MeasuringUnit, -- @FromMeasuringUnitName
            @MeasuringUnit, -- @ToMeasuringUnitName
            CAST(SalesInvoice.Amount AS DECIMAL(11, 3)) -- @Quantity
        ), 
        0) -- handle NULL from the function call
    FROM Sales
    INNER JOIN SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID
    INNER JOIN MeasuringUnit ON SalesInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
    WHERE Sales.SaleID = @SaleID AND SalesInvoice.ProductID = @VProductID and SalesInvoice.IsActive = 1
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetRemainingQuantity]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 CREATE PROCEDURE [dbo].[SP_GetRemainingQuantity]
    @ProductName nvarchar(150),
    @ToMeasuringUnit NVARCHAR(70),
	@WareHouseName NVARCHAR(150),
	@MeasuringUnit1 NVARCHAR(70),
	@AmountForMeasuringUnit1 DECIMAL(11,3) ,

	@MeasuringUnit2 NVARCHAR(70),
	@AmountForMeasuringUnit2 DECIMAL(11,3) ,

	@MeasuringUnit3 NVARCHAR(70),
	@AmountForMeasuringUnit3 DECIMAL(11,3) ,

	@MeasuringUnit4 NVARCHAR(70),
	@AmountForMeasuringUnit4 DECIMAL(11,3) ,

	@Amount DECIMAL(11,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN

     DECLARE @ProductID INT;
     DECLARE @SmallestUnitOfMeasurement NVARCHAR(70); 


    -- Get ProductID using a stored procedure
    EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @ProductName,
        @MeasuringUnitName = @ToMeasuringUnit,
        @WareHouse = @WareHouseName,
        @ProductID = @ProductID OUTPUT;


		     DECLARE @VAllQuantity  DECIMAL(11,3);

			 if @MeasuringUnit4 is not null
			 begin
               EXEC dbo.SP_GetAmountOfProductForChangeMeasuringUnit
               @ProductID = @ProductID,
               @ToMeasuringUnitName = @MeasuringUnit4,
               @Amount = @VAllQuantity OUTPUT;
			  set @SmallestUnitOfMeasurement = @MeasuringUnit4;
	         end

			 else if @MeasuringUnit3 is not null
			 begin
               EXEC dbo.SP_GetAmountOfProductForChangeMeasuringUnit
               @ProductID = @ProductID,
               @ToMeasuringUnitName = @MeasuringUnit3,
               @Amount = @VAllQuantity OUTPUT;
			   set @SmallestUnitOfMeasurement = @MeasuringUnit3;
	         end

			 else if @MeasuringUnit2 is not null
			 begin
               EXEC dbo.SP_GetAmountOfProductForChangeMeasuringUnit
               @ProductID = @ProductID,
               @ToMeasuringUnitName = @MeasuringUnit2,
               @Amount = @VAllQuantity OUTPUT;
		  	   set @SmallestUnitOfMeasurement = @MeasuringUnit2;
	         end

			 else if @MeasuringUnit1 is not null
			 begin
               EXEC dbo.SP_GetAmountOfProductForChangeMeasuringUnit
               @ProductID = @ProductID,
               @ToMeasuringUnitName = @MeasuringUnit1,
               @Amount = @VAllQuantity OUTPUT;
			   set @SmallestUnitOfMeasurement = @MeasuringUnit1;
	         end

			 ----------------------------------------------------------------------

			  DECLARE @VQuantitySend  DECIMAL(11,3);
			  DECLARE @VTemp  DECIMAL(11,3);
			   set @VQuantitySend = 0;
			    set @VTemp = 0;


		      if @MeasuringUnit4 is not null
			 begin
	  		EXEC dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity
			 @ProductID = @ProductID,
			 @FromMeasuringUnitName = @MeasuringUnit4,
             @ToMeasuringUnitName  = @SmallestUnitOfMeasurement,
	         @Quantity = @AmountForMeasuringUnit4,
             @Amount = @VTemp OUTPUT;
			 set @VQuantitySend = @VQuantitySend + @VTemp;
			 end


			  if @MeasuringUnit3 is not null
			 begin
	  		EXEC dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity
			 @ProductID = @ProductID,
			 @FromMeasuringUnitName = @MeasuringUnit3,
             @ToMeasuringUnitName  = @SmallestUnitOfMeasurement,
	         @Quantity = @AmountForMeasuringUnit3,
             @Amount = @VTemp OUTPUT;
			 set @VQuantitySend = @VQuantitySend + @VTemp;
			 end


			  if @MeasuringUnit2 is not null
			 begin
	  		EXEC dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity
			 @ProductID = @ProductID,
			 @FromMeasuringUnitName = @MeasuringUnit2,
             @ToMeasuringUnitName  = @SmallestUnitOfMeasurement,
	         @Quantity = @AmountForMeasuringUnit2,
             @Amount = @VTemp OUTPUT;
			 set @VQuantitySend = @VQuantitySend + @VTemp;
			 end


		      if @MeasuringUnit1 is not null
			 begin
	  		EXEC dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity
			 @ProductID = @ProductID,
			 @FromMeasuringUnitName = @MeasuringUnit1,
             @ToMeasuringUnitName  = @SmallestUnitOfMeasurement,
	         @Quantity = @AmountForMeasuringUnit1,
             @Amount = @VTemp OUTPUT;
			 set @VQuantitySend = @VQuantitySend + @VTemp;
			 end

			 -- Remaining
			 set @Amount = @VAllQuantity - @VQuantitySend;

			 if @ToMeasuringUnit != @SmallestUnitOfMeasurement
	  		 begin
	  		EXEC dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity
			 @ProductID = @ProductID,
			 @FromMeasuringUnitName = @SmallestUnitOfMeasurement,
             @ToMeasuringUnitName  = @ToMeasuringUnit,
	         @Quantity = @Amount,
             @Amount = @Amount OUTPUT;
			 end

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetSAllOrdersByUserID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetSAllOrdersByUserID]
@UserID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	

SELECT        Orders.OrderID, Orders.ProcessName, Persons.Name as SupplierName, FORMAT(Orders.TotalPrice, 'N2') AS Amount,  dbo.GetArabicDate(Orders.ActualReceiptDate), WareHouse.Name AS WareHouse, SupplierType.Name AS SupplierType
FROM            Orders INNER JOIN
                         Suppliers ON Orders.SupplierID = Suppliers.SupplierID INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID INNER JOIN
                         SupplierType ON Suppliers.SupplierTypeID = SupplierType.SuppliersTypeID
						 WHERE        (Orders.UserID = @UserID) AND (Orders.ReceivingStatus = 1)
ORDER BY ActualReceiptDate DESC

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetSAllSalesByUserID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetSAllSalesByUserID]
@UserID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	
	SELECT   distinct     Sales.SaleID, Sales.ProcessName, Persons.Name AS ClientName, FORMAT(Sales.TotalPrice, 'N2') AS Amount, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, WareHouse.Name AS WareHouse, Sales.Discount
FROM            SalesInvoice INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID ON SalesInvoice.SaleID = Sales.SaleID LEFT OUTER JOIN
                         Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID ON Sales.ClientID = Clients.ClientID
WHERE        (Sales.UserID = @UserID) AND (SalesInvoice.IsActive = 1) and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  
ORDER BY SaleDate DESC
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetSAllSalesByUserIDInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetSAllSalesByUserIDInThisYear]
@UserID smallint
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message
	
	SELECT   distinct     Sales.SaleID, Sales.ProcessName, Persons.Name AS ClientName, FORMAT(Sales.TotalPrice, 'N2') AS Amount, dbo.GetArabicDate(Sales.SaleDate) AS SaleDate, WareHouse.Name AS WareHouse, Sales.Discount
FROM            SalesInvoice INNER JOIN
                         Sales INNER JOIN
                         WareHouse ON Sales.WareHouseID = WareHouse.WareHouseID ON SalesInvoice.SaleID = Sales.SaleID LEFT OUTER JOIN
                         Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID ON Sales.ClientID = Clients.ClientID 
WHERE        (Sales.UserID = @UserID) AND (SalesInvoice.IsActive = 1) and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)    and YEAR(Sales.SaleDate) = YEAR(GETDATE())  -- Filter to only include sales from the current year
ORDER BY SaleDate DESC
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetSectionIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 CREATE PROCEDURE [dbo].[SP_GetSectionIDByName]

    @Name nvarchar(50),
	@SectionID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN

   
        SET @SectionID = (SELECT     Top 1   Sections.SectionID
FROM            Sections Where Sections.Name = @Name);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetStatisticsForEmployeeAttendance]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetStatisticsForEmployeeAttendance]
@Mounth TINYINT,
@Year smallINT
 WITH ENCRYPTION AS
BEGIN
   SET NOCOUNT ON;

DECLARE @StartDate DATE;
DECLARE @EndDate DATE;

SET @StartDate = DATEFROMPARTS(@Year, @Mounth, 1);
SET @EndDate = EOMONTH(@StartDate);

SELECT EmployeeID,	Name	,Position,	Section	,NumberOfDaysOfAttendance,	NumberOfWorkingDays,	NumberOfVacationsDays,
		(select Top 1 Positions.NumberOfVacationsDays from Positions  where Name = Position) as NumberOfVacationsDays
,StatusEmployee, 
    CASE 
        WHEN NumberOfWorkingDays = 0 THEN '0.00 %'
        ELSE FORMAT((CAST(NumberOfDaysOfAttendance AS DECIMAL(6,2)) / 
                     CAST(NumberOfWorkingDays AS DECIMAL(6,2))) * 100, 'N2') + ' %'
    END AS AttendanceRate
FROM (
    SELECT 
        Employees.EmployeeID, 
        Persons.Name,    
        Positions.Name AS Position, 
        Sections.Name AS Section, 
        COUNT(AttendanceAndDepartureDaily.MainAttendanceID) AS NumberOfDaysOfAttendance, 
        (SELECT COUNT(*)
         FROM MainAttendanceAndDeparture 
         WHERE MainAttendanceAndDeparture.TodaysDate >=  
               (SELECT TOP 1 Persons.DateAdded
                FROM Employees AS _Employees
                INNER JOIN Persons ON _Employees.PersonID = Persons.PersonID 
                WHERE _Employees.EmployeeID = Employees.EmployeeID)   
           AND MainAttendanceAndDeparture.TodaysDate BETWEEN @StartDate AND @EndDate) -
        ISNULL(
            (SELECT SUM(DATEDIFF(DAY, StartDate, ActualReturnDate) + 1)
             FROM VacationsRecords
             WHERE EmployeeID = Employees.EmployeeID 
               AND StartDate BETWEEN @StartDate AND @EndDate
            ), 0
        ) AS NumberOfWorkingDays, 
		 (SELECT SUM(DATEDIFF(DAY, StartDate, ActualReturnDate) + 1)
             FROM VacationsRecords
             WHERE EmployeeID = Employees.EmployeeID 
               AND StartDate BETWEEN @StartDate AND @EndDate
            
        ) AS NumberOfVacationsDays
		, 
        CASE 
            WHEN Employees.IsActive = 1 THEN 'نشط'
            ELSE 'مستقيل'
        END AS StatusEmployee
    FROM 
        AttendanceAndDepartureDaily 
    RIGHT OUTER JOIN
        MainAttendanceAndDeparture ON AttendanceAndDepartureDaily.MainAttendanceID = MainAttendanceAndDeparture.MainAttendanceID 
    LEFT OUTER JOIN
        Persons INNER JOIN
        Employees ON Persons.PersonID = Employees.PersonID 
    INNER JOIN
        Sections INNER JOIN
        Positions ON Sections.SectionID = Positions.SectionsID 
        ON Employees.PositionID = Positions.PositionID 
        ON AttendanceAndDepartureDaily.EmployeeID = Employees.EmployeeID
    WHERE 
        MainAttendanceAndDeparture.TodaysDate BETWEEN @StartDate AND @EndDate
    GROUP BY
        Employees.IsActive, 
        Employees.EmployeeID, 
        Persons.Name, 
        Positions.Name, 
        Sections.Name
) R1
Where R1.EmployeeID is not null
;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetStatisticsPerUsersForOrders]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetStatisticsPerUsersForOrders]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message


SELECT        Orders.UserID, Persons.Name,
 FORMAT(SUM(Orders.TotalPrice), 'N2') AS Total, CAST(CAST(SUM(Orders.TotalPrice) * 100 /
                             (SELECT        SUM(TotalPrice) AS Expr1
                               FROM            Orders
                               WHERE        (Orders.ReceivingStatus = 1 
							   )) AS TINYINT) AS NVARCHAR(4)) + ' %' AS PercentSales, Positions.Name AS Position,
Users.IsActive
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID INNER JOIN
                         Users ON Employees.EmployeeID = Users.EmployeeID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID LEFT OUTER JOIN
                         Orders ON Users.UserID = Orders.UserID
						 WHERE        (Orders.ReceivingStatus = 1)
GROUP BY Orders.UserID, Persons.Name, Users.IsActive, Positions.Name
ORDER BY Users.IsActive , Total


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetStatisticsPerUsersForOrdersInSpecifiedTime]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetStatisticsPerUsersForOrdersInSpecifiedTime]
@Date TINYINT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

    SELECT        
        Orders_1.UserID, 
        Persons.Name, 
        FORMAT(SUM(Orders_1.TotalPrice), 'N2') AS Total, 
        CAST(
            CAST(SUM(Orders_1.TotalPrice) * 100.0 / 
                (
                    SELECT SUM(TotalPrice) 
                    FROM Orders 
                    WHERE ReceivingStatus = 1 AND (
                        (@Date = 1 AND YEAR(ActualReceiptDate) = YEAR(GETDATE())) OR
                        (@Date = 2 AND MONTH(ActualReceiptDate) = MONTH(GETDATE())) OR
                        (@Date = 3 AND CAST(ActualReceiptDate AS DATE) = CAST(GETDATE() AS DATE))
                    )
                ) AS TINYINT
            ) AS NVARCHAR(4)
        ) + ' %' AS PercentSales, 
        Positions.Name AS Position, 
        Users.IsActive
    FROM            
        Employees 
        INNER JOIN Persons ON Employees.PersonID = Persons.PersonID 
        INNER JOIN Positions ON Employees.PositionID = Positions.PositionID 
        RIGHT OUTER JOIN Users ON Employees.EmployeeID = Users.EmployeeID 
        LEFT OUTER JOIN Orders AS Orders_1 ON Users.UserID = Orders_1.UserID
    WHERE        
        Orders_1.ReceivingStatus = 1 AND (
            (@Date = 1 AND YEAR(Orders_1.ActualReceiptDate) = YEAR(GETDATE())) OR
            (@Date = 2 AND MONTH(Orders_1.ActualReceiptDate) = MONTH(GETDATE())) OR
            (@Date = 3 AND CAST(Orders_1.ActualReceiptDate AS DATE) = CAST(GETDATE() AS DATE))
        )
    GROUP BY 
        Orders_1.UserID, 
        Persons.Name, 
        Users.IsActive, 
        Positions.Name
    ORDER BY 
        Users.IsActive, 
        Total;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetStatisticsPerUsersForSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetStatisticsPerUsersForSales]
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

SELECT        Sales.UserID, Persons.Name, FORMAT(SUM(SalesInvoice_1.TotalPrice), 'N2') AS Total, CAST(CAST(SUM(SalesInvoice_1.TotalPrice) * 100 /
                             (SELECT        SUM(TotalPrice) AS Expr1
                               FROM            SalesInvoice
                               WHERE        (IsActive = 1)) AS TINYINT) AS NVARCHAR(4)) + ' %' AS PercentSales, Positions.Name AS Position, Users.IsActive
FROM            Users LEFT OUTER JOIN
                         Persons INNER JOIN
                         Employees ON Persons.PersonID = Employees.PersonID INNER JOIN
                         Positions ON Employees.PositionID = Positions.PositionID ON Users.EmployeeID = Employees.EmployeeID LEFT OUTER JOIN
                         SalesInvoice AS SalesInvoice_1 INNER JOIN
                         Sales ON SalesInvoice_1.SaleID = Sales.SaleID ON Users.UserID = Sales.UserID
WHERE        (SalesInvoice_1.IsActive = 1) and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  
GROUP BY Sales.UserID, Persons.Name, Users.IsActive, Positions.Name
ORDER BY Users.IsActive , Total


END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetStatisticsPerUsersForSalesInSpecifiedTime]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetStatisticsPerUsersForSalesInSpecifiedTime]
@Date TINYINT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON; -- To prevent the "n rows affected" message

    SELECT        
        Sales.UserID, 
        Persons.Name, 
        FORMAT(SUM(SalesInvoice_1.TotalPrice), 'N2') AS Total, 
        CAST(
            CAST(SUM(SalesInvoice_1.TotalPrice) * 100.0 / 
                (
                    SELECT SUM(SalesInvoice.TotalPrice)
                    FROM Sales
                    INNER JOIN SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID
                    WHERE SalesInvoice.IsActive = 1 AND (
                        (@Date = 1 AND YEAR(Sales.SaleDate) = YEAR(GETDATE())) OR
                        (@Date = 2 AND MONTH(Sales.SaleDate) = MONTH(GETDATE())) OR
                        (@Date = 3 AND CAST(Sales.SaleDate AS DATE) = CAST(GETDATE() AS DATE))
                    )  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  
                ) AS TINYINT
            ) AS NVARCHAR(5)
        ) + ' %' AS PercentSales, 
        Positions.Name AS Position, 
        Users.IsActive
    FROM 
        Users 
        LEFT OUTER JOIN Persons 
            INNER JOIN Employees ON Persons.PersonID = Employees.PersonID 
            INNER JOIN Positions ON Employees.PositionID = Positions.PositionID 
        ON Users.EmployeeID = Employees.EmployeeID 
        LEFT OUTER JOIN SalesInvoice AS SalesInvoice_1 
            INNER JOIN Sales ON SalesInvoice_1.SaleID = Sales.SaleID 
        ON Users.UserID = Sales.UserID
    WHERE 
        SalesInvoice_1.IsActive = 1  and (Sales.ReceivingStatus is null or Sales.ReceivingStatus = 1)  
        AND (
            (@Date = 1 AND YEAR(Sales.SaleDate) = YEAR(GETDATE())) OR
            (@Date = 2 AND MONTH(Sales.SaleDate) = MONTH(GETDATE())) OR
            (@Date = 3 AND CAST(Sales.SaleDate AS DATE) = CAST(GETDATE() AS DATE))
        )
    GROUP BY 
        Sales.UserID, 
        Persons.Name, 
        Users.IsActive, 
        Positions.Name
    ORDER BY 
        Users.IsActive, 
        Total;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetSupplierIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetSupplierIDByName]
    @SupplierName NVARCHAR(200),
    @SupplierID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT      @SupplierID =  Suppliers.SupplierID
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID
						 Where Persons.Name = @SupplierName;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetSupplierTypeIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetSupplierTypeIDByName]
    @SupplierTypeName NVARCHAR(100),
    @SuppliersTypeID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    SELECT @SuppliersTypeID = SuppliersTypeID
    FROM SupplierType
    WHERE Name = @SupplierTypeName;
END

  
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTaxValue]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetTaxValue]
    @Tax decimal(6,3) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Tax = DefaultValue From  Settings
    WHERE SettingID = 2;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTheNumberOfInvoiceModifications]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 
CREATE PROCEDURE [dbo].[SP_GetTheNumberOfInvoiceModifications] 
    @SaleID INT,
    @Count TINYINT OUTPUT,
	@DateOfLastModification date OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

   
   
 
   
Select Top 1 @Count = InvoiceNumber , @DateOfLastModification = DateOflastModification from SalesInvoice
where SaleID = @SaleID
order by SalesInvoiceID desc



END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTodaysStatusIfItIsAWorkingDay]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 CREATE PROCEDURE [dbo].[SP_GetTodaysStatusIfItIsAWorkingDay]
 WITH ENCRYPTION AS
BEGIN

    IF EXISTS (
        SELECT 1
        FROM MainAttendanceAndDeparture
        WHERE CAST(TodaysDate AS DATE) = CAST(GETDATE() AS DATE) 
          AND IsItAWorkingDay = 1
    )
    BEGIN
        RETURN 1; 
    END
    ELSE
    BEGIN
        RETURN 0; 
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTotalPriceInInvoiceWithTaxForSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetTotalPriceInInvoiceWithTaxForSales]
    @SaleID int,
    @TotalPrice decimal(12,2) OUTPUT,
    @Tax  decimal(9,2)  OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT    @TotalPrice  =  TotalPrice,@Tax= Tax
FROM            Sales
    WHERE SaleID = @SaleID;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTotalTransportationsExpensesForOrders]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetTotalTransportationsExpensesForOrders]
    @SupplierID SMALLINT,
    @Amount DECIMAL(11,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT @Amount =   Sum(    TransportationsExpenses.Price )
FROM            TransportationsExpenses INNER JOIN
                         Orders ON TransportationsExpenses.OrderID = Orders.OrderID
						 where Orders.SupplierID = @SupplierID 
						 group by Orders.SupplierID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTotalTransportationsExpensesForOrdersInThisYear]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetTotalTransportationsExpensesForOrdersInThisYear]
    @SupplierID SMALLINT,
    @Amount DECIMAL(11,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT @Amount =   Sum(    TransportationsExpenses.Price )
FROM            TransportationsExpenses INNER JOIN
                         Orders ON TransportationsExpenses.OrderID = Orders.OrderID
						 where Orders.SupplierID = @SupplierID and  YEAR(Orders.ActualReceiptDate) = YEAR(GETDATE())
						 group by Orders.SupplierID 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetTransportationExpensesPriceForSales]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetTransportationExpensesPriceForSales]
    @SaleID int,
    @Price decimal(9,2) OUTPUT,
    @CarID smallint  OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;

SELECT   @Price =      TransportationExpensesForSales.Price,@CarID = TransportationExpensesForSales.CarID
FROM  TransportationExpensesForSales
    WHERE SaleID = @SaleID;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTransportationPriceForOrder]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetTransportationPriceForOrder]
    @OrderID int,
    @Price decimal(12,2) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
SELECT @Price =   Sum(TransportationsExpenses.Price)
FROM     TransportationsExpenses  
 Where TransportationsExpenses.OrderID = @OrderID
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTreasuryIDByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_GetTreasuryIDByName]
    @Name NVARCHAR(150),
    @TreasuryID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET NOCOUNT ON;
    SELECT @TreasuryID = TreasuryID
    FROM Treasurys
    WHERE Name = @Name;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTrialSignatureByDate]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetTrialSignatureByDate]
    @RunDate DATE
 WITH ENCRYPTION AS
BEGIN
    SELECT Signature FROM TrialChain
    WHERE RunDate = @RunDate;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetUserIDByUserName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 create PROCEDURE [dbo].[SP_GetUserIDByUserName]
    @UserName nvarchar(40),
	@UserID smallint OUTPUT
 WITH ENCRYPTION AS
BEGIN
        SET @UserID = (SELECT     Top 1   Users.UserID
FROM        Users    Where UserName = @UserName);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetUserNameByUserID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 create PROCEDURE [dbo].[SP_GetUserNameByUserID]
	@UserID smallint,
    @UserName nvarchar(40)OUTPUT
 WITH ENCRYPTION AS
BEGIN
        SET @UserName = (SELECT     Top 1   Users.UserName
FROM        Users    Where UserID = @UserID);

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetValueInSetingByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 create PROCEDURE [dbo].[SP_GetValueInSetingByName]
      @ProcessDefinition nvarchar(150),
    @Value nvarchar(150)OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SELECT  @Value = [DefaultValueAsString] FROM Settings WHERE ProcessDefinition = @ProcessDefinition;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_InsertWithTodaysDate]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_InsertWithTodaysDate]
    @IsItAWorkingDay bit
 WITH ENCRYPTION AS
BEGIN

        IF not EXISTS (SELECT 1 AS TodaysDate 
FROM MainAttendanceAndDeparture
WHERE CAST(TodaysDate AS DATE) = CAST(GETDATE() AS DATE)
)
	   begin

    INSERT INTO MainAttendanceAndDeparture (MainAttendanceID	,TodaysDate	,IsItAWorkingDay)
    VALUES ((SELECT ISNULL((SELECT MAX(MainAttendanceID) + 1 FROM MainAttendanceAndDeparture), 1)), CAST(GETDATE() AS DATE),@IsItAWorkingDay);
	   end
	   else 
	   begin
	   update MainAttendanceAndDeparture
	   set [IsItAWorkingDay] = @IsItAWorkingDay
	   where MainAttendanceID = (select Max(MainAttendanceID) from MainAttendanceAndDeparture)
	   end

	            RETURN 1;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsAccountNumberForBanksIsExsit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_IsAccountNumberForBanksIsExsit]
    @AccountNumber nvarchar(34),
	@BankName nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT     BanksAccounts.AccountNumber from BanksAccounts  WHERE  AccountNumber = @AccountNumber and BankID = (select BankID From Banks Where Name = @BankName))
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsBankExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsBankExistsByName]
    @Name nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT    Name From Banks   WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsBarcodeExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsBarcodeExists]
    @Barcode nvarchar(25)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT    Barcode From Products   WHERE Barcode = @Barcode)
        RETURN 1;
    ELSE
        RETURN 0; 
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsClientaTax]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsClientaTax]
    @ClientName nvarchar(200)
 WITH ENCRYPTION AS
BEGIN

    IF EXISTS( SELECT        Clients.ClientClassificationID
FROM            Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID  WHERE Persons.Name = @ClientName  and ClientClassificationID = 2)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsClientExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsClientExists]
    @ClientID INT,
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    
        SET @ReturnVal = 0;

        IF EXISTS (SELECT 1 FROM Clients WHERE ClientID = @ClientID)
        BEGIN
            SET @ReturnVal = 1;
        END
    
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsClientExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_IsClientExistsByName]
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Persons.Name
FROM            Clients INNER JOIN
                         Persons ON Clients.PersonID = Persons.PersonID WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsClientTypeExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_IsClientTypeExists]
    @ClientTypeID smallint,
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        SET @ReturnVal = 0;

        IF EXISTS (SELECT 1 FROM ClientTypes WHERE ClientTypeID = @ClientTypeID)
        BEGIN
            SET @ReturnVal = 1;
        END
    END TRY
    BEGIN CATCH

    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsClientTypeExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_IsClientTypeExistsByName]
    @Name nvarchar(100),
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET @ReturnVal = 0;

    IF EXISTS (SELECT 1 FROM ClientTypes WHERE Name = @Name)
    BEGIN
        SET @ReturnVal = 1;
    END 
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsEmployeeExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsEmployeeExistsByName]
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Persons.Name
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsEmployeeExistsByPhone]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsEmployeeExistsByPhone]
    @Phone nvarchar(20)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Persons.PhoneNumber
FROM            Employees INNER JOIN
                         Persons ON Employees.PersonID = Persons.PersonID WHERE PhoneNumber = @Phone)
        RETURN 1;
    ELSE
        RETURN 0; 
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsEmployeeIsActive]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsEmployeeIsActive]
    @EmployeeID smallint
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(Select 1 EmployeeID From Employees WHERE EmployeeID = @EmployeeID And IsActive = 1  )
        RETURN 1;
    ELSE
        RETURN 0; 
END


GO
/****** Object:  StoredProcedure [dbo].[SP_IsEmployeeIsUser]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsEmployeeIsUser]
    @EmployeeID smallint
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(Select 1 EmployeeID From Users WHERE EmployeeID = @EmployeeID)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsEmployeePresentAtWorkNow]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsEmployeePresentAtWorkNow]
  @EmployeeID smallint
 WITH ENCRYPTION AS
BEGIN

    IF EXISTS( Select AttendanceAndDepartureDaily.EmployeeID from AttendanceAndDepartureDaily Where EmployeeID = @EmployeeID and AttendanceAndDepartureDaily.TimeOut is null  )
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ISExistsDamagedTypeByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_ISExistsDamagedTypeByName]
    @Name nvarchar(100),
    @ReturnVal smallINT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET @ReturnVal = 0;

    IF EXISTS (SELECT 1 FROM DamagedType WHERE Name = @Name)
    BEGIN
        SET @ReturnVal = 1;
    END 
END;

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExpenseExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_IsExpenseExists]
    @ExpenseName nvarchar(100),
	@Section nvarchar(50)
 WITH ENCRYPTION AS
BEGIN
   if @Section is not null
   begin
    IF EXISTS(SELECT     1
FROM            Sections INNER JOIN
                         Expenses ON Sections.SectionID = Expenses.SectionID Where Sections.Name =@Section and Expenses.Name =  @ExpenseName)
        RETURN 1;
    ELSE
        RETURN 0; 
	end
	else

	begin

	IF EXISTS( Select 1 From Expenses Where Expenses.Name = @ExpenseName )
	  RETURN 1;
    ELSE
        RETURN 0; 

	end

END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsIBANForBanksIsExsit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


Create PROCEDURE [dbo].[SP_IsIBANForBanksIsExsit]
    @IBAN nvarchar(34)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT     BanksAccounts.IBAN from BanksAccounts  WHERE  IBAN = @IBAN)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsItemExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsItemExists]
    @ItemID smallint,
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    
        SET @ReturnVal = 0;

        IF EXISTS (SELECT 1 FROM Items WHERE ItemID = @ItemID)
        BEGIN
            SET @ReturnVal = 1;
        END
    
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsItemExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_IsItemExistsByName]
    @Name nvarchar(100)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT 1 FROM Items WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsMeasuringUnitExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsMeasuringUnitExists]
    @MeasuringUnit nvarchar(70)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT      MeasuringUnit From MeasuringUnit WHERE MeasuringUnit = @MeasuringUnit)
        RETURN 1;
    ELSE
        RETURN 0; 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsOrderExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsOrderExists]
    @OrderID int
 WITH ENCRYPTION AS
BEGIN
    
     
        IF EXISTS (SELECT 1 FROM Orders WHERE OrderID = @OrderID)
         RETURN 1;
    ELSE
        RETURN 0;
    
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsPesonExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsPesonExistsByName]
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Persons.Name
FROM Persons WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsPesonExistsByPhoneNumber]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsPesonExistsByPhoneNumber]
    @PhoneNumber nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Persons.PhoneNumber
FROM Persons WHERE PhoneNumber = @PhoneNumber)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsPhoneNumberExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_IsPhoneNumberExists]
    @PhoneNumber nvarchar(20)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(Select 1 PhoneNumber From Persons WHERE PhoneNumber = @PhoneNumber)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsPositionExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsPositionExistsByName]
    @Name nvarchar(100)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT Name From Positions WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsProductDeletedByNameAndWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_IsProductDeletedByNameAndWareHouse]
    @Name nvarchar(150),
	@WareHouse nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Products.Name
FROM            Products INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID  WHERE Products.Name = @Name and WareHouse.Name	= @WareHouse and Products.IsActive = 0)
        RETURN 1;
    ELSE
        RETURN 0; 
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsProductExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsProductExists]
    @ProductID int
 WITH ENCRYPTION AS
BEGIN
    
     
        IF EXISTS (SELECT 1 FROM Products WHERE ProductID = @ProductID)
         RETURN 1;
    ELSE
        RETURN 0;
    
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsProductNotExistsInWareHouseByNameAndWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsProductNotExistsInWareHouseByNameAndWareHouse]
    @ProductName nvarchar(150),
	@WareHouse nvarchar(150)

 WITH ENCRYPTION AS
BEGIN
    IF Not EXISTS(SELECT        WareHouse.Name
FROM            WareHouse INNER JOIN
                         Products ON WareHouse.WareHouseID = Products.WareHouseID
						 Where Products.Name = @ProductName and WareHouse.Name = @WareHouse)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsProductsExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
cREATE PROCEDURE [dbo].[SP_IsProductsExistsByName]
    @Name nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT    Name From Products   WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsProductsExistsInSaleInvoice]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsProductsExistsInSaleInvoice]
    @SaleID int,
    @ProductName nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS( SELECT        Products.ProductID
FROM            Sales INNER JOIN
                         SalesInvoice ON Sales.SaleID = SalesInvoice.SaleID INNER JOIN
                         Products ON SalesInvoice.ProductID = Products.ProductID  WHERE Sales.SaleID = @SaleID and Products.Name = @ProductName )
        RETURN 1 ;
    ELSE
        RETURN 0 ;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSaleExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsSaleExists]
    @SaleID int
 WITH ENCRYPTION AS
BEGIN
    
     
        IF EXISTS (SELECT 1 FROM Sales WHERE SaleID = @SaleID)
         RETURN 1;
    ELSE
        RETURN 0;
    
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSectionExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_IsSectionExistsByName]
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT Name From Sections WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSupplierExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  Create PROCEDURE [dbo].[SP_IsSupplierExists]
    @SupplierID INT,
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        SET @ReturnVal = 0;

        IF EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = @SupplierID)
        BEGIN
            SET @ReturnVal = 1;
        END
    END TRY
    BEGIN CATCH

    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSupplierExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsSupplierExistsByName]
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        Persons.Name
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSupplierHasBankAccount]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsSupplierHasBankAccount]
    @SupplierID smallint
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        BanksAccounts.AccountID
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         BanksAccounts ON Persons.PersonID = BanksAccounts.PersonID Where Suppliers.SupplierID = @SupplierID )
        RETURN 1;
    ELSE
        RETURN 0; 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsSupplierHasBankAccountRemoved]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsSupplierHasBankAccountRemoved]
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT        BanksAccounts.AccountID
FROM            Suppliers INNER JOIN
                         Persons ON Suppliers.PersonID = Persons.PersonID INNER JOIN
                         BanksAccounts ON Persons.PersonID = BanksAccounts.PersonID Where Persons.Name = @Name and BanksAccounts.IsActive = 0 )
        RETURN 1;
    ELSE
        RETURN 0; 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsSupplierTypeExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsSupplierTypeExists]
    @SuppliersTypeID smallint,
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRY
        SET @ReturnVal = 0;

        IF EXISTS (SELECT 1 FROM SupplierType WHERE SuppliersTypeID = @SuppliersTypeID)
        BEGIN
            SET @ReturnVal = 1;
        END
    END TRY
    BEGIN CATCH

    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSupplierTypeExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsSupplierTypeExistsByName]
    @Name nvarchar(100),
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    SET @ReturnVal = 0;

    IF EXISTS (SELECT 1 FROM SupplierType WHERE Name = @Name)
    BEGIN
        SET @ReturnVal = 1;
    END 
END;

GO
/****** Object:  StoredProcedure [dbo].[SP_IsTheTwoProductsHaveTheSameUnitOfMeasurement]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsTheTwoProductsHaveTheSameUnitOfMeasurement]
    @ProductName nvarchar(150),
    @ToWareHouse  nvarchar(150),
	@MeasuringUnit nvarchar(70)
 WITH ENCRYPTION AS
BEGIN


  IF EXISTS(SELECT        MeasuringUnit.MeasuringUnit
FROM            MeasuringUnit INNER JOIN
                         Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID INNER JOIN
                         Products ON Units.ProductID = Products.ProductID INNER JOIN
                         WareHouse ON Products.WareHouseID = WareHouse.WareHouseID
						 Where Products.Name = @ProductName and WareHouse.Name = @ToWareHouse and MeasuringUnit.MeasuringUnit =  @MeasuringUnit)
						         RETURN 1;
                                 ELSE
                                 RETURN 0; 

END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsTrialStarted]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsTrialStarted]
 WITH ENCRYPTION AS
BEGIN
    SELECT CASE WHEN EXISTS (SELECT 1 FROM TrialChain) THEN 1 ELSE 0 END AS IsStarted;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsUserNameIsExsit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_IsUserNameIsExsit]
    @UserName nvarchar(20)
 WITH ENCRYPTION AS
BEGIN

    IF EXISTS( SELECT       Users.UserName From Users WHERE UserName = @UserName   )
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsWareHouseExists]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_IsWareHouseExists]
    @WareHouseID smallint,
    @ReturnVal INT OUTPUT
 WITH ENCRYPTION AS
BEGIN
    
        SET @ReturnVal = 0;

        IF EXISTS (SELECT 1 FROM WareHouse WHERE WareHouseID = @WareHouseID)
        BEGIN
            SET @ReturnVal = 1;
        END
   
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_IsWareHouseExistsByName]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_IsWareHouseExistsByName]
    @Name nvarchar(150)
 WITH ENCRYPTION AS
BEGIN
    IF EXISTS(SELECT  Name FROM  WareHouse  WHERE Name = @Name)
        RETURN 1;
    ELSE
        RETURN 0; 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_OrderReceivedDone]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_OrderReceivedDone]
       @OrderID INT,
	   @UserID SMALLINT
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

	 
 
UPDATE P
SET P.Amount = P.Amount + A.ProductAmount
FROM Products P
INNER JOIN (
    SELECT 
        PI.ProductID,
        SUM(dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(
            PI.ProductID,
            MU.MeasuringUnit,
            dbo.fn_GetSmallestUnitForProduct(PI.ProductID),
            PI.Amount
        )) AS ProductAmount
    FROM PurchaseInvoice PI
    INNER JOIN MeasuringUnit MU ON PI.MeasuringUnitID = MU.MeasuringUnitID
    WHERE PI.OrderID = @OrderID
    GROUP BY PI.ProductID
) AS A ON P.ProductID = A.ProductID


		 UPDATE Orders
        SET ActualReceiptDate = GetDate(),
		ReceivingStatus = 1,
		UserID = @UserID
        WHERE Orders.OrderID = @OrderID;

		 
 
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;

		 -- Log the error details into the ErrorLog table
    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
    VALUES 
    (
        ERROR_NUMBER(),      -- Returns the error number
        ERROR_SEVERITY(),    -- Returns the severity of the error
        ERROR_STATE(),       -- Returns the error state number
        ERROR_PROCEDURE(),   -- Returns the name of the stored procedure or trigger where the error occurred
        ERROR_LINE(),        -- Returns the line number where the error occurred
        ERROR_MESSAGE()      -- Returns the complete error message
    );
    END CATCH;
    End
GO
/****** Object:  StoredProcedure [dbo].[SP_RecoverBankAccountByAccountID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_RecoverBankAccountByAccountID]
   @AccountID smallint
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[BanksAccounts]
    SET [IsActive] = 1
    WHERE [AccountID] = @AccountID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RecoverClientByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_RecoverClientByID]
   @ClientID int
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[Clients]
    SET [IsActive] = 1
    WHERE [ClientID] = @ClientID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RecoverEmployeeByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_RecoverEmployeeByID]
   @EmployeeID smallint
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[Employees]
    SET [IsActive] = 1
    WHERE [EmployeeID] = @EmployeeID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RecoverProductByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_RecoverProductByID]
   @ProductID int
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[Products]
    SET [IsActive] = 1
    WHERE [ProductID] = @ProductID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RecoverSupplierByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_RecoverSupplierByID]
   @SupplierID int
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[Suppliers]
    SET [IsActive] = 1
    WHERE [SupplierID] = @SupplierID

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RestoreDatabase]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[SP_RestoreDatabase] 
    @RestorePath NVARCHAR(MAX)
 WITH ENCRYPTION AS
BEGIN

	BEGIN TRY

 
RESTORE DATABASE BDMM
FROM DISK = @RestorePath
 


	 END TRY
    BEGIN CATCH

        INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ReturnGoodsToTheSupplier]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ReturnGoodsToTheSupplier]
	   @InvoiceString NVARCHAR(MAX),
	   @RowsCount SMALLINT,
	   @ReturnPrice decimal(12,2),
	   @SupplierID SMALLINT,
	   @UserID SMALLINT
 WITH ENCRYPTION AS
BEGIN

	    DECLARE @NewGoodsReturnedID INT;

				INSERT INTO GoodsReturnedFromSuppliers(GoodsReturnedID	,SupplierID	,ReturnPrice	,UserID	,ReturnTime) 
VALUES 
((SELECT ISNULL((SELECT MAX(GoodsReturnedID) + 1 FROM GoodsReturnedFromSuppliers), 1)) , @SupplierID , @ReturnPrice,@UserID ,GetDate())
   set @NewGoodsReturnedID = (SELECT MAX(GoodsReturnedID) FROM GoodsReturnedFromSuppliers)



    BEGIN TRANSACTION;

    BEGIN TRY

        DECLARE @RowData NVARCHAR(MAX);
        DECLARE @Product NVARCHAR(70);
	    DECLARE @MeasuringUnit NVARCHAR(70);
        DECLARE @Quantity DECIMAL(9, 3);
        DECLARE @purchasesInvoiceID INT;
	    DECLARE @WareHouse NVARCHAR(100);
        DECLARE @MeasuringUnitID SMALLINT;
        DECLARE @ProductID INT;


  UPDATE Suppliers
        SET TotalDebt = Suppliers.TotalDebt - @ReturnPrice
        WHERE SupplierID = @SupplierID;

	 DECLARE @VNewPostpaidID INT;
     DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @ReturnPrice, 
    @Status = 1,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidToSupplier
	@SupplierID  = @SupplierID ,
	@PostpaidID = @VNewPostpaidID,
	@OrderID = NULL,
	@Note = NULL,
	@NextPaymentDate = null,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;

	
		   -- CustomerAccountStatement
	INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
    VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
    ,@SupplierID , null,getdate() ,@ReturnPrice,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
    Where SupplierID = @SupplierID ORDER BY ID DESC) - @ReturnPrice),(Select SettingID from Settings where SettingID = 53),1,null)
	 



      WHILE @RowsCount > 0
BEGIN

     SET @RowData = LEFT(@InvoiceString, CHARINDEX('@@', @InvoiceString) - 1);

     SET @InvoiceString = SUBSTRING(@InvoiceString, CHARINDEX('@@', @InvoiceString) + 2, LEN(@InvoiceString));


     SET @Product = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));

     SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));


     SET @MeasuringUnit = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));

     SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));


     SET @Quantity = TRY_CAST(LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1))) AS DECIMAL(11, 2));

     SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));


     SET @WareHouse = LTRIM(RTRIM(SUBSTRING(@RowData, 1, CHARINDEX('//', @RowData) - 1)));

     SET @RowData = SUBSTRING(@RowData, CHARINDEX('//', @RowData) + 2, LEN(@RowData));


     SET @purchasesInvoiceID = TRY_CAST(LTRIM(RTRIM(@RowData)) AS int);




     SELECT @MeasuringUnitID = MeasuringUnitID
     FROM MeasuringUnit
     WHERE MeasuringUnit = @MeasuringUnit;

     EXEC dbo.SP_GetProductIDByNameAndMeasuringUnit
        @ProductName = @Product,
        @MeasuringUnitName = @MeasuringUnit,
        @WareHouse = @WareHouse,
        @ProductID = @ProductID OUTPUT;

							                       DECLARE  @SmallerUnit NVARCHAR(70); 
	                 SELECT   Top 1   @SmallerUnit = MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = @ProductID
						 order by RankSize desc     


        DECLARE @Amount DECIMAL(11, 3);        DECLARE @MainAmount DECIMAL(11, 3);
                EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @ProductID,
                @FromMeasuringUnitName = @MeasuringUnit ,
                @ToMeasuringUnitName = @SmallerUnit,
	            @Quantity = @Quantity,
                @Amount = @Amount OUTPUT


		   


        UPDATE Products
        SET Amount = Products.Amount - @Amount
        WHERE ProductID = @ProductID;


		UPDATE PurchaseInvoice
		set QuantityInSmallerUnit = QuantityInSmallerUnit - @Amount,
		Amount = Amount - (dbo.fn_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity(PurchaseInvoice.ProductID ,@SmallerUnit,(select MeasuringUnit From
		MeasuringUnit Where MeasuringUnit.MeasuringUnitID = PurchaseInvoice.MeasuringUnitID) , @Amount )),
		RemainingQuantity = RemainingQuantity - @Amount
		Where purchasesInvoiceID = @purchasesInvoiceID

    	UPDATE PurchaseInvoice
		set TotalPrice =  ROUND(QuantityInSmallerUnit * UnitPriceInSmallerUnit , 0)
		Where purchasesInvoiceID = @purchasesInvoiceID

		update Orders
		set TotalPrice = TotalPrice - @ReturnPrice
		where Orders.OrderID = (
SELECT        Orders.OrderID
FROM            Orders INNER JOIN
                         PurchaseInvoice ON Orders.OrderID = PurchaseInvoice.OrderID
						 where PurchaseInvoice.purchasesInvoiceID = @purchasesInvoiceID
						       )



INSERT INTO GoodsReturnedinvoice(ReturnedinvoiceID,GoodsReturnedID,ProductID,MeasuringUnitID,purchasesInvoiceID,Quantity) 
VALUES 
((SELECT ISNULL((SELECT MAX(ReturnedinvoiceID) + 1 FROM GoodsReturnedinvoice), 1)) , 
@NewGoodsReturnedID,
@ProductID , @MeasuringUnitID,@purchasesInvoiceID,
@Quantity)





    SET @RowsCount = @RowsCount - 1;
END;

 COMMIT;
END TRY
BEGIN CATCH

    -- Rollback in case of error

    ROLLBACK;
  INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );
END CATCH;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_ReturnTheGoodsToTheirPlace]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ReturnTheGoodsToTheirPlace]
    @SaleID INT
 WITH ENCRYPTION AS
BEGIN
    -- First Update: PurchaseInvoice
    
	
UPDATE PI
SET PI.RemainingQuantity = PI.RemainingQuantity + (
    SELECT SUM(MG.Quantity)
    FROM MovementsOfGoodsSold MG
    WHERE MG.PurchaseInvoiceID = PI.purchasesInvoiceID
    AND MG.SaleID = @SaleID
)
FROM PurchaseInvoice PI
WHERE EXISTS (
    SELECT 1
    FROM MovementsOfGoodsSold MG
    WHERE MG.PurchaseInvoiceID = PI.purchasesInvoiceID
    AND MG.SaleID = @SaleID
);



    -- Second Update: Products

UPDATE P
SET P.Amount = P.Amount + (
    SELECT SUM(MG.Quantity)
    FROM PurchaseInvoice PI
    INNER JOIN MovementsOfGoodsSold MG ON PI.purchasesInvoiceID = MG.PurchaseInvoiceID
    WHERE PI.ProductID = P.ProductID AND MG.SaleID = @SaleID
)
FROM Products P
WHERE EXISTS (
    SELECT 1
    FROM PurchaseInvoice PI
    INNER JOIN MovementsOfGoodsSold MG ON PI.purchasesInvoiceID = MG.PurchaseInvoiceID
    WHERE PI.ProductID = P.ProductID AND MG.SaleID = @SaleID
);



    -- Delete MovementsOfGoodsSold
    DELETE FROM MovementsOfGoodsSold
    WHERE SaleID = @SaleID;

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_ReturnTheGoodsToTheirPlaceForOrder]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

 CREATE PROCEDURE [dbo].[SP_ReturnTheGoodsToTheirPlaceForOrder]
    @OrderID INT
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY
   
       -- Second Update: Products
    UPDATE P
    SET P.Amount = P.Amount -  
    (
        SELECT SUM(AmountConverted)
        FROM 
        (
            SELECT 
                dbo.fn_GetAmountOfProduct(
                    P.ProductID, -- @ProductID
                    MU.MeasuringUnit, -- @MeasuringUnitName
                    SI.Amount  -- @Quantity
                ) AS AmountConverted
            FROM PurchaseInvoice SI
            INNER JOIN MeasuringUnit MU ON SI.MeasuringUnitID = MU.MeasuringUnitID
            WHERE SI.OrderID = @OrderID
            AND SI.ProductID = P.ProductID -- Correlation to outer Products table
        ) AS SubqueryForAmount
    )
    FROM Products P
    WHERE EXISTS (
        SELECT 1
        FROM PurchaseInvoice SI
        WHERE SI.ProductID = P.ProductID
        AND SI.OrderID = @OrderID
    );


COMMIT;
END TRY
BEGIN CATCH

    ROLLBACK;
	 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

END CATCH;
End

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateBank]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateBank]
    @NewBankName NVARCHAR(150),
	@OldBankName NVARCHAR(150)
 WITH ENCRYPTION AS
BEGIN
    UPDATE [dbo].[Banks]
    SET [Name] = @NewBankName
    WHERE [Name] = @OldBankName;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateBankAccount]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_UpdateBankAccount]
    @AccountID INT ,
    @BankName nvarchar(150),
    @PersonName NVARCHAR(200),
    @AccountNumber NVARCHAR(34),
    @IBAN NVARCHAR(34),
	@Balance money,
	@IsAccountPersonal bit

 WITH ENCRYPTION AS
BEGIN
    UPDATE [dbo].[BanksAccounts]
    SET [AccountID] = @AccountID,
        [BankID] =  (Select BankID From Banks Where Name = @BankName) ,
        [PersonID] = (Select PersonID From Persons Where Name = @PersonName),
        [AccountNumber] = @AccountNumber,
		[IBAN] = @IBAN,
		[Balance] = @Balance,
		[IsPersonalAccount] = @IsAccountPersonal
    WHERE [AccountID] = @AccountID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateBankBranches]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_UpdateBankBranches]
    @BankBranchesID smallint,
    @BranchesName nvarchar(200),
	@BankLocation nvarchar(300)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[BankBranches]
    SET [BranchName] = @BranchesName,
	[Location] = @BankLocation
    WHERE [BankBranchesID ] = @BankBranchesID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateCar]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdateCar]
    @CarID SMALLINT, 
    @EmployeeID SMALLINT,
    @Brand NVARCHAR(100),
    @ReleaseDate NVARCHAR(4),
    @Note NVARCHAR(200)
 WITH ENCRYPTION AS
BEGIN

    UPDATE [dbo].[Cars]
    SET 
        [EmployeeID] = @EmployeeID,
        [Brand] = @Brand,
        [ReleaseDate] = @ReleaseDate,
        [Note] = @Note
    WHERE 
        [CarID] = @CarID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateCheckIncomingSpecified]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateCheckIncomingSpecified]
    @CheckID int,
    @CheckNumber  nvarchar(20), 
	@ClientID int,
	@AmountCheck decimal(12, 2), 
	@CheckStatus bit,
	@UserID smallint,
	@CheckCashingDate datetime,
	@FromBankIDForCheck tinyint,
	@NoteCheck nvarchar(150),
	@ToBankAccountID smallint,
	@AmountTransferBank decimal(12, 2),
    @TreasuryID smallint,
	@AmountTransferCash decimal(12, 2),
	@SaleID int   
 WITH ENCRYPTION AS
BEGIN

   
BEGIN TRANSACTION;

BEGIN TRY

         
	   	    DECLARE @VOldCheckID INT;
		    DECLARE @VOldCheckToClientID INT;
		    DECLARE @VFromBankAccountIDCheck smallint;
			DECLARE @VOldAmountCheaks decimal(12,2);
			Declare @VCheckNumber nvarchar(20);
	        Declare @IsSameCheck bit;
            Declare @OldCheckCashingDate date;
			Declare @VOldNoteCheak nvarchar(150);
		    DECLARE @OldClientID INT;
		    Declare @VOldStatusOfCheck bit;	
			Declare @IsChange bit = 1;
		    DECLARE @VNewCashingID INT;
	        DECLARE @VNewBankTransferID INT;
            DECLARE @VTransferFromClientID INT;

			 SELECT   @VOldStatusOfCheck = Checks.CheckStatus, @VOldCheckID =   Checks.CheckID,@VFromBankAccountIDCheck = ChecksFromClients.BankAccountID, @OldClientID = ChecksFromClients.ClientID , @VCheckNumber = Checks.CheckNumber,@VOldAmountCheaks= Checks.Amount,
			 @OldCheckCashingDate = Checks.CheckCashingDate, @VOldCheckToClientID = ChecksFromClients.CheckFromClientID , @VOldNoteCheak = ChecksFromClients.Note
FROM            Checks INNER JOIN
                         ChecksFromClients ON Checks.CheckID = ChecksFromClients.CheckID 
						  Where Checks.CheckID  = @CheckID
		
		    
		IF @VOldCheckID is not null 
		begin

				-- If Same Check
		  IF @VOldAmountCheaks = @AmountCheck 
    AND @VCheckNumber = @CheckNumber 
    AND @VFromBankAccountIDCheck = @FromBankIDForCheck
    AND (
        (@VOldStatusOfCheck IS NULL AND @CheckStatus IS NULL) 
        OR (@VOldStatusOfCheck = 1 AND @CheckStatus = 1)
    )
    AND @ClientID = @OldClientID

			begin
			set @IsChange = 0;

			UPDATE Checks 
			SET UserID = @UserID,
			CheckCashingDate = @CheckCashingDate
			Where Checks.CheckID = @VOldCheckID;

			UPDATE ChecksFromClients
		 	Set Note = @NoteCheck
		    Where ChecksFromClients.CheckFromClientID = @VOldCheckToClientID;

			end


	        -- Delete Check
    	    if @CheckStatus = 0
	 begin
	 			SET	 @IsChange = 0;


	    IF @VOldStatusOfCheck IS NULL
	    begin


		    	Declare @IsChangePostPaid bit = 0;

		if @SaleID is not null 
		begin

		 	set @IsChangePostPaid = 1;

	        DECLARE @VOldAmounPostpaid decimal(12,2);

			DECLARE @VOldPostpaidID INT;
			Declare @VOldNoteForPospaid nvarchar(150);
	     	Declare @VOldNextPaymentDate datetime;
			declare @AmountPostpaid decimal(12, 2) = null;
			declare @Notepostpaid nvarchar(150);
			declare @NextPaymentDateForPostPaid datetime = @OldCheckCashingDate;

			SET @AmountPostpaid = @VOldAmountCheaks;

            SELECT      @VOldPostpaidID =  PostPaid.PostpaidID,@VOldAmounPostpaid = PostPaid.Amount , @VOldNoteForPospaid = PostpaidFromClient.Note , @VOldNextPaymentDate = PostpaidFromClient.NextPaymentDate , @OldClientID = PostpaidFromClient.ClientID
            FROM            PostPaid INNER JOIN
                         PostpaidFromClient ON PostPaid.PostpaidID = PostpaidFromClient.PostpaidID
						 Where PostpaidFromClient.SaleID = @SaleID


					



			IF @VOldPostpaidID is not null
			begin


				set @AmountPostpaid = @AmountPostpaid +  @VOldAmounPostpaid;

			  if @VOldAmounPostpaid != @AmountPostpaid or @AmountPostpaid is null or @OldClientID != @ClientID or @ClientID is null 
	   begin

	   		   	SET @IsChangePostPaid = 1;

	        delete PostpaidFromClient Where PostpaidFromClient.SaleID = @SaleID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


             UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmounPostpaid
            WHERE [ClientID]   = @OldClientID;


			

		end
		    
			end

			             UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
            WHERE [ClientID]   = @OldClientID;


		end
		 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;


		END
	
	    IF @VOldStatusOfCheck = 1
		begin

		 UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance + @VOldAmountCheaks,
		   IsActive = 1
           WHERE [AccountID]  = @VFromBankAccountIDCheck;

		UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;
		END

	 END


	   -- if + -
	        if @VOldAmountCheaks != @AmountCheck or @VCheckNumber != @CheckNumber  or @VFromBankAccountIDCheck !=  @FromBankIDForCheck or @OldClientID !=  @ClientID
			begin
						SET	 @IsChange = 1;

						IF @VOldStatusOfCheck is null
						begin

						      if(@SaleID is not null )
							  begin

                                      UPDATE [dbo].[Clients]
                                      SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
                                      WHERE [ClientID]   = @OldClientID;
			                  end

						END
						
							 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID; 
			END

					-- if  excute Check
			 IF @VOldAmountCheaks = @AmountCheck AND @VCheckNumber = @CheckNumber AND @VFromBankAccountIDCheck = @FromBankIDForCheck AND ( (@VOldStatusOfCheck is null AND @CheckStatus = 1) ) AND @ClientID = @OldClientID
			begin
						SET	 @IsChange = 0;
						
	 if @AmountTransferCash is not null
	 begin
  
	EXEC SP_AddNewCashing 
    @Amount = @AmountTransferCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @VNewCashingID OUTPUT;



	 INSERT INTO CashingChecksATransferringTTreasury(CashingChecksATransferringTTreasuryID,	Amount,	CheckID,	TreasuryID,	TransferringData,	UserID,CashingID) 
            VALUES (ISNULL((SELECT MAX(CashingChecksATransferringTTreasuryID) + 1 FROM CashingChecksATransferringTTreasury), 1)  ,@AmountTransferCash ,@CheckID,@TreasuryID,GETDATE(),@UserID,@VNewCashingID);
	
	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @AmountTransferCash
    WHERE [TreasuryID] = @TreasuryID;

	end

	
     if @AmountTransferBank is not null
	 begiN



	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountTransferBank, 
    @FromAccountID = null, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	 INSERT INTO CashingChecksATransferringTMBankAcc(CashingChecksATransferringTMBankAccID	,Amount	,CheckID,	BankTransferID,	ToBankAccountID,	TransferringData	,UserID) 
            VALUES (ISNULL((SELECT MAX(CashingChecksATransferringTMBankAccID) + 1 FROM CashingChecksATransferringTMBankAcc), 1)  ,@AmountTransferBank ,@CheckID,@VNewBankTransferID,@ToBankAccountID , GETDATE(),@UserID);

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @AmountTransferBank
    WHERE [AccountID] = @ToBankAccountID;


	end

	       UPDATE Checks 
			SET Checks.CheckStatus = 1,
			Checks.CheckCashingDate = GETDATE(),
			Checks.DateOfCashingTheCheck = GETDATE()
			Where Checks.CheckID = @VOldCheckID; 
			


		
			  UPDATE [dbo].[Clients]
              SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
              WHERE [ClientID]   = @OldClientID;
			
			    -- CustomerAccountStatement
			if @SaleID is not null
			begin
							
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @AmountCheck),(Select SettingID from Settings where SettingID = 21),1,@CheckID)
                

			end
			else
			begin

	    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,NULL ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) - @AmountCheck),(Select SettingID from Settings where SettingID = 23),1,@CheckID)
			end

	       END


		  -- New check
		        if  @AmountCheck is not null
     BEGIN

	   if @IsChange = 1
	   begin

	  DECLARE @VNewCheckID INT;
      DECLARE @VNewCheckFromClientID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 1, -- Clients داين
	@CheckStatus = null,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @VNewCheckID OUTPUT;

	--------------------

    EXEC SP_AddNewBankCheckFromClient 
    @CheckID = @VNewCheckID, 
    @ClientID = @ClientID, 
	@FromAccountID = @FromBankIDForCheck,
	@SaleID = @SaleID,
	@Note = @NoteCheck,
    @NewCheckFromClientID = @VNewCheckFromClientID OUTPUT;

	---------------------

	if @CheckStatus = 1
	BEGIN

	 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount - @AmountCheck
    WHERE [ClientID] = @ClientID;


	 if @AmountTransferCash is not null
	 begin
  

	EXEC SP_AddNewCashing 
    @Amount = @AmountTransferCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @VNewCashingID OUTPUT;



	 INSERT INTO CashingChecksATransferringTTreasury(CashingChecksATransferringTTreasuryID,	Amount,	CheckID,	TreasuryID,	TransferringData,	UserID,CashingID) 
            VALUES (ISNULL((SELECT MAX(CashingChecksATransferringTTreasuryID) + 1 FROM CashingChecksATransferringTTreasury), 1)  ,@AmountTransferCash ,@CheckID,@TreasuryID,GETDATE(),@UserID,@VNewCashingID);
	
	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @AmountTransferCash
    WHERE [TreasuryID] = @TreasuryID;

	end
	     if @AmountTransferBank is not null
	 begin
   

	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountTransferBank, 
    @FromAccountID = null, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	 INSERT INTO CashingChecksATransferringTMBankAcc(CashingChecksATransferringTMBankAccID	,Amount	,CheckID,	BankTransferID,	ToBankAccountID,	TransferringData	,UserID) 
            VALUES (ISNULL((SELECT MAX(CashingChecksATransferringTMBankAccID) + 1 FROM CashingChecksATransferringTMBankAcc), 1)  ,@AmountTransferBank ,@CheckID,@VNewBankTransferID,@ToBankAccountID , GETDATE(),@UserID);

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @AmountTransferBank
    WHERE [AccountID] = @ToBankAccountID;


	end
	 
	EnD
	end
	end

	 if @AmountPostpaid is not null
         BEGIN
		 
		 if @IsChangePostPaid = 1
		 begin
	 DECLARE @VNewPostpaidID INT;
     DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @AmountPostpaid, 
    @Status = 0,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidFromClient
	@ClientID  = @ClientID ,
	@PostpaidID = @VNewPostpaidID,
	@SaleID = @SaleID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @CheckCashingDate,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;

 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @AmountPostpaid
    WHERE [ClientID] = @ClientID;

				 		     -- CustomerAccountStatement
                 --  Cancled Check
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)  ),(Select SettingID from Settings where SettingID = 47),1,@VOldCheckID)



	 END
		 end
		   end


    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
    -- Error handling code here
END CATCH;

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateCheckSpecified]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateCheckSpecified]
	@CheckID Int ,
    @CheckNumber  nvarchar(20), 
	@SupplierID int,
	@AmountCheck decimal(12, 2), 
	@CheckStatus bit,
	@UserID smallint,
	@CheckCashingDate datetime,
	@FromBankAccountIDForCheck int,
	@NoteCheck nvarchar(150),
	@OrderID int
 WITH ENCRYPTION AS
BEGIN

   
BEGIN TRANSACTION;

BEGIN TRY

            DECLARE @VOldCheckID INT;
		    DECLARE @VOldCheckToSupplierID INT;
		    DECLARE @VFromBankAccountIDCheck smallint;
			declare @VOldStatusOfCheck bit;
			DECLARE @VOldAmountCheaks decimal(12,2);
			Declare @VCheckNumber nvarchar(20);
	        Declare @IsSameCheck bit;
			Declare @IsCheckDone bit;
            Declare @OldCheckCashingDate date;
		    DECLARE @VOldSupplierID smallint;


			Declare @IsChange bit;
	    	SET	 @IsChange = 1;


			 SELECT    @VOldCheckID =   Checks.CheckID,@VFromBankAccountIDCheck = ChecksToSuppliers.BankAccountID, @VCheckNumber = Checks.CheckNumber,@VOldAmountCheaks= Checks.Amount, @VOldStatusOfCheck = Checks.CheckStatus , @OldCheckCashingDate = Checks.CheckCashingDate, @VOldCheckToSupplierID = ChecksToSuppliers.CheckToSupplierID , @VOldSupplierID = ChecksToSuppliers.SupplierID
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID 
						  Where Checks.CheckID = @CheckID and  (Checks.CheckStatus IS NULL OR Checks.CheckStatus != 0 )
						  				  order by ChecksToSuppliers.CheckToSupplierID desc
		
		    
		IF @VOldCheckID is not null 
		begin

		


		-- If Same Check
		  IF @VOldAmountCheaks = @AmountCheck 
    AND @VCheckNumber = @CheckNumber 
    AND @VFromBankAccountIDCheck = @FromBankAccountIDForCheck
    AND (
        (@VOldStatusOfCheck IS NULL AND @CheckStatus IS NULL) 
        OR (@VOldStatusOfCheck = 1 AND @CheckStatus = 1)
    )
    AND @SupplierID = @VOldSupplierID

			begin
			set @IsChange = 0;

			UPDATE Checks 
			SET UserID = @UserID,
			CheckCashingDate = @CheckCashingDate
			Where Checks.CheckID = @VOldCheckID;

				UPDATE ChecksToSuppliers
			Set Note = @NoteCheck
			Where ChecksToSuppliers.CheckToSupplierID = @VOldCheckToSupplierID;

			end

	        -- Delete Check
    	    if @CheckStatus = 0
	 begin
	 			SET	 @IsChange = 0;


	    IF @VOldStatusOfCheck IS NULL
	    begin



		    	Declare @IsChangePostPaid bit = 0;

		if @OrderID is not null 
		begin

		 	set @IsChangePostPaid = 1;

	        DECLARE @VOldAmounPostpaid decimal(12,2);

			DECLARE @VOldPostpaidID INT;
			Declare @VOldNoteForPospaid nvarchar(150);
	     	Declare @VOldNextPaymentDate datetime;
			declare @AmountPostpaid decimal(12, 2) = null;
			declare @Notepostpaid nvarchar(150);
			declare @NextPaymentDateForPostPaid datetime = @OldCheckCashingDate;

			SET @AmountPostpaid = @VOldAmountCheaks;

            SELECT      @VOldPostpaidID =  PostPaid.PostpaidID,@VOldAmounPostpaid = PostPaid.Amount , @VOldNoteForPospaid = PostpaidToSupplier.Note , @VOldNextPaymentDate = PostpaidToSupplier.NextPaymentDate , @Notepostpaid = PostpaidToSupplier.Note , @NextPaymentDateForPostPaid = PostpaidToSupplier.NextPaymentDate
            FROM            PostPaid INNER JOIN
                         PostpaidToSupplier ON PostPaid.PostpaidID = PostpaidToSupplier.PostpaidID
						 Where PostpaidToSupplier.OrderID = @OrderID



			IF @VOldPostpaidID is not null
			begin


				set @AmountPostpaid = @AmountPostpaid +  @VOldAmounPostpaid;

			  if @VOldAmounPostpaid != @AmountPostpaid or @AmountPostpaid is null or @VOldSupplierID != @SupplierID or @SupplierID is null 
	   begin

	   		   	SET @IsChangePostPaid = 1;

	        delete PostpaidToSupplier Where PostpaidToSupplier.OrderID = @OrderID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


	    	 UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @VOldAmounPostpaid
            WHERE [SupplierID]   = @VOldSupplierID;


			

		end
		    
			end

			UPDATE [dbo].[Suppliers]
                              SET [TotalDebt] = TotalDebt - @VOldAmountCheaks
                             WHERE [SupplierID]   = @VOldSupplierID;
		end
		 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;


		END
	
	    IF @VOldStatusOfCheck = 1
		begin

		 UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance + @VOldAmountCheaks,
		   IsActive = 1
           WHERE [AccountID]  = @VFromBankAccountIDCheck;

		UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;
		END

	 END
	          
			  -- if + -
	        if @VOldAmountCheaks != @AmountCheck or @VCheckNumber != @CheckNumber  or @VFromBankAccountIDCheck !=  @FromBankAccountIDForCheck or @VOldSupplierID !=  @SupplierID
			begin
						SET	 @IsChange = 1;

						IF @VOldStatusOfCheck is null
						begin

						      if(@OrderID is not null )
							  begin
					    	  UPDATE [dbo].[Suppliers]
                              SET [TotalDebt] = TotalDebt - @VOldAmountCheaks
                             WHERE [SupplierID]   = @VOldSupplierID;
							 end


						END
						
							 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID; 
			END   
		
		
		-- if + - excute Check
			 IF @VOldAmountCheaks = @AmountCheck AND @VCheckNumber = @CheckNumber AND @VFromBankAccountIDCheck = @FromBankAccountIDForCheck AND ( (@VOldStatusOfCheck is null AND @CheckStatus = 1) ) AND @SupplierID = @VOldSupplierID
			begin
						SET	 @IsChange = 0;
						
							EXEC SP_ExecutePaymentOfTheCheckToTheSupplier
	@CheckToSupplierID = @VOldCheckToSupplierID;


		
 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt - @VOldAmountCheaks
    WHERE [SupplierID] = @SupplierID;
	      


	       END

	 

	 END


	 
			 if  @AmountCheck is not null
			 BEGIN

			     if @IsChange = 1
BEGIN
     BEGIN
	  DECLARE @VNewCheckID INT;
      DECLARE @VNewCheckToSupplierID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 0,
	@CheckStatus = @CheckStatus,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @VNewCheckID OUTPUT;

	--------------------
	  EXEC SP_AddNewBankCheckToSupplier 
    @CheckID = @VNewCheckID, 
    @SupplierID = @SupplierID, 
	@FromAccountID = @FromBankAccountIDForCheck,
	@OrderID = @OrderID,
	@Note = @NoteCheck,
    @NewCheckToSupplierID = @VNewCheckToSupplierID OUTPUT;

	---------------------
	if @CheckStatus = 1
	BEGIN

	EXEC SP_ExecutePaymentOfTheCheckToTheSupplier
	@CheckToSupplierID = @VNewCheckToSupplierID;

	 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt - @AmountCheck
    WHERE [SupplierID] = @SupplierID;

    END
	
   

     END
ENd
end



     
    ----------- Postpaid


	if @AmountPostpaid is not null
      BEGIN
		  if @IsChangePostPaid = 1
		    begin 
	 DECLARE @VNewPostpaidID INT;
     DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @AmountPostpaid, 
    @Status = 1,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidToSupplier
	@SupplierID  = @SupplierID ,
	@PostpaidID = @VNewPostpaidID,
	@OrderID = @OrderID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @CheckCashingDate,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;


 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt + @AmountPostpaid
    WHERE [SupplierID] = @SupplierID;
	      END

	 ENd





    COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
    -- Error handling code here
END CATCH;

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateClient]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateClient]
    @ClientID int,
	@PersonID int,
    @Name nvarchar(200),
    @PhoneNumber NVARCHAR(20),
	@Address NVARCHAR(100),
	@ClientTypeID smallint,
	@Limit Money,
	@Note nvarchar(300),
	@ClientClassification nvarchar(100)
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

   EXEC SP_UpdatePerson 
    @PersonID = @PersonID,
    @Name = @Name,
    @PhoneNumber = @PhoneNumber,
    @Address = @Address;
  
 UPDATE [dbo].[Clients]
    SET [Limit] = @Limit,
		[ClientTypeID] = @ClientTypeID,
		[Note] = @Note,
		[ClientClassificationID] = (select ClientsClassificationID from ClientClassification WHERE Type =@ClientClassification )
    WHERE [ClientID] = @ClientID;
    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateClientType]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_UpdateClientType]
    @ClientTypeID SMAllint,
    @Name nvarchar(100)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[ClientTypes]
    SET [Name] = @Name
    WHERE [ClientTypeID] = @ClientTypeID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateDamagedType]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateDamagedType]
    @DamagedTypeID tinyint,
    @DamagedTypeName NVARCHAR(100)
 WITH ENCRYPTION AS
BEGIN
    UPDATE [dbo].[DamagedType]
    SET 
        [Name] = @DamagedTypeName
		WHERE [DamagedTypeID] = @DamagedTypeID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateDoingFirstInFirstOutDefault]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateDoingFirstInFirstOutDefault]
    @SaleID int,  
    @ProductID INT,
    @Quantity DECIMAL(11, 2),
	@WareHouse  nvarchar(150),
    @MeasuringUnit NVARCHAR(70)
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

    DECLARE @purchasesInvoiceID int;  DECLARE @RemainingQuantity DECIMAL(11, 2); DECLARE @RowsCount smallint; DECLARE @DiffrenceQuantity DECIMAL(11, 2); 



                    			Select Top 1  @purchasesInvoiceID = purchasesInvoiceID , @RemainingQuantity = RemainingQuantity   From (
                    				SELECT  ROW_NUMBER() OVER (ORDER BY DATEDIFF(DAY, GETDATE(), PurchaseInvoice.EndDate)) AS RowIndex,   PurchaseInvoice.purchasesInvoiceID, PurchaseInvoice.RemainingQuantity, MeasuringUnit.MeasuringUnit , PurchaseInvoice.EndDate As EndDate 
                    
                    FROM            PurchaseInvoice INNER JOIN
                                             Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                                             Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                                             MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                                             WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
                    						 Where Products.ProductID = @ProductID and   PurchaseInvoice.RemainingQuantity > 0 
                    	)R1

                    
					                       DECLARE  @SmallerUnit NVARCHAR(70); 
	                 SELECT   Top 1   @SmallerUnit = MeasuringUnit.MeasuringUnit
FROM            Units INNER JOIN
                         MeasuringUnit ON Units.MeasuringUnitID = MeasuringUnit.MeasuringUnitID
						 WHERE ProductID = @ProductID
						 order by RankSize desc     





                EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @ProductID,
                @FromMeasuringUnitName = @MeasuringUnit ,
                @ToMeasuringUnitName = @SmallerUnit,
	            @Quantity = @Quantity,
                @Amount = @DiffrenceQuantity OUTPUT


				if @DiffrenceQuantity <= @RemainingQuantity
				begin
				
                UPDATE [dbo].[PurchaseInvoice]
                SET [RemainingQuantity] = RemainingQuantity - @DiffrenceQuantity
                WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
				
				  INSERT INTO MovementsOfGoodsSold(MovementOfGoodsSoldID	,SaleID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID	,SaleDate) 
            VALUES (ISNULL((SELECT MAX(MovementOfGoodsSoldID) + 1 FROM MovementsOfGoodsSold), 1)  ,@SaleID ,@purchasesInvoiceID,@DiffrenceQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @SmallerUnit ), GETDATE())




                                   
								   COMMIT TRANSACTION; 
                                       RETURN; 
                                   

				end
				ELSE
				begin
				
			            While @DiffrenceQuantity != 0
			            begin
			            
                        			Select Top 1   @purchasesInvoiceID = purchasesInvoiceID , @RemainingQuantity = RemainingQuantity  From (
                        				SELECT  ROW_NUMBER() OVER (ORDER BY DATEDIFF(DAY, GETDATE(), PurchaseInvoice.EndDate)) AS RowIndex,   PurchaseInvoice.purchasesInvoiceID, PurchaseInvoice.RemainingQuantity, MeasuringUnit.MeasuringUnit , PurchaseInvoice.EndDate As EndDate 
                        
                        FROM            PurchaseInvoice INNER JOIN
                                                 Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                                                 Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                                                 MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                                                 WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
                        						 Where  WareHouse.Name = @WareHouse and Products.ProductID = @ProductID and   PurchaseInvoice.RemainingQuantity > 0 
                        	)R1
                            

						        if @DiffrenceQuantity >= @RemainingQuantity
						        begin
                                    UPDATE [dbo].[PurchaseInvoice]
                                    SET [RemainingQuantity] = 0
                                    WHERE [purchasesInvoiceID] = @purchasesInvoiceID;


									  INSERT INTO MovementsOfGoodsSold(MovementOfGoodsSoldID	,SaleID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID	,SaleDate) 
            VALUES (ISNULL((SELECT MAX(MovementOfGoodsSoldID) + 1 FROM MovementsOfGoodsSold), 1)  ,@SaleID ,@purchasesInvoiceID,@RemainingQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @SmallerUnit ), GETDATE())

                                  
                                    SET  @DiffrenceQuantity = @DiffrenceQuantity - @RemainingQuantity ;
                                   
	
						        end
								else
								begin
                                    UPDATE [dbo].[PurchaseInvoice]
                                    SET [RemainingQuantity] = @RemainingQuantity - @DiffrenceQuantity
                                    WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
                                  
								    INSERT INTO MovementsOfGoodsSold(MovementOfGoodsSoldID	,SaleID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID	,SaleDate) 
            VALUES (ISNULL((SELECT MAX(MovementOfGoodsSoldID) + 1 FROM MovementsOfGoodsSold), 1)  ,@SaleID ,@purchasesInvoiceID,@DiffrenceQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @SmallerUnit ), GETDATE())

			                    

									COMMIT TRANSACTION; 
                                   	return;

						        end

			            end


				end


          
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateDoingFirstInFirstOutDefaultForDamagedGoods]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateDoingFirstInFirstOutDefaultForDamagedGoods]
    @ProductID INT,
    @Quantity DECIMAL(11, 2),
	@WareHouse  nvarchar(150),
    @MeasuringUnit NVARCHAR(70)
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

    DECLARE @purchasesInvoiceID int;  DECLARE @RemainingQuantity DECIMAL(11, 2); 
	--DECLARE  @MeasuringUnitInInvoice NVARCHAR(70); 
	DECLARE @RowsCount smallint; DECLARE @DiffrenceQuantity DECIMAL(11, 2); 


                    			Select Top 1  @purchasesInvoiceID = purchasesInvoiceID , @RemainingQuantity = RemainingQuantity   From (
                    				SELECT  ROW_NUMBER() OVER (ORDER BY DATEDIFF(DAY, GETDATE(), PurchaseInvoice.EndDate)) AS RowIndex,   PurchaseInvoice.purchasesInvoiceID, PurchaseInvoice.RemainingQuantity, MeasuringUnit.MeasuringUnit , PurchaseInvoice.EndDate As EndDate 
                    
                    FROM            PurchaseInvoice INNER JOIN
                                             Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                                             Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                                             MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                                             WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
                    						 Where Products.ProductID = @ProductID and   PurchaseInvoice.RemainingQuantity > 0 
                    	)R1


                  DECLARE  @ToMeasuringUnitName  NVARCHAR(70); 
											SET @ToMeasuringUnitName = (
    SELECT TOP 1 MeasuringUnit.MeasuringUnit
    FROM MeasuringUnit 
    INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
    INNER JOIN Products ON Units.ProductID = Products.ProductID 
    WHERE Products.ProductID = @ProductID 	
    ORDER BY RankSize DESC
);



                EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @ProductID,
                @FromMeasuringUnitName = @MeasuringUnit ,
                @ToMeasuringUnitName = @ToMeasuringUnitName,
	            @Quantity = @Quantity,
                @Amount = @DiffrenceQuantity OUTPUT


				if @DiffrenceQuantity <= @RemainingQuantity
				begin
				
                UPDATE [dbo].[PurchaseInvoice]
                SET [RemainingQuantity] = RemainingQuantity - @DiffrenceQuantity
                WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
				
				  INSERT INTO MovementDamagedGoods(MovementDamagedGoodID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID,	DateOfDamage) 
            VALUES (ISNULL((SELECT MAX(MovementDamagedGoodID) + 1 FROM MovementDamagedGoods), 1) ,@purchasesInvoiceID,@DiffrenceQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName ), GETDATE()) 



	

                                   
								   COMMIT TRANSACTION; 
                                       RETURN; 
                                   

				end
				ELSE
				begin
				
			            While @DiffrenceQuantity != 0
			            begin
			            
                        			Select Top 1   @purchasesInvoiceID = purchasesInvoiceID , @RemainingQuantity = RemainingQuantity   From (
                        				SELECT  ROW_NUMBER() OVER (ORDER BY DATEDIFF(DAY, GETDATE(), PurchaseInvoice.EndDate)) AS RowIndex,   PurchaseInvoice.purchasesInvoiceID, PurchaseInvoice.RemainingQuantity, MeasuringUnit.MeasuringUnit , PurchaseInvoice.EndDate As EndDate 
                        
                        FROM            PurchaseInvoice INNER JOIN
                                                 Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                                                 Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                                                 MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                                                 WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
                        						 Where  WareHouse.Name = @WareHouse and Products.ProductID = @ProductID and   PurchaseInvoice.RemainingQuantity > 0 
                        	)R1
                            

						        if @DiffrenceQuantity >= @RemainingQuantity
						        begin
                                    UPDATE [dbo].[PurchaseInvoice]
                                    SET [RemainingQuantity] = 0
                                    WHERE [purchasesInvoiceID] = @purchasesInvoiceID;


					  INSERT INTO MovementDamagedGoods(MovementDamagedGoodID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID,	DateOfDamage)  
            VALUES (ISNULL((SELECT MAX(MovementDamagedGoodID) + 1 FROM MovementDamagedGoods), 1)  ,@purchasesInvoiceID,@RemainingQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName ), GETDATE()) 

                                  
                                    SET  @DiffrenceQuantity = @DiffrenceQuantity - @RemainingQuantity ;
                                   
	
						        end
								else
								begin
                                    UPDATE [dbo].[PurchaseInvoice]
                                    SET [RemainingQuantity] = @RemainingQuantity - @DiffrenceQuantity
                                    WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
                                  
					  		  INSERT INTO MovementDamagedGoods(MovementDamagedGoodID,	PurchaseInvoiceID,	Quantity,	MeasuringUnitID,	DateOfDamage) 
            VALUES (ISNULL((SELECT MAX(MovementDamagedGoodID) + 1 FROM MovementDamagedGoods), 1) ,@purchasesInvoiceID,@DiffrenceQuantity,
			(select MeasuringUnit.MeasuringUnitID From MeasuringUnit Where MeasuringUnit.MeasuringUnit = @ToMeasuringUnitName ), GETDATE()) 

			                    

									COMMIT TRANSACTION; 
                                   	return;

						        end

			            end


				end


          
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateDoingFirstInFirstOutDefaultForTransferBetweenWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateDoingFirstInFirstOutDefaultForTransferBetweenWareHouse]
    @ProductID INT, 
	@ToProductID INT,
    @Quantity DECIMAL(11, 2),
	@WareHouse  nvarchar(150),
    @MeasuringUnit NVARCHAR(70)
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

    DECLARE @purchasesInvoiceID int;  DECLARE @RemainingQuantity DECIMAL(11, 2);  DECLARE  @SmallerUnit NVARCHAR(70);DECLARE  @MeasuringUnitInInvoice NVARCHAR(70); DECLARE @RowsCount smallint; DECLARE @DiffrenceQuantity DECIMAL(11, 2);



                    			Select Top 1  @purchasesInvoiceID = purchasesInvoiceID , @RemainingQuantity = RemainingQuantity   ,@MeasuringUnitInInvoice = MeasuringUnit  From (
                    				SELECT  ROW_NUMBER() OVER (ORDER BY DATEDIFF(DAY, GETDATE(), PurchaseInvoice.EndDate)) AS RowIndex,   PurchaseInvoice.purchasesInvoiceID, PurchaseInvoice.RemainingQuantity, MeasuringUnit.MeasuringUnit , PurchaseInvoice.EndDate As EndDate 
                    
                    FROM            PurchaseInvoice INNER JOIN
                                             Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                                             Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                                             MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                                             WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
                    						 Where Products.ProductID = @ProductID and   PurchaseInvoice.RemainingQuantity > 0 
                    	)R1

                    
					set @SmallerUnit = (
                SELECT TOP 1   MeasuringUnit.MeasuringUnit
                   FROM MeasuringUnit 
                   INNER JOIN Units ON MeasuringUnit.MeasuringUnitID = Units.MeasuringUnitID 
                   INNER JOIN Products ON Units.ProductID = Products.ProductID 
                   WHERE 
                       Products.ProductID = @ProductID 
					   order by RankSize desc
                		)
               




				-- SmallestUnit
                EXEC  dbo.SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity    
				@ProductID = @ProductID,
                @FromMeasuringUnitName = @MeasuringUnit ,
                @ToMeasuringUnitName = @SmallerUnit,
	            @Quantity = @Quantity,
                @Amount = @DiffrenceQuantity OUTPUT





			if @DiffrenceQuantity <= @RemainingQuantity
			begin
			
            UPDATE [dbo].[PurchaseInvoice]
            SET [RemainingQuantity] = RemainingQuantity - @DiffrenceQuantity
            WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
				
			INSERT INTO [dbo].[PurchaseInvoice]
           ([purchasesInvoiceID]
           ,[OrderID]
           ,[ProductID]
           ,[Amount]
           ,[MeasuringUnitID]
           ,[UnitPrice]
           ,[TotalPrice]
           ,[ProductionDate]
           ,[EndDate]
           ,[RemainingQuantity]
		   ,[QuantityInSmallerUnit]
		   ,[UnitPriceInSmallerUnit])
SELECT 
           (Select Max(purchasesInvoiceID) + 1 From PurchaseInvoice )-- Keep the same or generate a new ID if it's an identity column
           ,[OrderID]
           ,@ToProductID -- Replace this with the new ProductID value
           ,0
           ,[MeasuringUnitID]
           ,0
           ,0
           ,[ProductionDate]
           ,[EndDate]
           ,@DiffrenceQuantity,
		   @DiffrenceQuantity,
		   [UnitPriceInSmallerUnit]
FROM [dbo].[PurchaseInvoice]
WHERE purchasesInvoiceID = @purchasesInvoiceID;

								   COMMIT TRANSACTION; 
                                       RETURN; 
                                   

				end
				ELSE
				begin
				
			            While @DiffrenceQuantity != 0
			            begin
			            
                        			Select Top 1   @purchasesInvoiceID = purchasesInvoiceID , @RemainingQuantity = RemainingQuantity ,@MeasuringUnitInInvoice = MeasuringUnit  From (
                        				SELECT  ROW_NUMBER() OVER (ORDER BY DATEDIFF(DAY, GETDATE(), PurchaseInvoice.EndDate)) AS RowIndex,   PurchaseInvoice.purchasesInvoiceID, PurchaseInvoice.RemainingQuantity, MeasuringUnit.MeasuringUnit , PurchaseInvoice.EndDate As EndDate 
                        
                        FROM            PurchaseInvoice INNER JOIN
                                                 Orders ON PurchaseInvoice.OrderID = Orders.OrderID INNER JOIN
                                                 Products ON PurchaseInvoice.ProductID = Products.ProductID INNER JOIN
                                                 MeasuringUnit ON PurchaseInvoice.MeasuringUnitID = MeasuringUnit.MeasuringUnitID INNER JOIN
                                                 WareHouse ON Orders.WareHouseID = WareHouse.WareHouseID AND Products.WareHouseID = WareHouse.WareHouseID
                        						 Where  WareHouse.Name = @WareHouse and Products.ProductID = @ProductID and   PurchaseInvoice.RemainingQuantity > 0 
                        	)R1



						        if @DiffrenceQuantity >= @RemainingQuantity
						        begin
                                    UPDATE [dbo].[PurchaseInvoice]
                                    SET [RemainingQuantity] = 0
                                    WHERE [purchasesInvoiceID] = @purchasesInvoiceID;



			INSERT INTO [dbo].[PurchaseInvoice]
           ([purchasesInvoiceID]
           ,[OrderID]
           ,[ProductID]
           ,[Amount]
           ,[MeasuringUnitID]
           ,[UnitPrice]
           ,[TotalPrice]
           ,[ProductionDate]
           ,[EndDate]
           ,[RemainingQuantity]
		   ,[QuantityInSmallerUnit]
		   ,[UnitPriceInSmallerUnit])
SELECT 
           (Select Max(purchasesInvoiceID) + 1 From PurchaseInvoice )-- Keep the same or generate a new ID if it's an identity column
           ,[OrderID]
           ,@ToProductID -- Replace this with the new ProductID value
           ,0
           ,[MeasuringUnitID]
           ,0
           ,0
           ,[ProductionDate]
           ,[EndDate]
           ,@RemainingQuantity
		   ,@RemainingQuantity
		   ,[UnitPriceInSmallerUnit]
FROM [dbo].[PurchaseInvoice]
WHERE purchasesInvoiceID = @purchasesInvoiceID;
        
                                    SET  @DiffrenceQuantity = @DiffrenceQuantity - @RemainingQuantity ;
                                   
	
						        end
								else
								begin
                                    UPDATE [dbo].[PurchaseInvoice]
                                    SET [RemainingQuantity] = @RemainingQuantity - @DiffrenceQuantity
                                    WHERE [purchasesInvoiceID] = @purchasesInvoiceID;
                               

			INSERT INTO [dbo].[PurchaseInvoice]
           ([purchasesInvoiceID]
           ,[OrderID]
           ,[ProductID]
           ,[Amount]
           ,[MeasuringUnitID]
           ,[UnitPrice]
           ,[TotalPrice]
           ,[ProductionDate]
           ,[EndDate]
           ,[RemainingQuantity]
		   ,[QuantityInSmallerUnit]
		   ,[UnitPriceInSmallerUnit])
SELECT 
           (Select Max(purchasesInvoiceID) + 1 From PurchaseInvoice )-- Keep the same or generate a new ID if it's an identity column
           ,[OrderID]
           ,@ToProductID -- Replace this with the new ProductID value
           ,0
           ,[MeasuringUnitID]
           ,0
           ,0
           ,[ProductionDate]
           ,[EndDate]
           ,@DiffrenceQuantity
		   ,@DiffrenceQuantity
		   ,[UnitPriceInSmallerUnit]
FROM [dbo].[PurchaseInvoice]
WHERE purchasesInvoiceID = @purchasesInvoiceID;
        



			                    

									COMMIT TRANSACTION; 
                                   	return;
						        end
			            end
				end
          
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH;
END;


GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateEmployee]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateEmployee]
    @EmployeeID INT,
    @PersonID INT,
    @Name NVARCHAR(200),
    @Phone NVARCHAR(20),
    @Address NVARCHAR(200),
    @PositionID smallint,
	@IsDelete bit,
	 @WorkStartTime time(0), 
	@WorkEndTime time(0),
	@NumberOfWorkingHours decimal(4,2)
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;


BEGIN TRY

   EXEC SP_UpdatePerson 
    @PersonID = @PersonID,
    @Name = @Name,
    @PhoneNumber = @Phone,
    @Address = @Address;

	UPDATE [dbo].[Employees]
    SET [PositionID] = @PositionID,
        [IsActive] = @IsDelete,
	    [WorkStartTime] = @WorkStartTime,
        [WorkEndTime] = @WorkEndTime,
		[NumberOfWorkingHours] =@NumberOfWorkingHours
    WHERE [EmployeeID] = @EmployeeID;
	 COMMIT;
END TRY
BEGIN CATCH
    -- Rollback in case of error
    ROLLBACK;
    -- Error handling code here
END CATCH;


END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateExpense]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdateExpense]
	@ExpenseID smallint, 
    @ExpenseName NVARCHAR(100) ,
	@Section NVARCHAR(50) 
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].Expenses
    SET
	 [Name] = @ExpenseName,
	 [SectionID] =  ISNULL((Select Sections.SectionID from Sections Where Sections.Name = @Section ), NULL)
    WHERE [ExpenseID] = @ExpenseID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateItem]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_UpdateItem]
     @ItemID smallint,
    @Name NVARCHAR(100) OUTPUT,
	@SectionID tinyint OUTPUT,
	@Note NVARCHAR(200) OUTPUT
 WITH ENCRYPTION AS
BEGIN
    UPDATE [dbo].[Items]
    SET [Name] = @Name,
        [SectionID] = @SectionID,
        [Note] = @Note
    WHERE [ItemID] = @ItemID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateLastRunInPaymentMethod]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_UpdateLastRunInPaymentMethod]
    @ErrorLogID int,
	@ErrorSeverity smallint
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].ErrorLog
    SET [ErrorSeverity] = @ErrorSeverity 
    WHERE [ErrorLogID] = @ErrorLogID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateMainSettings]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdateMainSettings]
	@DefaultSaleReturnDuration smallint,
	@Tax SMALLINT,
    @CompanyName NVARCHAR(150),
	@CompanyPhoneNumber NVARCHAR(150),
	@Email NVARCHAR(150),
	@MainTitle NVARCHAR(150),
    @Fax NVARCHAR(150),
    @CommercialRegistrationNumber NVARCHAR(150),
    @TaxNumber NVARCHAR(150),
	@LogoImagePath NVARCHAR(150),
	@backupPath NVARCHAR(150),
    @LogoTextPath NVARCHAR(150),
	@language NVARCHAR(150)
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

    UPDATE [dbo].[Settings] SET [DefaultValue] = @DefaultSaleReturnDuration WHERE SettingID = 1;
    UPDATE [dbo].[Settings] SET [DefaultValue] = @Tax WHERE SettingID = 2;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @CompanyName WHERE SettingID = 3;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @CompanyPhoneNumber WHERE SettingID = 4;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @Email WHERE SettingID = 5;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @MainTitle WHERE SettingID = 6;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @Fax WHERE SettingID = 7;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @CommercialRegistrationNumber WHERE SettingID = 8;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @TaxNumber WHERE SettingID = 9;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @LogoImagePath WHERE SettingID = 10;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @backupPath WHERE SettingID = 11;
    UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @LogoTextPath WHERE SettingID = 12;
	UPDATE [dbo].[Settings] SET [DefaultValueAsString] = @language WHERE SettingID = 54;


    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateMeasuringUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_UpdateMeasuringUnit]
    @MeasuringUnitID SMAllint,
    @MeasuringUnit nvarchar(70)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[MeasuringUnit]
    SET [MeasuringUnit] = @MeasuringUnit
    WHERE [MeasuringUnitID] = @MeasuringUnitID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateOrder]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateOrder]
     @OrderID Int,
	 @ReturnTheGoods bit,
     @AllInvoiceString NVARCHAR(MAX),
     @RowsCount smallint,
     @ProccesName nvarchar(200), 
     @SupplierName nvarchar(200),
     @TotalPrice decimal(11, 2),
     @Delivery bit,
	 @TransportationExpensesPrice decimal(11,2),
	 @CarID smallint,
     @ExpectedDeliveryDate datetime,
     @ActualReceiptDate datetime,
     @ReceivingStatus bit,
     @PaymentMethod nvarchar(100),
     @Note nvarchar(300),
     @WareHouse  nvarchar(150),
     @Discount tinyint,
	 @UserID smallint,

        	 -- Payments

	 -- Cash
	 @AmountCash decimal(12, 2),
	 @TreasuryID smallint,
	 --
	 -- Postpaid
	 @AmountPostpaid decimal(12, 2),
	 @Notepostpaid nvarchar(150),
	 @NextPaymentDateForPostPaid datetime,
	 --
	 
	 -- Bank Transfer
	 @FromBankAccountID smallint,	
	 @ToBankAccountID smallint,
	 @AmountBankTransfer decimal(12, 2),
	 @NoteBankTransfer nvarchar(150),
	 --
	 
	 -- Checks
	 @CheckNumber  nvarchar(20),
	 @AmountCheck decimal(12, 2),
	 @FromBankAccountIDForCheck smallint,	
	 @CheckStatus bit,
	 @NoteCheck nvarchar(150),
	 @CheckCashingDate date
	 --

    WITH ENCRYPTION AS
    BEGIN
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
    
    

 
  if @PaymentMethod  is not null
  BEGIN

	Declare @VTotalPrice decimal(12,2); set	@VTotalPrice = 0;

	 if @AmountPostpaid is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountPostpaid;      end

	  if @AmountCash is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCash;      end
	
	 if  @AmountBankTransfer is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountBankTransfer;      end

	  if  @AmountCheck is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCheck;      end

	 if @VTotalPrice != @TotalPrice
	 begin
	 return -1;
	 end

  END


   DECLARE @SupplierID smallINT;
   Declare @VOldAmountForTotalPrice  decimal(11, 2) = (select TotalPrice from Orders Where OrderID = @OrderID)
		 set @SupplierID = ( SELECT  Suppliers.SupplierID
    FROM            Suppliers INNER JOIN
                             Persons ON Suppliers.PersonID = Persons.PersonID Where Persons.Name = @SupplierName);
  
  



        UPDATE Orders Set [ProcessName] = @ProccesName ,
		[SupplierID] = @SupplierID  ,
		[TotalPrice] = @TotalPrice ,
		[Delivery]  =  @Delivery ,
		[ExpectedDeliveryDate] = @ExpectedDeliveryDate ,
		[ActualReceiptDate] = @ActualReceiptDate,
		[ReceivingStatus] = @ReceivingStatus,
		[PaymentMethodID] = (select PaymentMethodID From PaymentMethods Where MethodName = @PaymentMethod),
		[Note] = @Note,
		[WareHouseID] = (select WareHouse.WareHouseID From WareHouse Where WareHouse.Name = @WareHouse),
		[UserID]  = @UserID
     Where Orders.OrderID = @OrderID;

	 if @ReturnTheGoods = 1
	 begin
	       EXEC SP_ReturnTheGoodsToTheirPlaceForOrder @OrderID = @OrderID;
	 end

	 delete PurchaseInvoice Where PurchaseInvoice.OrderID = @OrderID;

	     EXEC SP_AddNewPurchaseInvoice
    @InvoiceString = @AllInvoiceString, @OrderID = @OrderID , @RowsCount = @RowsCount,	@WareHouse  = @WareHouse , @ReceivingStatus = @ReceivingStatus


	--  Delivery

	 if @ReturnTheGoods != 1
	 begin
	 	 	update Suppliers 
		set Suppliers.TransportationExpenses = TransportationExpenses - (SELECT        Price
FROM            TransportationsExpenses where OrderID = @OrderID and ItWasReceived = 0 )
		where SupplierID = @SupplierID


	   delete TransportationsExpenses  Where TransportationsExpenses.OrderID = @OrderID;

 
	 end



	if @CarID is not null And  @Delivery  = 1 
    BEGIN

	    DECLARE @NewTransportationExpensesID INT;

		DECLARE  @ItWasReceived BIT = 0;
		IF @ReceivingStatus is null
		begin
		set @ItWasReceived = 0;
		end
		else if @ReceivingStatus = 1
		begin
		set @ItWasReceived = 1;
		end


    EXEC SP_AddNewTransportationExpenses 
    @OrderID = @OrderID, 
    @VehicleID = @CarID, 
    @TransportationPrice = @TransportationExpensesPrice,
	@SupplierID = @SupplierID,
	@ItWasReceived = @ItWasReceived,
    @NewTransportationExpensesID = @NewTransportationExpensesID OUTPUT;
    
    END

  if @VOldAmountForTotalPrice != @TotalPrice
  begin
  if @VOldAmountForTotalPrice > @TotalPrice
  begin
    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - (@VOldAmountForTotalPrice - @TotalPrice)
            WHERE [SupplierID]   = @SupplierID;

			INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountForTotalPrice - @TotalPrice,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) - (@VOldAmountForTotalPrice - @TotalPrice)),(Select SettingID from Settings where SettingID = 51),1)

            END
	else
	begin
	    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt + (@TotalPrice - @VOldAmountForTotalPrice )
            WHERE [SupplierID]   = @SupplierID;

					     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@TotalPrice - @VOldAmountForTotalPrice ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) +( @TotalPrice - @VOldAmountForTotalPrice)),(Select SettingID from Settings where SettingID = 52),0)
    END
	 

  end


-- Deleted Old Payments

	--- Cash

			DECLARE @VOldCashingID INT;
			DECLARE @VOldTreasuryID tinyint;
			DECLARE @VOldAmountCash decimal(12,2);
			DECLARE @VOldSupplierID smallINT; --
			Declare @IsChangeCash bit;

			SET @IsChangeCash = 1;

            SELECT    @VOldCashingID =    Cashing.CashingID,@VOldAmountCash = Cashing.Amount,@VOldTreasuryID = Cashing.TreasuryID, @VOldSupplierID = CashingToSuppliers.SupplierID
FROM            Cashing INNER JOIN
                         CashingToSuppliers ON Cashing.CashingID = CashingToSuppliers.CashingID
						 Where CashingToSuppliers.OrderID = @OrderID;

			IF @VOldCashingID is not null
		begin
		    
			-- if Same
			if @VOldAmountCash = @AmountCash And @VOldSupplierID = @SupplierID AND  @VOldTreasuryID = @TreasuryID
			begin
				SET @IsChangeCash = 0;
			end
	        
			-- if Delete or + -
			if @VOldAmountCash != @AmountCash  or @AmountCash is null or @VOldSupplierID != @SupplierID or  @VOldTreasuryID != @TreasuryID or @TreasuryID is null 
			begin
				SET @IsChangeCash = 1;
				 delete CashingToSuppliers Where CashingToSuppliers.CashingID = @VOldCashingID;
				 delete Cashing Where CashingID = @VOldCashingID;
				 UPDATE [dbo].[Treasurys]
                 SET [Balance] = Treasurys.Balance + @VOldAmountCash ,IsActive = 1
                 WHERE [TreasuryID] = @VOldTreasuryID;

		    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt + @VOldAmountCash
            WHERE [SupplierID]   = @VOldSupplierID;
            END
		
		       IF  @AmountCash is null
		       begin
			             		SET @IsChangeCash = 0;
			   END



		end
   ---
   --- PostPaid

            DECLARE @VOldPostpaidID INT;
            DECLARE @VOldAmounPostpaid decimal(12,2);
        	Declare @IsChangePostPaid bit;
			Declare @VOldNoteForPospaid nvarchar(150);
	     	Declare @VOldNextPaymentDate datetime;
			declare @VOldSupplierIDForPostPaid smallint;

			SET @IsChangePostPaid = 1;


            SELECT      @VOldPostpaidID =  PostPaid.PostpaidID,@VOldAmounPostpaid = PostPaid.Amount , @VOldNoteForPospaid = PostpaidToSupplier.Note , @VOldNextPaymentDate = PostpaidToSupplier.NextPaymentDate , @VOldSupplierIDForPostPaid = PostpaidToSupplier.SupplierID
            FROM            PostPaid INNER JOIN
                         PostpaidToSupplier ON PostPaid.PostpaidID = PostpaidToSupplier.PostpaidID
						 Where PostpaidToSupplier.OrderID = @OrderID

	
			IF @VOldPostpaidID is not null
			begin


			 -- if same 
		   if @VOldAmounPostpaid = @AmountPostpaid AND @VOldSupplierIDForPostPaid = @SupplierID 
		   begin
		   	SET @IsChangePostPaid = 0;
			  if @VOldNoteForPospaid != @NoteCheck or @VOldNextPaymentDate != @NextPaymentDateForPostPaid
			  begin
			   UPDATE [dbo].PostpaidToSupplier
               SET Note = @NoteCheck,
			  NextPaymentDate = @NextPaymentDateForPostPaid
               WHERE [PostpaidToSupplier].PostpaidID   = @VOldPostpaidID;
			  end

		   end

		   	   -- deleted or + -
		  if @VOldAmounPostpaid != @AmountPostpaid or @AmountPostpaid is null or @VOldSupplierIDForPostPaid != @SupplierID or @SupplierID is null 
	   begin
	   		   	SET @IsChangePostPaid = 1;
	        delete PostpaidToSupplier Where PostpaidToSupplier.OrderID = @OrderID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


	    	 --UPDATE [dbo].[Suppliers]
       --     SET [TotalDebt] = TotalDebt - @VOldAmounPostpaid
       --     WHERE [SupplierID]   = @SupplierID;

		end
		    if @AmountPostpaid is null
			begin 
                SET @IsChangePostPaid = 0;
			end
			end
    ---

		 -- Bank Transfer

		    DECLARE @VOldBankTransferID INT;
			DECLARE @VFromBankAccountID smallint;
			DECLARE @VToBankAccountID smallint;
			DECLARE @VOldAmountBankTransfer decimal(12,2);
			Declare @VOldNoteForBankTransfer nvarchar(150);
			Declare @IsChangeBankTransfer bit;
			declare @VOldSupplierIDForBankTransfer smallint;
			SET @IsChangeBankTransfer = 1;


SELECT  Top 1  @VOldBankTransferID =    BankTransfer.BankTransferID, @VFromBankAccountID = BankTransfer.FromBankAccountID, @VToBankAccountID = BankTransfer.ToBankAccountID, @VOldAmountBankTransfer = BankTransfer.Amount,@VOldSupplierIDForBankTransfer = BankTransferToSupplier.SupplierID, @VOldNoteForBankTransfer = BankTransferToSupplier.Note
FROM            BankTransfer INNER JOIN
                         BankTransferToSupplier ON BankTransfer.BankTransferID = BankTransferToSupplier.BankTransferID
						 Where BankTransferToSupplier.OrderID = @OrderID;


			IF @VOldBankTransferID is not null
			begin
			-- Same
			if @VOldAmountBankTransfer = @AmountBankTransfer and @VFromBankAccountID = @FromBankAccountID and @VOldSupplierIDForBankTransfer = @SupplierID And @VToBankAccountID = @ToBankAccountID
		    	begin

				SET @IsChangeBankTransfer = 0;

				if @VOldNoteForBankTransfer != @NoteBankTransfer
				begin
				  UPDATE [dbo].[BankTransferToSupplier]
                SET [Note] = @NoteBankTransfer
                WHERE BankTransferID  = @VOldBankTransferID;
		        End

			End

			-- Deleted or + - 
			if @VOldAmountBankTransfer != @AmountBankTransfer or @AmountBankTransfer is null or @VFromBankAccountID != @FromBankAccountID or @FromBankAccountID IS NULL or @VOldSupplierIDForBankTransfer != @SupplierID or @VToBankAccountID != @ToBankAccountID
			begin	
						SET @IsChangeBankTransfer = 1;


	        delete BankTransferToSupplier Where BankTransferToSupplier.OrderID = @OrderID;

			
		    delete BankTransfer Where BankTransferID = @VOldBankTransferID;

					    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt + @VOldAmountBankTransfer
            WHERE [SupplierID]   = @SupplierID;

	  	   UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance + @VOldAmountBankTransfer,
		   IsActive = 1
           WHERE [AccountID]  = @VFromBankAccountID;
		   end
			 end

			IF @AmountBankTransfer is null
			BEGIN
							SET @IsChangeBankTransfer = 0;

			END
			 -------------------

			  -- Cheaks
			  

	   	    DECLARE @VOldCheckID INT;
		    DECLARE @VOldCheckToSupplierID INT;
		    DECLARE @VFromBankAccountIDCheck smallint;
			declare @VOldStatusOfCheck bit;
			DECLARE @VOldAmountCheaks decimal(12,2);
			Declare @VCheckNumber nvarchar(20);
	        Declare @IsSameCheck bit;
			Declare @IsCheckDone bit;
            Declare @OldCheckCashingDate date;
		    DECLARE @VOldSupplierIDForChecks smallint;


			Declare @IsChange bit;
	    	SET	 @IsChange = 1;


			 SELECT    Top 1 @VOldCheckID = Checks.CheckID,@VFromBankAccountIDCheck = ChecksToSuppliers.BankAccountID, @VCheckNumber = Checks.CheckNumber,@VOldAmountCheaks= Checks.Amount, @VOldStatusOfCheck = Checks.CheckStatus , @OldCheckCashingDate = Checks.CheckCashingDate, @VOldCheckToSupplierID = ChecksToSuppliers.CheckToSupplierID , @VOldSupplierIDForChecks = ChecksToSuppliers.SupplierID
FROM            Checks INNER JOIN
                         ChecksToSuppliers ON Checks.CheckID = ChecksToSuppliers.CheckID 
						  Where ChecksToSuppliers.OrderID = @OrderID and  (Checks.CheckStatus IS NULL OR Checks.CheckStatus != 0 )
						  				  order by ChecksToSuppliers.CheckToSupplierID desc
		
		    
		IF @VOldCheckID is not null 
		begin

		


		-- If Same Check
		  IF @VOldAmountCheaks = @AmountCheck 
    AND @VCheckNumber = @CheckNumber 
    AND @VFromBankAccountIDCheck = @FromBankAccountIDForCheck
    AND (
        (@VOldStatusOfCheck IS NULL AND @CheckStatus IS NULL) 
        OR (@VOldStatusOfCheck = 1 AND @CheckStatus = 1)
    )
    AND @SupplierID = @VOldSupplierIDForChecks

			begin
			set @IsChange = 0;

			UPDATE Checks 
			SET UserID = @UserID,
			CheckCashingDate = @OldCheckCashingDate
			Where Checks.CheckID = @VOldCheckID;

				UPDATE ChecksToSuppliers
			Set Note = @NoteCheck
			Where ChecksToSuppliers.CheckToSupplierID = @VOldCheckToSupplierID;
			end

	        -- Delete Check
    	    if @CheckStatus = 0
	 begin
	 			SET	 @IsChange = 0;



	    IF @VOldStatusOfCheck IS NULL
	    begin

	    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @VOldAmountCheaks
            WHERE [SupplierID]   = @VOldSupplierIDForChecks;


		 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;

		END
	
	    IF @VOldStatusOfCheck = 1
		begin

		 UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance + @VOldAmountCheaks,
		   IsActive = 1
           WHERE [AccountID]  = @VFromBankAccountIDCheck;
		    
		UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;
		END

	 END
	          
			  -- if + -
	        if @VOldAmountCheaks != @AmountCheck or @VCheckNumber != @CheckNumber  or @VFromBankAccountIDCheck !=  @FromBankAccountIDForCheck or @VOldSupplierIDForChecks !=  @SupplierID
			begin
						SET	 @IsChange = 1;

						--IF @VOldStatusOfCheck is null
						--begin
					 --   	  UPDATE [dbo].[Suppliers]
      --                        SET [TotalDebt] = TotalDebt - @VOldAmountCheaks
      --                       WHERE [SupplierID]   = @VOldSupplierID;
						--END
						IF @VOldStatusOfCheck = 1
						begin
					    	 UPDATE [dbo].[BanksAccounts]
                             SET [Balance] = Balance + @VOldAmountCheaks,
		                     IsActive = 1
                             WHERE [AccountID]  = @VFromBankAccountIDCheck;

							 	    	  UPDATE [dbo].[Suppliers]
                              SET [TotalDebt] = TotalDebt + @VOldAmountCheaks
                             WHERE [SupplierID]   = @VOldSupplierIDForChecks;
						END
							 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID; 
			END   
		
		
		-- if + - excute Check
			 IF @VOldAmountCheaks = @AmountCheck AND @VCheckNumber = @CheckNumber AND @VFromBankAccountIDCheck = @FromBankAccountIDForCheck AND ( (@VOldStatusOfCheck is null AND @CheckStatus = 1) ) AND @SupplierID = @VOldSupplierIDForChecks
			begin
						SET	 @IsChange = 0;
						
							EXEC SP_ExecutePaymentOfTheCheckToTheSupplier
	@CheckToSupplierID = @VOldCheckToSupplierID;

 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt - @VOldAmountCheaks
    WHERE [SupplierID] = @SupplierID;
	       
		   	     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status, CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountCheck),(Select SettingID from Settings where SettingID = 48),0,@VOldCheckID)

	        END


	-- if + - Wait Check After $
			 IF @VOldAmountCheaks = @AmountCheck 
    AND @VCheckNumber = @CheckNumber 
    AND @VFromBankAccountIDCheck = @FromBankAccountIDForCheck
    AND 
         @VOldStatusOfCheck = 1  AND @CheckStatus is null 
    
    AND @SupplierID = @VOldSupplierIDForChecks
			begin
						SET	 @IsChange = 0;
						
	  	   UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance + @VOldAmountCheaks,
		   IsActive = 1
           WHERE [AccountID]  = @VFromBankAccountIDCheck;
		   

		   	UPDATE Checks 
			SET DateOfCashingTheCheck = null,
			CheckStatus = null,
			UserID = @UserID
			Where Checks.CheckID = @VOldCheckID;

			
	    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt + @VOldAmountCheaks
            WHERE [SupplierID]   = @VOldSupplierIDForChecks;

			END

	 

	 END

	-- New Payments

     if @PaymentMethod  is not null
     BEGIN
      
     
    ----------- Postpaid

	if @AmountPostpaid is not null
      BEGIN
		  if @IsChangePostPaid = 1
		    begin 
	 DECLARE @VNewPostpaidID INT;
     DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @AmountPostpaid, 
    @Status = 1,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidToSupplier
	@SupplierID  = @SupplierID ,
	@PostpaidID = @VNewPostpaidID,
	@OrderID = @OrderID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @NextPaymentDateForPostPaid,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;


 --UPDATE [dbo].[Suppliers]
 --   SET [TotalDebt] = Suppliers.TotalDebt + @AmountPostpaid
 --   WHERE [SupplierID] = @SupplierID;
	      END


		  	          -- NEW 
	        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
             ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1), 
            @AmountPostpaid, 
            @SupplierID  , -- SupplierID
            NULL, -- ClientID
            NULl, -- EmployeeID
            NULL, -- ExpenseID
            2, 
            0, 
            @NextPaymentDateForPostPaid, 
            1, 
            @UserID, 
            @Note
        );



	 END

	 		   -- CustomerAccountStatement For PostPaid
	 begin
	           
			 if @IsChangePostPaid = 0  -- If Same Amount
			 begin
			 SET @IsChangePostPaid = 0;
			 end
			  if  @VOldAmounPostpaid is not null And @AmountPostpaid  is not null And @VOldAmounPostpaid != @AmountPostpaid -- Change Amount Postpaid 
			 begin

			    if	@AmountPostpaid > @VOldAmounPostpaid 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@AmountPostpaid - @VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) 
				-- +( @AmountPostpaid - @VOldAmounPostpaid)
				 ),(Select SettingID from Settings where SettingID = 35),0)
                 
				END
				else
				begin
				INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmounPostpaid - @AmountPostpaid,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) 
				-- - (@VOldAmounPostpaid - @AmountPostpaid)
				 ),(Select SettingID from Settings where SettingID = 36),1)
				end
			 end
			  if @VOldAmounPostpaid is null And @AmountPostpaid is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
               ,@SupplierID ,@OrderID ,getdate() ,@AmountPostpaid ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
               Where SupplierID = @SupplierID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 35),0)
            end
			  if @VOldAmounPostpaid is not null And @AmountPostpaid is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() ,@VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) ),(Select SettingID from Settings where SettingID = 36),1)
                 
			 end
	 end


-------- Cash

    if   @AmountCash is not null
          BEGIN
		  
		  IF @IsChangeCash = 1

   BEGIN
	 DECLARE @VNewCashingID INT;
     DECLARE @VCashingOrderID INT;

    EXEC SP_AddNewCashing 
    @Amount = @AmountCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 0,
    @NewCashingID = @VNewCashingID OUTPUT;


	 EXEC SP_AddNewCashingToSupplier 
    @OrderID = @OrderID, 
    @CashingID = @VNewCashingID, 
	@SupplierID = @SupplierID,
    @CashingOrderID = @VCashingOrderID OUTPUT;


	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance - @AmountCash
    WHERE [TreasuryID] = @TreasuryID;


	   	    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @AmountCash
            WHERE [SupplierID]   = @SupplierID;

	END
          END
    
    
			   -- CustomerAccountStatement For Cash
	 begin
	           
			 if @IsChangeCash = 0  -- If Same Amount
			 begin
			 SET @IsChangeCash = 0;
			 end
			  if  @VOldAmountCash is not null And @AmountCash  is not null And @VOldAmountCash != @AmountCash -- Change Amount Cash 
			 begin

			    if	@AmountCash > @VOldAmountCash 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@AmountCash - @VOldAmountCash ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) - (@AmountCash - @VOldAmountCash) ),(Select SettingID from Settings where SettingID = 30),1)
                 
				END
				else
				begin
				INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCash - @AmountCash,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) + (@VOldAmountCash - @AmountCash) ),(Select SettingID from Settings where SettingID = 31),0)
				end
			

			 end
			  if @VOldAmountCash is null And @AmountCash is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
               ,@SupplierID ,@OrderID ,getdate() ,@AmountCash ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
               Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountCash),(Select SettingID from Settings where SettingID = 30),1)
            end
			  if @VOldAmountCash is not null And @AmountCash is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCash ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) + @VOldAmountCash),(Select SettingID from Settings where SettingID = 32),0)
                 
			 end
	 end


		 --------------- BankTransfer

		 if  @AmountBankTransfer is not null
     BEGIN
	if @IsChangeBankTransfer = 1
	BEGIN


	  DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferToSupplierID INT;


	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountBankTransfer, 
    @FromAccountID = @FromBankAccountID, 
	@ToAccountID = @ToBankAccountID,
	@Status = 0,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	  EXEC SP_AddNewBankTransferToSupplier 
    @SupplierID = @SupplierID, 
    @BankTransferID = @VNewBankTransferID, 
	@OrderID = @OrderID,
	@Note = @NoteBankTransfer,
    @NewTransferID = @VTransferToSupplierID OUTPUT;
	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance - @AmountBankTransfer
    WHERE [AccountID] = @FromBankAccountID;

			    UPDATE [dbo].[Suppliers]
            SET [TotalDebt] = TotalDebt - @AmountBankTransfer
            WHERE [SupplierID]   = @SupplierID;

	END
     END
	
			   -- CustomerAccountStatement For BankTransfer
	 begin

			 if @IsChangeBankTransfer = 0  -- If Same Amount
			 begin
			 SET @IsChangeBankTransfer = 0;
			 end
			  if  @VOldAmountBankTransfer is not null And @AmountBankTransfer  is not null And @VOldAmountBankTransfer != @AmountBankTransfer -- Change Amount BankTransfer 
			 begin

			    if	@AmountBankTransfer > @VOldAmountBankTransfer 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@AmountBankTransfer - @VOldAmountBankTransfer ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) - (@AmountBankTransfer - @VOldAmountBankTransfer) ),(Select SettingID from Settings where SettingID = 37),1)
                 
				END
				else
				begin
				INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountBankTransfer - @AmountBankTransfer,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) + (@VOldAmountBankTransfer - @AmountBankTransfer) ),(Select SettingID from Settings where SettingID = 38),0)
				end
			

			 end
			  if @VOldAmountBankTransfer is null And @AmountBankTransfer is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
               ,@SupplierID ,@OrderID ,getdate() ,@AmountBankTransfer ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
               Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountBankTransfer),(Select SettingID from Settings where SettingID = 37),1)
            end
			  if @VOldAmountBankTransfer is not null And @AmountBankTransfer is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
			    INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
,@SupplierID ,@OrderID ,getdate() ,@VOldAmountBankTransfer ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
Where SupplierID = @SupplierID ORDER BY ID DESC) + @VOldAmountBankTransfer),(Select SettingID from Settings where SettingID = 39),0)
                 
			 end
	 end
	 

	 ----- Checks
	 
			 if  @AmountCheck is not null
			 BEGIN

			     if @IsChange = 1
BEGIN
     BEGIN
	  DECLARE @VNewCheckID INT;
      DECLARE @VNewCheckToSupplierID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 0,
	@CheckStatus = @CheckStatus,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @VNewCheckID OUTPUT;

	--------------------
	  EXEC SP_AddNewBankCheckToSupplier 
    @CheckID = @VNewCheckID, 
    @SupplierID = @SupplierID, 
	@FromAccountID = @FromBankAccountIDForCheck,
	@OrderID = @OrderID,
	@Note = @NoteCheck,
    @NewCheckToSupplierID = @VNewCheckToSupplierID OUTPUT;

	-------------------
	if @CheckStatus = 1
	BEGIN

	EXEC SP_ExecutePaymentOfTheCheckToTheSupplier
	@CheckToSupplierID = @VNewCheckToSupplierID;
	 UPDATE [dbo].[Suppliers]
    SET [TotalDebt] = Suppliers.TotalDebt - @AmountCheck
    WHERE [SupplierID] = @SupplierID;

    END

	--IF @CheckStatus IS NULL
	--begin
 --   UPDATE [dbo].[Suppliers]
 --   SET [TotalDebt] = Suppliers.TotalDebt + @AmountCheck
 --   WHERE [SupplierID] = @SupplierID;
	--end
     END
END
end


	  -- CustomerAccountStatement For Check
	 begin
	           
			 if @IsChange  = 0  -- If Same Amount
			 begin
			 SET @IsChange = 0;
			 end 
  
			  -- Cancled Check
			  if  @VOldAmountCheaks is not null and ( (@VCheckNumber != @CheckNumber )  or (@VFromBankAccountIDCheck != @FromBankAccountIDForCheck) OR (@AmountCheck is null) OR (@VOldAmountCheaks != @AmountCheck) OR (@VOldStatusOfCheck = 1   and @CheckStatus is null))
			 begin

			 if  @VOldStatusOfCheck = 1      
			 begin
						     -- CustomerAccountStatement
           
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status, CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) + @VOldAmountCheaks),(Select SettingID from Settings where SettingID = 49),0,@VOldCheckID)
			end
			else
			begin
			 INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status, CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 40),0,@VOldCheckID)
			end

			 end

	      if  @IsChange = 1 -- new check
			 begin
			 if @CheckStatus = 1
			 begin
						     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status, CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) - @AmountCheck),(Select SettingID from Settings where SettingID = 50),0,@VNewCheckID)
			end
			else if @CheckStatus is null -- new check
			 begin 
			 		     -- CustomerAccountStatement
			     INSERT INTO SupplierAccountStatement(ID ,SupplierID ,OrderID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status, CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM SupplierAccountStatement), 1))
                 ,@SupplierID ,@OrderID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From SupplierAccountStatement
                 Where SupplierID = @SupplierID ORDER BY ID DESC) ),(Select SettingID from Settings where SettingID = 41),1,@VNewCheckID)
			 end

            end
			 
	 end

END


    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
    END CATCH;

    End
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdatePerson]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdatePerson]
    @PersonID INT,
    @Name NVARCHAR(200),
    @PhoneNumber NVARCHAR(20),
    @Address NVARCHAR(200)
 WITH ENCRYPTION AS
BEGIN
    UPDATE [dbo].[Persons]
    SET [PersonID] = @PersonID,
        [Name] = @Name,
        [PhoneNumber] = @PhoneNumber,
        [Address] = @Address
    WHERE [PersonID] = @PersonID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdatePosition]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_UpdatePosition]
    @PositionID SMAllint,
	@Name nvarchar(100),
	@SectionsID Tinyint,
	@Salary money,
	@NumberOfWorkingDays tinyint,
    @NumberOfVacationsDays tinyint,
	@NumberOfWorkingHours tinyint
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].Positions
    SET [PositionID] = @PositionID,
	 [Name] = @Name,
	 [SectionsID] = @SectionsID,
	 [Salary] = @Salary,
	 [NumberOfWorkingDays] = @NumberOfWorkingDays,
	 [NumberOfVacationsDays] = @NumberOfVacationsDays,
	 [NumberOfWorkingHours] = @NumberOfWorkingHours
    WHERE [PositionID] = @PositionID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdatePriceOfProductOfUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdatePriceOfProductOfUnit]
    @ProductID int,
    @UnitID int,
    @Price money,
    @UserID smallint,
    @LowestPrice money,
    @MeasuringUnit nvarchar(70)
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @OldPrice money;
        DECLARE @PriceOfProductID int;
        DECLARE @OldLowestPrice money;

        SET @PriceOfProductID = [dbo].[GetPriceOfProductID](@ProductID, @MeasuringUnit);

        SELECT TOP 1 @OldPrice = Price, @OldLowestPrice = LowestPrice
        FROM PriceOfProducts
        WHERE PriceID = @PriceOfProductID;

        -- Handle NULL @OldPrice or @OldLowestPrice
        IF @OldPrice IS NULL SET @OldPrice = 0;
        IF @OldLowestPrice IS NULL SET @OldLowestPrice = 0;

        IF @OldPrice != @Price
        BEGIN
            UPDATE [dbo].[PriceOfProducts]
            SET [IsActive] = 0,
                [EndDate] = GETDATE()
            WHERE [PriceID] = @PriceOfProductID;

            EXEC SP_AddNewPriceOfProducts 
                @ProductID = @ProductID,
                @UnitID = @UnitID,
                @Price = @Price, 
                @UserID = @UserID, 
                @LowestPrice = @LowestPrice;
        END
        ELSE
        BEGIN
            UPDATE [dbo].[PriceOfProducts]
            SET [LowestPrice] = @LowestPrice
            WHERE [PriceID] = @PriceOfProductID;
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateProductByID]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateProductByID]
    @ProductID int,
    @Name NVARCHAR(150),
    @ItemName NVARCHAR(20),
    @WareHouse NVARCHAR(150),
    @Barcode nvarchar(25),
    @PurchasingPrice Money,
    @MeasuringUnit1 nvarchar(70),
    @MeasuringUnit2 nvarchar(70),
    @MeasuringUnit3 nvarchar(70),
    @MeasuringUnit4 nvarchar(70),
    @DefaultUnit nvarchar(70),
    @Size2 int,
    @Size3 int,
    @Size4 int,
    @MeasuringUnitPrice1 Money,
    @MeasuringUnitPrice2 Money,
    @MeasuringUnitPrice3 Money,
    @MeasuringUnitPrice4 Money,
    @MinimumSale1 Money,
    @MinimumSale2 Money,
    @MinimumSale3 Money,
    @MinimumSale4 Money,
    @MinimumAmount smallint,
    @Note nvarchar(200),
    @UserID smallint,
	@ExipryDate smallint,
	@ShelfLifeUnit tinyint
 WITH ENCRYPTION AS
 
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY

                   ----------Products-----------
				     --DECLARE @VAmount DECIMAL(11,3);
         --    EXEC dbo.SP_GetAmountOfProductForChangeMeasuringUnit @ProductID = @ProductID , @ToMeasuringUnitName = @DefaultUnit ,@Amount = @VAmount OUTPUT;
			

			DECLARE @LastPurchasingPrice DECIMAL(11,2);

DECLARE @OldProductName NVARCHAR(150);
 
SELECT @OldProductName = Products.Name
FROM Products
WHERE Products.ProductID = @ProductID;
 
EXEC [dbo].[SP_GetLastPurchasePriceForProductByProductName]
    @ProductName = @OldProductName,
    @MeasuringUnitName = @DefaultUnit,
    @WareHouse = @WareHouse,
    @NewPrice = @LastPurchasingPrice OUTPUT;

	if @LastPurchasingPrice is null
	begin
	set @LastPurchasingPrice = 0;

	end

    UPDATE Products
    SET
        Name = @Name,
		ItemID = (Select ItemID From Items Where Name = @ItemName),
		--Amount = @VAmount,
        Barcode = @Barcode,
		PurchasingPrice = @LastPurchasingPrice,
        MinimumAmount = @MinimumAmount,
        Note = @Note,
		WareHouseID = (Select WareHouseID From WareHouse Where Name = @WareHouse),
		ExipryDate = @ExipryDate,
		ShelfLifeUnit = @ShelfLifeUnit
    WHERE ProductID = @ProductID;

	              ----------Units-----------
	-- Unit 1

EXEC SP_UpdateUnitAndPrice 
  @ProductID = @ProductID,
	@MeasuringUnit = @MeasuringUnit1,
	@Item = @ItemName,
	@Price = @MeasuringUnitPrice1,
	@UserID = @UserID,
	@LowestPrice  = @MinimumSale1,
	@Size = 1,                           
	@RankSize = 1,
	@DefaultUnit =  @DefaultUnit


	-- Unit 2 
 
EXEC SP_UpdateUnitAndPrice 
  @ProductID = @ProductID,
	@MeasuringUnit = @MeasuringUnit2,
	@Item = @ItemName,
	@Price = @MeasuringUnitPrice2,
	@UserID = @UserID,
	@LowestPrice  = @MinimumSale2,
	@Size = @Size2,
	@RankSize = 2,
	@DefaultUnit =  @DefaultUnit

	-- Unit 3
	
EXEC SP_UpdateUnitAndPrice 
  @ProductID = @ProductID,
	@MeasuringUnit = @MeasuringUnit3,
	@Item = @ItemName,
	@Price = @MeasuringUnitPrice3,
	@UserID = @UserID,
	@LowestPrice  = @MinimumSale3,
	@Size = @Size3,
	@RankSize = 3,
	@DefaultUnit =  @DefaultUnit

		-- Unit 4
		
EXEC SP_UpdateUnitAndPrice 
  @ProductID = @ProductID,
	@MeasuringUnit = @MeasuringUnit4,
	@Item = @ItemName,
	@Price = @MeasuringUnitPrice4,
	@UserID = @UserID,
	@LowestPrice  = @MinimumSale4,
	@Size = @Size4,
	@RankSize = 4,
	@DefaultUnit =  @DefaultUnit


        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
		 INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateRankSizeForUnit]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_UpdateRankSizeForUnit]
	@ProductID int
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

		 declare @TotalUnits tinyint;
 Set  @TotalUnits =	(SELECT Count(Units.UnitID)
FROM            Products INNER JOIN
                         PriceOfProducts ON Products.ProductID = PriceOfProducts.ProductID INNER JOIN
                         Units ON PriceOfProducts.UnitID = Units.UnitID
						 Where Products.ProductID = @ProductID )

						 if @TotalUnits >= 2
			begin
			 declare @UnitID int;
SET @UnitID = dbo.GetUnitIDByRankSizeAndProductID(@ProductID,2);    --- Unit 2

     if @UnitID is not null
             begin 
	                UPDATE [Units]
                    SET [RankSize] = 2
                    where UnitID = @UnitID
     end

SET @UnitID = dbo.GetUnitIDByRankSizeAndProductID(@ProductID,3);    --- Unit 3

     if @UnitID is not null
             begin 
	                UPDATE [Units]
                    SET [RankSize] = 3
                    where UnitID = @UnitID
     end


SET @UnitID = dbo.GetUnitIDByRankSizeAndProductID(@ProductID,4);    --- Unit 4

     if @UnitID is not null
             begin 
	                UPDATE [Units]
                    SET [RankSize] = 4
                    where UnitID = @UnitID
     END
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSale]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
     CREATE PROCEDURE [dbo].[SP_UpdateSale]
	 @SaleID int,
     @AllInvoiceString NVARCHAR(MAX),
	 @SourceOfTheGoodsString NVARCHAR(MAX),
     @RowsCount smallint,
	 @RowsCountOfSourceOfTheGoods smallint,
     @ProccesName nvarchar(200), 
     @ClientName nvarchar(200),
     @TotalPrice decimal(11, 2),
	 @Tax decimal(9, 2),

     @Delivery bit,
	 @TransportationExpensesPrice decimal(11,2),
	 @CarID smallint,

     @SaleType tinyint,

     @Note nvarchar(300),
     @WareHouse  nvarchar(150),
     @Discount decimal(9, 2),
	 @UserID smallint,

        	 -- Payments

	 -- Cash
	 @AmountCash decimal(12, 2),
	 @TreasuryID smallint,
	 --
	 -- Postpaid
	 @AmountPostpaid decimal(12, 2),
	 @Notepostpaid nvarchar(150),
	 @NextPaymentDateForPostPaid Datetime,
	 --
	 
	 -- Bank Transfer
	 @FromBankAccountID smallint,	
	 @ToBankAccountID smallint,
	 @AmountBankTransfer decimal(12, 2),
	 @NoteBankTransfer nvarchar(150),
	 --
	 
	 -- Checks
	 @CheckNumber  nvarchar(20),
	 @AmountCheck decimal(12, 2),
	 @FromBankAccountIDForCheck smallint,
	 @NoteCheck nvarchar(150),
	 @CheckCashingDate date


     WITH ENCRYPTION AS
    BEGIN
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
    
	---------------
	 --

	Declare @VTotalPrice decimal(12,2); set	@VTotalPrice = 0;
    
     if @SaleType  != 2
	 begin
	 if @AmountPostpaid is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountPostpaid;      end

	  if @AmountCash is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCash;      end
	
	 if  @AmountBankTransfer is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountBankTransfer;      end

	  if  @AmountCheck is not null 
	 begin Set @VTotalPrice = @VTotalPrice +  @AmountCheck;      end

	 if @VTotalPrice != @TotalPrice
	 begin
	 return -1;
	 end

	 end

	---------------

			 DECLARE @OldClientID INT = null;
	begin
		    (SELECT @OldClientID = Sales.ClientID , @VTotalPrice = Sales.TotalPrice   From Sales Where Sales.SaleID = @SaleID);
    end
	  

			 DECLARE @ClientID INT = null;
	if @ClientName is not null
	begin

		 set @ClientID = ( SELECT  Clients.ClientID 
    FROM            Clients INNER JOIN
                             Persons ON Clients.PersonID = Persons.PersonID Where Persons.Name = @ClientName);
    end

        UPDATE Sales Set   SaleType = @SaleType ,
		[ProcessName] = @ProccesName,
		[ClientID]  = @ClientID,
		[TotalPrice] = @TotalPrice,
		[Delivery] = @Delivery,
		[SaleDate] = GETDATE(),
		[WareHouseID] = (select WareHouse.WareHouseID From WareHouse Where WareHouse.Name = @WareHouse),
		[UserID] = @UserID,
		[Discount] = @Discount,
		[Note] = @Note,
		[Tax] =  @Tax
		Where Sales.SaleID = @SaleID;

		  

		EXEC SP_ReturnTheGoodsToTheirPlace
		@SaleID = @SaleID

		delete SalesInvoice Where SalesInvoice.SaleID = @SaleID;



    EXEC SP_AddNewSalesInvoice
    @InvoiceString = @AllInvoiceString, @SourceOfTheGoodsString = @SourceOfTheGoodsString ,  @SaleID = @SaleID , @RowsCount = @RowsCount, @RowsCountOfSourceOfTheGoods = @RowsCountOfSourceOfTheGoods , @WareHouse  = @WareHouse
      


	  if @VTotalPrice != @TotalPrice
  begin
  if @VTotalPrice > @TotalPrice
  begin
 

			INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@OldClientID ,@SaleID ,getdate() ,@VTotalPrice - @TotalPrice,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @OldClientID ORDER BY ID DESC) - (@VTotalPrice - @TotalPrice)),(Select SettingID from Settings where SettingID = 51),1)

            END
	else
	begin
 

					     -- CustomerAccountStatement
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@OldClientID ,@SaleID ,getdate() ,@TotalPrice - @VTotalPrice ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @OldClientID ORDER BY ID DESC) +( @TotalPrice - @VTotalPrice)),(Select SettingID from Settings where SettingID = 52),0)
    END
	 

  end




	---------------------------------------------
	begin
-- Deleted Old Payments

	--- Cash
	   
			DECLARE @VOldCashingID INT = null;
			DECLARE @VOldTreasuryID tinyint;
			DECLARE @VOldAmountCash decimal(12,2);
			Declare @IsChangeCash bit;

			SET @IsChangeCash = 1;

            SELECT    @VOldCashingID =    Cashing.CashingID,@VOldAmountCash = Cashing.Amount,@VOldTreasuryID = Cashing.TreasuryID, @OldClientID = CashingFromClient.ClientID
FROM            Cashing INNER JOIN
                         CashingFromClient ON Cashing.CashingID = CashingFromClient.CashingID
						 Where CashingFromClient.SaleID = @SaleID;

			IF @VOldCashingID is not null
		begin
		    
			-- if Same
			if @VOldAmountCash = @AmountCash And (@OldClientID = @ClientID or( @ClientID is null and @OldClientID is null) ) AND  @VOldTreasuryID = @TreasuryID
			begin
				SET @IsChangeCash = 0;
			end
	         
			-- if Delete or + -
			if @VOldAmountCash != @AmountCash  or @AmountCash is null or  (@OldClientID = @ClientID or( @ClientID is null and @OldClientID is null) ) 
			or  @VOldTreasuryID != @TreasuryID or @TreasuryID is null 
			begin
				SET @IsChangeCash = 1;
				 delete CashingFromClient Where CashingFromClient.CashingID = @VOldCashingID;
				 delete Cashing Where CashingID = @VOldCashingID;
				 UPDATE [dbo].[Treasurys]
                 SET [Balance] = Treasurys.Balance - @VOldAmountCash ,IsActive = 1
                 WHERE [TreasuryID] = @VOldTreasuryID;
            END
		
		       IF  @AmountCash is null
		       begin
			             		SET @IsChangeCash = 0;
			   END
			    
		end
   ---
   --- PostPaid

            DECLARE @VOldPostpaidID INT;
            DECLARE @VOldAmounPostpaid decimal(12,2);
        	Declare @IsChangePostPaid bit;
			Declare @VOldNoteForPospaid nvarchar(150);
	     	Declare @VOldNextPaymentDate datetime;

			SET @IsChangePostPaid = 1;

            SELECT      @VOldPostpaidID =  PostPaid.PostpaidID,@VOldAmounPostpaid = PostPaid.Amount , @VOldNoteForPospaid = PostpaidFromClient.Note , @VOldNextPaymentDate = PostpaidFromClient.NextPaymentDate , @OldClientID = PostpaidFromClient.ClientID
            FROM            PostPaid INNER JOIN
                         PostpaidFromClient ON PostPaid.PostpaidID = PostpaidFromClient.PostpaidID
						 Where PostpaidFromClient.SaleID = @SaleID

	
			IF @VOldPostpaidID is not null and @SaleType != 2 -- != Book Sale ????? ???????
			begin


			 -- if same 
		   if @VOldAmounPostpaid = @AmountPostpaid AND @OldClientID = @ClientID 
		   begin
		   	SET @IsChangePostPaid = 0;
			  if @VOldNoteForPospaid != @NoteCheck or @VOldNextPaymentDate != @NextPaymentDateForPostPaid
			  begin
			   UPDATE [dbo].PostpaidFromClient
               SET Note = @NoteCheck,
			  NextPaymentDate = @NextPaymentDateForPostPaid
               WHERE PostpaidFromClient.PostpaidID   = @VOldPostpaidID;
			  end
		   end

		   	   -- deleted or + -
		  if @VOldAmounPostpaid != @AmountPostpaid or @AmountPostpaid is null or @OldClientID != @ClientID or @ClientID is null 
	   begin
	   		   	SET @IsChangePostPaid = 1;
	        delete PostpaidFromClient Where PostpaidFromClient.SaleID = @SaleID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


	    	 UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmounPostpaid
            WHERE [ClientID]   = @OldClientID;

		end
		    if @AmountPostpaid is null
			begin 
                SET @IsChangePostPaid = 0;
			end
			end
    ---

		 -- Bank Transfer


		    DECLARE @VOldBankTransferID INT;
			DECLARE @VFromBankAccountID smallint;
			DECLARE @VToBankAccountID smallint;
			DECLARE @VOldAmountBankTransfer decimal(12,2);
			Declare @VOldNoteForBankTransfer nvarchar(150);
			Declare @IsChangeBankTransfer bit;
			SET @IsChangeBankTransfer = 1;


SELECT    @VOldBankTransferID =    BankTransfer.BankTransferID, @VFromBankAccountID = BankTransfer.FromBankAccountID, @VToBankAccountID = BankTransfer.ToBankAccountID, @VOldAmountBankTransfer = BankTransfer.Amount,@OldClientID = BankTransferFromClient.ClientID, @VOldNoteForBankTransfer = BankTransferFromClient.Note
FROM            BankTransfer INNER JOIN
                         BankTransferFromClient ON BankTransfer.BankTransferID = BankTransferFromClient.BankTransferID
						 Where BankTransferFromClient.SaleID = @SaleID;


			IF @VOldBankTransferID is not null
			begin
			-- Same
			if @VOldAmountBankTransfer = @AmountBankTransfer and ( @VFromBankAccountID = @FromBankAccountID or @VFromBankAccountID is null and @FromBankAccountID is null ) and @OldClientID = @ClientID And @VToBankAccountID = @ToBankAccountID
		    	begin

				SET @IsChangeBankTransfer = 0;

				if @VOldNoteForBankTransfer != @NoteBankTransfer
				begin
				  UPDATE [dbo].[BankTransferFromClient]
                SET [Note] = @NoteBankTransfer
                WHERE BankTransferID  = @VOldBankTransferID;
		        End
			End

			-- Deleted or + - 
			if @VOldAmountBankTransfer != @AmountBankTransfer or @AmountBankTransfer is null or 
			( @VFromBankAccountID != @FromBankAccountID or  ( @FromBankAccountID IS NULL and @VFromBankAccountID is not null )  )
			or ( @OldClientID != @ClientID  or ( @OldClientID is null and @ClientID is not null ))
			
			or @VToBankAccountID != @ToBankAccountID
				begin		
						SET @IsChangeBankTransfer = 1;


	        delete BankTransferFromClient Where BankTransferFromClient.SaleID = @SaleID;

		    delete BankTransfer Where BankTransferID = @VOldBankTransferID;

			


	  	   UPDATE [dbo].[BanksAccounts]
           SET [Balance] = Balance - @VOldAmountBankTransfer,
		   IsActive = 1
           WHERE [AccountID]  = @VToBankAccountID;
		   end

		    
				 
			 end

			 -------------------

			  -- Cheaks
			  

	   	    DECLARE @VOldCheckID INT;
		    DECLARE @VOldCheckToClientID INT;
		    DECLARE @VFromBankAccountIDCheck smallint;
			DECLARE @VOldAmountCheaks decimal(12,2);
			Declare @VCheckNumber nvarchar(20);
	        Declare @IsSameCheck bit;
            Declare @OldCheckCashingDate date;
			Declare @VOldNoteCheak nvarchar(150);
			Declare @OldCheckStatus bit = null;

			Declare @IsChangeCheck bit = 1;
			 
			

			 SELECT    @VOldCheckID =   Checks.CheckID,@VFromBankAccountIDCheck = ChecksFromClients.BankAccountID,@OldCheckStatus = Checks.Status , @VCheckNumber = Checks.CheckNumber,@VOldAmountCheaks= Checks.Amount, @OldCheckCashingDate = Checks.CheckCashingDate, @VOldCheckToClientID = ChecksFromClients.CheckFromClientID , @VOldNoteCheak = ChecksFromClients.Note
FROM            Checks INNER JOIN 
                         ChecksFromClients ON Checks.CheckID = ChecksFromClients.CheckID 
						  Where ChecksFromClients.SaleID = @SaleID and  (Checks.CheckStatus IS NULL OR Checks.CheckStatus != 0 )
						  				  order by ChecksFromClients.CheckFromClientID desc
		
		    
		IF @VOldCheckID is not null 
		begin



		-- If Same Check
		  IF @VOldAmountCheaks = @AmountCheck 
    AND @VCheckNumber = @CheckNumber 
    AND ( @VFromBankAccountIDCheck = @FromBankAccountIDForCheck)
    AND @ClientID = @OldClientID
			begin


			set @IsChangeCheck = 0;
			
			if ( @VOldNoteCheak  != @NoteCheck )
			begin
				UPDATE ChecksFromClients
		     	Set Note = @NoteCheck
			    Where ChecksFromClients.CheckFromClientID = @VOldCheckToClientID;
       		end

			end

	        -- Delete Check
    	    if @AmountCheck is null
	 begin
	 			SET	 @IsChangeCheck = 0;
	

	    UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
            WHERE [ClientID]   = @OldClientID;


		 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID;

	END

			  -- if + -
	        if @VOldAmountCheaks != @AmountCheck or @VCheckNumber != @CheckNumber  or @VFromBankAccountIDCheck !=  @FromBankAccountIDForCheck or @OldClientID !=  @ClientID 
			begin
						SET	 @IsChangeCheck = 1;

						
					    	  UPDATE [dbo].[Clients]
                              SET [DeservedAmount] = DeservedAmount - @VOldAmountCheaks
                             WHERE [ClientID]   = @OldClientID;
						
						

							 UPDATE Checks 
			SET Checks.CheckStatus = 0
			Where Checks.CheckID = @VOldCheckID; 
			END
			 

	 END

end
 
  
	-- New Payments
	 

            --  !=  Book sale (????? ???????)  
  if @SaleType  != 2
  BEGIN

   if @AmountPostpaid is not null
         BEGIN
		 
		 if @IsChangePostPaid = 1
		 begin
	 DECLARE @VNewPostpaidID INT;
     DECLARE @VPostpaidToSupplierID INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @AmountPostpaid, 
    @Status = 0,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;


	EXEC SP_AddNewPostpaidFromClient
	@ClientID  = @ClientID ,
	@PostpaidID = @VNewPostpaidID,
	@SaleID = @SaleID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @NextPaymentDateForPostPaid,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;

 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @AmountPostpaid
    WHERE [ClientID] = @ClientID;

	 END

	 
	        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
             ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1), 
            @AmountPostpaid, 
            NULL  , -- SupplierID
            @ClientID, -- ClientID
            NULl, -- EmployeeID
            NULL, -- ExpenseID
            1, 
            1, 
            @NextPaymentDateForPostPaid, 
            1, 
            @UserID, 
            @Note
        );

		 end
          
			   -- CustomerAccountStatement For PostPaid
	 begin
	           
			 if @IsChangePostPaid = 0  -- If Same Amount
			 begin
			 SET @IsChangePostPaid = 0;
			 end
			  if  @VOldAmounPostpaid is not null And @AmountPostpaid  is not null And @VOldAmounPostpaid != @AmountPostpaid -- Change Amount Postpaid 
			 begin

			    if	@AmountPostpaid > @VOldAmounPostpaid 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@AmountPostpaid - @VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 33),0)
                 
				END
				else
				begin
				INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmounPostpaid - @AmountPostpaid,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 34),1)
				end
			 end
			  if @VOldAmounPostpaid is null And @AmountPostpaid is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
               ,@ClientID ,@SaleID ,getdate() ,@AmountPostpaid ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
               Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 35),0)
            end
			  if @VOldAmounPostpaid is not null And @AmountPostpaid is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) ),(Select SettingID from Settings where SettingID = 36),1)
                 
			 end
	 end







   if   @AmountCash is not null
          BEGIN
		   
		  IF @IsChangeCash = 1
		  begin

	 DECLARE @VNewCashingID INT;
     DECLARE @VCashingSaleID INT;

    EXEC SP_AddNewCashing 
    @Amount = @AmountCash, 
    @TreasuryIDAcc = @TreasuryID, 
    @Status = 1,
    @NewCashingID = @VNewCashingID OUTPUT;


	 EXEC SP_AddNewCashingFromClient 
    @SaleID = @SaleID, 
    @CashingID = @VNewCashingID, 
	@ClientID = @ClientID,
	@UserID = @UserID,
	@SupplierID = null,
    @CashingSaleID = @VCashingSaleID OUTPUT;


	 UPDATE [dbo].[Treasurys]
    SET [Balance] = Treasurys.Balance + @AmountCash
    WHERE [TreasuryID] = @TreasuryID;


          END
		    
		  end
		   
		   -- CustomerAccountStatement For Cash
	 begin
	           
			 if @IsChangeCash = 0  -- If Same Amount
			 begin
			 SET @IsChangeCash = 0;
			 end
			  if  @VOldAmountCash is not null And @AmountCash  is not null And @VOldAmountCash != @AmountCash -- Change Amount Cash 
			 begin

			    if	@AmountCash > @VOldAmountCash 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@AmountCash - @VOldAmountCash ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) - (@AmountCash - @VOldAmountCash) ),(Select SettingID from Settings where SettingID = 30),1)
                 
				END
				else
				begin
				INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountCash - @AmountCash,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) + (@VOldAmountCash - @AmountCash) ),(Select SettingID from Settings where SettingID = 31),0)
				end
			

			 end
			  if @VOldAmountCash is null And @AmountCash is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
               ,@ClientID ,@SaleID ,getdate() ,@AmountCash ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
               Where ClientID = @ClientID ORDER BY ID DESC) - @AmountCash),(Select SettingID from Settings where SettingID = 30),1)
            end
			  if @VOldAmountCash is not null And @AmountCash is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@VOldAmountCash ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) + @VOldAmountCash),(Select SettingID from Settings where SettingID = 32),0)
                 
			 end
	 end


   if  @AmountBankTransfer is not null
     BEGIN

	 if @IsChangeBankTransfer = 1
	BEGIN


	  DECLARE @VNewBankTransferID INT;
      DECLARE @VTransferFromClientID INT;


	  EXEC SP_AddNewBankTransfer 
    @Amount = @AmountBankTransfer, 
    @FromAccountID = @FromBankAccountID, 
	@ToAccountID = @ToBankAccountID,
	@Status = 1,
    @NewBankTransferID = @VNewBankTransferID OUTPUT;

	--------

	  EXEC SP_AddNewBankTransferFromClient 
    @ClientID = @ClientID,
    @BankTransferID = @VNewBankTransferID, 
	@SaleID = @SaleID,
	@Note = @NoteBankTransfer,
    @NewTransferID = @VTransferFromClientID OUTPUT;

	
		 UPDATE [dbo].[BanksAccounts]
    SET [Balance] = BanksAccounts.Balance + @AmountBankTransfer
    WHERE [AccountID] = @ToBankAccountID;


     END


	 END



	 		   -- CustomerAccountStatement For BankTransfer
	 begin
	           
			 if @IsChangeBankTransfer = 0  -- If Same Amount
			 begin
			 SET @IsChangeBankTransfer = 0;
			 end
			  if  @VOldAmountBankTransfer is not null And @AmountBankTransfer  is not null And @VOldAmountBankTransfer != @AmountBankTransfer -- Change Amount BankTransfer 
			 begin

			    if	@AmountBankTransfer > @VOldAmountBankTransfer 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@AmountBankTransfer - @VOldAmountBankTransfer ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) - (@AmountBankTransfer - @VOldAmountBankTransfer) ),(Select SettingID from Settings where SettingID = 37),1)
                 
				END
				else
				begin
				INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountBankTransfer - @AmountBankTransfer,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) + (@VOldAmountBankTransfer - @AmountBankTransfer) ),(Select SettingID from Settings where SettingID = 38),0)
				end
			

			 end
			  if @VOldAmountBankTransfer is null And @AmountBankTransfer is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
               ,@ClientID ,@SaleID ,getdate() ,@AmountBankTransfer ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
               Where ClientID = @ClientID ORDER BY ID DESC) - @AmountBankTransfer),(Select SettingID from Settings where SettingID = 37),1)
            end
			  if @VOldAmountBankTransfer is not null And @AmountBankTransfer is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
			    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
 VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
,@ClientID ,@SaleID ,getdate() ,@VOldAmountBankTransfer ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
Where ClientID = @ClientID ORDER BY ID DESC) + @VOldAmountBankTransfer),(Select SettingID from Settings where SettingID = 39),0)
                 
			 end
	 end






     if  @AmountCheck is not null
     BEGIN

	   if @IsChangeCheck = 1
	   begin

	  DECLARE @VNewCheckID INT;
      DECLARE @VNewCheckFromClientID INT;


	EXEC SP_AddNewBankCheck 
	@CheckNumber = @CheckNumber,
    @Amount = @AmountCheck,
	@Status = 1, -- Clients ????
	@CheckStatus = null,
	@UserID = @UserID,
	@CheckCashingDate = @CheckCashingDate,
    @NewCheckID = @VNewCheckID OUTPUT;

	--------------------

    EXEC SP_AddNewBankCheckFromClient 
    @CheckID = @VNewCheckID, 
    @ClientID = @ClientID, 
	@FromAccountID = @FromBankAccountIDForCheck,
	@SaleID = @SaleID,
	@Note = @NoteCheck,
    @NewCheckFromClientID = @VNewCheckFromClientID OUTPUT;

	---------------------


	 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @AmountCheck
    WHERE [ClientID] = @ClientID;



	End

	end

	 
	 -- CustomerAccountStatement For Check
	 begin
	           
			 if @IsChangeCheck = 0  -- If Same Amount
			 begin
			 SET @IsChangeCheck = 0;
			 end
			  if  @VOldAmountCheaks is not null And @AmountCheck  is not null And @VOldAmountCheaks != @AmountCheck -- Change Amount BankTransfer 
			 begin

						     -- CustomerAccountStatement
                 --First Cancled Check
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status, CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 40),1,@VOldCheckID)

				 -- new Check
                  INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) ),(Select SettingID from Settings where SettingID = 41),0,@VNewCheckID)
				  

			 end

			  if @VOldAmountCheaks is null And @AmountCheck is not null -- There was no cash payment, now there is cash payment
			 begin
						     -- CustomerAccountStatement
					    INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
               ,@ClientID ,@SaleID ,getdate() ,@AmountCheck ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
               Where ClientID = @ClientID ORDER BY ID DESC)),(Select SettingID from Settings where SettingID = 41),0,@VNewCheckID)
            end
			  if @VOldAmountCheaks is not null And @AmountCheck is null -- There was a payment and now it will be cancelled cash
			 begin

			 		     -- CustomerAccountStatement
                 --  Cancled Check
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status,CheckID)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmountCheaks ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC)  ),(Select SettingID from Settings where SettingID = 40),1,@VOldCheckID)
                 
			 end
	 end



  END
  else -- =  Book sale (????? ???????) 
  BEGIN
   

    if @NextPaymentDateForPostPaid is null        begin
	set @NextPaymentDateForPostPaid =  GETDATE(); end

	set @AmountPostpaid = @TotalPrice;

  			IF @VOldPostpaidID is not null  -- delete Old Post Paid
			begin


			 -- if same 
		   if @VOldAmounPostpaid = @AmountPostpaid AND @OldClientID = @ClientID 
		   begin
		   	SET @IsChangePostPaid = 0;
			  if @VOldNoteForPospaid != @NoteCheck or @VOldNextPaymentDate != @NextPaymentDateForPostPaid
			  begin
			   UPDATE [dbo].PostpaidFromClient
               SET Note = @NoteCheck,
			  NextPaymentDate = @NextPaymentDateForPostPaid
               WHERE PostpaidFromClient.PostpaidID   = @VOldPostpaidID;
			  end

		   end

		   	   -- deleted or + -
		  if @VOldAmounPostpaid != @AmountPostpaid or @AmountPostpaid is null or @OldClientID != @ClientID or @ClientID is null 
	   begin
	   		   	SET @IsChangePostPaid = 1;
	        delete PostpaidFromClient Where PostpaidFromClient.SaleID = @SaleID;

	        delete Postpaid Where PostpaidID = @VOldPostpaidID;


	    	 UPDATE [dbo].[Clients]
            SET [DeservedAmount] = DeservedAmount - @VOldAmounPostpaid
            WHERE [ClientID]   = @OldClientID;

		end
		    if @AmountPostpaid is null
			begin 
                SET @IsChangePostPaid = 0;
			end
			end
			 


   if @IsChangePostPaid = 1
		 begin
    DECLARE @NewPostpaidIDForBookSale INT;
    DECLARE @VPostpaidClientIDForBookSale INT;

	  EXEC SP_AddNewPostpaid 
    @Amount = @TotalPrice, 
    @Status = 0,
    @NewPostpaidID = @VNewPostpaidID OUTPUT;

	
	EXEC SP_AddNewPostpaidFromClient
	@ClientID  = @ClientID ,
	@PostpaidID = @VNewPostpaidID,
	@SaleID = @SaleID,
	@Note = @Notepostpaid,
	@NextPaymentDate = @NextPaymentDateForPostPaid,
	@NewPostPaidID = @VPostpaidToSupplierID OUTPUT;

 UPDATE [dbo].[Clients]
    SET [DeservedAmount] = Clients.DeservedAmount + @TotalPrice
    WHERE [ClientID] = @ClientID;

	 END

	 
	        INSERT INTO PaymentReminders (
            ReminderID, Amount, SupplierID, ClientID, EmployeeID, ExpenseID,
            ConcernedParty, Status, PaymentDeadline, IsActive, UserID, Note
        )
        VALUES (
             ISNULL((SELECT MAX(ReminderID) + 1 FROM PaymentReminders), 1), 
            @TotalPrice, 
            NULL  , -- SupplierID
            @ClientID, -- ClientID
            NULl, -- EmployeeID
            NULL, -- ExpenseID
            1, 
            1, 
            @NextPaymentDateForPostPaid, 
            1, 
            @UserID, 
            @Note
        );

		
  		   -- CustomerAccountStatement For PostPaid
	 begin 
	           
			 if @IsChangePostPaid = 0  -- If Same Amount
			 begin
			 SET @IsChangePostPaid = 0;
			 end
			  if  @VOldAmounPostpaid is not null And @AmountPostpaid  is not null And @VOldAmounPostpaid != @AmountPostpaid -- Change Amount Postpaid 
			 begin

			    if	@AmountPostpaid > @VOldAmounPostpaid 
				BEGIN
						     -- CustomerAccountStatement
			     INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@AmountPostpaid - @VOldAmounPostpaid ,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) + (@AmountPostpaid - @VOldAmounPostpaid) ),(Select SettingID from Settings where SettingID = 42),0)
                 
				END
				else
				begin
				INSERT INTO CustomerAccountStatement(ID ,ClientID ,SaleID ,TransactionDate ,Amount ,UserID ,Balance,SettingID,Status)
                  VALUES ((SELECT ISNULL((SELECT MAX(ID) + 1 FROM CustomerAccountStatement), 1))
                 ,@ClientID ,@SaleID ,getdate() ,@VOldAmounPostpaid - @AmountPostpaid,@UserID , ((Select Top 1 Balance From CustomerAccountStatement
                 Where ClientID = @ClientID ORDER BY ID DESC) - (@VOldAmounPostpaid - @AmountPostpaid)),(Select SettingID from Settings where SettingID = 43),0)
				end
			 end
			 
 			  
	 end



		 end


		  
  
-- UPDATE [dbo].[Clients]
--    SET [DeservedAmount] = Clients.DeservedAmount + @TotalPrice
--    WHERE [ClientID] = @ClientID;


-- INSERT INTO BookSale(BookSaleID,	SaleID,	Amount,	ReminingAmount,	purchaseDate,UserID)
--VALUES 
--(ISNULL((SELECT MAX(BookSaleID) + 1 FROM BookSale), 1) , @SaleID ,@TotalPrice,@TotalPrice,GETDATE(),@UserID)


  --END











    COMMIT;
    END TRY
    BEGIN CATCH
    
        ROLLBACK;
		    INSERT INTO ErrorLog (ErrorNumber, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorMessage)
        VALUES 
        (
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
        );

    END CATCH;
    End

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSection]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateSection]
    @SectionID tinyint,
    @Name nvarchar(200)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[Sections]
    SET [Name] = @Name
    WHERE [SectionID] = @SectionID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSupplier]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdateSupplier]
    @SupplierID int,
	@PersonID int,
    @Name nvarchar(200),
    @PhoneNumber NVARCHAR(20),
	@Address NVARCHAR(100),
	@SupplierTypeID smallint,
	@Note nvarchar(300)
 WITH ENCRYPTION AS
BEGIN

BEGIN TRANSACTION;

BEGIN TRY

   EXEC SP_UpdatePerson 
    @PersonID = @PersonID,
    @Name = @Name,
    @PhoneNumber = @PhoneNumber,
    @Address = @Address;
  
 UPDATE [dbo].[Suppliers]
    SET 
        [SupplierTypeID] = @SupplierTypeID,
		[Note] = @Note
    WHERE [SupplierID] = @SupplierID;
    COMMIT;
END TRY
BEGIN CATCH
   
    ROLLBACK;
    
END CATCH;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSupplierType]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_UpdateSupplierType]
    @SuppliersTypeID SMAllint,
    @Name nvarchar(100)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[SupplierType]
    SET [Name] = @Name
    WHERE [SuppliersTypeID] = @SuppliersTypeID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateTreasurys]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_UpdateTreasurys]
    @TreasuryID tinyint,
    @Name nvarchar(150)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[Treasurys]
    SET [Name] = @Name
    WHERE [TreasuryID] = @TreasuryID;
  

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateUnitAndPrice]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateUnitAndPrice]
    @ProductID int,
    @MeasuringUnit nvarchar(70),
    @Item nvarchar(100),
    @Price money,
    @UserID smallint,
    @LowestPrice money,
    @Size int,
    @RankSize tinyint,
    @DefaultUnit nvarchar(70)
 WITH ENCRYPTION AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @UnitID Int;
        SET @UnitID = (SELECT TOP 1 PriceOfProducts.UnitID
                       FROM Products
                       INNER JOIN PriceOfProducts ON Products.ProductID = PriceOfProducts.ProductID
                       INNER JOIN Units ON PriceOfProducts.UnitID = Units.UnitID
                       WHERE Products.ProductID = @ProductID AND RankSize = @RankSize);

        --IF @UnitID IS NULL AND @MeasuringUnit IS NULL -- nothing
        --BEGIN
        --    RETURN;
        --END

        IF @UnitID IS NOT NULL AND @MeasuringUnit IS NOT NULL -- update
        BEGIN
            UPDATE [dbo].[Units]
            SET [MeasuringUnitID] = (SELECT MeasuringUnitID FROM MeasuringUnit WHERE MeasuringUnit = @MeasuringUnit),
                [ItemID] = (SELECT ItemID FROM Items WHERE Name = @Item),
                [Size] = @Size
            WHERE [UnitID] = @UnitID;

            IF @MeasuringUnit = @DefaultUnit
            BEGIN
                UPDATE [Units]
                SET [DefaultUnit] = 1
                WHERE UnitID = @UnitID;
            END
            ELSE
            BEGIN
                UPDATE [Units]
                SET [DefaultUnit] = 0
                WHERE UnitID = @UnitID;
            END

            EXEC SP_UpdatePriceOfProductOfUnit @ProductID = @ProductID, @UnitID = @UnitID, @Price = @Price, @UserID = @UserID, @LowestPrice = @LowestPrice, @MeasuringUnit = @MeasuringUnit;
        END
        ELSE IF @UnitID IS NOT NULL AND @MeasuringUnit IS NULL -- delete
        BEGIN
            DECLARE @PriceOfProductID int;
            SET @PriceOfProductID = [dbo].[GetPriceOfProductIDByUnitID](@UnitID);

            DELETE FROM PriceOfProducts WHERE PriceID = @PriceOfProductID;
            DELETE FROM Units WHERE UnitID = @UnitID;
        END
        ELSE IF @UnitID IS NULL AND @MeasuringUnit IS NOT NULL -- add new
        BEGIN
            EXEC SP_AddNewUnits @MeasuringUnit = @MeasuringUnit, @Item = @Item, @Size = @Size, @RankSize = @RankSize, @DefaultUnit = @DefaultUnit,@ProductID = @ProductID, @NewUnitID = @UnitID OUTPUT;
            EXEC SP_AddNewPriceOfProducts @ProductID = @ProductID, @UnitID = @UnitID, @Price = @Price, @UserID = @UserID, @LowestPrice = @LowestPrice;
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        THROW;
    END CATCH;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateUser]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_UpdateUser]
	@UserID Smallint, 
	@EmployeeID smallint,
	@UserName nvarchar(20),
	@Password nvarchar(40),
	@IsActive bit,
	@Permission bigint
 WITH ENCRYPTION AS
BEGIN 					
    UPDATE [dbo].[Users]
    SET [UserID] = @UserID,
        [EmployeeID] = @EmployeeID,
        [UserName] = @UserName,
        [Password] = @Password,
		[IsActive] = @IsActive,
		[Permission] = @Permission
    WHERE [UserID] = @UserID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateVacationRecord]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdateVacationRecord]
    @VacationsRecordID INT,
    @EmployeeID SMALLINT,
    @StartDate Date ,
	 @EndDate Date,
    @ActualReturnDate Date
 WITH ENCRYPTION AS
BEGIN

	UPDATE [dbo].[VacationsRecords]
    SET [EmployeeID] = @EmployeeID,
        [StartDate] = @StartDate,
		  [EndDate] = @EndDate,
		  [ActualReturnDate] = @ActualReturnDate
    WHERE [VacationsRecordID] = @VacationsRecordID;
	

	Update Employees	
		set   [IsYouInVacation] = 0
		where  Employees.EmployeeID = @EmployeeID

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateWareHouse]    Script Date: 10/30/2025 9:54:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create PROCEDURE [dbo].[SP_UpdateWareHouse]
   @WareHouseID smallint,
  @Name nvarchar(150),
	@EmployeeID smallint,
	@PhoneNumber nvarchar(20),
	@Address nvarchar(200)
 WITH ENCRYPTION AS
BEGIN

 UPDATE [dbo].[WareHouse]
    SET [Name] = @Name,
		[EmployeeID] = @EmployeeID,
		[PhoneNumber] = @PhoneNumber,
		[Address] = @Address
    WHERE [WareHouseID] = @WareHouseID;

END
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary Entry date' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'AttendanceAndDepartureDaily', @level2type=N'COLUMN',@level2name=N'EntryDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary discharge date' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'AttendanceAndDepartureDaily', @level2type=N'COLUMN',@level2name=N'ExitDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if true From Client else if To Supplier' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'BankTransfer', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'is null ? if there is a payment at the time of ordering' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'BankTransferToSupplier', @level2type=N'COLUMN',@level2name=N'OrderID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Incoming or revenue?
وارد أم إيراد؟' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Cashing', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'من اموال النقل' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'CashingFromClient', @level2type=N'COLUMN',@level2name=N'SupplierID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N' To Another Treasury' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'CashingToSpecified', @level2type=N'COLUMN',@level2name=N'TreasuryID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'CheckWritenTime' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Checks', @level2type=N'COLUMN',@level2name=N'CheckDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if true = From Client ; false To Supplier' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Checks', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if null = pending ; if true Done ; if false Cancled' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Checks', @level2type=N'COLUMN',@level2name=N'CheckStatus'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if true client pay else client reseve
ex invoice = 0 , pay in invoice 1' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'CustomerAccountStatement', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if null -> Expence for all' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Expenses', @level2type=N'COLUMN',@level2name=N'SectionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Delivery : if null { Order not complete} else if true (وصالي) else if  false {order in my house}' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Delivery'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'in first is null ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'ActualReceiptDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if null (تم الطلب) : if true (done) if false (تم الالغاء)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'ReceivingStatus'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if null { Order not complete}' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'PaymentMethodID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 - client |  2 - Supplier | 3 - Expenses  |   Employee = 4 |  Another = 5' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'PaymentReminders', @level2type=N'COLUMN',@level2name=N'ConcernedParty'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if true  receiving else pay' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'PaymentReminders', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Date added to the system' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Persons', @level2type=N'COLUMN',@level2name=N'DateAdded'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'If To Supplier True Else If From Client False' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'PostPaid', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lowest price for sale' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'PriceOfProducts', @level2type=N'COLUMN',@level2name=N'LowestPrice'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'The minimum quantity, so that if it is less than this, it will be placed in the list of deficiencies' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Products', @level2type=N'COLUMN',@level2name=N'MinimumAmount'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1-day :  2-mounth :   3- year' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Products', @level2type=N'COLUMN',@level2name=N'ShelfLifeUnit'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'ستكون الان فيها الكمية المشتراه بالوحدة الاصلية وستظهر في الفاتورة' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'PurchaseInvoice', @level2type=N'COLUMN',@level2name=N'Amount'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if null -> Personal transfer' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ReceivingBankTransfers', @level2type=N'COLUMN',@level2name=N'ClientID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'من اموال النقل' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ReceivingBankTransfers', @level2type=N'COLUMN',@level2name=N'SupplierID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 - To Client  : 2 - Book sale (البيع الدفتري) e  3 - Sell ​​now ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Sales', @level2type=N'COLUMN',@level2name=N'SaleType'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Date of cancellation or last modification' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SalesInvoice', @level2type=N'COLUMN',@level2name=N'DateOflastModification'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'if true Supplier won''t take money  else Take Money' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SupplierAccountStatement', @level2type=N'COLUMN',@level2name=N'Status'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'It is used to arrange the size from largest to smallest' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Units', @level2type=N'COLUMN',@level2name=N'RankSize'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Clients"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 234
               Right = 239
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "ClientTypes"
            Begin Extent = 
               Top = 12
               Left = 642
               Bottom = 108
               Right = 812
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Persons"
            Begin Extent = 
               Top = 85
               Left = 960
               Bottom = 215
               Right = 1130
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "ClientClassification"
            Begin Extent = 
               Top = 157
               Left = 567
               Bottom = 253
               Right = 773
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'GetAllClient'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'GetAllClient'
GO
USE [master]
GO
ALTER DATABASE [BDMM] SET  READ_WRITE 
GO
