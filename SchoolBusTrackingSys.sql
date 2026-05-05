Create Database SchoolBusTrackingSys;
use SchoolBusTrackingSys;

Create table Routee (
Route_id int primary key,
StartLocation varchar(50) ,
Route_name Varchar (20)
);

Create table Driver (
Driver_id int primary key,
Driver_ssn nchar(30)  ,
Driver_fname nchar(30) not null,
Driver_Liscence nchar(10) not null ,
D_Lname nchar(30) not null,

);
Create table Bus_operations (
Bus_id int primary key  ,
Capcity int ,
Bus_number int not null,
Driver_id int ,
Route_id int,
Foreign key (Route_id) REFERENCES Routee(Route_id) ,
Foreign key (Driver_id) REFERENCES Driver(Driver_id)
);

Create table Moderators (
Id int primary key,
fname nchar(30) not null,
Lname nchar(30) not null,

);

Create table Moderator_phone (
id int,
Phone nchar(20)
 primary key(id,Phone),
 Foreign key (id) REFERENCES Moderators(Id) 
);

Create table Students (
Id int Primary Key,
F_name nchar(30),
L_name nchar(30),
Building nchar(30) not null ,
street nchar(50) not null,
city nchar(50) not null,
Bus_id int ,
Mod_id int ,
Route_id int,
Foreign key (Bus_id) REFERENCES Bus_operations(Bus_id) ,
Foreign key (Mod_id) REFERENCES Moderators(Id) ,
Foreign key (Route_id) REFERENCES Routee(Route_id) 

);

Create table Students_phone (
S_id int,
Phone nchar(20)
 primary key(S_id,Phone),
 Foreign key (S_id) REFERENCES Students(Id) 
);




Create table Driver_phone (
id int,
Phone varchar(20)
 primary key(id,Phone),
 Foreign key (id) REFERENCES Driver(Driver_id) 
);


 Create table Manage (
Mod_id int primary key,
Bus_id int,
 
 Foreign key (Mod_id) REFERENCES Moderators(Id) ,
 Foreign key (Bus_id) REFERENCES Bus_operations(Bus_id) ,
);

INSERT INTO Routee VALUES
(1, 'Nasrcity', 'Nasr city'),
(2, 'elhelmia', 'masr elgdida'),
(3, 'eltgamoe', 'second'),
(4, 'school', 'Third');


INSERT INTO Driver VALUES
(5, '123-45-6789', 'Ahmed', 'a1', 'Nabil'),
(6, '234-56-7890', 'Mohamed', 'b2', 'Mohsen'),
(7, '345-67-8901', 'Mahmoud', 'b1', 'Mohamed'),
(8, '456-78-9012', 'Samir', 'a1', 'william');


INSERT INTO Bus_operations  VALUES
(12, 45, 1001, 7,1),
(11, 50, 1002, 6,2),
(10, 40, 1003, 8, 3),
(9, 55, 1004, 5, 4);

INSERT INTO Moderators  VALUES
(13, 'sara', 'Mohamed'),
(14, 'Eslam', 'Essam'),
(15, 'Hana', 'Diab'),
(16, 'Nour', 'Ahmed');

INSERT INTO Moderator_phone  VALUES
(13, '01012345678'),
(14, '01123456789'),
(15, '01234567890'),
(16, '01045678901');

INSERT INTO Students  VALUES
(17, 'Omar', 'Hassan', 'Building A', '10 Ahmed Street', 'Nasr City', 12, 13, 1),
(18, 'Laila', 'Mahmoud', 'Building B', '20 Mohamed Street', 'Masr Elgdida', 11, 14, 2),
(19, 'Youssef', 'Ibrahim', 'Building C', '30 Tahrir Street', 'Second Settlement', 10, 15, 3),
(20, 'Mariam', 'Ali', 'Building D', '40 Giza Street', 'Third Settlement', 9, 16, 4);


INSERT INTO Students_phone  VALUES
(17, '01098765432'),
(18, '01187654321'),
(19, '01276543210'),
(20, '01065432109');

INSERT INTO Driver_phone VALUES
(5, '01011112222'),
(6, '01133334444'),
(7, '01255556666'),
(8, '01077778888');

INSERT INTO Manage VALUES
(13, 12),
(14, 11),
(15, 10),
(16, 9);