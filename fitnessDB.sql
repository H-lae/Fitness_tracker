Create Table Users
(
	UserID int not null IDENTITY(1,1) Primary key,
	First_Name varchar(50),
	Last_Name varchar(50),
	User_Name varchar(50),
	Password varchar(50),
	Email varchar(50),
	Date_of_Birth varchar(30),
	Gender varchar(20),
	Phone varchar(20),
	Address varchar(50),
	Weight int,
	Height int
)

Create Table Goals
(
	Goal_ID int not null IDENTITY(1,1) Primary key,
	UserID int,
	Start_Date date,
	End_Date date,
	Total_Calories int,
	Status varchar(30),
	Foreign key(UserID)References Users(UserID)
)
Select * from Goals

Create Table Activity
(
	ActivityID int not null IDENTITY(1,1) Primary key,
	ActivityName varchar(30),
	Metric1 varchar(30),
	Metric2 varchar(30),
	Metric3 varchar(30),
	Description text
)

Insert into Activity
values (1,'Walking','Steps','Distance','Time Taken'),
	   (2,'Swimming','number of laps','Average heart rate','Time Taken');

Create Table Apply_Activity
(
	ApplyActivity_ID varchar(20) not null Primary key,
	Apply_Date date,
	Total_Activity int,
	Total_Calories int,
	UserID int,
	Apply_Status varchar(30),
	Foreign key(UserID) references Users(UserID)
)

Create Table Apply_Activity_Detail
(
	ApplyActivity_ID varchar(20),
	ActivityID int,
	A_Metric1 int,
	A_Metric2 int,
	A_Metric3 int,
	Unit_Calories int,
	Foreign key(ApplyActivity_ID) references Apply_Activity(ApplyActivity_ID),
	Foreign key(ActivityID) references Activity(ActivityID)
)

Drop table Apply_Activity_Detail;
Drop Table Apply_Activity

Select * from Users where UserID=1



Select * from Activity
Select * from Apply_Activity
Select * from Apply_Activity_Detail
Select * from Goals

CREATE VIEW View_UserActivityHistory AS
SELECT 
    u.UserID,
    u.First_Name,
	u.Last_Name,
    aa.ApplyActivity_ID,
    aa.Apply_Date,
    aa.Apply_Status,
    a.ActivityName,
    aad.A_Metric1,
    a.Metric1,
    aad.A_Metric2,
    a.Metric2,
    aad.A_Metric3,
    a.Metric3,
    aad.Unit_Calories,
    aa.Total_Calories
FROM 
    Apply_Activity_Detail aad
    INNER JOIN Activity a ON aad.ActivityID = a.ActivityID
    INNER JOIN Apply_Activity aa ON aad.ApplyActivity_ID = aa.ApplyActivity_ID
    INNER JOIN Users u ON aa.UserID = u.UserID;

	select * from Users

ALTER TABLE Users ADD Role VARCHAR(20);

UPDATE Users SET Role = 'Admin' WHERE User_Name = 'admin';
UPDATE Users SET Role = 'User' WHERE User_Name <> 'admin';

INSERT INTO Users (First_Name, Last_Name, User_Name, Password, Email, Date_of_Birth, Gender, Phone, Address, Weight, Height)VALUES ('Admin', 'User', 'admin', 'secure_hashed_password', 'admin@example.com', '1990-01-01', 'Male', '123-456-7890', 'Admin Address', 70, 175);