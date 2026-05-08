Create Database SchoolBusTrackingSys;
go
use SchoolBusTrackingSys;
go

Create table Routee (
Route_id int IDENTITY(1,1) primary key,
StartLocation varchar(50) ,
Route_name Varchar (20) not null
);

Create table Driver (
Driver_id int IDENTITY(1,1) primary key,
Driver_ssn nchar(30) unique not null ,
Driver_fname nchar(30) not null,
Driver_Liscence nchar(10) not null ,
D_Lname nchar(30) not null,

);
Create table Bus_operations (
Bus_id int IDENTITY(1,1) primary key  ,
Capcity int ,
Bus_number int not null,
Driver_id int ,
Route_id int,
Foreign key (Route_id) REFERENCES Routee(Route_id) on delete set null ,
Foreign key (Driver_id) REFERENCES Driver(Driver_id) on delete set null
);

Create table Moderators (
Id int IDENTITY(1,1) primary key,
fname nchar(30) not null,
Lname nchar(30) not null,

);

Create table Moderator_phone (
id int,
Phone nchar(20)
 primary key(id,Phone),
 Foreign key (id) REFERENCES Moderators(Id) on delete cascade 
);

Create table Students (
Id int IDENTITY(1,1) Primary Key,
F_name nchar(30),
L_name nchar(30),
Date_Of_birth DATE,
Building nchar(30) not null ,
street nchar(50) not null,
city nchar(50) not null,
Bus_id int ,
Mod_id int ,
Route_id int,
Foreign key (Bus_id) REFERENCES Bus_operations(Bus_id) on delete set null ,
Foreign key (Mod_id) REFERENCES Moderators(Id) on delete set null,
Foreign key (Route_id) REFERENCES Routee(Route_id) on delete set null

);

Create table Students_phone (
S_id int,
Phone nchar(20)
 primary key(S_id,Phone),
 Foreign key (S_id) REFERENCES Students(Id) on delete cascade
);




Create table Driver_phone (
id int,
Phone varchar(20)
 primary key(id,Phone),
 Foreign key (id) REFERENCES Driver(Driver_id) on delete cascade 
);


 Create table Manage (
Mod_id int primary key,
Bus_id int,
 
 Foreign key (Mod_id) REFERENCES Moderators(Id) on delete cascade ,
 Foreign key (Bus_id) REFERENCES Bus_operations(Bus_id) on delete set null ,
);

INSERT INTO Routee (StartLocation, Route_name) VALUES
('Nasrcity', 'Nasr city'),
('elhelmia', 'masr elgdida'),
('eltgamoe', 'second'),
('school', 'Third');

INSERT INTO Driver (Driver_ssn, Driver_fname, Driver_Liscence, D_Lname) VALUES
('123-45-6789', 'Ahmed', 'a1', 'Nabil'),
('234-56-7890', 'Mohamed', 'b2', 'Mohsen'),
('345-67-8901', 'Mahmoud', 'b1', 'Mohamed'),
('456-78-9012', 'Samir', 'a1', 'william');

INSERT INTO Bus_operations (Capcity, Bus_number, Driver_id, Route_id) VALUES
(45, 1001, 3, 1),
(50, 1002, 2, 2),
(40, 1003, 4, 3),
(55, 1004, 1, 4);

INSERT INTO Moderators (fname, Lname) VALUES
('sara', 'Mohamed'),
('Eslam', 'Essam'),
('Hana', 'Diab'),
('Nour', 'Ahmed');

INSERT INTO Moderator_phone (id, Phone) VALUES
(1, '01012345678'),
(2, '01123456789'),
(3, '01234567890'),
(4, '01045678901');

INSERT INTO Students (F_name, L_name, Date_Of_birth, Building, street, city, Bus_id, Mod_id, Route_id) VALUES
('Omar', 'Hassan', '2010-05-15', 'Building A', '10 Ahmed Street', 'Nasr City', 1, 1, 1),
('Laila', 'Mahmoud', '2011-08-22', 'Building B', '20 Mohamed Street', 'Masr Elgdida', 2, 2, 2),
('Youssef', 'Ibrahim', '2009-11-10', 'Building C', '30 Tahrir Street', 'Second Settlement', 3, 3, 3),
('Mariam', 'Ali', '2010-07-05', 'Building D', '40 Giza Street', 'Third Settlement', 4, 4, 4);

INSERT INTO Students_phone (S_id, Phone) VALUES
(1, '01098765432'),
(2, '01187654321'),
(3, '01276543210'),
(4, '01065432109');

INSERT INTO Driver_phone (id, Phone) VALUES
(1, '01011112222'),
(2, '01133334444'),
(3, '01255556666'),
(4, '01077778888');

INSERT INTO Manage (Mod_id, Bus_id) VALUES
(1, 1),
(2, 2),
(3, 3),
(4, 4);