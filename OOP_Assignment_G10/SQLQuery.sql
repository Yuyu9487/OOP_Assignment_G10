Create table Users
(UserID int Primary Key Identity (1, 1),
[Name] nvarchar(50),
Email nvarchar(50),
[Password] nvarchar(50),
Contact nvarchar(50),
[Role] nvarchar(50));

Create table Companies
(CompanyID int Primary Key Identity (1, 1),
[Name] nvarchar(50),
[Location] nvarchar(50));

Create table Jobs
(JobID int Primary Key Identity (1, 1),
[Name] nvarchar(50),
CompanyID int Foreign Key References Companies(CompanyID),
Qualification nvarchar(200),
StartSalary int,
EndSalary int,	
JobTask nvarchar(1000),
[Status] nvarchar(50));

Create table Supervisors
(SupervisorID int Primary Key Identity (1, 1),
UserID int Foreign Key References Users(UserID));

Create table Students
(StudentID int Primary Key Identity (1, 1),
UserID int Foreign Key References Users(UserID),
JobID int Foreign Key References Jobs(JobID),
SupervisorID int Foreign Key References Supervisors(SupervisorID));

Create table Applications
(ApplicationID int Primary Key Identity (1, 1),
StudentID int Foreign Key References Students(StudentID),
JobID int Foreign Key References Jobs(JobID),
[Status] nvarchar(50),
Details nvarchar(1000),
StartDate Date,
Duration int,
Salary int,
UserResponse nvarchar(50));

Create table Logbooks
(LogID int Primary Key Identity (1, 1),
StudentID int Foreign Key References Students(StudentID),
[Week] int,
[Day] nvarchar(50),
Activity nvarchar(1000));

Create table Evaluations
(EvaluationID int Primary Key Identity (1, 1),
Marks float,
Feedback nvarchar(1000),
SupervisorID int Foreign Key References Supervisors(SupervisorID),
StudentID int Foreign Key References Students(StudentID));

insert into Users values
('Yuyu','Yuyu@gmail.com','abc123', null, 'Student'),
('Kwx','Kwx@gmail.com', 'abc123', null, 'Student'),
('Guan','Guan@gmail.com', 'abc123', null, 'Student'),
('Jim','Jim@gmail.com', 'abc123', null, 'Student'),
('Sam','Sam@gmail.com', 'abc123', null, 'Student'),
('Ramli','Ramli@gmail.com', 'abc123', null, 'Supervisor'),
('Adam Eve','AdamEve@gmail.com', 'abc123', null, 'Supervisor');

insert into Supervisors values
(6),
(7);

insert into Companies values
('YapCompany', 'Rawang'),
('KawCompany', 'Johor'),
('YeapCompany', 'Penang'),
('LeeCompany', 'KL');

insert into Jobs values
('Software Engineer', 1, 'Bachelor of Computer Science', 3000, 5000, 'Responsible for backend development','Open'),
('Programmer', 1, 'Bachelor of Computer Science', 2000, 5000, 'Responsible for backend development','Open'),
('Software Engineer', 1, 'Bachelor of Software Development', 4000, 5000, 'Responsible for backend development','Open'),
('Software Engineer', 1, 'Bachelor of Computer Science', 3000, 5000, 'Responsible for backend development','Closed');

insert into Students values
(1, 1, 1),
(2, null, null),
(3, null, null),
(4, null, null),
(5, null, null);

insert into Applications values
(1, 1, 'Accepted', 'I have plenty of experience, Hire me pls.', '2025-10-20', 90,4000,'Accepted'),
(1, 2, 'Accepted', 'I have plenty of experience, Hire me pls.', '2025-10-20', 90,4000,'N/A'),
(1, 3, 'Pending', 'I have plenty of experience, Hire me pls.', '2025-10-20', 90,4000,'N/A'),
(2, 1, 'Pending', 'I think I am skilled, pls  dont ghost me', '2025-10-30', 180,0,'N/A'),
(3, 1, 'Rejected', 'I have no experience but I need a job', '2025-12-25', 30,0,'N/A');

insert into Logbooks values
(1, 1,'Monday','I got hired as software engineer'),
(3, 1,'Tuesday','I got rejected :(');

insert into Evaluations values
(88,'You have done a good job!',1,1);

Select * from Jobs where [Status] = 'Open'
SELECT * FROM Applications
Select * from Logbooks

drop table Jobs
drop table Companies
drop table Supervisors
drop table Users
drop table Students
drop table Applications
drop table Logbooks
drop table Evaluations