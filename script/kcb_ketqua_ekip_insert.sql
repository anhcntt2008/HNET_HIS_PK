
cREATE pROC kcb_ketqua_ekip_insert 
@id_chitietchidinh int , 
@id_nhanvien int, 
@ten_nhanvien nvarchar(100), 
@ma_cchn nvarchar(50), 
@vitri_thuchien nvarchar(50), 
@ten_vitri nvarchar(50), 
@stt_thuchien int, 
@nguoi_tao nvarchar(30), 
@ngay_tao datetime , 
@nguoi_sua nvarchar(30), 
@ngay_sua datetime, 
@action nvarchar(30) 
as 


INSERT INTO [dbo].[kcb_ketqua_ekip]
           ([id_chitietchidinh]
           ,[id_nhanvien]
           ,[ten_nhanvien]
           ,[ma_cchn]
           ,[vitri_thuchien]
           ,[ten_vitri]
           ,[stt_thuchien]
           ,[nguoi_tao]
           ,[ngay_tao])
     VALUES
         ( 
		   @id_chitietchidinh, 
		   @id_nhanvien, 
		   @ten_nhanvien, 
		   @ma_cchn, 
		   @vitri_thuchien, 
		   @ten_vitri, 
		   @stt_thuchien, 
		   @nguoi_tao , 
		   @ngay_tao
		 )
GO


