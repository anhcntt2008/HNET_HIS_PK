Create Proc web_xacthuc_nguoidung 
@userName nvarchar(30), 
@passWord nvarchar(100) 
as 
select *
From web_xacthuc xt  
where (xt.dien_thoai = @userName or xt.ma_luotkham = @userName) 
   and xt.mat_khau = @passWord