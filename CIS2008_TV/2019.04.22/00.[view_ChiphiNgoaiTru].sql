
ALTER VIEW [dbo].[view_ChiphiNgoaiTru]
AS
SELECT 0                             AS PaymentType_ID,
       tre.So_Phieu                  AS Main_ID,
       tre.So_Tien                   AS Discount_Price,
       0                             AS Surcharge_Price,
       tre.Service_ID                AS Service_ID,
       tre.ServiceDetail_ID          AS ServiceDetail_ID,
       tre.Ngay_Tao                  AS CreatedDate,
       tre.Payment_Status            AS Payment_Status,
       tre.So_Phieu                  AS Axu_ID,
       tre.Patient_Code              AS Patient_Code,
       tre.Patient_ID                AS Patient_ID,
       tre.Ly_Do                     AS ServiceDetail_Name,
       tre.Ly_Do                     AS TEN_BHYT,
       ISNULL(tre.So_Luong, 1)       AS Quantity,
       ISNULL(tre.IsPayment, 0)      AS IsPayment,
       0                             AS IsCancel,
       ISNULL(tre.Department_ID, 0)  AS Department_ID,
       ISNULL(tre.Staff_ID, 0)       AS DoctorAssign_ID,
       1                             AS BHYT_Status,
       1                             AS Thu_Tu_In,
       N'Lượt'                       AS Unit_Name,
       0                             AS XAC_NHAN,
       0                             AS TRONG_GOI,
       0                             AS DA_GUI_CLS,
       ''                            AS Nguoi_Gui_CLS,
       ''                            AS Ngay_Gui_CLS,
       CONVERT(VARCHAR(10), tre.NGAY_DKY, 103) AS ngay_dangky,
       ISNULL(tre.Noi_Tru, 0)        AS noitru,
       tre.Ma_Khoa_THien             AS Ma_Khoa_THien,
       tre.Ma_CoSo,

       tre.Mien_Giam,
       tre.Payment_ID,
       -1                             AS ID_GOI_DVU, 
       -1 AS id_the, 
       100 AS  tyle_tt
FROM   AO_ChiPhi_Them                AS tre WITH (NOLOCK)
WHERE  tre.So_Tien > 0 
                      UNION ALL
SELECT 1                               AS PaymentType_ID,
       tre.Reg_ID                      AS Main_ID,
       (
           CASE 
                WHEN ISNULL(tre.TRONG_GOI, 0) = 1 THEN 0
                ELSE tre.Reg_Fee
           END
       )                               AS Discount_Price,
       (
           CASE 
                WHEN ISNULL(tre.TRONG_GOI, 0) = 1 THEN 0
                ELSE tre.Surcharge_Price
           END
       )                               AS Surcharge_Price,
       tre.Department_ID               AS Service_ID,
       tre.Department_ID               AS ServiceDetail_ID,
       tre.Input_Date                  AS CreatedDate,
       tre.Payment_Status              AS Payment_Status,
       tre.Reg_ID                      AS Axu_ID,
       tre.Patient_Code                AS Patient_Code,
       tre.Patient_ID                  AS Patient_ID,
       (
           SELECT TOP 1 ld._Name
           FROM   L_ExamType_Obj_Depart_Doctor_Relation ld
           WHERE  ld.ID = tre.From_Department_ID
       )                               AS ServiceDetail_Name,
       (
           SELECT TOP 1 ld.Ten_Bhyt
           FROM   L_ExamType_Obj_Depart_Doctor_Relation ld
           WHERE  ld.ID = tre.From_Department_ID
       )                               AS TEN_BHYT,
       1                               AS Quantity,
       ISNULL(tre.IsPayment, 0)        AS IsPayment,
       ISNULL(tre.IsCancel, 0)         AS IsCancel,
       ISNULL(tre.Department_ID, 0)    AS Department_ID,
       ISNULL(tre.DoctorAssign_ID, 0)  AS DoctorAssign_ID,
       1                               AS BHYT_Status,
       1                               AS Thu_Tu_In,
       dbo.LayThongTinDonVi(1, tre.Department_ID) AS Unit_Name,
       CONVERT(INT, ISNULL(tre.Status, 0)) AS XAC_NHAN,
       ISNULL(tre.TRONG_GOI, 0)        AS TRONG_GOI,
       0                               AS DA_GUI_CLS,
       ''                              AS Nguoi_Gui_CLS,
       ''                              AS Ngay_Gui_CLS,
       CONVERT(VARCHAR(10), tre.Reg_Date, 103) AS ngay_dangky,
       0                               AS noitru,
       tre.MA_KHOA_THIEN               AS Ma_Khoa_THien,
       tre.Ma_CoSo,
       tre.Mien_Giam,
       tre.Payment_ID,
       tre.ID_GOI_DVU, 
       isnull(tre.id_the,-1) AS id_the , 
       ISNULL(tre.tyle_tt,100) AS tyle_tt
FROM   T_Reg_Exam tre WITH (NOLOCK)         
UNION ALL
	           -- th?c hi?n vi?c load thong tin c?a phan d?ch v? c?n lam sang
