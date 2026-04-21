create PROCEDURE [dbo].[dmuc_bhyt_3618]
AS

BEGIN
-- Bảng 1: Danh mục khoa, phòng, bàn khám, giường bệnh
select (ROW_NUMBER() OVER(ORDER BY p.id_khoaphong)) as STT,
       MA_LOAI_KCB, 
       p.ma_khoaphong  AS MA_KHOA,  
	   p.ten_khoaphong AS TEN_KHOA, 
	   BAN_KHAM,
       sogiuong_kehoach AS GIUONG_PD, 
	   GIUONG_2015, 
	   sogiuong_thucte AS GIUONG_TK, 
	   GIUONG_HSTC, 
	   GIUONG_HSCC,
	   LDLK,
	   LIEN_KHOA
from dmuc_khoaphong as P  


-- bảng 2 Danh mục người hành nghề
select  (ROW_NUMBER() OVER(ORDER BY ls.id_nhanvien))  as STT,
        MA_LOAI_KCB, MA_KHOA, TEN_KHOA, MA_BHXH, 
		ls.ten_nhanvien as HO_TEN, 
		GIOI_TINH, 
		CHUCDANH_NN,
		VI_TRI,
        ls.ma_chungchi AS MACCHN, 
		NGAYCAP_CCHN, NOICAP_CCHN, PHAMVI_CM, PHAMVI_CMBS, DVKT_KHAC, VB_PHANCONG, THOIGIAN_DK, THOIGIAN_NGAY,
        THOIGIAN_TUAN, CSKCB_KHAC, CSKCB_CGKT, QD_CGKT
from dmuc_nhanvien ls 
 

 -- Bảng 3. Danh mục thuốc
SELECT ROW_NUMBER() OVER(ORDER BY ld.id_thuoc) AS STT, 
       ma_thuoc  as MA_THUOC,
	   hoat_chat AS TEN_HOAT_CHAT, 
	   ten_bhyt AS TEN_THUOC, 
       dc.TEN as  DON_VI_TINH,  
	   ld.ham_luong AS HAM_LUONG,
       dc2.TEN  AS DUONG_DUNG,
       ld.cach_sudung  AS MA_DUONG_DUNG,
       ld.so_dangky  AS SO_DANG_KY, 
	   ld.sluong_vuottran as so_luong, 
	   ld.don_gia AS DON_GIA, 
	   gia_bhyt  AS DON_GIA_BH, 
       ld.dang_baoche AS QUY_CACH,
       LD.hang_sanxuat AS NHA_SX, 
	   ld.nuoc_sanxuat  AS NUOC_SX,
       DC3.TEN  AS NHA_THAU,
       '' AS TU_NGAY, 
	   '' AS DEN_NGAY,
       (SELECT sValue FROM Sys_SystemParameters  WHERE sName = 'ACCOUNTCLINIC') AS MA_CSKCB, 
       ld.id_nhathau as LOAI_THUOC,
       ld.loai_thau AS LOAI_THAU, 
	   dc4.TEN AS HT_THAU, 
	   '' AS MA_DVKT,
	   ''  AS TCCL, 
	   '' AS BO_PHAN_VT,
       LD.ten_bhyt AS TEN_KHOA_HOC, 
	   '' AS NGUON_GOC, 
	   '' AS PP_CHEBIEN, 
	   '' AS MA_DL_NHAP, 
	   '' AS MA_DL_CB,
	   ''  TLHH_CB,
	   '' TLHH_BQ
FROM dmuc_thuoc ld 
left join dmuc_chung dc ON dc.MA = ld.ma_donvitinh and dc.LOAI = 'DONVITINH' 
LEFT join dmuc_chung dc2 on dc.MA = ld.cach_sudung and dc2.LOAI = 'CACHSUDUNGTHUOC'  
LEFT join dmuc_chung dc3 on dc.MA = ld.cach_sudung and dc3.LOAI = 'NHATHAU'   
LEFT join dmuc_chung dc4 on dc.MA = ld.cach_sudung and dc4.LOAI = 'HINHTHUC_THAU'  
WHERE LD.kieu_thuocvattu = 'THUOC'


 -- Bảng 3. Danh mục thuốc
SELECT ROW_NUMBER() OVER(ORDER BY ld.id_thuoc) AS STT, 
       ma_thuoc  as MA_VAT_TU,
	   hoat_chat AS NHOM_VAT_TU, 
	   ten_bhyt AS TEN_VAT_TU, 
       dc.TEN as  MA_HIEU,  
       ld.dang_baoche AS QUY_CACH,
       LD.hang_sanxuat AS NHA_SX, 
	   ld.nuoc_sanxuat  AS NUOC_SX, 
	   dc.TEN as DON_VI_TINH, 
	   ld.don_gia as DON_GIA, 
	   ld.gia_bhyt as DON_GIA_BH, 
	   ld.tyle_tt as TYLE_TT_BH, 
	   ld.sluong_vuottran as SO_LUONG,  
	   '' as DINH_MUC, 
       DC3.TEN  AS NHA_THAU, 
	   ld.QD31 as TT_THAU,
       '' AS TU_NGAY, 
	   '' AS DEN_NGAY,
       (SELECT sValue FROM Sys_SystemParameters  WHERE sName = 'ACCOUNTCLINIC') AS MA_CSKCB, 
       ld.loai_thau AS LOAI_THAU, 
	   dc4.TEN AS HT_THAU
	 
FROM dmuc_thuoc ld 
left join dmuc_chung dc ON dc.MA = ld.ma_donvitinh and dc.LOAI = 'DONVITINH' 
LEFT join dmuc_chung dc2 on dc.MA = ld.cach_sudung and dc2.LOAI = 'CACHSUDUNGTHUOC'  
LEFT join dmuc_chung dc3 on dc.MA = ld.cach_sudung and dc3.LOAI = 'NHATHAU'   
LEFT join dmuc_chung dc4 on dc.MA = ld.cach_sudung and dc4.LOAI = 'HINHTHUC_THAU'  
WHERE LD.kieu_thuocvattu = 'VT'


--Bảng 5. Danh mục dịch vụ kỹ thuật
SELECT ROW_NUMBER() OVER(ORDER BY LSD.id_chitietdichvu ) AS STT, LSD.ma_QD  AS MA_DICH_VU,  
lsd.ten_chitietdichvu_bhyt  TEN_DICH_VU,
lsd.don_gia  DON_GIA, QUY_TRINH , CSKCB_CGKT, CSKCB_CLS
FROM dmuc_dichvucls_chitiet  LSD 
where trang_thai = 1
 

 --Bảng 6. Danh mục thiết bị y tế

SELECT STT, TEN_TB, KY_HIEU, CONGTY_SX, NUOC_SX, NAM_SX, NAM_SD, MA_MAY, SO_LUU_HANH, HD_TU, HD_DEN FROM dmuc_ThietBiYTe


end 