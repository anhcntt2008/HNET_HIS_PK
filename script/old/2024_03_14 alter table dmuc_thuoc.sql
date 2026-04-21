--select loai_thau, nhom_thau, QD31,* from dmuc_thuoc
--select * from t_thuockho
select * from t_phieu_nhapxuatthuoc_chitiet
select * from t_phieu_nhapxuatthuoc
select * from t_biendong_thuoc


alter table dmuc_thuoc add nam_bh_qd nvarchar(20)

alter table t_thuockho add loai_thau nvarchar(30)
alter table t_thuockho add nhom_thau nvarchar(20)
alter table t_thuockho add QD31 nvarchar(50)
alter table t_thuockho add nam_bh_qd nvarchar(20)

alter table t_phieu_nhapxuatthuoc_chitiet add loai_thau nvarchar(30)
alter table t_phieu_nhapxuatthuoc_chitiet add nhom_thau nvarchar(20)
alter table t_phieu_nhapxuatthuoc_chitiet add QD31 nvarchar(50)
alter table t_phieu_nhapxuatthuoc_chitiet add nam_bh_qd nvarchar(20)

ALTER Proc [dbo].[duoc_laythongtin_thau] 
	@id_thau int = -1 , 
	@id_thuoc int = 4042,
	@KieuThuocvattu nvarchar(50)  ='VT'
as 
begin


	select 
			case when l.kieu_thuocvattu = 'THUOC' then l.QD31 + ';' + l.loai_thau + ';'  + l.nhom_thau 
			
			
				else  	format(year(GETDATE()), '###0') +';'+ format(month(GETDATE()), '#0')+';' + l.QD31 
			end TenSo_QDinh,
			l.QD31,
			l.loai_thau,
			l.nhom_thau ,
			l.nam_bh_qd
			
		From dmuc_thuoc l 
				
			where l.id_thuoc = @id_thuoc 
			and l.kieu_thuocvattu = @KieuThuocvattu
end

ALTER PROC [dbo].[spThuoc_UpdateByIdThuockho]
@id_thuockho AS  BIGINT = 38641,
@ngayhethan AS DATETIME = '2024-03-15 00:00:00.000',
@ngaynhap as DATETIME = '2020-03-20 00:00:00.000',
@gianhap AS DECIMAL(18,3) =934.400,
@giadv AS DECIMAL(18,3) = 934.400,
@giabhyt AS DECIMAL(18,3) = 934.400,
@solo AS NVARCHAR(30) = '020319', 
@phuthu_dt AS DECIMAL(18,3)= 0.000, 
@phuthu_tt AS DECIMAL(18,3)= 0.000, 
@sodangky AS NVARCHAR(30)= 'VD-25784-16', 
@tt_thau AS NVARCHAR(30) = '51/QĐ-SYT;G1;N3',
@loai_thau nvarchar(30),
@nhom_thau nvarchar(20),
@QD31 nvarchar(50),
@nam_bh_qd nvarchar(20)

AS
begin 
--update b?ng thu?c kho 
UPDATE t_thuockho
SET    ngay_hethan = @ngayhethan,
       ngay_nhap = @ngaynhap,
       gia_nhap = @gianhap,
       gia_ban =  @giadv,
       gia_bhyt =  @giabhyt,
       so_lo = @solo, 
       phuthu_dungtuyen = @phuthu_dt, phuthu_traituyen = @phuthu_tt, so_dky = @sodangky, so_qdinhthau = @tt_thau,
	   loai_thau = @loai_thau,
	   nhom_thau = @nhom_thau,
	   QD31 = @QD31,
	   nam_bh_qd = @nam_bh_qd
WHERE  id_thuockho = @id_thuockho or id_chuyen = @id_thuockho

 -- update b?ng nh?p xu?t chi ti?t
UPDATE t_phieu_nhapxuatthuoc_chitiet
SET   ngay_hethan = @ngayhethan,
       ngay_nhap = @ngaynhap,
       gia_nhap = @gianhap,
       gia_ban =  @giadv,
       gia_bhyt =  @giabhyt,
        so_lo = @solo,gia_phuthu_dungtuyen = @phuthu_dt, gia_phuthu_traituyen = @phuthu_tt, so_dky = @sodangky , so_qdinhthau = @tt_thau,
		 loai_thau = @loai_thau,
	   nhom_thau = @nhom_thau,
	   QD31 = @QD31,
	   nam_bh_qd = @nam_bh_qd
WHERE  id_thuockho = @id_thuockho or id_chuyen = @id_thuockho

 -- update b?ng don thu?c chi ti?t 
UPDATE kcb_donthuoc_chitiet
SET    ngay_hethan = @ngayhethan,
       ngay_nhap = @ngaynhap, 
	   don_gia = @giadv,
       gia_nhap = @gianhap,
       gia_ban =  @giadv,
       gia_bhyt =  @giabhyt, 
       so_lo = @solo, so_dky = @sodangky, so_qdinhthau = @tt_thau
WHERE  id_thuockho = @id_thuockho

-- update b?ng xu?t thu?c chi ti?t
UPDATE t_phieu_xuatthuoc_benhnhan_chitiet
SET    ngay_hethan = @ngayhethan,
       ngay_nhap = @ngaynhap,
       gia_nhap = @gianhap,
       gia_ban =  @giadv,
       gia_bhyt =  @giabhyt,
        so_lo = @solo, phuthu_dungtuyen = @phuthu_dt, phuthu_traituyen = @phuthu_tt, so_dky = @sodangky, so_qdinhthau = @tt_thau
WHERE  id_thuockho = @id_thuockho

-- update b?ng nh?p xu?t t?n
UPDATE t_biendong_thuoc
SET    ngay_hethan = @ngayhethan,
       ngay_nhap = @ngaynhap,
       gia_nhap = @gianhap,
       gia_ban =  @giadv,
       gia_bhyt =  @giabhyt,
       don_gia = @gianhap,
        so_lo = @solo,phu_thu = @phuthu_dt , so_dky = @sodangky, so_qdinhthau = @tt_thau
WHERE  id_thuockho  = @id_thuockho or id_chuyen = @id_thuockho 

end 
-- frm_themmoi_phieuxuatthuoctutruc
-- frm_themmoi_NhaptraKhoaveKholeNoitru
-- sửa các sp :1. Thuoc_Laythuoctrongkhoxuat
--2. Thuoc_Laychitietphieunhapxuat
--3.Thuoc_Nhapkho_Output
