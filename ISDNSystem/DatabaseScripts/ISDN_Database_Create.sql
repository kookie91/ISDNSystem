create database ISDNSystemDB;

USE ISDNSystemDB;
GO


INSERT INTO Users (Name, Email, PasswordHash, Role)
VALUES 
('Admin User', 'admin@example.com', 'admin123', 'Admin'),
('Customer User', 'customer@example.com', 'cust123', 'Customer'),
('RDC Staff User', 'rdcstaff@example.com', 'rdc123', 'RDC Staff');
Go
-- =============================================
-- TABLE 1: RDCs (Regional Distribution Centres)
-- =============================================
CREATE TABLE RDCs (
    RDCID INT PRIMARY KEY IDENTITY(1,1),
    RDCName NVARCHAR(50) NOT NULL UNIQUE,  -- North, South, East, West, Central
    Location NVARCHAR(100),
    ContactNumber NVARCHAR(20),
    ManagerName NVARCHAR(100)
);
GO

-- Insert the 5 RDCs
INSERT INTO RDCs (RDCName, Location) VALUES 
    ('North', 'Northern Province'),
    ('South', 'Southern Province'),
    ('East', 'Eastern Province'),
    ('West', 'Western Province'),
    ('Central', 'Central Province (Head Office)');
GO

-- =============================================
-- TABLE 2: Users (SINGLE TABLE for all users)

-- =============================================
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    
    -- Role determines permissions (from case study)
    Role NVARCHAR(20) NOT NULL CHECK (Role IN (
        'Customer',           -- Retail customers
        'RDC Staff',          -- Warehouse staff
        'Logistics Staff',    -- Delivery drivers
        'Head Office',        -- Managers
        'Admin'               -- System administrators
    )),
    
    -- Common fields for all users
    Status NVARCHAR(20) DEFAULT 'Active',
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    -- Customer specific fields (from your ERD)
    Address NVARCHAR(255),
    ContactNumber NVARCHAR(20),
    BusinessName NVARCHAR(100),  -- For retail customers
    
    -- Staff specific fields (from your ERD)
    AssignedRDCID INT,  -- Which RDC they work at
    AssignedRegion NVARCHAR(100),  -- For sales reps
    
    -- Logistics staff fields
    VehicleNumber NVARCHAR(20),
    LicenseNumber NVARCHAR(50),
    
    FOREIGN KEY (AssignedRDCID) REFERENCES RDCs(RDCID)
);
GO

-- =============================================
-- TABLE 3: Products
-- =============================================
CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10, 2) NOT NULL,
    Category NVARCHAR(50) CHECK (Category IN (
        'Packaged Foods',
        'Beverages', 
        'Home Cleaning',
        'Personal Care'
    )),
    ImageURL NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- =============================================
-- TABLE 4: Inventory (Stock per RDC)

-- =============================================
CREATE TABLE Inventory (
    InventoryID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT NOT NULL,
    RDCID INT NOT NULL,  -- Which RDC has this stock
    StockQuantity INT NOT NULL DEFAULT 0,
    MinStockLevel INT DEFAULT 10,
    MaxStockLevel INT DEFAULT 1000,
    LastUpdated DATETIME DEFAULT GETDATE(),
    
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    FOREIGN KEY (RDCID) REFERENCES RDCs(RDCID),
    UNIQUE (ProductID, RDCID)  -- One record per product per RDC
);
GO

-- =============================================
-- TABLE 5: StockTransfers (NEW - for inter-branch transfers)

-- =============================================
CREATE TABLE StockTransfers (
    TransferID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT NOT NULL,
    SourceRDCID INT NOT NULL,
    DestinationRDCID INT NOT NULL,
    Quantity INT NOT NULL,
    TransferDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Completed', 'Cancelled')),
    ApprovedBy INT,  -- UserID of approver
    Notes NVARCHAR(255),
    
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    FOREIGN KEY (SourceRDCID) REFERENCES RDCs(RDCID),
    FOREIGN KEY (DestinationRDCID) REFERENCES RDCs(RDCID),
    FOREIGN KEY (ApprovedBy) REFERENCES Users(UserID),
    CHECK (SourceRDCID != DestinationRDCID)  -- Can't transfer to same RDC
);
GO

