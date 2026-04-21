----select loai_thau, nhom_thau, QD31,* from dmuc_thuoc
----select * from t_thuockho
--select * from t_phieu_nhapxuatthuoc_chitiet
--select * from t_phieu_nhapxuatthuoc
--select * from t_biendong_thuoc


alter table dmuc_thuoc add nam_bh_qd nvarchar(20)

alter table t_thuockho add loai_thau nvarchar(30)
alter table t_thuockho add nhom_thau nvarchar(20)
alter table t_thuockho add QD31 nvarchar(50)
alter table t_thuockho add nam_bh_qd nvarchar(20)

alter table t_phieu_nhapxuatthuoc_chitiet add loai_thau nvarchar(30)
alter table t_phieu_nhapxuatthuoc_chitiet add nhom_thau nvarchar(20)
alter table t_phieu_nhapxuatthuoc_chitiet add QD31 nvarchar(50)
alter table t_phieu_nhapxuatthuoc_chitiet add nam_bh_qd nvarchar(20)
go 
Create Proc [dbo].[duoc_laythongtin_thau] 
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