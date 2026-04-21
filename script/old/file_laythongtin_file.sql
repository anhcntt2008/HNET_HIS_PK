create Proc file_laythongtin_file 
@ma_luotkham nvarchar(20) , 
@report_code nvarchar(100), 
@report_name nvarchar(100) , 
@so_phieu nvarchar(20) 
as 
select *  
From kcb_thongtin_file ktf 
where ktf.ma_luotkham  = @ma_luotkham 
and report_code = @report_code 
and report_name  = @report_name 
and id_phieu = @so_phieu 
and trang_thai = 0