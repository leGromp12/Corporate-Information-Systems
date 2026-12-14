﻿-- Запускати в SSMS на .\SQLEXPRESS. Скрипт лише читає дані.
USE [StudentPerformance];
GO
SELECT (SELECT COUNT(*) FROM dbo.Students) AS Students,
       (SELECT COUNT(*) FROM dbo.Teachers) AS Teachers,
       (SELECT COUNT(*) FROM dbo.Subjects) AS Subjects,
       (SELECT COUNT(*) FROM dbo.ExamResults) AS ExamResults;

SELECT s.StudentID, s.LastName, s.FirstName, s.MiddleName, s.Address, s.Phone,
       s.BirthDate, s.ScholarshipAmount, p.SubjectName, e.ExamResultID,
       e.ExamDate, e.Grade, t.LastName AS TeacherLastName,
       t.FirstName AS TeacherFirstName, t.MiddleName AS TeacherMiddleName
FROM dbo.ExamResults AS e
JOIN dbo.Students AS s ON s.StudentID = e.StudentID
JOIN dbo.Subjects AS p ON p.SubjectID = e.SubjectID
JOIN dbo.Teachers AS t ON t.TeacherID = p.TeacherID
ORDER BY s.LastName, s.FirstName, e.ExamDate;

SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE,
       COLUMNPROPERTY(OBJECT_ID('dbo.' + TABLE_NAME), COLUMN_NAME, 'IsIdentity') AS IsIdentity
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME IN ('Students','Teachers','Subjects','ExamResults')
ORDER BY TABLE_NAME, ORDINAL_POSITION;
