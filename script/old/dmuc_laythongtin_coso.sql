Create proc dmuc_laythongtin_coso 
@ma_coso nvarchar(20) 
as 
select dc.*
From dmuc_coso dc 
where ( @ma_coso = '' or @ma_coso = 'ALL' or dc.ma_coso =@ma_coso) 