SELECT (
           CASE ISNULL(tai.IsPHI_DVU_KTHEO, 0)
                WHEN 0 THEN 2
                WHEN 1 THEN 0
           END
       )                             AS PaymentType_ID,
       tai.Assign_ID                 AS Main_ID,
       (
           CASE 
                WHEN ISNULL(tad.TRONG_GOI, 0) = 1 THEN 0
                ELSE tad.Discount_Price
           END
       )                             AS Discount_Price,
       (
           CASE 
                WHEN ISNULL(tad.TRONG_GOI, 0) = 1 THEN 0
                ELSE tad.Surcharge_Price
           END
       )                             AS Surcharge_Price,
       tad.Service_ID                AS Service_ID,
       tad.ServiceDetail_ID          AS ServiceDetail_ID,
       tai.Create_Date               AS CreatedDate,
       tad.Payment_Status            AS Payment_Status,
       tad.AssignDetail_ID           AS Axu_ID,
       tai.Patient_Code              AS Patient_Code,
       tai.Patient_ID                AS Patient_ID,
       (
           SELECT TOP 1 lsd.ServiceDetail_Name
           FROM   L_Service_Detail lsd
           WHERE  lsd.ServiceDetail_ID = tad.ServiceDetail_ID
       )                             AS ServiceDetail_Name,
       (
           SELECT TOP 1 lsd.TEN_BHYT
           FROM   L_Service_Detail lsd
           WHERE  lsd.ServiceDetail_ID = tad.ServiceDetail_ID
       )                             AS TEN_BHYT,
       tad.Quantity                  AS Quantity,
       ISNULL(tad.IsPayment, 0)      AS IsPayment,
       ISNULL(tad.IsCancel, 0)       AS IsCancel,
       ISNULL(tai.Department_ID, 0)  AS Department_ID,
       ISNULL(tai.Diag_Person, 0)    AS DoctorAssign_ID,
       tad.BHYT_Status,
       2                             AS Thu_Tu_In,
       dbo.LayThongTinDonVi(2, tad.ServiceDetail_ID) AS Unit_Name,
       (
           CASE 
                WHEN CONVERT(INT, ISNULL(tad.AssignDetail_Status, 0))
                     >= 1 THEN 1
                ELSE 0
           END
       )                             AS XAC_NHAN,
       ISNULL(tad.TRONG_GOI, 0)      AS TRONG_GOI,
       ISNULL(tad.DA_GUI_CLS, 0)     AS DA_GUI_CLS,
       tad.Nguoi_Gui_CLS,
       CONVERT(VARCHAR(10), tad.Ngay_Gui_CLS, 103) AS Ngay_Gui_CLS,
       CONVERT(VARCHAR(10), tai.Reg_Date, 103) AS ngay_dangky,
       ISNULL(tai.Noi_Tru, 0)        AS noitru,
       tai.MA_KHOA_THIEN             AS Ma_Khoa_THien,
       tai.Ma_CoSo                   AS Ma_CoSo,
       ISNULL(tad.Mien_Giam, 0)      AS Mien_Giam,
       tad.Payment_ID, tad.ID_GOI_DVU, 
       isnull(tad.id_the,-1) AS id_the , 
       ISNULL(tad.tyle_tt,100) AS tyle_tt
FROM   T_Assign_Detail tad WITH (NOLOCK)
       JOIN T_Assign_Info tai WITH (NOLOCK)
            ON  tai.Assign_ID = tad.Assign_ID
WHERE  ISNULL(tai.IsPHI_DVU_KTHEO, 0) = 0
UNION	ALL
SELECT 3                         AS PaymentType_ID,
       tp.Pres_ID                AS Main_ID,
       (
           CASE 
                WHEN ISNULL(tpd.TRONG_GOI, 0) = 1 THEN 0
                ELSE tpd.Price
           END
       )                         AS Discount_Price,
       (
           CASE 
                WHEN ISNULL(tpd.TRONG_GOI, 0) = 1 THEN 0
                ELSE tpd.Surcharge_Price
           END
       )                         AS Surcharge_Price,
       tpd.Drug_ID               AS Service_ID,
       tpd.Id_ThuocKho               AS ServiceDetail_ID,
       tp.CreatedDate            AS CreatedDate,
       tpd.Payment_Status        AS Payment_Status,
       tpd.PresDetail_ID         AS Axu_ID,
       tp.Patient_Code           AS Patient_Code,
       tp.Patient_ID             AS Patient_ID,
       (
           SELECT TOP 1 ld.Drug_Name
           FROM   L_Drugs ld
           WHERE  ld.Drug_ID = tpd.Drug_ID
       )                         AS ServiceDetail_Name,
       (
           SELECT TOP 1 ld.TEN_BHYT
           FROM   L_Drugs ld
           WHERE  ld.Drug_ID = tpd.Drug_ID
       )                         AS TEN_BHYT,
       tpd.Quantity              AS Quantity,
       tpd.IsPayment             AS IsPayment,
       ISNULL(tpd.IsCancel, 0)   AS IsCancel,
       (
           SELECT TOP 1 ls.Department_ID
           FROM   L_Staffs ls
           WHERE  ls.Staff_ID = tp.Assign_ID
       )                         AS Department_ID,
       ISNULL(tp.Assign_ID, 0)   AS DoctorAssign_ID,
       tpd.BHYT_Status,
       tpd.Thu_Tu_In,
       dbo.LayThongTinDonVi(3, tpd.Drug_ID) AS Unit_Name,

       CONVERT(INT, ISNULL(tpd.HasComfirm, 0)) AS xac_nhan,
       ISNULL(tpd.TRONG_GOI, 0)  AS TRONG_GOI,
       0                         AS DA_GUI_CLS,
       ''                        AS Nguoi_Gui_CLS,
       ''                        AS Ngay_Gui_CLS,
       CONVERT(VARCHAR(10), tp.Pres_Date, 103) AS ngay_dangky,
       ISNULL(tp.Pre_Hos, 0)     AS noitru,
       tp.MA_KHOA_THIEN          AS Ma_Khoa_THien,
       tp.Ma_CoSo                AS Ma_CoSo,
       tpd.Mien_Giam,
       tpd.Payment_ID, 
       tpd.ID_GOI_DVU, 
       isnull(tpd.id_the,-1) AS id_the , 
       ISNULL(tpd.tyle_tt,100) AS tyle_tt
