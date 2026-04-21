

ALTER VIEW [dbo].[VIEW_DANHSACH_BENHNHAN]
 
AS
SELECT (
           CASE 
                WHEN lpi.Patient_Name LIKE '%.NB' THEN 'Auto Generate'
                ELSE 'Normal Input'
           END
       ) AS AutoGeneratePatient,
       (
           SELECT COUNT(1) AS Expr1
           FROM   dbo.T_TEST_INFO AS tti WITH (NOLOCK)
           WHERE  (tti.Patient_ID = lpi.Patient_ID)
       ) AS Test_Info_Count,
       (
           SELECT COUNT(DISTINCT Test_ID) AS Expr1
           FROM   dbo.T_RESULT_DETAIL AS trd WITH (NOLOCK)
           WHERE  (trd.Patient_ID = lpi.Patient_ID)
       )  AS Test_Has_Result_Count,
       (
           CASE 
                WHEN Sex = 1 THEN N'Nam'
                WHEN Sex = 0 THEN N'Nữ'
                WHEN Sex = 2 THEN N'Khác'
           END
       ) AS SexName,
       (
           SELECT TOP(1) Barcode
           FROM   dbo.T_TEST_INFO AS tti WITH (NOLOCK)
           WHERE  (tti.Patient_ID = lpi.Patient_ID)
           ORDER BY
                  Test_Date DESC
       ) AS Barcode,
       (
           SELECT TOP(1) sName
           FROM   dbo.L_Department AS ld WITH (NOLOCK)
           WHERE  (lpi.DepartmentID = ld.ID)
       ) AS Department_Name,
       (
           SELECT TOP(1) sName
           FROM   dbo.L_ObjectType AS lot WITH (NOLOCK)
           WHERE  (lpi.ObjectType = ID)
       ) AS ObjectType_Name,
       Patient_ID,
       PID,
       Patient_Name,
       ADDRESS,
       YEAR_BIRTH,
       Sex,
        Insurance_Num as Insurance_Num,
       DATEUPDATE,
       Diagnostic,
       IdentifyNum,
       DepartmentID,
       Room,
       Bed,
       ObjectType,
       Hos_Status,
       DOB,
       LotID,
       RIGHT(CanLamSang_ID, 4) AS CanLamSang_ID,
       REPLACE(CanLamSang_ID, 'OO', '') AS mabenhpham,
       Test_Count,
       Test_Has_Result,
        convert(int,isnull(lpi.Print_Status,0)) as Print_Status,
       --(CASE WHEN Has_All_Result = 1 THEN 1 ELSE 0 END) AS Has_All_Result,
       --Has_All_Result,     
       IsFinal,
       YEAR(GETDATE()) - YEAR_BIRTH AS Age,
       [USER_ID],
       lpi.CobasITSentAll,
       lpi.PID AS MaLanKham, 
	   Print_SendHis, 
	   user_print, 
	   Print_Date, 
	   lpi.ma_congty, 
	    lpi.so_lo, 
		lpi.ket_luan
FROM   dbo.L_PATIENT_INFO AS lpi WITH (NOLOCK)














GO


