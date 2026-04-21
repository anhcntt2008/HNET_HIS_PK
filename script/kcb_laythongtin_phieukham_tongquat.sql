create Proc kcb_laythongtin_phieukham_tongquat
@id_benhnhan int , 
@ma_luotkham nvarchar(20), 
@id_phieukham int 
as 
select *
From kcb_phieukham_tongquat kpt 
inner join kcb_luotkham kl on kl.id_benhnhan = kpt.id_benhnhan and kpt.ma_luotkham = kl.ma_luotkham 
inner join kcb_danhsach_benhnhan kdb on   kdb.id_benhnhan = kpt.id_benhnhan  
where (kl.id_benhnhan = @id_benhnhan) 
     and kl.ma_luotkham  = @ma_luotkham 
	 and (@id_phieukham = -1 or kpt.id_phieukham = @id_phieukham) 