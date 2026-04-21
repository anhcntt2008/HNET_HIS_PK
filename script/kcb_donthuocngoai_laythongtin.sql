Create Proc kcb_donthuocngoai_laythongtin 
@id_benhnhan int, 
@ma_luotkham nvarchar(20) 
as 
select *, 
       dbo.trunc(ngay_tao) as ngay_kedon 
From kcb_donthuoc_ngoai kdc 
where kdc.id_benhhan = @id_benhnhan 
and (@ma_luotkham = '' or kdc.ma_luotkham = @ma_luotkham) 