-- =============================================
-- TABLE 6: Orders
-- =============================================
CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    
    -- From case study: delivery within 24-48 hours
    EstimatedDeliveryDate DATETIME,
    ActualDeliveryDate DATETIME,
    
    OrderStatus NVARCHAR(20) DEFAULT 'Pending' 
        CHECK (OrderStatus IN (
            'Pending',           -- Order placed, awaiting processing
            'Confirmed',         -- Order confirmed
            'Processing',        -- Being picked/packed
            'Out for Delivery',  -- On vehicle
            'Delivered',         -- Successfully delivered
            'Cancelled'          -- Order cancelled
        )),
    
    TotalAmount DECIMAL(10, 2) NOT NULL,
    ShippingAddress NVARCHAR(255) NOT NULL,
    
    -- Which RDC is fulfilling this order
    AssignedRDCID INT,
    
    -- Payment tracking
    PaymentMethod NVARCHAR(20) DEFAULT 'Cash' CHECK (PaymentMethod IN ('Cash', 'Card', 'Online', 'Cheque')),
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending' CHECK (PaymentStatus IN ('Pending', 'Paid', 'Failed')),
    
    FOREIGN KEY (CustomerID) REFERENCES Users(UserID),
    FOREIGN KEY (AssignedRDCID) REFERENCES RDCs(RDCID)
);
GO

-- =============================================
-- TABLE 7: OrderItems
-- =============================================
CREATE TABLE OrderItems (
    OrderItemID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10, 2) NOT NULL,  -- Price at time of order
    SubTotal AS (Quantity * UnitPrice) PERSISTED,
    
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID) ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

-- =============================================
-- TABLE 8: Payments
-- =============================================
CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL UNIQUE,
    PaymentDate DATETIME DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(20) NOT NULL,
    Amount DECIMAL(10, 2) NOT NULL,
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending' 
        CHECK (PaymentStatus IN ('Pending', 'Completed', 'Failed', 'Refunded')),
    TransactionReference NVARCHAR(100),
    ProcessedBy INT,  -- UserID who processed payment
    
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProcessedBy) REFERENCES Users(UserID)
);
GO

-- =============================================
-- TABLE 9: Deliveries
-- =============================================
CREATE TABLE Deliveries (
    DeliveryID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL UNIQUE,
    
    -- From your ERD
    DeliveryDate DATETIME,
    DeliveryStatus NVARCHAR(20) DEFAULT 'Scheduled'
        CHECK (DeliveryStatus IN (
            'Scheduled',        -- Planned
            'Picked Up',         -- Left RDC
            'In Transit',        -- On the way
            'Out for Delivery',  -- Near destination
            'Delivered',         -- Completed
            'Failed'             -- Delivery issue
        )),
    DeliveryAddress NVARCHAR(255) NOT NULL,
    
    -- GPS tracking
    CurrentLatitude DECIMAL(9,6),
    CurrentLongitude DECIMAL(9,6),
    LastLocationUpdate DATETIME,
    
   
    AssignedDriverID INT,  -- UserID of logistics staff
    VehicleNumber NVARCHAR(20),
    
    -- Timing
    EstimatedDeliveryTime DATETIME,
    ActualDeliveryTime DATETIME,
    CustomerNotes NVARCHAR(255),
    
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (AssignedDriverID) REFERENCES Users(UserID)
);
GO

-- =============================================
-- TABLE 10: ActivityLog (For auditing)
-- =============================================
CREATE TABLE ActivityLog (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT,
    Action NVARCHAR(100),  -- e.g., 'LOGIN', 'PLACE_ORDER', 'UPDATE_INVENTORY'
    Details NVARCHAR(500),
    Timestamp DATETIME DEFAULT GETDATE(),
    IPAddress NVARCHAR(50),
    
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

-- =============================================
-- CREATE INDEXES (For performance)
-- =============================================
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Role ON Users(Role);
CREATE INDEX IX_Orders_CustomerID ON Orders(CustomerID);
CREATE INDEX IX_Orders_Status ON Orders(OrderStatus);
CREATE INDEX IX_Orders_AssignedRDC ON Orders(AssignedRDCID);
CREATE INDEX IX_Inventory_Product_RDC ON Inventory(ProductID, RDCID);
CREATE INDEX IX_OrderItems_OrderID ON OrderItems(OrderID);
CREATE INDEX IX_Deliveries_Status ON Deliveries(DeliveryStatus);
CREATE INDEX IX_StockTransfers_Status ON StockTransfers(Status);

