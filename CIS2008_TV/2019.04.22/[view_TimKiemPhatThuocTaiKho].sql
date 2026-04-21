/************************************************************
 * Code formatted by SoftTree SQL Assistant © v7.5.502
 * Time: 25/04/2019 11:03:16 AM
 ************************************************************/



ALTER VIEW [dbo].[view_TimKiemPhatThuocTaiKho]
AS
SELECT tp.Pres_ID,
       tp.Treat_ID,
       tp.PatientDept_ID,
       tp.ReplacePres_ID,
       tp.Exam_ID,
       tp.Patient_ID,
       tp.Patient_Code,
       tp.Pres_Date,
       tp.Assign_ID,
       tp.[Status],
       tp.Payment_Status,
       tp.Payment_Date,
       tp.Created_by,
       tp.CreatedDate,
       tp.sDesc,
       tp.Pres_Name,
       tp.Pres_Code,
       tp.Signer,
       tp.Signed_Date,
       tp.Pre_Hos,
       tp.Pres_Type,
       tp.Department_ID,
       tp.Room_ID,
       tp.Bed_ID,
       tp.Pres_Status,
       tp.KIEU_DONTHUOC,
       tp.LOI_DAN_BSY,
       tp.NGAY_TAI_KHAM,
       tp.TAI_KHAM,
       tp.MA_KHOA_THIEN,
       tp.KE_DON_TQUAY,
       tpi.Patient_Name,
       tpi.Patient_Addr,
       tpi.Province_ID,
       tpi.District_ID,
       tpi.Patient_Birth,
       tpi.Year_Of_Birth,
       tpi.Patient_Sex,
       tpi.Patient_Job,
       tpi.Offices,
       tpi.TEN_KHONG_DAU,
       tpi.Identify_Num,
       tpe.ObjectType_ID,
       tpe.Insurance_Num,
       tpe.Ma_DoiTuong,
       CONVERT(VARCHAR(10), tp.Pres_Date, 103) AS sPresDate,
       (YEAR(GETDATE()) -tpi.Year_Of_Birth) AS Age,
       tpe.Ma_DoiTuong  AS Ma_DTuong,
       (
           SELECT TOP 1 ls.Staff_Name
           FROM   dbo.L_Staffs ls
           WHERE  ls.Staff_ID = tp.Assign_ID
       )                AS Staff_name,
       (
           SELECT TOP 1 ld.Department_Name
           FROM   dbo.L_Departments ld
           WHERE  ld.Department_ID = tp.Department_ID
       )                AS Department_Name,
       tp.Stock_ID,
       (
           SELECT TOP 1 dk.TEN_KHO
           FROM   dbo.D_KHO AS dk
           WHERE  dk.ID_KHO = tp.Stock_ID
       )                AS Stock_name,
       (
           SELECT TOP 1 tpd.Payment_ID
           FROM   T_Payment_Detail AS tpd
           WHERE  tpd.PaymentType_ID = 3
                  AND tpd.ID = tp.Pres_ID
       )                AS Payment_ID,
       (
           SELECT TOP 1 lhtt.TenHinhThuc
           FROM   L_HinhThucTT AS lhtt
           WHERE  lhtt.IdHinhThuc = tp.HT_THANHTOAN
       )                   HT_THANHTOAN, 
       tpe.ma_loai_kcb
FROM   dbo.T_Prescriptions tp
       JOIN dbo.T_PATIENT_INFO tpi
            ON  tp.Patient_ID = tpi.Patient_ID
       JOIN dbo.T_Patient_Exam tpe
            ON  (
                    tpe.Patient_Code = tp.Patient_Code
                    AND tpe.Patient_ID = tp.Patient_ID
                )
WHERE  (
           EXISTS(
               SELECT 1
               FROM   dbo.T_PHIEU_DCT c
               WHERE  c.Patient_Code = tp.Patient_Code
           )
           AND tpe.Ma_DoiTuong = 'BHYT'
           AND tp.KE_DON_TQUAY = 0
       )
       OR  (
               --	EXISTS(
               --  SELECT 1
               --  FROM T_Prescription_Detail tpd
               --  WHERE  tpd.Pres_ID = tp.Pres_ID
               --  --AND TPD.Payment_Status = 1
               
               --)
               -- AND
               tpe.Ma_DoiTuong = 'DV'
               OR tp.KE_DON_TQUAY = 1
       ) 
       OR tpe.ma_loai_kcb = 2 
       OR  tp.Pre_Hos = 1





GO