FROM   T_Prescription_Detail tpd WITH (NOLOCK)
       JOIN T_Prescriptions tp WITH (NOLOCK)
            ON  tpd.Pres_ID = tp.Pres_ID
WHERE  tp.Pres_Type = 0
       AND ISNULL(tp.KE_DON_TQUAY, 0) = 0
	    --  AND TPD.Stock_ID != 2
UNION ALL
SELECT 5                         AS PaymentType_ID,
       tp.Pres_ID                AS Main_ID,
       (
           CASE 
                WHEN ISNULL(tpd.TRONG_GOI, 0) = 1 THEN 0
                ELSE tpd.Price
           END
       )                         AS Discount_Price,
       (
           CASE 
                WHEN ISNULL(tpd.TRONG_GOI, 0) = 1 THEN 0
                ELSE tpd.Surcharge_Price
           END
       )                         AS Surcharge_Price,
       tpd.Drug_ID               AS Service_ID,
       tpd.Id_ThuocKho               AS ServiceDetail_ID,
       tp.CreatedDate            AS CreatedDate,
       tpd.Payment_Status        AS Payment_Status,
       tpd.PresDetail_ID         AS Axu_ID,
       tp.Patient_Code           AS Patient_Code,
       tp.Patient_ID             AS Patient_ID,
       (
           SELECT TOP 1 ld.Drug_Name
           FROM   L_Drugs ld
           WHERE  ld.Drug_ID = tpd.Drug_ID
       )                         AS ServiceDetail_Name,
       (
           SELECT TOP 1 ld.TEN_BHYT
           FROM   L_Drugs ld
           WHERE  ld.Drug_ID = tpd.Drug_ID
       )                         AS TEN_BHYT,
       tpd.Quantity              AS Quantity,
       tpd.IsPayment             AS IsPayment,
       ISNULL(tpd.IsCancel, 0)   AS IsCancel,
       (
           SELECT TOP 1 ls.Department_ID
           FROM   L_Staffs ls
           WHERE  ls.Staff_ID = tp.Assign_ID
       )                         AS Department_ID,
       ISNULL(tp.Assign_ID, 0)   AS DoctorAssign_ID,
       tpd.BHYT_Status,
       tpd.Thu_Tu_In,
       dbo.LayThongTinDonVi(3, tpd.Drug_ID) AS Unit_Name,
       CONVERT(INT, ISNULL(tpd.HasComfirm, 0)) AS xac_nhan,


       ISNULL(tpd.TRONG_GOI, 0)  AS TRONG_GOI,
       0                         AS DA_GUI_CLS,
       ''                        AS Nguoi_Gui_CLS,
       ''                        AS Ngay_Gui_CLS,
       CONVERT(VARCHAR(10), tp.Pres_Date, 103) AS ngay_dangky,
       ISNULL(tp.Pre_Hos, 0)     AS noitru,
       tp.MA_KHOA_THIEN          AS Ma_Khoa_THien,
       tp.Ma_CoSo                AS Ma_CoSo,
       tpd.Mien_Giam,
       tpd.Payment_ID, 
       tpd.ID_GOI_DVU, 
       isnull(tpd.id_the,-1) AS id_the , 
       ISNULL(tpd.tyle_tt,100) AS tyle_tt
FROM   T_Prescription_Detail tpd WITH (NOLOCK)
       JOIN T_Prescriptions tp WITH (NOLOCK)
            ON  tpd.Pres_ID = tp.Pres_ID
WHERE  tp.Pres_Type = 1
       AND ISNULL(tp.KE_DON_TQUAY, 0) = 0
GO


