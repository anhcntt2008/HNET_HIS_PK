Create Proc thongtu_laydanhsach_donthuoc 
@tungay datetime, 
@denngay datetime, 
@ma_luotkham nvarchar(20), 
@trang_thai int, 
@tinh_trang int, 
@nguoi_tao nvarchar(30) 
as  



Declare @fromdate datetime, @todate datetime 
set @fromdate = dbo.trunc(@tungay) 
set @todate = dbo.trunc(@denngay + 1) 
 

Select td.id_donthuoc_tt, 
       td.id_donthuoc, 
	   kl.id_benhnhan, 
	   kl.ma_luotkham,  
	   kdb.ten_benhnhan, 
	   kl.tuoi, 
	   kl.dia_chi,  
	   kl.mabenh_chinh,
	   kdb.gioi_tinh, 
	   kl.mathe_bhyt, 
	  ( kl.noi_dongtruso_kcbbd + kl.ma_kcbbd) as ma_kcbbd,  
	  td.trang_thai, 
	  td.trangthai_huy, 
	  td.ghi_chu, 
	  td.json_messga
From thongtu_donthuoc td 
    inner join kcb_donthuoc kd on td.id_donthuoc = kd.id_donthuoc 
	inner join kcb_luotkham kl on kl.ma_luotkham = kd.ma_luotkham and kl.id_benhnhan = kd.id_benhnhan 
	inner join kcb_danhsach_benhnhan kdb on kdb.id_benhnhan = kl.id_benhnhan 
where ( td.ngay_tao >= @fromdate and td.ngay_tao < @todate   )
 and (@ma_luotkham = '' or kl.ma_luotkham = @ma_luotkham ) 
 and (@trang_thai = -1 or td.trang_thai = @trang_thai) 
 and (@nguoi_tao = '0' or td.nguoi_tao = @nguoi_tao) 